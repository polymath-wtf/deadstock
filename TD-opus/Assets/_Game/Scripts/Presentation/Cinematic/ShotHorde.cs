using System.Collections.Generic;
using UnityEngine;
using static TD.Presentation.Cinematic.Cine;

namespace TD.Presentation.Cinematic
{
    /// <summary>S07. A wall of zombies in the aisle, an idea, a cart with two gas bottles. Ends where S08 begins.</summary>
    public sealed class ShotHorde : CineShot
    {
        const float X = -8.2f, Taped = 1.75f, Hop = 2.18f;

        CineActor hero, special;
        Transform bat, cart, gas, tape;
        readonly Transform[] bottles = new Transform[2];
        readonly List<(CineActor a, Vector3 at, float speed)> horde = new List<(CineActor, Vector3, float)>();

        public override void Defaults()
        {
            code = "S07";
            length = 2.5f;
            stills = new[] { 0, 36, 59 };
            hand = 0.45f;
            aperture = 0.007f;
            keys = new[]
            {
                Cam(0, V(-7.45f, 1.62f, 5.6f), V(-8.15f, 1.22f, 14), 33),
                Cam(0.8f, V(-7.3f, 1.55f, 5.9f), V(-8.15f, 1.16f, 14), 32),
                Cam(1.25f, V(-6.5f, 0.98f, 7.5f), V(-8.1f, 0.75f, 10.6f), 24),
                Cam(1.9f, V(-6.42f, 0.8f, 7.75f), V(-7.9f, 0.8f, 10.6f), 23),
                Cam(2.5f, V(-6.45f, 0.95f, 7.9f), V(-7.7f, 0.98f, 10.6f), 23),
            };
            sunAngles = V(40, 38, 0);
            ambient = 0.85f;
            lampPower = 0.6f;
            hidden = new[] { "Street", "Alley", "Fight" };
        }

        protected override void Setup()
        {
            hero = s.Actor("hero", Gait.Hero, 1);
            bat = s.Make("weapon/spiked_bat");
            HeroPose.InHand(hero, bat);
            cart = s.Make("cart", V(X, 0, 10));
            gas = s.Make("cart_gas", V(X, 0, 10));
            gas.gameObject.SetActive(false);
            gas.Find("FireL").localScale = gas.Find("FireR").localScale = Vector3.one * 0.001f;
            for (int i = 0; i < 2; i++) bottles[i] = s.Make("gas", V(-9.75f, 0, 10.9f + i * 0.45f), 90);
            tape = s.Make("tape");
            tape.gameObject.SetActive(false);
            horde.Clear();
            string[] kinds = { "Walking", "Walking", "Runner", "Walking", "Tank", "Walking", "Runner", "Walking", "Walking", "Special", "Walking", "Tank", "Walking", "Runner", "Walking", "Walking" };
            for (int i = 0; i < kinds.Length; i++)
            {
                int row = i / 4, column = i % 4;
                Add(kinds[i], 30 + i, V(-9.5f + column * 0.86f + (row % 2) * 0.24f, 0, 14.5f + row * 1.3f + (column * 7 % 3) * 0.35f));
            }
            special = horde[9].a;
            Add("Boss", 60, V(-7.6f, 0, 21.4f));
        }

        void Add(string kind, int seed, Vector3 at) => horde.Add((s.Zombie(kind, seed), at, kind == "Runner" ? 0.7f : 0.55f));

        protected override void Act()
        {
            foreach ((CineActor a, Vector3 at, float speed) in horde)
            {
                float phase = at.x * 3 + at.z;
                a.Walk(at - V(-0.05f * Mathf.Sin(t * 3 + phase), 0, t * speed), 180, dt);
                a.puppet.Arms(-84 + 10 * Mathf.Sin(t * 5 + phase), 5, 12, -18);
                a.puppet.Turn(Puppet.Spine, 6, 7 * Mathf.Sin(t * 4 + phase), 0);
            }
            if (At(0.05f)) { s.Sound("zombie/roar"); s.Sound("boss_wave", 0.6f); }
            // Heavy steps.
            if (Every(0.42f)) { s.trauma = Mathf.Max(s.trauma, 0.2f); s.Sound("slam", 0.35f, 0.7f); }
            if (Every(0.12f))
            {
                Vector3 p = special.Bone(Puppet.Spine, V(0, 0.3f, 0));
                s.fx.Lightning(p, p + Random.insideUnitSphere * 0.7f, new Color(0.6f, 0.9f, 1, 1), 0.05f, 0.1f);
            }
            Cart();
            Hero();
        }

