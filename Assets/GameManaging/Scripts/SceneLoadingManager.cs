using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Manages scene loading and transitions. Works with the TransitionsControllerUI.
/// </summary>
public class SceneLoadingManager : BaseManagerMonoBehavior
{
    private static SceneLoadingManager _instance;
    public static SceneLoadingManager Instance => _instance;

    [SerializeField] private GameConfigScenes _gameScenesConfig;
    [SerializeField] private float _respawnDelay = 1f;

    private void Awake()
    {
        _instance = CreateSingletonInstance<SceneLoadingManager>(ref _instance);
    }

    protected override void EventsSubscribe()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        
        var events = EventsManager.Instance;
        
        events.OnPlayerDied += OnPlayerDied;
        events.OnPlayerTriggeredLevelExit += OnPlayerTriggeredLevelExit;
        events.OnRequestedSceneLoad += OnRequestedSceneLoad;
    }

    protected override void EventsUnsubscribe()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    
        var events = EventsManager.Instance;
        events.OnPlayerDied -= OnPlayerDied;
        events.OnPlayerTriggeredLevelExit -= OnPlayerTriggeredLevelExit;
        events.OnRequestedSceneLoad -= OnRequestedSceneLoad;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode _)
    {
        // Manage cursor visibility based on level type
        bool isGameLevel = _gameScenesConfig.IsGameLevel(scene.buildIndex);
        if (isGameLevel) EventsManager.Instance?.RequestHideCursor();
        else EventsManager.Instance?.RequestShowCursor();
    }

    private void OnPlayerTriggeredLevelExit()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int nextSceneIndex = _gameScenesConfig.GetNextSceneIndex(currentSceneIndex);
        EventsManager.Instance.RequestSceneLoad(nextSceneIndex);
    }

    public void OnRequestedSceneLoad(int sceneIndex)
    {
        StartCoroutine(DoSceneLoad(sceneIndex));
    }

    private IEnumerator DoSceneLoad(int sceneIndex)
    {
        if (sceneIndex == _gameScenesConfig.FirstGameLevelIndex)
        {
            EventsManager.Instance?.RequestResetStats();
        }
        // Use special fade duration for non-game levels
        bool isGameLevel = _gameScenesConfig.IsGameLevel(sceneIndex);
        yield return TransitionsControllerUI.Instance.FadeOut(shouldUseSpecialFadeDuration: !isGameLevel);
        SceneManager.LoadScene(sceneIndex);
        yield return new WaitForSecondsRealtime(0.1f);
        yield return TransitionsControllerUI.Instance.FadeIn();
    }
    
    void OnPlayerDied()
    {
        StartCoroutine(PlayerRespawnRoutine());
    }
    
    private IEnumerator PlayerRespawnRoutine()
    {
        yield return new WaitForSecondsRealtime(_respawnDelay);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        EventsManager.Instance?.PlayerRespawn();
    }
}

