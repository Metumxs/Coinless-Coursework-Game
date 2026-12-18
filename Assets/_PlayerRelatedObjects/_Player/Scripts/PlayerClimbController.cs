using System;
using UnityEngine;

/// <summary>
/// Controls the player's ladder climbing functionality.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerClimbController : MonoBehaviour, IPlayerStateInitializable
{
    [Header("Climbing Settings")]
    [SerializeField] private float _climbSpeed = 10f;
    [SerializeField] private string _climbingLayerName = "Climbing";

    private bool _isTouchingClimbingLayer;
    private bool _isClimbing;

    public float DefaultGravityScale { get; private set; }

    private Rigidbody2D _playerRigidbody;
    private PlayerInputHandler _playerInputHandler;
    private PlayerState _playerState;
    private int _climbingLayerIndex;

    private void Awake()
    {
        _playerRigidbody = GetComponent<Rigidbody2D>();
        _playerInputHandler = GetComponent<PlayerInputHandler>();
        DefaultGravityScale = _playerRigidbody.gravityScale;
        _climbingLayerIndex = LayerMask.NameToLayer(_climbingLayerName);
    }

    public void Initialize(PlayerState playerState) // Interface implementation
    {
        this._playerState = playerState ?? throw new ArgumentNullException(nameof(playerState));
    }

    public void HandleClimb()
    {
        if (_isTouchingClimbingLayer)
        {
            // If the player is touching the ladder, check if the input is not zero
            float input = _playerInputHandler.VerticalValueInput;
            if (Mathf.Abs(input) > 0f)
            {
                // If the input is not zero, set the player to climb
                _isClimbing = true;
                _playerRigidbody.gravityScale = 0f;
                // Set the player's velocity to move up or down the ladder
                _playerRigidbody.velocity = new Vector2(_playerRigidbody.velocity.x, input * _climbSpeed);
            }
            else if (_isClimbing)
            {
                // If the input is zero and the player is climbing, set the player's velocity to zero
                _playerRigidbody.gravityScale = 0f;
                _playerRigidbody.velocity = new Vector2(_playerRigidbody.velocity.x, 0f);
            }
            else
            {
                // If the input is zero and the player is not climbing, set the gravity scale back to normal
                _playerRigidbody.gravityScale = DefaultGravityScale;
            }
        }
        else
        {
            // If the player is not touching the ladder, set the gravity scale back to normal
            _isClimbing = false;
            _playerRigidbody.gravityScale = DefaultGravityScale;
        }

        UpdatePlayerClimbingState();
    }

    private void UpdatePlayerClimbingState()
    {
        if (_playerState == null) return;
        _playerState.IsClimbing = _isClimbing;
        _playerState.IsTouchingClimbingLayer = _isTouchingClimbingLayer;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.layer == _climbingLayerIndex)
        {
            _isTouchingClimbingLayer = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.layer == _climbingLayerIndex)
        {
            _isTouchingClimbingLayer = false;
            _isClimbing = false;
        }
    }
}

