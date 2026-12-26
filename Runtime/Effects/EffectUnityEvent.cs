using UnityEngine;
using UnityEngine.Events;

namespace MyUnityPackage.Interactions
{
    /// <summary>
    /// Effect implementation that invokes UnityEvents.
    /// 
    /// Workflow:
    /// 1. AInteractable calls appropriate effect method based on interaction state
    /// 2. This component invokes the corresponding UnityEvent
    /// 
    /// Setup:
    /// - Assign UnityEvent handlers in Inspector for each lifecycle stage
    /// - Can call methods on any component without writing new code
    /// </summary>
    public class EffectUnityEvent : AEffect
    {
        [Tooltip("The interaction becomes available.")]
        [SerializeField] private UnityEvent onEnableUEvent;

        [Tooltip("The interaction is disabled by Disable(), or used up.")]
        [SerializeField] private UnityEvent onDisableUEvent;

        [Tooltip("The player enters, and the required conditions are met.")]
        [SerializeField] private UnityEvent onEnterUEvent;

        [Tooltip("The player leaves, a required condition is lost, or an interaction ends.")]
        [SerializeField] private UnityEvent onExitUEvent;

        [Tooltip("The player interacts.")]
        [SerializeField] private UnityEvent onInteractUEvent;

        /// <summary>Invokes onEnableUEvent</summary>
        public override void ActivateEffect()
        {
            onEnableUEvent?.Invoke();
        }

        /// <summary>Invokes onDisableUEvent</summary>
        public override void DeactivateEffect()
        {
            onDisableUEvent?.Invoke();
        }

        /// <summary>Invokes onEnterUEvent</summary>
        public override void EnterEffect()
        {
            onEnterUEvent?.Invoke();
        }

        /// <summary>Invokes onExitUEvent</summary>
        public override void ExitEffect()
        {
            onExitUEvent?.Invoke();
        }

        /// <summary>Invokes onInteractUEvent</summary>
        public override void InteractEffect()
        {
            onInteractUEvent?.Invoke();
        }
    }
}
