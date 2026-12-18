using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicManager : BaseManagerMonoBehavior
{
    private static MusicManager _instance;
    public static MusicManager Instance => _instance;
    
    [SerializeField] private GameConfigScenes _gameScenesConfig;
    
    [Header("Scene Music Settings")]
    [SerializeField] private MusicTrack _mainMenuMusic;
    [SerializeField] private MusicTrack _gameplayMusic;
    [SerializeField] private MusicTrack _endScreenMusic;
    [SerializeField] private MusicTrack _scoresScreenMusic;
    [SerializeField] private MusicTrack _guideScreenMusic;
    
    [Header("Special Music")]
    [SerializeField] private List<LevelSpecificMusicItem> _levelSpecificMusicClips;
    
    private Dictionary<int, MusicTrack> _sceneMusicMapping;
    private MusicTrack _upcomingMusicTrack;
    
    [System.Serializable]
    public class LevelSpecificMusicItem
    {
        public int sceneIndex;
        public MusicTrack musicTrack;
    }
    
    private void Awake()
    {
        _instance = CreateSingletonInstance<MusicManager>(ref _instance);
        Initialize();
    }
    
    protected override void Initialize()
    {
        InitializeScenesMusicMapping();
        
        // Play music for the first scene
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        DetermineUpcomingSceneMusic(currentSceneIndex);
        
        if (_upcomingMusicTrack != null && _upcomingMusicTrack.clip != null)
        {
            AudioManager.Instance?.PlayMusic(_upcomingMusicTrack);
        }
    }
    
    protected override void EventsSubscribe()
    {
        // Subscribe to scene change events
        SceneManager.sceneLoaded += OnSceneLoaded;
        
        if (EventsManager.Instance != null)
        {
            var events = EventsManager.Instance;
            events.OnFadeInSceneTransitionStarted += OnFadeInSceneTransitionStarted;
            events.OnRequestedSceneLoad += OnRequestSceneLoad;
        }
    }
    
    protected override void EventsUnsubscribe()
    {
        // Unsubscribe from events
        SceneManager.sceneLoaded -= OnSceneLoaded;
        
        if (EventsManager.Instance != null)
        {
            var events = EventsManager.Instance;
            events.OnFadeInSceneTransitionStarted -= OnFadeInSceneTransitionStarted;
            events.OnRequestedSceneLoad -= OnRequestSceneLoad;
        }
    }
    
    private void InitializeScenesMusicMapping()
    {
        _sceneMusicMapping = new Dictionary<int, MusicTrack>();
        
        // Base scenes
        if (_mainMenuMusic != null && _mainMenuMusic.clip != null)
        {
            _sceneMusicMapping[_gameScenesConfig.mainMenuIndex] = _mainMenuMusic;
        }
        
        if (_endScreenMusic != null && _endScreenMusic.clip != null)
            _sceneMusicMapping[_gameScenesConfig.endScreenIndex] = _endScreenMusic;
        
        if (_scoresScreenMusic != null && _scoresScreenMusic.clip != null)
            _sceneMusicMapping[_gameScenesConfig.scoresSceneIndex] = _scoresScreenMusic;
            
        if (_guideScreenMusic != null && _guideScreenMusic.clip != null)
            _sceneMusicMapping[_gameScenesConfig.guideScreenIndex] = _guideScreenMusic;
        
        // Game levels default to gameplay music
        if (_gameplayMusic != null && _gameplayMusic.clip != null)
        {
            foreach (int levelIndex in _gameScenesConfig.gameLevelIndices)
            {
                _sceneMusicMapping[levelIndex] = _gameplayMusic;
            }
        }
        
        // Override with level-specific music
        foreach (var item in _levelSpecificMusicClips)
        {
            if (item.musicTrack != null && item.musicTrack.clip != null)
            {
                _sceneMusicMapping[item.sceneIndex] = item.musicTrack;
            }
        }
    }
    
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Determine music for the loaded scene
        DetermineUpcomingSceneMusic(scene.buildIndex);
    }
    
    private void DetermineUpcomingSceneMusic(int sceneIndex)
    {
        // Check if specific music is set for the scene
        if (_sceneMusicMapping.TryGetValue(sceneIndex, out MusicTrack sceneMusic) && sceneMusic != null && sceneMusic.clip != null)
        {
            _upcomingMusicTrack = sceneMusic;
        }
        else
        {
            Debug.LogWarning($"No music specified for scene {sceneIndex}, music will be stopped");
            _upcomingMusicTrack = null;
        }
    }
    
    private void OnRequestSceneLoad(int sceneIndex)
    {
        // Determine if we need to change music on the new scene
        DetermineUpcomingSceneMusic(sceneIndex);
    }
    
    private void OnFadeInSceneTransitionStarted()
    {
        // Play new music after scene transition completes
        if (_upcomingMusicTrack != null && _upcomingMusicTrack.clip != null && AudioManager.Instance != null)
        {
            if (!AudioManager.Instance.IsPlayingMusic(_upcomingMusicTrack.clip))
            {
                // Only start new music if it's not already playing
                AudioManager.Instance.PlayMusic(_upcomingMusicTrack);
            }
        }
        else if (AudioManager.Instance != null && AudioManager.Instance.GetCurrentMusic() != null)
        {
            // If the new scene doesn't need music, stop the current one
            AudioManager.Instance.StopMusic();
        }
    }
}
