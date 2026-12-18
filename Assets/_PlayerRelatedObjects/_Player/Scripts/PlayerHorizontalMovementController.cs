using System;
using UnityEngine;

/// <summary>
/// Handles player horizontal movement, including running, sprinting and water drag.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerHorizontalMovementController : MonoBehaviour, IPlayerStateInitializable
{
    [Header("Movement Settings")]
    [SerializeField] private float _runSpeed = 10f;
    [SerializeField] private float _sprintSpeed = 13.5f;
    [SerializeField] private float _waterDrag = 44f;
    private float _horizontalVelocity;

    private Rigidbody2D _playerRigidbody;
    private PlayerInputHandler _playerInputHandler;

    private PlayerState _playerState;

    /// <summary>
    /// Gets components in Awake to avoid null reference exceptions in the future.
    /// </summary>
    private void Awake()
    {
        _playerRigidbody = GetComponent<Rigidbody2D>();
        _playerInputHandler = GetComponent<PlayerInputHandler>();
    }

    public void Initialize(PlayerState playerState) // Interface implementation
    {
        this._playerState = playerState ?? throw new ArgumentNullException(nameof(playerState));
    }

    // Called in FixedUpdate in PlayerCont
    public void HandleHorizontalMovement()
    {
        float horizontalSpeed = _playerInputHandler.IsSprintInputPressed ? _sprintSpeed : _runSpeed;
        float horizontalDirection = _playerInputHandler.HorizontalValueInput;
        
        _playerRigidbody.velocity = new Vector2(horizontalDirection * horizontalSpeed, _playerRigidbody.velocity.y);
        _horizontalVelocity = Mathf.Abs(_playerRigidbody.velocity.x);

        if (_playerState == null)
        {
            Debug.LogError("PlayerState is null!");
            return;
        }
        _playerState.HorizontalVelocity = _horizontalVelocity;
        _playerState.HorizontalDirection = horizontalDirection;
    }
    
    private void OnTriggerStay2D(Collider2D trigger)
    {
        if (trigger.gameObject.layer == LayerMask.NameToLayer("Water"))
        {
            _playerRigidbody.drag = _waterDrag;
        }
    }
}


