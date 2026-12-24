using System;
using UnityEngine;
#if MUP_INPUTSYSTEM && ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace MyUnityPackage.Interactions
{
    /// <summary>
    /// Trigger for "come closer, then press a key or a button".
    /// The player interacts with an Input System action, or with a UI button calling Interact().
    ///
    /// Setup, one of:
    /// - With a zone: assign an InteractionTriggerZone, InteractionTriggerZone2D or InteractionTriggerCollider to zone.
    ///   It decides when the player enters and exits, and the action is ignored outside
    /// - Without a zone: add a ConditionRange (or any other condition) to the AInteractable.
    ///   With neither, the action works from anywhere
    ///
    /// Then assign this component, not the zone, to the AInteractable.
    /// </summary>
    public class InteractionTriggerInput : AInteractionTrigger
    {
        [Tooltip("Optional: physics trigger the player must be in to interact. Empty: the conditions of the interactable decide.")]
        [SerializeField] private AZoneTrigger zone;

        /// <summary>Is the player in the zone, as told to the listeners? Always false without a zone</summary>
        private bool isInZone;

#if MUP_INPUTSYSTEM && ENABLE_INPUT_SYSTEM
        [Tooltip("Action that interacts. Enabled by this component if nobody did, never disabled: other objects may share it. Optional if only Interact() is used.")]
        [SerializeField] private InputActionReference interactAction;

        private InputAction action;
#endif

        /// <summary>Event fired when the player enters the zone (never without a zone)</summary>
        public override event Action onEnter;

        /// <summary>Event fired when the player exits the zone (never without a zone)</summary>
        public override event Action onExit;

        /// <summary>Event fired by the action or Interact(), unless the player is outside the zone</summary>
        public override event Action onInteract;

        /// <inheritdoc/>
        public override bool? IsPlayerInside => zone != null ? isInZone : null;

        private void OnEnable()
        {
#if MUP_INPUTSYSTEM && ENABLE_INPUT_SYSTEM
            action = interactAction != null ? interactAction.action : null;
            if (action != null)
            {
                action.performed += OnActionPerformed;
                if (!action.enabled) action.Enable();
            }
#endif

            if (zone == null) return;

            zone.onEnter += OnZoneEnter;
            zone.onExit += OnZoneExit;
            // Last: an enter effect may disable this component
            if (zone.IsPlayerInside == true) OnZoneEnter();
        }

        private void OnDisable()
        {
            if (zone != null)
            {
                zone.onEnter -= OnZoneEnter;
                zone.onExit -= OnZoneExit;
                if (isInZone) OnZoneExit();
            }

#if MUP_INPUTSYSTEM && ENABLE_INPUT_SYSTEM
            if (action != null) action.performed -= OnActionPerformed;
#endif
        }

        /// <summary>Interacts as if the key was pressed. To call from a UI button (touch screens)</summary>
        public void Interact()
        {
            if (!isActiveAndEnabled || IsPlayerInside == false) return;
            onInteract?.Invoke();
        }

        private void OnZoneEnter()
        {
            isInZone = true;
            onEnter?.Invoke();
        }

        private void OnZoneExit()
        {
            isInZone = false;
            onExit?.Invoke();
        }

#if MUP_INPUTSYSTEM && ENABLE_INPUT_SYSTEM
        private void OnActionPerformed(InputAction.CallbackContext context) => Interact();
#endif
    }
}
