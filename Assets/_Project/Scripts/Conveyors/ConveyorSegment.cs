using System.Collections.Generic;
using Shiftworks.Items;
using Shiftworks.Multiplayer;
using Shiftworks.Power;
using Shiftworks.UI;
using UnityEngine;

namespace Shiftworks.Conveyors
{
    /// <summary>
    /// Moves exactly one item deterministically from startPoint to endPoint and hands it
    /// off to the next receiver. Ownership is explicit: the segment that currently holds
    /// an item is the only thing allowed to move it, and a hand-off only ever happens
    /// through TryAccept — no Rigidbody pushing, no two owners at once.
    ///
    /// (Stage 8) The belt's drive motor draws power continuously once it has something to
    /// do, not per-item: TryAccept requires HasPower, so a de-powered segment simply refuses
    /// every hand-off exactly like an already-occupied one — upstream backs up through the
    /// same existing back-pressure mechanism, no new code needed to avoid ever discarding an
    /// item. Whatever is already aboard just freezes (Update's progress advance is gated on
    /// HasPower too) until power returns.
    /// </summary>
    public class ConveyorSegment : MonoBehaviour, IConveyorReceiver, IPowerConsumer, IConveyorConnectable
    {
        [Header("Path")]
        [SerializeField] private Transform startPoint;
        [SerializeField] private Transform endPoint;
        [SerializeField] private float speed = 1.5f;

        [Header("Output")]
        // Must implement IConveyorReceiver (ConveyorSegment, MachineController or
        // OutputStorage). Left empty, the belt simply holds its item at the end (back
        // pressure) forever instead of ever deleting it.
        [SerializeField] private MonoBehaviour nextReceiverBehaviour;

        [Header("Power (Stage 8)")]
        [SerializeField] private float powerDemandKw = 0.5f;
        // See MachineController's identical field for why a runtime fallback is needed.
        [SerializeField] private PowerManager powerManager;

        [Header("Visual (optional)")]
        [SerializeField] private Transform[] beltMarkers;
        [SerializeField] private float markerLoopSpeed = 0.5f;

        [Header("Auto-detect (Stage 13B hotfix)")]
        // A player-built line has no feeder/upstream segment calling TryAccept for it — the
        // player instead drops a carried item by hand directly onto the belt surface. These
        // bound the detection box around the startPoint-endPoint centerline (matches
        // ConveyorModule_Straight's BeltVisual: 0.6 wide, surface ~0.05 above the centerline)
        // generously enough to catch an item resting on top without reaching past this
        // segment's own ends into a neighboring one.
        [SerializeField] private float detectionHalfWidth = 0.4f;
        [SerializeField] private float detectionHalfHeight = 0.35f;
        [SerializeField] private float detectionHeightOffset = 0.25f;

        public bool IsOccupied => _occupant != null;

        /// <summary>(Stage 13C.4, Decision 5) A player-placed segment's demand is its own real
        /// length times the ConveyorDefinition's coefficient at the moment it was built (see
        /// MarkAsPlayerPlaced) — summed across a line, this is exactly totalRouteLength x
        /// coefficient regardless of how many modules the route was tiled into, since length is
        /// additive. A scene-baked (never MarkAsPlayerPlaced'd) segment keeps the original flat
        /// serialized value untouched — no behavior change for the existing starter line.</summary>
        public float PowerDemandKw => IsPlayerPlaced ? _segmentLength * _powerPerMeterKw : powerDemandKw;

        public bool HasPower { get; private set; }

        /// <summary>(Stage 10) Read-only peek at what's aboard, purely for SaveManager — the
        /// belt's own TryAccept/TryHandOff logic is the only thing that ever decides to
        /// place or remove an occupant during normal play.</summary>
        public ItemDefinition OccupantDefinition => _occupant != null ? _occupant.Definition : null;

        /// <summary>(Stage 13A) True only for an instance Instantiate()'d at runtime via the
        /// future conveyor build mode (Stage 13B) — false for every scene-baked segment that
        /// exists today. Mirrors MachineController.IsPlayerPlaced exactly (same reasoning:
        /// SaveManager needs to tell "re-instantiate this from its ConveyorDefinition on
        /// load" apart from "already exists in the freshly-loaded scene, just restore its
        /// occupant"). Stage 13E (dynamic Save/Load) is the only consumer planned so far —
        /// this field does nothing on its own yet.</summary>
        public bool IsPlayerPlaced { get; private set; }

