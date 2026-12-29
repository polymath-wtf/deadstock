using UnityEngine;

namespace TD.Presentation.Cinematic
{
    /// <summary>Curves for the staging of shots. Keys are pairs of time and value.</summary>
    public static class Cine
    {
        /// <summary>0 before a, 1 after b, a straight line between.</summary>
        public static float Line(float t, float a, float b) => Mathf.Clamp01((t - a) / (b - a));

        /// <summary>Same, but starts and stops softly.</summary>
        public static float Ease(float t, float a, float b)
        {
            float k = Line(t, a, b);
            return k * k * (3 - 2 * k);
        }

        /// <summary>Goes up from a to top and back down to b.</summary>
        public static float Hump(float t, float a, float top, float b) => t < top ? Ease(t, a, top) : 1 - Ease(t, top, b);

        /// <summary>Soft steps between keys.</summary>
        public static float Keys(float t, params float[] k)
        {
            if (t <= k[0]) return k[1];
            for (int i = 2; i < k.Length; i += 2)
                if (t < k[i]) return Mathf.Lerp(k[i - 1], k[i + 1], Ease(t, k[i - 2], k[i]));
            return k[k.Length - 1];
        }

        /// <summary>A smooth way through points: x, y, z and the time in w. Goes on with the same speed outside of the keys.</summary>
        public static Vector3 Path(float t, params Vector4[] k)
        {
            int n = k.Length;
            if (n == 1) return k[0];
            if (t <= k[0].w) return (Vector3)k[0] + Slope(k, 0) * (t - k[0].w);
            if (t >= k[n - 1].w) return (Vector3)k[n - 1] + Slope(k, n - 1) * (t - k[n - 1].w);
            int i = 0;
            while (t > k[i + 1].w) i++;
            float h = k[i + 1].w - k[i].w, u = (t - k[i].w) / h, u2 = u * u, u3 = u2 * u;
            return (Vector3)k[i] * (2 * u3 - 3 * u2 + 1) + Slope(k, i) * (h * (u3 - 2 * u2 + u)) + (Vector3)k[i + 1] * (3 * u2 - 2 * u3) + Slope(k, i + 1) * (h * (u3 - u2));
        }

        static Vector3 Slope(Vector4[] k, int i)
        {
            Vector3 Leg(int a) => (Vector3)(k[a + 1] - k[a]) / (k[a + 1].w - k[a].w);
            if (i == 0) return Leg(0);
            if (i == k.Length - 1) return Leg(i - 1);
            // The shorter leg wins: the way does not swing over its points.
            Vector3 a = Leg(i - 1), b = Leg(i), s = Vector3.zero;
            for (int c = 0; c < 3; c++) if (a[c] * b[c] > 0) s[c] = 2 * a[c] * b[c] / (a[c] + b[c]);
            return s;
        }

        public static Vector4 K(float t, float x, float z) => new Vector4(x, 0, z, t);
        public static Vector4 K(float t, float x, float y, float z) => new Vector4(x, y, z, t);

        /// <summary>A smooth random value from -1 to 1.</summary>
        public static float Noise(float t, float seed) => (Mathf.PerlinNoise(t, seed * 7.31f + 0.5f) - 0.5f) * 2;

        /// <summary>A shake that dies out after a blow.</summary>
        public static float Wobble(float age, float speed, float fade) => age < 0 ? 0 : Mathf.Sin(age * speed) * Mathf.Exp(-age * fade);
    }
}
