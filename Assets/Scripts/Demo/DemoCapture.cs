using System.Collections;
using System.IO;
using Simulation.Core;
using UnityEngine;

/// <summary>
/// Служебный режим для скриншотов: запускается только с аргументом -demoCapture.
/// </summary>
public class DemoCapture : MonoBehaviour
{
    private static string ScreenshotDir =>
        Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Screenshots"));

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        string[] args = System.Environment.GetCommandLineArgs();
        foreach (string arg in args)
        {
            if (arg != "-demoCapture") continue;
            var go = new GameObject("DemoCapture");
            go.AddComponent<DemoCapture>();
            DontDestroyOnLoad(go);
            return;
        }
    }

    private IEnumerator Start()
    {
        Screen.SetResolution(1600, 900, false);
        Directory.CreateDirectory(ScreenshotDir);
        Debug.Log($"DEMO_CAPTURE_DIR={ScreenshotDir}");

        float wait = 0f;
        while (SimulationLocator.Scenes == null && wait < 5f)
        {
            wait += Time.unscaledDeltaTime;
            yield return null;
        }

        if (SimulationLocator.Scenes == null)
        {
            Debug.LogError("DEMO_CAPTURE: сцена не загрузилась");
            Application.Quit();
            yield break;
        }

        yield return new WaitForSeconds(4f);
        yield return Capture("scene1");

        SimulationLocator.Scenes.LoadScene(1);
        yield return new WaitForSeconds(4f);
        yield return Capture("scene2");

        SimulationLocator.Scenes.LoadScene(2);
        yield return new WaitForSeconds(4f);
        yield return Capture("scene3");
        yield return new WaitForSeconds(5f);
        yield return Capture("scene3_secondary");

        Application.Quit();
    }

    private IEnumerator Capture(string name)
    {
        yield return new WaitForEndOfFrame();
        ScreenCapture.CaptureScreenshot(Path.Combine(ScreenshotDir, name + ".png"), 1);
        yield return new WaitForEndOfFrame();
        yield return new WaitForSeconds(0.4f);
        Debug.Log($"DEMO_CAPTURE_SAVED={name}");
    }
}
