using Simulation.Core;
using UnityEngine;

public class MagnetObject : MonoBehaviour, ISelectable, IRadiationInteractable
{
    [Header("Параметры магнита")]
    public float fieldStrength = 5f;
    public float fieldRadius = 3f;
    public bool isActive = true;

    [Header("Визуал (заполняется ModelStyler)")]
    [HideInInspector] public GameObject fieldVisual;
    [HideInInspector] public Renderer ringRenderer;
    [HideInInspector] public Material fieldMaterial;
    [HideInInspector] public Material[] activeRingMaterials;
    [HideInInspector] public Material[] inactiveRingMaterials;

    public Vector3 FieldDirection => transform.up;
    public string DisplayName => "Магнит";
    public SelectableCategory Category => SelectableCategory.Magnet;

    private bool lastActive;
    private float lastRadius;

    private void Awake()
    {
        foreach (Collider col in GetComponents<Collider>())
            Destroy(col);

        var clickCol = gameObject.AddComponent<BoxCollider>();
        clickCol.size = new Vector3(0.6f, 0.6f, 0.6f);

        ModelStyler.StyleMagnet(this);
        lastActive = isActive;
        lastRadius = fieldRadius;
    }

    private void OnEnable() => RadiationRegistry.Register(this);
    private void OnDisable() => RadiationRegistry.Unregister(this);

    private void Update()
    {
        if (lastActive != isActive)
        {
            lastActive = isActive;
            RefreshVisual();
        }

        if (!Mathf.Approximately(lastRadius, fieldRadius))
        {
            lastRadius = fieldRadius;
            RefreshVisual();
        }
    }

    public void RefreshVisual()
    {
        if (ringRenderer != null && activeRingMaterials != null && inactiveRingMaterials != null)
            ringRenderer.sharedMaterials = isActive ? activeRingMaterials : inactiveRingMaterials;

        if (fieldVisual != null)
            fieldVisual.transform.localScale = Vector3.one * Mathf.Max(0.01f, fieldRadius) * 2f;

        if (fieldMaterial != null)
        {
            fieldMaterial.color = isActive
                ? new Color(0.1f, 0.6f, 1f, 0.06f)
                : new Color(0.45f, 0.45f, 0.45f, 0.035f);
        }
    }

    public void OnSelected() { }
    public void OnDeselected() { }

    public SelectableProperties GetProperties()
    {
        return new SelectableProperties
        {
            size = fieldRadius,
            strength = fieldStrength,
            density = isActive ? 1f : 0f,
            rotationY = transform.eulerAngles.y
        };
    }

    public void SetProperties(SelectableProperties props)
    {
        fieldRadius = Mathf.Max(0.1f, props.size);
        fieldStrength = props.strength;
        isActive = props.density > 0.5f;
        transform.rotation = Quaternion.Euler(0f, props.rotationY, 0f);
        RefreshVisual();
        lastActive = isActive;
        lastRadius = fieldRadius;
    }

    public void Interact(RadiationSimulation simulation, ref RadiationParticle particle, float dt)
    {
        if (!isActive) return;

        Vector3 delta = particle.Position - transform.position;
        if (delta.sqrMagnitude > fieldRadius * fieldRadius) return;

        Vector3 b = transform.up * fieldStrength;
        particle.Velocity += Vector3.Cross(particle.Velocity, b) * dt;
    }

    public Vector3 GetLorentzForce(Vector3 velocity, float charge)
    {
        if (!isActive) return Vector3.zero;
        return charge * Vector3.Cross(velocity, transform.up * fieldStrength);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = isActive
            ? new Color(0f, 0.5f, 1f, 0.15f)
            : new Color(0.5f, 0.5f, 0.5f, 0.1f);
        Gizmos.DrawSphere(transform.position, fieldRadius);

        Gizmos.color = isActive ? Color.cyan : Color.gray;
        Gizmos.DrawWireSphere(transform.position, fieldRadius);

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, transform.position + transform.up * fieldRadius * 0.5f);
    }
}