        void Cart()
        {
            Vector3 at = Path(t, K(1.9f, X, 10), K(2.05f, X, 10), K(2.5f, X, 10.15f), K(2.9f, X, 11.7f));
            float jolt = Wobble(t - 1, 32, 9) + Wobble(t - 1.3f, 32, 9) + Wobble(t - Taped, 34, 9) + Wobble(t - 2.02f, 34, 9);
            foreach (Transform c in new[] { cart, gas }) c.SetPositionAndRotation(at + V(0, 0.02f * Mathf.Abs(jolt), 0), Quaternion.Euler(0, 0, 2.6f * jolt));
            for (int i = 0; i < 2; i++)
            {
                float take = 0.74f + i * 0.31f, land = 1 + i * 0.3f, side = i == 0 ? -1 : 1;
                Vector3 there = cart.TransformPoint(V(side * 0.43f, 0.27f, -0.42f));
                Quaternion lies = Quaternion.Euler(90, 0, 0);
                if (t >= take && t < land + 0.02f)
                {
                    float fly = Line(t, take, land);
                    bottles[i].SetPositionAndRotation(Vector3.Lerp(V(-9.7f, 0.5f, 10.7f + i * 0.4f), there, fly) + V(0, 4 * fly * (1 - fly) * (0.75f + 0.45f * i), 0), Quaternion.Slerp(Quaternion.Euler(0, 90, 0), lies, fly) * Quaternion.Euler(360 * (1 - fly), 0, 0));
                }
                else if (t >= land) bottles[i].SetPositionAndRotation(there, lies);
                if (!At(land)) continue;
                s.Smack(cart.TransformPoint(V(side * 0.45f, 0.4f, 0)), V(0, 1, 0), 0.6f);
                s.Sound("hit/metal", 1, 0.85f + i * 0.15f);
            }
            // The tape runs around and around, then everything holds.
            float wind = Line(t, 1.4f, Taped);
            tape.gameObject.SetActive(wind > 0 && wind < 1);
            Vector3 Round(float k) { float a = k * 6.28f * 2.5f; return cart.TransformPoint(V(Mathf.Cos(a) * 0.72f, 0.42f + Mathf.Sin(a) * 0.34f, 0.32f - 0.7f * k)); }
            if (wind > 0 && wind < 1)
            {
                tape.SetPositionAndRotation(Round(wind), Quaternion.Euler(0, 0, wind * 900));
                for (int i = 0; i < 20; i++)
                {
                    float a = wind * i / 20, b = wind * (i + 1) / 20;
                    s.fx.Beam(Round(a), Round(b), new Color(0.78f, 0.8f, 0.84f, 1), 0.07f, false);
                }
            }
            if (At(1.4f)) s.Sound("hero/swing", 0.7f, 0.8f);
            if (At(Taped))
            {
                cart.gameObject.SetActive(false);
                foreach (Transform b in bottles) b.gameObject.SetActive(false);
                gas.gameObject.SetActive(true);
                s.Smack(gas.TransformPoint(V(0.3f, 0.5f, 0)), V(0, 1, 0), 0.55f);
                s.Sound("tower/upgrade");
            }
            if (At(2.02f)) { s.Smack(gas.TransformPoint(V(0.4f, 0.4f, -0.7f)), V(0.3f, 0.4f, -1), 0.2f); s.Sound("gas"); s.Sound("hit/metal", 0.8f, 1.2f); }
            if (t < 2.02f) return;
            foreach (float side in new[] { -0.43f, 0.43f })
            {
                Vector3 valve = gas.TransformPoint(V(side, 0.27f, -0.72f));
                if (Every(0.016f)) s.fx.Smoke(valve + V(0, 0, -0.1f), new Color(0.95f, 0.97f, 1, 0.55f), 1, 0.08f, 0.13f, 0.3f, 0.1f);
                if (t > 2.3f && Every(0.03f)) s.fx.Sparks(valve, new Color(1, 0.7f, 0.25f), 2, 2.5f, 0.012f, 0.3f, V(0, 0.8f, -3));
                if (t > 2.42f) s.fx.Now(FxShape.Dot, valve + V(0, 0, -0.15f), new Color(1, 0.6f, 0.2f, 0.7f), 0.5f);
            }
        }

