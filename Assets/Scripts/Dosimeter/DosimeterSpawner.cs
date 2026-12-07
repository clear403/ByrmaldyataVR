using System.Collections.Generic;
using Simulation.Core;
using UnityEngine;

public class DosimeterSpawner : MonoBehaviour, IDosimeterSpawner
{
    [Header("Платформа")]
    public Vector3 platformCenter = new Vector3(0f, 0.5f, 0f);
    public Vector3 platformSize = new Vector3(10f, 0.5f, 10f);

    [Header("Модель дозиметра")]
    public GameObject dosimeterModel;

    [Header("Глобальные настройки")]
    [SerializeField] private float sphereSize = 0.3f;
    [SerializeField] private float maxDose = 100f;
    [SerializeField] private float criticalDose = 80f;
    [SerializeField] private float colorLerpSpeed = 3f;
    [SerializeField] private float dosePerHit = 15f;

    public float SphereSize { get => sphereSize; set => sphereSize = Mathf.Max(0.05f, value); }
    public float MaxDose { get => maxDose; set => maxDose = Mathf.Max(1f, value); }
    public float CriticalDose { get => criticalDose; set => criticalDose = Mathf.Max(1f, value); }
    public float ColorLerpSpeed { get => colorLerpSpeed; set => colorLerpSpeed = Mathf.Max(0.01f, value); }
    public int Count => dosimeters.Count;
    public IReadOnlyList<Dosimeter> Dosimeters => dosimeters;

    private readonly List<Dosimeter> dosimeters = new List<Dosimeter>();

    private void Awake()
    {
        SimulationLocator.Dosimeters = this;
    }

    private void OnDestroy()
    {
        if (SimulationLocator.Dosimeters == this)
            SimulationLocator.Dosimeters = null;
    }

    public void SpawnOne()
    {
        Vector3 pos = new Vector3(platformCenter.x, sphereSize * 0.5f, platformCenter.z);
        SpawnAt(pos, sphereSize, dosimeterModel, true, $"Дозиметр {dosimeters.Count}");
    }

    public void SpawnGrid(int count, float spacing, float size)
    {
        DeleteAll();

        count = Mathf.Clamp(count, 1, 25);
        size = Mathf.Max(0.05f, size);
        spacing = Mathf.Max(spacing, size * 1.25f);

        int columns = Mathf.CeilToInt(Mathf.Sqrt(count));
        int rows = Mathf.CeilToInt(count / (float)columns);

        float maxHalfX = platformSize.x * 0.5f - size * 0.5f;
        float maxHalfZ = platformSize.z * 0.5f - size * 0.5f;
        float halfX = (columns - 1) * spacing * 0.5f;
        float halfZ = (rows - 1) * spacing * 0.5f;

        if (halfX > maxHalfX && columns > 1)
            spacing = Mathf.Min(spacing, maxHalfX * 2f / (columns - 1));
        if (halfZ > maxHalfZ && rows > 1)
            spacing = Mathf.Min(spacing, maxHalfZ * 2f / (rows - 1));

        float startX = platformCenter.x - (columns - 1) * spacing * 0.5f;
        float startZ = platformCenter.z - (rows - 1) * spacing * 0.5f;

        for (int i = 0; i < count; i++)
        {
            int row = i / columns;
            int column = i % columns;
            Vector3 position = new Vector3(
                startX + column * spacing,
                size * 0.5f,
                startZ + row * spacing);

            SpawnAt(position, size, dosimeterModel, true, $"Дозиметр {i}");
        }
    }

    public GameObject SpawnAt(Vector3 position, float scale, GameObject modelOverride, bool canBecomeSource, string displayName)
    {
        var go = new GameObject(displayName);
        go.transform.position = position;
        go.transform.localScale = Vector3.one * scale;

        var collider = go.AddComponent<SphereCollider>();
        collider.radius = 0.5f;

        CreateModel(go.transform, modelOverride != null ? modelOverride : dosimeterModel);

        var dosimeter = go.AddComponent<Dosimeter>();
        dosimeter.maxDose = maxDose;
        dosimeter.criticalDose = criticalDose;
        dosimeter.colorLerpSpeed = colorLerpSpeed;
        dosimeter.dosePerHit = dosePerHit;
        dosimeter.canBecomeSource = canBecomeSource;

        var dragger = go.AddComponent<DosimeterDragger>();
        dragger.spawner = this;

        var selectable = go.AddComponent<SelectableObject>();
        selectable.displayName = displayName;
        selectable.category = SelectableCategory.Dosimeter;
        selectable.size = scale;

        dosimeters.Add(dosimeter);
        return go;
    }

    private void CreateModel(Transform parent, GameObject modelPrefab)
    {
        if (modelPrefab != null)
        {
            var model = Instantiate(modelPrefab);
            Vector3 size = ModelStyler.MeasureWorld(model);
            float max = Mathf.Max(size.x, Mathf.Max(size.y, size.z));

            model.transform.SetParent(parent, false);
            model.transform.localPosition = Vector3.zero;
            model.transform.localRotation = Quaternion.identity;
            model.transform.localScale = Vector3.one * (1f / Mathf.Max(0.0001f, max));
            return;
        }

        var fallback = new GameObject("DosimeterModel");
        fallback.transform.SetParent(parent, false);
        var filter = fallback.AddComponent<MeshFilter>();
        filter.sharedMesh = MeshFactory.CreateSphere(1f, 20, 14);
        var renderer = fallback.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = MaterialFactory.CreateStandard(new Color(0.75f, 0.9f, 1f), 0.1f, 0.9f);
    }

    public void ApplyGlobalSettings()
    {
        foreach (Dosimeter dosimeter in dosimeters)
        {
            if (dosimeter == null) continue;

            dosimeter.maxDose = maxDose;
            dosimeter.criticalDose = criticalDose;
            dosimeter.colorLerpSpeed = colorLerpSpeed;

            if (!dosimeter.useGlobalSize) continue;

            dosimeter.transform.localScale = Vector3.one * sphereSize;
            Vector3 p = dosimeter.transform.position;
            p.y = sphereSize * 0.5f;
            dosimeter.transform.position = p;
        }
    }

    public void ResetAllDoses()
    {
        foreach (Dosimeter dosimeter in dosimeters)
            if (dosimeter != null) dosimeter.ResetDose();
    }

    public void DeleteAll()
    {
        foreach (Dosimeter dosimeter in dosimeters)
            if (dosimeter != null) Destroy(dosimeter.gameObject);

        dosimeters.Clear();
    }

    public void Unregister(Dosimeter dosimeter)
    {
        dosimeters.Remove(dosimeter);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(platformCenter, platformSize);
    }
}
