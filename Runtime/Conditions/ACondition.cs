using System;
using UnityEngine;

namespace MyUnityPackage.Interactions
{
    /// <summary>
    /// Abstract base class for all conditions in the Interaction System.
    /// Conditions are checks that must pass before interactions can be executed.
    /// Examples: player proximity (ConditionRange), mouse hover (ConditionMouseHover), item possession, etc.
    /// 
    /// Workflow:
    /// 1. Derived classes implement condition-specific logic (e.g., checking distance, hover state)
    /// 2. When condition state changes, OnConditionMet() is called to notify subscribers
    /// 3. AInteractable listens to these events via onConditionMet and decides if interaction can proceed
    /// 4. If all required conditions are ready, the interaction can be triggered
    /// </summary>
    public abstract class ACondition : MonoBehaviour
    {
        /// <summary>Determines if this condition should evaluate to true or false (inverts the check if false). Useful for "NOT" logic</summary>
        [SerializeField] protected bool shouldBeTrue = true;
        
        /// <summary>If true, this condition is mandatory for effects to execute. If false, it only blocks interaction but not effect</summary>
        public bool requiredForEffects;
        
        /// <summary>Current state of this condition (true = satisfied, false = not satisfied). Updated by derived classes</summary>
        protected bool isReady = false;

        /// <summary>Event fired when this condition's state changes. Parameter: true if condition is now met, false if not met</summary>
        public event Action<bool> onConditionMet;
        
        /// <summary>
        /// Evaluates the condition, applying the shouldBeTrue inversion if needed.
        /// Do NOT override this — override EvaluateCondition() instead.
        /// </summary>
        public bool CheckCondition()
        {
            bool result = EvaluateCondition();
            return shouldBeTrue ? result : !result;
        }

        /// <summary>
        /// Implement the actual condition logic here.
        /// Return true if the condition is naturally satisfied, false otherwise.
        /// The shouldBeTrue flag is applied automatically by CheckCondition().
        /// </summary>
        protected abstract bool EvaluateCondition();

        /// <summary>
        /// Called by derived classes when the condition state changes.
        /// Broadcasts the state change to all subscribers (mainly AInteractable components listening for condition changes).
        /// Update the state read by EvaluateCondition() first: subscribers receive CheckCondition(), so that
        /// an inverted condition (shouldBeTrue = false) tells them the same thing as when they read it.
        /// </summary>
        /// <param name="conditionMet">New state of the condition, before inversion (not sent as is)</param>
        protected virtual void OnConditionMet(bool conditionMet)
        {
            onConditionMet?.Invoke(CheckCondition());
        }

        /// <summary>
        /// Resets isReady to false and notifies listeners, but only if it was previously true
        /// (avoids a spurious notify). Listeners always receive false: turning a condition off, even an
        /// inverted one, never enters an interaction. Call this from OnDisable() in derived classes that track
        /// an external enter/exit state (proximity, hover, etc.) so listeners aren't left with a
        /// stale "condition met" state once this condition stops being able to update itself.
        /// </summary>
        protected void ResetReadyState()
        {
            if (isReady)
            {
                isReady = false;
                onConditionMet?.Invoke(false);
            }
        }
    }
}