        void Hero()
        {
            Puppet p = hero.puppet;
            if (At(0.52f)) { HeroPose.OnBack(hero, bat); s.Sound("hero/swing", 0.6f, 0.9f); }
            if (t >= Hop)
            {
                // The same jump on the board as at the start of S08.
                float late = t - 2.5f, hop = Ease(late, -0.32f, -0.02f);
                Vector3 seat = gas.TransformPoint(V(0, 0.17f, -0.72f));
                hero.Walk(Vector3.Lerp(seat + V(0.1f, -0.17f, -0.55f), seat, hop) + V(0, Hump(late, -0.32f, -0.16f, 0) * 0.3f, 0), 0, dt);
                HeroPose.Ride(p, 34 + 26 * Hump(late, -0.05f, 0.1f, 0.5f), 26 + 14 * Hump(late, 0, 0.15f, 0.7f), 10);
                hero.Grab(true, () => gas.TransformPoint(V(-0.2f, 1.13f, -0.6f)), Ease(t, Hop, Hop + 0.1f));
                hero.Grab(false, () => gas.TransformPoint(V(0.2f, 1.13f, -0.6f)), Ease(t, Hop, Hop + 0.1f));
                return;
            }
            Vector3 at = Path(t, K(-0.5f, -8.6f, 7.7f), K(0.05f, -8.55f, 8.35f), K(0.3f, -8.6f, 8.1f), K(0.5f, -8.7f, 8.2f), K(0.74f, -9.25f, 9.6f), K(1.36f, -9.2f, 9.75f), K(1.8f, -8.9f, 9.1f), K(2, -8.2f, 8.75f), K(Hop, X + 0.1f, 8.75f));
            hero.Walk(at, Keys(t, 0.3f, 6, 0.5f, -12, 0.74f, 14, 1, 60, 1.36f, 62, 1.8f, 100, 2, 14, Hop, 0), dt);
            // Oh. Shoulders fall, then a look to the left: bottles!
            float shock = Hump(t, 0.06f, 0.2f, 0.6f);
            p.rate = 24;
            p.Set(Puppet.Spine, -16, 0, 0, shock);
            p.Arms(-26, 0, 34, -40, shock);
            p.Set(Puppet.Head, -6, -52 * Hump(t, 0.34f, 0.44f, 0.72f), 0, Mathf.Max(shock, Hump(t, 0.34f, 0.44f, 0.72f)));
            // Each bottle goes from the shelf over the shoulder to the cart.
            for (int i = 0; i < 2; i++)
            {
                float take = 0.74f + i * 0.31f, grab = Hump(t, take - 0.14f, take, take + 0.24f);
                if (grab <= 0) continue;
                p.Set(Puppet.Spine, 12, Mathf.Lerp(-40, 40, Ease(t, take, take + 0.14f)), 0, grab);
                p.Arms(Mathf.Lerp(-40, -120, Ease(t, take, take + 0.12f)), 0, 10, -26, grab);
            }
            float wrap = Hump(t, 1.38f, 1.48f, 1.82f);
            if (wrap > 0)
            {
                p.Crouch(40 * wrap, 12);
                p.Set(Puppet.Spine, 40, 0, 0, wrap);
                hero.Grab(true, () => tape.position, wrap);
                hero.Grab(false, () => cart.TransformPoint(V(-0.3f, 0.7f, -0.3f)), wrap);
            }
            float slap = Hump(t, 1.86f, 2.02f, 2.16f);
            if (slap <= 0) return;
            p.Set(Puppet.Spine, 30, 0, 0, slap);
            hero.Grab(false, () => gas.TransformPoint(V(0.42f, 0.42f + 0.6f * (1 - Line(t, 1.95f, 2.02f)), -0.7f)), slap);
        }
    }
}
