using UnityEngine;
using System.Collections.Generic;

public class AudioManager : BaseManagerMonoBehavior
{
    private static AudioManager _instance;
    public static AudioManager Instance => _instance;

    [Header("Master Volume")]
    [Range(0f, 1f)] [SerializeField] private float _masterVolume = 1f;
    [Range(0f, 1f)] [SerializeField] private float _musicMasterVolume = 1f;
    [Range(0f, 1f)] [SerializeField] private float _sfxMasterVolume = 1f;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource _musicAudioSource;
    [SerializeField] private AudioSource _sfxAudioSource;
    
    [Header("Default Content")]
    [SerializeField] private MusicTrack _defaultMusic;
    [SerializeField] private List<AudioClip> _footstepSounds;
    
    public List<AudioClip> FootstepSounds => _instance._footstepSounds;

    private bool _isMusicEnabled = true;
    private bool _isSFXEnabled = true;
    
    private float _defaultMusicVolume = 1.0f;
    private float _currentMusicVolumeMultiplier = 1.0f;

    private void Awake()
    {
        _instance = CreateSingletonInstance<AudioManager>(ref _instance);
        Initialize();
    }
    
    protected override void Initialize()
    {
        if (_musicAudioSource != null)
            _defaultMusicVolume = _musicAudioSource.volume;
        else
            Debug.LogError("MusicAudioSource not set in inspector!");

        if (_sfxAudioSource == null)
            Debug.LogError("SFXAudioSource not set in inspector!");
            
        UpdateMusicVolume();
        UpdateSFXVolume();
    }

    private void UpdateMusicVolume()
    {
        if (_musicAudioSource != null)
        {
            float calculatedVolume = _defaultMusicVolume * _musicMasterVolume * _masterVolume * _currentMusicVolumeMultiplier;
            _musicAudioSource.volume = calculatedVolume;
        }
    }
    
    private void UpdateSFXVolume()
    {
        if (_sfxAudioSource != null)
        {
            _sfxAudioSource.volume = _sfxMasterVolume * _masterVolume;
        }
    }

    public void PlayMusic(MusicTrack musicTrack)
    {
        if (!_isMusicEnabled || musicTrack == null || musicTrack.clip == null)
            return;
            
        _currentMusicVolumeMultiplier = musicTrack.volumeMultiplier;
        PlayMusicClip(musicTrack.clip);
    }
    
    public void PlayMusicClip(AudioClip clip)
    {
        if (!_isMusicEnabled)
        {
            Debug.Log("[AudioManager] PlayMusic: Music is disabled, not playing.");
            return;
        }
            
        if (_musicAudioSource == null)
        {
            Debug.LogError("[AudioManager] MusicSource is not set!");
            return;
        }
        
        if (clip == null)
        {
            Debug.LogError("[AudioManager] AudioClip is not set!");
            return;
        }
        
        if (_musicAudioSource.clip == clip && _musicAudioSource.isPlaying)
            return;
            
        _musicAudioSource.clip = clip;
        _musicAudioSource.loop = true;
        UpdateMusicVolume();
        _musicAudioSource.Play();
    }

    public void StopMusic()
    {
        if (_musicAudioSource != null)
            _musicAudioSource.Stop();
    }

    public void SetMusicVolume(float volume)
    {
        _musicMasterVolume = Mathf.Clamp01(volume);
        UpdateMusicVolume();
    }
    
    public void SetMasterVolume(float volume)
    {
        _masterVolume = Mathf.Clamp01(volume);
        UpdateMusicVolume();
        UpdateSFXVolume();
    }
    
    public bool IsPlayingMusic(AudioClip clip)
    {
        return _musicAudioSource != null && 
               _musicAudioSource.isPlaying && 
               _musicAudioSource.clip == clip;
    }
    
    public AudioClip GetCurrentMusic()
    {
        return _musicAudioSource != null ? _musicAudioSource.clip : null;
    }
    
    public void PlaySFX(AudioClip clip, float specifiedVolume = 1)
    {
        if (!_isSFXEnabled || _sfxAudioSource == null || clip == null)
            return;

        _sfxAudioSource.PlayOneShot(clip, Mathf.Clamp01(specifiedVolume * _sfxMasterVolume * _masterVolume));
    }

    public void SetSFXVolume(float volume)
    {
        _sfxMasterVolume = Mathf.Clamp01(volume);
        UpdateSFXVolume();
    }
    
    public void StopSFX()
    {
        if (_sfxAudioSource != null)
            _sfxAudioSource.Stop();
    }
    
    public void EnableMusic(bool isEnable)
    {
        _isMusicEnabled = isEnable;
        if (!isEnable)
            StopMusic();
    }

    public void EnableSFX(bool isEnable)
    {
        _isSFXEnabled = isEnable;
        if (!isEnable)
            StopSFX();
    }
}

