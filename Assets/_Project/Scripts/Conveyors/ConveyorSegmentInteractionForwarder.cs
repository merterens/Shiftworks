using Shiftworks.Core.Interaction;
using UnityEngine;

namespace Shiftworks.Conveyors
{
    /// <summary>
    /// (Stage 13C.3) PlayerInteractor's single raycast requires the IInteractable component to
    /// live on the exact GameObject the ray hits — but ConveyorModule_Straight's own
    /// raycastable Collider sits on its "BeltVisual" child, not the root where ConveyorSegment
    /// lives (so items have a physical surface to rest on without the segment's own transform
    /// needing one). This tiny forwarder goes on that same child instead, and does nothing on
    /// its own — it only forwards to the real ConveyorSegment on its parent, which owns every
    /// bit of the actual reversal logic and validation. No new raycast or key system, exactly
    /// the one PlayerInteractor already runs.
    /// </summary>
    public class ConveyorSegmentInteractionForwarder : MonoBehaviour, IInteractable
    {
        private ConveyorSegment _segment;

        private void Awake()
        {
            _segment = GetComponentInParent<ConveyorSegment>();
        }

        public string InteractionPrompt => "Konveyör hattının yönünü değiştir — E";

        public bool CanInteract(IInteractor interactor) => _segment != null && _segment.CanReverseDirection;

        public void Interact(IInteractor interactor) => _segment.RequestDirectionReversal();
    }
}
