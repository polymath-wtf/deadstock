using UnityEngine;

namespace TD.Shared
{
    public static class Geometry
    {
        public static float DistanceToSegment(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 ab = b - a;
            float len = ab.sqrMagnitude;
            if (len < 1e-6f) return Vector2.Distance(p, a);
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / len);
            return Vector2.Distance(p, a + ab * t);
        }

        public static Vector2 SafeNormalize(Vector2 v, Vector2 fallback)
        {
            float m = v.magnitude;
            return m > 1e-4f ? v / m : fallback;
        }

        /// <summary>Closest of the four grid directions.</summary>
        public static Vector2Int Cardinal(Vector2 v) =>
            Mathf.Abs(v.x) >= Mathf.Abs(v.y)
                ? new Vector2Int(v.x >= 0 ? 1 : -1, 0)
                : new Vector2Int(0, v.y >= 0 ? 1 : -1);
    }
}
