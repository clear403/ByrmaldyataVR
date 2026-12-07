namespace Simulation.Core
{
    public interface ISimulationStats
    {
        int ActiveParticleCount { get; }
        int ObjectCount { get; }
    }
}
