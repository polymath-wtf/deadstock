using System.Collections.Generic;
using UnityEngine;
using static TD.Presentation.Cinematic.Cine;
using Random = UnityEngine.Random;

namespace TD.Presentation.Cinematic
{
    /// <summary>S08. The gas cart rams the horde: two riders on its nose, a jump in slow motion, a blast and three shelves like dominoes.</summary>
    public sealed class ShotRam : CineShot
    {
        const float Jump = 2.5f, Blast = 3.3f;
        const float X = -8.2f;

        sealed class Victim { public CineActor a; public float at; public Vector3 from, push; public bool back; }

        CineActor hero, boss;
        Transform cart, bat, fireL, fireR;
        readonly CineActor[] riders = new CineActor[2];
        readonly List<Victim> crowd = new List<Victim>();
        readonly List<CineActor> tail = new List<CineActor>();
        readonly Transform[] dominoes = new Transform[3];
        Light jets, blaze, face;

        public override void Defaults()
        {
            code = "S08";
            length = 5;
            stills = new[] { 0, 36, 82, 119 };
            hand = 0.5f;
            aperture = 0.006f;
            // The camera rides behind the cart on its right side, so the nose of the cart points to the right of the picture.
            keys = new[]
            {
                Cam(0, V(-6.45f, 0.95f, 7.9f), V(-7.7f, 0.98f, 10.6f), 23),
                Cam(0.7f, V(-6.4f, 0.9f, 11.2f), V(-7.65f, 0.95f, 13.9f), 23),
                Cam(1.5f, V(-6.4f, 0.86f, 17.1f), V(-7.6f, 0.95f, 19.8f), 23),
                Cam(2.3f, V(-6.5f, 0.8f, 22.2f), V(-7.8f, 1, 25.2f), 23),
                Cam(3.1f, V(-6.8f, 0.7f, 23.8f), V(-8.2f, 1.1f, 27.6f), 22),
                Cam(4, V(-7.2f, 0.68f, 24.5f), V(-8.2f, 1.35f, 28), 22),
                Cam(4.7f, V(-7.75f, 0.78f, 25.3f), V(-8.45f, 1.22f, 28), 24),
                Cam(5, V(-7.8f, 0.8f, 25.4f), V(-8.45f, 1.22f, 28), 24),
            };
            sunAngles = V(40, 38, 0);
            ambient = 0.85f;
            lampPower = 0.6f;
            hidden = new[] { "Street", "Alley", "Fight" };
        }

        protected override float Speed(float t) => Keys(t, 2.42f, 1, 2.55f, 0.35f, 3.05f, 0.35f, 3.18f, 1);

        Vector3 CartAt(float w) => Path(w, K(-0.5f, X, 10), K(0, X, 10.15f), K(0.4f, X, 11.7f), K(1, X, 15.9f), K(1.7f, X, 20.9f), K(2.5f, X, 26.2f), K(2.93f, X, 30));

        protected override void Setup()
        {
            crowd.Clear();
            cart = s.Make("cart_gas", CartAt(-0.5f));
            fireL = cart.Find("FireL");
            fireR = cart.Find("FireR");
            hero = s.Actor("hero", Gait.Hero, 1);
            bat = s.Make("weapon/spiked_bat");
            HeroPose.OnBack(hero, bat);
            for (int i = 0; i < 2; i++) riders[i] = s.Zombie("Walking", 2 + i * 3);
            Add("Runner", 4, 1.2f, -0.95f, V(-6, 4.2f, 4.5f), true);
            Add("Tank", 5, 1.4f, 0.95f, V(3.2f, 4.2f, 11), true);
            Add("Walking", 6, 0.95f, -1.1f, V(-4.5f, 4.6f, 6), true);
            Add("Walking", 7, 1.1f, 1.0f, V(-4.4f, 5.4f, 9), true);
            Add("Special", 8, 1.95f, -0.8f, V(-4, 5.2f, 9.5f), true);
            Add("Walking", 9, 2.1f, 0.8f, V(3.2f, 5.5f, 9), false);
            Add("Runner", 10, 2.3f, -0.2f, V(-0.6f, 7, 7), true);
            // The crowd between them, so the aisle is as full as at the end of S07.
            for (int i = 0; i < 10; i++)
            {
                float side = i % 2 == 0 ? 1 : -1;
                Add(i == 3 || i == 6 ? "Runner" : "Walking", 40 + i, 0.55f + i * 0.17f, side * (0.95f + 0.12f * (i % 3)), V(side * (2.6f + i % 3), 4.4f + i % 4 * 0.6f, 8 + i % 3 * 1.5f), i % 3 != 0);
            }
            // The rest of the horde waits at the end: two for the nose of the cart, the others for the blast.
            Add("Walking", 12, 2.62f, 0.1f, V(-3, 6, 7), true);
            Add("Walking", 13, 2.8f, -0.3f, V(3, 6.5f, 5), false);
            tail.Clear();
            for (int i = 0; i < 6; i++)
            {
                CineActor a = s.Zombie(i == 1 ? "Tank" : i == 4 ? "Runner" : "Walking", 20 + i);
                a.walls = new Vector2(-9.8f, -6.2f);
                tail.Add(a);
            }
            boss = s.Zombie("Boss", 11);
            boss.walls = new Vector2(-9, -5.6f);
            for (int i = 0; i < 3; i++) dominoes[i] = s.Find("domino" + (i + 1));
            jets = Point(new Color(1, 0.55f, 0.2f), 5);
            // A soft light from our side, so the face is not a black hole against the fire.
            face = Point(new Color(1, 0.86f, 0.7f), 5);
            face.transform.position = V(-7.4f, 1.9f, 25.3f);
            blaze = Point(new Color(1, 0.5f, 0.18f), 16);
        }

