using UnityEngine;

public abstract class BaseManagerMonoBehavior : MonoBehaviour
{
    /// <summary>
    /// Initialize the singleton instance: destroys duplicates if they exist,
    /// otherwise binds this object and prevents it from being destroyed on scene load.
    /// </summary>
    protected T CreateSingletonInstance<T>(ref T instance) where T : BaseManagerMonoBehavior
    {
        if (instance != null && instance != this)
        {
            Destroy(this.gameObject); // Destroy duplicate
            return instance;
        }
        instance = this as T; // Assign the instance
        DontDestroyOnLoad(this.gameObject); // Preserve across scenes
        return instance;
    }

    // Lifecycle hooks for manager-specific initialization and event handling
    protected virtual void Initialize()  { }
    protected virtual void EventsSubscribe()   { }
    protected virtual void EventsUnsubscribe() { }

    // Automatically manage event subscriptions
    protected virtual void OnEnable()  => EventsSubscribe();
    protected virtual void OnDisable() => EventsUnsubscribe();
}

