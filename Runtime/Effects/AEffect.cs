using UnityEngine;

namespace MyUnityPackage.Interactions
{
    /// <summary>
    /// Abstract base class for all effects in the Interaction System.
    /// Effects are visual/audio/gameplay responses that occur during interaction lifecycle.
    /// 
    /// Workflow:
    /// 1. AInteractable manages when effects are activated/deactivated
    /// 2. Trigger events (onEnter/onExit/onInteract) invoke corresponding effect methods
    /// 3. Derived classes override only the stages they need (UI updates, sounds, animations, etc.)
    /// </summary>
    public abstract class AEffect : MonoBehaviour
    {
        /// <summary>Called when the interaction becomes active/enabled. Use for initialization or showing UI</summary>
        public virtual void ActivateEffect() { }

        /// <summary>
        /// Called when the interaction is disabled by Disable(), or used up. Use for cleanup or hiding UI.
        /// Not called when only its GameObject is deactivated
        /// </summary>
        public virtual void DeactivateEffect() { }

        /// <summary>Called when conditions for interaction are met (e.g., player enters trigger zone). Use for entrance animations/sounds</summary>
        public virtual void EnterEffect() { }

        /// <summary>
        /// Called when the player leaves or a required condition is lost, at the end of each interaction,
        /// and when the GameObject is deactivated meanwhile. Use for exit animations/sounds
        /// </summary>
        public virtual void ExitEffect() { }

        /// <summary>Called when player actively interacts (click, collision, etc.). Use for interaction feedback</summary>
        public virtual void InteractEffect() { }
    }
}
