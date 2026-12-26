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
        [Tooltip("Unchecked: the condition is inverted (e.g. NOT in range).")]
        [SerializeField] protected bool shouldBeTrue = true;

        /// <summary>
        /// If true, EnterEffect waits for this condition. If false, only the interaction does,
        /// unless no condition of the interactable is required: they then all are
        /// </summary>
        [Tooltip("Checked: the enter effects wait for this condition. Unchecked: only the interaction does. If no condition is checked, they all count.")]
        public bool requiredForEffects;

        /// <summary>Current state of this condition, before the shouldBeTrue inversion. Updated by OnConditionMet()</summary>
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

        /// <summary>State of the condition, before the shouldBeTrue inversion. Override it only if the state is not kept in isReady</summary>
        protected virtual bool EvaluateCondition() => isReady;

        /// <summary>
        /// To call when the state of the condition changes: keeps it in isReady, then tells the subscribers
        /// (mainly AInteractable) the result of CheckCondition(), with shouldBeTrue applied.
        /// </summary>
        /// <param name="conditionMet">New state of the condition, before inversion</param>
        protected virtual void OnConditionMet(bool conditionMet)
        {
            isReady = conditionMet;
            onConditionMet?.Invoke(CheckCondition());
        }

        /// <summary>
        /// Resets isReady to false and notifies listeners, but only if it was previously true
        /// (avoids a spurious notify). Listeners always receive false: turning off an inverted condition does not
        /// enter the interaction, but no longer blocks it. Call this from OnDisable() in derived classes that track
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