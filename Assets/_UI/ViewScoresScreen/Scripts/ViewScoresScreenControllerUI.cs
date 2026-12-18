using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Handles the logic for the ViewScoresScreen (clicking on buttons events)
/// </summary>
public class ViewScoresScreenControllerUI : MonoBehaviour
{
    [SerializeField] private GameConfigScenes _gameScenesConfig;

    private void Awake()
    {
        if (_gameScenesConfig == null)
            Debug.LogError("EndScreenControllerUI: GameUIConfig не призначений!");
    }

    public void OnPlayButtonClicked()
    {
        EventsManager.Instance.RequestResetStats();
        EventsManager.Instance.RequestSceneLoad(_gameScenesConfig.FirstGameLevelIndex);
    }

    public void OnBackButtonClicked()
    {
        EventsManager.Instance.RequestSceneLoad(_gameScenesConfig.mainMenuIndex);
    }
}
