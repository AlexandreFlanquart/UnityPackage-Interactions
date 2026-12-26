using System;
using UnityEngine.EventSystems;

namespace MyUnityPackage.Interactions
{
    /// <summary>
    /// Trigger that interacts when the player clicks or touches this object (UI, 2D or 3D). No enter or exit phase.
    /// Needs an EventSystem in the scene, and a raycaster: GraphicRaycaster on the Canvas (UI),
    /// Physics Raycaster (3D) or Physics 2D Raycaster (2D) on the camera, with a collider on the object.
    /// </summary>
    public class InteractionTriggerPointer : AInteractionTrigger, IPointerClickHandler
    {
        /// <summary>Event fired when player clicks on this object</summary>
        public override event Action onInteract;

        /// <summary>Called by EventSystem when pointer clicks this element, with any mouse button. Only a left click or a touch interacts</summary>
        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left) onInteract?.Invoke();
        }
    }
}
