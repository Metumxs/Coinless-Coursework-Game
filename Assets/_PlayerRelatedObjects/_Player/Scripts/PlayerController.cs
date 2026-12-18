using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public PlayerState PlayerState { get; private set; }

    private PlayerHorizontalMovementController _playerHorizontalMovementController;
    private PlayerJumpController               _playerJumpController;
    private PlayerClimbController              _playerClimbController;
    private PlayerShootController              _playerShootController;
    private PlayerAnimationController          _playerAnimationController;
    private Rigidbody2D                        _playerRigidbody;

    private void Awake()
    {
        PlayerState = new PlayerState();

        // Get all components that implement IPlayerStateInitializable and initialize them with PlayerState
        InitializePlayerSubsystems();

        _playerRigidbody = GetComponent<Rigidbody2D>();
    }
    
    private void InitializePlayerSubsystems()
    {
        var playerStateInitializables = GetComponents<IPlayerStateInitializable>();
        foreach (var playerSubsystem in playerStateInitializables)
        {
            // Initialize them with PlayerState
            playerSubsystem.Initialize(PlayerState);

            // Caching neessary components, which will be used later
            switch (playerSubsystem)
            {
                case PlayerHorizontalMovementController horizontalMovementController:
                    _playerHorizontalMovementController = horizontalMovementController;
                    break;
                case PlayerJumpController jumpController:
                    _playerJumpController = jumpController;
                    break;
                case PlayerClimbController climbController:
                    _playerClimbController = climbController;
                    break;
                case PlayerShootController shootController:
                    _playerShootController = shootController;
                    break;
                case PlayerAnimationController animationController:
                    _playerAnimationController = animationController;
                    break;
            }
        }
    }


    private void FixedUpdate()
    {
        if (!PlayerState.IsAlive)
        {
            _playerRigidbody.gravityScale = _playerClimbController.DefaultGravityScale;
            _playerRigidbody.velocity     = new Vector2(0f, _playerRigidbody.velocity.y);
            return;
        }

        // Викликаємо методи в кешованих контролерах
        _playerHorizontalMovementController.HandleHorizontalMovement();
        _playerJumpController.HandleJump();
        _playerClimbController.HandleClimb();
        _playerShootController.HandleShoot();
    }

    private void OnEnable()
    {
        EventsManager.Instance.OnPlayerTriggeredLevelExit += OnPlayerTriggeredLevelExit;
    }

    private void OnDisable()
    {
        EventsManager.Instance.OnPlayerTriggeredLevelExit -= OnPlayerTriggeredLevelExit;
    }

    private void OnPlayerTriggeredLevelExit()
    {
        FreezePlayer();
    }
    
    private void FreezePlayer()
    {
        _playerRigidbody.velocity    = Vector2.zero;
        _playerRigidbody.constraints = RigidbodyConstraints2D.FreezeAll;
        _playerAnimationController.enabled         = false;
        _playerAnimationController.AnimatorEnabled = false;
    }
}