        Light Point(Color c, float range)
        {
            var l = new GameObject("Fire light").AddComponent<Light>();
            l.transform.SetParent(s.root, false);
            l.color = c;
            l.range = range;
            l.intensity = 0;
            return l;
        }

        void Add(string kind, int seed, float at, float side, Vector3 push, bool back)
        {
            CineActor a = s.Zombie(kind, seed);
            a.walls = new Vector2(-9.8f, -6.2f);
            a.onWall = b =>
            {
                s.Smack(b.Hips, V(-Mathf.Sign(b.vel.x), 0.3f, 0), 0.9f);
                s.Sound(b.Hips.x < X ? "hit/metal" : "wood_break", 0.9f);
                if (b.Hips.x > X) s.Tins(b.Hips + V(0.2f, 0.4f, 0), V(-2, 1, 3), 8);
                else s.fx.Shards(b.Hips, new Color(0.8f, 0.95f, 1, 0.9f), 16, 4, V(3, 2, 2), 0.09f);
            };
            crowd.Add(new Victim { a = a, at = at, from = CartAt(at) + V(side, 0, 0.75f), push = push, back = back });
        }

        protected override void Act()
        {
            Cart();
            Hero();
            Riders();
            foreach (Victim v in crowd) Hit(v);
            Tail();
            Explosion();
            Dominoes();
        }

        void Cart()
        {
            float roar = Ease(w, 0, 0.25f), after = t - Blast;
            Vector3 at = CartAt(w);
            float rattle = roar * 0.012f;
            cart.SetPositionAndRotation(at + V(Noise(w * 17, 1) * rattle, Mathf.Abs(Noise(w * 19, 2)) * rattle, 0), Quaternion.Euler(-5 * Hump(w, 0, 0.2f, 0.8f), (17 + Noise(w * 2.2f, 3) * 9) * Hump(w, 0.05f, 0.5f, 2.9f), Noise(w * 13, 4) * 1.4f * roar));
            cart.gameObject.SetActive(after < 0);
            float flicker = 0.85f + 0.3f * Mathf.PerlinNoise(w * 23, 3);
            fireL.localScale = fireR.localScale = new Vector3(1, 1, roar * flicker) + new Vector3(0.001f, 0.001f, 0.001f);
            jets.transform.position = at + V(0.2f, 0.25f, -2.1f);
            jets.intensity = after < 0 ? 3.4f * roar * flicker : 0;
            if (At(-0.02f)) { s.Sound("skill/rocket_cart"); s.Sound("fire"); s.trauma = 0.4f; }
            if (after >= 0 || roar <= 0) return;
            foreach (Transform f in new[] { fireL, fireR })
            {
                if (Every(0.016f))
                {
                    Vector3 tail = f.TransformPoint(0, 0, -0.5f);
                    s.fx.Glow(tail, new Color(1, 0.55f, 0.15f, 0.8f), 0.5f, 0.09f);
                    s.fx.Smoke(tail, new Color(1, 0.5f, 0.1f, 0.9f), 1, 0.06f, 0.2f, 0.16f, 0.2f);
                    s.fx.Smoke(tail - cart.forward * 0.5f, new Color(0.35f, 0.24f, 0.22f, 0.3f), 1, 0.1f, 0.3f, 0.4f, 0.5f);
                }
                if (Every(0.03f)) s.fx.Sparks(f.position + V(0, -0.2f, 0), new Color(1, 0.7f, 0.25f), 2, 4, 0.04f, 0.35f, V(0, 1.5f, -5));
            }
            s.trauma = Mathf.Max(s.trauma, 0.24f * roar);
        }

