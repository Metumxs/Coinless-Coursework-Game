using UnityEngine;
using System.Collections.Generic;

public class SFXManager : BaseManagerMonoBehavior
{
    private static SFXManager _instance;
    public static SFXManager Instance => _instance;

    [System.Serializable]
    public class SoundEffect
    {
        public AudioClip clip;
        [Range(0f, 1f)] public float volume = 1f;
        public string soundName; // Optional - for inspector convenience
    }

    [Header("Controller Volume")]
    [Range(0f, 1f)] [SerializeField] private float _controllerVolume = 1f;

    [Header("Player Movement SFX")]
    [SerializeField] private SoundEffect _playerJump;
    [SerializeField] private SoundEffect _playerDoubleJump;
    [SerializeField] private SoundEffect _trampolineBounce;

    [Header("Player Combat SFX")]
    [SerializeField] private SoundEffect _playerShoot;
    [SerializeField] private SoundEffect _bulletDestroy;

    [Header("Player State SFX")]
    [SerializeField] private SoundEffect _playerDeath;
    [SerializeField] private SoundEffect _playerRespawn;
    [SerializeField] private SoundEffect _playerEnterWater;
    [SerializeField] private SoundEffect _playerTouchSpikes;
    [SerializeField] private SoundEffect _playerTouchBug;

    [Header("Level Interaction SFX")]
    [SerializeField] private SoundEffect _levelExit;
    [SerializeField] private SoundEffect _collectCoin;

    [Header("Enemy SFX")]
    [SerializeField] private SoundEffect _bugEnemyDeath;

    private void Awake()
    {
        _instance = CreateSingletonInstance<SFXManager>(ref _instance);
    }

    protected override void EventsSubscribe()
    {
        if (EventsManager.Instance == null) return;

        var events = EventsManager.Instance;
        events.OnPlayerJumped += OnPlayerJump;
        events.OnPlayerDoubleJumped += OnPlayerDoubleJump;
        events.OnPlayerShot += OnPlayerShot;
        events.OnBulletDestroyed += OnBulletDestroyed;
        events.OnPlayerDied += OnPlayerDied;
        events.OnPlayerRespawned += OnPlayerRespawned;
        events.OnPlayerTriggeredLevelExit += OnPlayerTriggeredLevelExit;
        events.OnRequestedCoinCollect += OnRequestedCoinCollect;
        events.OnTrampolineBounced += OnTrampolineBounced;
        events.OnBugEnemyDied += OnBugEnemyDied;
        events.OnPlayerEnteredWater += OnPlayerEnteredWater;
        events.OnPlayerTouchedSpikes += OnPlayerTouchedSpikes;
        events.OnPlayerTouchedBug += OnPlayerTouchedBug;
    }

    protected override void EventsUnsubscribe()
    {
        if (EventsManager.Instance == null) return;

        var events = EventsManager.Instance;
        events.OnPlayerJumped -= OnPlayerJump;
        events.OnPlayerDoubleJumped -= OnPlayerDoubleJump;
        events.OnPlayerShot -= OnPlayerShot;
        events.OnBulletDestroyed -= OnBulletDestroyed;
        events.OnPlayerDied -= OnPlayerDied;
        events.OnPlayerRespawned -= OnPlayerRespawned;
        events.OnPlayerTriggeredLevelExit -= OnPlayerTriggeredLevelExit;
        events.OnRequestedCoinCollect -= OnRequestedCoinCollect;
        events.OnTrampolineBounced -= OnTrampolineBounced;
        events.OnBugEnemyDied -= OnBugEnemyDied;
        events.OnPlayerEnteredWater -= OnPlayerEnteredWater;
        events.OnPlayerTouchedSpikes -= OnPlayerTouchedSpikes;
        events.OnPlayerTouchedBug -= OnPlayerTouchedBug;
    }

    private void OnPlayerJump()
    {
        PlaySound(_playerJump);
    }

    private void OnPlayerDoubleJump()
    {
        PlaySound(_playerDoubleJump);
    }

    private void OnPlayerShot()
    {
        PlaySound(_playerShoot);
    }

    private void OnBulletDestroyed()
    {
        PlaySound(_bulletDestroy);
    }

    private void OnPlayerDied()
    {
        PlaySound(_playerDeath);
    }

    private void OnPlayerRespawned()
    {
        PlaySound(_playerRespawn);
    }

    private void OnPlayerTriggeredLevelExit()
    {
        PlaySound(_levelExit);
    }

    private void OnRequestedCoinCollect(int _)
    {
        PlaySound(_collectCoin);
    }

    private void OnTrampolineBounced()
    {
        PlaySound(_trampolineBounce);
    }

    private void OnBugEnemyDied()
    {
        PlaySound(_bugEnemyDeath);
    }

    private void OnPlayerEnteredWater()
    {
        PlaySound(_playerEnterWater);
    }

    private void OnPlayerTouchedSpikes()
    {
        PlaySound(_playerTouchSpikes);
    }

    private void OnPlayerTouchedBug()
    {
        PlaySound(_playerTouchBug);
    }

    /// <summary>
    /// Play a sound effect with the relative volume of the sound and controller.
    /// </summary>
    private void PlaySound(SoundEffect sound)
    {
        if (sound != null && sound.clip != null && AudioManager.Instance != null)
        {
            // Use only the relative volume of the sound and controller
            // Keep global volume control in the AudioManager
            AudioManager.Instance.PlaySFX(sound.clip, sound.volume * _controllerVolume);
        }
    }

    /// <summary>
    /// Adjust controller volume at runtime.
    /// </summary>
    public void SetControllerVolume(float volume)
    {
        _controllerVolume = Mathf.Clamp01(volume);
    }
}
