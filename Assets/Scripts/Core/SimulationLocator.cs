namespace Simulation.Core
{
    /// <summary>
    /// Точка сборки: runtime-компоненты регистрируют себя, UI читает только
    /// интерфейсы. Благодаря этому UI-сборка не ссылается на Assembly-CSharp.
    /// </summary>
    public static class SimulationLocator
    {
        public static ISimulationControl Control;
        public static ISimulationStats Stats;
        public static ISceneSwitcher Scenes;
        public static IDosimeterSpawner Dosimeters;
        public static IBarrierSpawner Barriers;
    }
}
