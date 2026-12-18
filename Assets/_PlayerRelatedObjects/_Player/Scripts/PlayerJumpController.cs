using System;
using UnityEngine;

/// <summary>
/// Handles player jumping and double jumping.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerJumpController : MonoBehaviour, IPlayerStateInitializable
{
    [Header("Jump Settings")]
    [SerializeField] private float _jumpForce = 17f;
    [SerializeField] private float _doubleJumpForce = 17f;
    [SerializeField] private LayerMask _groundLayer;
    
    [Header("Fall Settings")]
    [SerializeField] private float _maxFallingSpeed = -5f;
    
    [Header("Coyote Time Settings")]
    [SerializeField] private float _coyoteTime = 0.07f; // Time in seconds for coyote time
    [SerializeField] private bool _isUsingCoyoteTime = true; // Flag for enabling/disabling coyote time

    [Header("Jump Buffer Settings")]
    [SerializeField] private float _jumpBufferTime = 0.15f; // Time in seconds for jump buffer
    [SerializeField] private bool _isUsingJumpBuffer = true; // Flag for enabling/disabling jump buffer

    private int _jumpCount;
    private bool _isAllowedDoubleJump;
    private float _coyoteTimeCounter;
    private float _jumpBufferCounter;
    private bool _wasGroundedOnPreviousFrame;
    private bool _isGoundedOnCurrentFrame;
    
    public int JumpCount => _jumpCount;

    private Rigidbody2D _playerRigidbody;
    private BoxCollider2D _feetCollider;
    private PlayerInputHandler _playerInputHandler;
    private PlayerState _playerState;

    private void Awake()
    {
        _playerRigidbody = GetComponent<Rigidbody2D>();
        _feetCollider = GetComponent<BoxCollider2D>();
        _playerInputHandler = GetComponent<PlayerInputHandler>();
    }

    public void Initialize(PlayerState playerState) // Interface implementation
    {
        this._playerState = playerState ?? throw new ArgumentNullException(nameof(playerState));
    }

    private void Update()
    {
        // Check grounded state
        _isGoundedOnCurrentFrame = IsFeetTouchingGround();

        // Handle coyote time
        if (_isUsingCoyoteTime)
        {
            // If player just left ground, start coyote time counter
            if (_wasGroundedOnPreviousFrame && !_isGoundedOnCurrentFrame)
            {
                _coyoteTimeCounter = _coyoteTime;
            }
            // If player is grounded, reset coyote time counter
            else if (_isGoundedOnCurrentFrame || _jumpCount != 0)
            {
                _coyoteTimeCounter = 0f;
            }
            // Decrease coyote time counter
            else
            {
                _coyoteTimeCounter -= Time.deltaTime;
            }
        }

        // Handle jump buffer
        if (_isUsingJumpBuffer)
        {
            // If jump button is pressed, start jump buffer counter
            if (_playerInputHandler.IsJumpInputPressed)
            {
                _jumpBufferCounter = _jumpBufferTime;
                _playerInputHandler.IsJumpInputPressed = false; // Reset jump button press flag
            }
            else
            {
                // Decrease jump buffer counter
                _jumpBufferCounter -= Time.deltaTime;
            }
        }

        _wasGroundedOnPreviousFrame = _isGoundedOnCurrentFrame;
        UpdatePlayerJumpingState();
    }
    
    private void FixedUpdate()
    {
        HandleFallingSpeed();
    }
    
    private void HandleFallingSpeed()
    {
        if (_playerRigidbody.velocity.y < _maxFallingSpeed)
        {
            _playerRigidbody.velocity = new Vector2(_playerRigidbody.velocity.x, _maxFallingSpeed);
        }
    }

    public void HandleJump()
    {
        bool isAllowedCoyoteJump = _isUsingCoyoteTime && _coyoteTimeCounter > 0f;
        bool hasJumpBuffer = _isUsingJumpBuffer && _jumpBufferCounter > 0f;

        // Check for regular jump
        if ((_isGoundedOnCurrentFrame || isAllowedCoyoteJump) && hasJumpBuffer)
        {
            EventsManager.Instance.PlayerJump();
            _playerRigidbody.velocity = new Vector2(_playerRigidbody.velocity.x, _jumpForce);
            _isAllowedDoubleJump = true;
            _jumpCount++;
            _coyoteTimeCounter = 0f;
            _jumpBufferCounter = 0f; // Reset jump buffer after use
        }
        
        // Check for double jump
        else if (!_isGoundedOnCurrentFrame && !isAllowedCoyoteJump && hasJumpBuffer && (_isAllowedDoubleJump || _jumpCount == 0))
        {
            EventsManager.Instance.PlayerDoubleJump();
            _playerRigidbody.velocity = new Vector2(_playerRigidbody.velocity.x, _doubleJumpForce);
            _isAllowedDoubleJump = false;
            _jumpCount++;
            _jumpBufferCounter = 0f; // Reset jump buffer after use
        }

        UpdatePlayerJumpingState();
    }

    private void UpdatePlayerJumpingState()
    {
        if (_playerState == null) return;

        _playerState.JumpCount = _jumpCount;
        _playerState.IsFeetTouchingGround = _isGoundedOnCurrentFrame;
    }

    private bool IsFeetTouchingGround()
    {
        return _feetCollider.IsTouchingLayers(_groundLayer);
    }

    private void ResetJumpCount()
    {
        _jumpCount = 0;
        UpdatePlayerJumpingState();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (IsFeetTouchingGround())
        {
            ResetJumpCount();
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (!IsFeetTouchingGround())
        {
            UpdatePlayerJumpingState();
        }
    }
}
