using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class UILayoutManager : MonoBehaviour
{
    private const float PanelWidth = 300f;
    private const float Margin = 10f;

    private void Start()
    {
        StartCoroutine(BuildLayout());
    }

    private IEnumerator BuildLayout()
    {
        RectTransform debug = null;
        RectTransform radiation = null;
        RectTransform barrier = null;
        RectTransform dosimeter = null;
        RectTransform selection = null;

        float waited = 0f;
        while (waited < 3f)
        {
            debug = FindPanel("DebugPanel");
            radiation = FindPanel("RadiationPanel");
            barrier = FindPanel("BarrierPanel");
            dosimeter = FindPanel("DosimeterPanel");
            selection = FindPanel("SelectionPanel");

            if (debug != null && radiation != null && barrier != null &&
                dosimeter != null && selection != null)
                break;

            waited += Time.unscaledDeltaTime;
            yield return null;
        }

        if (debug == null || radiation == null || barrier == null ||
            dosimeter == null || selection == null)
        {
            Debug.LogError("UILayoutManager: не все панели найдены");
            yield break;
        }

        BuildScroll("LeftScroll", true, new[] { debug, radiation, barrier });
        BuildScroll("RightScroll", false, new[] { dosimeter, selection });
    }

    private RectTransform FindPanel(string panelName)
    {
        foreach (RectTransform rt in GetComponentsInChildren<RectTransform>(true))
        {
            if (rt.name == panelName)
                return rt;
        }
        return null;
    }

    private void BuildScroll(string name, bool left, RectTransform[] panels)
    {
        var rootGo = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(ScrollRect));
        rootGo.transform.SetParent(transform, false);

        var root = rootGo.GetComponent<RectTransform>();
        if (left)
        {
            root.anchorMin = new Vector2(0f, 0f);
            root.anchorMax = new Vector2(0f, 1f);
            root.pivot = new Vector2(0f, 0.5f);
            root.anchoredPosition = new Vector2(Margin, 0f);
        }
        else
        {
            root.anchorMin = new Vector2(1f, 0f);
            root.anchorMax = new Vector2(1f, 1f);
            root.pivot = new Vector2(1f, 0.5f);
            root.anchoredPosition = new Vector2(-Margin, 0f);
        }
        root.sizeDelta = new Vector2(PanelWidth, -2f * Margin);

        var rootImage = rootGo.GetComponent<Image>();
        rootImage.color = new Color(0.04f, 0.06f, 0.09f, 0.55f);
        rootImage.raycastTarget = true;

        var viewportGo = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
        viewportGo.transform.SetParent(root, false);
        var viewport = viewportGo.GetComponent<RectTransform>();
        viewport.anchorMin = Vector2.zero;
        viewport.anchorMax = Vector2.one;
        viewport.offsetMin = new Vector2(0f, 0f);
        viewport.offsetMax = new Vector2(-10f, 0f);

        var contentGo = new GameObject("Content", typeof(RectTransform),
            typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
        contentGo.transform.SetParent(viewport, false);
        var content = contentGo.GetComponent<RectTransform>();
        content.anchorMin = new Vector2(0f, 1f);
        content.anchorMax = new Vector2(1f, 1f);
        content.pivot = new Vector2(0.5f, 1f);
        content.anchoredPosition = Vector2.zero;
        content.sizeDelta = new Vector2(0f, 0f);

        var layout = contentGo.GetComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(4, 4, 4, 4);
        layout.spacing = 8f;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;

        var contentFitter = contentGo.GetComponent<ContentSizeFitter>();
        contentFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        foreach (RectTransform panel in panels)
        {
            if (panel == null) continue;

            panel.SetParent(content, false);
            panel.anchorMin = new Vector2(0f, 1f);
            panel.anchorMax = new Vector2(1f, 1f);
            panel.pivot = new Vector2(0.5f, 1f);
            panel.anchoredPosition = Vector2.zero;
            panel.sizeDelta = new Vector2(0f, panel.sizeDelta.y);

            var panelFitter = panel.GetComponent<ContentSizeFitter>();
            if (panelFitter != null) Destroy(panelFitter);

            var element = panel.GetComponent<LayoutElement>() ?? panel.gameObject.AddComponent<LayoutElement>();
            element.flexibleWidth = 1f;
        }

        var scrollbarGo = new GameObject("Scrollbar", typeof(RectTransform), typeof(Image), typeof(Scrollbar));
        scrollbarGo.transform.SetParent(root, false);
        var scrollbarRect = scrollbarGo.GetComponent<RectTransform>();
        scrollbarRect.anchorMin = new Vector2(1f, 0f);
        scrollbarRect.anchorMax = new Vector2(1f, 1f);
        scrollbarRect.pivot = new Vector2(1f, 0.5f);
        scrollbarRect.sizeDelta = new Vector2(8f, -8f);
        scrollbarRect.anchoredPosition = new Vector2(-4f, 0f);

        var scrollbarImage = scrollbarGo.GetComponent<Image>();
        scrollbarImage.color = new Color(0.12f, 0.16f, 0.22f, 0.85f);

        var handleGo = new GameObject("Handle", typeof(RectTransform), typeof(Image));
        handleGo.transform.SetParent(scrollbarGo.transform, false);
        var handle = handleGo.GetComponent<RectTransform>();
        handle.anchorMin = Vector2.zero;
        handle.anchorMax = Vector2.one;
        handle.sizeDelta = Vector2.zero;
        var handleImage = handleGo.GetComponent<Image>();
        handleImage.color = new Color(0.25f, 0.55f, 0.75f, 0.9f);

        var scrollbar = scrollbarGo.GetComponent<Scrollbar>();
        scrollbar.direction = Scrollbar.Direction.BottomToTop;
        scrollbar.handleRect = handle;
        scrollbar.targetGraphic = handleImage;

        var scroll = rootGo.GetComponent<ScrollRect>();
        scroll.viewport = viewport;
        scroll.content = content;
        scroll.horizontal = false;
        scroll.vertical = true;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 30f;
        scroll.inertia = false;
        scroll.verticalScrollbar = scrollbar;
        scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.Permanent;
    }
}
