using Simulation.Core;
using UnityEngine;

public class Radiation : MonoBehaviour, ISimulationControl, ISimulationStats
{
    [Header("Legacy prefab (не используется: частицы рисуются instancing-ом)")]
    [SerializeField] private GameObject radiacionCubePrefab;

    [Header("Emission")]
    [SerializeField] private int cubesPerFrame = 3;
    [SerializeField] private EmissionMode emissionMode = EmissionMode.Omnidirectional;

    [Header("Cone settings")]
    [Range(0f, 180f)]
    [SerializeField] private float coneAngle = 30f;

    [Header("Movement")]
    [SerializeField] private float initialSpeed = 8f;
    [SerializeField] private float acceleration = 0f;

    [Header("Despawn")]
    [SerializeField] private float maxDistance = 30f;

    [Header("Dose")]
    [SerializeField] private float doseReferenceDistance = 6f;

    [Header("Simulation")]
    [SerializeField] private bool isPaused = false;
    [Range(0.1f, 5f)]
    [SerializeField] private float simulationSpeed = 1f;

    public int CubesPerFrame
    {
        get => cubesPerFrame;
        set { cubesPerFrame = Mathf.Max(0, value); SimulationEvents.RaiseConfigChanged(); }
    }

    public EmissionMode Mode
    {
        get => emissionMode;
        set { emissionMode = value; SimulationEvents.RaiseConfigChanged(); }
    }

    public float ConeAngle
    {
        get => coneAngle;
        set { coneAngle = Mathf.Clamp(value, 0f, 180f); SimulationEvents.RaiseConfigChanged(); }
    }

    public float InitialSpeed
    {
        get => initialSpeed;
        set { initialSpeed = Mathf.Max(0.01f, value); SimulationEvents.RaiseConfigChanged(); }
    }

    public float Acceleration
    {
        get => acceleration;
        set { acceleration = Mathf.Max(0f, value); SimulationEvents.RaiseConfigChanged(); }
    }

    public float MaxDistance
    {
        get => maxDistance;
        set { maxDistance = Mathf.Max(0.1f, value); SimulationEvents.RaiseConfigChanged(); }
    }

    public bool IsPaused => isPaused;

    public float SimulationSpeed
    {
        get => simulationSpeed;
        set { simulationSpeed = Mathf.Clamp(value, 0.1f, 5f); SimulationEvents.RaiseConfigChanged(); }
    }

    public int ActiveParticleCount => simulation != null ? simulation.Count : 0;
    public int ObjectCount => RadiationRegistry.Count;
    public float DoseReferenceDistance => doseReferenceDistance;

    private RadiationSimulation simulation;
    private RadiationRenderer radiationRenderer;

    private void Awake()
    {
        simulation = new RadiationSimulation();
        SimulationLocator.Control = this;
        SimulationLocator.Stats = this;

        radiationRenderer = gameObject.AddComponent<RadiationRenderer>();
        radiationRenderer.Initialize();

        SyncConfig();
    }

    private void OnDestroy()
    {
        if (SimulationLocator.Control == this) SimulationLocator.Control = null;
        if (SimulationLocator.Stats == this) SimulationLocator.Stats = null;
    }

    private void Update()
    {
        SyncConfig();

        if (!isPaused)
            simulation.Step(Time.deltaTime * simulationSpeed);

        radiationRenderer.Render(simulation);
    }

    private void SyncConfig()
    {
        simulation.Origin = transform.position;
        simulation.Forward = transform.forward;
        simulation.Up = transform.up;
        simulation.EmissionMode = emissionMode;
        simulation.ConeAngle = coneAngle;
        simulation.InitialSpeed = initialSpeed;
        simulation.Acceleration = acceleration;
        simulation.MaxDistance = maxDistance;
        simulation.CubesPerFrame = cubesPerFrame;
        simulation.DoseReferenceDistance = doseReferenceDistance;
    }

    public void Pause()
    {
        if (isPaused) return;
        isPaused = true;
        SimulationEvents.RaisePauseChanged(true);
    }

    public void Resume()
    {
        if (!isPaused) return;
        isPaused = false;
        SimulationEvents.RaisePauseChanged(false);
    }

    public void TogglePause()
    {
        isPaused = !isPaused;
        SimulationEvents.RaisePauseChanged(isPaused);
    }

    public void NotifySceneChanged()
    {
        // Объекты регистрируются сами, кэш ядру не нужен.
    }

    public void ResetSimulation()
    {
        simulation.Clear();
    }

    public void SpawnParticleAt(Vector3 position, Vector3 direction, float speed)
    {
        simulation.SpawnParticleAt(position, direction, speed);
    }
}
