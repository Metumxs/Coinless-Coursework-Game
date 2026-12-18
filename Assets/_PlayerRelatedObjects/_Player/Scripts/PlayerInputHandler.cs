using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Handles player input. Used by several controllers.
/// </summary>
public class PlayerInputHandler : MonoBehaviour, IPlayerStateInitializable
{
    [SerializeField] private float _shootCooldownTime = 1.5f;
    private float _lastShotTime;

    private PlayerState _playerState;

    private float _horizontalInputValue;
    private float _verticalInputValue;
    private bool _isSprintInputPressed;
    private bool _isJumpInputPressed;
    private bool _isShootInputPressed;

    public float HorizontalValueInput => _horizontalInputValue;
    public float VerticalValueInput => _verticalInputValue;
    public bool IsSprintInputPressed => _isSprintInputPressed;
    public bool IsJumpInputPressed { get => _isJumpInputPressed; set => _isJumpInputPressed = value; }
    public bool IsShootInputPressed { get => _isShootInputPressed; set => _isShootInputPressed = value; }

    private void Awake()
    {
        _lastShotTime = Time.time;
    }
    
    public void Initialize(PlayerState playerState) // Interface implementation
    {
        this._playerState = playerState ?? throw new ArgumentNullException(nameof(playerState));
    }

    void OnEnable()
    {
        EventsManager.Instance.OnPlayerTriggeredLevelExit += OnPlayerTriggeredLevelExit;
    }
    
    void OnDisable()
    {
        EventsManager.Instance.OnPlayerTriggeredLevelExit -= OnPlayerTriggeredLevelExit;
    }

    private void OnMove(InputValue inputValue)
    {
        if (!_playerState.IsAlive)
            return;
        
        _horizontalInputValue = inputValue.Get<float>();
    }

    private void OnJump()
    {
        if (!_playerState.IsAlive)
            return;
        
        _isJumpInputPressed = true;
    }

    private void OnClimb(InputValue inputValue)
    {
        if (!_playerState.IsAlive)
            return;
        
        _verticalInputValue = inputValue.Get<float>();
    }

    private void OnSprint(InputValue inputValue)
    {
        if (!_playerState.IsAlive)
            return;
        
        _isSprintInputPressed = inputValue.isPressed;
    }

    private void OnShoot()
    {
        if (!_playerState.IsAlive || _isSprintInputPressed || CoinsManager.TotalCoinsBalance <= 0 || Time.time - _lastShotTime < _shootCooldownTime)
            return;
        _isShootInputPressed = true;
        _lastShotTime = Time.time;
    }
    
    // Disabling input when player exits the level
    private void OnPlayerTriggeredLevelExit()
    {
        enabled = false;
    }
}
