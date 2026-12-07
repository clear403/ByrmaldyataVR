using System.Collections.Generic;
using Simulation.Core;
using UnityEngine;
using UnityEngine.Rendering;

public class ScenePresetManager : MonoBehaviour, ISceneSwitcher
{
    [Header("Ссылки")]
    public Radiation radiation;
    public DosimeterSpawner dosimeterSpawner;
    public BarrierSpawner barrierSpawner;

    [Header("Префабы объектов сцены")]
    public GameObject mirrorPrefab;
    public GameObject magnetPrefab;
    public GameObject slowZonePrefab;

    [Header("Модели")]
    public GameObject dosimeterModel;
    public GameObject solidWallModel;
    public GameObject attenuatingWallModel;
    public GameObject boxScene2Model;
    public GameObject graphiteRodModel;
    public GameObject moderatorModel;

    [Header("Запуск")]
    public bool autoLoadFirstScene = true;

    private readonly List<GameObject> sceneObjects = new List<GameObject>();
    private int currentScene = -1;

    public int CurrentScene => currentScene;

    private void Awake()
    {
        if (radiation == null) radiation = FindFirstObjectByType<Radiation>();
        if (dosimeterSpawner == null) dosimeterSpawner = FindFirstObjectByType<DosimeterSpawner>();
        if (barrierSpawner == null) barrierSpawner = FindFirstObjectByType<BarrierSpawner>();

        SimulationLocator.Scenes = this;
    }

    private void Start()
    {
        if (autoLoadFirstScene) LoadScene(0);
    }

    private void OnDestroy()
    {
        if (SimulationLocator.Scenes == this)
            SimulationLocator.Scenes = null;
    }

    public void LoadScene(int index)
    {
        if (index < 0 || index > 2) return;

        ClearScene();
        currentScene = index;

        switch (index)
        {
            case 0: LoadScene1(); break;
            case 1: LoadScene2(); break;
            case 2: LoadScene3(); break;
        }

        radiation?.NotifySceneChanged();
        SimulationEvents.RaiseSceneChanged(index);
    }

    private void ClearScene()
    {
        foreach (GameObject go in sceneObjects)
            if (go != null) Destroy(go);
        sceneObjects.Clear();

        dosimeterSpawner?.DeleteAll();
        barrierSpawner?.DeleteAll();
        radiation?.ResetSimulation();
    }

    // Сцена 1 — конус через бетонные блоки разной толщины
    private void LoadScene1()
    {
        SetupRadiation(EmissionMode.Cone, 18f, 8f, 0f, 3, 12f,
            new Vector3(0f, 1f, -4.2f), Quaternion.identity);

        SpawnAttenuatingBarrier(new Vector3(0f, 0.6f, -1.5f), new Vector3(4f, 1.2f, 0.3f), 2.5f, 0.5f);
        SpawnAttenuatingBarrier(new Vector3(0f, 0.6f, 1.0f), new Vector3(4f, 1.2f, 0.6f), 2.5f, 0.5f);
        SpawnAttenuatingBarrier(new Vector3(0f, 0.6f, 3.5f), new Vector3(4f, 1.2f, 1.0f), 2.5f, 0.5f);

        SpawnDosimeterRow("A", -0.5f);
        SpawnDosimeterRow("B", 2.2f);
        SpawnDosimeterRow("C", 4.5f);
    }

    private void SpawnDosimeterRow(string group, float z)
    {
        for (int i = -1; i <= 1; i++)
        {
            SpawnDosimeter(
                new Vector3(i, 0.15f, z),
                0.3f,
                true,
                $"Дозиметр {group}{i + 2}");
        }
    }

