using Simulation.Core;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Рисует все частицы instanced-вызовом (без GameObject на частицу).
/// Материал лежит в Resources с включённым instancing, чтобы вариант шейдера
/// не вырезался при сборке.
/// </summary>
public class RadiationRenderer : MonoBehaviour
{
    private const int BatchSize = 1023;
    private const float ParticleSize = 0.09f;

    private Mesh sphereMesh;
    private Material particleMaterial;
    private bool ownsMaterial;
    private readonly Matrix4x4[] matrices = new Matrix4x4[BatchSize];
    private readonly Vector3 particleScale = new Vector3(ParticleSize, ParticleSize, ParticleSize);

    public void Initialize()
    {
        sphereMesh = Resources.GetBuiltinResource<Mesh>("Sphere.fbx");
        if (sphereMesh == null)
            sphereMesh = MeshFactory.CreateSphere(1f, 12, 8);

        particleMaterial = Resources.Load<Material>("RadiationParticle");
        if (particleMaterial == null)
        {
            Shader shader = Resources.Load<Shader>("RadiationParticle");
            if (shader == null) shader = Shader.Find("TVR/RadiationParticle");
            if (shader == null) shader = Shader.Find("Standard");

            particleMaterial = new Material(shader);
            if (particleMaterial.HasProperty("_Color"))
                particleMaterial.SetColor("_Color", new Color(0.2f, 1f, 0.45f, 1f));
            else
                particleMaterial.color = new Color(0.2f, 1f, 0.45f, 1f);

            ownsMaterial = true;
        }

        particleMaterial.enableInstancing = true;
        particleMaterial.renderQueue = 2000;
    }

    public void Render(RadiationSimulation simulation)
    {
        if (simulation == null || sphereMesh == null || particleMaterial == null) return;

        var particles = simulation.Particles;
        int batch = 0;
        Camera cam = Camera.main;

        var renderParams = new RenderParams(particleMaterial)
        {
            worldBounds = new Bounds(Vector3.zero, Vector3.one * 300f),
            camera = cam,
            shadowCastingMode = ShadowCastingMode.Off,
            receiveShadows = false,
            layer = 0
        };

        for (int i = 0; i < particles.Count; i++)
        {
            RadiationParticle p = particles[i];
            if (!p.Alive) continue;

            matrices[batch++] = Matrix4x4.TRS(p.Position, Quaternion.identity, particleScale);

            if (batch == BatchSize)
            {
                Graphics.RenderMeshInstanced(renderParams, sphereMesh, 0, matrices, batch);
                batch = 0;
            }
        }

        if (batch > 0)
            Graphics.RenderMeshInstanced(renderParams, sphereMesh, 0, matrices, batch);
    }

    private void OnDestroy()
    {
        if (ownsMaterial && particleMaterial != null) Destroy(particleMaterial);
    }
}
