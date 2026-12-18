using UnityEngine;


/// <summary>
/// Handles the logic for the MainMenu (clicking on buttons events)
/// </summary>
public class MainMenuControllerUI : MonoBehaviour
{
    [SerializeField] private GameConfigScenes _gameScenesConfig;

    private void Awake()
    {
        if (_gameScenesConfig == null)
            Debug.LogError("MainMenuControllerUI: GameUIConfig не призначений!");
    }

    public void OnPlayButtonClicked()
    {
        Debug.Log("Play pressed");
        EventsManager.Instance.RequestSceneLoad(_gameScenesConfig.FirstGameLevelIndex);
    }
    
    public void OnGuideButtonClicked()
    {
        Debug.Log("Guide pressed");
        EventsManager.Instance.RequestSceneLoad(_gameScenesConfig.guideScreenIndex);
    }

    public void OnViewScoresButtonClicked()
    {
        Debug.Log("View Scores pressed");
        EventsManager.Instance.RequestSceneLoad(_gameScenesConfig.scoresSceneIndex);
    }

    public void OnQuitButtonClicked()
    {
        Debug.Log("Quit pressed");
        Application.Quit();
    }
}
