using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace MyUnityPackage.Interactions
{
    /// <summary>
    /// Simple interaction that executes a UnityEvent and waits for a delay before completing.
    /// Useful for time-delayed interactions (door opening, chest opening, NPC dialogue, etc.).
    /// 
    /// Workflow:
    /// 1. AInteractable triggers this component's onInteractAction
    /// 2. StartSimpleAction() is called
    /// 3. OnInteractionStarted UnityEvent is invoked (for animations, sounds, etc.)
    /// 4. Waits for actionDelay seconds
    /// 5. Calls EndInteraction() to complete the interaction
    /// 
    /// Setup:
    /// - Configure OnInteractionStarted event with desired callbacks
    /// - Set actionDelay to control how long the action takes to complete
    /// </summary>
    public class SimpleAction : AInteractable
    {
        [Tooltip("What happens when the player interacts.")]
        [SerializeField] protected UnityEvent OnInteractionStarted = default;

        [Tooltip("Duration of the interaction, in seconds. The player can interact again only once it is over.")]
        [SerializeField] protected float actionDelay = 1f;

        /// <summary>Delay in progress, ends the interaction</summary>
        private Coroutine waitDelay;
       
        /// <summary>Called by AInteractable during initialization. Sets up interaction callback</summary>
        protected override void Init()
        {
            // Subscribe to interaction trigger
            onInteractAction += StartSimpleAction;
        }

        /// <summary>Called when player interacts. Invokes the action event and starts the delay timer</summary>
        public void StartSimpleAction()
        {
            if (!gameObject.activeInHierarchy) return;

            OnInteractionStarted?.Invoke();
            // The event may have deactivated this object
            if (!gameObject.activeInHierarchy) return;

            // The delay of an interaction interrupted by Disable() must not end this one
            if (waitDelay != null) StopCoroutine(waitDelay);
            waitDelay = StartCoroutine(WaitDelay(actionDelay));
        }

        /// <summary>Waits for the specified delay, then ends the interaction</summary>
        private IEnumerator WaitDelay(float delay)
        {
            yield return new WaitForSeconds(delay);
            EndInteraction();
        }
    }
}