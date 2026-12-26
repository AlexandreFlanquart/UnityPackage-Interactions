using System.Collections.Generic;
using UnityEngine;
using MyUnityPackage.Toolkit;

namespace MyUnityPackage.Interactions
{
    /// <summary>
    /// Central manager for distance/range calculations in the Interaction System.
    /// Periodically calculates distances between player and all RangeHandler objects.
    /// 
    /// Workflow:
    /// 1. RangeHandler objects register themselves with AddRangeElement()
    /// 2. RangeChecker periodically checks distances while it is active
    /// 3. For each RangeHandler, calculates distance and calls CheckRange()
    /// 4. Only recalculates when player position changes (optimization)
    /// 
    /// Optimization:
    /// - Only updates when player actually moves (currentPlayerPos != player.position)
    /// - Configurable check frequency (checkFrequency) to balance performance vs responsiveness
    /// - Can force the next check with forceCheck = true, or measure one handler at once with RangeHandler.ForceCalculateRange()
    /// 
    /// Setup:
    /// - Add to an empty GameObject in your scene
    /// - Assign the player transform, or call SetPlayer() if the player is spawned at runtime
    /// - Adjust checkFrequency if needed (0.1s = 10 checks per second by default)
    /// </summary>
    public class RangeChecker : MonoBehaviour
    {    
        [Tooltip("Player to measure the distances from. Empty: call SetPlayer() once it is spawned.")]
        [SerializeField] private Transform player;

        [Tooltip("Seconds between two checks. Lower = more responsive but more CPU usage.")]
        [SerializeField] private float checkFrequency = 0.1f;

        /// <summary>Cached player position from last check (used to detect movement)</summary>
        private Vector3 currentPlayerPos;
        
        /// <summary>List of all registered RangeHandler objects to check distances for</summary>
        private List<RangeHandler> rangeHandlers = new List<RangeHandler>();

        /// <summary>False after StopCalculating()</summary>
        private bool isCalculating = true;

        /// <summary>Time.time of the next periodic check</summary>
        private float nextCheckTime;

        /// <summary>Force next check even if player hasn't moved (useful for initialization)</summary>
        [Tooltip("Force the next check even if the player has not moved.")]
        public bool forceCheck = false;

        /// <summary>False without a player, or while it is inactive: nobody is in range</summary>
        private bool HasPlayer => player != null && player.gameObject.activeInHierarchy;

        void Awake()
        {
            ServiceLocator.AddService<RangeChecker>(gameObject, true);
        }

        void Start()
        {
            if (player == null)
                MUPLogger.Warning($"RangeChecker on '{gameObject.name}': no player assigned — nobody is in range until SetPlayer() is called.", this);
        }

        void Update()
        {
            if (!isCalculating || Time.time < nextCheckTime) return;

            nextCheckTime = Time.time + checkFrequency;
            CalculateRange();
        }

        /// <summary>Resume the periodic distance checks after StopCalculating() (they run by default)</summary>
        public void StartCalculating()
        {
            isCalculating = true;
        }

        /// <summary>Stop the periodic distance checks until StartCalculating() is called</summary>
        public void StopCalculating()
        {
            isCalculating = false;
        }

        /// <summary>
        /// Change the tracked player (spawned or swapped at runtime) and update every range at once.
        /// With null, or while the player is inactive, every handler is out of range.
        /// </summary>
        /// <param name="newPlayer">Transform of the new player, or null if there is none</param>
        public void SetPlayer(Transform newPlayer)
        {
            player = newPlayer;
            forceCheck = true;
            CalculateRange();
        }

        /// <summary>
        /// Register a RangeHandler to be monitored for distance changes.
        /// Also calculates its distance immediately.
        /// </summary>
        /// <param name="rangeHandler">The RangeHandler component to add to monitoring list</param>
        public void AddRangeElement(RangeHandler rangeHandler)
        {
            if (!rangeHandlers.Contains(rangeHandler))
            {
                rangeHandlers.Add(rangeHandler);
                CalculateRange(rangeHandler);
            }
        }

        /// <summary>
        /// Unregister a RangeHandler from being monitored.
        /// Called when RangeHandler is disabled or destroyed.
        /// </summary>
        /// <param name="rangeHandler">The RangeHandler component to remove from monitoring list</param>
        public void RemoveRangeElement(RangeHandler rangeHandler)
        {
            rangeHandlers.Remove(rangeHandler);
        }

        /// <summary>
        /// Calculate distances for all registered RangeHandler objects.
        /// Only updates if player has moved since last check (optimization).
        /// Can be forced with forceCheck flag.
        /// </summary>
        private void CalculateRange()
        {
            bool hasPlayer = HasPlayer;

            // Recalculate every handler if the player moved, is gone, or force flag is set;
            // moving-target handlers (e.g. patrolling NPCs) are recalculated regardless.
            bool shouldForceAll = forceCheck || !hasPlayer || currentPlayerPos != player.position;
            forceCheck = false;
            if (hasPlayer) currentPlayerPos = player.position;

            for (int i = rangeHandlers.Count - 1; i >= 0; i--)
            {
                // A range event may have unregistered several handlers at once (e.g. a room being closed)
                if (i >= rangeHandlers.Count) continue;

                RangeHandler handler = rangeHandlers[i];
                if (handler == null) { rangeHandlers.RemoveAt(i); continue; }
                // Registered in Manual mode, then disabled: it already told its listeners it left the range
                if (!handler.isActiveAndEnabled) continue;

                if (shouldForceAll || handler.IsMovingTarget) CalculateRange(handler);
            }
        }

        /// <summary>
        /// Calculate distance for a specific RangeHandler and update its range state.
        /// Called by CalculateRange() for each registered handler.
        /// </summary>
        /// <param name="pRangeHandler">The RangeHandler to calculate distance for</param>
        public void CalculateRange(RangeHandler pRangeHandler)
        {
            if (!HasPlayer)
            {
                // Once back, even at the same place, the player must be measured again
                forceCheck = true;
                pRangeHandler.SetInRange(false);
                return;
            }

            // Calculate distance between player and this handler's center
            float dist = Vector3.Distance(player.position, pRangeHandler.Center.position);
            
            // Notify the handler of the current distance
            pRangeHandler.CheckRange(dist);
        }
    }
}