using System;
using UnityEngine;

/// <summary>
/// Centralized event manager. Responsible for calling game events: player death, coin collection, etc.
/// </summary>
public class EventsManager : BaseManagerMonoBehavior
{
    private static EventsManager _instance;
    public static EventsManager Instance => _instance;

    public event Action<int> OnRequestedCoinCollect;
    public event Action OnPlayerDied;
    public event Action<int> OnRequestedCoinSpend;
    public event Action OnPlayerRespawned;
    public event Action OnPlayerTriggeredLevelExit;
    public event Action OnPlayerJumped;
    public event Action OnPlayerDoubleJumped;
    public event Action OnPlayerShot;
    public event Action OnBulletDestroyed;
    public event Action OnTrampolineBounced;
    public event Action OnBugEnemyDied;
    public event Action OnPlayerEnteredWater;
    public event Action OnPlayerTouchedSpikes;
    public event Action OnPlayerTouchedBug;
    
    public event Action<int> OnRequestedSceneLoad;
    public event Action OnRequestedResetStats;
    public event Action OnRequestedHideCursor;
    public event Action OnRequestedShowCursor;

    public event Action OnFadeInSceneTransitionStarted;
    public event Action OnFadeOutSceneTransitionStarted;
    public event Action OnFadeInSceneTransitionFinished;
    public event Action OnFadeOutSceneTransitionFinished;
    

    private void Awake()
    {
        _instance = CreateSingletonInstance<EventsManager>(ref _instance);
    }

    public void RequestCoinCollect(int coinsCount = 1)
    {
        Debug.Log("EVENT: CoinCollected");
        OnRequestedCoinCollect?.Invoke(coinsCount);
    }

    public void PlayerDie()
    {
        Debug.Log("EVENT: PlayerDied");
        OnPlayerDied?.Invoke();
    }

    public void RequestCoinSpend(int coinsCount = 1)
    {
        Debug.Log("EVENT: RequestCoinSpend");
        OnRequestedCoinSpend?.Invoke(coinsCount);
    }
    
    public void PlayerRespawn()
    {
        Debug.Log("EVENT: PlayerRespawned");
        OnPlayerRespawned?.Invoke();
    }

    public void PlayerTriggerLevelExit()
    {
        Debug.Log("EVENT: LevelExit");
        OnPlayerTriggeredLevelExit?.Invoke();
    }
    
    public void PlayerJump()
    {
        Debug.Log("EVENT: PlayerJump");
        OnPlayerJumped?.Invoke();
    }
    
    public void PlayerDoubleJump()
    {
        Debug.Log("EVENT: PlayerDoubleJump");
        OnPlayerDoubleJumped?.Invoke();
    }
    
    public void PlayerShoot()
    {
        Debug.Log("EVENT: PlayerShoot");
        OnPlayerShot?.Invoke();
    }
    
    public void BulletDestroy()
    {
        Debug.Log("EVENT: BulletDestroyed");
        OnBulletDestroyed?.Invoke();
    }
    
    public void TrampolineBounce()
    {
        Debug.Log("EVENT: TrampolineBounce");
        OnTrampolineBounced?.Invoke();
    }
    
    public void BugEnemyDie()
    {
        Debug.Log("EVENT: BugEnemyDeath");
        OnBugEnemyDied?.Invoke();
    }
    
    public void RequestSceneLoad(int sceneIndex)
    {
        Debug.Log($"EVENT: RequestSceneLoad {sceneIndex}");
        OnRequestedSceneLoad?.Invoke(sceneIndex);
    }
    
    public void RequestResetStats()
    {
        Debug.Log("EVENT: RequestResetStats");
        OnRequestedResetStats?.Invoke();
    }
    
    public void FadeInSceneTransitionStart()
    {
        Debug.Log("EVENT: FadeInTransitionStarted");
        OnFadeInSceneTransitionStarted?.Invoke();
    }
    
    public void FadeOutSceneTransitionStart()
    {
        Debug.Log("EVENT: FadeOutTransitionStarted");
        OnFadeOutSceneTransitionStarted?.Invoke();
    }
    
    public void FadeInSceneTransitionFinish()
    {
        Debug.Log("EVENT: FadeInTransitionCompleted");
        OnFadeInSceneTransitionFinished?.Invoke();
    }
    
    public void FadeOutSceneTransitionFinish()
    {
        Debug.Log("EVENT: FadeOutTransitionCompleted");
        OnFadeOutSceneTransitionFinished?.Invoke();
    }
    
    public void PlayerEnterWater()
    {
        Debug.Log("EVENT: PlayerEnteredWater");
        OnPlayerEnteredWater?.Invoke();
    }
    
    public void PlayerTouchSpikes()
    {
        Debug.Log("EVENT: PlayerTouchedSpikes");
        OnPlayerTouchedSpikes?.Invoke();
    }
    
    public void PlayerTouchBug()
    {
        Debug.Log("EVENT: PlayerTouchedBug");
        OnPlayerTouchedBug?.Invoke();
    }
    
    public void RequestHideCursor()
    {
        Debug.Log("EVENT: RequestHideCursor");
        OnRequestedHideCursor?.Invoke();
    }
    
    public void RequestShowCursor()
    {
        Debug.Log("EVENT: RequestShowCursor");
        OnRequestedShowCursor?.Invoke();
    }
}