        void Hero()
        {
            Puppet p = hero.puppet;
            float push = 2.5f, land = push + 0.36f, away = w - push;
            if (away < 0)
            {
                // Both boots land on the board, then he sinks behind the handle.
                float hop = Ease(t, -0.32f, -0.02f);
                Vector3 seat = cart.TransformPoint(V(0, 0.17f, -0.72f));
                hero.Walk(Vector3.Lerp(seat + V(0.1f, -0.17f, -0.55f), seat, hop) + V(0, Hump(t, -0.32f, -0.16f, 0) * 0.3f, 0), 0, dt);
                float deep = 34 + 26 * Hump(t, -0.05f, 0.1f, 0.5f) + 10 * Noise(w * 5, 6) + 34 * Ease(t, 2.28f, 2.46f);
                HeroPose.Ride(p, deep, 26 + 14 * Hump(t, 0, 0.15f, 0.7f), 10);
                Transform c = cart;
                hero.Grab(true, () => c.TransformPoint(V(-0.2f, 1.13f, -0.6f)));
                hero.Grab(false, () => c.TransformPoint(V(0.2f, 1.13f, -0.6f)));
                return;
            }
            if (AtWorld(push)) { s.Sound("hero/dash"); s.fx.Smoke(cart.position + V(0, 0.3f, -0.8f), new Color(0.8f, 0.75f, 0.7f, 0.5f), 5, 0.3f, 0.4f, 0.5f, 0.3f); }
            Vector3 way = Path(w, K(push, X, 25.5f), K(land, -9, 26.7f), K(land + 0.4f, -9.05f, 27.3f), K(land + 0.75f, -9, 27.4f));
            if (w < land + 0.42f)
            {
                hero.Walk(way, -20, dt);
                float roll = Ease(w, land - 0.04f, land + 0.42f), air = Line(away, 0, 0.36f), y = Mathf.Lerp(0.95f, 0.42f, air) + 0.55f * 4 * air * (1 - air);
                if (roll <= 0)
                {
                    p.rate = 30;
                    p.floating = true;
                    p.Set(Puppet.Spine, 24, 20);
                    p.Set(Puppet.Head, -10, 30);
                    p.Arms(-70, 0, 60, -20);
                    p.Leg(Puppet.LegL, -58, 74, -12);
                    p.Leg(Puppet.LegR, 26, 40, 12);
                }
                else HeroPose.Ball(p);
                hero.Hang(way + V(0, y, 0), Quaternion.Euler(0, -20, 0) * Quaternion.Euler(Mathf.Lerp(18 * air, 360, roll), 0, -14 * (1 - roll)));
                if (AtWorld(land)) { s.Sound("hero/step", 1); s.fx.Smoke(way, new Color(0.85f, 0.78f, 0.7f, 0.6f), 8, 0.4f, 0.5f, 0.6f, 0.4f); }
                return;
            }
            // Gets up against the fire: from a knee to the full height, a look over the shoulder to us.
            float up = Ease(t, 3.95f, 4.55f), turn = Ease(t, 4.15f, 4.75f), fix = Ease(t, 4.5f, 4.72f);
            hero.Walk(way, Mathf.Lerp(-20, 158, turn), dt);
            p.rate = 14;
            p.Crouch(74 * (1 - up) + 6, 10);
            p.Set(Puppet.Spine, Mathf.Lerp(42, 4, up), 0, 0);
            p.Set(Puppet.Head, Mathf.Lerp(18, -4, up), 14 * turn);
            p.Set(Puppet.ArmL, Mathf.Lerp(-58, -14, up), 10, -12);
            p.Set(Puppet.ForeL, -36);
            p.Set(Puppet.ArmR, Mathf.Lerp(-40, -4, up), 0, 16);
            p.Set(Puppet.ForeR, -26);
            if (fix > 0) hero.Grab(false, () => hero.Bone(Puppet.Head, V(0.13f, 0.27f, 0.16f)), fix);
            if (t > 3.9f && Every(0.05f)) s.fx.Smoke(hero.Bone(Puppet.Head, V(0, 0.4f, -0.05f)), new Color(0.3f, 0.28f, 0.28f, 0.4f), 1, 0.05f, 0.14f, 0.6f, 0.9f);
        }

