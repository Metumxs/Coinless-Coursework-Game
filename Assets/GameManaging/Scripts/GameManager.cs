using UnityEngine;

/// <summary>
/// The main game manager. Instantiate all the game managers, set some basic game settings.
/// </summary>
public class GameManager : BaseManagerMonoBehavior
{
    private static GameManager _instance;
    public static GameManager Instance => _instance;

    [Header("Manager Prefabs")]
    [SerializeField] private SceneLoadingManager sceneLoadingManagerPrefab;
    [SerializeField] private StatsManager statsManagerPrefab;
    [SerializeField] private CoinsManager coinsManagerPrefab;
    [SerializeField] private CursorManager cursorManagerPrefab;
    [SerializeField] private AudioManager audioManagerPrefab;
    [SerializeField] private MusicManager musicManagerPrefab;
    [SerializeField] private SFXManager sfxManagerPrefab;
    
    public static IRunRecordRepository RunRecordRepo { get; private set; }

    private void Awake()
    {
        _instance = CreateSingletonInstance<GameManager>(ref _instance);
        Initialize();
        
        // Initialize the repository to work with run records
        RunRecordRepo = new RunRecordRepository();
        RunRecordRepo.Initialize();
    }

    protected override void Initialize()
    {
        InstantiateManagers();
    }

    protected override void EventsSubscribe() { /* EventsManager.Instance.OnX += … */ }
    protected override void EventsUnsubscribe() { /* … -= … */ }

    /// <summary>
    /// Instantiate all the game managers.
    /// </summary>
    private void InstantiateManagers()
    {
        // Core managers
        if (SceneLoadingManager.Instance == null && sceneLoadingManagerPrefab != null)
            Instantiate(sceneLoadingManagerPrefab);
        if (StatsManager.Instance == null && statsManagerPrefab != null)
            Instantiate(statsManagerPrefab);
        if (CoinsManager.Instance == null && coinsManagerPrefab != null)
            Instantiate(coinsManagerPrefab);
        if (CursorManager.Instance == null && cursorManagerPrefab != null)
            Instantiate(cursorManagerPrefab);
        if (AudioManager.Instance == null && audioManagerPrefab != null)
            Instantiate(audioManagerPrefab);
        if (MusicManager.Instance == null && musicManagerPrefab != null)
            Instantiate(musicManagerPrefab);
        if (SFXManager.Instance == null && sfxManagerPrefab != null)
            Instantiate(sfxManagerPrefab);
    }
}
