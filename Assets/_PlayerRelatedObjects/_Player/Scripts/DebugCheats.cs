using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Handles debug cheats for the game.
/// </summary>
public class DebugCheats : MonoBehaviour
{
	private void Update()
	{
		// Go to next level
		if (Input.GetKeyDown(KeyCode.P))
		{
			EventsManager.Instance.PlayerTriggerLevelExit();
		}
		
		// Give player one coin
		if (Input.GetKeyDown(KeyCode.O))
		{
			EventsManager.Instance.RequestCoinCollect();
		}
		
		// Spend a coin
		if (Input.GetKeyDown(KeyCode.L))
		{
			EventsManager.Instance.RequestCoinSpend();
		}
		
		// Kill player
		if (Input.GetKeyDown(KeyCode.I))
		{
			EventsManager.Instance.PlayerDie();
			EventsManager.Instance.RequestCoinCollect();
		}
		
		if (Input.GetKeyDown(KeyCode.Z))
		{
			EventsManager.Instance.RequestResetStats();
			EventsManager.Instance.PlayerRespawn();
		}
	}
}