/// <summary>
/// Represents the state of the player, which is shared between controllers, 
/// which are initialized with this class as a parameter in PlayerController.
/// </summary>
public class PlayerState
{
    // Horizontal movement
    public float HorizontalVelocity { get; set; }
    public float HorizontalDirection { get; set; }
    
    // Jumps
    public int JumpCount { get; set; }
    public bool IsFeetTouchingGround { get; set; }
    
    // Climbing
    public bool IsClimbing { get; set; }
    public bool IsTouchingClimbingLayer { get; set; }
    
    // Shooting
    public bool IsShooting { get; set; }
    public bool IsShootingInProgress { get; set; }
    
    // General state
    public bool IsAlive { get; set; } = true;
}