        /// <summary>(Stage 13A) Stable identity for a player-placed instance — empty for
        /// every scene-baked segment (those are identified by GameObject name today, see
        /// SaveManager's conveyorNames array, unchanged by this stage).</summary>
        public string InstanceId { get; private set; } = "";

        /// <summary>(Stage 13A) The ConveyorDefinition.ConveyorId this instance was placed
        /// from — stored as a plain ID (not an object reference) so SaveManager can resolve
        /// it through a catalog later, the same ID-based pattern SaveCatalog already uses
        /// for machines/orders/items. Empty for scene-baked segments.</summary>
        public string SourceDefinitionId { get; private set; } = "";

        /// <summary>(Stage 13A, two-identity split added Stage 13D.1) Which logical conveyor
        /// LINE this segment belongs to RIGHT NOW — a line is the player-facing "one belt
        /// from A to B" the hybrid build mode (13B) creates as several of these segments
        /// sharing one LineId. Unlike OriginalBuildId below, this CAN change after
        /// construction: a partial removal (13D.1) that splits a physical chain into two
        /// disconnected pieces reassigns one of the two pieces a brand-new LineId (see
        /// ConveyorLineSplit), so ConveyorLineReversal's single-head/single-tail assumption
        /// keeps holding for every LineId. Empty until 13B actually assigns one; a single
        /// segment with no line is valid (LineId stays "").</summary>
        public string LineId { get; private set; } = "";

        /// <summary>(Stage 13D.1) The UNCHANGING identity of the original construction batch
        /// this segment was built as part of — set once, at MarkAsPlayerPlaced time, to the
        /// same value LineId started with, and NEVER reassigned afterward, even across a
        /// later LineId split. This is what "tüm inşa grubunu sök" (remove the whole
        /// originally-approved build group) scopes against instead of the possibly-already-
        /// split LineId — a mid-line removal fragments LineId into two pieces, but both
        /// pieces must still report the SAME OriginalBuildId they always had. Two
        /// independently-built groups that later become physically connected to each other
        /// (one's Output snapped onto the other's open end) must never have this merged —
        /// each keeps its own OriginalBuildId forever, exactly like LineId already never
        /// merges (see ConveyorLineReversal's "connected to real equipment" rejection, which
        /// this mirrors at the identity level). Empty for every scene-baked starter segment
        /// (those never call MarkAsPlayerPlaced), so a starter's own "whole group" selection
        /// naturally degrades to just itself — see ComputeSelection's IsPlayerPlaced guard in
        /// ConveyorRemovalController, not a special case here.</summary>
        public string OriginalBuildId { get; private set; } = "";

        /// <summary>(Stage 13A) The price actually paid for this instance at placement time
        /// — captured once, never recomputed from the (possibly later-tuned) definition's
        /// current cost, so a balance-value change after purchase can never retroactively
        /// change what a refund (Stage 13D) owes. 0 for scene-baked segments.</summary>
        public float PurchaseCost { get; private set; }

        /// <summary>(Stage 13A) Whether this specific instance may ever be picked up for a
        /// refund at all. Defaults to true for everything, INCLUDING the scene's original
        /// starter segments — the approved design explicitly allows removing starter
        /// equipment. This flag is about "can this be removed", not "how much does removing
        /// it pay back" — see RefundClaimed/PurchaseCost (0 for starter segments) for that
        /// distinction, and the economic-safety note on MarkAsPlayerPlaced.</summary>
        public bool IsRemovable { get; private set; } = true;

        /// <summary>(Stage 13A) Guards against claiming a refund twice for the same instance
        /// — same shape as OrderManager.RewardClaimed. Stage 13D (the actual economy
        /// transaction) is the only intended caller of TryMarkRefunded; this stage only
        /// prepares the guarded flag itself.</summary>
        public bool RefundClaimed { get; private set; }

