namespace Simulation.Core
{
    public interface ISceneSwitcher
    {
        int CurrentScene { get; }
        void LoadScene(int index);
    }
}
