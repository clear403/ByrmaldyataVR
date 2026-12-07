namespace Simulation.Core
{
    /// <summary>Интерфейс управления симуляцией — единственное, что видит UI.</summary>
    public interface ISimulationControl
    {
        EmissionMode Mode { get; set; }
        int CubesPerFrame { get; set; }
        float ConeAngle { get; set; }
        float InitialSpeed { get; set; }
        float Acceleration { get; set; }
        float MaxDistance { get; set; }
        bool IsPaused { get; }
        float SimulationSpeed { get; set; }
        int ActiveParticleCount { get; }
        void TogglePause();
        void ResetSimulation();
    }
}
