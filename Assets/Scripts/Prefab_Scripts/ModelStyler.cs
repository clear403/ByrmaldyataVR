using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Собирает визуальные модели функциональных объектов из процедурных мешей.
/// Кубы-плейсхолдеры скрываются, вместо них — рамка зеркала, кольцевой магнит,
/// прозрачная камера замедлителя.
/// </summary>
public static class ModelStyler
{
    public static void StyleMirror(MirrorObject mirror)
    {
        DisableOriginalRenderers(mirror.gameObject);

        Material frame = MaterialFactory.FrameMaterial();
        Material surface = MaterialFactory.MirrorMaterial();
        Transform root = mirror.transform;

        CreateBox(root, "FrameTop", new Vector3(1.12f, 0.06f, 0.06f), new Vector3(0f, 0.53f, 0f), frame);
        CreateBox(root, "FrameBottom", new Vector3(1.12f, 0.06f, 0.06f), new Vector3(0f, -0.53f, 0f), frame);
        CreateBox(root, "FrameLeft", new Vector3(0.06f, 1.12f, 0.06f), new Vector3(-0.53f, 0f, 0f), frame);
        CreateBox(root, "FrameRight", new Vector3(0.06f, 1.12f, 0.06f), new Vector3(0.53f, 0f, 0f), frame);
        CreateBox(root, "MirrorSurface", new Vector3(1f, 1f, 0.02f), new Vector3(0f, 0f, -0.035f), surface);
    }

    public static void StyleMagnet(MagnetObject magnet)
    {
        DisableOriginalRenderers(magnet.gameObject);

        var ringGo = new GameObject("MagnetRing");
        ringGo.transform.SetParent(magnet.transform, false);
        var ringFilter = ringGo.AddComponent<MeshFilter>();
        ringFilter.sharedMesh = MeshFactory.CreateTorus(0.4f, 0.09f, 64, 12);
        var ringRenderer = ringGo.AddComponent<MeshRenderer>();
        ringRenderer.shadowCastingMode = ShadowCastingMode.On;

        Material north = MaterialFactory.MagnetNorthMaterial();
        Material south = MaterialFactory.MagnetSouthMaterial();
        Material inactive = MaterialFactory.MagnetInactiveMaterial();

        magnet.ringRenderer = ringRenderer;
        magnet.activeRingMaterials = new[] { north, south };
        magnet.inactiveRingMaterials = new[] { inactive, inactive };
        ringRenderer.sharedMaterials = magnet.activeRingMaterials;

        magnet.fieldVisual = null;
        magnet.fieldMaterial = null;

        magnet.RefreshVisual();
    }

    public static void StyleSlowZone(SlowdownZone zone)
    {
        DisableOriginalRenderers(zone.gameObject);

        var chamber = new GameObject("GasChamber");
        chamber.transform.SetParent(zone.transform, false);
        var filter = chamber.AddComponent<MeshFilter>();
        filter.sharedMesh = MeshFactory.CreateBox(Vector3.one);
        var renderer = chamber.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = MaterialFactory.GasMaterial();
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;

        var edgesGo = new GameObject("GasEdges");
        edgesGo.transform.SetParent(zone.transform, false);
        var line = edgesGo.AddComponent<LineRenderer>();
        line.useWorldSpace = false;
        line.loop = false;
        line.widthMultiplier = 0.008f;
        line.positionCount = 24;
        line.material = MaterialFactory.GasEdgeMaterial();
        line.startColor = new Color(0.35f, 1f, 0.95f, 0.85f);
        line.endColor = new Color(0.2f, 0.8f, 0.9f, 0.4f);
        line.shadowCastingMode = ShadowCastingMode.Off;
        line.receiveShadows = false;

        Vector3[] c =
        {
            new Vector3(-0.5f,-0.5f,-0.5f), new Vector3( 0.5f,-0.5f,-0.5f),
            new Vector3( 0.5f, 0.5f,-0.5f), new Vector3(-0.5f, 0.5f,-0.5f),
            new Vector3(-0.5f,-0.5f, 0.5f), new Vector3( 0.5f,-0.5f, 0.5f),
            new Vector3( 0.5f, 0.5f, 0.5f), new Vector3(-0.5f, 0.5f, 0.5f)
        };
        int[][] edges =
        {
            new[]{0,1}, new[]{1,2}, new[]{2,3}, new[]{3,0},
            new[]{4,5}, new[]{5,6}, new[]{6,7}, new[]{7,4},
            new[]{0,4}, new[]{1,5}, new[]{2,6}, new[]{3,7}
        };

        for (int i = 0; i < edges.Length; i++)
        {
            line.SetPosition(i * 2, c[edges[i][0]]);
            line.SetPosition(i * 2 + 1, c[edges[i][1]]);
        }
    }

    public static Vector3 MeasureWorld(GameObject instance)
    {
        Renderer[] renderers = instance.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0) return Vector3.one;

        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            bounds.Encapsulate(renderers[i].bounds);

        return new Vector3(
            Mathf.Max(0.001f, bounds.size.x),
            Mathf.Max(0.001f, bounds.size.y),
            Mathf.Max(0.001f, bounds.size.z));
    }

    public static void DisableOriginalRenderers(GameObject root)
    {
        foreach (MeshRenderer renderer in root.GetComponentsInChildren<MeshRenderer>(true))
            renderer.enabled = false;
    }

    private static void CreateBox(Transform parent, string name, Vector3 size, Vector3 localPosition, Material material)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPosition;
        go.transform.localRotation = Quaternion.identity;
        go.transform.localScale = Vector3.one;

        var filter = go.AddComponent<MeshFilter>();
        filter.sharedMesh = MeshFactory.CreateBox(size);

        var renderer = go.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = ShadowCastingMode.On;
    }
}
