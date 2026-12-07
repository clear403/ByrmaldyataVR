using Simulation.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DosimeterUI : MonoBehaviour
{
    private IDosimeterSpawner spawner;

    private Slider sizeSlider, maxDoseSlider, criticalDoseSlider, lerpSlider, countSlider, spacingSlider;
    private TextMeshProUGUI sizeLabel, maxDoseLabel, criticalLabel, lerpLabel, countLabel, countTitleLabel, spacingLabel;

    private void Start()
    {
        spawner = SimulationLocator.Dosimeters;
        if (spawner == null)
        {
            Debug.LogError("DosimeterUI: не найден IDosimeterSpawner", this);
            return;
        }
        BuildPanel();
    }

    private void Update()
    {
        if (countLabel != null && spawner != null)
            countLabel.text = $"Дозиметров на сцене: {spawner.Count}";
    }

    private void BuildPanel()
    {
        var panelGO = new GameObject("DosimeterPanel", typeof(RectTransform), typeof(Image));
        panelGO.transform.SetParent(transform, false);

        var rt = panelGO.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(1, 1);
        rt.anchorMax = new Vector2(1, 1);
        rt.pivot = new Vector2(1, 1);
        rt.anchoredPosition = new Vector2(-10, -10);
        rt.sizeDelta = new Vector2(280f, 0f);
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

        CreateLabel(p, "Title", "Дозиметры", 18, true);
        CreateDivider(p);

        countLabel = CreateLabel(p, "Count", "Дозиметров на сцене: 0", 13, false);
        CreateDivider(p);

        CreateSmallLabel(p, "Глобальные настройки");

        (sizeSlider, sizeLabel) = MakeSlider(p, "Размер сфер",
            0.1f, 2f, spawner.SphereSize, false);
        sizeSlider.onValueChanged.AddListener(v =>
        {
            spawner.SphereSize = v;
            spawner.ApplyGlobalSettings();
        });

        (maxDoseSlider, maxDoseLabel) = MakeSlider(p, "Макс. доза",
            10f, 500f, spawner.MaxDose, false);
        maxDoseSlider.onValueChanged.AddListener(v =>
        {
            spawner.MaxDose = v;
            spawner.ApplyGlobalSettings();
        });

        (criticalDoseSlider, criticalLabel) = MakeSlider(p, "Крит. доза",
            10f, 500f, spawner.CriticalDose, false);
        criticalDoseSlider.onValueChanged.AddListener(v =>
        {
            spawner.CriticalDose = v;
            spawner.ApplyGlobalSettings();
        });

        (lerpSlider, lerpLabel) = MakeSlider(p, "Скорость цвета",
            0.1f, 10f, spawner.ColorLerpSpeed, false);
        lerpSlider.onValueChanged.AddListener(v =>
        {
            spawner.ColorLerpSpeed = v;
            spawner.ApplyGlobalSettings();
        });

        CreateDivider(p);
        CreateSmallLabel(p, "Сетка дозиметров");

        (countSlider, countTitleLabel) = MakeSlider(p, "Количество",
            1f, 25f, 9f, true);
        countSlider.onValueChanged.AddListener(v =>
        {
            countTitleLabel.text = $"Количество: {Mathf.RoundToInt(v)}";
        });

        (spacingSlider, spacingLabel) = MakeSlider(p, "Расстояние",
            0.5f, 3f, 2f, false);
        spacingSlider.onValueChanged.AddListener(v =>
        {
            spacingLabel.text = $"Расстояние: {v:F2}";
        });

        var gridBtn = CreateButton(p, "Построить сетку");
        gridBtn.onClick.AddListener(() =>
        {
            spawner.SphereSize = sizeSlider.value;
            spawner.SpawnGrid(Mathf.RoundToInt(countSlider.value), spacingSlider.value, sizeSlider.value);
        });

        countTitleLabel.text = $"Количество: {Mathf.RoundToInt(countSlider.value)}";
        spacingLabel.text = $"Расстояние: {spacingSlider.value:F2}";

        CreateDivider(p);

        var btnRow = new GameObject("BtnRow", typeof(RectTransform));
        btnRow.transform.SetParent(p, false);
        btnRow.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 40);
        var hl = btnRow.AddComponent<HorizontalLayoutGroup>();
        hl.spacing = 8;
        hl.childControlWidth = true;
        hl.childControlHeight = true;
        hl.childForceExpandWidth = true;

        var spawnBtn = CreateButton(btnRow.transform, "+ Сфера");
        spawnBtn.onClick.AddListener(() => spawner.SpawnOne());

        var resetBtn = CreateButton(btnRow.transform, "Сброс");
        resetBtn.onClick.AddListener(() => spawner.ResetAllDoses());

        var deleteBtn = CreateButton(btnRow.transform, "Удалить все");
        deleteBtn.onClick.AddListener(() => spawner.DeleteAll());
        deleteBtn.GetComponent<Image>().color = new Color(0.5f, 0.15f, 0.15f);

        sizeLabel.text = $"Размер сфер: {spawner.SphereSize:F2}";
        maxDoseLabel.text = $"Макс. доза: {spawner.MaxDose:F0}";
        criticalLabel.text = $"Крит. доза: {spawner.CriticalDose:F0}";
        lerpLabel.text = $"Скорость цвета: {spawner.ColorLerpSpeed:F1}";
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
        var go = new GameObject("SL", typeof(RectTransform));
        go.transform.SetParent(parent, false);
        go.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 18);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = 13;
        tmp.color = new Color(0.7f, 0.7f, 0.7f);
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
        tmp.fontSize = 13;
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
