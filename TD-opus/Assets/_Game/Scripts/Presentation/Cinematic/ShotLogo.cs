using UnityEngine;
using static TD.Presentation.Cinematic.Cine;
using Random = UnityEngine.Random;

namespace TD.Presentation.Cinematic
{
    /// <summary>S09. The name of the game flies out of the lens into the smoke, the bat with nails is its last stroke.</summary>
    public sealed class ShotLogo : CineShot
    {
        const string Name = "DEADSTOCK";
        const float High = 3, Settled = 0.8f, Stab = 0.96f;

        readonly Transform[] letters = new Transform[Name.Length];
        readonly Vector3[] places = new Vector3[Name.Length], starts = new Vector3[Name.Length];
        Transform bat;
        Light fire, under;
        float half;

        public override void Defaults()
        {
            code = "S09";
            length = 2;
            stills = new[] { 0, 16, 47 };
            hand = 0.12f;
            aperture = 0.004f;
            keys = new[]
            {
                Cam(0, V(0, High, -16.6f), V(0.15f, High + 0.12f, 0), 50),
                Cam(0.8f, V(0, High, -16.1f), V(0.15f, High + 0.12f, 0), 50),
                Cam(2, V(0, High, -15.2f), V(0.15f, High + 0.12f, 0), 50),
            };
            sunAngles = V(38, 24, 0);
            sunPower = 1.15f;
            ambient = 0.6f;
            sky = new Color(0.085f, 0.05f, 0.045f);
            hidden = new[] { "Floor", "Shell", "ShellLeft", "Roof", "Front", "FrontLeft", "Tools", "Bench", "Middle", "Fight", "Long", "Back", "Street", "Alley" };
        }

