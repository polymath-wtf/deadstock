using UnityEngine;
using Random = UnityEngine.Random;

namespace TD.Presentation.Cinematic
{
    /// <summary>A name of iron letters in dark smoke over a fire. Common for S08 and S09.</summary>
    public abstract class CineTitle : CineShot
    {
        protected const float High = 3;

        protected sealed class Glyph { public Transform t; public Vector3 place, start; public float size = 1; }

        Light fire, under;
        protected Color glow = new Color(1, 0.42f, 0.12f), clouds = new Color(0.2f, 0.1f, 0.075f, 0.55f), low = new Color(0.75f, 0.24f, 0.05f, 0.55f), ember = new Color(1, 0.55f, 0.18f, 1);

        protected void Stage(float seconds, float near, float far)
        {
            length = seconds;
            hand = 0.12f;
            aperture = 0.004f;
            keys = new[]
            {
                Cam(0, V(0, High, -far), V(0.15f, High + 0.12f, 0), 50),
                Cam(0.8f, V(0, High, -far + 0.5f), V(0.15f, High + 0.12f, 0), 50),
                Cam(seconds, V(0, High, -near), V(0.15f, High + 0.12f, 0), 50),
            };
            sunAngles = V(38, 24, 0);
            sunPower = 1.15f;
            ambient = 0.6f;
            sky = new Color(0.085f, 0.05f, 0.045f);
            hidden = new[] { "Floor", "Shell", "ShellLeft", "Roof", "Front", "FrontLeft", "Tools", "Bench", "Middle", "Fight", "Long", "Back", "Street", "Alley" };
        }

        /// <summary>Letters stand side by side by their real width, the middle of the line is at zero.</summary>
        protected Glyph[] Row(string text, float y, float size, float gap, float space, int spaceAt = -1)
        {
            var row = new Glyph[text.Replace(" ", "").Length];
            float x = 0;
            int n = 0;
            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] == ' ' || i == spaceAt) x += space;
                if (text[i] == ' ') continue;
                var g = new Glyph { t = s.Make("letter_" + text[i]), size = size };
                g.t.localScale *= size;
                Bounds b = g.t.GetComponentInChildren<Renderer>().bounds;
                g.place = V(x - b.min.x, y - b.center.y, 0);
                x += b.size.x + gap * size;
                g.start = V(Random.Range(-0.5f, 0.5f), Random.Range(-0.4f, 0.5f), -17.5f);
                row[n++] = g;
            }
            float half = (x - gap * size) / 2;
            foreach (Glyph g in row) g.place.x -= half;
            return row;
        }

        protected void Lamps()
        {
            fire = Lamp(V(0, High - 2.6f, 0.9f), glow, 9);
            under = Lamp(V(-1.5f, High - 1.6f, -2.2f), Color.Lerp(glow, Color.white, 0.2f), 8);
        }

        Light Lamp(Vector3 at, Color c, float range)
        {
            var l = new GameObject("Fire light").AddComponent<Light>();
            l.transform.SetParent(s.root, false);
            l.transform.position = at;
            l.color = c;
            l.range = range;
            return l;
        }

        protected void Smoke()
        {
            float flicker = 0.8f + 0.4f * Mathf.PerlinNoise(t * 9, 2);
            fire.intensity = 16 * flicker;
            under.intensity = 1.6f * flicker;
            // Dark clouds behind, lit from below.
            if (Every(0.03f)) s.fx.Smoke(V(Random.Range(-6.5f, 6.5f), High + Random.Range(-2.6f, 1.2f), Random.Range(1.6f, 3)), clouds, 1, 0.7f, 1.5f, 2, 0.6f);
            if (Every(0.03f)) s.fx.Smoke(V(Random.Range(-6.5f, 6.5f), High - 3.3f, Random.Range(0.8f, 2)), low, 1, 0.5f, 0.9f, 0.9f, 1.1f);
            s.fx.Now(FxShape.Dot, V(0, High - 3.6f, 3), new Color(glow.r, glow.g * 0.86f, glow.b * 0.67f, 0.5f), 11);
            if (!Every(0.03f)) return;
            ref Bit b = ref s.fx.Add(FxShape.Dot, V(Random.Range(-5.5f, 5.5f), High - 2.8f, Random.Range(-2f, 1)), ember, Random.Range(0.03f, 0.07f), 1.6f);
            b.vel = V(Random.Range(-0.5f, 0.5f), Random.Range(1.6f, 3.4f), 0);
        }
    }
}
