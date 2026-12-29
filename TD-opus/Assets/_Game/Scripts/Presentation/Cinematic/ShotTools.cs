using UnityEngine;
using static TD.Presentation.Cinematic.Cine;

namespace TD.Presentation.Cinematic
{
    /// <summary>S02. A run along the wall of tools in a clean profile: three grabs, a full hug and a skid at the bench.</summary>
    public sealed class ShotTools : CineShot
    {
        const float X = -1.75f, Skid = 2.4f;
        static readonly float[] takes = { 0.6f, 1.2f, 1.79f };

        sealed class Loot { public Transform t; public int take; public Vector3 hook, hold; public Quaternion hang, lie; }

        CineActor hero;
        Loot[] loot;

        public override void Defaults()
        {
            code = "S02";
            length = 3;
            stills = new[] { 0, 43, 71 };
            hand = 0.35f;
            aperture = 0.008f;
            keys = new[]
            {
                Cam(0, V(1.75f, 1.15f, 1.2f), V(-1.75f, 1.12f, 1.35f), 27),
                Cam(0.6f, V(1.7f, 1.12f, 3.2f), V(-1.75f, 1.12f, 3.3f), 28),
                Cam(1.2f, V(1.6f, 1.1f, 5.5f), V(-1.75f, 1.14f, 5.6f), 29),
                Cam(1.79f, V(1.5f, 1.08f, 8.2f), V(-1.75f, 1.14f, 8.3f), 29),
                Cam(2.5f, V(1.55f, 1.06f, 11.1f), V(-1.75f, 1.08f, 11.3f), 28),
                Cam(3, V(1.55f, 1.06f, 11.7f), V(-1.75f, 1.08f, 11.9f), 28),
            };
            sunAngles = V(44, -52, 0);
            sunPower = 2;
            ambient = 1.05f;
            hidden = new[] { "Alley", "Middle", "Fight", "Back" };
        }

        protected override void Setup()
        {
            hero = s.Actor("hero", Gait.Hero, 1);
            loot = new[]
            {
                Thing("nailer", 0, 3.05f, 2, V(0.3f, 0.02f, 0.16f), Quaternion.Euler(-14, 12, 0), Quaternion.Euler(0, 0, 0)),
                Thing("planks", 1, 5.1f, 2, V(0.36f, 0.1f, -0.1f), Quaternion.Euler(-8, 4, 0), Quaternion.Euler(0, 0, 90)),
                Thing("hammer", 1, 5.6f, 2, V(0.44f, 0.1f, 0.1f), Quaternion.Euler(-34, 20, 0), Quaternion.Euler(-90, 90, 0)),
                Thing("item/bat", 2, 8.15f, 1.75f, V(0.42f, 0.02f, 0), Quaternion.Euler(-38, 6, 0), Quaternion.Euler(-90, 90, 0)),
            };
            s.Motes(V(-1, 1.8f, 6), V(4, 2.6f, 14), 260, 12);
        }

        Loot Thing(string id, int take, float z, float y, Vector3 hold, Quaternion lie, Quaternion hang)
        {
            var l = new Loot { t = s.Make(id), take = take, hook = V(-2.72f, y, z), hold = hold, hang = hang, lie = lie };
            l.t.SetPositionAndRotation(l.hook, hang);
            return l;
        }

