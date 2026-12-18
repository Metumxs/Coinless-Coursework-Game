using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Handles the logic for the GuideMenu (clicking on buttons events)
/// </summary>
public class GuideMenuControllerUI : MonoBehaviour
{
    [SerializeField] private GameConfigScenes _gameScenesConfig;

    private void Awake()
    {
        if (_gameScenesConfig == null)
            Debug.LogError("GuideMenuControllerUI: GameUIConfig не призначений!");
    }

    public void OnPlayButtonClicked()
    {
        EventsManager.Instance.RequestSceneLoad(_gameScenesConfig.FirstGameLevelIndex);
    }

    public void OnBackButtonClicked()
    {
        EventsManager.Instance.RequestSceneLoad(_gameScenesConfig.mainMenuIndex);
    }
}
