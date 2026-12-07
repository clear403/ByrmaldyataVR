using UnityEngine;

[RequireComponent(typeof(Collider))]
public class DosimeterDragger : MonoBehaviour
{
    [HideInInspector]
    public DosimeterSpawner spawner;

    private Camera cam;
    private bool isDragging;
    private Vector3 grabOffset;
    private Plane dragPlane;
    private Renderer rend;
    private bool isHovered;

    private void Awake()
    {
        cam = Camera.main;
        rend = GetComponentInChildren<Renderer>();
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
            mat.SetColor("_EmissionColor", Color.white * 0.3f);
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
        float radius = transform.localScale.x * 0.5f;

        if (spawner != null)
        {
            target.x = Mathf.Clamp(target.x,
                spawner.platformCenter.x - spawner.platformSize.x * 0.5f + radius,
                spawner.platformCenter.x + spawner.platformSize.x * 0.5f - radius);
            target.z = Mathf.Clamp(target.z,
                spawner.platformCenter.z - spawner.platformSize.z * 0.5f + radius,
                spawner.platformCenter.z + spawner.platformSize.z * 0.5f - radius);
        }

        target.y = Mathf.Max(radius, target.y);
        transform.position = target;
    }

    private void EndDrag()
    {
        if (!isDragging) return;
        isDragging = false;
        if (!isHovered) SetHighlight(false);
    }

    private void OnDestroy()
    {
        if (spawner != null) spawner.Unregister(GetComponent<Dosimeter>());
    }
}
