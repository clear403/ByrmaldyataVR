using Simulation.Core;
using UnityEngine;

public class SelectionManager : MonoBehaviour
{
    public static SelectionManager Instance { get; private set; }

    public ISelectable Selected { get; private set; }
    public GameObject SelectedGO { get; private set; }

    [Header("Outline настройки")]
    public Color outlineColor = Color.cyan;
    public float outlineWidth = 5f;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Update()
    {
        if (!Input.GetMouseButtonDown(0)) return;
        if (UnityEngine.EventSystems.EventSystem.current != null &&
            UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
            return;

        TrySelect();
    }

    private void TrySelect()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, 1000f))
        {
            var selectable = hit.collider.GetComponent<ISelectable>()
                          ?? hit.collider.GetComponentInParent<ISelectable>();

            if (selectable != null)
            {
                Select(selectable, hit.collider.gameObject);
                return;
            }
        }

        Deselect();
    }

    public void Select(ISelectable selectable, GameObject go)
    {
        Deselect();

        Selected = selectable;
        SelectedGO = go;

        AddOutline(go);
        selectable.OnSelected();
        SelectionEvents.Raise(selectable);
    }

    public void Deselect()
    {
        if (Selected == null) return;

        RemoveOutline(SelectedGO);
        Selected.OnDeselected();
        Selected = null;
        SelectedGO = null;
        SelectionEvents.Raise(null);
    }

    private void AddOutline(GameObject go)
    {
        if (go == null) return;

        var outline = go.GetComponent<Outline>() ?? go.GetComponentInChildren<Outline>();
        if (outline == null)
            outline = go.AddComponent<Outline>();

        outline.OutlineMode = Outline.Mode.OutlineAll;
        outline.OutlineColor = outlineColor;
        outline.OutlineWidth = outlineWidth;
        outline.enabled = true;
    }

    private void RemoveOutline(GameObject go)
    {
        if (go == null) return;

        var outline = go.GetComponent<Outline>() ?? go.GetComponentInChildren<Outline>();
        if (outline != null) outline.enabled = false;
    }
}
