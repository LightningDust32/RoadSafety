
using UnityEngine;
using UnityEngine.SceneManagement;

public static class StoppingSceneTracker
{
    private const string stoppingSceneName = "Stopping Level";

    private static int repeatCount = 0;
    private static int currentRun = 0;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetTracker()
    {
        repeatCount = 0;
        currentRun = 0;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void RegisterSceneListener()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == stoppingSceneName)
        {
            currentRun = repeatCount;
            repeatCount++;
        }
        else
        {
            repeatCount = 0;
            currentRun = 0;
        }
    }

    public static int GetRepeatCount()
    {
        return currentRun;
    }
}
