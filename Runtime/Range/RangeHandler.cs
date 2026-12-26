using System;
using UnityEngine;
using MyUnityPackage.Toolkit;

namespace MyUnityPackage.Interactions
{
    /// <summary>
    /// Handles proximity detection and distance tracking for a specific interaction point.
    /// Monitors whether the player is within range and broadcasts distance updates.
    /// 
    /// Workflow:
    /// 1. RangeChecker periodically calls CheckRange() with calculated distance
    /// 2. CheckRange() determines if player is in range (distance <= maxDistance)
    /// 3. When state changes (enter/exit range), fires onRangeEnter or onRangeExit
    /// 4. At each measure while in range, fires onPlayerMoveInRange with current distance
    /// 5. ConditionRange uses these events
    ///
    /// Setup:
    /// - Add to object you want to track proximity for
    /// - Set maxDistance (0 by default: never in range). The Z axis counts, even in 2D
    /// - One RangeChecker must exist in the scene
    /// </summary>
    public class RangeHandler : MonoBehaviour
    {
        /// <summary>Controls how this handler registers with RangeChecker system</summary>
        private enum RangeCheckerRegisterType { Auto, Manual }
        
        [Tooltip("Auto: registers to the RangeChecker by itself. Manual: by code, with RegisterToRangeChecker().")]
        [SerializeField] private RangeCheckerRegisterType rangeCheckerRegisterType = RangeCheckerRegisterType.Auto;

        [Tooltip("Point the distance is measured from. Empty: this object.")]
        [SerializeField] private Transform center;

        [Tooltip("The player is in range up to this distance, in units (cyan sphere in the Scene view). The Z axis counts, even in 2D.")]
        [SerializeField] private float maxDistance;

        [Tooltip("Check for an object that moves (e.g. a patrolling NPC): the distance is measured even while the player stands still.")]
        [SerializeField] private bool isMovingTarget = false;

        /// <summary>Fired when player enters the interaction range</summary>
        public event Action onRangeEnter;
        
        /// <summary>Fired when player exits the interaction range</summary>
        public event Action onRangeExit;
        
        /// <summary>Fired at each measure while player is in range (player or target moving). Parameter: current distance from player</summary>
        public event Action<float> onPlayerMoveInRange;

        /// <summary>Is player currently within range?</summary>
        private bool inRange = false;

        /// <summary>Returns the center point (this transform if center is null)</summary>
        public Transform Center { get => center != null ? center : transform; }
        
        /// <summary>Returns the maximum interaction distance</summary>
        public float MaxDistance { get => maxDistance; }
        
        /// <summary>Returns whether player is currently in range</summary>
        public bool InRange { get => inRange; }

        /// <summary>Returns whether this handler's target moves, requiring recalculation even when the player is stationary</summary>
        public bool IsMovingTarget { get => isMovingTarget; }

        private RangeChecker rangeChecker;

        /// <summary>True once Start() has made the first registration</summary>
        private bool hasStarted;

        /// <summary>Initialize: register automatically if set to Auto mode</summary>
        void Start()
        {
            hasStarted = true;
            if (rangeCheckerRegisterType == RangeCheckerRegisterType.Auto) RegisterToRangeChecker();
        }

        /// <summary>Re-register when enabled (in case disabled/enabled during gameplay)</summary>
        void OnEnable()
        {
            // Looked for again: it may have been created or replaced meanwhile. Not before Start(), which registers first
            if (rangeChecker == null && !(hasStarted && TryResolveRangeChecker())) return;

            if (rangeCheckerRegisterType == RangeCheckerRegisterType.Auto)
            {
                RegisterToRangeChecker();
            }
            else
            {
                // Still registered, but skipped while disabled: catch up even if the player does not move
                rangeChecker.forceCheck = true;
            }
        }

        /// <summary>Unregister when disabled to stop receiving distance checks</summary>
        void OnDisable()
        {
            // Notify listeners we're no longer in range, regardless of registration mode —
            // a Manual handler being disabled still needs to tell ConditionRange/effects it left range.
            SetInRange(false);

            if (rangeCheckerRegisterType == RangeCheckerRegisterType.Auto)
            {
                UnregisterFromRangeChecker();
            }
        }

        // Resolved on demand: another component's Start may call this handler before its own Start runs.
        // RangeChecker registers in Awake, so it is available as soon as any Start executes.
        private bool TryResolveRangeChecker()
        {
            if (rangeChecker == null)
                rangeChecker = ServiceLocator.GetService<RangeChecker>();
            return rangeChecker != null;
        }

        /// <summary>Register this handler with RangeChecker to start receiving distance updates</summary>
        public void RegisterToRangeChecker()
        {
            if (!TryResolveRangeChecker())
            {
                MUPLogger.Warning($"RangeHandler on '{gameObject.name}': RegisterToRangeChecker() found no RangeChecker.", this);
                return;
            }
            rangeChecker.AddRangeElement(this);
        }

        /// <summary>Unregister from RangeChecker to stop receiving distance updates</summary>
        public void UnregisterFromRangeChecker()
        {
            if (rangeChecker != null) rangeChecker.RemoveRangeElement(this);
        }

        /// <summary>Force RangeChecker to immediately calculate distance (useful for initialization)</summary>
        public void ForceCalculateRange()
        {
            if (!TryResolveRangeChecker())
            {
                MUPLogger.Warning($"RangeHandler on '{gameObject.name}': ForceCalculateRange() called before RangeChecker is available.", this);
                return;
            }
            rangeChecker.CalculateRange(this);
        }

        /// <summary>
        /// Called by RangeChecker with calculated distance.
        /// Updates range state and broadcasts appropriate events.
        /// </summary>
        /// <param name="pDistance">Current distance from player to this object's center</param>
        public void CheckRange(float pDistance)
        {
            SetInRange(pDistance <= maxDistance);
            if (inRange)
            {
                // Broadcast distance to listeners (e.g., icon scaling effects)
                onPlayerMoveInRange?.Invoke(pDistance);
            }
        }

        /// <summary>
        /// Sets the range state and fires enter/exit events if state changed.
        /// Called by CheckRange() after distance comparison.
        /// </summary>
        /// <param name="pIsInRange">True if player is now in range, false otherwise</param>
        public void SetInRange(bool pIsInRange)
        {
            if (inRange == pIsInRange) return;

            inRange = pIsInRange;
            if (inRange)
            {
                onRangeEnter?.Invoke();
            }
            else
            {
                onRangeExit?.Invoke();
            }
        }

        #region Utility
#if UNITY_EDITOR
        /// <summary>Color for range visualization gizmo in scene view</summary>
        private Color gizmoColor = Color.cyan; 

        /// <summary>Show interaction range as wireframe sphere in scene editor</summary>
        private void OnDrawGizmos()
        {
            Gizmos.color = gizmoColor;
            Gizmos.DrawWireSphere(Center.position, maxDistance); 
        }
#endif
        #endregion
    }
}
