using System;
using System.Collections.Generic;
using UnityEngine;

namespace MyUnityPackage.Interactions
{
    /// <summary>
    /// Base of the physics triggers (3D zone, 2D zone, collision). Remembers which colliders are inside, so that
    /// a player made of several colliders enters with the first one and exits with the last one.
    /// </summary>
    public abstract class AZoneTrigger : AInteractionTrigger
    {
        [Tooltip("Layers that can trigger the interaction (typically the player's). Nothing by default: the trigger then never reacts. All the colliders on these layers count, triggers included.")]
        [SerializeField] private LayerMask layerMask;

        /// <summary>Event fired when the player enters</summary>
        public override event Action onEnter;

        /// <summary>Event fired when the player exits, or can no longer be inside (deactivated, destroyed, trigger disabled)</summary>
        public override event Action onExit;

        /// <summary>Event fired right after onEnter: entering is interacting</summary>
        public override event Action onInteract;

        /// <summary>
        /// Colliders currently inside (Collider or Collider2D). Still updated while only the component is disabled:
        /// physics keeps calling it, and will not report them again when it is enabled
        /// </summary>
        private readonly List<Component> occupants = new List<Component>();

        /// <summary>
        /// Trigger collider of a 3D zone. Null when not needed: 2D physics reports every exit, and a contact has no volume
        /// </summary>
        protected Collider zoneCollider;

        /// <inheritdoc/>
        public override bool? IsPlayerInside => isActiveAndEnabled && occupants.Count > 0;

        /// <summary>To call when physics reports a new collider inside</summary>
        /// <param name="source">GameObject whose layer is compared to the layer mask</param>
        /// <param name="other">Collider or Collider2D that entered</param>
        protected void ColliderEntered(GameObject source, Component other)
        {
            if (!IsInLayerMask(source, layerMask)) return;

            // Already inside: its exit was never reported (e.g. zone collider turned off, then on), so it enters again
            if (occupants.Contains(other)) occupants.Clear();
            occupants.Add(other);
            if (occupants.Count == 1 && isActiveAndEnabled) Enter();
        }

        /// <summary>To call when physics reports that a collider left</summary>
        protected void ColliderExited(Component other)
        {
            if (occupants.Remove(other) && occupants.Count == 0 && isActiveAndEnabled) onExit?.Invoke();
        }

        /// <summary>Reports a player who entered while only the component was disabled</summary>
        protected virtual void OnEnable()
        {
            RemoveLostOccupants();
            if (occupants.Count > 0) Enter();
        }

        protected virtual void OnDisable()
        {
            if (occupants.Count == 0) return;

            // Physics reports the colliders again when the GameObject is reactivated
            if (!gameObject.activeInHierarchy) occupants.Clear();
            onExit?.Invoke();
        }

        protected virtual void FixedUpdate()
        {
            if (occupants.Count == 0) return;

            RemoveLostOccupants();
            if (occupants.Count == 0) onExit?.Invoke();
        }

        private void Enter()
        {
            onEnter?.Invoke();
            // An enter effect may have disabled this trigger
            if (IsPlayerInside == true) onInteract?.Invoke();
        }

        /// <summary>3D physics reports no exit for a collider turned off or destroyed while inside, even if it is turned on again elsewhere</summary>
        private void RemoveLostOccupants()
        {
            for (int i = occupants.Count - 1; i >= 0; i--)
            {
                if (!CanBeInside(occupants[i])) occupants.RemoveAt(i);
            }
        }

        private bool CanBeInside(Component other)
        {
            if (other == null || !other.gameObject.activeInHierarchy) return false;
            if (!(other is Collider collider3D)) return ((Behaviour)other).enabled;
            if (zoneCollider == null) return collider3D.enabled;
            return collider3D.enabled && zoneCollider.enabled && zoneCollider.bounds.Intersects(collider3D.bounds);
        }
    }
}
