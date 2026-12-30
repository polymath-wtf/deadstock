using UnityEngine;
using static TD.Presentation.Cinematic.Cine;
using Random = UnityEngine.Random;

namespace TD.Presentation.Cinematic
{
    /// <summary>S01. A sunny street, two bites behind the back of the hero, a good idea and a run to the doors.</summary>
    public sealed class ShotStreet : CineShot
    {
        const float Bite = 0.5f, Seize = 0.72f, Jump = 0.98f, Land = 1.42f, Idea = 1.62f, Run = 2.4f;
        // The road lies lower than the pavement.
        const float Curb = -4.6f, Low = -0.13f;

        CineActor hero, man, woman, runner, walker, chaser;
        Transform bag, purse, bulb, leaf, other, taxi;
        Light glow;

        public override void Defaults()
        {
            code = "S01";
            length = 3.75f;
            stills = new[] { 0, 44, 89 };
            hand = 0.5f;
            aperture = 0.007f;
            keys = new[]
            {
                Cam(0, V(-2.75f, 1.46f, -2.5f), V(-6.4f, 1.08f, -2.35f), 33),
                Cam(0.9f, V(-1.75f, 1.48f, -2.6f), V(-5.4f, 1.1f, -2.45f), 33),
                Cam(1.7f, V(-1.55f, 1.44f, -2.8f), V(-4.6f, 1.36f, -2.45f), 31),
                Cam(Run, V(-1.5f, 1.38f, -3.1f), V(-4.2f, 1.32f, -2.3f), 30),
                Cam(Run + 0.55f, V(-1.7f, 1.28f, -4), V(-1.7f, 1.2f, -1.2f), 26),
                Cam(3.75f, V(-1.55f, 1.22f, -3.5f), V(-0.45f, 1.28f, 0), 25),
            };
            sunAngles = V(38, 62, 0);
            sunPower = 2.3f;
            ambient = 1;
            hidden = new[] { "ShellLeft", "FrontLeft", "Middle", "Long", "Back" };
        }

        protected override void Setup()
        {
            hero = s.Actor("hero", Gait.Hero, 1);
            man = s.Actor("civil_man", Gait.Hero, 2);
            woman = s.Actor("civil_woman", Gait.Hero, 3);
            runner = s.Zombie("Runner", 4);
            walker = s.Zombie("Walking", 5);
            chaser = s.Zombie("Walking", 8);
            bag = s.Make("bag_paper");
            man.puppet.Hold(bag, Puppet.HandR, HeroPose.Fist, Quaternion.identity);
            purse = s.Make("bag_red");
            woman.puppet.Hold(purse, Puppet.HandR, HeroPose.Fist, Quaternion.identity);
            taxi = s.Make("car_taxi");
            bulb = s.Make("bulb");
            bulb.gameObject.SetActive(false);
            glow = new GameObject("Idea").AddComponent<Light>();
            glow.transform.SetParent(s.root, false);
            glow.color = new Color(1, 0.85f, 0.4f);
            glow.range = 2.5f;
            leaf = s.Find("door_r");
            other = s.Find("door_l");
        }

        protected override void Act()
        {
            Hero();
            Man();
            Woman();
            Bulb();
            // The city still lives: a taxi stops at the crossing. Those who cross are not in a hurry any more.
            Vector3 drive = Path(t, K(-0.5f, -44, -10.9f), K(1.2f, -25.5f, -10.9f), K(2.1f, -21.2f, -10.9f), K(9, -21, -10.9f));
            taxi.SetPositionAndRotation(V(Mathf.Min(drive.x, -21), Low, drive.z), Quaternion.Euler(2.2f * Hump(t, 0.9f, 1.8f, 2.3f), 90, 0));
            chaser.Walk(Road(Path(t, K(0, -16.3f, -9.2f), K(4, -14.6f, -3.6f))), 24, dt);
            chaser.puppet.Arms(-88 + 6 * Mathf.Sin(t * 6), 4, 8, -14);
            chaser.puppet.Set(Puppet.Spine, 18);
            float open = Ease(t, Run + 0.9f, Run + 1.25f);
            leaf.localRotation = Quaternion.Euler(0, 180 + 82 * open + 6 * Wobble(t - Run - 1.25f, 16, 5), 0);
            other.localRotation = Quaternion.Euler(0, -14 * Hump(t, Run + 0.95f, Run + 1.15f, Run + 1.75f), 0);
        }

