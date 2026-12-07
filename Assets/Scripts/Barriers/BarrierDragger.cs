using UnityEngine;

[RequireComponent(typeof(Collider))]
public class BarrierDragger : MonoBehaviour
{
    private BarrierSpawner spawner;
    private Camera cam;
    private bool isDragging;
    private Plane dragPlane;
    private Vector3 grabOffset;
    private Renderer rend;
    private bool isHovered;

    private void Awake()
    {
        cam = Camera.main;
        rend = GetComponentInChildren<Renderer>();
        spawner = FindFirstObjectByType<BarrierSpawner>();
    }

    private void Update()
    {
        if (cam == null) cam = Camera.main;

        HandleHover();
        if (Input.GetMouseButtonDown(0)) TryBeginDrag();
        if (Input.GetMouseButton(0) && isDragging) DoDrag();
        if (Input.GetMouseButtonUp(0)) EndDrag();
    }

    private void HandleHover()
    {
        if (isDragging || cam == null) return;

        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        bool hit = Physics.Raycast(ray, out RaycastHit hitInfo, 1000f)
                   && hitInfo.collider != null
                   && hitInfo.collider.gameObject == gameObject;

        if (hit && !isHovered)
        {
            isHovered = true;
            SetHighlight(true);
        }
        else if (!hit && isHovered)
        {
            isHovered = false;
            SetHighlight(false);
        }
    }

    private void SetHighlight(bool on)
    {
        if (rend == null) return;

        Material mat = rend.material;
        if (on)
        {
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", Color.cyan * 0.25f);
        }
        else
        {
            mat.DisableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", Color.black);
        }
    }

    private void TryBeginDrag()
    {
        if (cam == null) return;
        if (UnityEngine.EventSystems.EventSystem.current != null &&
            UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
            return;

        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        if (!Physics.Raycast(ray, out RaycastHit hit, 1000f)) return;
        if (hit.collider == null || hit.collider.gameObject != gameObject) return;

        isDragging = true;
        dragPlane = new Plane(cam.transform.forward, transform.position);
        grabOffset = transform.position - hit.point;
    }

    private void DoDrag()
    {
        if (cam == null) return;

        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        if (!dragPlane.Raycast(ray, out float enter)) return;

        Vector3 target = ray.GetPoint(enter) + grabOffset;

        if (spawner != null)
        {
            float hx = transform.localScale.x * 0.5f;
            float hz = transform.localScale.z * 0.5f;
            target.x = Mathf.Clamp(target.x, spawner.MinX + hx, spawner.MaxX - hx);
            target.z = Mathf.Clamp(target.z, spawner.MinZ + hz, spawner.MaxZ - hz);
        }

        target.y = Mathf.Clamp(target.y, 0.2f, 5f);
        transform.position = target;
    }

    private void EndDrag()
    {
        if (!isDragging) return;
        isDragging = false;
        if (!isHovered) SetHighlight(false);
    }
}