        private IConveyorReceiver _nextReceiver;
        private CarryableItem _occupant;
        private float _progress;
        private float _segmentLength;
        private float _powerPerMeterKw;
        private readonly Collider[] _detectionBuffer = new Collider[4];
        private GameHUD _gameHud;
        private bool _notifiedNoPowerForDetection;

        /// <summary>(Stage 13C.9) The exact item this segment itself just released at its own
        /// dead end (see TryHandOff) — excluded from THIS segment's own TryAutoDetectDroppedItem
        /// so releasing it doesn't immediately re-swallow it from inside the very detection box
        /// its own resting position sits in (an infinite re-eat-itself loop otherwise, since the
        /// release point is always within this segment's own start-end detection bounds).
        /// Cleared the moment the item is no longer just idly resting where it was released
        /// (picked up or re-automated by anything), so a genuine later re-drop in the same spot
        /// is detected normally again.</summary>
        private CarryableItem _lastReleasedOccupant;

        private void Awake()
        {
            _nextReceiver = nextReceiverBehaviour as IConveyorReceiver;
            _segmentLength = Mathf.Max(0.01f, Vector3.Distance(startPoint.position, endPoint.position));

            if (powerManager == null)
            {
                powerManager = FindFirstObjectByType<PowerManager>();
            }

            if (powerManager != null)
            {
                powerManager.Register(this);
            }

            _gameHud = FindFirstObjectByType<GameHUD>();
        }

        private void OnDestroy()
        {
            if (powerManager != null)
            {
                powerManager.Unregister(this);
            }
        }

        private void Start()
        {
            DetectCycle();
        }

        /// <summary>(Stage 13A) Real length this instance was actually built at — computed
        /// once in Awake from the same startPoint/endPoint every other bit of this class
        /// already uses, never duplicated into a separate serialized value.</summary>
        public float ActualLength => _segmentLength;

        /// <summary>(Stage 13A) Called once by the future conveyor placement controller
        /// (Stage 13B) right after Instantiate(), before this segment has done anything else
        /// — purely identity/economy bookkeeping, no gameplay effect (mirrors
        /// MachineController.MarkAsPlayerPlaced exactly).
        ///
        /// Economic-safety note (the data this stage was asked to prepare, not enforce):
        /// cost is captured ONCE, here, from whatever the definition's price was AT THIS
        /// MOMENT — a later balance/price-table change can never retroactively change what a
        /// Stage 13D refund owes, and reading PurchaseCost instead of recomputing from the
        /// definition is what prevents that. Calling this twice on the same instance would
        /// silently double-assign PurchaseCost, so it is a no-op past the first call.</summary>
        public void MarkAsPlayerPlaced(string instanceId, string sourceDefinitionId, string lineId, float purchaseCost,
            float powerPerMeterKw = 0.1f)
        {
            if (IsPlayerPlaced)
            {
                return;
            }

            IsPlayerPlaced = true;
            InstanceId = instanceId;
            SourceDefinitionId = sourceDefinitionId;
            LineId = lineId;
            OriginalBuildId = lineId;
            PurchaseCost = purchaseCost;
            _powerPerMeterKw = powerPerMeterKw;

            // (Stage 13C.4 bugfix) Re-derive the real built length now that the caller
            // (ConveyorPlacementController.PlaceModule) has already applied its tile-matching
            // localScale — Awake() ran during Instantiate(), BEFORE that scale existed, so its
            // own _segmentLength is stale at the prefab's raw, unscaled module length for any
            // tile whose length differs from ConveyorDefinition.ModuleLength (every curved/
            // corner tile, and a route's last partial straight tile). That staleness used to
            // be silent (only ever affected movement speed/timing by a barely-noticeable
            // amount for near-ModuleLength tiles) but PowerDemandKw now depends on it being
            // exactly right, which is what surfaced it live. Scene-baked segments never call
            // this method, so their Awake-computed length is untouched.
            _segmentLength = Mathf.Max(0.01f, Vector3.Distance(startPoint.position, endPoint.position));
        }

        /// <summary>(Stage 13A) Lets the (still scene-baked) starter segments explicitly opt
        /// into "removable but refunds nothing" — the approved default for Stage 13D, kept
        /// here as a single, narrow setter rather than a public field so nothing else can
        /// flip it by accident.</summary>
        public void SetRemovable(bool removable)
        {
            IsRemovable = removable;
        }