        static Vector3 Road(Vector3 at)
        {
            at.y = Low * Ease(-at.z, -Curb - 0.05f, -Curb + 0.25f);
            return at;
        }

        void Hero()
        {
            Puppet p = hero.puppet;
            float hop = Line(t, Jump, Land), late = t - Run, step = Ease(t, Land, Idea + 0.06f);
            Vector3 at = t < Run
                ? V(-5.75f + 1.45f * Mathf.Min(t, 0.85f) + 0.62f * step, 0, Mathf.Lerp(-1.75f, -1.9f, step))
                : Path(late, K(0, -3.9f, -1.9f), K(0.4f, -2.9f, -1.8f), K(0.9f, -0.45f, -1.25f), K(1.35f, 0.55f, 0.55f), K(1.85f, 0.3f, 2.6f));
            at.y = 1.45f * hop * (1 - hop);
            float yaw = t < Run ? Keys(t, 0.6f, 90, 0.88f, 250, Land, 250, Idea + 0.04f, 128, Run - 0.2f, 122) : Keys(late, -0.2f, 122, 0.05f, 84, 0.6f, 78, 1.05f, 22, 1.45f, -4);
            hero.Walk(at, yaw, dt);
            if (t < 0.62f)
            {
                p.Set(Puppet.Head, -5, 7 * Mathf.Sin(t * 5));
                return;
            }
            if (t < Run)
            {
                // Sees it, sits down a little, jumps with everything up, lands on bent knees.
                float see = Ease(t, 0.8f, 0.9f), up = Hump(t, Jump - 0.03f, Jump + 0.12f, Land + 0.06f), land = Hump(t, Land - 0.03f, Land + 0.04f, Land + 0.2f), dip = Hump(t, 0.82f, 0.94f, Jump + 0.03f);
                float fright = see * (1 - Ease(t, Land, Idea)), idea = Ease(t, Land + 0.03f, Idea + 0.08f);
                // The jump goes straight up with the face to those who are bitten. He turns only on the ground, and the finger goes up in the same move.
                p.rate = 30;
                p.Set(Puppet.Hips, 0);
                p.Crouch(34 * dip + 40 * land + 5, 10);
                p.Set(Puppet.Head, -8, 0, 0, fright);
                p.Set(Puppet.Spine, 12 * dip - 20 * up + 14 * land, 0, 0, fright);
                p.Arms(-70 - 40 * up + 30 * land, 0, 22 + 40 * up, -70 + 24 * up, fright);
                if (up > 0.05f)
                {
                    p.floating = hop > 0 && hop < 1;
                    p.Leg(Puppet.LegL, -62 * up, 96 * up, -16 * up);
                    p.Leg(Puppet.LegR, -30 * up, 84 * up, 18 * up);
                }
                if (At(Jump - 0.02f)) { s.Sound("hero/dash", 0.8f, 1.25f); s.Sound("hero/hurt", 0.5f, 1.25f); }
                if (At(Jump + 0.05f))
                {
                    // Drops of fright around the head.
                    Vector3 top = hero.Bone(Puppet.Head, V(0, 0.25f, 0));
                    s.fx.Spikes(top, Color.white, 7, 0.3f, 0.52f, Vector3.up, 120, 0.03f, 0.3f);
                }
                if (At(Land))
                {
                    s.Sound("hit/wood", 0.7f, 0.8f);
                    s.trauma = Mathf.Max(s.trauma, 0.22f);
                    s.fx.Smoke(at, new Color(0.95f, 0.88f, 0.76f, 0.6f), 10, 0.4f, 0.32f, 0.5f, 0.25f);
                }
                if (idea <= 0) return;
                float nod = Hump(t, Idea, Idea + 0.14f, Idea + 0.4f);
                p.Set(Puppet.Spine, -9 * nod, -16, 0, idea);
                p.Set(Puppet.Head, -10 - 10 * nod, -20, 0, idea);
                p.Set(Puppet.ArmR, -30, 0, 26, idea);
                p.Set(Puppet.ForeR, -112, 0, 0, idea);
                p.Set(Puppet.ArmL, -4, 0, -22, idea);
                p.Set(Puppet.ForeL, -34, 0, 0, idea);
                // A finger up.
                hero.Grab(false, () => hero.Bone(Puppet.Head, V(0.3f, 0.34f, 0.16f)), idea * (1 - Ease(t, Run - 0.15f, Run)));
                return;
            }
            if (At(Run)) { s.Sound("hero/dash"); s.fx.Smoke(at, new Color(0.9f, 0.82f, 0.7f, 0.6f), 9, 0.35f, 0.45f, 0.6f, 0.3f); }
            float back = Ease(late, 1.05f, 1.23f);
            p.Turn(Puppet.Spine, 14, 0, 0);
            p.Set(Puppet.Head, -8, -84 * back, 0, back);
            hero.Grab(false, () => leaf.TransformPoint(1.25f, 1.25f, 0.05f), Hump(late, 0.81f, 0.99f, 1.35f));
            if (At(Run + 0.93f)) s.Sound("hit/metal", 0.7f);
            if (Every(0.13f)) s.Sound("hero/step", 0.8f);
        }

