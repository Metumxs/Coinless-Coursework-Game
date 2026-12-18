using UnityEngine;
using UnityEngine.SceneManagement;

public class CoinsManager : BaseManagerMonoBehavior
{
    private static CoinsManager _instance;
    public static CoinsManager Instance => _instance;

    [SerializeField] private GameConfigScenes _gameScenesConfig;

    private int _totalCoinsBalance;
    private int _maxCoinsToCollect;
    private int _coinsCollectedThisLevel;
    private int _lastSavedSceneIndex = -1; // Track real scene transitions

    public static int TotalCoinsBalance => Instance?._totalCoinsBalance ?? 0;
    public static int MaxCoinsToCollect => Instance?._maxCoinsToCollect ?? 0;
    public static int CoinsCollectedThisLevel => Instance?._coinsCollectedThisLevel ?? 0;

    private void Awake()
    {
        _instance = CreateSingletonInstance<CoinsManager>(ref _instance);
        
        if (_instance == this)
        {
            Initialize();
        }
    }

    protected override void Initialize()
    {
        Debug.Log("[CoinsManager] Initialize() called", this);
        ResetCoins();
    }

    protected override void EventsSubscribe()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        
        EventsManager.Instance.OnRequestedCoinCollect += OnRequestedCoinCollect;
        EventsManager.Instance.OnRequestedCoinSpend += OnRequestedCoinSpend;
    }

    protected override void EventsUnsubscribe()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        
        EventsManager.Instance.OnRequestedCoinCollect -= OnRequestedCoinCollect;
        EventsManager.Instance.OnRequestedCoinSpend -= OnRequestedCoinSpend;
    }

    private void OnRequestedCoinCollect(int coinsCount)
    {
        _totalCoinsBalance += coinsCount;
        _coinsCollectedThisLevel += coinsCount;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        _coinsCollectedThisLevel = 0;
        int currentSceneIndex = scene.buildIndex;

        // If the level has changed to a new one (not just a respawn)
        if (_gameScenesConfig.IsGameLevel(currentSceneIndex) && currentSceneIndex != _lastSavedSceneIndex)
        {
            _lastSavedSceneIndex = currentSceneIndex;

            // First time entering a new level, count coins
            var coins = FindObjectsOfType<CoinBehaviorController>();
            _maxCoinsToCollect += coins.Length;
            Debug.Log($"[CoinsManager] Level {currentSceneIndex} has {coins.Length} coins; total max now {_maxCoinsToCollect}");
        }
    }

    /// <summary>Reset at the start of a NEW playthrough</summary>
    public void ResetCoins()
    {
        _totalCoinsBalance = 0;
        _maxCoinsToCollect = 0;
        _lastSavedSceneIndex = -1;
    }
    
    private void OnRequestedCoinSpend(int coinsCount)
    {
        if (_totalCoinsBalance > 0)
            _totalCoinsBalance = (_totalCoinsBalance - coinsCount) < 0 ? 0 : (_totalCoinsBalance - coinsCount);
    }
}

