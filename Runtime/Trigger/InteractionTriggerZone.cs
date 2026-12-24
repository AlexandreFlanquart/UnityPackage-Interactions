using UnityEngine;

namespace MyUnityPackage.Interactions
{
    /// <summary>
    /// Trigger that detects when objects enter/exit a 3D trigger zone.
    /// Fires interaction events when player enters/exits the collider (using 3D physics).
    ///
    /// Workflow:
    /// 1. Requires a Collider with "Is Trigger" enabled (3D trigger zone)
    /// 2. Listens to OnTriggerEnter/OnTriggerExit physics events
    /// 3. Checks if entering object is on the specified layerMask
    /// 4. Fires onEnter and onInteract when player enters zone
    /// 5. Fires onExit when player leaves zone
    ///
    /// Setup:
    /// - Collider must have "Is Trigger" = true
    /// - Player object must have a non-trigger Collider and Rigidbody
    /// - Set layerMask to match player's layer
    /// - Use for 3D games with proximity-based interactions
    /// - Use a single trigger collider per zone
    /// - To turn the zone off, disable this component or its GameObject: 3D physics reports no exit when only the collider is disabled
    ///
    /// Note: For 2D games, use InteractionTriggerZone2D instead
    /// Note: For collision-based (non-trigger) interactions, use InteractionTriggerCollider
    /// Note: To interact with a key once inside, assign this zone to an InteractionTriggerInput
    /// </summary>
    public class InteractionTriggerZone : AZoneTrigger
    {
        /// <summary>Called by physics when an object enters this trigger zone</summary>
        void OnTriggerEnter(Collider other)
        {
            ColliderEntered(other.gameObject, other);
        }

        /// <summary>Called by physics when an object exits this trigger zone</summary>
        void OnTriggerExit(Collider other)
        {
            ColliderExited(other);
        }
    }
}
