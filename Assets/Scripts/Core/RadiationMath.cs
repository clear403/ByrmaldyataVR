using UnityEngine;

namespace Simulation.Core
{
    public static class RadiationMath
    {
        public static bool BoxContains(Vector3 localPoint)
        {
            return Mathf.Abs(localPoint.x) <= 0.5f &&
                   Mathf.Abs(localPoint.y) <= 0.5f &&
                   Mathf.Abs(localPoint.z) <= 0.5f;
        }

        /// <summary>
        /// Пересечение отрезка a-b с единичным кубом [-0.5..0.5].
        /// Возвращает параметрический интервал t0..t1 (0..1).
        /// </summary>
        public static bool SegmentInsideUnitBox(Vector3 a, Vector3 b, out float t0, out float t1)
        {
            Vector3 d = b - a;
            t0 = 0f;
            t1 = 1f;

            if (!ClipAxis(a.x, d.x, ref t0, ref t1)) return false;
            if (!ClipAxis(a.y, d.y, ref t0, ref t1)) return false;
            if (!ClipAxis(a.z, d.z, ref t0, ref t1)) return false;
            return t0 <= t1;
        }

        public static float SegmentInsideUnitBoxLength(Vector3 a, Vector3 b)
        {
            if (!SegmentInsideUnitBox(a, b, out float t0, out float t1)) return 0f;
            return (t1 - t0) * (b - a).magnitude;
        }

        private static bool ClipAxis(float p, float d, ref float tMin, ref float tMax)
        {
            if (Mathf.Abs(d) < 1e-6f)
                return p >= -0.5f && p <= 0.5f;

            float t1 = (-0.5f - p) / d;
            float t2 = (0.5f - p) / d;
            if (t1 > t2)
            {
                float tmp = t1;
                t1 = t2;
                t2 = tmp;
            }

            tMin = Mathf.Max(tMin, t1);
            tMax = Mathf.Min(tMax, t2);
            return tMin <= tMax;
        }

        public static Vector3 RandomInCone(Vector3 axis, float halfAngleDeg)
        {
            float halfRad = halfAngleDeg * Mathf.Deg2Rad;
            float cosAngle = Mathf.Cos(halfRad);
            float z = Random.Range(cosAngle, 1f);
            float phi = Random.Range(0f, Mathf.PI * 2f);
            float r = Mathf.Sqrt(Mathf.Max(0f, 1f - z * z));
            Vector3 local = new Vector3(r * Mathf.Cos(phi), r * Mathf.Sin(phi), z);
            return Quaternion.FromToRotation(Vector3.forward, axis.normalized) * local;
        }
    }
}