    // Сцена 2 — зеркало, коробка, три магнита (активен один)
    private void LoadScene2()
    {
        SetupRadiation(EmissionMode.Beam, 0f, 10f, 0f, 3, 15f,
            new Vector3(0f, 0.5f, -4.2f), Quaternion.identity);

        SpawnMirror(new Vector3(0f, 0.5f, -0.5f), Quaternion.Euler(0f, 45f, 0f));

        // Коробка стоит слева: луч после зеркала идёт в -X.
        SpawnBox(new Vector3(-4f, 1f, -0.5f), Quaternion.Euler(0f, -90f, 0f));

        // Три магнита. Активен только первый, он стоит над лучом.
        // Активный магнит отодвинут от луча, но остаётся на платформе и виден.
        SpawnMagnet(new Vector3(-2f, 0.5f, 3f), true, 0.8f, 1.5f);
        SpawnMagnet(new Vector3(-2f, 0.5f, 1.5f), false, 1.5f, 1.5f);
        SpawnMagnet(new Vector3(2f, 0.5f, 1.5f), false, 1.5f, 1.5f);

        var boxDose = SpawnDosimeter(new Vector3(-4f, 0.5f, -0.5f), 0.6f, true, "Дозиметр в коробке");
        if (boxDose != null)
        {
            var dosimeter = boxDose.GetComponent<Dosimeter>();
            if (dosimeter != null)
            {
                dosimeter.useGlobalSize = false;
                dosimeter.maxDose = 50f;
                dosimeter.criticalDose = 20f;
                dosimeter.dosePerHit = 10f;
                dosimeter.secondaryRate = 30f;
                dosimeter.secondaryDuration = 10f;
                dosimeter.secondarySpeed = 4f;
            }
        }

        SetupScene2Camera();
    }

