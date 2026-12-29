using TD.Entities;
using TD.Features;
using UnityEngine;

namespace TD.Presentation
{
    /// <summary>The engineer: legs follow the way, the chest follows the aim, weapons change hands by themselves.</summary>
    public sealed class HeroView
    {
        const float SwingSeconds = 0.3f, AimSeconds = 0.55f, CastSeconds = 0.45f, FallSeconds = 0.7f;
        static readonly Vector3 fist = new Vector3(0, -0.075f, 0.015f);

        readonly MatchSim m;
        readonly EffectsView fx;
        readonly Transform root, body, melee, ranged, cart, fireL, fireR;
        readonly Puppet puppet;
        readonly bool stabs, skates;
        float swingAt = -10, shotAt = -10, castAt = -10, fallen, shownHp = 1;
        SkillKind cast;
        int swingSide = 1;
        bool rangedInHand, meleeInHand;

        public Vector2 Pos { get; private set; }
        public int SwingSide => swingSide;
        /// <summary>Where shots leave the weapon.</summary>
        public Vector3 Muzzle => puppet.Point(Puppet.HandR, new Vector3(0, -0.45f, 0));

        public HeroView(MatchSim match, ModelLibrary library, EffectsView effects, Transform parent)
        {
            m = match;
            fx = effects;
            HeroState h = m.hero;
            root = BlockFactory.Group(parent, "Hero");
            body = library.Make("hero", root);
            puppet = new Puppet(body, Gait.Hero, 3, Behind.Hero);
            if (h.gear != null) puppet.Wear(library, "wear/" + h.gear.id);
            melee = library.Make("weapon/" + h.melee.id, root);
            ranged = library.Make("weapon/" + h.ranged.id, root);
            stabs = h.melee.id == "knife_glove";
            skates = h.gear != null && h.gear.id == "hero_skates";
            cart = library.Make("rocket_cart", root);
            fireL = cart.Find("FireL");
            fireR = cart.Find("FireR");
            cart.gameObject.SetActive(false);
            Draw(false, true);
            puppet.Refresh();
        }

        /// <summary>Place for a weapon behind the pack. The box of the courier is deeper.</summary>
        public static Vector3 OnBack(string gear, float x, float y) => new Vector3(x, y, gear == "courier_pack" ? -0.63f : -0.42f);

        /// <summary>One weapon in the hand, the other one on the back. Both on the back while the hands work.</summary>
        void Draw(bool rangedOut, bool meleeOut)
        {
            rangedInHand = rangedOut;
            meleeInHand = meleeOut;
            if (meleeOut) puppet.Hold(melee, Puppet.HandR, fist, Quaternion.identity);
            else puppet.Hold(melee, Puppet.Spine, OnBack(m.hero.gear?.id, 0.2f, 0.02f), Quaternion.LookRotation(new Vector3(-0.55f, 0.83f, 0), Vector3.back));
            if (rangedOut) puppet.Hold(ranged, Puppet.HandR, fist, Quaternion.Euler(90, 0, 0));
            else puppet.Hold(ranged, Puppet.Spine, OnBack(m.hero.gear?.id, -0.16f, 0.1f), Quaternion.LookRotation(new Vector3(0.5f, 0.86f, 0), Vector3.back));
        }

        public void Swing(float time)
        {
            swingAt = time;
            swingSide = -swingSide;
            if (!meleeInHand || rangedInHand) Draw(false, true);
        }

        public void Shoot(float time)
        {
            shotAt = time;
            if (!rangedInHand) Draw(true, false);
        }

        public void Cast(SkillKind kind, float time)
        {
            castAt = time;
            cast = kind;
        }

