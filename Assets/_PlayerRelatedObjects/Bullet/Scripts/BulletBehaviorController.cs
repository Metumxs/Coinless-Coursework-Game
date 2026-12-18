using UnityEngine;

/// <summary>
/// Handles the behavior of a bullet, including its movement and destruction.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class BulletBehaviorController : MonoBehaviour
{
    [SerializeField] private float _bulletSpeed = 23;
    [SerializeField] private float _bulletLifetime = 2.5f;

    private Rigidbody2D _bulletRigidbody;
    private Transform _playerTransform;

    private void Awake()
    {
        _bulletRigidbody = GetComponent<Rigidbody2D>();

        var playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            _playerTransform = playerObj.transform;
        }

        // Destroy the bullet after a specified time
        Destroy(gameObject, _bulletLifetime);
    }

    private void Start()
    {
        // Set the initial speed of the bullet
        if (_playerTransform != null)
        {
            // Determine the direction of the bullet by the player's local scale
            float bulletDirection = Mathf.Sign(_playerTransform.localScale.x);
            _bulletRigidbody.velocity = new Vector2(_bulletSpeed * bulletDirection, 0f);
        }
        else
        {
            Debug.LogWarning("Player not found! Bullet will not move.");
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Check the layer of the object the bullet collided with
        if (collision.gameObject.layer == LayerMask.NameToLayer("Enemies"))
        {
            // Destroy the bullet with a small delay
            Destroy(gameObject, 0.02f);
        }
        else
        {
            // Destroy the bullet on collision with other objects
            Destroy(gameObject, 0.01f);
        }
    }

    private void OnDestroy()
    {
        EventsManager.Instance?.BulletDestroy();
    }
}
