using UnityEngine;

/// <summary>
/// Manages the cursor visibility and locking.
/// </summary>
public class CursorManager : BaseManagerMonoBehavior
{
    private static CursorManager _instance;
    public static CursorManager Instance => _instance;

    private void Awake()
    {
        _instance = CreateSingletonInstance<CursorManager>(ref _instance);
    }
    
    protected override void EventsSubscribe()
    {
        EventsManager.Instance.OnRequestedHideCursor += OnRequestedHideCursor;
        EventsManager.Instance.OnRequestedShowCursor += OnRequestedShowCursor;
    }
    
    protected override void EventsUnsubscribe()
    {
        EventsManager.Instance.OnRequestedHideCursor -= OnRequestedHideCursor;
        EventsManager.Instance.OnRequestedShowCursor -= OnRequestedShowCursor;
    }
    
    private void OnRequestedHideCursor() => HideCursor();
    private void OnRequestedShowCursor() => ShowCursor();
    

    /// <summary>
    /// Hides the cursor and locks it to the center of the screen.
    /// </summary>
    private void HideCursor()
    {
        Cursor.visible   = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    /// <summary>
    /// Shows the cursor and unlocks it from the center of the screen.
    /// </summary>
    private void ShowCursor()
    {
        Cursor.visible   = true;
        Cursor.lockState = CursorLockMode.None;
    }
}

