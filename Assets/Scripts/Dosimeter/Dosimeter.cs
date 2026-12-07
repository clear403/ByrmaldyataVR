using System.Collections.Generic;
using Simulation.Core;
using UnityEngine;

public class Dosimeter : MonoBehaviour, IRadiationInteractable
{
    [Header("Доза")]
    public float maxDose = 100f;
    public float criticalDose = 80f;
    public float currentDose = 0f;

    [Header("Градиент")]
    public Color colorMin = new Color(0.12f, 0.55f, 0.95f, 1f);
    public Color colorMid = Color.yellow;
    public Color colorMax = Color.red;
    public float colorLerpSpeed = 3f;

    [Header("Доза за попадание")]
    public float dosePerHit = 10f;
    public float doseReferenceDistance = 6f;

    [Header("Вторичный источник")]
    public bool canBecomeSource = true;
    public float secondaryRate = 15f;
    public float secondaryDuration = 10f;
    public float secondarySpeed = 5f;



    [HideInInspector] public bool useGlobalSize = true;

    public float DosePercent => Mathf.Clamp01(currentDose / maxDose);

    private Radiation mainEmitter;
    private Material[] doseMaterials;
    private float displayedDose;
    private bool isEmitting;
    private bool becomeEmitter;
    private float emissionRemaining;
    private float emissionAccumulator;

    private void Awake()
    {
        mainEmitter = FindFirstObjectByType<Radiation>();
        if (mainEmitter != null)
            doseReferenceDistance = mainEmitter.DoseReferenceDistance;

        CacheRenderers();
        RadiationRegistry.Register(this);
    }

    private void OnEnable() => RadiationRegistry.Register(this);
    private void OnDisable() => RadiationRegistry.Unregister(this);

    private void Update()
    {
        UpdateColor();
        CheckCritical();

        if (!isEmitting) return;
        if (mainEmitter != null && mainEmitter.IsPaused) return;

        emissionRemaining -= Time.deltaTime;
        if (emissionRemaining <= 0f)
        {
            isEmitting = false;
            return;
        }

        emissionAccumulator += Time.deltaTime * Mathf.Max(0f, secondaryRate);
        int count = Mathf.FloorToInt(emissionAccumulator);
        if (count <= 0) return;

        emissionAccumulator -= count;
        for (int i = 0; i < count; i++)
            EmitSecondary();
    }

    public void AddDose(float amount)
    {
        currentDose = Mathf.Min(currentDose + Mathf.Max(0f, amount), maxDose);
    }

    public void ResetDose()
    {
        currentDose = 0f;
        displayedDose = 0f;
        isEmitting = false;
        becomeEmitter = false;
        emissionRemaining = 0f;
        emissionAccumulator = 0f;
        ApplyColor(colorMin);
    }

    public void Interact(RadiationSimulation simulation, ref RadiationParticle particle, float dt)
    {
        float radius = Mathf.Max(
            transform.localScale.x,
            Mathf.Max(transform.localScale.y, transform.localScale.z)) * 0.5f;

        if ((particle.Position - transform.position).sqrMagnitude > radius * radius)
            return;

        float r2 = (particle.Position - particle.SourcePosition).sqrMagnitude;
        float d2 = Mathf.Max(0.01f, doseReferenceDistance * doseReferenceDistance);
        float dose = dosePerHit * Mathf.Max(0.0001f, particle.Energy) * d2 / Mathf.Max(d2, r2);

        AddDose(dose);
        particle.Alive = false;
    }

    private void CacheRenderers()
    {
        var materials = new List<Material>();
        foreach (MeshRenderer renderer in GetComponentsInChildren<MeshRenderer>(true))
        {
            foreach (Material mat in renderer.materials)
            {
                if (mat == null) continue;
                mat.EnableKeyword("_EMISSION");
                if (mat.HasProperty("_EmissionColor"))
                    mat.SetColor("_EmissionColor", Color.black);
                materials.Add(mat);
            }
        }
        doseMaterials = materials.ToArray();
    }

    private void UpdateColor()
    {
        if (doseMaterials == null || doseMaterials.Length == 0) return;

        displayedDose = Mathf.Lerp(displayedDose, currentDose, Time.deltaTime * colorLerpSpeed);
        float t = Mathf.Clamp01(displayedDose / Mathf.Max(0.01f, maxDose));

        Color c = t < 0.5f
            ? Color.Lerp(colorMin, colorMid, t * 2f)
            : Color.Lerp(colorMid, colorMax, (t - 0.5f) * 2f);

        ApplyColor(c);
    }

    private void ApplyColor(Color c)
    {
        if (doseMaterials == null) return;
        foreach (Material mat in doseMaterials)
        {
            if (mat == null) continue;
            mat.color = c;
            if (mat.HasProperty("_EmissionColor"))
                mat.SetColor("_EmissionColor", c * 0.65f);
        }
    }

    private void CheckCritical()
    {
        if (!canBecomeSource || becomeEmitter) return;
        if (currentDose < criticalDose) return;

        becomeEmitter = true;
        isEmitting = true;
        emissionRemaining = Mathf.Max(0.1f, secondaryDuration);
        emissionAccumulator = 0f;
        Debug.Log($"{name} достиг критической дозы и стал вторичным источником", this);
    }

    private void EmitSecondary()
    {
        if (mainEmitter == null)
            mainEmitter = FindFirstObjectByType<Radiation>();
        if (mainEmitter == null) return;

        float radius = Mathf.Max(transform.localScale.x, transform.localScale.z) * 0.5f + 0.08f;
        Vector3 direction = Random.onUnitSphere;
        Vector3 spawn = transform.position + direction * radius;
        mainEmitter.SpawnParticleAt(spawn, direction, secondarySpeed);
    }

    private void OnDestroy()
    {
        RadiationRegistry.Unregister(this);
    }
}