        /// <summary>(Stage 13D.1) ConveyorLineSplit's only per-segment primitive — reassigns
        /// just the CURRENT physical-line identity after a removal fragments a chain,
        /// deliberately never touching OriginalBuildId (see that property's own doc for why
        /// the two must stay independent). No-op for a segment that was never player-placed
        /// (a scene starter has no LineId to split in the first place).</summary>
        public void AssignSplitLineId(string newLineId)
        {
            if (!IsPlayerPlaced)
            {
                return;
            }

            LineId = newLineId;
        }

        /// <summary>(Stage 13D.2) The sole entry point ConveyorRemovalController uses to clear
        /// this segment's occupant before destroying it. Deliberately NOT ClearOccupant() —
        /// that method Destroy()s the item (it exists for Stage 10's "wipe stale state before a
        /// load restore" need, a completely different intent) and using it here would be
        /// exactly the "ürün kaybı" (product loss) Stage 13D.2 explicitly forbids. Instead this
        /// reuses CarryableItem.ReleaseFromDeadEnd() — the SAME Stage 13C.9 method TryHandOff's
        /// own dead-end path already calls — which drops the item back to normal, player-
        /// pickable physics exactly where it already sits; no new CarryableItem API needed.
        ///
        /// Also disables this component's own Update() immediately (enabled = false): Destroy()
        /// itself is deferred to end-of-frame, so without this, this same segment's own
        /// TryAutoDetectDroppedItem could in principle run once more THIS frame and immediately
        /// re-swallow the very item just released into its own detection box (the exact
        /// infinite release/re-accept risk _lastReleasedOccupant already guards against for a
        /// segment that stays alive — belt and braces here, since this segment is about to be
        /// destroyed anyway and never needs to Update() again). _lastReleasedOccupant is set
        /// too, for the same defense-in-depth reason. No-op (but still disables Update) if
        /// already empty.</summary>
        public void ReleaseOccupantForRemoval()
        {
            if (_occupant != null)
            {
                _occupant.ReleaseFromDeadEnd();
                _lastReleasedOccupant = _occupant;
                _occupant = null;
                _progress = 0f;
            }

            enabled = false;
        }

        /// <summary>(Stage 13B) Wires this segment's downstream hand-off AFTER construction —
        /// needed because a player-placed chain is built one Instantiate() at a time (each
        /// new segment's own receiver is the NEXT one, not yet existing when the first is
        /// created) and Awake() has already cached _nextReceiver by the time placement code
        /// can reach a freshly-activated instance. Updates both the serialized field (so a
        /// later Inspector look / Save still shows it) and the cache together, keeping them
        /// exactly as consistent as Awake() itself would have left them.</summary>
        public void SetNextReceiver(MonoBehaviour receiverBehaviour)
        {
            nextReceiverBehaviour = receiverBehaviour;
            _nextReceiver = receiverBehaviour as IConveyorReceiver;
        }

        /// <summary>(Stage 13C.3, Decision 4; relaxed Stage 13D.3) Only a player-placed,
        /// free-standing line is ever offered manual reversal — a scene-baked starter segment
        /// stays part of the fixed template line. A non-host client USED to be refused outright
        /// (conveyors weren't network-synced at all yet); now that NetworkConveyorBuildBridge
        /// exists it can request a reversal too — the bridge's own host-side validation (not
        /// this property) is what actually keeps it safe, so interaction is allowed here
        /// whenever the bridge is present, regardless of SimulationAuthority. Without a build
        /// bridge in the scene this falls back to the original host-only rule, so a stray
        /// NetworkEconomyBridge with no matching build bridge yet can't accidentally let a
        /// client touch reversal through some other path.</summary>
        public bool CanReverseDirection
        {
            get
            {
                if (!IsPlayerPlaced)
                {
                    return false;
                }

                return NetworkConveyorBuildBridge.Instance != null || SimulationAuthority.IsAuthoritative;
            }
        }

