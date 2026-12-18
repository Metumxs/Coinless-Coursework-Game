using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Handles Player's audio-related animation events.
/// </summary>
public class PlayerAnimationEventsAudioHandler : MonoBehaviour
{
    [Range(0f, 1f)]
    [SerializeField] private float _footstepsVolume = 0f;

    public void OnPlayerFootstep(int variant)
    {
        List<AudioClip> clips = AudioManager.Instance.FootstepSounds;

        if (clips == null || clips.Count == 0)
        {
            Debug.LogWarning("Footstep clips not assigned in AudioManager!");
            return;
        }
        
        // Ensure the variant index is within bounds
        int index = Mathf.Abs(variant) % clips.Count;
        
        AudioClip selectedClip = clips[index];
        AudioManager.Instance.PlaySFX(selectedClip, _footstepsVolume);
        Debug.Log("Playing footstep sound: " + " (" + index + ") at volume: " + _footstepsVolume); 
    }
}

