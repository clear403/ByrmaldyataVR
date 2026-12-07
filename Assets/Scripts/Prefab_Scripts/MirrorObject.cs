using Simulation.Core;
using UnityEngine;

public class MirrorObject : MonoBehaviour, ISelectable, IRadiationInteractable
{
    public string DisplayName => "Зеркало";
    public SelectableCategory Category => SelectableCategory.Mirror;

    private float currentRotationY;

    private void Awake()
    {
        currentRotationY = transform.eulerAngles.y;
        ModelStyler.StyleMirror(this);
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
            density = 0f,
            strength = 0f,
            thickness = transform.localScale.z,
            rotationY = currentRotationY
        };
    }

    public void SetProperties(SelectableProperties props)
    {
        transform.localScale = new Vector3(props.size, transform.localScale.y, props.thickness);
        currentRotationY = props.rotationY;
        transform.rotation = Quaternion.Euler(0f, currentRotationY, 0f);
    }

    public void Interact(RadiationSimulation simulation, ref RadiationParticle particle, float dt)
    {
        Vector3 local = transform.InverseTransformPoint(particle.Position);
        if (!RadiationMath.BoxContains(local)) return;

        // Отражаем только если частица летит к плоскости, а не уже от неё.
        Vector3 normal = transform.forward;
        float side = Vector3.Dot(particle.Position - transform.position, normal);
        float toward = Vector3.Dot(particle.Velocity, normal);
        if (Mathf.Abs(side) < 0.0001f)
            side = toward > 0f ? -1f : 1f;
        if (toward * Mathf.Sign(side) >= 0f) return;

        simulation.Reflect(ref particle, normal);
        particle.Position += transform.forward.normalized * 0.02f;
        particle.PrevPosition = particle.Position;
    }
}
