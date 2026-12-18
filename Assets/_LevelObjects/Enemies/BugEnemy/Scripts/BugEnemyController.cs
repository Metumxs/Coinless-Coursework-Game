using UnityEngine;

/// <summary>
/// Controls the behavior of a bug enemy, 
/// including movement, collisions, and destruction.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class BugEnemyController : MonoBehaviour
{
    [SerializeField] private float _walkSpeed = 150f;
    [SerializeField] private string _groundLayerName = "Ground";
    [SerializeField] private string _hazardsLayerName = "Hazards";
    [SerializeField] private string _bulletsLayerName = "Bullets";
    [SerializeField] private float _destroyDelay = 0.075f;
    
    private int _groundLayer;
    private int _hazardsLayer;
    private int _bulletsLayer;
    private Rigidbody2D _bugEnemyRigidbody;
    private float _movementDirection;
    
    private void Awake()
    {
        _bugEnemyRigidbody = GetComponent<Rigidbody2D>();
        _groundLayer = LayerMask.NameToLayer(_groundLayerName);
        _hazardsLayer = LayerMask.NameToLayer(_hazardsLayerName);
        _bulletsLayer = LayerMask.NameToLayer(_bulletsLayerName);
    }
    
    private void Start() 
    {
        // Set initial movement direction based on local scale
        _movementDirection = transform.localScale.x;
    }
    
    private void FixedUpdate()
    {
        Walk();
    }

    void Walk()
    {
        // Move the bug enemy
        _bugEnemyRigidbody.velocity = new Vector2(_walkSpeed * _movementDirection, _bugEnemyRigidbody.velocity.y);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.layer == _groundLayer)
        {
            // Reverse direction when leaving ground layer collider
            _movementDirection *= -1;
            FlipScaleHorizontal();
        }
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == _hazardsLayer)
        {
            // Reverse direction when hitting hazards (spikes, ...)
            _movementDirection *= -1;
            FlipScaleHorizontal();
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == _bulletsLayer)
        {
            TakeDamage();
        }
    }
    
    private void TakeDamage()
    {
        Die();
    }
    
    private void Die()
    {
        // Destroy the bug enemy and trigger death event
        Destroy(gameObject, _destroyDelay);
        EventsManager.Instance.BugEnemyDie();
    }

    void FlipScaleHorizontal()
    {
        // Flip the sprite's horizontal scale
        transform.localScale = new Vector2(_movementDirection, transform.localScale.y);
    }
}

