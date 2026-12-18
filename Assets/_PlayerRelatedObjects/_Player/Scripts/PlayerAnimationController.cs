using UnityEngine;


/// <summary>
/// Controls player animations, animator parameters, using the PlayerState.
/// </summary>
public class PlayerAnimationController : MonoBehaviour, IPlayerStateInitializable
{
    private Animator _animator;
    private PlayerState _playerState;

    // Flag to prevent updating the animator if the player is dead
    private bool _hasDied;
    
    public bool AnimatorEnabled
    {
        get => _animator.enabled;
        set => _animator.enabled = value;
    }

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }
    
    public void Initialize(PlayerState playerState)
    {
        _playerState = playerState;
    }

    private void Update()
    {
        if (!_playerState.IsAlive)
        {
            PlayDeathAnimation();
            return;
        }

        // Update animator parameters based on state
        PlayHorizontalMovementAnimation();
        PlayJumpAnimation();
        PlayClimbAnimation();
        PlayDoubleJumpAnimation();
        PlayShootAnimation();
        FlipScaleHorizontal();
    }

    private void PlayDeathAnimation()
    {
        // If player already died, don't update the animator
        if (_hasDied)
            return;

        _animator.SetTrigger("Death");
        _animator.SetBool("isDead", true);
        _animator.SetFloat("horizontalSpeed", 0f);
        _hasDied = true;
    }

    private void PlayHorizontalMovementAnimation()
    {
        _animator.SetFloat("horizontalSpeed", _playerState.HorizontalVelocity);
    }

    private void PlayJumpAnimation()
    {
        _animator.SetBool("isJumping", !_playerState.IsFeetTouchingGround && !_playerState.IsClimbing);
    }

    private void PlayClimbAnimation()
    {
        _animator.SetBool("isClimbing", _playerState.IsClimbing);
    }

    private void PlayDoubleJumpAnimation()
    {
        _animator.SetInteger("numberOfJumps", _playerState.JumpCount);
    }

    private void PlayShootAnimation()
    {
        _animator.SetBool("isShooting", _playerState.IsShooting);
        if (_playerState.IsShootingInProgress)
        {
            _animator.SetTrigger("Shot");
            _playerState.IsShootingInProgress = false;
        }
    }

    /// <summary>
    /// Flips sprite based on horizontal direction
    /// </summary>
    private void FlipScaleHorizontal()
    {
        if (Mathf.Abs(_playerState.HorizontalDirection) > Mathf.Epsilon)
        {
            transform.localScale = new Vector2(Mathf.Sign(_playerState.HorizontalDirection), 1f);
        }
    }
}
