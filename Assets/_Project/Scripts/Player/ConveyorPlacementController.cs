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
    /// (Stage 13B) Drives the two-click "pick start, pick end" hybrid conveyor build mode:
    /// a hologram preview (one box per straight run either side of an optional single 90°
    /// corner, colored green/red exactly like MachinePlacementController's ghost) follows the
    /// cursor, showing the route ConveyorRouteCalculator would build plus its total length
    /// and cost. Movement/look stay fully active throughout (same reasoning as
    /// MachinePlacementController) — only PlayerInteractor's own E/G/left-click handling is
    /// suspended for the duration.
    ///
    /// Route math itself lives in ConveyorRouteCalculator (pure, EditMode-tested); this class
    /// only adds the parts that genuinely need a live scene: floor/distance raycasts for each
    /// clicked point, an overlap check per tiled module box, and the balance check against
    /// EconomyManager — then, on confirm, spends once and instantiates the real tiled
    /// ConveyorSegment chain (each tile a real working segment, wired to the next via
    /// ConveyorSegment.SetNextReceiver — no corner-turning behavior yet, see
    /// ConveyorModuleType.Corner90's own doc comment; that is Stage 13C's job).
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
        [SerializeField] private Material validPreviewMaterial;
        [SerializeField] private Material invalidPreviewMaterial;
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
        private readonly List<GameObject> _runPreviews = new();
        private GameObject _cornerPreview;
        private ConveyorRouteResult _currentRoute;
        private bool _currentPointValid;
        private bool _currentRouteFullyValid;
        private int _currentCost;
        private string _lastLoggedReason = "";
        private readonly Collider[] _overlapBuffer = new Collider[8];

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

            NetworkEconomyBridge bridge = NetworkEconomyBridge.Instance;
            if (bridge != null && !bridge.IsServer)
            {
                if (promptUI != null)
                {
                    promptUI.Show("Konveyör inşası şu an sadece host tarafından kullanılabilir.");
                }

                return;
            }

            if (!definition.IsValid(out string reason))
            {
                Debug.LogError($"[Shiftworks] Konveyör inşa modu başlatılamadı: {reason}");
                return;
            }

            _definition = definition;
            _economyManager = economyManager;
            _lastLoggedReason = "";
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
            bool hitFloor = TryRaycastFloor(out Vector3 point, out string reason);
            _currentPointValid = hitFloor;

            if (promptUI != null)
            {
                promptUI.Show(hitFloor
                    ? "Başlangıç noktası için Sol Tık  |  Esc: İptal"
                    : $"Başlangıç noktası seçilemiyor: {reason}  |  Esc: İptal");
            }

            if (hitFloor && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                _startPoint = point;
                _state = BuildState.SelectingEnd;
            }
        }

        private void UpdateSelectingEnd()
        {
            bool hitFloor = TryRaycastFloor(out Vector3 point, out string floorReason);

            if (!hitFloor)
            {
                ClearPreview();
                SetValidity(false, floorReason);
                if (promptUI != null)
                {
                    promptUI.Show($"Bitiş noktası seçilemiyor: {floorReason}  |  Esc: İptal");
                }

                return;
            }

            _currentRoute = ConveyorRouteCalculator.Calculate(_startPoint, point, _definition.ModuleLength, maxRouteLength);

            if (!_currentRoute.IsValid)
            {
                ClearPreview();
                SetValidity(false, _currentRoute.InvalidReason);
                ShowStatus(_currentRoute.InvalidReason);
                return;
            }

            BuildPreview();

            bool overlapOk = CheckNoOverlap();
            _currentCost = Mathf.CeilToInt(_definition.ComputeCost(_currentRoute.TotalLength));
            bool balanceOk = _economyManager.Balance >= _currentCost;

            string invalidReason = !overlapOk ? "Çakışma: güzergâh üzerinde bir engel var" :
                !balanceOk ? $"Yetersiz bakiye (gerekli: {_currentCost} $)" : "";

            _currentRouteFullyValid = overlapOk && balanceOk;
            SetValidity(_currentRouteFullyValid, invalidReason);
            ApplyPreviewMaterial(_currentRouteFullyValid);

            ShowStatus(_currentRouteFullyValid
                ? $"Uzunluk: {_currentRoute.TotalLength:0.0}m  |  Maliyet: {_currentCost} $  |  Sol Tık: Yerleştir  |  Esc: İptal"
                : $"{invalidReason}  |  Uzunluk: {_currentRoute.TotalLength:0.0}m  |  Maliyet: {_currentCost} $  |  Esc: İptal");

            if (_currentRouteFullyValid && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                ConfirmPlacement();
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

        private bool CheckNoOverlap()
        {
            foreach (ConveyorRouteRun run in _currentRoute.Runs)
            {
                for (int i = 0; i < run.ModuleCount; i++)
                {
                    Vector3 tileStart = run.TileStart(i);
                    Vector3 tileEnd = run.TileEnd(i);
                    Vector3 center = (tileStart + tileEnd) / 2f + Vector3.up * (_definition.ModuleWidth * 0.1f + OverlapSkin);
                    float tileLength = Vector3.Distance(tileStart, tileEnd);

                    Vector3 halfExtents = new(
                        Mathf.Max(0.01f, _definition.ModuleWidth * 0.5f - OverlapSkin),
                        Mathf.Max(0.01f, _definition.ModuleWidth * 0.1f),
                        Mathf.Max(0.01f, tileLength * 0.5f - OverlapSkin));

                    Quaternion rotation = Quaternion.LookRotation(run.Direction, Vector3.up);

                    int count = Physics.OverlapBoxNonAlloc(center, halfExtents, _overlapBuffer, rotation,
                        PlacementLayerMask, QueryTriggerInteraction.Ignore);

                    if (count > 0)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        private void BuildPreview()
        {
            EnsureRunPreviewCount(_currentRoute.Runs.Count);

            for (int i = 0; i < _currentRoute.Runs.Count; i++)
            {
                ConveyorRouteRun run = _currentRoute.Runs[i];
                GameObject preview = _runPreviews[i];
                preview.SetActive(true);
                preview.transform.position = (run.Start + run.End) / 2f + Vector3.up * (_definition.ModuleWidth * 0.1f);
                preview.transform.rotation = Quaternion.LookRotation(run.Direction, Vector3.up);
                preview.transform.localScale = new Vector3(_definition.ModuleWidth, _definition.ModuleWidth * 0.2f, run.Length);
            }

            if (_currentRoute.HasCorner)
            {
                if (_cornerPreview == null)
                {
                    _cornerPreview = CreateGhostBox();
                }

                _cornerPreview.SetActive(true);
                _cornerPreview.transform.position = _currentRoute.CornerPoint + Vector3.up * (_definition.ModuleWidth * 0.1f);
                _cornerPreview.transform.rotation = Quaternion.identity;
                _cornerPreview.transform.localScale = Vector3.one * _definition.ModuleWidth;
            }
            else if (_cornerPreview != null)
            {
                _cornerPreview.SetActive(false);
            }
        }

        private void EnsureRunPreviewCount(int count)
        {
            while (_runPreviews.Count < count)
            {
                _runPreviews.Add(CreateGhostBox());
            }

            for (int i = count; i < _runPreviews.Count; i++)
            {
                _runPreviews[i].SetActive(false);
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

            foreach (GameObject preview in _runPreviews)
            {
                if (preview.activeSelf)
                {
                    preview.GetComponent<Renderer>().sharedMaterial = material;
                }
            }

            if (_cornerPreview != null && _cornerPreview.activeSelf)
            {
                _cornerPreview.GetComponent<Renderer>().sharedMaterial = material;
            }
        }

        private void ClearPreview()
        {
            foreach (GameObject preview in _runPreviews)
            {
                preview.SetActive(false);
            }

            if (_cornerPreview != null)
            {
                _cornerPreview.SetActive(false);
            }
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
            if (!_economyManager.TrySpend(_currentCost))
            {
                // Balance changed between the live check above and this frame (e.g. another
                // system spent it) — refuse cleanly, no objects created, nothing lost.
                ShowStatus("Yetersiz bakiye!");
                return;
            }

            string lineId = System.Guid.NewGuid().ToString("N");
            ConveyorSegment previousInRun = null;

            foreach (ConveyorRouteRun run in _currentRoute.Runs)
            {
                for (int i = 0; i < run.ModuleCount; i++)
                {
                    Vector3 tileStart = run.TileStart(i);
                    Vector3 tileEnd = run.TileEnd(i);
                    ConveyorSegment segment = PlaceModule(tileStart, tileEnd, run.Direction, lineId);

                    if (previousInRun != null)
                    {
                        previousInRun.SetNextReceiver(segment);
                    }

                    previousInRun = segment;
                }
            }

            if (_currentRoute.HasCorner && cornerVisualPrefab != null)
            {
                Instantiate(cornerVisualPrefab, _currentRoute.CornerPoint, Quaternion.identity);
            }

            Debug.Log($"[Shiftworks] Konveyör hattı yerleştirildi: uzunluk={_currentRoute.TotalLength:0.0}m, maliyet={_currentCost}$, lineId={lineId}.");
            EndBuildMode();
        }

        private ConveyorSegment PlaceModule(Vector3 tileStart, Vector3 tileEnd, Vector3 direction, string lineId)
        {
            GameObject instance = Instantiate(_definition.ModulePrefab, tileStart, Quaternion.LookRotation(direction, Vector3.up));
            float tileLength = Vector3.Distance(tileStart, tileEnd);
            float scaleZ = _definition.ModuleLength > 0.0001f ? tileLength / _definition.ModuleLength : 1f;
            Vector3 scale = instance.transform.localScale;
            scale.z *= scaleZ;
            instance.transform.localScale = scale;

            ConveyorSegment segment = instance.GetComponent<ConveyorSegment>();
            float cost = _definition.ComputeCost(tileLength);
            segment.MarkAsPlayerPlaced(System.Guid.NewGuid().ToString("N"), _definition.ConveyorId, lineId, cost);
            return segment;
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
            _playerInteractor.SetPlacementModeActive(false);
        }
    }
}