        public void Render(float alpha, float time, float dt, bool visible)
        {
            HeroState h = m.hero;
            Pos = Vector2.Lerp(h.prevPos, h.pos, alpha);
            root.gameObject.SetActive(visible);
            if (!visible) return;
            root.localPosition = BlockFactory.At(Pos);
            cart.gameObject.SetActive(h.Riding);
            if (!h.Alive) { Fall(dt); return; }

            Quaternion look = BlockFactory.Look(h.aim);
            Vector2 v = (h.pos - h.prevPos) / MatchSim.TickSeconds, right = new Vector2(h.aim.y, -h.aim.x);
            puppet.Walk(new Vector2(Vector2.Dot(v, right), Vector2.Dot(v, h.aim)), dt, time);
            Vector3 at = Vector3.zero;
            if (h.Riding) { Ride(h, time, dt); at.y = 0.4f; look = BlockFactory.Look(h.rideDir); }
            else if (h.Dashing) Dash(h, ref at, ref look);
            else if (h.Whirling) Whirl(time, ref look);
            else if (time - shotAt < AimSeconds) Aim(time - shotAt);
            else if (time - swingAt < SwingSeconds) Swing(h, (time - swingAt) / SwingSeconds);
            else if (time - castAt < CastSeconds) Cast((time - castAt) / CastSeconds);
            else if (h.interactKind != InteractKind.None && h.interactProgress > 0) Work(h, time);
            else
            {
                if (!meleeInHand || rangedInHand) Draw(false, true);
                // The weapon is carried low and ready.
                puppet.Set(Puppet.HandR, 25);
                puppet.Turn(Puppet.ArmR, -14, 0, 4);
                if (skates) puppet.Turn(Puppet.Spine, 6);
                if (h.carriesCore) puppet.Arms(-70, 24, 6, -50);
            }
            body.localPosition = at;
            body.localRotation = look;
            puppet.Apply(dt);

            float hurt = m.Time - h.hurtAt;
            puppet.Paint(hurt < 0.05f ? new Color(1.3f, 1.2f, 1.1f, 1) : hurt < 0.14f ? new Color(1.2f, 0.06f, 0.08f, 0.9f) : h.poisonLeft > 0 ? new Color(0.35f, 0.9f, 0.1f, 0.22f) : default);
            shownHp = Mathf.MoveTowards(shownHp, h.hp / h.maxHp, dt * 0.8f);
            fx.Floor(FxShape.Ring, new Vector3(Pos.x, 0.03f, Pos.y), new Color(0.35f, 0.75f, 1, 0.5f), 1.25f, 1.25f);
            fx.Floor(FxShape.Streak, new Vector3(Pos.x + h.aim.x * 0.72f, 0.03f, Pos.y + h.aim.y * 0.72f), new Color(0.35f, 0.75f, 1, 0.8f), 0.16f, 0.4f, look.eulerAngles.y);
            Vector3 bar = root.position + new Vector3(0, 2.05f, 0);
            fx.Bar(bar, 1, h.hp / h.maxHp, h.hp < h.maxHp * 0.3f ? new Color(1, 0.35f, 0.25f) : new Color(0.35f, 0.95f, 0.45f));
        }

        void Aim(float t)
        {
            float kick = Mathf.Clamp01(1 - t / 0.16f);
            puppet.rate = 45;
            puppet.Turn(Puppet.Spine, -4 - kick * 10, 12);
            puppet.Set(Puppet.ArmR, -84 - kick * 16, -8);
            puppet.Set(Puppet.ForeR, -4 - kick * 26);
            puppet.Set(Puppet.HandR, 0);
            puppet.Set(Puppet.ArmL, -78, 38);
            puppet.Set(Puppet.ForeL, -14);
        }

