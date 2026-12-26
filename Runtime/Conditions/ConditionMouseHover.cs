using UnityEngine.EventSystems;

namespace MyUnityPackage.Interactions
{
    /// <summary>
    /// Condition that checks if the mouse pointer is hovering over this object (UI, 2D or 3D).
    /// Needs an EventSystem in the scene, and a raycaster: GraphicRaycaster on the Canvas (UI),
    /// Physics Raycaster (3D) or Physics 2D Raycaster (2D) on the camera, with a collider on the object.
    /// </summary>
    public class ConditionMouseHover : ACondition, IPointerEnterHandler, IPointerExitHandler
    {
        /// <summary>Called when pointer enters on this element (via EventSystem)</summary>
        public void OnPointerEnter(PointerEventData eventData)
        {
            OnConditionMet(true);
        }

        /// <summary>Called when pointer exits on this element (via EventSystem)</summary>
        public void OnPointerExit(PointerEventData eventData)
        {
            OnConditionMet(false);
        }

        /// <summary>Reset hover state on disable — EventSystem won't fire OnPointerExit on disabled objects</summary>
        private void OnDisable()
        {
            ResetReadyState();
        }
    }
}
