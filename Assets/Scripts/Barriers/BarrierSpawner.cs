using System.Collections.Generic;
using Simulation.Core;
using UnityEngine;

public class BarrierSpawner : MonoBehaviour, IBarrierSpawner
{
    [Header("Платформа")]
    public Vector3 platformCenter = new Vector3(0f, 0.5f, 0f);
    public Vector3 platformSize = new Vector3(10f, 0.5f, 10f);

    [Header("Модели преград")]
    public GameObject solidBarrierModel;
    public GameObject attenuatingBarrierModel;

    private readonly List<GameObject> barriers = new List<GameObject>();
    public IReadOnlyList<GameObject> Barriers => barriers;

    public float MinX => platformCenter.x - platformSize.x * 0.5f;
    public float MaxX => platformCenter.x + platformSize.x * 0.5f;
    public float MinZ => platformCenter.z - platformSize.z * 0.5f;
    public float MaxZ => platformCenter.z + platformSize.z * 0.5f;

    private void Awake()
    {
        SimulationLocator.Barriers = this;
    }

    private void OnDestroy()
    {
        if (SimulationLocator.Barriers == this)
            SimulationLocator.Barriers = null;
    }

    public void SpawnSolid()
    {
        var go = CreateBarrierBase("SolidBarrier", solidBarrierModel);
        go.AddComponent<SolidBarrier>();
        barriers.Add(go);
    }

    public void SpawnAttenuating()
    {
        var go = CreateBarrierBase("AttenuatingBarrier", attenuatingBarrierModel);
        go.AddComponent<AttenuatingBarrier>();
        barriers.Add(go);
    }

    public void SpawnMirror()
    {
        var scene = FindFirstObjectByType<ScenePresetManager>();
        if (scene == null || scene.mirrorPrefab == null) return;

        var go = Instantiate(scene.mirrorPrefab, new Vector3(platformCenter.x, 1f, platformCenter.z),
            Quaternion.Euler(0f, 45f, 0f));
        EnsureComponents(go, typeof(MirrorObject), typeof(SelectableObject), typeof(BarrierDragger));
        barriers.Add(go);
    }

    public void SpawnMagnet()
    {
        var scene = FindFirstObjectByType<ScenePresetManager>();
        if (scene == null || scene.magnetPrefab == null) return;

        var go = Instantiate(scene.magnetPrefab, new Vector3(platformCenter.x, 1f, platformCenter.z),
            Quaternion.identity);
        EnsureComponents(go, typeof(MagnetObject), typeof(SelectableObject), typeof(BarrierDragger));
        barriers.Add(go);
    }

    private static void EnsureComponents(GameObject go, params System.Type[] types)
    {
        foreach (System.Type type in types)
            if (go.GetComponent(type) == null)
                go.AddComponent(type);
    }

    private GameObject CreateBarrierBase(string name, GameObject modelPrefab)
    {
        var go = new GameObject($"{name}_{barriers.Count}");
        go.transform.position = new Vector3(platformCenter.x, 1f, platformCenter.z);
        go.transform.localScale = new Vector3(2f, 2f, 0.3f);

        go.AddComponent<BoxCollider>();
        CreateModel(go.transform, modelPrefab);
        go.AddComponent<BarrierDragger>();
        return go;
    }

    private void CreateModel(Transform parent, GameObject modelPrefab)
    {
        if (modelPrefab != null)
        {
            var model = Instantiate(modelPrefab);
            Vector3 size = ModelStyler.MeasureWorld(model);
            model.transform.SetParent(parent, false);
            model.transform.localPosition = Vector3.zero;
            model.transform.localRotation = Quaternion.identity;
            model.transform.localScale = new Vector3(
                1f / Mathf.Max(0.0001f, size.x),
                1f / Mathf.Max(0.0001f, size.y),
                1f / Mathf.Max(0.0001f, size.z));
            return;
        }

        var fallback = new GameObject("BarrierModel");
        fallback.transform.SetParent(parent, false);
        var filter = fallback.AddComponent<MeshFilter>();
        filter.sharedMesh = MeshFactory.CreateBox(Vector3.one);
        var renderer = fallback.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = MaterialFactory.CreateStandard(new Color(0.16f, 0.22f, 0.3f), 0.2f, 0.35f);
    }

    public void DeleteAll()
    {
        foreach (GameObject barrier in barriers)
            if (barrier != null) Destroy(barrier);

        barriers.Clear();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(platformCenter, platformSize);
    }
}