        void Swing(HeroState h, float k)
        {
            puppet.rate = 55;
            float sweep = Mathf.Clamp01(k / 0.45f), rest = Mathf.Clamp01((k - 0.6f) / 0.4f);
            sweep = 1 - (1 - sweep) * (1 - sweep);
            if (stabs)
            {
                float jab = Mathf.Sin(Mathf.Clamp01(k * 1.4f) * Mathf.PI);
                int arm = swingSide > 0 ? Puppet.ArmR : Puppet.ArmL;
                puppet.Turn(Puppet.Spine, 6, swingSide * Mathf.Lerp(20, -34, jab));
                puppet.Set(arm, Mathf.Lerp(-50, -92, jab), swingSide * -8);
                puppet.Set(arm + 1, Mathf.Lerp(-95, -4, jab));
                puppet.Set(Puppet.HandR, 75);
                puppet.Lunge(20, 0.6f);
                return;
            }
            float yaw = Mathf.Lerp(82, -72, sweep) * swingSide;
            puppet.Turn(Puppet.Spine, 5, Mathf.Lerp(34, -36, sweep) * swingSide * (1 - rest));
            puppet.Set(Puppet.ArmR, Mathf.Lerp(-82, -40, rest), yaw * (1 - rest * 0.6f), 6);
            puppet.Set(Puppet.ForeR, -8 - rest * 30);
            puppet.Set(Puppet.HandR, 84 - rest * 40, 0, -swingSide * 12);
            puppet.Set(Puppet.ArmL, -30, 20, -30);
            puppet.Set(Puppet.ForeL, -70);
            if ((h.pos - h.prevPos).sqrMagnitude < 0.0004f) puppet.Lunge(22, 0.8f);
        }

        // The whole body spins, the blade is held far out.
        void Whirl(float time, ref Quaternion look)
        {
            if (!meleeInHand || rangedInHand) Draw(false, true);
            look = Quaternion.Euler(0, time * -1080, 0);
            puppet.rate = 60;
            puppet.Turn(Puppet.Spine, 10, 24);
            puppet.Set(Puppet.ArmR, -84, 58, 6);
            puppet.Set(Puppet.ForeR, -4);
            puppet.Set(Puppet.HandR, 84);
            puppet.Set(Puppet.ArmL, -70, -60);
            puppet.Set(Puppet.ForeL, -12);
        }

        // A fist up: all towers hear the order.
        void Cast(float k)
        {
            puppet.rate = 38;
            if (cast != SkillKind.Repair) return;
            float release = Mathf.Clamp01(k * 3);
            puppet.Turn(Puppet.Spine, Mathf.Lerp(20, -10, release), Mathf.Lerp(-20, 12, release));
            puppet.Set(Puppet.ArmL, Mathf.Lerp(-40, -168, release), 10);
            puppet.Set(Puppet.ForeL, Mathf.Lerp(-90, -6, release));
        }

        void Work(HeroState h, float time)
        {
            if (meleeInHand || rangedInHand) Draw(false, false);
            puppet.rate = 26;
            float beat = Mathf.Sin(time * 15), hit = Mathf.Max(0, beat);
            if (h.interactKind == InteractKind.Loot || h.interactKind == InteractKind.Clutch)
            {
                puppet.Turn(Puppet.Spine, 30, beat * 7);
                puppet.Set(Puppet.ArmL, -58 + beat * 16, 14);
                puppet.Set(Puppet.ArmR, -58 - beat * 16, -14);
                puppet.Set(Puppet.ForeL, -30 - beat * 18);
                puppet.Set(Puppet.ForeR, -30 + beat * 18);
                puppet.Crouch(38, 9);
                return;
            }
            puppet.Turn(Puppet.Spine, 20 + hit * 8);
            puppet.Set(Puppet.ArmL, -72, 22);
            puppet.Set(Puppet.ForeL, -22);
            puppet.Set(Puppet.ArmR, -70 - hit * 50, -10);
            puppet.Set(Puppet.ForeR, -14 - hit * 70);
            puppet.Lunge(24);
            if (beat > 0.97f && h.interactKind != InteractKind.Boards && h.interactKind != InteractKind.Core) fx.Sparks(puppet.Point(Puppet.HandR, new Vector3(0, -0.12f, 0)), new Color(1, 0.75f, 0.35f), 2, 2, 0.05f, 0.25f);
        }

