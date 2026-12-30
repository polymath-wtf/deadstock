using System;
using UnityEngine;
using static TD.Presentation.Cinematic.Cine;
using Random = UnityEngine.Random;

namespace TD.Presentation.Cinematic
{
    /// <summary>S06. One take in the grocery aisle: a swing, a dodge in slow motion with a hit after it, a smash and a low swing that ends it.</summary>
    public sealed class ShotBat : CineShot
    {
        const float First = 1, Chase = 3.62f, Smash = 4.42f, Golf = 4.95f, Stop = 0.07f;
        static readonly Vector3 stand = new Vector3(6.9f, 0, 18);

        CineActor hero, slow, runner, last;
        Transform bat, shelf;
        Action<bool> trace;

        public override void Defaults()
        {
            code = "S06";
            length = 6.5f;
            stills = new[] { 0, 65, 106, 155 };
            hand = 0.4f;
            aperture = 0.008f;
            keys = new[]
            {
                Cam(0, V(8.35f, 0.75f, 15.5f), V(7.1f, 0.95f, 18.9f), 26),
                Cam(1.1f, V(8.45f, 0.7f, 16), V(7.2f, 0.95f, 18.8f), 26),
                Cam(2.4f, V(9.5f, 0.62f, 17.9f), V(6.9f, 1.02f, 18.3f), 22),
                Cam(3.5f, V(9.4f, 0.6f, 18.7f), V(6.9f, 1, 17.6f), 22),
                Cam(4.3f, V(9.4f, 0.6f, 17.4f), V(6.9f, 0.95f, 16.95f), 21),
                Cam(4.65f, V(9.2f, 0.62f, 16.9f), V(6.9f, 0.92f, 16.95f), 21),
                Cam(5.05f, V(9.1f, 0.68f, 16.5f), V(6.9f, 0.95f, 17.05f), 22),
                Cam(5.7f, V(8.2f, 0.85f, 15.6f), V(7, 1.08f, 17.7f), 28),
                Cam(6.5f, V(7.7f, 0.95f, 15.2f), V(6.95f, 1.15f, 17.8f), 32),
            };
            sunAngles = V(62, 24, 0);
            sunPower = 2.6f;
            ambient = 0.95f;
            hidden = new[] { "Street", "Alley", "Long", "ShellLeft", "FrontLeft" };
        }

        protected override float Speed(float t)
        {
            foreach (float hit in new[] { First, Chase, Smash, Golf }) if (t >= hit && t < hit + Stop) return 0.06f;
            return Keys(t, 2.3f, 1, 2.45f, 0.25f, 3.45f, 0.25f, 3.58f, 1);
        }

        protected override void Setup()
        {
            hero = s.Actor("hero", Gait.Hero, 1);
            bat = s.Make("weapon/spiked_bat");
            HeroPose.InHand(hero, bat);
            trace = s.Trace(() => bat.TransformPoint(0, 0, 0.85f), new Color(1, 0.95f, 0.8f, 0.8f), 0.34f);
            slow = s.Zombie("Walking", 2);
            runner = s.Zombie("Runner", 3);
            last = s.Zombie("Walking", 6);
            slow.walls = V2(5.95f, 8.55f);
            runner.walls = V2(5.95f, 8.55f);
            slow.onWall = a =>
            {
                shelf = s.Nearest("shelf", a.Hips + V(0.6f, 0, 0));
                s.Tins(a.Hips + V(0.1f, 0.6f, 0), V(-2.6f, 1, -0.4f), 16);
                s.fx.Smoke(a.Hips, new Color(0.9f, 0.82f, 0.7f, 0.5f), 7, 0.5f, 0.7f, 0.8f, 0.4f);
                s.trauma = 0.55f;
                s.Sound("crash", 0.9f);
            };
            runner.onWall = a =>
            {
                s.Tins(a.Hips + V(-0.1f, 0.7f, 0), V(2.2f, 1, -0.6f), 10);
                s.Sound("wood_break", 0.8f);
            };
            s.Motes(V(7.1f, 1.8f, 18.5f), V(3, 3, 9), 240, 14);
        }

        static Vector2 V2(float a, float b) => new Vector2(a, b);

