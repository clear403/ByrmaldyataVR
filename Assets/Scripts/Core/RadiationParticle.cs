using UnityEngine;

namespace Simulation.Core
{
public struct RadiationParticle
    {
        public Vector3 Position;
        public Vector3 PrevPosition;
        public Vector3 Velocity;
        public Vector3 Origin;
        public Vector3 SourcePosition;
        public float Energy;
        public float Lifetime;
        public float MaxLifetime;
        public bool Alive;
        public bool SlowedByGas;
    }
}
