using UnityEngine;

namespace MyUnityPackage.Interactions
{
    /// <summary>
    /// Trigger that detects physical 3D collisions with the player.
    /// Fires interaction events when player collides with this object (using 3D physics colliders).
    ///
    /// Workflow:
    /// 1. Listens to OnCollisionEnter/OnCollisionExit events (3D physics)
    /// 2. Checks if colliding object is on the specified layerMask
    /// 3. Fires onEnter and onInteract when collision detected
    /// 4. Fires onExit when collision stops
    ///
    /// Setup:
    /// - Requires Collider (not trigger) on this object and player
    /// - At least one of the two needs a non-kinematic Rigidbody
    /// - Set layerMask to match player's layer
    /// - Use for 3D gameplay interactions (pushing, running into NPCs, etc.)
    ///
    /// Note: For trigger zones, use InteractionTriggerZone instead (with isTrigger = true)
    /// </summary>
    public class InteractionTriggerCollider : AZoneTrigger
    {
        /// <summary>Called by physics when this collider collides with another collider</summary>
        public void OnCollisionEnter(Collision col)
        {
            ColliderEntered(col.gameObject, col.collider);
        }

        /// <summary>Called by physics when collision with another collider stops</summary>
        private void OnCollisionExit(Collision col)
        {
            ColliderExited(col.collider);
        }
    }
}
