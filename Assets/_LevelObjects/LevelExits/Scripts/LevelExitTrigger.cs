using UnityEngine;

/// <summary>
/// Handles the triggering level exit logic.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class LevelExitTrigger : MonoBehaviour
{
    private bool _hasTriggered = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // If already triggered, do nothing
        if (_hasTriggered) return;
        
        // Check if the collision is with the player
        if (other.gameObject.layer != LayerMask.NameToLayer("Player")) return;

        // Mark as triggered and invoke the level exit event
        _hasTriggered = true;
        EventsManager.Instance.PlayerTriggerLevelExit();
    }
}

