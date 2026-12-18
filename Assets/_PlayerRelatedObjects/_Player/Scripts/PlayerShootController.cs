using System;
using UnityEngine;

/// <summary>
/// Handles the player's shooting functionality.
/// </summary>
public class PlayerShootController : MonoBehaviour, IPlayerStateInitializable
{
    [Header("Shooting Settings")]
    [SerializeField] private GameObject _bulletPrefab;
    [SerializeField] private GameObject _bulletSpawnpointObj;

    private PlayerInputHandler _playerInputHandler;
    private PlayerState _playerState; // Shared state

    private void Awake()
    {
        _playerInputHandler = GetComponent<PlayerInputHandler>();
    }

    public void Initialize(PlayerState playerState) // Interface implementation
    {
        this._playerState = playerState ?? throw new ArgumentNullException(nameof(playerState));
    }

    public void HandleShoot()
    {
        if (!_playerInputHandler.IsShootInputPressed)
            return;
            
        Instantiate(_bulletPrefab, _bulletSpawnpointObj.transform.position, Quaternion.identity);
        EventsManager.Instance?.RequestCoinSpend();
        EventsManager.Instance?.PlayerShoot();
        _playerInputHandler.IsShootInputPressed = false;

        if (_playerState != null)
        {
            _playerState.IsShooting = false;
            _playerState.IsShootingInProgress = true;
        }
        
        Debug.Log("Bullet fired!");
    }
}



