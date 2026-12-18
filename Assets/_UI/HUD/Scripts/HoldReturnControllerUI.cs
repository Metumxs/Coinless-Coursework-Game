using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;


/// <summary>
/// Handles the logic for the "hold to return to the main menu" functionality and visuals. 
/// Attached to the HUD game object.
/// </summary>
public class HoldReturnControllerUI : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float _holdDuration = 1.25f;
    [SerializeField] private GameConfigScenes _gameScenesConfig;
    
    [Header("Input")]
    [SerializeField] private InputActionReference _holdReturnAction; // Input action for holding the return button (Type: Value - Any)

    [Header("UI")]
    [SerializeField] private GameObject _holdReturnContainer;
    [SerializeField] private Image _progressCircle;

    private bool _isButtonHeld = false;
    private float _timer = 0f;

    private void Awake()
    {
        _holdReturnContainer.SetActive(false);
        _progressCircle.fillAmount = 0f;
    }

    private void OnEnable()
    {
        if (_holdReturnAction != null)
        {
            _holdReturnAction.action.Enable();
            _holdReturnAction.action.started += OnHoldReturnActionStarted;
            _holdReturnAction.action.canceled += OnHoldReturnActionCanceled;
        }
    }

    private void OnDisable()
    {
        if (_holdReturnAction != null)
        {
            _holdReturnAction.action.Disable();
            _holdReturnAction.action.started -= OnHoldReturnActionStarted;
            _holdReturnAction.action.canceled -= OnHoldReturnActionCanceled;
        }
    }

    // Called when the button is pressed
    private void OnHoldReturnActionStarted(InputAction.CallbackContext context)
    {
        _isButtonHeld = true;
    }

    // Called when the button is released
    private void OnHoldReturnActionCanceled(InputAction.CallbackContext context)
    {
        _isButtonHeld = false;
        _timer = 0f;
        _progressCircle.fillAmount = 0f;
        _holdReturnContainer.SetActive(false);
    }

    private void Update()
    {
        if (!_isButtonHeld) return;

        // Show the container if it's not already active
        if (!_holdReturnContainer.activeSelf)
            _holdReturnContainer.SetActive(true);

        // Update the progress circle
        _timer += Time.unscaledDeltaTime;
        _progressCircle.fillAmount = Mathf.Clamp01(_timer / _holdDuration);

        if (_timer >= _holdDuration)
        {
            EventsManager.Instance.RequestSceneLoad(_gameScenesConfig.mainMenuIndex);
            
            // Reset the operation state variables
            _isButtonHeld = false;
            _timer = 0f;
        }
    }
}