        protected override void Act()
        {
            Puppet p = hero.puppet;
            Vector3 at = Path(t, K(-0.5f, X + 0.3f, -1.6f), K(0, X, 0.4f), K(0.6f, X, 2.75f), K(1.2f, X, 5.2f), K(1.79f, X, 7.85f), K(Skid, X, 10.3f), K(2.85f, X, 11.55f), K(3.1f, X, 11.7f), K(3.5f, X, 11.72f));
            float slide = Hump(t, Skid, Skid + 0.12f, 3.08f), hug = Ease(t, 0.62f, 0.8f);
            hero.Walk(at, 0, dt);
            p.Turn(Puppet.Spine, 9 * (1 - slide), 0, 0);
            // The right arm is a basket.
            p.Set(Puppet.ArmR, -30, 0, 14, hug);
            p.Set(Puppet.ForeR, -98, -22, 0, hug);

            for (int i = 0; i < 3; i++)
            {
                float a = takes[i], reach = Hump(t, a - 0.2f, a, a + 0.24f);
                if (reach > 0)
                {
                    Vector3 hook = V(-2.62f, i == 2 ? 1.72f : 1.98f, i == 0 ? 3.1f : i == 1 ? 5.55f : 8.2f), home = hero.Bone(Puppet.Spine, V(0.14f, 0.12f, 0.36f));
                    p.Set(Puppet.Spine, 6, -34 * reach, 7 * reach, reach);
                    p.Set(Puppet.Head, -16, -30 * reach, 0, reach);
                    hero.Grab(true, () => t < a ? hook : Vector3.Lerp(hook, home, Ease(t, a, a + 0.16f)), Ease(t, a - 0.2f, a - 0.03f) * (1 - Ease(t, a + 0.17f, a + 0.26f)));
                }
                if (!At(a)) continue;
                Vector3 hit = V(-2.6f, 1.95f, takes[i] < 1 ? 3.1f : i == 1 ? 5.4f : 8.2f);
                s.Sound(i == 1 ? "hit/wood" : "loot", 0.9f, 1 + i * 0.12f);
                s.Sound("hero/swing", 0.5f, 1.3f);
                s.fx.Spikes(hit, new Color(1, 0.92f, 0.6f), 7, 0.12f, 0.42f, V(0, 0.3f, 1), 160, 0.035f, 0.2f);
                s.Tins(V(-2.55f, 1.05f, hit.z), V(1.6f, 1.4f, 2.4f), 4, 0.25f);
                s.trauma = Mathf.Max(s.trauma, 0.22f);
            }

            if (slide > 0)
            {
                // Heels forward, the back behind.
                p.rate = 30;
                p.Set(Puppet.Spine, -20, 12, 0, slide);
                p.Set(Puppet.Head, 14, 0, 0, slide);
                p.Leg(Puppet.LegL, -52 * slide, 14, -5);
                p.Leg(Puppet.LegR, -24 * slide, 46 * slide, 6);
                p.lift = -0.13f * slide;
                p.Set(Puppet.ArmL, -40, 0, -72, slide);
                p.Set(Puppet.ForeL, -24, 0, 0, slide);
                if (t < 2.95f && Every(0.03f)) s.fx.Smoke(at + V(0.05f, 0.08f, 0.35f), new Color(0.93f, 0.86f, 0.74f, 0.55f), 2, 0.18f, 0.24f, 0.5f, 0.35f);
            }
            if (At(Skid)) { s.Sound("hero/dash"); s.trauma = 0.25f; }
            if (t < Skid && Every(0.145f)) s.Sound("hero/step", 0.8f);
            foreach (Loot l in loot) Carry(l);
        }

        void Carry(Loot l)
        {
            float a = takes[l.take], fly = Ease(t, a, a + 0.24f);
            if (t < a) return;
            Transform spine = hero.puppet.bones[Puppet.Spine];
            // The bones are of the last step, the body has already moved.
            Vector3 hold = spine.TransformPoint(l.hold + V(0, 0.025f * Mathf.Sin(t * 21 + l.take * 2), 0));
            Vector3 at = Vector3.Lerp(l.hook, hold, fly) + V(0.2f, 0.42f, 0) * (4 * fly * (1 - fly) * 0.6f);
            l.t.SetPositionAndRotation(at, Quaternion.Slerp(l.hang, l.lie, fly) * Quaternion.Euler(0, 0, 360 * (1 - fly) * (l.take == 1 ? 0 : 1)));
        }
    }
}
