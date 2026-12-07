using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Единая палитра материалов для всех функциональных объектов.</summary>
public static class MaterialFactory
{
    public static Material CreateStandard(Color color, float metallic, float smoothness, Color? emission = null)
    {
        var mat = new Material(Shader.Find("Standard"))
        {
            color = color
        };
        mat.SetFloat("_Metallic", metallic);
        mat.SetFloat("_Glossiness", smoothness);
        mat.enableInstancing = true;

        if (emission.HasValue)
        {
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", emission.Value);
        }

        return mat;
    }

    public static Material CreateTransparent(Color color)
    {
        Shader shader = Resources.Load<Shader>("TVRTransparent");
        if (shader == null) shader = Shader.Find("TVR/Transparent");
        if (shader == null) shader = Shader.Find("Standard");

        var mat = new Material(shader);
        if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
        else mat.color = color;
        mat.renderQueue = (int)RenderQueue.Transparent;
        mat.enableInstancing = true;
        return mat;
    }

    public static Material CreateUnlit(Color color)
    {
        Shader shader = Resources.Load<Shader>("TVRTransparent");
        if (shader == null) shader = Shader.Find("TVR/Transparent");
        if (shader == null) shader = Shader.Find("Unlit/Color");

        var mat = new Material(shader);
        if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
        else mat.color = color;
        mat.renderQueue = (int)RenderQueue.Transparent;
        return mat;
    }

    public static Material MirrorMaterial() =>
        CreateStandard(new Color(0.78f, 0.88f, 1f), 1f, 0.95f, new Color(0.05f, 0.12f, 0.2f));

    public static Material FrameMaterial() =>
        CreateStandard(new Color(0.08f, 0.1f, 0.13f), 0.85f, 0.6f);

    public static Material MagnetNorthMaterial() =>
        CreateStandard(new Color(0.85f, 0.1f, 0.12f), 0.7f, 0.55f, new Color(0.25f, 0.01f, 0.01f));

    public static Material MagnetSouthMaterial() =>
        CreateStandard(new Color(0.08f, 0.22f, 0.9f), 0.7f, 0.55f, new Color(0.01f, 0.04f, 0.25f));

    public static Material MagnetInactiveMaterial() =>
        CreateStandard(new Color(0.25f, 0.27f, 0.3f), 0.4f, 0.25f);

    public static Material GasMaterial() =>
        CreateTransparent(new Color(0.2f, 0.9f, 0.85f, 0.24f));

    public static Material GasEdgeMaterial() =>
        CreateUnlit(new Color(0.3f, 1f, 0.95f, 0.9f));
}
