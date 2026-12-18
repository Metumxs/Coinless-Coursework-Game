using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

/// <summary>
/// Manages player stats, such as deaths, session start/end times, etc.
/// </summary>
public class StatsManager : BaseManagerMonoBehavior
{
    private static StatsManager _instance;
    public static StatsManager Instance => _instance;

    [SerializeField] private GameConfigScenes _gameScenesConfig;

    private int _totalDeaths;
    private Dictionary<int,int> _deathsPerLevel;

    private float _sessionStartTime;
    private float _sessionEndTime;
    private bool  _hasSessionStarted;

    public static int TotalDeaths      => _instance._totalDeaths;
    public static Dictionary<int,int> DeathsPerLevel => _instance._deathsPerLevel;

    private void Awake()
    {
        _instance = CreateSingletonInstance<StatsManager>(ref _instance);
        
        if (_instance == this)
        {
            Initialize();
        }
    }

    protected override void Initialize()
    {
        Debug.Log("[StatsManager] Initialize() called", this);
        _deathsPerLevel = new Dictionary<int,int>();
        ResetStats();
    }

    protected override void EventsSubscribe()
    {
        EventsManager.Instance.OnPlayerDied              += OnPlayerDied;
        SceneManager.sceneLoaded                         += OnSceneLoaded;
        EventsManager.Instance.OnPlayerTriggeredLevelExit += OnPlayerTriggeredLevelExit;
        EventsManager.Instance.OnRequestedResetStats     += OnRequestedResetStats;
    }

    protected override void EventsUnsubscribe()
    {
        EventsManager.Instance.OnPlayerDied              -= OnPlayerDied;
        SceneManager.sceneLoaded                         -= OnSceneLoaded;
        EventsManager.Instance.OnPlayerTriggeredLevelExit -= OnPlayerTriggeredLevelExit;
        EventsManager.Instance.OnRequestedResetStats     -= OnRequestedResetStats;
    }
    
    private void OnRequestedResetStats()
    {
        ResetStats();
    }

    private void ResetStats()
    {
        _totalDeaths      = 0;
        _deathsPerLevel.Clear();
        _sessionStartTime = 0f;
        _sessionEndTime   = 0f;
        _hasSessionStarted= false;

        foreach (var currentGameLevelIndex in _gameScenesConfig.gameLevelIndices)
            _deathsPerLevel[currentGameLevelIndex] = 0;

        CoinsManager.Instance?.ResetCoins();
    }

    private void OnPlayerDied()
    {
        _totalDeaths++;
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        _deathsPerLevel[currentSceneIndex]++;
        EventsManager.Instance?.RequestCoinSpend(CoinsManager.CoinsCollectedThisLevel);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode _)
    {
        // Start session timing on entering a game level
        if (!_hasSessionStarted && _gameScenesConfig.IsGameLevel(scene.buildIndex))
        {
            _sessionStartTime = Time.realtimeSinceStartup;
            _hasSessionStarted = true;
        }
    }

    private void OnPlayerTriggeredLevelExit()
    {
        // Mark session end time on last level exit
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        if (_gameScenesConfig.IsLastGameLevel(currentSceneIndex))
            _sessionEndTime = Time.realtimeSinceStartup;
    }

    /// <summary>Returns the current session duration in seconds (time spent on gameplay levels).</summary>
    public float GetSessionDuration()
    {
        if (!_hasSessionStarted) return 0f;
        float end = _sessionEndTime > 0f ? _sessionEndTime : Time.realtimeSinceStartup;
        return end - _sessionStartTime;
    }
}