        /// <summary>(Stage 13C.3) Player-facing entry point — every actual check (occupancy,
        /// "is this line really free", atomicity) lives in ConveyorLineReversal so there is
        /// exactly one place that logic exists; this only reports the result. (Stage 13D.3)
        /// When a build bridge exists, routes through it instead so a remote client's request
        /// is re-validated host-side (sender permission/distance, idempotency) before
        /// ConveyorLineReversal ever runs — the host's OWN request still resolves synchronously
        /// inside the bridge, so this is the only call site needed for both.</summary>
        public void RequestDirectionReversal()
        {
            NetworkConveyorBuildBridge bridge = NetworkConveyorBuildBridge.Instance;
            if (bridge != null)
            {
                bridge.RequestReverse(LineId, (success, reason) =>
                    _gameHud?.ShowNotification(success ? "Konveyör hattının yönü değiştirildi." : reason));
                return;
            }

            _gameHud?.ShowNotification(ConveyorLineReversal.TryReverseLine(LineId, out string localReason)
                ? "Konveyör hattının yönü değiştirildi."
                : localReason);
        }

        /// <summary>(Stage 13C.3) ConveyorLineReversal's only per-segment primitive: swaps
        /// which Transform is Input and which is Output. Both Transforms keep their real
        /// world positions, so _segmentLength (Distance is symmetric), beltMarkers'
        /// Lerp(startPoint, endPoint), GetConnectionPoints' direction, and
        /// TryAutoDetectDroppedItem's detection box all follow automatically from the swap —
        /// nothing else needs to change. Callers must already have confirmed !IsOccupied.</summary>
        public void ReverseOwnDirection()
        {
            (startPoint, endPoint) = (endPoint, startPoint);
        }

        /// <summary>(Stage 13A data-model guard only — Stage 13D is the real caller.)
        /// Returns false (no-op) if a refund was already claimed, or if this instance was
        /// never purchased by a player in the first place (PurchaseCost == 0, e.g. a scene
        /// starter segment) — exactly the "aynı konveyör için birden fazla iade alınamamalı"
        /// and "başlangıç konveyörlerinin sökülmesi varsayılan olarak para üretmemeli" rules
        /// the economic-safety spec asked this stage to encode.</summary>
        public bool TryMarkRefunded(out float refundAmount)
        {
            refundAmount = 0f;

            if (RefundClaimed || !IsPlayerPlaced || PurchaseCost <= 0f)
            {
                return false;
            }

            RefundClaimed = true;
            refundAmount = PurchaseCost;
            return true;
        }

        /// <summary>(Stage 13D.6) Guards against two concurrent removal requests (e.g. two
        /// different players, or a retried RPC the idempotency cache did not catch because it
        /// arrived under a different reqId) both resolving to this SAME still-alive segment
        /// before either one's Destroy()/Despawn() actually takes effect. Unlike RefundClaimed,
        /// this applies to EVERY segment, including $0 starter ones (RefundClaimed is only ever
        /// set for a refundable, player-placed, PurchaseCost&gt;0 instance — it would never catch
        /// a double-removal of a free starter segment). The caller MUST check
        /// IsClaimedForRemoval for every target in a whole removal selection BEFORE calling
        /// ClaimForRemoval on any of them, so a selection that turns out to contain an
        /// already-claimed segment can be rejected atomically with zero side effects, instead of
        /// leaving the earlier targets in the same selection permanently claimed-but-never-
        /// actually-removed.</summary>
        public bool IsClaimedForRemoval { get; private set; }

        /// <summary>(Stage 13D.6) See IsClaimedForRemoval. Callers must already have confirmed
        /// !IsClaimedForRemoval for every target in the same selection first — this itself never
        /// refuses, since by the time it's called the selection is already committed to
        /// completing (no further failure branch follows), so there is nothing to roll back.</summary>
        public void ClaimForRemoval() => IsClaimedForRemoval = true;

