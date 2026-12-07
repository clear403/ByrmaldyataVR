using System;

namespace Simulation.Core
{
    /// <summary>События выделения: UI подписывается, не зная о SelectionManager.</summary>
    public static class SelectionEvents
    {
        public static event Action<ISelectable> OnSelectionChanged;

        public static void Raise(ISelectable selectable)
        {
            OnSelectionChanged?.Invoke(selectable);
        }
    }
}
