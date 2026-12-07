using Simulation.Core;
using UnityEngine;

public class AttenuatingBarrier : MonoBehaviour, ISelectable, IRadiationInteractable
{
    [Header("Параметры затухания")]
    public float density = 2.5f;
    public float attenuationCoeff = 0.1f;

    public string DisplayName => "Настраиваемая преграда";
    public SelectableCategory Category => SelectableCategory.AttenuatingBarrier;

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
            density = density,
            strength = attenuationCoeff,
            thickness = transform.localScale.z
        };
    }

    public void SetProperties(SelectableProperties props)
    {
        density = props.density;
        attenuationCoeff = props.strength;
        transform.localScale = new Vector3(
            props.size,
            transform.localScale.y,
            props.thickness);
    }

    /// <summary>
    /// Beer–Lambert на пройденный за шаг участок: I = I0 * exp(-mu * rho * d).
    /// Считается по фактической длине отрезка внутри бокса, а не за кадр.
    /// </summary>
    public void Interact(RadiationSimulation simulation, ref RadiationParticle particle, float dt)
    {
        Matrix4x4 worldToLocal = transform.worldToLocalMatrix;
        Vector3 a = worldToLocal.MultiplyPoint3x4(particle.PrevPosition);
        Vector3 b = worldToLocal.MultiplyPoint3x4(particle.Position);

        if (!RadiationMath.SegmentInsideUnitBox(a, b, out float t0, out float t1))
            return;

        float fraction = t1 - t0;
        if (fraction <= 0.0001f) return;

        float worldLength = (particle.Position - particle.PrevPosition).magnitude * fraction;
        float transmission = Mathf.Exp(-attenuationCoeff * density * worldLength);

        particle.Energy *= transmission;
        if (particle.Energy < 0.02f)
        {
            particle.Alive = false;
            return;
        }

        particle.Velocity *= Mathf.Sqrt(transmission);
    }

    public float GetTransmission(float thickness)
    {
        return Mathf.Exp(-attenuationCoeff * density * thickness);
    }
}
