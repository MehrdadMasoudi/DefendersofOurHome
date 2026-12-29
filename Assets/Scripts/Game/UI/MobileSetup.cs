using UnityEngine;
using UnityEngine.SceneManagement;

public static class MobileSetup
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        Application.targetFrameRate = 60;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        SceneManager.sceneLoaded -= FitCamera;
        SceneManager.sceneLoaded += FitCamera;
    }

    private static void FitCamera(Scene scene, LoadSceneMode mode)
    {
        GroundPadding.Apply();

        Camera camera = Camera.main;
        if (camera != null && !camera.TryGetComponent(out CameraFit _)) camera.gameObject.AddComponent<CameraFit>();
    }
}
