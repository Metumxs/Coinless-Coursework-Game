using System;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;


/// <summary>
/// Controls the HUD in the game, updating various UI elements.
/// </summary>
public class HUDControllerUI : MonoBehaviour
{   
    [Header("UI Elements")]
    [SerializeField] private TextMeshProUGUI _playerDeathsText;
    [SerializeField] private TextMeshProUGUI _playerCoinsText;
    [SerializeField] private TextMeshProUGUI _levelText;
    
    [Header("Settings")]
    [SerializeField] private GameObject _hudStatsPanel;
    [SerializeField] private GameConfigScenes _gameScenesConfig;

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        
        if (EventsManager.Instance != null)
        {
            EventsManager.Instance.OnRequestedCoinCollect += OnCoinsChangedUpdateUI;
            EventsManager.Instance.OnRequestedCoinSpend += OnCoinsChangedUpdateUI;
            EventsManager.Instance.OnPlayerDied += OnPlayerDiedUpdateUI;
        }
        
        UpdateFullUI();
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        
        if (EventsManager.Instance != null)
        {
            EventsManager.Instance.OnRequestedCoinCollect -= OnCoinsChangedUpdateUI;
            EventsManager.Instance.OnRequestedCoinSpend -= OnCoinsChangedUpdateUI;
            EventsManager.Instance.OnPlayerDied -= OnPlayerDiedUpdateUI;
        }
    }
    
    public void UpdateFullUI()
    {
        OnCoinsChangedUpdateUI();
        OnPlayerDiedUpdateUI();
        UpdateLevelTextUI();
    }
    
    private void OnCoinsChangedUpdateUI(int _ = 1)
    {
        if (_playerCoinsText != null)
        {
            _playerCoinsText.text = $"Coins: {CoinsManager.TotalCoinsBalance}";
        }
    }

    private void OnPlayerDiedUpdateUI()
    {
        if (_playerDeathsText != null)
        {
            _playerDeathsText.text = $"Deaths: {StatsManager.TotalDeaths}";
        }
    }
    
    private void UpdateLevelTextUI()
    {
        if (_levelText != null && _gameScenesConfig != null)
        {
            int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
            
            if (_gameScenesConfig.IsGameLevel(currentSceneIndex))
            {
                int levelNumber = _gameScenesConfig.GetGameLevelNumber(currentSceneIndex);
                _levelText.text = $"Level {levelNumber}/{_gameScenesConfig.TotalGameLevels}";
            }
            else
            {
                _levelText.text = string.Empty;
            }
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        UpdateFullUI();
    }
}
