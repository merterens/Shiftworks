using System.Collections.Generic;
using Shiftworks.Conveyors;
using Shiftworks.Economy;
using Shiftworks.Multiplayer;
using Shiftworks.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Shiftworks.Player
{
    /// <summary>
    /// (Stage 13B, free-angle routing added Stage 13C) Drives the two-click "pick start, pick
    /// end" hybrid conveyor build mode: a hologram preview (one box per tile along the computed
    /// route, colored green/red exactly like MachinePlacementController's ghost) follows the
    /// cursor, showing the route ConveyorCurveCalculator would build plus its total length and
    /// cost. Movement/look stay fully active throughout (same reasoning as
    /// MachinePlacementController) — only PlayerInteractor's own E/G/left-click handling is
    /// suspended for the duration.
    ///
    /// Route math itself lives in ConveyorCurveCalculator (pure, EditMode-tested) — a cubic
    /// Bezier built from each endpoint's position and required tangent, which degenerates to an
    /// exactly straight chord when neither end has a direction constraint (today's case: Stage
    /// 13C.2 is what will supply a real tangent from a snapped connection point). This class
    /// only adds the parts that genuinely need a live scene: floor/distance raycasts for each
    /// clicked point, an overlap check per tile box, and the balance check against
    /// EconomyManager — then, on confirm, spends once and instantiates the real tiled
    /// ConveyorSegment chain (each tile a real working segment, wired to the next via
    /// ConveyorSegment.SetNextReceiver — the SAME chain mechanism used for a straight run, a
    /// curve is just more, shorter tiles of it).
    ///
    /// Multiplayer note (Stage 13B scope): no purchase/placement RPC exists yet (Stage 13D's
    /// job) — a connected-but-non-host client is refused at BeginBuildMode entirely (never
    /// even sees a preview) specifically so it can never place an unsynced, host-invisible
    /// conveyor locally. A host's own local build mode is unaffected (identical to
    /// single-player), same authority boundary every other system in this project already
    /// uses.
    /// </summary>
    [RequireComponent(typeof(PlayerInteractor))]
    public class ConveyorPlacementController : MonoBehaviour
    {
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private InteractionPromptUI promptUI;
        [SerializeField] private float maxPointDistance = 10f;
        [SerializeField] private float maxRouteLength = 30f;

        // (Stage 13C.2) Hybrid auto-alignment — Decision 1. 0.75m is a first estimate (roughly
        // moduleWidth x 1.25), not a value the user has finalized; held Alt suppresses snapping
        // entirely for a frame, matching the decision's "geçici olarak devre dışı bırakma"
        // requirement with no extra UI state to manage.
        [SerializeField] private float snapDistance = 0.75f;

        // (Stage 13C.8) Manual curvature — Q/R tune a single signed angle (negative = bends
        // toward one side, positive = the other; see ConveyorCurveCalculator's call-site comment
        // for which), T resets it. Values are first estimates (consistent with how snapDistance
        // above is documented) chosen so a single tap is a small, deliberate nudge and holding
        // ramps continuously; not user-finalized tuning.
        [SerializeField] private float curvatureTapStepDegrees = 4f;
        [SerializeField] private float curvatureHoldDegreesPerSecond = 45f;
        [SerializeField] private float maxManualCurvatureDegrees = 75f;

        [SerializeField] private Material validPreviewMaterial;
        [SerializeField] private Material invalidPreviewMaterial;
        // (Stage 13C) No longer instantiated — a free-angle curved route has no single pivot
        // point to mark the way the old fixed 90° corner did. Left serialized (not removed) so
        // an existing scene/prefab reference isn't silently dropped; reserved for a future
        // sharp-turn module visual if one is ever added.
        [SerializeField] private GameObject cornerVisualPrefab;

        [Header("Debug")]
        [SerializeField] private bool debugLogging = true;

        // Same reasoning/value as MachinePlacementController.PlacementLayerMask — the
        // preview's own ghost boxes sit on the "Ignore Raycast" layer so point-picking looks
        // straight through them to the real floor behind, and so they never register as
        // their own overlap blocker.
        private static readonly int PlacementLayerMask = ~(1 << 2);
        private const float OverlapSkin = 0.03f;

        private enum BuildState { Inactive, SelectingStart, SelectingEnd }

        public bool IsActive => _state != BuildState.Inactive;

        private PlayerInteractor _playerInteractor;
        private BuildState _state = BuildState.Inactive;
        private ConveyorDefinition _definition;
        private EconomyManager _economyManager;
        private Vector3 _startPoint;
        private ConveyorConnectionPoint? _startSnap;
        private ConveyorConnectionPoint? _endSnap;
        private readonly List<GameObject> _tilePreviews = new();
        // (Stage 13C.3, Decision 4: "İnşaat önizlemesinde yön okları gösterilmeli") One small
        // marker per tile, offset toward that tile's End — a cheap, direction-only cue next to
        // the existing valid/invalid ghost box, not a replacement for it. No new asset
        // dependency: the material is generated once, lazily, the first time a preview is built.
        private readonly List<GameObject> _directionMarkers = new();
        private Material _directionMarkerMaterial;
        // (Stage 13C.8) Zero reproduces the pre-13C.8 straight-chord-fallback behavior exactly
        // (see ConveyorCurveCalculator) — reset in BeginBuildMode so every new construction
        // starts from the automatic/default route, never carrying over a previous attempt's bend.
        private float _manualCurvatureDegrees;
        private ConveyorCurveRouteResult _currentRoute;
        private bool _currentPointValid;
        private bool _currentRouteFullyValid;
        private int _currentCost;
        private string _lastLoggedReason = "";

        // (Stage 13C.7, Section 7: "her frame yeniden mesh oluşturma") Per-slot cache of the
        // tile geometry the primary hologram preview's dynamic mesh was LAST built from —
        // BuildPreview() runs every frame while aiming, but a tile's mesh is only ever
        // rebuilt when ITS OWN Start/End actually moved since the previous frame, not
        // unconditionally.
        private readonly List<(Vector3 Start, Vector3 End)> _previewMeshCache = new();

        // (Stage 13C.5, Decision 5's "alternatif rota önerisi") Only ever offered when the
        // direct route's sole problem is a physical overlap (never for a too-sharp turn or a
        // too-long route — those have no "go around it" fix) — a bounded, deterministic list
        // of sideways detour offsets tried in a fixed order, so the same obstacle always
        // produces the same suggestion. Shown in its OWN preview pool (distinct from the
        // primary one) so the player can see both at once; building it ALWAYS requires the
        // separate Tab key, never the normal left-click that places the primary route.
        private static readonly float[] AlternativeOffsetMultiples = { 2f, -2f, 4f, -4f, 6f, -6f };
        private ConveyorCurveRouteResult? _alternativeRoute;
        private readonly List<ConveyorCurveTile> _alternativeTileScratch = new();
        private readonly List<GameObject> _alternativePreviews = new();
        private Material _alternativePreviewMaterial;

        private void Awake()
        {
            _playerInteractor = GetComponent<PlayerInteractor>();
        }

        public void BeginBuildMode(ConveyorDefinition definition, EconomyManager economyManager)
        {
            if (IsActive || definition == null || economyManager == null)
            {
                return;
            }

            // (Stage 13D.3) The previous "non-host refused entirely" gate is lifted — a remote
            // client may now build too, just through NetworkConveyorBuildBridge.RequestBuild
            // instead of calling BuildAndWireChain directly (see ConfirmPlacement). Preview
            // computation itself (this whole class, up to the moment of confirm) stays 100%
            // client-local either way, since it never mutates anything.
            if (!definition.IsValid(out string reason))
            {
                Debug.LogError($"[Shiftworks] Konveyör inşa modu başlatılamadı: {reason}");
                return;
            }

            _definition = definition;
            _economyManager = economyManager;
            _lastLoggedReason = "";
            _startSnap = null;
            _endSnap = null;
            _alternativeRoute = null;
            _manualCurvatureDegrees = 0f;
            _state = BuildState.SelectingStart;
            _playerInteractor.SetPlacementModeActive(true);
        }

        private void Update()
        {
            if (!IsActive)
            {
                return;
            }

            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                CancelBuildMode();
                return;
            }

            if (_state == BuildState.SelectingStart)
            {
                UpdateSelectingStart();
            }
            else if (_state == BuildState.SelectingEnd)
            {
                UpdateSelectingEnd();
            }
        }

        private void UpdateSelectingStart()
        {
            List<IConveyorConnectable> connectables = ConveyorConnectionFinder.FindAllInScene();
            bool hitFloor = TryAcquirePoint(connectables, ConnectionPointKind.Output, out Vector3 point,
                out string reason, out ConveyorConnectionPoint? snap, out _);
            _currentPointValid = hitFloor;

            if (promptUI != null)
            {
                promptUI.Show(hitFloor
                    ? snap.HasValue
                        ? $"Başlangıç: '{snap.Value.Owner.name}' çıkışına hizalandı — Sol Tık  |  Alt: hizalamayı kapat  |  Esc: İptal"
                        : "Başlangıç noktası için Sol Tık  |  Esc: İptal"
                    : $"Başlangıç noktası seçilemiyor: {reason}  |  Esc: İptal");
            }

            if (hitFloor && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                _startPoint = point;
                _startSnap = snap;
                _state = BuildState.SelectingEnd;
            }
        }

        private void UpdateSelectingEnd()
        {
            HandleManualCurvatureInput();

            List<IConveyorConnectable> allConnectables = ConveyorConnectionFinder.FindAllInScene();
            bool hitFloor = TryAcquirePoint(allConnectables, ConnectionPointKind.Input, out Vector3 point,
                out string floorReason, out ConveyorConnectionPoint? endSnapResult, out Vector3 endSnapTravelDirection);

            if (!hitFloor)
            {
                ClearPreview();
                SetValidity(false, floorReason);
                if (promptUI != null)
                {
                    promptUI.Show($"Bitiş noktası seçilemiyor: {floorReason}  |  Esc: İptal  |  Eğrilik: {_manualCurvatureDegrees:0}°  |  Q/R: Eğrilik  |  T: Sıfırla");
                }

                return;
            }

            Vector3? startTangent = null;
            if (_startSnap.HasValue)
            {
                startTangent = _startSnap.Value.Direction;
            }

            _endSnap = endSnapResult;
            Vector3? endTangent = endSnapResult.HasValue ? endSnapTravelDirection : null;

            // (Stage 13C.2) A snapped end/start forces its real tangent; an unsnapped end
            // leaves it null, which ConveyorCurveCalculator resolves to the straight chord —
            // the exact same route ConveyorRouteCalculator.Calculate always built for an
            // unconnected two-point build, so that behavior is unchanged.
            _currentRoute = ConveyorCurveCalculator.Calculate(_startPoint, startTangent, point, endTangent,
                _definition.ModuleLength, maxRouteLength, _definition.MinTurnRadius, _manualCurvatureDegrees);

            if (!_currentRoute.IsValid)
            {
                ClearPreview();
                SetValidity(false, _currentRoute.InvalidReason);
                // (Stage 13C.8) This is exactly where an over-aggressive manual curvature shows
                // up as "Güvensiz dönüş yarıçapı" — showing the hint here too, not just on the
                // fully-valid path, is what lets the player discover "T: Sıfırla"/"Q/R" as the
                // fix instead of only ever seeing a bare rejection reason.
                ShowStatus($"{_currentRoute.InvalidReason}  |  Eğrilik: {_manualCurvatureDegrees:0}°  |  Q/R: Eğrilik  |  T: Sıfırla");
                return;
            }

            BuildPreview();

            bool overlapOk = CheckNoOverlap();
            // RoundToInt, not CeilToInt: ConveyorCurveCalculator.RoundLength already removes the
            // float noise that used to make a "clean" 5m route cost 26$ instead of 25$ (Decision
            // 6's known ±$1 bug) — rounding the resulting dollar amount to nearest, not always up,
            // is what actually fixes it; TotalLength is already the single length both the preview
            // and ConfirmPlacement's TrySpend read, so the two can never diverge.
            _currentCost = Mathf.RoundToInt(_definition.ComputeCost(_currentRoute.TotalLength));
            bool balanceOk = _economyManager.Balance >= _currentCost;

            // (Stage 13C.3, Decision 4) Only relevant when BOTH ends snap onto existing
            // equipment — an unsnapped end can never close a loop back onto anything.
            bool cycleOk = !_startSnap.HasValue || !_endSnap.HasValue ||
                !ConveyorConnectionFinder.WouldCreateCycle(allConnectables, _startSnap.Value.Owner, _endSnap.Value.Owner);

            // (Stage 13C.5) An overlap — and ONLY an overlap, never a too-sharp turn or a
            // too-long route, neither of which a sideways detour can ever fix — is the one
            // failure worth offering a deterministic alternative for.
            if (!overlapOk)
            {
                if (!TryComputeAlternativeRoute(_startPoint, startTangent, point, endTangent))
                {
                    _alternativeRoute = null;
                    ClearAlternativePreview();
                }
                else
                {
                    BuildAlternativePreview();
                }
            }
            else
            {
                _alternativeRoute = null;
                ClearAlternativePreview();
            }

            string invalidReason = !overlapOk ? "Çakışma: güzergâh üzerinde bir engel var" :
                !cycleOk ? "Geçersiz bağlantı: bu hat sonsuz bir taşıma döngüsü oluşturur" :
                !balanceOk ? $"Yetersiz bakiye (gerekli: {_currentCost} $)" : "";

            _currentRouteFullyValid = overlapOk && cycleOk && balanceOk;
            SetValidity(_currentRouteFullyValid, invalidReason);
            ApplyPreviewMaterial(_currentRouteFullyValid);

            string snapSuffix = _endSnap.HasValue ? $"  |  Bitiş: '{_endSnap.Value.Owner.name}' girişine hizalandı" : "";
            string alternativeSuffix = _alternativeRoute.HasValue
                ? $"  |  Alternatif rota bulundu ({_alternativeRoute.Value.TotalLength:0.0}m) — Tab: Alternatifi İnşa Et"
                : "";
            // (Stage 13C.8, Section 3) Always shown once a start point is picked (this whole
            // method only ever runs during SelectingEnd) — the player needs to see both the
            // current bend amount and which keys control it, regardless of route validity.
            string curvatureSuffix = $"  |  Eğrilik: {_manualCurvatureDegrees:0}°  |  Q/R: Eğrilik  |  T: Sıfırla";
            ShowStatus(_currentRouteFullyValid
                ? $"Uzunluk: {_currentRoute.TotalLength:0.0}m  |  Maliyet: {_currentCost} $  |  Sol Tık: Yerleştir  |  Esc: İptal{snapSuffix}{curvatureSuffix}"
                : $"{invalidReason}{alternativeSuffix}  |  Uzunluk: {_currentRoute.TotalLength:0.0}m  |  Maliyet: {_currentCost} $  |  Esc: İptal{snapSuffix}{curvatureSuffix}");

            if (_currentRouteFullyValid && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                ConfirmPlacement();
            }
            else if (_alternativeRoute.HasValue && Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame)
            {
                ConfirmAlternativePlacement();
            }
        }

        /// <summary>(Stage 13C.2, Decision 1) Holding either Alt key suppresses auto-alignment
        /// for that frame — the "geçici olarak devre dışı bırakma" requirement, with no extra
        /// mode/toggle state to track or reset.</summary>
        private bool IsSnapSuppressed() =>
            Keyboard.current != null && (Keyboard.current.leftAltKey.isPressed || Keyboard.current.rightAltKey.isPressed);

        /// <summary>(Stage 13C.8) Q/R only ever run here — inside UpdateSelectingEnd, itself only
        /// reachable while this controller's own IsActive is true — so they are fully inert
        /// during normal gameplay and during the SelectingStart half of build mode, matching
        /// "başlangıç noktası seçildikten sonra" and "normal oynanışta Q/R/T kontrollerinin
        /// bozulmaması". A tap (wasPressedThisFrame) adds one fixed, immediately-felt step; being
        /// held past that first frame instead ramps continuously via Time.deltaTime — the two are
        /// mutually exclusive per key per frame so a press's first frame is never double-counted.
        /// T is an outright reset, not a held-direction key, so it only checks wasPressedThisFrame.</summary>
        private void HandleManualCurvatureInput()
        {
            if (Keyboard.current == null)
            {
                return;
            }

            if (Keyboard.current.tKey.wasPressedThisFrame)
            {
                _manualCurvatureDegrees = 0f;
                return;
            }

            float delta = 0f;
            if (Keyboard.current.qKey.wasPressedThisFrame)
            {
                delta -= curvatureTapStepDegrees;
            }
            else if (Keyboard.current.qKey.isPressed)
            {
                delta -= curvatureHoldDegreesPerSecond * Time.deltaTime;
            }

            if (Keyboard.current.rKey.wasPressedThisFrame)
            {
                delta += curvatureTapStepDegrees;
            }
            else if (Keyboard.current.rKey.isPressed)
            {
                delta += curvatureHoldDegreesPerSecond * Time.deltaTime;
            }

            if (delta != 0f)
            {
                _manualCurvatureDegrees = Mathf.Clamp(_manualCurvatureDegrees + delta,
                    -maxManualCurvatureDegrees, maxManualCurvatureDegrees);
            }
        }

        private bool TryRaycastFloor(out Vector3 point, out string reason)
        {
            point = Vector3.zero;

            if (!Physics.Raycast(cameraTransform.position, cameraTransform.forward, out RaycastHit hit,
                    maxPointDistance, PlacementLayerMask))
            {
                reason = "ışın menzil içinde hiçbir yüzeye çarpmadı";
                return false;
            }

            if (Vector3.Dot(hit.normal, Vector3.up) <= 0.7f)
            {
                reason = $"'{hit.collider.name}' zemin değil (çok eğik/dik)";
                return false;
            }

            point = hit.point;
            reason = "";
            return true;
        }

        /// <summary>(Stage 13C.10) Picks the point a build-mode click would use for the given end
        /// of the route — first tries to snap directly onto a connection point the player is
        /// simply LOOKING at (ConveyorConnectionFinder.TryFindSnapTargetAlongRay), which is what
        /// makes an elevated point like a machine's Output (typically ~1.45m up, well above any
        /// floor a straight-down-ish look ever reaches) reachable at all; a floor-raycast is
        /// never required for this path, since the point being aimed at may not be anywhere near
        /// the floor. A clear line of sight is still required (HasLineOfSight) so this can never
        /// snap through a wall or another machine standing between the camera and the point —
        /// the ray-proximity check alone has no idea what's solid. Falls back to the pre-13C.10
        /// behavior unchanged (TryRaycastFloor, then a floor-point-proximity snap search) when no
        /// unobstructed ray-reachable candidate exists — every floor-level scenario this project
        /// already had working (open ground, floor-level Input points) keeps working exactly as
        /// before, since those points are already well within range of both searches.</summary>
        private bool TryAcquirePoint(List<IConveyorConnectable> connectables, ConnectionPointKind wantedKind,
            out Vector3 point, out string reason, out ConveyorConnectionPoint? snap, out Vector3 travelDirection)
        {
            point = Vector3.zero;
            reason = "";
            snap = null;
            travelDirection = Vector3.zero;

            if (!IsSnapSuppressed() &&
                ConveyorConnectionFinder.TryFindSnapTargetAlongRay(connectables, cameraTransform.position,
                    cameraTransform.forward, maxPointDistance, wantedKind, snapDistance,
                    out ConveyorConnectionPoint rayMatch, out Vector3 rayTravelDirection) &&
                HasLineOfSight(rayMatch.WorldPosition))
            {
                snap = rayMatch;
                point = rayMatch.WorldPosition;
                travelDirection = rayTravelDirection;
                return true;
            }

            if (!TryRaycastFloor(out point, out reason))
            {
                return false;
            }

            if (!IsSnapSuppressed() &&
                ConveyorConnectionFinder.TryFindSnapTarget(connectables, point, wantedKind, snapDistance,
                    out ConveyorConnectionPoint floorMatch, out Vector3 floorTravelDirection))
            {
                snap = floorMatch;
                point = floorMatch.WorldPosition;
                travelDirection = floorTravelDirection;
            }

            return true;
        }

        /// <summary>(Stage 13C.10) Plain, deliberately permissive line-of-sight check for the
        /// ray-based snap above — stops it from reaching THROUGH a wall or another machine's
        /// body to a point on the far side. 0.1m slack before the target accounts for the
        /// target point sitting essentially ON the surface of its own owner (e.g. a machine's
        /// Output sits right at that machine's body) without that owner's own collider counting
        /// as "something in the way" of reaching its own connection point.</summary>
        private bool HasLineOfSight(Vector3 target)
        {
            Vector3 origin = cameraTransform.position;
            Vector3 offset = target - origin;
            float distance = offset.magnitude;
            if (distance <= 0.1f)
            {
                return true;
            }

            return !Physics.Raycast(origin, offset / distance, distance - 0.1f, PlacementLayerMask);
        }

        private bool CheckNoOverlap() => CheckRouteOverlap(_definition, _currentRoute.Tiles, _startSnap, _endSnap);

        /// <summary>(Stage 13C.5) Took a tile list parameter instead of always reading
        /// _currentRoute.Tiles so the SAME obstacle/machine/wall/other-conveyor/factory-gate
        /// check used for the primary route can also validate an alternative-route candidate
        /// before it's ever offered to the player — one overlap rule, not two.
        ///
        /// Live-discovered gap this signature fixes: a route's first/last tile starts/ends
        /// exactly AT a snapped connection point, which sits essentially inside (or touching)
        /// the EXISTING equipment's own collider (e.g. the belt it's extending from) — without
        /// an exclusion, every snapped build would self-reject as "overlapping" the very thing
        /// it's legitimately connecting to. startIgnore/endIgnore (when supplied) exempt ONLY
        /// that specific owner's collider, and ONLY while checking the first tile (for
        /// startIgnore) or the last tile (for endIgnore) — a route that curves back into the
        /// MIDDLE of that same equipment later is still correctly rejected, since every other
        /// tile gets no exemption at all.</summary>
        private bool CheckNoOverlap(IReadOnlyList<ConveyorCurveTile> tiles, ConveyorConnectionPoint? startIgnore = null,
            ConveyorConnectionPoint? endIgnore = null) => CheckRouteOverlap(_definition, tiles, startIgnore, endIgnore);

        /// <summary>(Stage 13D.3) Promoted to a static, definition-parameterized method so
        /// NetworkConveyorBuildBridge's host-side build validation can run the EXACT SAME
        /// overlap rule a local build already did — never a second, possibly-drifting
        /// reimplementation. Logic itself is unchanged from the pre-13D.3 instance method.</summary>
        public static bool CheckRouteOverlap(ConveyorDefinition definition, IReadOnlyList<ConveyorCurveTile> tiles,
            ConveyorConnectionPoint? startIgnore = null, ConveyorConnectionPoint? endIgnore = null)
        {
            Transform startIgnoreTransform = startIgnore.HasValue && startIgnore.Value.Owner is Component startOwner
                ? startOwner.transform : null;
            Transform endIgnoreTransform = endIgnore.HasValue && endIgnore.Value.Owner is Component endOwner
                ? endOwner.transform : null;

            Collider[] overlapBuffer = new Collider[8];

            for (int tileIndex = 0; tileIndex < tiles.Count; tileIndex++)
            {
                ConveyorCurveTile tile = tiles[tileIndex];
                Vector3 center = (tile.Start + tile.End) / 2f + Vector3.up * (definition.ModuleWidth * 0.1f + OverlapSkin);
                float tileLength = tile.Length;

                Vector3 halfExtents = new(
                    Mathf.Max(0.01f, definition.ModuleWidth * 0.5f - OverlapSkin),
                    Mathf.Max(0.01f, definition.ModuleWidth * 0.1f),
                    Mathf.Max(0.01f, tileLength * 0.5f - OverlapSkin));

                Quaternion rotation = Quaternion.LookRotation(tile.Direction, Vector3.up);

                int count = Physics.OverlapBoxNonAlloc(center, halfExtents, overlapBuffer, rotation,
                    PlacementLayerMask, QueryTriggerInteraction.Ignore);

                // A single-tile route is simultaneously the first AND last tile, so both ignore
                // transforms can apply to it at once — checking only "tileIndex == 0" first would
                // silently drop the end-exclusion whenever there is exactly one tile.
                bool isFirstTile = tileIndex == 0;
                bool isLastTile = tileIndex == tiles.Count - 1;

                for (int i = 0; i < count; i++)
                {
                    Transform hitTransform = overlapBuffer[i].transform;
                    bool ignoredByStart = isFirstTile && startIgnoreTransform != null &&
                        (hitTransform == startIgnoreTransform || hitTransform.IsChildOf(startIgnoreTransform));
                    bool ignoredByEnd = isLastTile && endIgnoreTransform != null &&
                        (hitTransform == endIgnoreTransform || hitTransform.IsChildOf(endIgnoreTransform));
                    if (ignoredByStart || ignoredByEnd)
                    {
                        continue;
                    }

                    return false;
                }
            }

            return true;
        }

        private void BuildPreview()
        {
            EnsureTilePreviewCount(_currentRoute.Tiles.Count);
            EnsureDirectionMarkerCount(_currentRoute.Tiles.Count);

            while (_previewMeshCache.Count < _tilePreviews.Count)
            {
                _previewMeshCache.Add((new Vector3(float.NaN, float.NaN, float.NaN), Vector3.zero));
            }

            for (int i = 0; i < _currentRoute.Tiles.Count; i++)
            {
                ConveyorCurveTile tile = _currentRoute.Tiles[i];
                GameObject preview = _tilePreviews[i];
                preview.SetActive(true);

                // (Stage 13C.7, Section 6: "önizleme... gerçek konveyör geometrisi ile aynı
                // rota verisini kullanmalı") Same CenterlineSamples + mesh builder the real
                // placed module uses, not a second approximation — the hologram IS what will
                // actually be built, not a different-looking stand-in for it.
                if (tile.CenterlineSamples != null && tile.CenterlineSamples.Count >= 2)
                {
                    preview.transform.position = tile.Start;
                    preview.transform.rotation = Quaternion.identity;
                    preview.transform.localScale = Vector3.one;

                    (Vector3 cachedStart, Vector3 cachedEnd) = _previewMeshCache[i];
                    if (cachedStart != tile.Start || cachedEnd != tile.End)
                    {
                        if (AssignDynamicBeltMesh(preview.transform, tile.CenterlineSamples, _definition.ModuleWidth,
                                _definition.ModuleWidth * 0.2f, tile.CenterlineTangents))
                        {
                            _previewMeshCache[i] = (tile.Start, tile.End);
                        }
                    }
                }
                else
                {
                    preview.transform.position = (tile.Start + tile.End) / 2f + Vector3.up * (_definition.ModuleWidth * 0.1f);
                    preview.transform.rotation = Quaternion.LookRotation(tile.Direction, Vector3.up);
                    preview.transform.localScale = new Vector3(_definition.ModuleWidth, _definition.ModuleWidth * 0.2f, tile.Length);
                }

                // Offset toward this tile's End (not its center) so the marker itself reads as
                // "leading" in the direction of travel, without needing a custom arrow mesh.
                GameObject marker = _directionMarkers[i];
                marker.SetActive(true);
                marker.transform.position = Vector3.Lerp(tile.Start, tile.End, 0.8f) + Vector3.up * (_definition.ModuleWidth * 0.35f);
                marker.transform.rotation = Quaternion.LookRotation(tile.Direction, Vector3.up);
                float markerSize = Mathf.Min(_definition.ModuleWidth * 0.6f, tile.Length * 0.3f);
                marker.transform.localScale = new Vector3(markerSize, markerSize * 0.4f, markerSize);
            }
        }

        private void EnsureTilePreviewCount(int count)
        {
            while (_tilePreviews.Count < count)
            {
                _tilePreviews.Add(CreateGhostBox());
            }

            for (int i = count; i < _tilePreviews.Count; i++)
            {
                _tilePreviews[i].SetActive(false);
            }
        }

        private void EnsureDirectionMarkerCount(int count)
        {
            if (_directionMarkerMaterial == null)
            {
                _directionMarkerMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit"))
                {
                    color = new Color(1f, 0.85f, 0.1f),
                };
            }

            while (_directionMarkers.Count < count)
            {
                GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                go.name = "ConveyorDirectionMarker";
                Collider collider = go.GetComponent<Collider>();
                if (collider != null)
                {
                    Destroy(collider);
                }

                go.layer = 2; // Ignore Raycast — see PlacementLayerMask.
                go.GetComponent<Renderer>().sharedMaterial = _directionMarkerMaterial;
                _directionMarkers.Add(go);
            }

            for (int i = count; i < _directionMarkers.Count; i++)
            {
                _directionMarkers[i].SetActive(false);
            }
        }

        private GameObject CreateGhostBox()
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = "ConveyorPlacementPreview";
            Collider collider = go.GetComponent<Collider>();
            if (collider != null)
            {
                Destroy(collider);
            }

            go.layer = 2; // Ignore Raycast — see PlacementLayerMask.
            return go;
        }

        private void ApplyPreviewMaterial(bool valid)
        {
            Material material = valid ? validPreviewMaterial : invalidPreviewMaterial;
            if (material == null)
            {
                return;
            }

            foreach (GameObject preview in _tilePreviews)
            {
                if (preview.activeSelf)
                {
                    preview.GetComponent<Renderer>().sharedMaterial = material;
                }
            }
        }

        private void ClearPreview()
        {
            foreach (GameObject preview in _tilePreviews)
            {
                preview.SetActive(false);
            }

            foreach (GameObject marker in _directionMarkers)
            {
                marker.SetActive(false);
            }

            _alternativeRoute = null;
            ClearAlternativePreview();
        }

        private void SetValidity(bool valid, string reason)
        {
            if (!debugLogging || reason == _lastLoggedReason)
            {
                return;
            }

            _lastLoggedReason = reason;
            Debug.Log($"[Shiftworks] Konveyör inşası: {(valid ? "geçerli" : reason)}");
        }

        private void ShowStatus(string message)
        {
            promptUI?.Show(message);
        }

        private void ConfirmPlacement()
        {
            // (Stage 13C.5) Full re-validation right before spending, not just the cycle check
            // 13C.3 added — collision and balance are re-asked against the CURRENT scene state
            // one more time too, never just trusted from the frame that computed the preview
            // (ground/distance/turn-radius can't change between frames without the player
            // moving the cursor, which would have already recomputed _currentRoute itself).
            if (!CheckNoOverlap(_currentRoute.Tiles, _startSnap, _endSnap))
            {
                ShowStatus("Çakışma: güzergâh üzerinde bir engel var!");
                return;
            }

            if (_startSnap.HasValue && _endSnap.HasValue &&
                ConveyorConnectionFinder.WouldCreateCycle(ConveyorConnectionFinder.FindAllInScene(), _startSnap.Value.Owner, _endSnap.Value.Owner))
            {
                ShowStatus("Geçersiz bağlantı: bu hat sonsuz bir taşıma döngüsü oluşturur!");
                return;
            }

            // (Stage 13D.3) When a build bridge exists (multiplayer active), the real spend+build
            // is always routed through it — including for the host, whose own request executes
            // synchronously inside RequestBuild (see NetworkConveyorBuildBridge) rather than here,
            // so every build goes through exactly one code path regardless of who asked for it.
            // Single-player (bridge == null) falls through to the untouched pre-13D.3 behavior.
            NetworkConveyorBuildBridge bridge = NetworkConveyorBuildBridge.Instance;
            if (bridge != null)
            {
                Vector3 endPoint = _currentRoute.Tiles[_currentRoute.Tiles.Count - 1].End;
                var request = new ConveyorBuildRequest
                {
                    StartPoint = _startPoint,
                    EndPoint = endPoint,
                    ManualCurvatureDegrees = _manualCurvatureDegrees,
                    ConveyorId = _definition.ConveyorId,
                };

                bridge.RequestBuild(request, (success, failReason) =>
                    ShowStatus(success ? "Konveyör hattı host tarafından onaylandı." : $"İnşa reddedildi: {failReason}"));

                Debug.Log($"[Shiftworks] Konveyör inşa isteği host'a gönderildi: start={_startPoint}, end={endPoint}.");
                EndBuildMode();
                return;
            }

            if (!_economyManager.TrySpend(_currentCost))
            {
                // Balance changed between the live check above and this frame (e.g. another
                // system spent it) — refuse cleanly, no objects created, nothing lost.
                ShowStatus("Yetersiz bakiye!");
                return;
            }

            BuildAndWireChain(_currentRoute.Tiles, _currentCost);

            Debug.Log($"[Shiftworks] Konveyör hattı yerleştirildi: uzunluk={_currentRoute.TotalLength:0.0}m, maliyet={_currentCost}$, " +
                $"başlangıçSnap={(_startSnap.HasValue ? _startSnap.Value.Owner.name : "yok")}, bitişSnap={(_endSnap.HasValue ? _endSnap.Value.Owner.name : "yok")}.");
            EndBuildMode();
        }

        /// <summary>(Stage 13C.5, Decision 5) Builds the player-approved ALTERNATIVE route
        /// instead of the primary one — only ever reachable via the dedicated Tab key (never
        /// the normal left-click), so an alternative is never built without the player having
        /// explicitly seen and approved its own distinct preview first. Re-validates
        /// everything fresh, exactly like ConfirmPlacement, since the alternative was computed
        /// on a possibly-earlier frame.</summary>
        private void ConfirmAlternativePlacement()
        {
            if (!_alternativeRoute.HasValue)
            {
                return;
            }

            ConveyorCurveRouteResult alternative = _alternativeRoute.Value;
            int alternativeCost = Mathf.RoundToInt(_definition.ComputeCost(alternative.TotalLength));

            if (!CheckNoOverlap(alternative.Tiles, _startSnap, _endSnap))
            {
                ShowStatus("Çakışma: alternatif rota artık geçersiz (sahne değişti)!");
                _alternativeRoute = null;
                ClearAlternativePreview();
                return;
            }

            if (_startSnap.HasValue && _endSnap.HasValue &&
                ConveyorConnectionFinder.WouldCreateCycle(ConveyorConnectionFinder.FindAllInScene(), _startSnap.Value.Owner, _endSnap.Value.Owner))
            {
                ShowStatus("Geçersiz bağlantı: bu hat sonsuz bir taşıma döngüsü oluşturur!");
                return;
            }

            // (Stage 13D.3, documented scope cut) The alternative route is a two-leg detour via
            // a waypoint — networking it would mean additionally transmitting and re-validating
            // that waypoint, which this stage doesn't implement. A remote client is refused
            // outright with a clear reason; the HOST may still build one locally exactly like
            // single-player, and that result IS still pushed to every other client (see
            // NetworkConveyorBuildBridge.HostBuildChainAndSync) — only the remote-client REQUEST
            // path is left undone, not the sync.
            NetworkConveyorBuildBridge bridge = NetworkConveyorBuildBridge.Instance;
            if (bridge != null && !bridge.IsServer)
            {
                ShowStatus("Alternatif rota şu an çok oyunculu modda sadece host tarafından inşa edilebilir.");
                return;
            }

            if (!_economyManager.TrySpend(alternativeCost))
            {
                ShowStatus($"Yetersiz bakiye (alternatif rota için gerekli: {alternativeCost} $)!");
                return;
            }

            if (bridge != null)
            {
                bridge.HostBuildChainAndSync(_definition, alternative.Tiles, alternativeCost, _startSnap, _endSnap);
            }
            else
            {
                BuildAndWireChain(alternative.Tiles, alternativeCost);
            }

            Debug.Log($"[Shiftworks] Alternatif konveyör rotası yerleştirildi: uzunluk={alternative.TotalLength:0.0}m, maliyet={alternativeCost}$, " +
                $"başlangıçSnap={(_startSnap.HasValue ? _startSnap.Value.Owner.name : "yok")}, bitişSnap={(_endSnap.HasValue ? _endSnap.Value.Owner.name : "yok")}.");
            EndBuildMode();
        }

        /// <summary>Shared by ConfirmPlacement and ConfirmAlternativePlacement — instantiates
        /// every tile as a real chained ConveyorSegment and wires it to whatever existing
        /// equipment either end snapped onto, exactly the same way regardless of which route
        /// (primary or alternative) supplied the tile list.
        ///
        /// (Stage 13D.1, EK-3) chargedTotal is whatever TrySpend already took from the
        /// player's balance for this exact build (never recomputed here) — each tile's own
        /// PurchaseCost is apportioned from that ALREADY-ROUNDED total via
        /// ConveyorCostApportionment, so the per-tile costs always sum back to exactly what
        /// was charged, no matter how many tiles the route has.</summary>
        private void BuildAndWireChain(IReadOnlyList<ConveyorCurveTile> tiles, int chargedTotal) =>
            BuildChain(_definition, tiles, chargedTotal, _startSnap, _endSnap, out _);

        /// <summary>(Stage 13D.3) Promoted to a static, fully-parameterized method so
        /// NetworkConveyorBuildBridge's host-side execution can build the REAL chain through
        /// this exact same code — never a second build path. Returns every segment it created,
        /// in chain order, so the caller can network-sync each one (single-player callers simply
        /// ignore the return value, exactly as before this stage).</summary>
        public static List<ConveyorSegment> BuildChain(ConveyorDefinition definition, IReadOnlyList<ConveyorCurveTile> tiles,
            int chargedTotal, ConveyorConnectionPoint? startSnap, ConveyorConnectionPoint? endSnap, out string lineId)
        {
            lineId = System.Guid.NewGuid().ToString("N");

            var tileLengths = new List<float>(tiles.Count);
            foreach (ConveyorCurveTile tile in tiles)
            {
                tileLengths.Add(tile.Length);
            }

            int[] tileCosts = ConveyorCostApportionment.Apportion(tileLengths, chargedTotal);

            var created = new List<ConveyorSegment>(tiles.Count);
            ConveyorSegment firstSegment = null;
            ConveyorSegment previous = null;
            int index = 0;

            // (Stage 13D.7) A multi-tile chain creates its segments ONE AT A TIME — if tile N
            // throws (Instantiate/mesh-build failure), tiles 1..N-1 already exist as real,
            // fully-formed GameObjects that the caller's own exception handler has no reference
            // to (this method never returns on an exception, so `created` is lost). Destroying
            // them here, before rethrowing, means nothing is ever orphaned: this runs BEFORE the
            // "touch existing equipment" step below, so there is never partially-mutated
            // existing-equipment wiring to also undo.
            try
            {
                foreach (ConveyorCurveTile tile in tiles)
                {
                    ConveyorSegment segment = PlaceModule(definition, tile, lineId, tileCosts[index]);
                    index++;
                    created.Add(segment);
                    firstSegment ??= segment;

                    if (previous != null)
                    {
                        previous.SetNextReceiver(segment);
                    }

                    previous = segment;
                }
            }
            catch
            {
                foreach (ConveyorSegment segment in created)
                {
                    if (segment != null)
                    {
                        Object.Destroy(segment.gameObject);
                    }
                }

                throw;
            }

            // (Stage 13C.2) Smart connections — only now, after every tile exists and is
            // chained, do we touch the EXISTING equipment this line snapped onto; a cancelled/
            // failed build never gets this far, so an existing machine/feeder/segment's wiring
            // is never half-changed.
            if (startSnap.HasValue)
            {
                WireExistingOutputTo(startSnap.Value.Owner, firstSegment);
            }

            if (endSnap.HasValue && endSnap.Value.Owner is MonoBehaviour endTarget)
            {
                previous.SetNextReceiver(endTarget);
            }

            return created;
        }

        /// <summary>(Stage 13C.5, Decision 5) Bounded, deterministic detour search — tries a
        /// fixed, ordered list of sideways offsets (see AlternativeOffsetMultiples) from the
        /// route's midpoint, composing TWO ConveyorCurveCalculator legs (start→waypoint,
        /// waypoint→end) per candidate. The first candidate where BOTH legs are geometrically
        /// valid (turn radius, max length) AND the combined tile set clears the exact same
        /// overlap check the primary route uses wins — same obstacle layout always produces
        /// the same suggestion, never a random one.</summary>
        private bool TryComputeAlternativeRoute(Vector3 start, Vector3? startTangent, Vector3 end, Vector3? endTangent)
        {
            _alternativeRoute = null;

            Vector3 chord = end - start;
            float chordLength = chord.magnitude;
            if (chordLength < 0.0001f)
            {
                return false;
            }

            Vector3 side = Vector3.Cross(Vector3.up, chord / chordLength);
            if (side.sqrMagnitude < 0.0001f)
            {
                return false;
            }

            side.Normalize();
            Vector3 midpoint = (start + end) / 2f;

            foreach (float multiple in AlternativeOffsetMultiples)
            {
                Vector3 waypoint = midpoint + side * (_definition.ModuleWidth * multiple);

                ConveyorCurveRouteResult legA = ConveyorCurveCalculator.Calculate(start, startTangent, waypoint, null,
                    _definition.ModuleLength, maxRouteLength, _definition.MinTurnRadius);
                if (!legA.IsValid)
                {
                    continue;
                }

                ConveyorCurveRouteResult legB = ConveyorCurveCalculator.Calculate(waypoint, null, end, endTangent,
                    _definition.ModuleLength, maxRouteLength, _definition.MinTurnRadius);
                if (!legB.IsValid)
                {
                    continue;
                }

                float combinedLength = legA.TotalLength + legB.TotalLength;
                if (maxRouteLength > 0f && combinedLength > maxRouteLength)
                {
                    continue;
                }

                _alternativeTileScratch.Clear();
                _alternativeTileScratch.AddRange(legA.Tiles);
                _alternativeTileScratch.AddRange(legB.Tiles);

                if (!CheckNoOverlap(_alternativeTileScratch, _startSnap, _endSnap))
                {
                    continue;
                }

                _alternativeRoute = ConveyorCurveRouteResult.Valid(ConveyorCurveCalculator.RoundLength(combinedLength),
                    new List<ConveyorCurveTile>(_alternativeTileScratch));
                return true;
            }

            return false;
        }

        private void EnsureAlternativePreviewCount(int count)
        {
            while (_alternativePreviews.Count < count)
            {
                _alternativePreviews.Add(CreateGhostBox());
            }

            for (int i = count; i < _alternativePreviews.Count; i++)
            {
                _alternativePreviews[i].SetActive(false);
            }
        }

        private void BuildAlternativePreview()
        {
            if (!_alternativeRoute.HasValue)
            {
                return;
            }

            if (_alternativePreviewMaterial == null)
            {
                _alternativePreviewMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit"))
                {
                    color = new Color(0.2f, 0.6f, 1f, 0.85f),
                };
            }

            IReadOnlyList<ConveyorCurveTile> tiles = _alternativeRoute.Value.Tiles;
            EnsureAlternativePreviewCount(tiles.Count);

            for (int i = 0; i < tiles.Count; i++)
            {
                ConveyorCurveTile tile = tiles[i];
                GameObject preview = _alternativePreviews[i];
                preview.SetActive(true);
                preview.transform.position = (tile.Start + tile.End) / 2f + Vector3.up * (_definition.ModuleWidth * 0.12f);
                preview.transform.rotation = Quaternion.LookRotation(tile.Direction, Vector3.up);
                preview.transform.localScale = new Vector3(_definition.ModuleWidth * 0.8f, _definition.ModuleWidth * 0.16f, tile.Length);
                preview.GetComponent<Renderer>().sharedMaterial = _alternativePreviewMaterial;
            }
        }

        private void ClearAlternativePreview()
        {
            foreach (GameObject preview in _alternativePreviews)
            {
                preview.SetActive(false);
            }
        }

        /// <summary>(Stage 13C.2) Dispatches to whichever concrete type actually owns a snapped
        /// Output point — every type that can ever offer one (ConveyorSegment, MachineController,
        /// RawMaterialFeeder) already has its own SetNextReceiver/SetOutputReceiver setter with
        /// the exact same shape, so this is pure dispatch, no new wiring logic.</summary>
        private static void WireExistingOutputTo(Object owner, ConveyorSegment target)
        {
            switch (owner)
            {
                case ConveyorSegment segment:
                    segment.SetNextReceiver(target);
                    break;
                case Shiftworks.Machines.MachineController machine:
                    machine.SetOutputReceiver(target);
                    break;
                case RawMaterialFeeder feeder:
                    feeder.SetOutputReceiver(target);
                    break;
            }
        }

        /// <summary>(Stage 13C.7) Root is instantiated at the tile's own start, facing the
        /// tile's own chord direction, but — unlike the pre-13C.7 version — is never scaled:
        /// StartPoint/EndPoint are set directly to the tile's real world Start/End instead of
        /// relying on a stretched localScale to carry them there, which sidesteps the
        /// non-uniform-scale bookkeeping a curved BeltVisual mesh would otherwise inherit.
        /// BeltVisual gets the new seamless dynamic mesh (ConveyorBeltMeshBuilder, built from
        /// the SAME CenterlineSamples ConveyorCurveCalculator already produced — see that
        /// class's doc for why this removes the Stage 13C joint-gap defect) with its own local
        /// transform reset to identity so the mesh's vertices are its only shape; its
        /// BoxCollider is resized to the exact same world-space bounds the old scaled box had
        /// (Stage 13C.7 Section 6: keep the existing collider infrastructure, just re-expressed
        /// explicitly instead of via an inherited scale). AnimateMarkers() re-Lerps the two
        /// flow markers from startPoint/endPoint every frame regardless, so their prefab-
        /// default starting position is never read before being overwritten — no change
        /// needed there.</summary>
        private ConveyorSegment PlaceModule(ConveyorCurveTile tile, string lineId, int cost) =>
            PlaceModule(_definition, tile, lineId, cost);

        /// <summary>(Stage 13D.3) Promoted to static + definition-parameterized, same reason as
        /// BuildChain/CheckRouteOverlap above — NetworkConveyorBuildBridge's host-side execution
        /// creates the real GameObjects through this exact method, never a second copy of it.</summary>
        public static ConveyorSegment PlaceModule(ConveyorDefinition definition, ConveyorCurveTile tile, string lineId, int cost)
        {
            GameObject instance = Object.Instantiate(definition.ModulePrefab, tile.Start, Quaternion.LookRotation(tile.Direction, Vector3.up));
            float tileLength = tile.Length;

            Transform startPointT = instance.transform.Find("StartPoint");
            Transform endPointT = instance.transform.Find("EndPoint");
            if (startPointT != null) startPointT.position = tile.Start;
            if (endPointT != null) endPointT.position = tile.End;

            Transform beltVisual = instance.transform.Find("BeltVisual");
            bool dynamicMeshApplied = false;
            if (beltVisual != null && tile.CenterlineSamples != null && tile.CenterlineSamples.Count >= 2)
            {
                float beltHeight = beltVisual.localScale.y;
                beltVisual.localPosition = Vector3.zero;
                beltVisual.localRotation = Quaternion.identity;
                beltVisual.localScale = Vector3.one;

                if (AssignDynamicBeltMesh(beltVisual, tile.CenterlineSamples, definition.ModuleWidth, beltHeight, tile.CenterlineTangents))
                {
                    dynamicMeshApplied = true;
                    BoxCollider box = beltVisual.GetComponent<BoxCollider>();
                    if (box != null)
                    {
                        box.center = new Vector3(0f, 0f, tileLength * 0.5f);
                        box.size = new Vector3(definition.ModuleWidth, beltHeight, tileLength);
                    }
                }
            }

            if (!dynamicMeshApplied)
            {
                // Fallback (no curve-sample data — shouldn't happen via the normal build flow,
                // kept only as a defensive path): original straight-stretched-box behavior.
                float scaleZ = definition.ModuleLength > 0.0001f ? tileLength / definition.ModuleLength : 1f;
                Vector3 scale = instance.transform.localScale;
                scale.z *= scaleZ;
                instance.transform.localScale = scale;
            }

            ConveyorSegment segment = instance.GetComponent<ConveyorSegment>();
            if (segment == null)
            {
                // (Stage 13D.7) Without this, a misconfigured ModulePrefab (passes
                // ConveyorDefinition.IsValid — that only checks modulePrefab != null, not its
                // component makeup) would leave THIS Instantiate'd GameObject orphaned even from
                // BuildChain's own partial-chain rollback: the exception would happen here,
                // before this method ever returns, so the broken instance never reaches
                // BuildChain's `created` list for that rollback to find. Destroying it here, at
                // the exact point of failure, means nothing is ever orphaned regardless of which
                // tile in the chain hits this.
                Object.Destroy(instance);
                throw new System.InvalidOperationException(
                    $"Konveyör modül prefabında ConveyorSegment bileşeni yok: '{definition.ModulePrefab.name}'.");
            }

            segment.MarkAsPlayerPlaced(System.Guid.NewGuid().ToString("N"), definition.ConveyorId, lineId, cost, definition.PowerPerMeterKw);
            return segment;
        }

        /// <summary>(Stage 13C.7) Shared by the real placed module and the hologram preview —
        /// converts world-space centerline samples into meshTransform's own local space and
        /// hands them to the pure ConveyorBeltMeshBuilder. Returns false (and touches nothing)
        /// if there's no MeshFilter to assign to or the builder refuses degenerate input.
        ///
        /// (Section 7: no leaked runtime mesh resources across repeated build/cancel cycles)
        /// The hologram's ghost boxes are a long-lived pool (EnsureTilePreviewCount never
        /// destroys one) whose mesh gets reassigned every time its tile's geometry actually
        /// changes while aiming — so the PREVIOUS dynamically-built mesh (tagged by name, see
        /// ConveyorBeltMeshBuilder) is explicitly destroyed right before the new one replaces
        /// it, instead of only being dropped for the GC to eventually reclaim. A real placed
        /// module's BeltVisual only ever gets this called once (at placement), so there is
        /// nothing to destroy there — this still runs the same check for free.</summary>
        private static bool AssignDynamicBeltMesh(Transform meshTransform, IReadOnlyList<Vector3> worldSamples, float width, float height,
            IReadOnlyList<Vector3> worldTangents = null)
        {
            MeshFilter filter = meshTransform.GetComponent<MeshFilter>();
            if (filter == null)
            {
                return false;
            }

            Vector3[] local = new Vector3[worldSamples.Count];
            for (int i = 0; i < worldSamples.Count; i++)
            {
                local[i] = meshTransform.InverseTransformPoint(worldSamples[i]);
            }

            Vector3[] localTangents = null;
            if (worldTangents != null && worldTangents.Count == worldSamples.Count)
            {
                localTangents = new Vector3[worldTangents.Count];
                for (int i = 0; i < worldTangents.Count; i++)
                {
                    localTangents[i] = meshTransform.InverseTransformDirection(worldTangents[i]);
                }
            }

            Mesh mesh = ConveyorBeltMeshBuilder.Build(local, width, height, localTangents);
            if (mesh == null)
            {
                return false;
            }

            Mesh previous = filter.sharedMesh;
            filter.sharedMesh = mesh;
            if (previous != null && previous.name == "ConveyorBeltMesh")
            {
                Destroy(previous);
            }

            return true;
        }

        private void CancelBuildMode()
        {
            Debug.Log("[Shiftworks] Konveyör inşa modu iptal edildi, para/nesne değişimi yok.");
            EndBuildMode();
        }

        private void EndBuildMode()
        {
            ClearPreview();
            promptUI?.Hide();
            _state = BuildState.Inactive;
            _startSnap = null;
            _endSnap = null;
            _playerInteractor.SetPlacementModeActive(false);
        }
    }
}
