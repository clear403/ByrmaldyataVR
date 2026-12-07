using Simulation.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BarrierUI : MonoBehaviour
{
    private IBarrierSpawner spawner;

    private void Start()
    {
        spawner = SimulationLocator.Barriers;
        if (spawner == null)
        {
            Debug.LogError("BarrierUI: не найден IBarrierSpawner", this);
            return;
        }
        BuildPanel();
    }

    private void BuildPanel()
    {
        var panelGO = new GameObject("BarrierPanel", typeof(RectTransform), typeof(Image));
        panelGO.transform.SetParent(transform, false);

        var rt = panelGO.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 0f);
        rt.anchorMax = new Vector2(0f, 0f);
        rt.pivot = new Vector2(0f, 0f);
        rt.anchoredPosition = new Vector2(10f, 10f);
        rt.sizeDelta = new Vector2(280f, 0f);
        panelGO.GetComponent<Image>().color = new Color(0.12f, 0.12f, 0.12f, 0.92f);

        var layout = panelGO.AddComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(12, 12, 12, 12);
        layout.spacing = 8;
        layout.childControlWidth = true;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = true;

        var fitter = panelGO.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        Transform p = panelGO.transform;

        CreateLabel(p, "Title", "Преграды", 16, true);
        CreateDivider(p);

        CreateSmallLabel(p, "Глухая — полная блокировка");
        var solidBtn = CreateButton(p, "Добавить глухую преграду");
        solidBtn.onClick.AddListener(() => spawner.SpawnSolid());

        CreateDivider(p);

        CreateSmallLabel(p, "Настраиваемая — закон Бугера-Ламберта");
        var attenBtn = CreateButton(p, "Добавить настраиваемую преграду");
        attenBtn.onClick.AddListener(() => spawner.SpawnAttenuating());

        CreateDivider(p);

        CreateSmallLabel(p, "Зеркала и магниты — перетаскиваются мышью");
        var mirrorBtn = CreateButton(p, "Добавить зеркало");
        mirrorBtn.onClick.AddListener(() => spawner.SpawnMirror());
        var magnetBtn = CreateButton(p, "Добавить магнит");
        magnetBtn.onClick.AddListener(() => spawner.SpawnMagnet());

        CreateDivider(p);

        var deleteBtn = CreateButton(p, "Удалить все преграды");
        deleteBtn.GetComponent<Image>().color = new Color(0.3f, 0.12f, 0.12f);
        deleteBtn.onClick.AddListener(() => spawner.DeleteAll());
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
        tmp.fontSize = 12;
        tmp.color = new Color(0.6f, 0.6f, 0.6f);
    }

    private Button CreateButton(Transform parent, string text)
    {
        var go = new GameObject(text, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        go.GetComponent<Image>().color = new Color(0.22f, 0.22f, 0.22f);

        var tGO = new GameObject("Text", typeof(RectTransform));
        tGO.transform.SetParent(go.transform, false);
        var tRT = tGO.GetComponent<RectTransform>();
        tRT.anchorMin = Vector2.zero;
        tRT.anchorMax = Vector2.one;
        tRT.sizeDelta = Vector2.zero;
        var tmp = tGO.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = 14;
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
