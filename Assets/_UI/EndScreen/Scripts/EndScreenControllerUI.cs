using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;


/// <summary>
/// Handles the logic for the EndScreen (clicking on buttons events)
/// </summary>
public class EndScreenControllerUI : MonoBehaviour
{
    [SerializeField] private GameConfigScenes _gameScenesConfig;

    private void Awake()
    {
        if (_gameScenesConfig == null)
            Debug.LogError("EndScreenControllerUI: GameUIConfig не призначений!");
    }

    public void OnRestartButtonClicked()
    {
        Debug.Log("Restart pressed");
        EventsManager.Instance.RequestResetStats();
        EventsManager.Instance.RequestSceneLoad(_gameScenesConfig.FirstGameLevelIndex);
    }

    public void OnQuitGameButtonClicked()
    {
        Debug.Log("Quit Game pressed");
        Application.Quit();
    }

    public void OnMainMenuButtonClicked()
    {
        Debug.Log("Main Menu pressed");
        EventsManager.Instance.RequestSceneLoad(_gameScenesConfig.mainMenuIndex);
    }
}