        void Riders()
        {
            for (int i = 0; i < 2; i++)
            {
                CineActor a = riders[i];
                float hit = 0.6f + i * 0.3f, side = i == 0 ? -0.2f : 0.36f;
                Vector3 meet = CartAt(hit) + V(side * 1.2f, 0, 1.15f);
                if (AtWorld(hit))
                {
                    s.Smack(meet + V(0, 1, -0.2f), V(0, 0.4f, 1), 1);
                    s.Sound("hit/flesh");
                    s.Sound(i == 0 ? "zombie/groan" : "zombie/growl", 0.8f);
                    a.Hit();
                }
                if (t >= Blast)
                {
                    if (At(Blast)) a.Throw(V(i == 0 ? -2.6f : 3, 7.2f + i, -4.6f - i), i == 0, 620, 1);
                    a.Walk(meet, 180, dt);
                    continue;
                }
                a.Walk(w < hit ? meet + V(0, 0, (hit - w) * 1.2f) : meet, 180, dt);
                Puppet p = a.puppet;
                if (w < hit) { p.Arms(-92, 6, 8, -16); continue; }
                float fold = Ease(w, hit, hit + 0.12f), kick = Mathf.Sin(w * 19 + i * 2);
                p.rate = 34;
                p.Set(Puppet.Spine, 34 + kick * 3, i == 0 ? 10 : -8, kick * 3);
                p.Set(Puppet.Head, -58 + kick * 6, i == 0 ? -14 : 16, kick * 7);
                p.Set(Puppet.ArmL, -118 + kick * 5, 0, -26);
                p.Set(Puppet.ArmR, -112 - kick * 5, 0, 24);
                p.Set(Puppet.ForeL, -22);
                p.Set(Puppet.ForeR, -26);
                p.Leg(Puppet.LegL, 12 + kick * 9, 16, -8);
                p.Leg(Puppet.LegR, 4 - kick * 9, 24, 8);
                a.Hang(cart.TransformPoint(V(side, Mathf.Lerp(0.72f, 0.78f, fold), 0.98f)), Quaternion.Euler(0, 180 + side * 24, 0) * Quaternion.Euler(Mathf.Lerp(0, 40, fold), 0, 0));
                if (Every(0.05f)) s.fx.Smoke(a.Bone(Puppet.FootR), new Color(0.85f, 0.78f, 0.7f, 0.4f), 1, 0.1f, 0.25f, 0.4f, 0.2f);
            }
        }

        void Hit(Victim v)
        {
            if (AtWorld(v.at))
            {
                s.Smack(v.from + V(0, 0.9f, 0), v.push.normalized, 1);
                s.Sound("hit/flesh", 0.8f);
                v.a.Hit();
                v.a.Throw(v.push, v.back, 560, v.back ? 0 : 1);
            }
            v.a.Walk(v.from + V(0, 0, (v.at - w) * 1.1f), 180, dt);
            if (!v.a.Thrown) v.a.puppet.Arms(-88, 6, 10, -20);
        }

        void Tail()
        {
            for (int i = 0; i < tail.Count; i++)
            {
                CineActor a = tail[i];
                float side = i % 2 == 0 ? -1 : 1;
                Vector3 at = V(X + side * (1.15f + 0.35f * (i / 2 % 2)), 0, 28.6f + i * 0.42f - 0.55f * w);
                if (At(Blast + 0.03f)) { a.Throw(i == 1 ? V(1.5f, 4.5f, 5) : V(side * 2.4f, 6 + i % 3, -4 + i % 3 * 2.2f), i % 2 == 0, 600, 1); }
                a.Walk(at, 180 + side * 8, dt);
                if (!a.Thrown) a.puppet.Arms(-84 + 8 * Mathf.Sin(w * 5 + i), 6, 10, -20);
            }
        }

