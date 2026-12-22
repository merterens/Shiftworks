using System.Collections.Generic;
using Shiftworks.Conveyors;
using Shiftworks.Economy;
using Shiftworks.Machines;
using Shiftworks.Multiplayer;
using Shiftworks.UI;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Shiftworks.Player
{
    /// <summary>
    /// (Stage 13D.1) Removal mode's counterpart to ConveyorPlacementController — F locks onto
    /// whatever real, already-built ConveyorSegment the player is looking at and enters
    /// removal mode for it; Tab toggles between removing just that one segment or the whole
    /// ORIGINAL build group it was constructed as part of (OriginalBuildId, not the possibly-
    /// already-split LineId — see ConveyorSegment.OriginalBuildId's own doc); left-click
    /// confirms; Esc cancels with zero side effects. Movement/look stay active throughout,
    /// same reasoning as ConveyorPlacementController/MachinePlacementController — only
    /// PlayerInteractor's own E/G/left-click handling is suspended for the duration, via the
    /// exact same IsInputSuspended flag build mode already uses (so the two modes are
    /// structurally mutually exclusive: whichever enters first blocks the other's own entry
    /// check, which lives in each mode's own Update() and bails out while
    /// PlayerInteractor.IsInputSuspended is already true).
    ///
    /// Safety gate (Stage 13D.2 — the Stage 13D.1 "refuse any occupied selection outright"
    /// placeholder is now LIFTED, since the safe-removal infrastructure it was waiting on is
    /// complete): an occupied segment is now actually removable — ConveyorSegment.
    /// ReleaseOccupantForRemoval() physically drops its item back to normal, player-pickable
    /// physics exactly where it sits (reusing Stage 13C.9's CarryableItem.ReleaseFromDeadEnd,
    /// never deleting/teleporting it) before that segment is destroyed. The only remaining gate
    /// at confirm time is existence (a selection entry that somehow stopped existing between
    /// preview and confirm) — see ConfirmRemoval's own doc. Deliberately does NOT add a
    /// separate "touches external equipment" ban — scene equipment connections are discovered
    /// live, every query, by ConveyorConnectionFinder (see its own Section 12 note), so
    /// destroying a segment synchronously already leaves nothing dangling once DetachUpstreamReference
    /// has run; a categorical equipment-connection ban would also make the scene's own starter
    /// segments (wired directly to a feeder/machine/storage) permanently unremovable, directly
    /// contradicting Decision 5 ("başlangıç konveyörleri de sökülebilir olmalı"). This remains a
    /// judgment call resolving an apparent tension in the brief, flagged for the user to
    /// confirm or correct.
    ///
    /// Never loses/duplicates a product (ReleaseOccupantForRemoval releases-in-place, exactly
    /// once per occupied segment, and disables that segment's own Update() immediately so it
    /// can never re-swallow what it just released during Destroy()'s deferred-to-end-of-frame
    /// window — see that method's own doc), never double-refunds (ConveyorSegment.
    /// TryMarkRefunded's own RefundClaimed guard, unchanged), never leaves a dangling
    /// reference into a just-removed segment from ANY upstream source — ConveyorSegment,
    /// RawMaterialFeeder, or MachineController — all three of whose Output can point at a
    /// ConveyorSegment (DetachUpstreamReference now scans all three, a Stage 13D.2 fix: Stage
    /// 13D.1's version only scanned ConveyorSegment candidates, which was safe ONLY because
    /// that stage never actually exercised removing a segment fed directly by a feeder/machine
    /// while occupied; a feeder/machine whose cached _outputReceiver still pointed at a
    /// destroyed segment would throw MissingReferenceException on its own next Update(), since
    /// that interface-typed reference does not benefit from Unity's "fake null" override the
    /// way a direct MonoBehaviour-typed check would).
    /// </summary>
    [RequireComponent(typeof(PlayerInteractor))]
    public class ConveyorRemovalController : MonoBehaviour
    {
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private InteractionPromptUI promptUI;
        [SerializeField] private float interactionDistance = 8f;
        [SerializeField] private Color highlightColor = Color.red;

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        // Same reasoning/value as ConveyorPlacementController.PlacementLayerMask — skips the
        // "Ignore Raycast" layer so this never targets a hologram/ghost preview object.
        private static readonly int RaycastLayerMask = ~(1 << 2);

        private enum RemovalScope { Single, WholeBuildGroup }

        public bool IsActive => _targetSegment != null;

        private PlayerInteractor _playerInteractor;
        private EconomyManager _economyManager;
        private GameHUD _gameHud;
        private ConveyorSegment _targetSegment;
        private RemovalScope _scope;
        private readonly List<ConveyorSegment> _highlighted = new();
        private readonly List<ConveyorSegment> _selectionScratch = new();

        private void Awake()
        {
            _playerInteractor = GetComponent<PlayerInteractor>();
            _economyManager = FindFirstObjectByType<EconomyManager>();
            _gameHud = FindFirstObjectByType<GameHUD>();
        }

        private void Update()
        {
            if (!IsActive)
            {
                TryHandleEntry();
                return;
            }

            if (_targetSegment == null)
            {
                // Defensive only — nothing in this stage's own flow destroys the target while
                // active (removal always exits the mode first), but never leave the mode
                // silently wedged if something else ever does.
                CancelRemovalMode();
                return;
            }

            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                CancelRemovalMode();
                return;
            }

            if (Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame)
            {
                _scope = _scope == RemovalScope.Single ? RemovalScope.WholeBuildGroup : RemovalScope.Single;
            }

            RefreshSelectionAndPreview();

            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                ConfirmRemoval();
            }
        }

        private void TryHandleEntry()
        {
            // Mutual exclusion with build mode (or any other input-suspending system) — the
            // SAME flag ConveyorPlacementController.BeginBuildMode sets, checked the same way.
            if (_playerInteractor.IsInputSuspended)
            {
                return;
            }

            // EK-8: entering removal mode with an item in hand is refused outright — this
            // stage never has to reason about what happens to a held item mid-removal.
            if (_playerInteractor.CarriedItem != null)
            {
                return;
            }

            if (Keyboard.current == null || !Keyboard.current.fKey.wasPressedThisFrame)
            {
                return;
            }

            if (!TryRaycastSegment(out ConveyorSegment segment))
            {
                return;
            }

            BeginRemovalMode(segment);
        }

        private bool TryRaycastSegment(out ConveyorSegment segment)
        {
            segment = null;
            if (cameraTransform == null)
            {
                return false;
            }

            var ray = new Ray(cameraTransform.position, cameraTransform.forward);
            if (!Physics.Raycast(ray, out RaycastHit hit, interactionDistance, RaycastLayerMask))
            {
                return false;
            }

            segment = hit.collider.GetComponentInParent<ConveyorSegment>();
            return segment != null;
        }

        private void BeginRemovalMode(ConveyorSegment segment)
        {
            _targetSegment = segment;
            _scope = RemovalScope.Single;
            _playerInteractor.SetPlacementModeActive(true);
        }

        private void CancelRemovalMode()
        {
            ClearAllHighlights();
            _targetSegment = null;
            _playerInteractor.SetPlacementModeActive(false);
            if (promptUI != null)
            {
                promptUI.Hide();
            }
        }

        private void RefreshSelectionAndPreview()
        {
            List<ConveyorSegment> selection = ComputeSelection();
            UpdateHighlight(selection);

            int occupiedCount = 0;
            float totalRefund = 0f;
            foreach (ConveyorSegment segment in selection)
            {
                if (segment.IsOccupied)
                {
                    occupiedCount++;
                }

                totalRefund += segment.PurchaseCost;
            }

            if (promptUI == null)
            {
                return;
            }

            string toggleHint = _scope == RemovalScope.Single ? "Tab: Tüm İnşa Grubu" : "Tab: Tek Segment";
            string scopeLabel = _scope == RemovalScope.Single ? "Tek segment" : "Tüm inşa grubu";
            // (Stage 13D.2) No longer a refusal — an occupied segment is now actually
            // removable, the product is just physically dropped in place. This is purely
            // informational so the player knows what sökme will do before confirming.
            string occupantNote = occupiedCount > 0 ? $"  |  {occupiedCount} üründe fiziksel bırakma" : "";

            promptUI.Show($"{scopeLabel}: {selection.Count} segment{occupantNote}  |  İade: {Mathf.RoundToInt(totalRefund)} $  |  Sol Tık: Sök  |  {toggleHint}  |  Esc: İptal");
        }

        /// <summary>Whole-build-group scope only ever expands beyond the single locked target
        /// for a genuinely player-placed segment with a non-empty OriginalBuildId — a scene
        /// starter (IsPlayerPlaced false, OriginalBuildId always "") naturally degrades back to
        /// just itself, never accidentally grouping every starter segment in the scene
        /// together under a shared empty string.</summary>
        private List<ConveyorSegment> ComputeSelection()
        {
            _selectionScratch.Clear();

            if (_scope == RemovalScope.WholeBuildGroup && _targetSegment.IsPlayerPlaced &&
                !string.IsNullOrEmpty(_targetSegment.OriginalBuildId))
            {
                foreach (ConveyorSegment candidate in FindObjectsByType<ConveyorSegment>(FindObjectsSortMode.None))
                {
                    if (candidate.IsPlayerPlaced && candidate.OriginalBuildId == _targetSegment.OriginalBuildId)
                    {
                        _selectionScratch.Add(candidate);
                    }
                }
            }
            else
            {
                _selectionScratch.Add(_targetSegment);
            }

            return _selectionScratch;
        }

        private void UpdateHighlight(List<ConveyorSegment> selection)
        {
            for (int i = _highlighted.Count - 1; i >= 0; i--)
            {
                if (!selection.Contains(_highlighted[i]))
                {
                    ClearHighlight(_highlighted[i]);
                    _highlighted.RemoveAt(i);
                }
            }

            foreach (ConveyorSegment segment in selection)
            {
                if (!_highlighted.Contains(segment))
                {
                    ApplyHighlight(segment);
                    _highlighted.Add(segment);
                }
            }
        }

        private void ClearAllHighlights()
        {
            foreach (ConveyorSegment segment in _highlighted)
            {
                ClearHighlight(segment);
            }

            _highlighted.Clear();
        }

        private void ApplyHighlight(ConveyorSegment segment)
        {
            Renderer renderer = FindBeltRenderer(segment);
            if (renderer == null)
            {
                return;
            }

            var block = new MaterialPropertyBlock();
            renderer.GetPropertyBlock(block);
            block.SetColor(BaseColorId, highlightColor);
            renderer.SetPropertyBlock(block);
        }

        private void ClearHighlight(ConveyorSegment segment)
        {
            if (segment == null)
            {
                return;
            }

            Renderer renderer = FindBeltRenderer(segment);
            if (renderer != null)
            {
                renderer.SetPropertyBlock(null);
            }
        }

        private static Renderer FindBeltRenderer(ConveyorSegment segment)
        {
            Transform beltVisual = segment.transform.Find("BeltVisual");
            return beltVisual != null ? beltVisual.GetComponent<Renderer>() : null;
        }

        /// <summary>The actual destructive step. (Stage 13D.2) Occupancy is no longer a
        /// refusal reason — re-validates only that every selection entry still genuinely
        /// exists ("Onay anında hedefleri yeniden doğrula", since a stale/possibly-superseded
        /// preview must never be trusted for the actual mutation) and refuses the WHOLE
        /// selection atomically if even one entry fails that — nothing is destroyed, no refund
        /// is claimed, no item is released, until every segment in the selection has already
        /// passed the check. Each occupied segment's item is physically released in place
        /// (ConveyorSegment.ReleaseOccupantForRemoval) before that segment is destroyed.</summary>
        private void ConfirmRemoval()
        {
            List<ConveyorSegment> selection = ComputeSelection();

            foreach (ConveyorSegment segment in selection)
            {
                if (segment == null)
                {
                    if (promptUI != null)
                    {
                        promptUI.Show("Sökülemez: seçim artık geçersiz.");
                    }

                    return;
                }
            }

            // (Stage 13D.3) When a build bridge exists, the real destroy+refund+rewiring always
            // goes through it instead of the single-player path below — including for the host,
            // whose own request resolves synchronously inside RequestRemove (see
            // NetworkConveyorBuildBridge), so there is exactly one code path for the actual
            // mutation regardless of who asked. Single-player (bridge == null) is completely
            // untouched below this block.
            //
            // (Stage 13D.4) The Stage 13D.3 occupied-segment refusal that used to live here was
            // lifted now that production itself is host-authoritative (ConveyorSegment/
            // RawMaterialFeeder/MachineController/OutputStorage all gate their own mutation on
            // SimulationAuthority.IsAuthoritative) — there is exactly one real occupant per
            // segment (the host's), so releasing it is no longer a "which client really owns
            // this item" ambiguity. The host now releases an occupied segment's item back to
            // normal physics (ConveyorSegment.ReleaseOccupantForRemoval, same as single-player)
            // before destroying it — see NetworkConveyorBuildBridge.ExecuteRemoveOnServerCore.
            // A client's own locally-read segment.IsOccupied is no longer checked here at all
            // (it would only ever be a stale, non-authoritative guess) — the request is always
            // sent, and the host's own re-validated state is what actually decides.
            NetworkConveyorBuildBridge bridge = NetworkConveyorBuildBridge.Instance;
            if (bridge != null)
            {
                var targets = new ConveyorRemovalTargetRef[selection.Count];
                for (int i = 0; i < selection.Count; i++)
                {
                    targets[i] = ResolveRemovalTargetRef(selection[i]);
                }

                int requestedCount = selection.Count;
                bridge.RequestRemove(targets, (success, reason, refund) =>
                {
                    _gameHud?.ShowNotification(success
                        ? $"{requestedCount} konveyör segmenti söküldü. İade: {refund} $."
                        : $"Sökme reddedildi: {reason}");
                });

                ClearAllHighlights();
                _targetSegment = null;
                _playerInteractor.SetPlacementModeActive(false);
                return;
            }

            float totalRefund = 0f;
            int releasedItemCount = 0;
            var affectedLineIds = new HashSet<string>();
            var toDestroy = new List<GameObject>(selection.Count);

            foreach (ConveyorSegment segment in selection)
            {
                if (segment.IsOccupied)
                {
                    segment.ReleaseOccupantForRemoval();
                    releasedItemCount++;
                }

                segment.TryMarkRefunded(out float refund);
                totalRefund += refund;

                if (!string.IsNullOrEmpty(segment.LineId))
                {
                    affectedLineIds.Add(segment.LineId);
                }

                DetachUpstreamReference(segment);
                toDestroy.Add(segment.gameObject);
            }

            int roundedRefund = Mathf.RoundToInt(totalRefund);
            if (roundedRefund > 0 && _economyManager != null)
            {
                _economyManager.AddFunds(roundedRefund);
            }

            ClearAllHighlights();

            foreach (GameObject go in toDestroy)
            {
                Destroy(go);
            }

            foreach (string lineId in affectedLineIds)
            {
                List<ConveyorSegment> remaining = FindRemainingSegmentsForLine(lineId);
                ConveyorLineSplit.ReassignLineIdsAfterRemoval(lineId, remaining);
            }

            string releaseNote = releasedItemCount > 0 ? $" {releasedItemCount} ürün yere bırakıldı." : "";
            _gameHud?.ShowNotification($"{selection.Count} konveyör segmenti söküldü. İade: {roundedRefund} $.{releaseNote}");

            _targetSegment = null;
            _playerInteractor.SetPlacementModeActive(false);
        }

        /// <summary>(Stage 13D.3) A player-placed segment (spawned via NGO when a build bridge
        /// exists) is identified across the network by NetworkObjectReference — robust to any
        /// client/host instance ID mismatch. A scene-baked starter segment has no NetworkObject
        /// at all, so it falls back to its stable, unique GameObject name, which is identical in
        /// every client's copy of the same scene file (the exact assumption SaveManager's own
        /// conveyorNames array already relies on elsewhere in this project). (Stage 13D.4)
        /// Promoted to public so PlayerInteractor's smart-conveyor-placement request can reuse
        /// the exact same segment-identification scheme instead of duplicating it.</summary>
        public static ConveyorRemovalTargetRef ResolveRemovalTargetRef(ConveyorSegment segment)
        {
            NetworkObject networkObject = segment.GetComponent<NetworkObject>();
            if (networkObject != null)
            {
                return new ConveyorRemovalTargetRef { IsNetworked = true, NetworkRef = networkObject };
            }

            return new ConveyorRemovalTargetRef { IsNetworked = false, SceneName = segment.gameObject.name };
        }

        /// <summary>Before destroying `target`, nulls out whatever OTHER object's Output
        /// currently points at it — scanning all THREE source types whose Output can point at
        /// a ConveyorSegment: another ConveyorSegment, a RawMaterialFeeder, or a
        /// MachineController (Stage 13D.2 fix — Stage 13D.1's version only scanned
        /// ConveyorSegment candidates, which happened to never get exercised against a segment
        /// actually fed directly by a feeder/machine while occupied; left as-is, a feeder's or
        /// machine's own cached _outputReceiver would still reference the destroyed segment and
        /// throw MissingReferenceException on its own very next Update()/production tick, since
        /// that field is typed as the IConveyorReceiver INTERFACE — an interface-typed read
        /// does not benefit from Unity's "fake null" override the way a direct
        /// MonoBehaviour-typed `== null` check would, unlike a plain reference comparison which
        /// this method's own GetConnectionPoints-based detection already works around). Mirrors
        /// ConveyorLineReversal's own head-detection scan (same Output/ConnectedTarget read),
        /// just walking it for a different purpose. (Stage 13D.3) Promoted to public so
        /// NetworkConveyorBuildBridge's host-side removal can run this exact same scan — every
        /// client also replays it locally (via a ClientRpc) against its own local objects, since
        /// a scene-baked feeder/segment/machine's Output wiring is purely local per-client state
        /// that Despawn alone would never fix for them.</summary>
        public static void DetachUpstreamReference(ConveyorSegment target)
        {
            foreach (ConveyorSegment candidate in FindObjectsByType<ConveyorSegment>(FindObjectsSortMode.None))
            {
                if (candidate != target && OutputPointsAt(candidate, target))
                {
                    candidate.SetNextReceiver(null);
                }
            }

            foreach (RawMaterialFeeder feeder in FindObjectsByType<RawMaterialFeeder>(FindObjectsSortMode.None))
            {
                if (OutputPointsAt(feeder, target))
                {
                    feeder.SetOutputReceiver(null);
                }
            }

            foreach (MachineController machine in FindObjectsByType<MachineController>(FindObjectsSortMode.None))
            {
                if (OutputPointsAt(machine, target))
                {
                    machine.SetOutputReceiver(null);
                }
            }
        }

        public static bool OutputPointsAt(IConveyorConnectable candidate, ConveyorSegment target)
        {
            foreach (ConveyorConnectionPoint point in candidate.GetConnectionPoints())
            {
                if (point.Kind == ConnectionPointKind.Output && ReferenceEquals(point.ConnectedTarget, target))
                {
                    return true;
                }
            }

            return false;
        }

        public static List<ConveyorSegment> FindRemainingSegmentsForLine(string lineId)
        {
            var result = new List<ConveyorSegment>();
            foreach (ConveyorSegment segment in FindObjectsByType<ConveyorSegment>(FindObjectsSortMode.None))
            {
                if (segment.LineId == lineId)
                {
                    result.Add(segment);
                }
            }

            return result;
        }
    }
}
