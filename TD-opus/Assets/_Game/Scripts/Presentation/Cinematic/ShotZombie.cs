using UnityEngine;
using static TD.Presentation.Cinematic.Cine;
using Random = UnityEngine.Random;

namespace TD.Presentation.Cinematic
{
    /// <summary>S08. PLAY AS ZOMBIE between the live pieces of both sides: all letters fall at once, in the green light of the horde.</summary>
    public sealed class ShotZombie : CineTitle
    {
        const float Land = 0.36f;

        Glyph[] top, big;

        public override void Defaults()
        {
            code = "S08";
            stills = new[] { 6, 14, 37 };
            Stage(1.6f, 14.6f, 15.8f);
            sky = new Color(0.035f, 0.06f, 0.035f);
        }

        protected override void Setup()
        {
            glow = new Color(0.36f, 1, 0.16f);
            clouds = new Color(0.07f, 0.15f, 0.07f, 0.55f);
            low = new Color(0.22f, 0.55f, 0.07f, 0.55f);
            ember = new Color(0.65f, 1, 0.25f, 1);
            top = Row("PLAY AS", High + 1.22f, 0.9f, 0.1f, 0.42f);
            big = Row("ZOMBIE", High - 0.5f, 1.78f, 0.08f, 0);
            Lamps();
        }

        protected override void Act()
        {
            Smoke();
            foreach (Glyph g in top) Fall(g, 0);
            foreach (Glyph g in big) Fall(g, 1);
            if (!At(Land)) return;
            s.trauma = 1;
            s.Sound("boom", 1.2f);
            s.Sound("slam", 1.2f, 0.8f);
            s.Sound("crash", 0.7f, 0.8f);
            s.Sound("zombie/roar", 1.1f, 0.85f);
            s.fx.Glow(V(0, High, -0.6f), new Color(0.8f, 1, 0.5f, 1), 12, 0.14f);
            s.fx.Flash(V(0, High, -3), new Color(0.8f, 1, 0.55f), 14, 22, 0.2f);
            foreach (Glyph[] row in new[] { top, big })
                foreach (Glyph g in row)
                {
                    Bounds b = g.t.GetComponentInChildren<Renderer>().bounds;
                    Vector3 foot = V(b.center.x, b.min.y, -0.3f);
                    s.fx.Sparks(foot, new Color(0.8f, 1, 0.35f), 14, 7, 0.055f, 0.6f, V(b.center.x * 0.6f, 1.5f, -2));
                    s.fx.Chunks(foot, new Color(0.2f, 0.17f, 0.14f), 3, 0.1f, 5, V(0, 2, -2));
                    s.fx.Smoke(foot, new Color(0.35f, 0.42f, 0.25f, 0.55f), 5, 0.7f, 0.5f, 0.6f, 0.8f);
                }
        }

        void Fall(Glyph g, int row)
        {
            // Out of the lens all together. A heavy stop, then they shake against each other.
            float k = Cine.Line(t, Land - 0.3f, Land), age = t - Land, turn = Mathf.Sin(g.place.x * 5 + row * 2);
            g.t.gameObject.SetActive(k > 0);
            Vector3 from = V(g.place.x * 0.25f, High + (g.place.y - High) * 0.25f + 0.3f, -15.5f);
            Vector3 shake = V(0, 0.1f * Wobble(age, 38 + 5 * turn, 8), 0.4f * Wobble(age, 22 + 4 * turn, 9));
            g.t.SetPositionAndRotation(Vector3.Lerp(from, g.place, k * k) + shake, Quaternion.Euler(0, 0, (1 - k) * 34 * turn + 4 * turn * Wobble(age, 26, 7)));
        }
    }
}
