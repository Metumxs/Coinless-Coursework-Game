using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ScriptableObject that holds configuration data for game scenes.
/// </summary>
[CreateAssetMenu(fileName = "GameConfigScenes", menuName = "Game/Game Scenes Config")]
public class GameConfigScenes : ScriptableObject
{
    [Header("Scene Configuration")]
    public List<int> gameLevelIndices = new List<int>();
    public int mainMenuIndex = 0;
    public int scoresSceneIndex = 1;
    public int endScreenIndex = -1;
    public int guideScreenIndex = -1;

    public int FirstGameLevelIndex => gameLevelIndices.Count > 0 ? gameLevelIndices[0] : mainMenuIndex;

    // If the current scene is a game level, return the next level index
    public int GetNextSceneIndex(int currentSceneIndex)
    {
        int sceneIndex = gameLevelIndices.IndexOf(currentSceneIndex);
        Debug.Log($"[GameUIConfig] Current scene: {currentSceneIndex}, Index in gameLevelIndices: {sceneIndex}");

        if (sceneIndex >= 0 && sceneIndex < gameLevelIndices.Count - 1)
        {
            int next = gameLevelIndices[sceneIndex + 1];
            Debug.Log($"[GameUIConfig] Next game level: {next}");
            return next;
        }

        // If the current scene is the last game level, return the end screen index or the main menu index
        int result = endScreenIndex >= 0 ? endScreenIndex : mainMenuIndex;
        Debug.Log($"[GameUIConfig] Last level reached. Returning: {result}");
        return result;
    }


    public bool IsGameLevel(int sceneIndex) => gameLevelIndices.Contains(sceneIndex);
    public bool IsLastGameLevel(int sceneIndex)  => gameLevelIndices.Count > 0 && gameLevelIndices[gameLevelIndices.Count - 1] == sceneIndex;
    public int GetGameLevelNumber(int sceneIndex) => gameLevelIndices.IndexOf(sceneIndex) + 1;
    public int TotalGameLevels => gameLevelIndices.Count;
}
