using UnityEngine;
using static TD.Presentation.Cinematic.Cine;
using Random = UnityEngine.Random;

namespace TD.Presentation.Cinematic
{
    /// <summary>S01. A sunny street, two bites behind the back of the hero, a good idea and a run to the doors.</summary>
    public sealed class ShotStreet : CineShot
    {
        const float Bite = 0.5f, Seize = 0.68f, Idea = 1.3f, Run = 2.15f;

        CineActor hero, man, woman, runner, walker, chaser;
        Transform bag, bulb, leaf, other;
        Light glow;

        public override void Defaults()
        {
            code = "S01";
            length = 3.5f;
            stills = new[] { 0, 34, 83 };
            hand = 0.5f;
            aperture = 0.007f;
            keys = new[]
            {
                Cam(0, V(-2.75f, 1.28f, -2.5f), V(-6.4f, 1.08f, -2.15f), 32),
                Cam(0.9f, V(-1.75f, 1.3f, -2.6f), V(-5.4f, 1.12f, -2.25f), 32),
                Cam(1.5f, V(-1.6f, 1.34f, -2.75f), V(-4.6f, 1.42f, -2.3f), 30),
                Cam(2.15f, V(-1.5f, 1.32f, -3.1f), V(-4.2f, 1.36f, -2.1f), 29),
                Cam(2.7f, V(-1.7f, 1.28f, -4), V(-1.7f, 1.2f, -1.2f), 26),
                Cam(3.5f, V(-1.55f, 1.22f, -3.5f), V(-0.45f, 1.28f, 0), 25),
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
            woman.puppet.Hold(s.Make("bag_red"), Puppet.HandL, HeroPose.Fist, Quaternion.identity);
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
            // A second one comes from the road after him.
            chaser.Walk(Path(t, K(0.6f, -8.6f, -5.6f), K(2, -5.9f, -3.9f), K(2.8f, -4.1f, -2.4f), K(3.5f, -2.75f, -1.25f)), 66, dt);
            chaser.puppet.Arms(-88 + 6 * Mathf.Sin(t * 6), 4, 8, -14);
            chaser.puppet.Set(Puppet.Spine, 18);
            float open = Ease(t, 3.05f, 3.4f);
            leaf.localRotation = Quaternion.Euler(0, 180 + 82 * open + 6 * Wobble(t - 3.4f, 16, 5), 0);
            other.localRotation = Quaternion.Euler(0, -14 * Hump(t, 3.1f, 3.3f, 3.9f), 0);
        }

        void Hero()
        {
            Puppet p = hero.puppet;
            Vector3 at = t < Run
                ? V(Keys(t, 0.95f, 0, 1.12f, 0.5f), 0, 0) + V(-5.75f + 1.45f * Mathf.Min(t, 0.85f), 0, Mathf.Lerp(-1.75f, -1.85f, Line(t, 0.9f, 1.1f)))
                : Path(t, K(Run, -4.02f, -1.85f), K(2.55f, -2.9f, -1.8f), K(3.05f, -0.45f, -1.25f), K(3.5f, 0.55f, 0.55f), K(4, 0.3f, 2.6f));
            float hop = Line(t, 0.95f, 1.12f);
            at.y = 0.64f * hop * (1 - hop);
            float yaw = Keys(t, 0.62f, 90, 0.86f, 228, 1.18f, 228, 1.34f, 128, 1.95f, 122, 2.2f, 84, 2.75f, 78, 3.2f, 22, 3.6f, -4);
            hero.Walk(at, yaw, dt);
            if (t < 0.62f)
            {
                p.Set(Puppet.Head, -5, 7 * Mathf.Sin(t * 5));
                return;
            }
            if (t < Run)
            {
                // Sees it, jumps away with the shoulders at the ears.
                float fright = Hump(t, 0.84f, 1.02f, 1.42f), idea = Ease(t, Idea, Idea + 0.12f);
                p.rate = 26;
                p.Crouch(20 * fright + 5, 10);
                p.Set(Puppet.Spine, -14 * fright, 0, 0, fright);
                p.Arms(-104, 0, 34, -78, fright);
                if (idea <= 0) return;
                float nod = Hump(t, Idea, Idea + 0.14f, Idea + 0.4f);
                p.Set(Puppet.Spine, -9 * nod, -16, 0, idea);
                p.Set(Puppet.Head, -10 - 10 * nod, -20, 0, idea);
                p.Set(Puppet.ArmR, -30, 0, 26, idea);
                p.Set(Puppet.ForeR, -112, 0, 0, idea);
                p.Set(Puppet.ArmL, -4, 0, -22, idea);
                p.Set(Puppet.ForeL, -34, 0, 0, idea);
                // A finger up.
                hero.Grab(false, () => hero.Bone(Puppet.Head, V(0.3f, 0.34f, 0.16f)), idea * (1 - Ease(t, 2, Run)));
                return;
            }
            if (At(Run)) { s.Sound("hero/dash"); s.fx.Smoke(at, new Color(0.9f, 0.82f, 0.7f, 0.6f), 9, 0.35f, 0.45f, 0.6f, 0.3f); }
            float back = Ease(t, 3.2f, 3.38f);
            p.Turn(Puppet.Spine, 14, 0, 0);
            p.Set(Puppet.Head, -8, -84 * back, 0, back);
            hero.Grab(false, () => leaf.TransformPoint(1.25f, 1.25f, 0.05f), Hump(t, 2.96f, 3.14f, 3.5f));
            if (At(3.08f)) s.Sound("hit/metal", 0.7f);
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
            Vector3 stroll = V(-8.9f + 1.25f * Mathf.Min(t, 0.34f), 0, -3.35f);
            if (At(Bite))
            {
                s.Smack(man.Bone(Puppet.Spine, V(0, 0.2f, 0)), V(1, 0.5f, 0), 0.9f);
                s.Sound("hit/flesh");
                s.Sound("zombie/screech", 0.8f);
                man.Throw(V(2.1f, 2.4f, 0.1f), true, 480);
                s.Toss(bag, V(1.6f, 4.6f, 0.8f), 420, 0.1f);
                for (int i = 0; i < 9; i++) s.Toss(s.Make(i < 2 ? "bread" : i < 7 ? "orange" : "can", bag.position + V(0, -0.2f, 0) + Random.insideUnitSphere * 0.12f), V(Random.Range(0.4f, 3.2f), Random.Range(3f, 5.6f), Random.Range(-1.2f, 1.8f)), 500, 0.055f);
            }
            man.Walk(stroll, Keys(t, 0.26f, 90, 0.4f, 240), dt);
            if (!man.Thrown)
            {
                float fear = Ease(t, 0.3f, 0.42f);
                man.puppet.Arms(-96, 10, 20, -50, fear);
                man.puppet.Set(Puppet.Spine, -14, 0, 0, fear);
            }
            // The runner flies in, then sits on him and bites.
            Vector3 way = Path(t, K(-0.4f, -15.4f, -6.2f), K(0.2f, -10.9f, -4.3f), K(Bite, -8.85f, -3.4f));
            Puppet p = runner.puppet;
            if (t < Bite)
            {
                runner.Walk(way, 72, dt);
                float leap = Line(t, 0.18f, Bite);
                if (leap <= 0) return;
                p.rate = 30;
                p.Set(Puppet.Spine, 40);
                p.Set(Puppet.Head, -36);
                p.Arms(-146, 4, 14, -10);
                p.Leg(Puppet.LegL, 30, 30, -6);
                p.Leg(Puppet.LegR, -24, 60, 6);
                runner.Hang(way + V(0, runner.HipHeight + 1.26f * leap * (1 - leap) + 0.2f * leap, 0), Quaternion.Euler(30 * leap, 72, 0));
                return;
            }
            Vector3 on = man.Hips;
            runner.Walk(V(on.x - 0.12f, 0, on.z), 90, dt);
            float gnaw = Mathf.Sin(t * 17);
            p.rate = 24;
            p.floating = true;
            p.Set(Puppet.Spine, 58 + 9 * gnaw, 9 * Mathf.Sin(t * 8));
            p.Set(Puppet.Head, -8 + 20 * gnaw, 14 * Mathf.Sin(t * 11));
            p.Arms(-62, 0, 12, -30 + 8 * gnaw);
            p.Leg(Puppet.LegL, -52, 116, -26);
            p.Leg(Puppet.LegR, -52, 116, 26);
            runner.Hang(V(on.x - 0.05f, Mathf.Max(0.36f, on.y + 0.22f), on.z), Quaternion.Euler(0, 90, 0));
        }

        void Woman()
        {
            float held = Ease(t, 0.55f, Seize), pull = Mathf.Sin(t * 13) * 0.05f * held;
            woman.Walk(V(-9.25f + 1.25f * Mathf.Min(t, 0.42f) + pull, 0, -2.55f), Keys(t, 0.36f, 90, 0.56f, 262), dt);
            Puppet p = woman.puppet;
            if (held > 0)
            {
                p.rate = 20;
                p.Set(Puppet.Spine, -24 + 6 * Mathf.Sin(t * 13), 8 * Mathf.Sin(t * 9), 0, held);
                p.Set(Puppet.Head, -26, 20 * Mathf.Sin(t * 10), 0, held);
                p.Arms(-104 + 12 * Mathf.Sin(t * 15), 0, 26, -40, held);
                p.Lunge(16, held);
            }
            if (At(Seize)) { s.Sound("zombie/growl", 0.8f); s.Sound("hero/hurt", 0.5f, 1.5f); }
            // The walker holds her by the shoulders and leans to the neck. Then he notices the hero.
            float notice = Ease(t, 1.45f, 1.75f);
            walker.Walk(Path(t, K(-0.4f, -10.9f, -1.1f), K(0.3f, -9.95f, -2.1f), K(Seize, -9.32f, -2.5f), K(4, -9.3f, -2.5f)) + V(pull, 0, 0), Keys(t, 0.2f, 128, Seize, 88), dt);
            p = walker.puppet;
            p.Set(Puppet.Spine, 16 + 24 * held * (1 - notice * 0.6f));
            p.Set(Puppet.Head, 14 * held - 20 * notice, 24 * held - 10 * notice, 18 * held * (1 - notice));
            p.Arms(-88, 8, 4, -16);
            if (held <= 0) return;
            walker.Grab(true, () => woman.Bone(Puppet.ArmR), held);
            walker.Grab(false, () => woman.Bone(Puppet.ArmL), held);
        }
    }
}