        protected override void Act()
        {
            Hero();
            Slow();
            Runner();
            Last();
            // The near shelf steps aside for the camera while it is out of the picture.
            if (At(1.6f)) foreach (Transform near in new[] { s.Nearest("shelf", V(9.3f, 0, 16)), s.Nearest("shelf", V(9.3f, 0, 19)) }) near.gameObject.SetActive(false);
            // The light from the hole in the roof.
            for (int i = 0; i < 3; i++)
            {
                Vector3 top = V(5.6f + i * 0.9f, 4.4f, 18.6f + i * 1.1f);
                s.fx.Beam(top, top + V(0.7f, -4.4f, 1.6f), new Color(1, 0.86f, 0.6f, 0.05f), 1.3f, true);
            }
            if (shelf != null) shelf.localRotation = Quaternion.Euler(0, shelf.localEulerAngles.y, Wobble(w - First - 0.2f, 24, 4) * 4);
            // Something big walks far away.
            if (t > 5.65f && Every(0.42f))
            {
                s.trauma = Mathf.Max(s.trauma, 0.32f);
                s.Sound("slam", 0.35f, 0.7f);
                for (int i = 0; i < 9; i++) s.fx.Smoke(V(Random.Range(5.6f, 8.6f), 4.2f, Random.Range(17, 23)), new Color(0.9f, 0.85f, 0.75f, 0.4f), 1, 0.2f, 0.25f, 1.2f, -1.6f);
            }
        }

        void Hero()
        {
            // He turns after the runner that flies over him and stays with his face to the street.
            float yaw = Keys(t, 1.5f, 8, 2, 0, 3.2f, 20, Chase, 172, 5.4f, 176, 6.2f, 184);
            Vector3 at = stand + V(0, 0, Keys(t, 0.5f, -0.25f, First, 0.25f, 1.7f, 0, 3.9f, 0, Smash, -0.35f, Golf, -0.42f, 5.7f, -0.2f));
            hero.Walk(at, yaw, dt);
            Puppet p = hero.puppet;
            HeroPose.Guard(p, 1 - Ease(t, 5.3f, 5.7f));
            float duck = Hump(t, 2.02f, 2.4f, 3.5f);
            if (t < 1.7f) HeroPose.Swing(p, t - First, 0.45f, 0.5f);
            else if (t < 3.3f && duck > 0)
            {
                p.rate = 20;
                p.Crouch(26 + 70 * duck, 20);
                p.Set(Puppet.Spine, 46 * duck, 30, 10, duck);
                p.Set(Puppet.Head, -30, -20, 0, duck);
                p.Set(Puppet.ArmL, -60, 24, -20, duck);
                p.Set(Puppet.ForeL, -80, 0, 0, duck);
                p.Set(Puppet.ArmR, 42, 0, 30, duck);
                p.Set(Puppet.ForeR, -16, 0, 0, duck);
                p.Set(Puppet.HandR, 118, 0, 0, duck);
            }
            else if (t < 4) HeroPose.Swing(p, t - Chase, 0.34f, 0.3f);
            else if (t < Smash + 0.24f) HeroPose.Smash(p, t - Smash, 0.36f, 0.8f);
            else if (t < 5.6f)
            {
                // Low and from the hip: the blow comes from the legs.
                HeroPose.Swing(p, t - Golf, 0.28f, 0.55f);
                float low = Hump(t, Golf - 0.26f, Golf - 0.08f, Golf + 0.16f);
                p.Crouch(24 + 34 * low, 18);
                p.Turn(Puppet.Spine, 20 * low, 0, 0);
            }
            bool both = t < 2 || (t > 3.4f && t < 5.4f);
            if (both) hero.Grab(true, () => bat.TransformPoint(0, 0, 0.13f), t < 2 ? 1 - Ease(t, 1.8f, 2) : 1 - Ease(t, 5.15f, 5.4f));
            float calm = Ease(t, 5.35f, 5.75f), hear = Ease(t, 5.75f, 6.25f);
            if (calm > 0)
            {
                // Two breaths with the head down. Then he hears the steps: the chin goes up, the eyes go along the aisle.
                float breath = Mathf.Sin((t - 5.3f) * 8) * 4 * (1 - 0.6f * hear);
                p.Set(Puppet.Spine, Mathf.Lerp(16, 1, hear) + breath, Mathf.Lerp(6, -4, hear), 0, calm);
                p.Set(Puppet.Head, Mathf.Lerp(20, -3, hear) - 0.5f * breath, Mathf.Lerp(4, -9, hear), 0, calm);
                p.Set(Puppet.ArmR, 4, 0, 14, calm);
                p.Set(Puppet.ForeR, -12, 0, 0, calm);
                p.Set(Puppet.HandR, 52, 0, 0, calm);
                p.Set(Puppet.ArmL, 2, 0, -14, calm);
                p.Set(Puppet.ForeL, -18, 0, 0, calm);
            }
            trace((t > First - 0.1f && t < First + 0.12f) || (t > Chase - 0.1f && t < Chase + 0.12f) || (t > Smash - 0.1f && t < Smash + 0.03f) || (t > Golf - 0.1f && t < Golf + 0.12f));
            if (At(First - 0.12f) || At(Chase - 0.12f) || At(Smash - 0.12f) || At(Golf - 0.12f)) s.Sound("hero/swing");
            if (At(2.2f)) s.Sound("hero/dash");
        }

