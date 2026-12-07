using System.Collections.Generic;
using UnityEngine;

namespace Simulation.Core
{
    /// <summary>
    /// Математическое ядро симуляции. Не содержит MonoBehaviour, Transform и GameObject:
    /// только частицы, шаг интегрирования и вызовы интерфейса физических объектов.
    /// </summary>
    public sealed class RadiationSimulation
    {
        public EmissionMode EmissionMode = EmissionMode.Omnidirectional;
        public float ConeAngle = 30f;
        public float InitialSpeed = 8f;
        public float Acceleration = 0f;
        public float MaxDistance = 30f;
        public int CubesPerFrame = 3;
        public float DoseReferenceDistance = 6f;
        public Vector3 Origin;
        public Vector3 Forward = Vector3.forward;
        public Vector3 Up = Vector3.up;

        private const float MaxSubStep = 0.05f;
        private const int MaxSubSteps = 12;

        private readonly List<RadiationParticle> particles = new List<RadiationParticle>(4096);

        public IReadOnlyList<RadiationParticle> Particles => particles;
        public int Count => particles.Count;

        public void Step(float dt)
        {
            if (dt <= 0f) return;

            if (CubesPerFrame > 0) Emit();

            IReadOnlyList<IRadiationInteractable> objects = RadiationRegistry.Objects;

            for (int i = particles.Count - 1; i >= 0; i--)
            {
                RadiationParticle p = particles[i];

                p.Lifetime -= dt;
                if (p.Lifetime <= 0f)
                {
                    RemoveAt(i);
                    continue;
                }

                if (Acceleration > 0f && p.Velocity.sqrMagnitude > 1e-8f)
                    p.Velocity += p.Velocity.normalized * (Acceleration * dt);

                float distance = p.Velocity.magnitude * dt;
                int steps = Mathf.Clamp(Mathf.CeilToInt(distance / MaxSubStep), 1, MaxSubSteps);
                float subDt = dt / steps;

                for (int s = 0; s < steps; s++)
                {
                    p.PrevPosition = p.Position;
                    p.Position += p.Velocity * subDt;

                    for (int o = 0; o < objects.Count; o++)
                    {
                        IRadiationInteractable obj = objects[o];
                        if (obj == null) continue;
                        if (obj is Object unityObj && unityObj == null) continue;

                        obj.Interact(this, ref p, subDt);
                        if (!p.Alive) break;
                    }

                    if (!p.Alive) break;

                    if (p.Position.y < -0.45f)
                    {
                        p.Alive = false;
                        break;
                    }

                    if (MaxDistance > 0f &&
                        (p.Position - p.Origin).sqrMagnitude > MaxDistance * MaxDistance)
                    {
                        p.Alive = false;
                        break;
                    }
                }

                if (!p.Alive)
                {
                    RemoveAt(i);
                    continue;
                }

                particles[i] = p;
            }
        }

        public void SpawnParticleAt(Vector3 position, Vector3 direction, float speed)
        {
            AddParticle(position, direction, speed, 1f);
        }

        public void Reflect(ref RadiationParticle p, Vector3 normal)
        {
            Vector3 n = normal.sqrMagnitude > 1e-8f ? normal.normalized : Vector3.forward;
            p.Velocity = Vector3.Reflect(p.Velocity, n);
            p.Position += n * 0.01f;
            p.PrevPosition = p.Position;
        }

        public void Clear()
        {
            particles.Clear();
        }

        private void Emit()
        {
            for (int i = 0; i < CubesPerFrame; i++)
            {
                Vector3 direction = GetEmissionDirection();
                AddParticle(Origin, direction, InitialSpeed, 1f);
            }
        }

        private void AddParticle(Vector3 position, Vector3 direction, float speed, float energy)
        {
            Vector3 dir = direction.sqrMagnitude > 1e-8f ? direction.normalized : Forward.normalized;
            float lifetime = Random.Range(2f, 6f);
            RadiationParticle p = new RadiationParticle
            {
                Position = position,
                PrevPosition = position,
                Velocity = dir * Mathf.Max(0.01f, speed),
                Origin = position,
                SourcePosition = position,
                Energy = Mathf.Max(0.0001f, energy),
                MaxLifetime = lifetime,
                Lifetime = lifetime,
                Alive = true,
                SlowedByGas = false
            };
            particles.Add(p);
        }

        private Vector3 GetEmissionDirection()
        {
            switch (EmissionMode)
            {
                case EmissionMode.Omnidirectional:
                    return Random.onUnitSphere;
                case EmissionMode.Cone:
                    return RadiationMath.RandomInCone(Forward, ConeAngle);
                default:
                    return Forward.normalized;
            }
        }

        private void RemoveAt(int index)
        {
            int last = particles.Count - 1;
            if (index != last) particles[index] = particles[last];
            particles.RemoveAt(last);
        }
    }
}