        /// <summary>(Stage 13A) IConveyorConnectable — Input at startPoint, Output at
        /// endPoint. Output.IsConnected reflects the SAME nextReceiverBehaviour wiring
        /// TryHandOff ultimately relies on — recomputed directly from the serialized field
        /// here (not the cached _nextReceiver, which is only populated in Awake) so this
        /// read-only diagnostic path works correctly even before Awake has run (e.g. right
        /// after AddComponent, in an editor tool or an EditMode test), exactly like the
        /// already-wired-but-not-yet-Awake-initialized state ShiftworksAutomationSetup's own
        /// CreateConveyorSegment leaves a freshly built segment in. See
        /// ConveyorConnectionPoint's own doc comment for why Input.IsConnected is
        /// conservatively always false today.</summary>
        public IReadOnlyList<ConveyorConnectionPoint> GetConnectionPoints()
        {
            Vector3 direction = (endPoint.position - startPoint.position).normalized;
            bool outputConnected = nextReceiverBehaviour as IConveyorReceiver != null;
            return new[]
            {
                new ConveyorConnectionPoint($"{GetInstanceID()}:Input", ConnectionPointKind.Input,
                    startPoint.position, -direction, false, this),
                new ConveyorConnectionPoint($"{GetInstanceID()}:Output", ConnectionPointKind.Output,
                    endPoint.position, direction, outputConnected, this, outputConnected ? nextReceiverBehaviour : null),
            };
        }

        public bool TryAccept(CarryableItem item) => TryAcceptAtProgress(item, 0f);

        /// <summary>(Stage 13C.7, smart placement) Read-only peek at TryAcceptAtProgress's own
        /// occupancy+power gate, WITHOUT taking an item — lets a caller (PlayerInteractor's
        /// smart placement) decide whether to even attempt the player's held-item hand-off
        /// BEFORE calling item.Drop(), since TryAcceptAtProgress itself requires the item to
        /// already be not-held (same precondition BeginAutomatedTransport has always had) and
        /// Section 11's atomicity rule means Drop() must never happen on a target that was
        /// going to be rejected anyway. Safe to call repeatedly — RequestPower() has no
        /// destructive side effect, it only re-asks PowerManager, exactly like Update() and
        /// TryAutoDetectDroppedItem already do every frame.</summary>
        public bool CanAcceptItemNow() => !IsOccupied && RequestPower();

        /// <summary>(Stage 13C.7, smart placement) Same ownership/occupancy/power contract as
        /// TryAccept — the single authority for "can an item join this segment", never
        /// duplicated — but starts the item at an arbitrary point along the belt instead of
        /// always its very start. TryAccept is just this with progress 0, so every existing
        /// caller (upstream hand-off, auto-detect, Stage 10 restore) is completely
        /// unchanged. Deliberately requires power exactly like TryAccept always has — Stage
        /// 13C.7's smart-placement feature does NOT special-case "accept without power and
        /// wait", preserving the existing honest-backpressure contract instead of silently
        /// changing it (see Stage 13C.7 report).</summary>
        public bool TryAcceptAtProgress(CarryableItem item, float progress)
        {
            // (Stage 13D.4) Explicit, defense-in-depth authority gate — a non-host client must
            // never mutate a segment's occupancy itself, regardless of which path got here
            // (automated hand-off, smart placement, or anything added later). The host's own
            // call (including inside NetworkConveyorBuildBridge's RPC handlers) always passes;
            // single-player (no bridge at all) is unaffected.
            if (!SimulationAuthority.IsAuthoritative)
            {
                return false;
            }

            if (IsOccupied || item == null || !RequestPower())
            {
                return false;
            }

            _progress = Mathf.Clamp01(progress);
            _occupant = item;
            item.BeginAutomatedTransport(Vector3.Lerp(startPoint.position, endPoint.position, _progress));
            return true;
        }

        /// <summary>(Stage 13C.7, smart placement) Clamped [0,1] position along this segment's
        /// own startPoint→endPoint centerline closest to the given world point — the single
        /// place this projection lives, so PlayerInteractor's smart-placement feature never
        /// duplicates ConveyorSegment's own geometry. Degenerates to 0 for a zero-length
        /// segment rather than dividing by zero.</summary>
        public float ComputeProgressFor(Vector3 worldPoint)
        {
            Vector3 ab = endPoint.position - startPoint.position;
            float sqrLen = ab.sqrMagnitude;
            if (sqrLen < 0.0001f)
            {
                return 0f;
            }

            float t = Vector3.Dot(worldPoint - startPoint.position, ab) / sqrLen;
            return Mathf.Clamp01(t);
        }

