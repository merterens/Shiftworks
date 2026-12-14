using Shiftworks.Core.Interaction;
using Shiftworks.Economy;
using UnityEngine;

namespace Shiftworks.Conveyors
{
    /// <summary>
    /// (Stage 13B) World entry point for the conveyor build mode — unlike
    /// MachineShopTerminal there is no modal shop panel yet (only one ConveyorDefinition
    /// exists at this stage, so there is nothing to choose between); pressing E jumps
    /// straight into ConveyorPlacementController's two-click start/end flow. Cost is NOT
    /// charged here — only once the player's actual route length is known at confirm time
    /// (see ConveyorPlacementController), since a conveyor's price depends on how long a
    /// line the player draws, unlike a machine's fixed price.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class ConveyorShopTerminal : MonoBehaviour, IInteractable
    {
        [SerializeField] private ConveyorDefinition conveyorDefinition;
        [SerializeField] private EconomyManager economyManager;

        public ConveyorDefinition Definition => conveyorDefinition;
        public EconomyManager EconomyManager => economyManager;

        public string InteractionPrompt => "E - Konveyör İnşa Modu";

        public bool CanInteract(IInteractor interactor) => true;

        // Fulfils the interface; the real behavior needs PlayerInteractor's own
        // ConveyorPlacementController reference, so PlayerInteractor calls BeginBuildMode
        // directly instead of routing through this no-op (same split MachineShopTerminal
        // already uses for OpenPanel).
        public void Interact(IInteractor interactor)
        {
        }
    }
}