        protected override void Setup()
        {
            // Letters stand side by side by their real width.
            float x = 0;
            for (int i = 0; i < Name.Length; i++)
            {
                letters[i] = s.Make("letter_" + Name[i]);
                Bounds b = letters[i].GetComponentInChildren<Renderer>().bounds;
                if (i == 4) x += 0.22f;
                places[i] = V(x - b.min.x, High - b.center.y, 0);
                x += b.size.x + 0.09f;
                starts[i] = V(Random.Range(-0.5f, 0.5f), Random.Range(-0.4f, 0.5f), -17.5f);
            }
            half = (x - 0.09f) / 2;
            for (int i = 0; i < Name.Length; i++) places[i].x -= half;
            bat = s.Make("weapon/spiked_bat");
            bat.localScale *= 1.25f;
            fire = Lamp(V(0, High - 2.6f, 0.9f), new Color(1, 0.42f, 0.12f), 9);
            under = Lamp(V(-1.5f, High - 1.6f, -2.2f), new Color(1, 0.55f, 0.22f), 8);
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

        static float Lands(int i) => (i < 4 ? 0.26f + i * 0.055f : 0.52f + (i - 4) * 0.07f);

        protected override void Act()
        {
            float flicker = 0.8f + 0.4f * Mathf.PerlinNoise(t * 9, 2);
            fire.intensity = 16 * flicker;
            under.intensity = 1.6f * flicker;
            Smoke();
            for (int i = 0; i < letters.Length; i++) Letter(i);
            Bat();
            Spark();
        }

        void Letter(int i)
        {
            float land = Lands(i), k = Line(t, land - 0.3f, land), age = t - land;
            letters[i].gameObject.SetActive(k > 0);
            Vector3 from = places[i] * 0.12f + V(0, High * 0.88f, 0) + starts[i];
            float back = 0.35f * Wobble(age, 20, 10) - (i == 8 ? 0.12f * Wobble(t - Stab, 28, 7) : 0);
            letters[i].SetPositionAndRotation(Vector3.Lerp(from, places[i], k * k) + V(0, 0, back), Quaternion.Euler(0, 0, (1 - k) * (i % 2 == 0 ? 70 : -70) + (i == 8 ? -5 * Ease(t, Stab, Stab + 0.05f) + 4 * Wobble(t - Stab, 30, 7) : 0)));
            if (!At(land)) return;
            Vector3 p = V(letters[i].GetComponentInChildren<Renderer>().bounds.center.x, High - 0.45f, -0.3f);
            s.fx.Sparks(p, new Color(1, 0.66f, 0.25f), 12, 5, 0.05f, 0.5f, V(0, 1, -1));
            s.fx.Smoke(p, new Color(0.5f, 0.3f, 0.2f, 0.5f), 4, 0.6f, 0.4f, 0.5f, 0.4f);
            s.trauma = Mathf.Max(s.trauma, 0.3f);
            s.Sound(i == 3 || i == 8 ? "slam" : "hit/metal", i == 3 || i == 8 ? 1 : 0.6f, 0.85f + 0.03f * i);
        }

        void Bat()
        {
            // The spikes are in the top of the last letter, the handle looks away.
            Vector3 way = V(-0.4f, -0.86f, 0.3f).normalized, tip = V(half - 0.18f, High + 0.4f, -0.12f);
            float k = Line(t, Stab - 0.2f, Stab), back = 1.05f + (1 - k) * 7;
            bat.gameObject.SetActive(k > 0);
            bat.SetPositionAndRotation(tip - way * back, Quaternion.LookRotation(way, Vector3.back) * Quaternion.Euler(6 * Wobble(t - Stab, 34, 6), (1 - k) * 200, 0));
            if (!At(Stab)) return;
            s.Smack(tip + V(0, 0, -0.3f), V(0.5f, 0.6f, 0), 1);
            s.Sound("hit/wood");
            s.Sound("boom", 0.6f);
            s.trauma = 0.6f;
        }

        void Spark()
        {
            // A welding light runs along the lower edge.
            float k = Line(t, 1.02f, 1.6f);
            if (k <= 0 || k >= 1) return;
            Vector3 p = V(Mathf.Lerp(-half, half, k), High - 0.52f, -0.22f);
            s.fx.Now(FxShape.Dot, p, new Color(1, 0.85f, 0.5f, 0.9f), 0.55f);
            s.fx.Now(FxShape.Star, p, new Color(1, 0.97f, 0.85f, 1), 0.3f);
            if (Every(0.016f)) s.fx.Sparks(p, new Color(1, 0.72f, 0.3f), 2, 2.4f, 0.035f, 0.5f, V(-1.5f, 0.6f, -0.5f));
            if (At(1.03f)) s.Sound("zap", 0.7f);
        }

        void Smoke()
        {
            // Dark clouds behind, lit from below. They are blown apart by the letters.
            if (Every(0.03f)) s.fx.Smoke(V(Random.Range(-6.5f, 6.5f), High + Random.Range(-2.6f, 1.2f), Random.Range(1.6f, 3)), new Color(0.2f, 0.1f, 0.075f, 0.55f), 1, 0.7f, 1.5f, 2, 0.6f);
            if (Every(0.03f)) s.fx.Smoke(V(Random.Range(-6.5f, 6.5f), High - 3.3f, Random.Range(0.8f, 2)), new Color(0.75f, 0.24f, 0.05f, 0.55f), 1, 0.5f, 0.9f, 0.9f, 1.1f);
            s.fx.Now(FxShape.Dot, V(0, High - 3.6f, 3), new Color(1, 0.36f, 0.08f, 0.5f), 11);
            if (Every(0.03f))
            {
                ref Bit b = ref s.fx.Add(FxShape.Dot, V(Random.Range(-5.5f, 5.5f), High - 2.8f, Random.Range(-2f, 1)), new Color(1, 0.55f, 0.18f, 1), Random.Range(0.03f, 0.07f), 1.6f);
                b.vel = V(Random.Range(-0.5f, 0.5f), Random.Range(1.6f, 3.4f), 0);
            }
        }
    }
}