        /// <summary>(Stage 13B hotfix) Only runs while this segment is empty, so it can never
        /// contend with its own occupant. Scans a box around the belt surface for exactly the
        /// kind of loose item TryAccept already knows how to take (not held, not already
        /// automated — the same ownership guard CarryableItem.CanInteract itself uses) and
        /// feeds it through the EXACT same TryAccept call an upstream hand-off would use, so
        /// power gating and single-occupant ownership are never bypassed or duplicated. If two
        /// segments' boxes overlap the same dropped item in the same frame, whichever segment's
        /// Update() runs first flips the item to IsAutomated synchronously (inside
        /// BeginAutomatedTransport) before the other segment's own scan can match it — Unity
        /// runs Update() on one thread, never concurrently, so there is no race.</summary>
        private void TryAutoDetectDroppedItem()
        {
            if (_lastReleasedOccupant != null && (_lastReleasedOccupant.IsHeld || _lastReleasedOccupant.IsAutomated))
            {
                // No longer just idly resting where we released it (player picked it up, or it
                // was claimed by something else) — a genuine future re-drop in the same spot
                // must be detected normally again.
                _lastReleasedOccupant = null;
            }

            Vector3 direction = (endPoint.position - startPoint.position).normalized;
            Vector3 center = (startPoint.position + endPoint.position) / 2f + Vector3.up * detectionHeightOffset;
            Vector3 halfExtents = new Vector3(detectionHalfWidth, detectionHalfHeight, _segmentLength * 0.5f);
            Quaternion rotation = Quaternion.LookRotation(direction, Vector3.up);

            int count = Physics.OverlapBoxNonAlloc(center, halfExtents, _detectionBuffer, rotation,
                ~0, QueryTriggerInteraction.Ignore);

            for (int i = 0; i < count; i++)
            {
                if (_detectionBuffer[i] == null || !_detectionBuffer[i].TryGetComponent(out CarryableItem item))
                {
                    continue;
                }

                if (item.IsHeld || item.IsAutomated)
                {
                    continue;
                }

                if (ReferenceEquals(item, _lastReleasedOccupant))
                {
                    continue;
                }

                if (TryAccept(item))
                {
                    _notifiedNoPowerForDetection = false;
                    return;
                }

                // Found an eligible item but TryAccept refused — the only reason it can refuse
                // here (this segment is already confirmed empty) is RequestPower failing.
                // Surfacing this explicitly instead of leaving the item silently motionless is
                // the whole point: the fix must never hide a real power shortage.
                if (!_notifiedNoPowerForDetection)
                {
                    _notifiedNoPowerForDetection = true;
                    _gameHud?.ShowNotification($"'{name}' için elektrik yok — ürün taşınamıyor.");
                }

                return;
            }

            _notifiedNoPowerForDetection = false;
        }

        /// <summary>(Stage 13C.4, Decision 5 bugfix) ALWAYS re-asks the single authority —
        /// the old `if (HasPower) return true;` short-circuit cached HasPower forever past the
        /// first successful grant and never asked PowerManager again, so a segment that once
        /// got power kept "running" according to its own stale local flag even if the
        /// authoritative grant was ever revoked underneath it. PowerManager.TryRequestPower is
        /// itself already idempotent/cheap for an already-granted consumer (a HashSet lookup),
        /// so calling it every frame costs nothing and makes HasPower a live reflection of the
        /// single source of truth instead of a cache that can drift from it.</summary>
        private bool RequestPower()
        {
            if (powerManager == null)
            {
                // No manager wired: unrestricted, same as before Stage 8.
                HasPower = true;
                return true;
            }

            HasPower = powerManager.TryRequestPower(this);
            return HasPower;
        }

