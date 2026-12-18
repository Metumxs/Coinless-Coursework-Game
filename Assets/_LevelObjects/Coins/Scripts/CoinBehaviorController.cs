using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinBehaviorController : MonoBehaviour
{
    private bool _hasCurrentCoinBeenPickedUp;
    
    private void OnTriggerEnter2D(Collider2D other)
    {   
        if (other.gameObject.layer == LayerMask.NameToLayer("Player") && !_hasCurrentCoinBeenPickedUp)
        {
            _hasCurrentCoinBeenPickedUp = true;
            Destroy(gameObject, 0.1f);
            
            EventsManager.Instance?.RequestCoinCollect();
            
            StartCoroutine(ResetCoinPickupFlag());
        }
    }

    IEnumerator ResetCoinPickupFlag()
    {
        yield return new WaitForSecondsRealtime(0.1f);
        _hasCurrentCoinBeenPickedUp = false;
    }
}
