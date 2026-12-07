namespace Simulation.Core
{
    public enum SelectableCategory
    {
        Generic = 0,
        Dosimeter = 1,
        SolidBarrier = 2,
        AttenuatingBarrier = 3,
        Mirror = 4,
        Magnet = 5,
        SlowdownZone = 6
    }

    /// <summary>Выделяемый объект. Не зависит от физики и от UI.</summary>
    public interface ISelectable
    {
        string DisplayName { get; }
        SelectableCategory Category { get; }
        void OnSelected();
        void OnDeselected();
        SelectableProperties GetProperties();
        void SetProperties(SelectableProperties props);
    }

    [System.Serializable]
    public class SelectableProperties
    {
        public float size = 1f;
        public float density = 1f;
        public float strength = 1f;
        public float thickness = 1f;
        public float rotationY = 0f;
    }
}