        void Slow()
        {
            if (At(First))
            {
                s.Smack(slow.Bone(Puppet.Head), V(1, 0.3f, 0.6f), 1.1f);
                s.Sound("hit/flesh");
                slow.Hit();
                slow.Throw(V(6.4f, 3.2f, 2.6f), true, 520);
            }
            slow.Walk(Path(w, K(-0.5f, 7.6f, 21.4f), K(First, 7.35f, 19.35f)), 184, dt);
            if (slow.Thrown) return;
            float reach = Ease(t, 0.2f, 0.9f);
            slow.puppet.Arms(-78 - 14 * reach, 8, 6, -14 - 10 * reach);
            slow.puppet.Turn(Puppet.Spine, 10 * reach);
        }

        void Runner()
        {
            if (At(Chase))
            {
                s.Smack(runner.Hips, V(-0.3f, 0.2f, -1), 1.2f);
                s.Sound("hit/flesh");
                s.Sound("zombie/screech", 0.6f);
                runner.Hit();
                runner.Throw(V(-1.6f, 3.6f, -7.5f), false, 700, 1);
            }
            const float jump = 1.98f;
            float air = Line(w, jump, jump + 0.75f);
            Vector3 at = Path(w, K(0.8f, 7.6f, 28.6f), K(1.4f, 7.1f, 24.8f), K(jump, 6.95f, 21.1f), K(2.42f, 6.85f, 18.35f), K(2.72f, 6.85f, 16.8f));
            runner.Walk(at, 180, dt);
            if (runner.Thrown || air <= 0) { if (At(1.7f)) s.Sound("zombie/screech"); return; }
            Puppet p = runner.puppet;
            p.rate = 34;
            p.Set(Puppet.Spine, 6, Mathf.Sin(w * 9) * 8);
            p.Set(Puppet.Head, -52);
            p.Set(Puppet.ArmL, -158, 6, -14);
            p.Set(Puppet.ArmR, -140 + 30 * Line(w, 2.35f, 2.55f), -6, 10);
            p.Set(Puppet.ForeL, -16);
            p.Set(Puppet.ForeR, -24);
            p.Leg(Puppet.LegL, 14, 26, -6);
            p.Leg(Puppet.LegR, -20, 60, 6);
            float up = Mathf.Lerp(runner.HipHeight, 0, 0) + Hump(air, 0, 0.55f, 1.6f) * 0.98f;
            runner.Hang(at + V(0, up, 0), Quaternion.Euler(0, 180, 0) * Quaternion.Euler(Mathf.Lerp(20, 82, Ease(air, 0, 0.45f)), 0, 0));
        }

        void Last()
        {
            if (At(Smash))
            {
                s.Smack(last.Bone(Puppet.Head) + V(0, 0.15f, 0), Vector3.up, 1.3f);
                s.fx.Ring(new Vector2(last.pos.x, last.pos.z), 1.6f, new Color(1, 0.9f, 0.7f, 0.7f), 0.3f, 0.3f);
                s.Sound("slam");
                s.Sound("hit/flesh");
                last.Hit();
            }
            float since = t - Smash;
            last.squash = since < 0 ? 1 : Mathf.Lerp(1, 0.6f, Line(since, 0, 0.05f)) + 0.4f * Ease(since, 0.12f, 0.36f);
            if (At(Golf))
            {
                s.Smack(last.Bone(Puppet.Spine, V(0, 0.1f, 0.1f)), V(0.3f, 0.8f, -1), 1.3f);
                s.Sound("hit/flesh");
                s.Sound("zombie/die", 0.7f);
                last.Hit();
                last.Throw(V(-0.5f, 5, -6.5f), true, 640, 1);
            }
            last.Walk(Path(w, K(2.4f, 7.7f, 13.4f), K(3.4f, 7, 16.2f), K(4, 6.95f, 16.45f)), 0, dt);
            if (last.Thrown) return;
            last.puppet.Arms(-92, 6, 6, -20);
            if (since > 0) { last.puppet.rate = 40; last.puppet.Crouch(62, 20); last.puppet.Set(Puppet.Spine, 26, 0, 9 * Mathf.Sin(t * 14)); last.puppet.Arms(-20, 0, 50, -30); last.puppet.Set(Puppet.Head, 24, 0, 16 * Mathf.Sin(t * 11)); }
        }
    }
}
