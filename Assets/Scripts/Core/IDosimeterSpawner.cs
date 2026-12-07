namespace Simulation.Core
{
    public interface IDosimeterSpawner
    {
        int Count { get; }
        float SphereSize { get; set; }
        float MaxDose { get; set; }
        float CriticalDose { get; set; }
        float ColorLerpSpeed { get; set; }
        void SpawnOne();
        void SpawnGrid(int count, float spacing, float size);
        void ApplyGlobalSettings();
        void ResetAllDoses();
        void DeleteAll();
    }
}
