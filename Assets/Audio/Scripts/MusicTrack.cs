using UnityEngine;

[System.Serializable]
public class MusicTrack
{
    public AudioClip clip;
    [Range(0f, 1f)] public float volumeMultiplier = 1f;
    public string trackName;
}
