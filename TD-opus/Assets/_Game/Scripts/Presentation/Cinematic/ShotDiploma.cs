using UnityEngine;
using static TD.Presentation.Cinematic.Cine;

namespace TD.Presentation.Cinematic
{
    /// <summary>S04. The joke: the turret has a short foot, the diploma is just as thick as the gap.</summary>
    public sealed class ShotDiploma : CineShot
    {
        /// <summary>Where the turret stands: S05 is filmed from behind it.</summary>
        public static readonly Vector3 Place = new Vector3(2.5f, 1.2f, 9.4f);
        /// <summary>The booklet under the near left foot.</summary>
        public static readonly Vector3 Under = Place + new Vector3(-0.27f, 0.024f, -0.23f);
        public static readonly Quaternion UnderTurn = Quaternion.Euler(0, 24, 0);

        const float Down = 0.2f, Free = 0.55f, Found = 1.72f, Push = 2.32f, Fixed = 2.6f;

        CineActor hero;
        CineTurret turret;
        Transform diploma;

        public override void Defaults()
        {
            code = "S04";
            length = 4.5f;
            stills = new[] { 0, 46, 62, 107 };
            hand = 0.25f;
            aperture = 0.014f;
            keys = new[]
            {
                Cam(0, V(1.72f, 1.36f, 6.75f), V(2.02f, 1.5f, 9.4f), 44),
                Cam(1.2f, V(1.95f, 1.36f, 6.75f), V(2.02f, 1.49f, 9.4f), 45),
                Cam(2, V(2.12f, 1.38f, 6.95f), V(2.02f, 1.47f, 9.2f), 47),
                Cam(2.7f, V(2.3f, 1.36f, 7.05f), V(2.06f, 1.45f, 9.3f), 48),
                Cam(3.4f, V(2.5f, 1.36f, 6.85f), V(2.02f, 1.5f, 9.4f), 45),
                Cam(4.5f, V(2.75f, 1.36f, 6.8f), V(2, 1.52f, 9.4f), 45),
            };
            sunAngles = V(42, 24, 0);
            sunPower = 2.2f;
            ambient = 0.95f;
            lampPower = 0.6f;
            hidden = new[] { "Street", "Alley", "Long", "Tools", "Bench" };
        }

        protected override void Setup()
        {
            hero = s.Actor("hero", Gait.Hero, 1);
            HeroPose.OnBack(hero, s.Make("weapon/spiked_bat"));
            turret = new CineTurret(s);
            diploma = s.Make("diploma");
            diploma.gameObject.SetActive(false);
            // A warm key from our side.
            s.Spot(V(0.6f, 2.7f, 6.6f), V(2, 1.35f, 9.4f), new Color(1, 0.88f, 0.7f), 16, 55, 7, false);
            s.Motes(V(2, 1.8f, 11), V(5, 2.4f, 5), 160, 12);
        }

        protected override void Act()
        {
            Turret();
            Hero();
            Diploma();
        }

        // Degrees it hangs over the lost foot. The hand of the hero stops the swing.
        float Lean => t < Free ? 0 : t < Push ? Mathf.Lerp(0, 9, Ease(t, Free, Free + 0.16f)) + 7 * Wobble(t - Free - 0.12f, 15, 2.1f) * (1 - Ease(t, 1.12f, 1.3f)) : 9 * (1 - Ease(t, Fixed - 0.1f, Fixed)) - 3 * Wobble(t - Fixed, 30, 9);

        void Turret()
        {
            Vector3 at = Place + V(-0.16f, 0.2f, 0) * (1 - Ease(t, -0.35f, Down));
            turret.Stand(at, 0, Lean);
            // Asleep at first. Then it hears something at the doors.
            float wake = Ease(t, 3.42f, 3.5f);
            turret.Look(wake > 0 ? V(0.4f, 1.6f, 0) : at + V(3, 0.5f, -1.4f), dt, wake > 0 ? 13 : 60);
            turret.Step(dt);
            if (At(Down)) { s.Sound("hit/wood", 0.6f); s.trauma = 0.12f; }
            if (At(Free + 0.16f)) s.Sound("hit/wood", 0.8f, 0.8f);
            if (At(3.42f)) s.Sound("tower/build", 0.7f, 1.3f);
            if (!At(Fixed)) return;
            s.Sound("skill/repair");
            s.fx.Sparks(Under + V(0, 0.03f, -0.1f), new Color(1, 0.8f, 0.4f), 8, 1.4f, 0.025f, 0.3f);
        }

