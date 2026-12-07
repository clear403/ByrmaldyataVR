using System;

namespace Simulation.Core
{
    /// <summary>События изменения конфигурации/паузы/сцены для UI.</summary>
    public static class SimulationEvents
    {
        public static event Action ConfigChanged;
        public static event Action<bool> PauseChanged;
        public static event Action<int> SceneChanged;

        public static void RaiseConfigChanged() => ConfigChanged?.Invoke();
        public static void RaisePauseChanged(bool paused) => PauseChanged?.Invoke(paused);
        public static void RaiseSceneChanged(int index) => SceneChanged?.Invoke(index);
    }
}
