namespace Simulation.Core
{
public interface IRadiationInteractable
    {
        void Interact(RadiationSimulation simulation, ref RadiationParticle particle, float dt);
    }
}