        void Hero()
        {
            Puppet p = hero.puppet;
            float bow = Hump(t, 2.12f, 2.42f, 2.95f), proud = Ease(t, 2.92f, 3.2f), breath = proud * Mathf.Sin((t - 3) * 3.2f);
            hero.Walk(V(1.68f + 0.06f * bow, 0, 9.36f - 0.1f * bow), Keys(t, 1.5f, 98, 1.9f, 128, 2.2f, 104, 2.8f, 104, 3.2f, 134), dt);
            p.rate = 20;
            // Looks at the turret, at the pockets, at the booklet, at the gap.
            float slap = Mathf.Max(Hump(t, 0.98f, 1.1f, 1.22f), Hump(t, 1.24f, 1.36f, 1.48f));
            p.Crouch(8 + 46 * bow, 8);
            p.Set(Puppet.Spine, 12 * (1 - proud) + 22 * bow - 7 * proud - 2 * breath, 0, 0);
            p.Set(Puppet.Head, Keys(t, 0.5f, 10, 0.7f, -2, 1, 26, 1.5f, 26, 1.7f, 4, 2.1f, 10, 2.4f, 24, 2.9f, 6, 3.2f, -9), Keys(t, 1.62f, 0, 1.8f, 4, 2.08f, 4, 2.2f, -4, 3, 0, 3.8f, 6), bow * -12);
            p.Arms(-58, 0, 10, -36);

            // The left hand: on the pallet, away, back to stop the swing, then to the belt.
            Vector3 left = Keys3(turret.root.TransformPoint(-0.05f, 0.1f, 0.27f), hero.Bone(Puppet.Spine, V(-0.34f, 0.2f, 0.3f)), Hump(t, Free, Free + 0.18f, 1.05f));
            Vector3 belt(float side) => hero.Bone(Puppet.Hips, V(side * 0.25f, 0.1f, 0.03f));
            hero.Grab(true, () => Vector3.Lerp(left, belt(-1), Ease(t, Fixed + 0.1f, 3.1f)));

            // The right one: the pallet, two empty pockets, the chest, the booklet.
            Vector3 pallet = turret.root.TransformPoint(-0.16f, 0.1f, -0.27f), chest = hero.Bone(Puppet.Spine, V(0.12f, 0.28f, 0.2f));
            Vector3 hip = hero.Bone(Puppet.Hips, V(0.24f, -0.06f - 0.05f * slap, 0.1f)), rear = hero.Bone(Puppet.Hips, V(0.22f, 0.02f, -0.14f + 0.08f * (1 - slap)));
            Vector3 show = V(2.02f, 1.36f, 8.9f), gap = Under + V(-0.17f, 0.03f, -0.05f);
            Vector3 right = pallet;
            right = Vector3.Lerp(right, hero.Bone(Puppet.Spine, V(0.36f, 0.16f, 0.3f)), Ease(t, Free, Free + 0.18f));
            right = Vector3.Lerp(right, hip, Ease(t, 0.9f, 1.06f));
            right = Vector3.Lerp(right, rear, Ease(t, 1.2f, 1.32f));
            right = Vector3.Lerp(right, chest, Ease(t, 1.46f, 1.6f));
            right = Vector3.Lerp(right, show + V(-0.17f, -0.04f, 0.02f), Ease(t, 1.64f, 1.82f));
            right = Vector3.Lerp(right, gap + V(-0.2f, 0.02f, 0), Ease(t, 2.14f, Push));
            right = Vector3.Lerp(right, gap, Ease(t, Push, Fixed));
            right = Vector3.Lerp(right, belt(1), Ease(t, Fixed + 0.12f, 3.12f));
            hero.Grab(false, () => right);
            if (proud > 0)
            {
                p.Set(Puppet.HandL, 0, 60, 0, proud);
                p.Set(Puppet.HandR, 0, -60, 0, proud);
            }
            if (At(1.1f) || At(1.36f)) s.Sound("hero/step", 0.9f, 1.3f);
            if (At(3.1f)) s.Sound("loot", 0.6f);
            // He is proud to the last frame, only the ears of the viewer hear the horde.
            if (At(3.84f)) s.Sound("zombie/groan", 0.35f, 0.7f);
            // A drop on the temple while the turret swings.
            if (At(0.78f) || At(1)) s.fx.Drops(hero.Bone(Puppet.Head, V(0.1f, 0.3f, 0.05f)), new Color(0.6f, 0.88f, 1, 0.95f), 2, 1.3f, V(-0.4f, 1.2f, -0.5f), 0.07f);
        }

        static Vector3 Keys3(Vector3 a, Vector3 b, float k) => Vector3.Lerp(a, b, k);

        void Diploma()
        {
            if (At(1.62f)) { diploma.gameObject.SetActive(true); s.Sound("ui/open", 0.8f); }
            if (t < 1.62f) return;
            // The cover to us, then flat and under the foot.
            Quaternion face = Quaternion.LookRotation(Vector3.up, Vector3.back) * Quaternion.Euler(0, 5 * Mathf.Sin(t * 5), 0);
            Vector3 chest = hero.Bone(Puppet.Spine, V(0.1f, 0.3f, 0.2f)), show = V(2.02f, 1.38f, 8.88f), near = Under + V(-0.26f, 0.035f, -0.06f);
            Vector3 at = Vector3.Lerp(chest, show, Ease(t, 1.62f, 1.82f));
            at = Vector3.Lerp(at, near, Ease(t, 2.14f, Push));
            at = Vector3.Lerp(at, Under, Ease(t, Push, Fixed));
            diploma.SetPositionAndRotation(at, Quaternion.Slerp(face, UnderTurn, Ease(t, 2.12f, 2.3f)));
            diploma.localScale = V(1, 1 + 0.7f * Ease(t, 2.2f, 2.4f), 1) * Mathf.Lerp(0.5f, 1, Ease(t, 1.62f, 1.76f));
            if (At(Found + 0.14f)) { s.Sound("ui/star", 0.8f); s.fx.Spikes(show + V(0.13f, 0.09f, -0.05f), new Color(1, 0.92f, 0.6f), 6, 0.02f, 0.1f, V(0, 0, 0), 180, 0.009f, 0.3f); }
        }
    }
}