    private void SetupScene2Camera()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        cam.transform.position = new Vector3(2.5f, 11f, -6.5f);
        cam.transform.LookAt(new Vector3(-2f, 0.8f, -0.5f));
    }

    private void SpawnBox(Vector3 center, Quaternion rotation)
    {
        var root = new GameObject("ClosedBox");
        root.transform.position = center;
        root.transform.rotation = rotation;
        sceneObjects.Add(root);

        if (boxScene2Model != null)
        {
            var model = Instantiate(boxScene2Model, root.transform);
            model.transform.localPosition = Vector3.zero;
            model.transform.localRotation = Quaternion.identity;
            model.transform.localScale = Vector3.one;
        }

        // Верхняя грань модели BoxScene2 удалена (окно), поэтому видно источник.
        var glass = MaterialFactory.CreateTransparent(new Color(0.45f, 0.7f, 1f, 0.18f));
        CreateBoxVisual(root.transform, "TopWindow", new Vector3(0f, 1.005f, 0f),
            new Vector3(1.9f, 0.02f, 1.9f), glass);

        float s = 1f;
        float t = 0.1f;

        // Задняя, левая, правая, крыша, дно.
        SpawnWallLocal(root.transform, new Vector3(0f, 0f, s), new Vector3(s * 2f, s * 2f, t));
        SpawnWallLocal(root.transform, new Vector3(-s, 0f, 0f), new Vector3(t, s * 2f, s * 2f));
        SpawnWallLocal(root.transform, new Vector3(s, 0f, 0f), new Vector3(t, s * 2f, s * 2f));
        SpawnWallLocal(root.transform, new Vector3(0f, s, 0f), new Vector3(s * 2f, t, s * 2f));
        SpawnWallLocal(root.transform, new Vector3(0f, -s, 0f), new Vector3(s * 2f, t, s * 2f));

        // Передняя стенка не ставится: визуально коробка закрыта моделью,
        // а луч должен гарантированно входить внутрь.

        // Визуальное «отверстие»: тёмная панель + рамка.
        var opening = MaterialFactory.CreateStandard(Color.black, 0f, 0.1f);
        var frame = MaterialFactory.FrameMaterial();
        CreateBoxVisual(root.transform, "Opening", new Vector3(0f, -0.5f, -1.005f),
            new Vector3(0.6f, 0.6f, 0.02f), opening);
        CreateBoxVisual(root.transform, "OpeningFrameTop", new Vector3(0f, -0.2f, -1.02f),
            new Vector3(0.7f, 0.05f, 0.04f), frame);
        CreateBoxVisual(root.transform, "OpeningFrameBottom", new Vector3(0f, -0.8f, -1.02f),
            new Vector3(0.7f, 0.05f, 0.04f), frame);
        CreateBoxVisual(root.transform, "OpeningFrameLeft", new Vector3(-0.325f, -0.5f, -1.02f),
            new Vector3(0.05f, 0.6f, 0.04f), frame);
        CreateBoxVisual(root.transform, "OpeningFrameRight", new Vector3(0.325f, -0.5f, -1.02f),
            new Vector3(0.05f, 0.6f, 0.04f), frame);
    }

    private void SpawnWallLocal(Transform parent, Vector3 localPos, Vector3 scale)
    {
        var wall = new GameObject("InvisibleWall");
        wall.transform.SetParent(parent, false);
        wall.transform.localPosition = localPos;
        wall.transform.localRotation = Quaternion.identity;
        wall.transform.localScale = scale;
        wall.AddComponent<BoxCollider>();
        wall.AddComponent<SolidBarrier>();
    }

    // Сцена 3 — графитовый стержень + замедлитель
    private void LoadScene3()
    {
        SetupRadiation(EmissionMode.Beam, 0f, 6f, 0f, 4, 12f,
            new Vector3(0f, 0.5f, -4.2f), Quaternion.identity);

        if (slowZonePrefab != null)
        {
            var slow = Instantiate(slowZonePrefab, new Vector3(0f, 1f, -1.5f), Quaternion.identity);
            slow.transform.localScale = new Vector3(2f, 2f, 2f);

            var zone = slow.GetComponent<SlowdownZone>() ?? slow.AddComponent<SlowdownZone>();
            zone.slowFactor = 0.3f;

            if (moderatorModel != null)
            {
                var model = Instantiate(moderatorModel, slow.transform);
                model.transform.localPosition = Vector3.zero;
                model.transform.localRotation = Quaternion.identity;
                model.transform.localScale = Vector3.one;
            }

            if (slow.GetComponent<BarrierDragger>() == null)
                slow.AddComponent<BarrierDragger>();

            sceneObjects.Add(slow);
        }

        var rod = SpawnDosimeter(new Vector3(0f, 0.5f, 1.5f), 1f, true, "Графитовый стержень",
            graphiteRodModel);

        if (rod != null)
        {
            var dosimeter = rod.GetComponent<Dosimeter>();
            if (dosimeter != null)
            {
                dosimeter.useGlobalSize = false;
                dosimeter.maxDose = 50f;
                dosimeter.criticalDose = 20f;
                dosimeter.dosePerHit = 10f;
                dosimeter.secondaryRate = 30f;
                dosimeter.secondaryDuration = 10f;
                dosimeter.secondarySpeed = 4f;
                dosimeter.colorMin = new Color(0.14f, 0.14f, 0.17f, 1f);
                dosimeter.colorMid = new Color(1f, 0.5f, 0.08f, 1f);
                dosimeter.colorMax = new Color(1f, 0.08f, 0.03f, 1f);
            }

            if (rod.transform.childCount > 0)
                rod.transform.GetChild(0).localScale = new Vector3(3f, 1.5f, 3f);
        }

        SpawnDosimeter(new Vector3(-1.5f, 0.15f, 1.5f), 0.3f, true, "Дозиметр 1");
        SpawnDosimeter(new Vector3(1.5f, 0.15f, 1.5f), 0.3f, true, "Дозиметр 2");
        SpawnDosimeter(new Vector3(0f, 0.15f, 3.5f), 0.3f, true, "Дозиметр 3");
        SpawnDosimeter(new Vector3(-1.5f, 0.15f, 3.5f), 0.3f, true, "Дозиметр 4");
        SpawnDosimeter(new Vector3(1.5f, 0.15f, 3.5f), 0.3f, true, "Дозиметр 5");
    }

    // Вспомогательные методы

    private void SetupRadiation(EmissionMode mode, float coneAngle, float speed,
        float acceleration, int perFrame, float maxDistance, Vector3 position, Quaternion rotation)
    {
        if (radiation == null) return;

        radiation.transform.position = position;
        radiation.transform.rotation = rotation;
        radiation.Mode = mode;
        radiation.ConeAngle = coneAngle;
        radiation.InitialSpeed = speed;
        radiation.Acceleration = acceleration;
        radiation.CubesPerFrame = perFrame;
        radiation.MaxDistance = maxDistance;
        radiation.SimulationSpeed = 1f;
    }

    private GameObject SpawnDosimeter(Vector3 pos, float scale, bool canBecomeSource,
        string displayName, GameObject modelOverride = null)
    {
        if (dosimeterSpawner == null) return null;
        return dosimeterSpawner.SpawnAt(pos, scale, modelOverride, canBecomeSource, displayName);
    }

    private void SpawnAttenuatingBarrier(Vector3 pos, Vector3 scale, float density, float attenuationCoeff)
    {
        var go = new GameObject("AttenuatingBarrier");
        go.transform.position = pos;
        go.transform.localScale = scale;

        go.AddComponent<BoxCollider>();

        if (attenuatingWallModel != null)
        {
            var model = Instantiate(attenuatingWallModel);
            Vector3 size = ModelStyler.MeasureWorld(model);
            model.transform.SetParent(go.transform, false);
            model.transform.localPosition = Vector3.zero;
            model.transform.localRotation = Quaternion.identity;
            model.transform.localScale = new Vector3(
                1f / Mathf.Max(0.0001f, size.x),
                1f / Mathf.Max(0.0001f, size.y),
                1f / Mathf.Max(0.0001f, size.z));
        }
        else
        {
            var fallback = new GameObject("BarrierModel");
            fallback.transform.SetParent(go.transform, false);
            var filter = fallback.AddComponent<MeshFilter>();
            filter.sharedMesh = MeshFactory.CreateBox(Vector3.one);
            var renderer = fallback.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = MaterialFactory.CreateStandard(new Color(0.2f, 0.3f, 0.4f), 0.2f, 0.35f);
        }

        var barrier = go.AddComponent<AttenuatingBarrier>();
        barrier.density = density;
        barrier.attenuationCoeff = attenuationCoeff;

        go.AddComponent<BarrierDragger>();
        sceneObjects.Add(go);
    }

    private void SpawnMirror(Vector3 pos, Quaternion rotation)
    {
        if (mirrorPrefab == null) return;

        var mirror = Instantiate(mirrorPrefab, pos, rotation);
        EnsureComponents(mirror, typeof(MirrorObject), typeof(SelectableObject), typeof(BarrierDragger));
        sceneObjects.Add(mirror);
    }

    private void SpawnMagnet(Vector3 pos, bool active, float strength, float radius)
    {
        GameObject go;
        if (magnetPrefab != null)
        {
            go = Instantiate(magnetPrefab, pos, Quaternion.identity);
        }
        else
        {
            go = new GameObject("Magnet");
            go.transform.position = pos;
            go.AddComponent<MagnetObject>();
        }

        var magnet = go.GetComponent<MagnetObject>() ?? go.AddComponent<MagnetObject>();
        magnet.isActive = active;
        magnet.fieldStrength = strength;
        magnet.fieldRadius = radius;
        magnet.RefreshVisual();

        EnsureComponents(go, typeof(SelectableObject), typeof(BarrierDragger));
        sceneObjects.Add(go);
    }

    private void CreateBoxVisual(Transform parent, string name, Vector3 localPos,
        Vector3 size, Material material)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localRotation = Quaternion.identity;
        go.transform.localScale = Vector3.one;

        var filter = go.AddComponent<MeshFilter>();
        filter.sharedMesh = MeshFactory.CreateBox(size);
        var renderer = go.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
    }

    private void EnsureComponents(GameObject go, params System.Type[] types)
    {
        foreach (System.Type type in types)
            if (go.GetComponent(type) == null)
                go.AddComponent(type);
    }
}
