using UnityEngine;
using static TD.Presentation.Cinematic.Cine;
using Random = UnityEngine.Random;

namespace TD.Presentation.Cinematic
{
    /// <summary>S09. The name of the game flies out of the lens into the smoke, the bat with nails is its last stroke.</summary>
    public sealed class ShotLogo : CineTitle
    {
        const float Stab = 0.96f;

        Glyph[] letters;
        Transform bat;
        float half;

        public override void Defaults()
        {
            code = "S09";
            stills = new[] { 0, 16, 54 };
            Stage(2.3f, 15.1f, 16.6f);
        }

        protected override void Setup()
        {
            letters = Row("DEADSTOCK", High, 1, 0.09f, 0.22f, 4);
            Bounds first = letters[0].t.GetComponentInChildren<Renderer>().bounds;
            half = -(letters[0].place.x + first.min.x);
            bat = s.Make("weapon/spiked_bat");
            bat.localScale *= 1.25f;
            Lamps();
        }

        static float Lands(int i) => i < 4 ? 0.26f + i * 0.055f : 0.52f + (i - 4) * 0.07f;

        protected override void Act()
        {
            Smoke();
            for (int i = 0; i < letters.Length; i++) Letter(i);
            Bat();
            Spark();
        }

        void Letter(int i)
        {
            Glyph g = letters[i];
            float land = Lands(i), k = Cine.Line(t, land - 0.3f, land), age = t - land;
            g.t.gameObject.SetActive(k > 0);
            Vector3 from = g.place * 0.12f + V(0, High * 0.88f, 0) + g.start;
            float back = 0.35f * Wobble(age, 20, 10) - (i == 8 ? 0.12f * Wobble(t - Stab, 28, 7) : 0);
            g.t.SetPositionAndRotation(Vector3.Lerp(from, g.place, k * k) + V(0, 0, back), Quaternion.Euler(0, 0, (1 - k) * (i % 2 == 0 ? 70 : -70) + (i == 8 ? -5 * Ease(t, Stab, Stab + 0.05f) + 4 * Wobble(t - Stab, 30, 7) : 0)));
            if (!At(land)) return;
            Vector3 p = V(g.t.GetComponentInChildren<Renderer>().bounds.center.x, High - 0.45f, -0.3f);
            s.fx.Sparks(p, new Color(1, 0.66f, 0.25f), 12, 5, 0.05f, 0.5f, V(0, 1, -1));
            s.fx.Smoke(p, new Color(0.5f, 0.3f, 0.2f, 0.5f), 4, 0.6f, 0.4f, 0.5f, 0.4f);
            s.trauma = Mathf.Max(s.trauma, 0.3f);
            s.Sound(i == 3 || i == 8 ? "slam" : "hit/metal", i == 3 || i == 8 ? 1 : 0.6f, 0.85f + 0.03f * i);
        }

        void Bat()
        {
            // The spikes are in the top of the last letter, the handle looks away.
            Vector3 way = V(-0.4f, -0.86f, 0.3f).normalized, tip = V(half - 0.18f, High + 0.4f, -0.12f);
            float k = Cine.Line(t, Stab - 0.2f, Stab), back = 1.05f + (1 - k) * 7;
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
            float k = Cine.Line(t, 1.1f, 1.7f);
            if (k <= 0 || k >= 1) return;
            Vector3 p = V(Mathf.Lerp(-half, half, k), High - 0.52f, -0.22f);
            s.fx.Now(FxShape.Dot, p, new Color(1, 0.85f, 0.5f, 0.9f), 0.55f);
            s.fx.Now(FxShape.Star, p, new Color(1, 0.97f, 0.85f, 1), 0.3f);
            if (Every(0.016f)) s.fx.Sparks(p, new Color(1, 0.72f, 0.3f), 2, 2.4f, 0.035f, 0.5f, V(-1.5f, 0.6f, -0.5f));
            if (At(1.11f)) s.Sound("zap", 0.7f);
        }
    }
}