        void Bulb()
        {
            float age = t - Idea - 0.06f, off = Ease(t, Run - 0.05f, Run + 0.08f), size = age < 0 ? 0 : Ease(age, 0, 0.1f) * (1 + 0.45f * Wobble(age, 26, 9)) * (1 - off);
            bulb.gameObject.SetActive(size > 0.01f);
            Vector3 p = hero.Bone(Puppet.Head, V(0, 0.4f, 0));
            p.y = Mathf.Max(p.y, 1.86f) + 0.02f * Mathf.Sin(t * 7);
            bulb.SetPositionAndRotation(p, Quaternion.Euler(0, 90, 8 * Mathf.Sin(t * 9)));
            bulb.localScale = Vector3.one * (size * 0.85f + 0.001f);
            glow.transform.position = p + V(0.2f, 0.1f, 0);
            glow.intensity = 0.45f * size;
            if (size > 0.01f) s.fx.Now(FxShape.Dot, p + V(0, 0.17f, 0), new Color(1, 0.8f, 0.3f, 0.16f * size), 0.7f);
            if (!At(Idea + 0.08f)) return;
            s.Sound("level_up");
            s.fx.Spikes(p + V(0, 0.17f, 0), new Color(1, 0.86f, 0.3f), 11, 0.24f, 0.46f, V(0, 0.2f, 0), 180, 0.03f, 0.3f);
        }

        void Man()
        {
            Vector3 stroll = V(-9.1f + 1.25f * Mathf.Min(t, 0.34f), 0, -4.1f);
            if (At(Bite))
            {
                s.Smack(man.Bone(Puppet.Spine, V(0, 0.2f, 0)), V(0.6f, 0.5f, 0.6f), 0.7f);
                s.Sound("hit/flesh");
                s.Sound("zombie/screech", 0.8f);
                man.Throw(V(1.7f, 2.4f, 0.3f), true, 480);
                s.Toss(bag, V(1.6f, 4.6f, 0.8f), 420, 0.1f);
                for (int i = 0; i < 9; i++) s.Toss(s.Make(i < 2 ? "bread" : i < 7 ? "orange" : "can", bag.position + V(0, -0.2f, 0) + Random.insideUnitSphere * 0.12f), V(Random.Range(0.4f, 3.2f), Random.Range(3f, 5.6f), Random.Range(-1.2f, 1.8f)), 500, 0.055f);
            }
            man.Walk(stroll, Keys(t, 0.24f, 90, 0.38f, 226), dt);
            if (!man.Thrown)
            {
                float fear = Ease(t, 0.3f, 0.42f);
                man.puppet.Arms(-96, 10, 20, -50, fear);
                man.puppet.Set(Puppet.Spine, -14, 0, 0, fear);
            }
            // The runner flies in from the road, then sits on him and bites.
            Vector3 way = Road(Path(t, K(-0.4f, -14.6f, -8.4f), K(0.16f, -10.9f, -6.1f), K(Bite, -9.05f, -4.4f)));
            Puppet p = runner.puppet;
            if (t < Bite)
            {
                runner.Walk(way, 45, dt);
                float leap = Line(t, 0.14f, Bite);
                if (leap <= 0) return;
                p.rate = 30;
                p.Set(Puppet.Spine, 40);
                p.Set(Puppet.Head, -36);
                p.Arms(-146, 4, 14, -10);
                p.Leg(Puppet.LegL, 30, 30, -6);
                p.Leg(Puppet.LegR, -24, 60, 6);
                runner.Hang(way + V(0, runner.HipHeight + 1.26f * leap * (1 - leap) + 0.2f * leap, 0), Quaternion.Euler(30 * leap, 45, 0));
                return;
            }
            Vector3 on = man.Hips;
            runner.Walk(V(on.x - 0.1f, 0, on.z - 0.08f), 50, dt);
            float gnaw = Mathf.Sin(t * 17);
            p.rate = 24;
            p.floating = true;
            p.Set(Puppet.Spine, 58 + 9 * gnaw, 9 * Mathf.Sin(t * 8));
            p.Set(Puppet.Head, -8 + 20 * gnaw, 14 * Mathf.Sin(t * 11));
            p.Arms(-62, 0, 12, -30 + 8 * gnaw);
            p.Leg(Puppet.LegL, -52, 116, -26);
            p.Leg(Puppet.LegR, -52, 116, 26);
            runner.Hang(V(on.x - 0.04f, Mathf.Max(0.36f, on.y + 0.22f), on.z - 0.04f), Quaternion.Euler(0, 50, 0));
        }

