using Simulation.Core;
using UnityEngine;

public class SolidBarrier : MonoBehaviour, ISelectable, IRadiationInteractable
{
    public string DisplayName => "Глухая преграда";
    public SelectableCategory Category => SelectableCategory.SolidBarrier;

    private void Awake() => RadiationRegistry.Register(this);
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
            thickness = transform.localScale.z
        };
    }

    public void SetProperties(SelectableProperties props)
    {
        transform.localScale = new Vector3(props.size, transform.localScale.y, props.thickness);
    }

    public void Interact(RadiationSimulation simulation, ref RadiationParticle particle, float dt)
    {
        Vector3 local = transform.InverseTransformPoint(particle.Position);
        if (!RadiationMath.BoxContains(local)) return;
        particle.Alive = false;
    }

    public bool OnParticleHit()
    {
        return true;
    }
}