        void Dash(HeroState h, ref Vector3 at, ref Quaternion look)
        {
            float k = 1 - Mathf.Clamp01(h.dashLeft / h.def.dashSeconds);
            Vector2 way = h.dashTo - h.dashFrom;
            if (way.sqrMagnitude > 0.01f) look = BlockFactory.Look(way);
            puppet.rate = 60;
            at.y = Mathf.Sin(k * Mathf.PI) * 0.85f;
            if (skates)
            {
                // A long slide on one knee instead of a roll.
                at.y *= 0.4f;
                puppet.Turn(Puppet.Spine, 24);
                puppet.Lunge(62);
                puppet.Arms(35, 0, 40, -10);
            }
            else
            {
                puppet.Set(Puppet.Spine, 48);
                puppet.Set(Puppet.Head, 30);
                puppet.Arms(-60, 20, 0, -110);
                puppet.Leg(Puppet.LegL, -95, 120);
                puppet.Leg(Puppet.LegR, -80, 125);
                puppet.floating = true;
                var pivot = new Vector3(0, 0.75f, 0);
                Quaternion roll = look * Quaternion.Euler(k * 360, 0, 0);
                at += pivot - roll * pivot;
                look = roll;
            }
            fx.Glow(root.position + Vector3.up * (0.6f + at.y), new Color(0.35f, 0.75f, 1, 0.35f), 0.7f, 0.22f);
        }

        void Ride(HeroState h, float time, float dt)
        {
            cart.localPosition = new Vector3(0, Mathf.Abs(Mathf.Sin(time * 31)) * 0.05f, 0);
            cart.localRotation = BlockFactory.Look(h.rideDir) * Quaternion.Euler(0, 0, Mathf.Sin(time * 23) * 3);
            float flame = 0.85f + Mathf.Sin(time * 60) * 0.2f;
            if (fireL != null) fireL.localScale = new Vector3(1, 1, flame);
            if (fireR != null) fireR.localScale = new Vector3(1, 1, flame);
            puppet.rate = 26;
            puppet.floating = true;
            puppet.lift = -0.22f;
            puppet.Crouch(72, 10);
            puppet.Turn(Puppet.Spine, 18, Mathf.Sin(time * 9) * 5);
            puppet.Arms(-62, 0, 24, -12);
            Vector3 back = new Vector3(h.rideDir.x, 0, h.rideDir.y) * -0.75f;
            fx.Fire(root.position + back + Vector3.up * 0.45f, 2, 0.12f, 0.5f, 0.3f);
            if (Random.value < dt * 40) fx.Smoke(root.position + back * 1.6f + Vector3.up * 0.4f, new Color(0.5f, 0.48f, 0.46f, 0.4f), 1, 0.3f, 0.5f);
        }

        void Fall(float dt)
        {
            fallen = Mathf.Min(FallSeconds, fallen + dt);
            float k = fallen / FallSeconds;
            k *= k;
            puppet.Walk(Vector2.zero, dt, 0);
            puppet.rate = 12;
            puppet.floating = true;
            // On the chest: the pack and the weapon on the back stay above the floor.
            puppet.Set(Puppet.Spine, 0);
            puppet.Arms(-10, 0, 100, -10);
            puppet.Set(Puppet.HandR, 103 * k);
            puppet.Leg(Puppet.LegL, 4, 6, -8);
            puppet.Leg(Puppet.LegR, -4, 14, 12);
            puppet.Set(Puppet.FootL, 60 * k);
            puppet.Set(Puppet.FootR, 55 * k);
            puppet.Set(Puppet.Head, -12, 40 * k);
            body.localRotation = BlockFactory.Look(m.hero.aim) * Quaternion.Euler(88 * k, 0, 0);
            body.localPosition = new Vector3(0, (0.22f + puppet.sole) * k, 0);
            puppet.Apply(dt);
            puppet.Paint(default);
        }
    }
}
