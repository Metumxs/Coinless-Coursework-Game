using System;
using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Controls player health, death, 
/// collisions, and other health-related actions.
/// </summary>
public class PlayerHealthController : MonoBehaviour, IPlayerStateInitializable
{
    [SerializeField] private string[] _deadlyLayerNames = { "Enemies", "Hazards", "Water" };
    [SerializeField] private string _bouncingLayerName = "Bouncing";
    [SerializeField] private string _deadPlayerLayerName = "DeadPlayer";

    private int[] _deadlyLayersIndices;
    private int _waterLayerIndex;
    private int _bouncingLayerIndex;
    private int _deadPlayerLayerIndex;
    
    private PlayerState _playerState;
    
    private HashSet<GameObject> _alreadyCollidedObjectsSet = new HashSet<GameObject>();
    
    private bool _isAlive = true;

    private void Awake()
    {
        // Cache layer indices
        _deadlyLayersIndices = new int[_deadlyLayerNames.Length];
        for (int i = 0; i < _deadlyLayerNames.Length; i++)
        {
            _deadlyLayersIndices[i] = LayerMask.NameToLayer(_deadlyLayerNames[i]);
        }
        _waterLayerIndex = LayerMask.NameToLayer("Water");
        _bouncingLayerIndex = LayerMask.NameToLayer(_bouncingLayerName);
        _deadPlayerLayerIndex = LayerMask.NameToLayer(_deadPlayerLayerName);
    }
    
    public void Initialize(PlayerState playerState) // Interface implementation
    {
        this._playerState = playerState ?? throw new ArgumentNullException(nameof(playerState));
    }

    private void OnEnable()
    {
        _alreadyCollidedObjectsSet.Clear();
        _isAlive = true;
        
        EventsManager.Instance.OnPlayerDied += OnPlayerDied;
    }
    
    private void OnDisable()
    {
        EventsManager.Instance.OnPlayerDied -= OnPlayerDied;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == _bouncingLayerIndex)
        {
            HandleBouncingCollision(collision.gameObject);
        }
        
        HandleCollisionOncePerLife(collision.gameObject);
    }

    private void OnTriggerEnter2D(Collider2D trigger)
    {
        HandleCollisionOncePerLife(trigger.gameObject);
    }

    private void HandleCollisionOncePerLife(GameObject collidedObject)
    {
        if (_alreadyCollidedObjectsSet.Contains(collidedObject))
            return;

        _alreadyCollidedObjectsSet.Add(collidedObject);

        ProcessCollision(collidedObject);
    }

    private void ProcessCollision(GameObject collidedObject)
    {
        int collidedObjLayer = collidedObject.layer;

        // These events are always called, regardless of whether the player is alive or not
        if (collidedObjLayer == _waterLayerIndex)
        {
            HandleWaterCollision(collidedObject);
        }
        else if (collidedObject.CompareTag("Spikes"))
        {
            HandleSpikesCollision(collidedObject);
        }
        else if (collidedObject.CompareTag("Bug"))
        {
            HandleBugCollision(collidedObject);
        }
        
        // Handle death from deadly objects only if the player is still alive
        if (!_isAlive)
        {
            return;
        }
        
        foreach (int deadlyLayer in _deadlyLayersIndices)
        {
            if (collidedObjLayer == deadlyLayer)
            {
                Die();
                break;
            }
        }
    }

    private void HandleWaterCollision(GameObject collidedObject)
    {
        EventsManager.Instance?.PlayerEnterWater();
    }

    private void HandleSpikesCollision(GameObject collidedObject)
    {
        EventsManager.Instance?.PlayerTouchSpikes();
    }

    private void HandleBouncingCollision(GameObject collidedObject)
    {
        EventsManager.Instance?.TrampolineBounce();
    }

    private void HandleBugCollision(GameObject collidedObject)
    {
        EventsManager.Instance?.PlayerTouchBug();
    }
    
    private void Die()
    {
        EventsManager.Instance?.PlayerDie();
    }

    private void OnPlayerDied()
    {
        _isAlive = false;
        _playerState.IsAlive = _isAlive;
        gameObject.layer = _deadPlayerLayerIndex;
    }
}