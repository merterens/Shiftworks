using System.Collections.Generic;
using Shiftworks.Items;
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
        public float PowerDemandKw => powerDemandKw;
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

        /// <summary>(Stage 13A) Which logical conveyor LINE this segment belongs to — a line
        /// is the player-facing "one belt from A to B" the hybrid build mode (13B) will
        /// create as several of these segments sharing one LineId. Empty until 13B actually
        /// assigns one; a single segment with no line is valid (LineId stays "").</summary>
        public string LineId { get; private set; } = "";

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
        private readonly Collider[] _detectionBuffer = new Collider[4];
        private GameHUD _gameHud;
        private bool _notifiedNoPowerForDetection;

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
        public void MarkAsPlayerPlaced(string instanceId, string sourceDefinitionId, string lineId, float purchaseCost)
        {
            if (IsPlayerPlaced)
            {
                return;
            }

            IsPlayerPlaced = true;
            InstanceId = instanceId;
            SourceDefinitionId = sourceDefinitionId;
            LineId = lineId;
            PurchaseCost = purchaseCost;
        }

        /// <summary>(Stage 13A) Lets the (still scene-baked) starter segments explicitly opt
        /// into "removable but refunds nothing" — the approved default for Stage 13D, kept
        /// here as a single, narrow setter rather than a public field so nothing else can
        /// flip it by accident.</summary>
        public void SetRemovable(bool removable)
        {
            IsRemovable = removable;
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
                    endPoint.position, direction, outputConnected, this),
            };
        }

        public bool TryAccept(CarryableItem item)
        {
            if (IsOccupied || item == null || !RequestPower())
            {
                return false;
            }

            _occupant = item;
            _progress = 0f;
            item.BeginAutomatedTransport(startPoint.position);
            return true;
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

        private bool RequestPower()
        {
            if (HasPower)
            {
                return true;
            }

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

            if (_occupant == null)
            {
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
            if (_nextReceiver == null || !_nextReceiver.TryAccept(_occupant))
            {
                // No downstream, or downstream is full/busy: hold position, wait our turn.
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
