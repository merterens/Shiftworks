using System;
using Shiftworks.Conveyors;
using Shiftworks.Core.Interaction;
using Shiftworks.Factory;
using Shiftworks.Items;
using Shiftworks.Machines;
using Shiftworks.Multiplayer;
using Shiftworks.Orders;
using Shiftworks.Power;
using Shiftworks.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Shiftworks.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerInteractor : MonoBehaviour, IInteractor
    {
        [Header("References")]
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private Transform holdPoint;
        [SerializeField] private InteractionPromptUI promptUI;

        [Header("Interaction")]
        [SerializeField] private float interactionDistance = 3f;
        [SerializeField] private float throwForce = 8f;

        [Header("Save/Load (Stage 10)")]
        [SerializeField] private SaveLoadMenuUI saveLoadMenuUI;

        public Transform HoldPoint => holdPoint;
        public Collider BodyCollider => _characterController;
        public CharacterController Controller => _characterController;

        /// <summary>(Stage 10) Read-only peek at what's currently held, purely for
        /// SaveManager to capture — mirrors the MachineController/ConveyorSegment pattern of
        /// a save-only read accessor that never lets outside code mutate the real field.</summary>
        public CarryableItem CarriedItem => _carriedItem;

        /// <summary>True while a modal UI panel (order board) owns input/cursor.</summary>
        public bool IsInputSuspended { get; private set; }

        // Excludes the built-in "Ignore Raycast" layer, which CarryableItem switches a
        // held item onto (see CarryableItem.Interact). Without this, the interaction
        // raycast always hits the player's own carried item first — it sits exactly on
        // the camera-forward axis 1.5m out — and can never reach anything beyond it.
        private static readonly int InteractionLayerMask = ~(1 << 2);

        private CharacterController _characterController;
        private FirstPersonController _firstPersonController;
        private MachinePlacementController _machinePlacementController;
        private ConveyorPlacementController _conveyorPlacementController;
        private IInteractable _currentTarget;
        private CarryableItem _carriedItem;
        private GameHUD _gameHud;

        private void Awake()
        {
            _characterController = GetComponent<CharacterController>();
            _firstPersonController = GetComponent<FirstPersonController>();
            _machinePlacementController = GetComponent<MachinePlacementController>();
            _conveyorPlacementController = GetComponent<ConveyorPlacementController>();
            _gameHud = FindFirstObjectByType<GameHUD>();
        }

        private void Update()
        {
            if (IsInputSuspended)
            {
                return;
            }

            if (Cursor.lockState != CursorLockMode.Locked)
            {
                ClearTarget();
                return;
            }

            // Detection runs even while carrying an item: a machine needs to be lookable
            // (and its progress text refreshed) regardless of what the player is holding.
            UpdateLookTarget();

            if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            {
                HandleInteractKey();
            }

            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                HandleEscapeKey();
            }

            if (_carriedItem != null)
            {
                TryHandleDropOrThrow();
            }
        }

        /// <summary>
        /// (Stage 10) Only ever reached while nothing else is suspending input (the IsInputSuspended
        /// guard at the top of Update() already excludes every other open panel), so this can
        /// never fight an order/shop/power/expansion panel's own Escape-to-close handling —
        /// each of those still closes itself exactly as before. PlayerInteractor is now the
        /// ONLY thing that reacts to a bare Escape press (FirstPersonController no longer
        /// does) — two independent handlers racing on the same key was exactly the bug where
        /// pressing Escape sometimes only freed the cursor and never opened the menu,
        /// depending on which component's Update() Unity happened to run first that frame.
        /// </summary>
        private void HandleEscapeKey()
        {
            if (saveLoadMenuUI != null)
            {
                SuspendForUI();
                saveLoadMenuUI.Open(ResumeFromUI);
                return;
            }

            // No Save/Load menu wired yet (Stage 10's Editor menu hasn't been run) — fall
            // back to the simple "just free the mouse" behavior this key used to have.
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        /// <summary>(Stage 10) Forces a freshly-spawned (never-held) item straight into the
        /// player's hand for a save restore — reuses CarryableItem.Interact's existing
        /// ownership/physics/layer setup (safe to call directly since a restored item is, by
        /// construction, never already held) instead of duplicating that logic here.</summary>
        public void RestoreCarriedItem(CarryableItem item)
        {
            if (item == null || _carriedItem != null)
            {
                return;
            }

            item.Interact(this);
            _carriedItem = item;
        }

        /// <summary>(Stage 10) Destroys whatever is currently held, for SaveManager's
        /// pre-load "clear dynamic state" pass — a load is about to respawn its own
        /// carried-item record (or none), so the previous session's held item (if any)
        /// must not linger. Distinct from RequestDrop: dropping leaves the item in the
        /// world, this removes it entirely, since it's about to be superseded by whatever
        /// the save file says (or by nothing).</summary>
        public void ClearCarriedItemForRestore()
        {
            if (_carriedItem == null)
            {
                return;
            }

            Destroy(_carriedItem.gameObject);
            _carriedItem = null;
        }

        private void UpdateLookTarget()
        {
            IInteractable found = null;

            if (Physics.Raycast(cameraTransform.position, cameraTransform.forward, out RaycastHit hit, interactionDistance, InteractionLayerMask))
            {
                if (hit.collider.TryGetComponent(out IInteractable interactable) && interactable.CanInteract(this))
                {
                    found = interactable;
                }
            }

            bool targetChanged = found != _currentTarget;
            _currentTarget = found;

            if (_currentTarget == null)
            {
                promptUI.Hide();
                return;
            }

            // These prompts change over time (progress %, stock, stored/packed count) even
            // while looking at the same object, so they must refresh every frame. Other
            // interactables have a static prompt while unchanged, so only refresh on an
            // actual target change to avoid redundant string work every frame.
            if (targetChanged || _currentTarget is MachineController or OutputStorage or RawMaterialFeeder
                or PackingStation or ShippingZone)
            {
                promptUI.Show(BuildPrompt(_currentTarget));
            }
        }

        private string BuildPrompt(IInteractable target)
        {
            switch (target)
            {
                case MachineController machine:
                    return machine.GetPromptFor(_carriedItem);
                case PackingStation station:
                    return station.GetPromptFor(_carriedItem);
                case ShippingZone zone:
                    return zone.GetPromptFor(_carriedItem);
                default:
                    return target.InteractionPrompt;
            }
        }

        private void ClearTarget()
        {
            if (_currentTarget == null)
            {
                return;
            }

            _currentTarget = null;
            promptUI.Hide();
        }

        private void HandleInteractKey()
        {
            if (_currentTarget == null)
            {
                return;
            }

            if (_currentTarget is MachineController machine)
            {
                HandleMachineInteraction(machine);
                return;
            }

            if (_currentTarget is OutputStorage storage)
            {
                HandleStorageInteraction(storage);
                return;
            }

            if (_currentTarget is OrderBoard board)
            {
                HandleOrderBoardInteraction(board);
                return;
            }

            if (_currentTarget is MachineShopTerminal terminal)
            {
                HandleShopTerminalInteraction(terminal);
                return;
            }

            if (_currentTarget is ConveyorShopTerminal conveyorTerminal)
            {
                HandleConveyorTerminalInteraction(conveyorTerminal);
                return;
            }

            if (_currentTarget is ConveyorSegmentInteractionForwarder conveyorReversal)
            {
                conveyorReversal.Interact(this);
                return;
            }

            if (_currentTarget is FactoryExpansionTerminal expansionTerminal)
            {
                HandleExpansionTerminalInteraction(expansionTerminal);
                return;
            }

            if (_currentTarget is PowerPanelTerminal powerTerminal)
            {
                HandlePowerPanelInteraction(powerTerminal);
                return;
            }

            if (_currentTarget is PackingStation station)
            {
                HandlePackingInteraction(station);
                return;
            }

            if (_currentTarget is ShippingZone zone)
            {
                HandleShippingInteraction(zone);
                return;
            }

            if (_carriedItem != null)
            {
                // Already carrying something; picking up a second loose item is not allowed.
                return;
            }

            if (_currentTarget is CarryableItem item)
            {
                HandleItemPickup(item);
            }
        }

        /// <summary>(Stage 11C-1) Routes through NetworkItemInteractionBridge when present —
        /// on the host this resolves synchronously below (identical to single-player); a
        /// remote client's request goes through the host first, and _carriedItem is only
        /// ever set once the host actually confirms the pickup (it can genuinely fail —
        /// someone else got there first), never optimistically.</summary>
        private void HandleItemPickup(CarryableItem item)
        {
            NetworkItemInteractionBridge bridge = NetworkItemInteractionBridge.Instance;
            if (bridge != null)
            {
                bridge.RequestPickup(item, this, (success, reason) =>
                {
                    if (success)
                    {
                        _carriedItem = item;
                    }
                });
                return;
            }

            RequestInteraction(item);
            if (item.CurrentHolder == (IInteractor)this)
            {
                _carriedItem = item;
            }
        }

        private void HandleMachineInteraction(MachineController machine)
        {
            // A machine with a finished part waiting can never accept new input (TryAcceptInput
            // requires Idle), so if the player's hands are full there is nothing a "feed"
            // attempt could do anyway — the only thing E can mean here is "deal with this
            // machine". Dropping first (exactly what G already does) and then collecting in
            // the same press removes the two-separate-keys dance (G, then E) that repeatedly
            // looked like a stuck machine: nothing is lost, the dropped item just lands at the
            // player's feet, pickup-able immediately after.
            if (machine.State == MachineState.OutputReady && _carriedItem != null)
            {
                RequestDrop(_carriedItem, null);
                _carriedItem = null;
            }

            if (_carriedItem != null)
            {
                HandleMachineFeed(machine, _carriedItem);
                return;
            }

            HandleMachineCollect(machine);
        }

        /// <summary>(Stage 11C bugfix) Routes through NetworkItemInteractionBridge when
        /// present — on the host this resolves synchronously below (identical to
        /// single-player); a remote client's request goes through the host first, and
        /// _carriedItem is only cleared once the host actually confirms the item was
        /// consumed (it can genuinely be rejected — e.g. the machine filled up or stopped
        /// being Idle the instant another player's own feed completed the batch first).</summary>
        private void HandleMachineFeed(MachineController machine, CarryableItem item)
        {
            NetworkItemInteractionBridge bridge = NetworkItemInteractionBridge.Instance;
            if (bridge != null)
            {
                bridge.RequestFeedMachine(machine, item, this, (success, reason) =>
                {
                    if (success && _carriedItem == item)
                    {
                        _carriedItem = null;
                    }
                });
                return;
            }

            if (machine.TryAcceptInput(item))
            {
                _carriedItem = null;
            }
        }

        /// <summary>(Stage 11C bugfix) Same reasoning as HandleMachineFeed — collection can
        /// genuinely fail (someone else collected it first), so _carriedItem is only set
        /// once the host confirms.</summary>
        private void HandleMachineCollect(MachineController machine)
        {
            NetworkItemInteractionBridge bridge = NetworkItemInteractionBridge.Instance;
            if (bridge != null)
            {
                bridge.RequestCollectOutput(machine, this, (success, output, reason) =>
                {
                    if (success)
                    {
                        _carriedItem = output;
                    }
                });
                return;
            }

            if (machine.TryCollectOutput(this, out CarryableItem localOutput))
            {
                _carriedItem = localOutput;
            }
        }

        /// <summary>(Stage 11C bugfix) Routes through NetworkItemInteractionBridge when
        /// present — on the host this resolves synchronously (identical to single-player);
        /// a remote client's request goes through the host first, and _carriedItem is only
        /// ever set once the host actually confirms (and the withdrawn item's NetworkObject
        /// is resolvable), never optimistically — same shape as HandleItemPickup.</summary>
        private void HandleStorageInteraction(OutputStorage storage)
        {
            if (_carriedItem != null)
            {
                // Already carrying something; withdrawing a second item is not allowed.
                return;
            }

            NetworkItemInteractionBridge bridge = NetworkItemInteractionBridge.Instance;
            if (bridge != null)
            {
                bridge.RequestWithdraw(this, (success, withdrawn, reason) =>
                {
                    if (success)
                    {
                        _carriedItem = withdrawn;
                    }
                });
                return;
            }

            if (storage.TryWithdraw(this, out CarryableItem localWithdrawn))
            {
                _carriedItem = localWithdrawn;
            }
        }

        private void HandleOrderBoardInteraction(OrderBoard board)
        {
            SuspendForUI();
            board.OpenPanel(ResumeFromUI);
        }

        private void HandleShopTerminalInteraction(MachineShopTerminal terminal)
        {
            SuspendForUI();
            terminal.OpenPanel(ResumeFromUI, () =>
            {
                if (_machinePlacementController != null)
                {
                    _machinePlacementController.BeginPlacement(terminal.Definition, terminal.PurchaseManager);
                }
            });
        }

        private void HandleConveyorTerminalInteraction(ConveyorShopTerminal terminal)
        {
            if (_conveyorPlacementController != null)
            {
                _conveyorPlacementController.BeginBuildMode(terminal.Definition, terminal.EconomyManager);
            }
        }

        private void HandleExpansionTerminalInteraction(FactoryExpansionTerminal terminal)
        {
            SuspendForUI();
            terminal.OpenPanel(ResumeFromUI);
        }

        private void HandlePowerPanelInteraction(PowerPanelTerminal terminal)
        {
            SuspendForUI();
            terminal.OpenPanel(ResumeFromUI);
        }

        /// <summary>(Stage 11C extension) Routes through NetworkItemInteractionBridge when
        /// present — on the host this resolves synchronously (identical to single-player); a
        /// remote client's request goes through the host first, and _carriedItem is only
        /// cleared once the host actually confirms the item was consumed.</summary>
        private void HandlePackingInteraction(PackingStation station)
        {
            if (_carriedItem == null)
            {
                return;
            }

            CarryableItem item = _carriedItem;
            NetworkItemInteractionBridge bridge = NetworkItemInteractionBridge.Instance;
            if (bridge != null)
            {
                bridge.RequestPack(item, this, (success, reason) =>
                {
                    if (success && _carriedItem == item)
                    {
                        _carriedItem = null;
                    }
                });
                return;
            }

            if (station.TryPack(item))
            {
                _carriedItem = null;
            }
        }

        /// <summary>(Stage 11C extension) Same reasoning as HandlePackingInteraction.</summary>
        private void HandleShippingInteraction(ShippingZone zone)
        {
            if (_carriedItem == null)
            {
                return;
            }

            CarryableItem item = _carriedItem;
            NetworkItemInteractionBridge bridge = NetworkItemInteractionBridge.Instance;
            if (bridge != null)
            {
                bridge.RequestDeliver(item, this, (success, reason) =>
                {
                    if (success && _carriedItem == item)
                    {
                        _carriedItem = null;
                    }
                });
                return;
            }

            if (zone.TryDeliver(item))
            {
                _carriedItem = null;
            }
        }

        private void TryHandleDropOrThrow()
        {
            if (Keyboard.current != null && Keyboard.current.gKey.wasPressedThisFrame)
            {
                CarryableItem item = _carriedItem;
                RequestDrop(item, success =>
                {
                    if (success && _carriedItem == item)
                    {
                        _carriedItem = null;
                    }
                });
            }
            else if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                RequestThrow(_carriedItem, cameraTransform.forward * throwForce);
                _carriedItem = null;
            }
        }

        private void SuspendForUI()
        {
            IsInputSuspended = true;
            if (_firstPersonController != null)
            {
                _firstPersonController.IsInputSuspended = true;
            }

            ClearTarget();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private void ResumeFromUI()
        {
            IsInputSuspended = false;
            if (_firstPersonController != null)
            {
                _firstPersonController.IsInputSuspended = false;
            }

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        /// <summary>
        /// Called by MachinePlacementController. Unlike SuspendForUI/ResumeFromUI, this never
        /// touches the cursor or FirstPersonController.IsInputSuspended — movement/look stay
        /// fully active so the player can walk around while placing. Only this script's own
        /// E/G/left-click handling is suspended, and FirstPersonController's Escape/click
        /// cursor-toggle is suppressed so it can't fight MachinePlacementController's own use
        /// of those same inputs (cancel / confirm).
        /// </summary>
        public void SetPlacementModeActive(bool active)
        {
            IsInputSuspended = active;
            if (_firstPersonController != null)
            {
                _firstPersonController.SuppressCursorToggle = active;
            }

            if (active)
            {
                ClearTarget();
            }
        }

        // Local-only for non-CarryableItem targets (machines/stations/terminals never reach
        // this call site any more — see HandleInteractKey — so this is now effectively
        // dead in practice, kept only as a safety net for any IInteractable that isn't
        // special-cased above).
        private void RequestInteraction(IInteractable target) => target.Interact(this);

        /// <summary>(Stage 11C-1, Stage 13C.7/13D.4 smart placement) Routes through
        /// NetworkItemInteractionBridge for a plain physical drop (fire-and-forget — see the
        /// bridge's own class doc comment for why Drop/Throw never need a confirm round-trip
        /// the way pickup does) UNLESS a NetworkConveyorBuildBridge exists AND the player is
        /// actually looking at a conveyor segment, in which case smart placement goes through
        /// that bridge instead (Stage 13D.4 — previously this always physically dropped in
        /// multiplayer, silently bypassing smart placement entirely).
        ///
        /// Now asynchronous — smart placement in multiplayer is a genuine
        /// request/confirm round trip through the host (NetworkConveyorBuildBridge.
        /// RequestPlaceOnConveyor), which can fail (full/unpowered/too far), so the caller
        /// can no longer decide synchronously whether the item left the player's hand.
        /// onComplete(true) means the item actually left the hand (smart-placed, physically
        /// dropped, or handed to the network bridge); onComplete(false) means a smart-
        /// placement attempt was rejected and the item must stay held. On the host (or in
        /// single-player) this still resolves synchronously, before this method returns.</summary>
        private void RequestDrop(CarryableItem item, Action<bool> onComplete)
        {
            if (item == null)
            {
                onComplete?.Invoke(false);
                return;
            }

            NetworkItemInteractionBridge itemBridge = NetworkItemInteractionBridge.Instance;
            if (itemBridge == null)
            {
                // Single-player: unchanged synchronous local behavior.
                switch (TryPlaceOnConveyor(item))
                {
                    case ConveyorPlacementOutcome.Placed:
                        onComplete?.Invoke(true);
                        return;
                    case ConveyorPlacementOutcome.Rejected:
                        onComplete?.Invoke(false);
                        return;
                    default:
                        item.Drop();
                        onComplete?.Invoke(true);
                        return;
                }
            }

            // (Stage 13D.4) Multiplayer: try smart placement through the conveyor build bridge
            // first (host-validated, atomic) when actually looking at a conveyor segment —
            // previously this branch always did a plain physical drop via itemBridge, silently
            // bypassing smart placement for every multiplayer session. Falls back to a plain
            // physical drop when not looking at a conveyor, or when no build bridge exists in
            // this scene (e.g. a scene that never got the conveyor build setup run).
            NetworkConveyorBuildBridge conveyorBridge = NetworkConveyorBuildBridge.Instance;
            if (conveyorBridge != null && TryGetConveyorLookTarget(out ConveyorSegment segment, out Vector3 hitPoint))
            {
                conveyorBridge.RequestPlaceOnConveyor(segment, item, hitPoint, this, (success, reason) =>
                {
                    if (!success)
                    {
                        _gameHud?.ShowNotification(reason);
                    }

                    onComplete?.Invoke(success);
                });
                return;
            }

            itemBridge.RequestDrop(item);
            onComplete?.Invoke(true);
        }

        private enum ConveyorPlacementOutcome { NoTarget, Placed, Rejected }

        /// <summary>(Stage 13D.4) Factored out of TryPlaceOnConveyor so the multiplayer smart-
        /// placement request (RequestDrop) can resolve the same look-target locally before
        /// sending it to the host, without duplicating the raycast.</summary>
        private bool TryGetConveyorLookTarget(out ConveyorSegment segment, out Vector3 hitPoint)
        {
            segment = null;
            hitPoint = default;

            if (!Physics.Raycast(cameraTransform.position, cameraTransform.forward, out RaycastHit hit,
                    interactionDistance, InteractionLayerMask))
            {
                return false;
            }

            segment = hit.collider.GetComponentInParent<ConveyorSegment>();
            hitPoint = hit.point;
            return segment != null;
        }

        /// <summary>(Stage 13C.7, "Bölüm B: Akıllı konveyör yerleştirme") Looked at while
        /// carrying an item and the existing drop control (G) is pressed: if the player's
        /// existing interaction raycast (same cameraTransform/interactionDistance/
        /// InteractionLayerMask UpdateLookTarget already uses — no new raycast system, no
        /// new key) lands on a conveyor segment, places the item directly onto that exact
        /// segment's real movement path at the progress closest to where the player was
        /// looking (ConveyorSegment.ComputeProgressFor/TryAcceptAtProgress — never always
        /// the line's start). A single raycast already gives "within interaction distance"
        /// and "no wall/obstacle in between" for free (the ray stops at the first collider,
        /// so a blocking wall is hit instead of the conveyor behind it). Reuses
        /// ConveyorSegment's existing TryAcceptAtProgress for the actual accept/reject
        /// decision — same occupancy+power gate as every other caller, no parallel item
        /// system, no silent change to the "no power → no acceptance" contract (see Stage
        /// 13C.7 report). Looking at anything that isn't a ConveyorSegment (ground, a
        /// machine, empty air, out of range) returns NoTarget so the caller falls through to
        /// the unchanged physical Drop(). Single-player only — see RequestDrop for the
        /// multiplayer, host-validated equivalent.</summary>
        private ConveyorPlacementOutcome TryPlaceOnConveyor(CarryableItem item)
        {
            if (!TryGetConveyorLookTarget(out ConveyorSegment segment, out Vector3 hitPoint))
            {
                return ConveyorPlacementOutcome.NoTarget;
            }

            // (Stage 13C.7 Section 11: atomic, duplication-safe ownership transfer) Checked
            // BEFORE item.Drop() — TryAcceptAtProgress itself requires the item to already be
            // not-held (BeginAutomatedTransport's own long-standing guard), so dropping first
            // and only THEN finding out the target was full would either strand the item on
            // the floor or require picking it back up — neither is the "stays safely in the
            // player's hand" contract Section 11 asks for. Nothing can run between this check
            // and the Drop()+TryAcceptAtProgress pair below (single-threaded, same frame), so
            // there is no race where the answer could change in between.
            if (!segment.CanAcceptItemNow())
            {
                _gameHud?.ShowNotification(segment.IsOccupied
                    ? "Bu konveyör dolu — ürün elinizde kaldı."
                    : "Bu konveyörde elektrik yok — ürün elinizde kaldı.");
                return ConveyorPlacementOutcome.Rejected;
            }

            float progress = segment.ComputeProgressFor(hitPoint);
            item.Drop();
            if (segment.TryAcceptAtProgress(item, progress))
            {
                return ConveyorPlacementOutcome.Placed;
            }

            // Unreachable in practice (CanAcceptItemNow and TryAcceptAtProgress share the exact
            // same gate and nothing runs in between), but never leave a dropped item ownerless
            // if it somehow were reached.
            return ConveyorPlacementOutcome.NoTarget;
        }

        private void RequestThrow(CarryableItem item, Vector3 velocity)
        {
            NetworkItemInteractionBridge bridge = NetworkItemInteractionBridge.Instance;
            if (bridge != null)
            {
                bridge.RequestThrow(item, velocity);
                return;
            }

            item.Throw(velocity);
        }
    }
}
