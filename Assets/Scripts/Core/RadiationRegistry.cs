using System.Collections.Generic;

namespace Simulation.Core
{
public static class RadiationRegistry
    {
        private static readonly List<IRadiationInteractable> objects = new List<IRadiationInteractable>();

        public static IReadOnlyList<IRadiationInteractable> Objects => objects;
        public static int Count => objects.Count;

        public static void Register(IRadiationInteractable obj)
        {
            if (obj == null || objects.Contains(obj)) return;
            objects.Add(obj);
        }

        public static void Unregister(IRadiationInteractable obj)
        {
            if (obj == null) return;
            objects.Remove(obj);
        }

        public static void Clear()
        {
            objects.Clear();
        }
    }
}
