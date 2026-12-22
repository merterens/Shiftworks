using System.Collections.Generic;
using Shiftworks.Core.Interaction;
using Shiftworks.Items;
using Shiftworks.Multiplayer;
using UnityEngine;

namespace Shiftworks.Conveyors
{
    /// <summary>
    /// Terminal receiver for the line. Accepted items are destroyed immediately and
    /// tracked only as a count — the single source of truth for "how many are stored"
    /// is this int, never a pile of lingering GameObjects. Withdrawing spawns a fresh
    /// instance on demand and hands it to the player via CarryableItem's own pickup
    /// path, the same reuse pattern already used by MachineController's output collection.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class OutputStorage : MonoBehaviour, IConveyorReceiver, IInteractable, IConveyorConnectable
    {
        [SerializeField] private ItemDefinition acceptedItem;
        [SerializeField] private int capacity = 10;
        [SerializeField] private Transform pickupSpawnPoint;

        public int StoredCount { get; private set; }
        public bool IsFull => StoredCount >= capacity;

        /// <summary>(Stage 10) Overwrites the count for a save restore — storage only ever
        /// tracks a count, never GameObjects, so there is nothing else to reconstruct here.</summary>
        public void RestoreStoredCount(int count)
        {
            StoredCount = Mathf.Clamp(count, 0, capacity);
        }

        public string InteractionPrompt =>
            StoredCount > 0
                ? $"E - {acceptedItem.DisplayName} Al ({StoredCount}/{capacity})"
                : $"Depo Boş (0/{capacity})";

        public bool TryAccept(CarryableItem item)
        {
            // (Stage 13D.4) Explicit, defense-in-depth authority gate — a non-host client's own
            // conveyor must never feed this storage independently (see ConveyorSegment.
            // Update()'s identical reasoning). The host's own call always passes;
            // single-player is unaffected.
            if (!SimulationAuthority.IsAuthoritative)
            {
                return false;
            }

            if (item == null || acceptedItem == null || item.Definition != acceptedItem || IsFull)
            {
                return false;
            }

            Destroy(item.gameObject);
            StoredCount++;
            return true;
        }

        public bool TryWithdraw(IInteractor interactor, out CarryableItem output)
        {
            output = null;

            // (Stage 13D.4) Explicit, defense-in-depth authority gate — withdrawal is already
            // always routed through NetworkItemInteractionBridge on a remote client (see
            // PlayerInteractor), but this closes the same mutation path structurally in case
            // anything ever calls it directly.
            if (!SimulationAuthority.IsAuthoritative)
            {
                return false;
            }

            if (StoredCount <= 0 || acceptedItem == null || acceptedItem.WorldPrefab == null || pickupSpawnPoint == null)
            {
                return false;
            }

            GameObject spawned = Instantiate(acceptedItem.WorldPrefab, pickupSpawnPoint.position, pickupSpawnPoint.rotation);
            output = spawned.GetComponent<CarryableItem>();
            if (output == null)
            {
                Destroy(spawned);
                return false;
            }

            output.Interact(interactor);
            StoredCount--;
            return true;
        }

        public bool CanInteract(IInteractor interactor) => true;

        // Real withdrawal goes through TryWithdraw (called directly by PlayerInteractor,
        // same pattern as MachineController) so the caller gets the resulting
        // CarryableItem back and can track it as the carried item.
        public void Interact(IInteractor interactor)
        {
        }

        /// <summary>(Stage 13A) IConveyorConnectable — a storage bin is a pure terminal
        /// sink, so it only ever offers a single Input point (no dedicated marker exists
        /// today, so this falls back to the bin's own transform); it has no conveyor Output
        /// (withdrawal is a manual player action, not a belt hand-off).
        /// (Stage 13C post-closure fix) IsConnected now reflects the REAL scene-wide wiring via
        /// ConveyorConnectionFinder.IsInputOccupied instead of a permanently-false
        /// placeholder.</summary>
        public IReadOnlyList<ConveyorConnectionPoint> GetConnectionPoints()
        {
            return new[]
            {
                new ConveyorConnectionPoint($"{GetInstanceID()}:Input", ConnectionPointKind.Input,
                    transform.position, -transform.forward, ConveyorConnectionFinder.IsInputOccupied(this), this),
            };
        }
    }
}
