using Simulation.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SelectionPropertiesPanel : MonoBehaviour
{
    private GameObject panelGO;
    private TextMeshProUGUI titleLabel, hintLabel;

    private GameObject sizeRow, densityRow, strengthRow, thicknessRow, rotationRow;
    private Slider sizeSlider, densitySlider, strengthSlider, thicknessSlider, rotationSlider;
    private TextMeshProUGUI sizeLabel, densityLabel, strengthLabel, thicknessLabel, rotationLabel;

    private ISelectable currentTarget;

    private string sizeTitle = "Размер";
    private string densityTitle = "Плотность";
    private string strengthTitle = "Коэф. ослабления";
    private string thicknessTitle = "Толщина";
    private string rotationTitle = "Угол поворота";

    private void Start()
    {
        BuildPanel();
        HidePanel();
        SelectionEvents.OnSelectionChanged += OnSelectionChanged;
    }

    private void OnDestroy()
    {
        SelectionEvents.OnSelectionChanged -= OnSelectionChanged;
    }

    private void OnSelectionChanged(ISelectable selectable)
    {
        if (selectable == null)
        {
            HidePanel();
            return;
        }

        currentTarget = selectable;
        ShowForType(selectable);
    }

    private void ShowForType(ISelectable selectable)
    {
        panelGO.SetActive(true);
        titleLabel.text = selectable.DisplayName;

        SelectableProperties props = selectable.GetProperties();

        sizeRow.SetActive(false);
        densityRow.SetActive(false);
        strengthRow.SetActive(false);
        thicknessRow.SetActive(false);
        rotationRow.SetActive(false);

        sizeTitle = "Размер";
        densityTitle = "Плотность";
        strengthTitle = "Коэф. ослабления";
        thicknessTitle = "Толщина";
        rotationTitle = "Угол поворота";
        hintLabel.text = string.Empty;

        switch (selectable.Category)
        {
            case SelectableCategory.Dosimeter:
                sizeRow.SetActive(true);
                hintLabel.text = "Цвет сферы — накопленная доза";
                break;

            case SelectableCategory.SolidBarrier:
                sizeRow.SetActive(true);
                thicknessRow.SetActive(true);
                sizeTitle = "Ширина";
                hintLabel.text = "Глухая преграда: полная блокировка";
                break;

            case SelectableCategory.AttenuatingBarrier:
                sizeRow.SetActive(true);
                densityRow.SetActive(true);
                strengthRow.SetActive(true);
                thicknessRow.SetActive(true);
                sizeTitle = "Ширина";
                hintLabel.text = "I = I0 · exp(-μ·ρ·d)";
                break;

            case SelectableCategory.Mirror:
                sizeRow.SetActive(true);
                rotationRow.SetActive(true);
                hintLabel.text = "Поворот меняет нормаль отражения";
                break;

            case SelectableCategory.Magnet:
                sizeRow.SetActive(true);
                densityRow.SetActive(true);
                strengthRow.SetActive(true);
                rotationRow.SetActive(true);
                sizeTitle = "Радиус поля";
                densityTitle = "Вкл (0/1)";
                strengthTitle = "Сила магнита";
                hintLabel.text = "F = q · v × B";
                break;

            case SelectableCategory.SlowdownZone:
                sizeRow.SetActive(true);
                densityRow.SetActive(true);
                thicknessRow.SetActive(true);
                densityTitle = "Замедление";
                hintLabel.text = "Газовая зона: скорость частиц падает";
                break;

            default:
                sizeRow.SetActive(true);
                densityRow.SetActive(true);
                strengthRow.SetActive(true);
                thicknessRow.SetActive(true);
                rotationRow.SetActive(true);
                break;
        }

        densitySlider.minValue = selectable.Category == SelectableCategory.AttenuatingBarrier ? 0.1f : 0f;
        densitySlider.maxValue = selectable.Category == SelectableCategory.AttenuatingBarrier ? 10f : 1f;
        strengthSlider.minValue = selectable.Category == SelectableCategory.Magnet ? 0f : 0f;
        strengthSlider.maxValue = selectable.Category == SelectableCategory.Magnet ? 20f : 1f;

        sizeSlider.SetValueWithoutNotify(props.size);
        densitySlider.SetValueWithoutNotify(props.density);
        strengthSlider.SetValueWithoutNotify(props.strength);
        thicknessSlider.SetValueWithoutNotify(props.thickness);
        rotationSlider.SetValueWithoutNotify(props.rotationY);

        RefreshValueLabels();
    }

    private void RefreshValueLabels()
    {
        if (sizeLabel != null)
            sizeLabel.text = $"{sizeTitle}: {sizeSlider.value:F2}";
        if (densityLabel != null)
            densityLabel.text = $"{densityTitle}: {densitySlider.value:F2}";
        if (strengthLabel != null)
            strengthLabel.text = $"{strengthTitle}: {strengthSlider.value:F2}";
        if (thicknessLabel != null)
            thicknessLabel.text = $"{thicknessTitle}: {thicknessSlider.value:F2}";
        if (rotationLabel != null)
            rotationLabel.text = $"{rotationTitle}: {rotationSlider.value:F0}°";
    }

    private void HidePanel()
    {
        currentTarget = null;
        if (panelGO != null) panelGO.SetActive(false);
    }

    private void ApplyProperties()
    {
        if (currentTarget == null) return;

        currentTarget.SetProperties(new SelectableProperties
        {
            size = sizeSlider.value,
            density = densitySlider.value,
            strength = strengthSlider.value,
            thickness = thicknessSlider.value,
            rotationY = rotationSlider.value
        });
    }

    private void BuildPanel()
    {
        panelGO = new GameObject("SelectionPanel", typeof(RectTransform), typeof(Image));
        panelGO.transform.SetParent(transform, false);

        var rt = panelGO.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(1f, 0f);
        rt.anchorMax = new Vector2(1f, 0f);
        rt.pivot = new Vector2(1f, 0f);
        rt.anchoredPosition = new Vector2(-10f, 10f);
        rt.sizeDelta = new Vector2(290f, 0f);
        panelGO.GetComponent<Image>().color = new Color(0.12f, 0.12f, 0.12f, 0.92f);

        var layout = panelGO.AddComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(12, 12, 12, 12);
        layout.spacing = 6;
        layout.childControlWidth = true;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = true;

        var fitter = panelGO.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        Transform p = panelGO.transform;

        titleLabel = CreateLabel(p, "Title", "Выберите объект", 16, true);
        CreateDivider(p);

        hintLabel = CreateLabel(p, "Hint", string.Empty, 12, false);
        hintLabel.color = new Color(0.6f, 0.9f, 0.6f);
        CreateDivider(p);

        (sizeSlider, sizeLabel, sizeRow) = MakeSliderRow(p, "Размер", 0.1f, 5f, 1f, false);
        (densitySlider, densityLabel, densityRow) = MakeSliderRow(p, "Плотность", 0f, 10f, 1f, false);
        (strengthSlider, strengthLabel, strengthRow) = MakeSliderRow(p, "Коэф. ослабления", 0f, 1f, 0.1f, false);
        (thicknessSlider, thicknessLabel, thicknessRow) = MakeSliderRow(p, "Толщина", 0.1f, 5f, 1f, false);
        (rotationSlider, rotationLabel, rotationRow) = MakeSliderRow(p, "Угол поворота", 0f, 360f, 0f, false);

        rotationRow.SetActive(false);

        sizeSlider.onValueChanged.AddListener(v => { RefreshValueLabels(); ApplyProperties(); });
        densitySlider.onValueChanged.AddListener(v => { RefreshValueLabels(); ApplyProperties(); });
        strengthSlider.onValueChanged.AddListener(v => { RefreshValueLabels(); ApplyProperties(); });
        thicknessSlider.onValueChanged.AddListener(v => { RefreshValueLabels(); ApplyProperties(); });
        rotationSlider.onValueChanged.AddListener(v => { RefreshValueLabels(); ApplyProperties(); });
    }

    private (Slider, TextMeshProUGUI, GameObject) MakeSliderRow(
        Transform parent, string labelText, float min, float max, float value, bool whole)
    {
        var rowGO = new GameObject(labelText + "_Row", typeof(RectTransform));
        rowGO.transform.SetParent(parent, false);
        rowGO.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 46);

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

        return (slider, lbl, rowGO);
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

    private void CreateDivider(Transform parent)
    {
        var go = new GameObject("Divider", typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        go.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 1);
        go.GetComponent<Image>().color = new Color(1, 1, 1, 0.1f);
    }
}