        void Explosion()
        {
            float after = t - Blast;
            Vector3 p = V(X, 1.1f, 30.6f);
            if (At(Blast))
            {
                s.trauma = 1;
                s.Sound("boom");
                s.Sound("crash");
                s.Fireball(p, 1.9f);
                s.fx.Spikes(p, new Color(1, 0.95f, 0.75f), 22, 1.2f, 5.5f, V(0, 0.3f, -1), 220, 0.22f, 0.3f);
                s.fx.Sparks(p, new Color(1, 0.72f, 0.3f), 90, 13, 0.1f, 1.1f, V(0, 3, -4));
                s.fx.Ring(new Vector2(X, 30.4f), 7, new Color(1, 0.75f, 0.4f, 0.8f), 0.5f, 0.6f);
                s.fx.Chunks(p, new Color(0.42f, 0.27f, 0.16f), 34, 0.14f, 9, V(0, 5, -5));
                s.fx.Chunks(p, new Color(0.6f, 0.62f, 0.66f), 24, 0.09f, 10, V(0, 5, -6));
                for (int i = 0; i < 9; i++)
                {
                    Transform part = s.Make(i == 0 ? "wheel" : i % 3 == 0 ? "planks" : i % 3 == 1 ? "crate" : "can", p + Random.insideUnitSphere * 0.5f);
                    if (i % 3 == 1) part.localScale *= 0.5f;
                    s.Toss(part, i == 0 ? V(0.6f, 4.4f, -7.5f) : V(Random.Range(-3f, 3), Random.Range(4f, 8), Random.Range(-7f, -2)), Random.Range(300, 900), i == 0 ? 0.09f : 0.08f);
                }
            }
            if (At(Blast + 0.14f)) s.Fireball(p + V(-0.7f, 1.3f, -0.3f), 1.3f);
            if (At(Blast + 0.24f)) s.Fireball(p + V(0.9f, 0.9f, 0.4f), 1.4f);
            blaze.transform.position = p + V(0, 1.6f, -0.8f);
            blaze.intensity = after < 0 ? 0 : (60 * Mathf.Exp(-after * 5) + 16) * (0.85f + 0.3f * Mathf.PerlinNoise(t * 11, 5));
            if (At(Blast + 0.42f)) s.fx.Smoke(p + V(0, 1.6f, 0), new Color(0.17f, 0.12f, 0.12f, 0.75f), 14, 1.9f, 1.7f, 1.7f, 0.9f);
            face.intensity = 7 * Ease(t, 3.9f, 4.5f);
            if (after < 0.1f) return;
            if (Every(0.02f))
            {
                float x = X + Random.Range(-1.6f, 1.6f), z = Random.Range(30.6f, 34.5f);
                s.fx.Fire(V(x, 0.3f + Random.value * 1.1f, z), 2, 0.2f, 0.75f, 0.5f);
            }
            if (Every(0.07f)) s.fx.Smoke(V(X + Random.Range(-1.8f, 1.8f), 3.4f, Random.Range(29.5f, 34)), new Color(0.13f, 0.1f, 0.11f, 0.6f), 1, 0.4f, 1.3f, 1.4f, 0.5f);
            if (Every(0.06f)) s.fx.Sparks(V(X + Random.Range(-2, 2f), 0.8f, 31), new Color(1, 0.65f, 0.25f), 2, 1.5f, 0.05f, 1.4f, V(0, 2.4f, -0.8f));
        }

        static float Drop(float t, float a, float b, float from, float to)
        {
            float k = Line(t, a, b);
            return Mathf.Lerp(from, to, k * k);
        }

        void Dominoes()
        {
            float[] angles =
            {
                Drop(t, Blast, 3.62f, 0, 48) + Drop(t, 3.75f, 4.35f, 0, 20),
                Drop(t, 3.6f, 3.98f, 0, 42) + Drop(t, 4.05f, 4.5f, 0, 32),
                Drop(t, 3.96f, 4.42f, 0, 86),
            };
            for (int i = 0; i < 3; i++) dominoes[i].localRotation = Quaternion.Euler(angles[i], 0, 0);
            for (int i = 0; i < 3; i++)
                if (At(i == 0 ? 3.62f : i == 1 ? 3.98f : 4.42f))
                {
                    s.trauma = Mathf.Max(s.trauma, 0.7f);
                    s.Sound(i == 2 ? "slam" : "wood_break");
                    s.Tins(V(X, 1.8f, 32.6f + i * 2), V(0, 2, -2.5f), 14, 1);
                    s.fx.Smoke(V(X, 0.4f, 33 + i * 2), new Color(0.75f, 0.62f, 0.5f, 0.6f), 12, 1.6f, 1.3f, 1.3f, 0.8f);
                }
            // The Director stands beside the first shelf and meets the blast with his chest.
            if (At(1.7f)) s.Sound("boss_wave", 0.6f);
            if (At(Blast + 0.04f)) { boss.Hit(); boss.Throw(V(0.2f, 5.4f, 1.8f), true, 300); }
            boss.Walk(V(-6.2f, 0, 31.5f - 0.35f * w), 186, dt);
            if (boss.Thrown) return;
            float roar = Ease(t, 1.6f, 1.9f);
            boss.puppet.Arms(-30 * roar, 0, 20 + 65 * roar, -30);
            boss.puppet.Set(Puppet.Spine, -16, 0, 0, roar);
            boss.puppet.Set(Puppet.Head, -36, 0, 0, roar);
        }
    }
}
