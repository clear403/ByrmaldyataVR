namespace Simulation.Core
{
    public interface IBarrierSpawner
    {
        void SpawnSolid();
        void SpawnAttenuating();
        void SpawnMirror();
        void SpawnMagnet();
        void DeleteAll();
    }
}
