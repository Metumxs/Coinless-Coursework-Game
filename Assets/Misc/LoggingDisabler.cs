using UnityEngine;

public static class LoggingDisabler
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void DisableLogging()
    {
        #if !UNITY_EDITOR
        Debug.unityLogger.logEnabled = false;
        #endif
    }
}