        private void Update()
        {
            AnimateMarkers();

            // (Stage 13D.4) Host-authoritative production: a non-host client must never run
            // its own independent copy of this segment's simulation (power draw, auto-detect,
            // movement, hand-off) — only the host's real occupant/progress matters, replicated
            // to every client via the occupant CarryableItem's own NetworkTransform/
            // NetworkRigidbody (Server-authority mode) once it is actually network-spawned.
            // AnimateMarkers() stays unguarded above (purely cosmetic, never reads/writes
            // shared state). Single-player (SimulationAuthority.IsAuthoritative == true, no
            // bridge at all) is completely unaffected — this is a pure addition.
            if (!SimulationAuthority.IsAuthoritative)
            {
                return;
            }

            if (_occupant == null)
            {
                // (Stage 13C.4, Decision 5) "Boş ama çalışan konveyörler de elektrik
                // tüketmeli" — an empty, already-built line still holds/asks for its
                // allocation every frame (not just while carrying something), so the power
                // panel's totals and any capacity shortage are correct even before anything
                // is ever placed on it.
                RequestPower();
                TryAutoDetectDroppedItem();
            }

            if (_occupant == null)
            {
                return;
            }

            if (!RequestPower())
            {
                return;
            }

            if (_progress < 1f)
            {
                _progress = Mathf.Min(1f, _progress + (speed * Time.deltaTime) / _segmentLength);
                _occupant.SetAutomatedPosition(Vector3.Lerp(startPoint.position, endPoint.position, _progress));
            }

            if (_progress >= 1f)
            {
                TryHandOff();
            }
        }

        /// <summary>(Stage 10) Forces this segment's occupant for a save restore — skips the
        /// IsOccupied/power gate TryAccept enforces during normal play, since this is a
        /// controlled one-time reconstruction (called right after a fresh scene load, before
        /// anything else has had a chance to occupy this segment) rather than a live gameplay
        /// hand-off. Places the item at the segment's start, same simplification used for
        /// every restored conveyor occupant — see SaveManager's class doc for why exact
        /// mid-belt position isn't preserved.</summary>
        public void RestoreOccupant(CarryableItem item)
        {
            if (item == null)
            {
                return;
            }

            _occupant = item;
            _progress = 0f;
            item.BeginAutomatedTransport(startPoint.position);
        }

        /// <summary>(Stage 10) Clears a stale occupant before a load-while-playing restore —
        /// a no-op on a fresh scene load, where every segment already starts empty.</summary>
        public void ClearOccupant()
        {
            if (_occupant != null)
            {
                Destroy(_occupant.gameObject);
            }

            _occupant = null;
            _progress = 0f;
        }

        private void TryHandOff()
        {
            if (_nextReceiver == null)
            {
                // (Stage 13C.9 fix) A free-standing line's genuinely open end — nothing will
                // EVER call TryAccept for this item, unlike "busy/full downstream" below where
                // the receiver can free up any moment. Release it back to normal, pickable
                // physics instead of holding it IsAutomated forever with no way to reclaim it
                // (see CarryableItem.ReleaseFromDeadEnd's own doc for the bug this fixes).
                _occupant.ReleaseFromDeadEnd();
                _lastReleasedOccupant = _occupant;
                _occupant = null;
                _progress = 0f;
                return;
            }

            if (!_nextReceiver.TryAccept(_occupant))
            {
                // Downstream is full/busy: hold position, wait our turn.
                return;
            }

            _occupant = null;
            _progress = 0f;
        }

        private void AnimateMarkers()
        {
            if (beltMarkers == null || beltMarkers.Length == 0)
            {
                return;
            }

            for (int i = 0; i < beltMarkers.Length; i++)
            {
                if (beltMarkers[i] == null)
                {
                    continue;
                }

                float phase = i / (float)beltMarkers.Length;
                float t = Mathf.Repeat(Time.time * markerLoopSpeed / _segmentLength + phase, 1f);
                beltMarkers[i].position = Vector3.Lerp(startPoint.position, endPoint.position, t);
            }
        }

        private void DetectCycle()
        {
            var visited = new HashSet<ConveyorSegment>();
            ConveyorSegment current = this;
            int guard = 0;

            while (current != null && guard++ < 200)
            {
                if (!visited.Add(current))
                {
                    Debug.LogWarning($"[Shiftworks] Konveyör döngüsü tespit edildi: '{name}' zincirinde bir halka var.", this);
                    return;
                }

                current = current._nextReceiver as ConveyorSegment;
            }
        }
    }
}
