using Simulation.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RadiationUI : MonoBehaviour
{
    private ISimulationControl control;

    private TextMeshProUGUI intensityLabel, coneAngleLabel, speedLabel,
        accelLabel, distanceLabel, simSpeedLabel,
        pauseButtonText, particleCountLabel;

    private Slider intensitySlider, coneAngleSlider, speedSlider,
        accelSlider, distanceSlider, simSpeedSlider;

    private Button pauseButton, resetButton;
    private Button btnOmni, btnCone, btnBeam;
    private GameObject coneAngleRow;

    private void OnEnable()
    {
        SimulationEvents.ConfigChanged += OnConfigChanged;
        SimulationEvents.PauseChanged += OnPauseChanged;
    }

    private void OnDisable()
    {
        SimulationEvents.ConfigChanged -= OnConfigChanged;
        SimulationEvents.PauseChanged -= OnPauseChanged;
    }

    private void Start()
    {
        TryBind();
        if (control == null)
        {
            Debug.LogError("RadiationUI: не найден ISimulationControl (Radiation)", this);
            return;
        }

        SetupCanvas();
        BuildPanel();
        RefreshLabels();
    }

    private void Update()
    {
        if (control == null)
        {
            TryBind();
            if (control == null) return;

            if (intensitySlider == null)
            {
                SetupCanvas();
                BuildPanel();
                RefreshLabels();
            }
        }

        if (particleCountLabel != null)
            particleCountLabel.text = $"Частицы: {control.ActiveParticleCount}";
    }

    private void TryBind()
    {
        control = SimulationLocator.Control;
    }

    private void OnConfigChanged()
    {
        if (control != null && intensitySlider != null) RefreshLabels();
    }

    private void OnPauseChanged(bool paused)
    {
        if (pauseButtonText != null)
            pauseButtonText.text = paused ? "Пуск" : "Пауза";
    }

    private void SetupCanvas()
    {
        var scaler = GetComponent<CanvasScaler>() ?? gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        if (GetComponent<GraphicRaycaster>() == null)
            gameObject.AddComponent<GraphicRaycaster>();
    }

    private void BuildPanel()
    {
        var panelGO = new GameObject("RadiationPanel", typeof(RectTransform), typeof(Image));
        panelGO.transform.SetParent(transform, false);
        var panelRT = panelGO.GetComponent<RectTransform>();
        panelRT.anchorMin = new Vector2(0, 1);
        panelRT.anchorMax = new Vector2(0, 1);
        panelRT.pivot = new Vector2(0, 1);
        panelRT.anchoredPosition = new Vector2(10f, -150f);
        panelRT.sizeDelta = new Vector2(280f, 0f);
        panelGO.GetComponent<Image>().color = new Color(0.12f, 0.12f, 0.12f, 0.92f);

        var layout = panelGO.AddComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(12, 12, 12, 12);
        layout.spacing = 7;
        layout.childControlWidth = true;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = true;

        var fitter = panelGO.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        Transform p = panelGO.transform;

        CreateLabel(p, "Title", "Излучатель", 18, true);
        CreateDivider(p);

        CreateSmallLabel(p, "Режим потока");

        var modeRow = new GameObject("ModeRow", typeof(RectTransform));
        modeRow.transform.SetParent(p, false);
        modeRow.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 36);
        var modeHL = modeRow.AddComponent<HorizontalLayoutGroup>();
        modeHL.spacing = 6;
        modeHL.childControlWidth = true;
        modeHL.childControlHeight = true;
        modeHL.childForceExpandWidth = true;

        btnOmni = CreateModeButton(modeRow.transform, "Omnidirec.", () => SetMode(EmissionMode.Omnidirectional));
        btnCone = CreateModeButton(modeRow.transform, "Cone", () => SetMode(EmissionMode.Cone));
        btnBeam = CreateModeButton(modeRow.transform, "Beam", () => SetMode(EmissionMode.Beam));

        CreateDivider(p);

        (intensitySlider, intensityLabel) = MakeSlider(p, "Интенсивность",
            0, 50, control.CubesPerFrame, true);
        intensitySlider.onValueChanged.AddListener(v =>
        {
            control.CubesPerFrame = Mathf.RoundToInt(v);
        });

        coneAngleRow = new GameObject("ConeRow", typeof(RectTransform));
        coneAngleRow.transform.SetParent(p, false);
        coneAngleRow.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 48);
        var coneVL = coneAngleRow.AddComponent<VerticalLayoutGroup>();
        coneVL.childControlWidth = true;
        coneVL.childControlHeight = false;
        coneVL.childForceExpandWidth = true;
        coneVL.spacing = 2;

        (coneAngleSlider, coneAngleLabel) = MakeSlider(coneAngleRow.transform, "Угол конуса",
            1, 180, control.ConeAngle, true);
        coneAngleSlider.onValueChanged.AddListener(v =>
        {
            control.ConeAngle = v;
        });

        (speedSlider, speedLabel) = MakeSlider(p, "Скорость",
            0.1f, 20f, control.InitialSpeed, false);
        speedSlider.onValueChanged.AddListener(v =>
        {
            control.InitialSpeed = v;
        });

        (accelSlider, accelLabel) = MakeSlider(p, "Ускорение",
            0f, 10f, control.Acceleration, false);
        accelSlider.onValueChanged.AddListener(v =>
        {
            control.Acceleration = v;
        });

        (distanceSlider, distanceLabel) = MakeSlider(p, "Дальность",
            1f, 50f, control.MaxDistance, false);
        distanceSlider.onValueChanged.AddListener(v =>
        {
            control.MaxDistance = v;
        });

        CreateDivider(p);

        (simSpeedSlider, simSpeedLabel) = MakeSlider(p, "Скорость симуляции",
            0.1f, 5f, control.SimulationSpeed, false);
        simSpeedSlider.onValueChanged.AddListener(v =>
        {
            control.SimulationSpeed = v;
        });

        CreateDivider(p);

        var btnRow = new GameObject("ButtonRow", typeof(RectTransform));
        btnRow.transform.SetParent(p, false);
        btnRow.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 40);
        var hl = btnRow.AddComponent<HorizontalLayoutGroup>();
        hl.spacing = 8;
        hl.childControlWidth = true;
        hl.childControlHeight = true;
        hl.childForceExpandWidth = true;

        pauseButton = CreateButton(btnRow.transform, "Пауза");
        pauseButton.onClick.AddListener(OnPauseClicked);
        pauseButtonText = pauseButton.GetComponentInChildren<TextMeshProUGUI>();

        resetButton = CreateButton(btnRow.transform, "Сброс");
        resetButton.onClick.AddListener(() =>
        {
            if (SimulationLocator.Scenes != null)
                SimulationLocator.Scenes.LoadScene(SimulationLocator.Scenes.CurrentScene);
            else
                control.ResetSimulation();
        });

        CreateDivider(p);

        particleCountLabel = CreateLabel(p, "Counter", "Частицы: 0", 14, false);

        UpdateModeButtons();
        UpdateConeVisibility();
    }

    private void SetMode(EmissionMode mode)
    {
        control.Mode = mode;
    }

    private void UpdateModeButtons()
    {
        if (control == null) return;
        SetButtonColor(btnOmni, control.Mode == EmissionMode.Omnidirectional);
        SetButtonColor(btnCone, control.Mode == EmissionMode.Cone);
        SetButtonColor(btnBeam, control.Mode == EmissionMode.Beam);
        UpdateConeVisibility();
    }

    private void SetButtonColor(Button btn, bool active)
    {
        if (btn == null) return;
        btn.GetComponent<Image>().color = active
            ? new Color(0.2f, 0.5f, 1f)
            : new Color(0.25f, 0.25f, 0.25f);
    }

    private void UpdateConeVisibility()
    {
        if (coneAngleRow != null && control != null)
            coneAngleRow.SetActive(control.Mode == EmissionMode.Cone);
    }

    private void OnPauseClicked()
    {
        control.TogglePause();
    }

    private void RefreshLabels()
    {
        if (control == null || intensitySlider == null) return;

        intensitySlider.SetValueWithoutNotify(control.CubesPerFrame);
        intensityLabel.text = $"Интенсивность: {control.CubesPerFrame}";

        coneAngleSlider.SetValueWithoutNotify(control.ConeAngle);
        coneAngleLabel.text = $"Угол конуса: {control.ConeAngle:F0}°";

        speedSlider.SetValueWithoutNotify(control.InitialSpeed);
        speedLabel.text = $"Скорость: {control.InitialSpeed:F1}";

        accelSlider.SetValueWithoutNotify(control.Acceleration);
        accelLabel.text = $"Ускорение: {control.Acceleration:F1}";

        distanceSlider.SetValueWithoutNotify(control.MaxDistance);
        distanceLabel.text = $"Дальность: {control.MaxDistance:F1}м";

        simSpeedSlider.SetValueWithoutNotify(control.SimulationSpeed);
        simSpeedLabel.text = $"x{control.SimulationSpeed:F1}";

        pauseButtonText.text = control.IsPaused ? "Пуск" : "Пауза";
        UpdateModeButtons();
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

    private void CreateSmallLabel(Transform parent, string text)
    {
        var go = new GameObject("SmallLabel", typeof(RectTransform));
        go.transform.SetParent(parent, false);
        go.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 18);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = 13;
        tmp.color = new Color(0.7f, 0.7f, 0.7f);
    }

    private Button CreateModeButton(Transform parent, string text, UnityEngine.Events.UnityAction onClick)
    {
        var go = new GameObject(text, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        go.GetComponent<Image>().color = new Color(0.25f, 0.25f, 0.25f);

        var le = go.AddComponent<LayoutElement>();
        le.preferredHeight = 36;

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

    private (Slider, TextMeshProUGUI) MakeSlider(Transform parent, string labelText,
        float min, float max, float value, bool whole)
    {
        var rowGO = new GameObject(labelText + "_Row", typeof(RectTransform));
        rowGO.transform.SetParent(parent, false);
        rowGO.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 48);
        var vl = rowGO.AddComponent<VerticalLayoutGroup>();
        vl.childControlWidth = true;
        vl.childControlHeight = false;
        vl.childForceExpandWidth = true;
        vl.spacing = 2;

        var lbl = CreateLabel(rowGO.transform, "Lbl", labelText, 13, false);
        lbl.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 18);

        var sGO = new GameObject("Slider", typeof(RectTransform));
        sGO.transform.SetParent(rowGO.transform, false);
        sGO.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 22);

        var bg = new GameObject("BG", typeof(RectTransform), typeof(Image));
        bg.transform.SetParent(sGO.transform, false);
        var bgRT = bg.GetComponent<RectTransform>();
        bgRT.anchorMin = new Vector2(0, 0.3f);
        bgRT.anchorMax = new Vector2(1, 0.7f);
        bgRT.sizeDelta = Vector2.zero;
        bg.GetComponent<Image>().color = new Color(0.3f, 0.3f, 0.3f);

        var fa = new GameObject("FillArea", typeof(RectTransform));
        fa.transform.SetParent(sGO.transform, false);
        var faRT = fa.GetComponent<RectTransform>();
        faRT.anchorMin = new Vector2(0, 0.3f);
        faRT.anchorMax = new Vector2(1, 0.7f);
        faRT.sizeDelta = new Vector2(-10, 0);
        faRT.anchoredPosition = new Vector2(-5, 0);

        var fill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
        fill.transform.SetParent(fa.transform, false);
        fill.GetComponent<RectTransform>().sizeDelta = new Vector2(10, 0);
        fill.GetComponent<Image>().color = new Color(0.2f, 0.6f, 1f);

        var ha = new GameObject("HandleArea", typeof(RectTransform));
        ha.transform.SetParent(sGO.transform, false);
        var haRT = ha.GetComponent<RectTransform>();
        haRT.anchorMin = Vector2.zero;
        haRT.anchorMax = Vector2.one;
        haRT.sizeDelta = new Vector2(-10, 0);

        var handle = new GameObject("Handle", typeof(RectTransform), typeof(Image));
        handle.transform.SetParent(ha.transform, false);
        handle.GetComponent<RectTransform>().sizeDelta = new Vector2(16, 16);
        handle.GetComponent<Image>().color = Color.white;

        var slider = sGO.AddComponent<Slider>();
        slider.fillRect = fill.GetComponent<RectTransform>();
        slider.handleRect = handle.GetComponent<RectTransform>();
        slider.minValue = min;
        slider.maxValue = max;
        slider.wholeNumbers = whole;
        slider.value = value;
        slider.direction = Slider.Direction.LeftToRight;

        return (slider, lbl);
    }

    private Button CreateButton(Transform parent, string text)
    {
        var go = new GameObject(text, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        go.GetComponent<Image>().color = new Color(0.25f, 0.25f, 0.25f);
        var le = go.AddComponent<LayoutElement>();
        le.flexibleWidth = 1;
        le.preferredHeight = 40;

        var tGO = new GameObject("Text", typeof(RectTransform));
        tGO.transform.SetParent(go.transform, false);
        var tRT = tGO.GetComponent<RectTransform>();
        tRT.anchorMin = Vector2.zero;
        tRT.anchorMax = Vector2.one;
        tRT.sizeDelta = Vector2.zero;
        var tmp = tGO.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = 15;
        tmp.color = Color.white;
        tmp.alignment = TextAlignmentOptions.Center;

        return go.GetComponent<Button>();
    }

    private void CreateDivider(Transform parent)
    {
        var go = new GameObject("Divider", typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        go.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 1);
        go.GetComponent<Image>().color = new Color(1, 1, 1, 0.1f);
    }
}
