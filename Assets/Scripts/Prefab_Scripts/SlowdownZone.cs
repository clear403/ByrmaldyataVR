using Simulation.Core;
using UnityEngine;

public class SlowdownZone : MonoBehaviour, ISelectable, IRadiationInteractable
{
    [Header("Параметры замедления")]
    [Range(0f, 1f)]
    public float slowFactor = 0.5f;

    public string DisplayName => "Замедлитель";
    public SelectableCategory Category => SelectableCategory.SlowdownZone;

    private void Awake()
    {
        ModelStyler.StyleSlowZone(this);
    }

    private void OnEnable() => RadiationRegistry.Register(this);
    private void OnDisable() => RadiationRegistry.Unregister(this);

    public void OnSelected() { }
    public void OnDeselected() { }

    public SelectableProperties GetProperties()
    {
        return new SelectableProperties
        {
            size = transform.localScale.x,
            density = slowFactor,
            strength = 0f,
            thickness = transform.localScale.z
        };
    }

    public void SetProperties(SelectableProperties props)
    {
        slowFactor = Mathf.Clamp01(props.density);
        transform.localScale = new Vector3(props.size, transform.localScale.y, props.thickness);
    }

    public void Interact(RadiationSimulation simulation, ref RadiationParticle particle, float dt)
    {
        Vector3 local = transform.InverseTransformPoint(particle.Position);
        if (!RadiationMath.BoxContains(local)) return;

        if (particle.SlowedByGas) return;

        particle.Velocity *= slowFactor;
        particle.SlowedByGas = true;
    }

    public bool Contains(Vector3 worldPoint)
    {
        Vector3 local = transform.InverseTransformPoint(worldPoint);
        return RadiationMath.BoxContains(local);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(0f, 1f, 0.5f, 0.15f);
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawCube(Vector3.zero, Vector3.one);

        Gizmos.color = new Color(0f, 1f, 0.5f, 0.6f);
        Gizmos.DrawWireCube(Vector3.zero, Vector3.one);
    }
}
