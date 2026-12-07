using Simulation.Core;
using UnityEngine;

public class SelectableObject : MonoBehaviour, ISelectable
{
    [Header("Имя в UI")]
    public string displayName = "Объект";

    public SelectableCategory category = SelectableCategory.Generic;

    [Header("Свойства")]
    public float size = 1f;
    public float density = 1f;
    public float strength = 1f;
    public float thickness = 1f;
    public float rotationY = 0f;

    public string DisplayName => displayName;
    public SelectableCategory Category => category;

    public virtual void OnSelected() { }
    public virtual void OnDeselected() { }

    public SelectableProperties GetProperties()
    {
        return new SelectableProperties
        {
            size = size,
            density = density,
            strength = strength,
            thickness = thickness,
            rotationY = rotationY
        };
    }

    public void SetProperties(SelectableProperties props)
    {
        size = props.size;
        density = props.density;
        strength = props.strength;
        thickness = props.thickness;
        rotationY = props.rotationY;

        transform.localScale = Vector3.one * size;
        transform.rotation = Quaternion.Euler(0f, rotationY, 0f);

        OnPropertiesChanged(props);
    }

    protected virtual void OnPropertiesChanged(SelectableProperties props) { }
}
