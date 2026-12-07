using Simulation.Core;
using TMPro;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.UI;

public class DebugInfoUI : MonoBehaviour
{
    private TextMeshProUGUI fpsLabel;
    private TextMeshProUGUI cpuLabel;
    private TextMeshProUGUI gpuLabel;
    private TextMeshProUGUI particleLabel;
    private TextMeshProUGUI objectLabel;

    private readonly Button[] sceneButtons = new Button[3];
    private readonly string[] sceneNames = { "Сцена 1", "Сцена 2", "Сцена 3" };

    private ISimulationStats stats;
    private ISceneSwitcher scenes;

    private float fpsTimer;
    private int frameCount;
    private float currentFps;
    private float cpuTime;
    private float gpuTime;

    private readonly FrameTiming[] frameTimings = new FrameTiming[1];
    private ProfilerRecorder cpuRecorder;
    private ProfilerRecorder gpuRecorder;

    private void Start()
    {
        stats = SimulationLocator.Stats;
        scenes = SimulationLocator.Scenes;

        cpuRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "Main Thread", 1);
        gpuRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "GPU Frame Time", 1);

        FrameTimingManager.CaptureFrameTimings();
        SimulationEvents.SceneChanged += OnSceneChanged;
        BuildPanel();
    }

    private void OnDestroy()
    {
        SimulationEvents.SceneChanged -= OnSceneChanged;
        cpuRecorder.Dispose();
        gpuRecorder.Dispose();
    }

    private void Update()
    {
        UpdateFPS();
        UpdateCPUGPU();
        UpdateLabels();
    }

    private void UpdateFPS()
    {
        frameCount++;
        fpsTimer += Time.unscaledDeltaTime;
        if (fpsTimer >= 0.5f)
        {
            currentFps = frameCount / fpsTimer;
            frameCount = 0;
            fpsTimer = 0f;
        }
    }

    private void UpdateCPUGPU()
    {
        cpuTime = cpuRecorder.Valid
            ? cpuRecorder.LastValue * 1e-6f
            : Time.unscaledDeltaTime * 1000f;

        gpuTime = gpuRecorder.Valid ? gpuRecorder.LastValue * 1e-6f : 0f;

        FrameTimingManager.CaptureFrameTimings();
        uint count = FrameTimingManager.GetLatestTimings(1, frameTimings);
        if (count > 0 && gpuTime <= 0f)
            gpuTime = (float)frameTimings[0].gpuFrameTime;
    }

    private void UpdateLabels()
    {
        if (fpsLabel != null)
        {
            fpsLabel.text = $"FPS: {currentFps:F0}";
            fpsLabel.color = GetFpsColor(currentFps);
        }

        if (cpuLabel != null)
        {
            string prefix = cpuRecorder.Valid ? "CPU" : "CPU/Frame";
            cpuLabel.text = $"{prefix}: {cpuTime:F1} ms";
            cpuLabel.color = GetTimeColor(cpuTime);
        }

        if (gpuLabel != null)
        {
            gpuLabel.text = gpuTime > 0f ? $"GPU: {gpuTime:F1} ms" : "GPU: N/A";
            gpuLabel.color = gpuTime > 0f ? GetTimeColor(gpuTime) : Color.gray;
        }

        if (particleLabel != null)
            particleLabel.text = $"Частицы: {(stats != null ? stats.ActiveParticleCount : 0)}";

        if (objectLabel != null)
            objectLabel.text = $"Объектов: {(stats != null ? stats.ObjectCount : 0)}";
    }

    private void BuildPanel()
    {
        var panelGO = new GameObject("DebugPanel", typeof(RectTransform), typeof(Image));
        panelGO.transform.SetParent(transform, false);

        var rt = panelGO.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0f, 1f);
        rt.anchoredPosition = new Vector2(10f, -10f);
        rt.sizeDelta = new Vector2(220f, 0f);
        panelGO.GetComponent<Image>().color = new Color(0.12f, 0.12f, 0.12f, 0.92f);

        var layout = panelGO.AddComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(12, 12, 10, 10);
        layout.spacing = 5;
        layout.childControlWidth = true;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = true;

        var fitter = panelGO.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        Transform p = panelGO.transform;

        CreateLabel(p, "Title", "Информация", 16, true);
        CreateDivider(p);

        fpsLabel = CreateLabel(p, "FPS", "FPS: 0", 14, false);
        cpuLabel = CreateLabel(p, "CPU", "CPU: 0 ms", 14, false);
        gpuLabel = CreateLabel(p, "GPU", "GPU: 0 ms", 14, false);

        CreateDivider(p);

        particleLabel = CreateLabel(p, "Particles", "Частицы: 0", 14, false);
        objectLabel = CreateLabel(p, "Objects", "Объектов: 0", 14, false);

        CreateDivider(p);

        CreateLabel(p, "SceneTitle", "Сцены", 14, true);

        for (int i = 0; i < 3; i++)
        {
            int index = i;
            sceneButtons[i] = CreateButton(p, sceneNames[i], () => LoadScene(index));
        }

        HighlightScene();
    }

    private void LoadScene(int index)
    {
        scenes?.LoadScene(index);
        HighlightScene();
    }

    private void OnSceneChanged(int index)
    {
        HighlightScene();
    }

    private void HighlightScene()
    {
        if (scenes == null) return;
        for (int i = 0; i < sceneButtons.Length; i++)
        {
            if (sceneButtons[i] == null) continue;
            sceneButtons[i].GetComponent<Image>().color =
                i == scenes.CurrentScene
                    ? new Color(0.2f, 0.5f, 1f)
                    : new Color(0.22f, 0.22f, 0.22f);
        }
    }

    private static Color GetFpsColor(float fps)
    {
        if (fps >= 60f) return new Color(0.2f, 0.9f, 0.2f);
        if (fps >= 30f) return new Color(0.9f, 0.9f, 0.2f);
        return new Color(0.9f, 0.2f, 0.2f);
    }

    private static Color GetTimeColor(float ms)
    {
        if (ms <= 16f) return new Color(0.2f, 0.9f, 0.2f);
        if (ms <= 33f) return new Color(0.9f, 0.9f, 0.2f);
        return new Color(0.9f, 0.2f, 0.2f);
    }

    private TextMeshProUGUI CreateLabel(Transform parent, string name,
        string text, int size, bool bold)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        go.GetComponent<RectTransform>().sizeDelta = new Vector2(0, size + 8);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = size;
        tmp.color = Color.white;
        tmp.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
        tmp.alignment = bold ? TextAlignmentOptions.Center : TextAlignmentOptions.Left;
        return tmp;
    }

    private Button CreateButton(Transform parent, string text, UnityEngine.Events.UnityAction onClick)
    {
        var go = new GameObject(text, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        go.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 36);
        go.GetComponent<Image>().color = new Color(0.22f, 0.22f, 0.22f);

        var tGO = new GameObject("Text", typeof(RectTransform));
        tGO.transform.SetParent(go.transform, false);
        var tRT = tGO.GetComponent<RectTransform>();
        tRT.anchorMin = Vector2.zero;
        tRT.anchorMax = Vector2.one;
        tRT.sizeDelta = Vector2.zero;
        var tmp = tGO.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = 13;
        tmp.color = Color.white;
        tmp.alignment = TextAlignmentOptions.Center;

        var btn = go.GetComponent<Button>();
        btn.onClick.AddListener(onClick);
        return btn;
    }

    private void CreateDivider(Transform parent)
    {
        var go = new GameObject("Divider", typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        go.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 1);
        go.GetComponent<Image>().color = new Color(1, 1, 1, 0.1f);
    }
}