        void Woman()
        {
            // Both are seen from the side: he comes from the wall, she beats him with the bag.
            float held = Ease(t, 0.56f, Seize), tug = Mathf.Sin(t * 8.5f) * 0.09f * held, back = -0.32f * Ease(t, Seize, 3);
            woman.Walk(V(-9.05f + 1.25f * Mathf.Min(t, 0.36f), 0, -2.6f + tug + back), Keys(t, 0.3f, 90, 0.48f, 4), dt);
            walker.Walk(Path(t, K(-0.5f, -10.1f, -0.35f), K(0.25f, -9.05f, -1.25f), K(Seize, -8.62f, -1.8f), K(5, -8.6f, -1.81f)) + V(0, 0, (tug * 0.8f + back) * held), Keys(t, 0.1f, 132, 0.5f, 180), dt);

            Puppet p = woman.puppet;
            if (held > 0)
            {
                p.rate = 26;
                float beat = Mathf.Repeat(t - Seize, 0.62f), blow = beat < 0.34f ? Ease(beat, 0, 0.34f) : 1 - Line(beat, 0.34f, 0.42f);
                p.Set(Puppet.Spine, -20 + 16 * (1 - blow), 14 * (1 - blow), 0, held);
                p.Set(Puppet.Head, -16, 9 * Mathf.Sin(t * 11), 0, held);
                p.Lunge(-20, held);
                // The left hand holds his chin away, the right one swings the bag.
                woman.Grab(true, () => walker.Bone(Puppet.Head, V(-0.02f, 0.02f, 0.15f)), held);
                p.Set(Puppet.ArmR, Mathf.Lerp(-86, -186, blow), 0, 14, held);
                p.Set(Puppet.ForeR, Mathf.Lerp(-8, -46, blow), 0, 0, held);
                for (int i = 0; i < 5; i++)
                {
                    float hit = Seize + 0.4f + i * 0.62f;
                    if (hit > Run + 0.3f || !At(hit)) continue;
                    walker.Hit();
                    s.fx.Spikes(walker.Bone(Puppet.Head, V(0, 0.25f, 0.05f)), new Color(1, 0.95f, 0.8f), 7, 0.12f, 0.4f, Vector3.up, 150, 0.035f, 0.18f);
                    s.Sound("hit/wood", 0.5f, 1.3f);
                }
            }
            if (At(Seize)) { s.Sound("zombie/growl", 0.8f); s.Sound("hero/hurt", 0.5f, 1.5f); }
            p = walker.puppet;
            float snap = Mathf.Max(0, Mathf.Sin(t * 12)), dizzy = Wobble(Mathf.Repeat(t - Seize - 0.4f, 0.62f), 18, 6) * (t > Seize + 0.4f ? 1 : 0);
            p.Set(Puppet.Spine, 12 + 5 * held + 5 * snap, 0, 8 * dizzy);
            p.Set(Puppet.Head, -8 - 14 * snap, 0, 22 * dizzy);
            p.Arms(-92, 6, 6, -12);
            if (held <= 0) return;
            p.Lunge(22, held);
            walker.Grab(true, () => woman.Bone(Puppet.Spine, V(0.2f, 0.2f, 0.04f)), held);
            walker.Grab(false, () => woman.Bone(Puppet.Spine, V(-0.2f, 0.22f, 0.04f)), held);
        }
    }
}
