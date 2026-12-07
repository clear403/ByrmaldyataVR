using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Рендерит модели в PNG для артбука: Final Render и Wireframe.
/// Запуск:
/// Unity.exe -batchmode -projectPath ... -executeMethod ModelRender.RenderAll
/// </summary>
public static class ModelRender
{
    private static readonly string[] Models =
    {
        "Assets/Models/Emitter.obj",
        "Assets/Models/Dosimeter.obj",
        "Assets/Models/BarrierSolid.obj",
        "Assets/Models/BarrierAdjustable.obj",
        "Assets/Models/BoxScene2.obj",
        "Assets/Models/GraphiteRod.obj",
        "Assets/Models/Moderator.obj"
    };

    private const string OutputDir = "Docs/ModelRenders";
    private const int Resolution = 800;

    public static void RenderAll()
    {
        Directory.CreateDirectory(OutputDir);

        foreach (string path in Models)
            RenderModel(path);

        RenderProcedural("Mirror", CreateMirror);
        RenderProcedural("Magnet", CreateMagnet);
        RenderProcedural("SlowZone", CreateSlowZone);
        RenderProcedural("Particle", CreateParticle);

        AssetDatabase.Refresh();
        Debug.Log("MODEL_RENDER_DONE");
        EditorApplication.Exit(0);
    }

    private static void RenderModel(string assetPath)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
        if (prefab == null)
        {
            Debug.LogError($"MODEL_RENDER_MISSING {assetPath}");
            return;
        }

        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var model = Object.Instantiate(prefab);
        model.name = Path.GetFileNameWithoutExtension(assetPath);
        RenderObject(model, model.name);
    }

    private static void RenderProcedural(string name, System.Func<GameObject> create)
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        GameObject model = create();
        model.name = name;
        RenderObject(model, name);
    }

    private static GameObject CreateMirror()
    {
        var go = new GameObject("Mirror");
        var mirror = go.AddComponent<MirrorObject>();
        ModelStyler.StyleMirror(mirror);
        return go;
    }

    private static GameObject CreateMagnet()
    {
        var go = new GameObject("Magnet");
        var magnet = go.AddComponent<MagnetObject>();
        magnet.fieldRadius = 0.8f;
        ModelStyler.StyleMagnet(magnet);
        return go;
    }

    private static GameObject CreateSlowZone()
    {
        var go = new GameObject("SlowZone");
        var zone = go.AddComponent<SlowdownZone>();
        ModelStyler.StyleSlowZone(zone);
        return go;
    }

    private static GameObject CreateParticle()
    {
        var go = new GameObject("Particle");
        var filter = go.AddComponent<MeshFilter>();
        filter.sharedMesh = MeshFactory.CreateSphere(1f, 20, 14);
        var renderer = go.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = Resources.Load<Material>("RadiationParticle");
        return go;
    }

    private static void RenderObject(GameObject model, string name)
    {
        Renderer[] renderers = model.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0)
        {
            Debug.LogError($"MODEL_RENDER_NO_RENDERER {name}");
            return;
        }

        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            bounds.Encapsulate(renderers[i].bounds);

        float size = Mathf.Max(bounds.size.x, Mathf.Max(bounds.size.y, bounds.size.z));

        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.position = new Vector3(bounds.center.x, bounds.min.y - 0.001f, bounds.center.z);
        ground.transform.localScale = Vector3.one * Mathf.Max(2f, size * 3f);
        var groundMaterial = new Material(Shader.Find("Standard"))
        {
            color = new Color(0.06f, 0.08f, 0.12f)
        };
        ground.GetComponent<MeshRenderer>().sharedMaterial = groundMaterial;

        var cameraGo = new GameObject("RenderCamera");
        var camera = cameraGo.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.04f, 0.06f, 0.1f);
        camera.fieldOfView = 30f;
        camera.nearClipPlane = 0.01f;
        camera.farClipPlane = 100f;
        camera.transform.position = bounds.center + new Vector3(size * 1.1f, size * 0.65f, -size * 1.7f);
        camera.transform.LookAt(bounds.center);

        var keyGo = new GameObject("KeyLight");
        var key = keyGo.AddComponent<Light>();
        key.type = LightType.Directional;
        key.intensity = 1.15f;
        key.color = new Color(1f, 0.96f, 0.9f);
        key.transform.rotation = Quaternion.Euler(35f, -35f, 0f);

        var fillGo = new GameObject("FillLight");
        var fill = fillGo.AddComponent<Light>();
        fill.type = LightType.Directional;
        fill.intensity = 0.45f;
        fill.color = new Color(0.55f, 0.7f, 1f);
        fill.transform.rotation = Quaternion.Euler(15f, 145f, 0f);

        RenderToFile(camera, name);

        var groundRenderer = ground.GetComponent<MeshRenderer>();
        groundRenderer.enabled = false;
        GL.wireframe = true;
        RenderToFile(camera, name + "_wireframe");
        GL.wireframe = false;
        groundRenderer.enabled = true;

        Debug.Log($"MODEL_RENDER_SAVED {name}");
    }

    private static void RenderToFile(Camera camera, string name)
    {
        var renderTexture = new RenderTexture(Resolution, Resolution, 24, RenderTextureFormat.ARGB32);
        camera.targetTexture = renderTexture;
        RenderTexture.active = renderTexture;
        camera.Render();

        var texture = new Texture2D(Resolution, Resolution, TextureFormat.RGBA32, false);
        texture.ReadPixels(new Rect(0, 0, Resolution, Resolution), 0, 0);
        texture.Apply();

        string outPath = Path.Combine(OutputDir, name + ".png");
        File.WriteAllBytes(outPath, texture.EncodeToPNG());

        RenderTexture.active = null;
        camera.targetTexture = null;
        Object.DestroyImmediate(renderTexture);
        Object.DestroyImmediate(texture);
    }
}
