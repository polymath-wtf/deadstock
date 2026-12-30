using System.Collections.Generic;
using TD.Entities;
using TD.Features;
using UnityEngine;

namespace TD.Presentation
{
    /// <summary>A zombie: the body tells the type, worn things tell the mutation, floor marks tell the danger.</summary>
    public sealed class ZombieView
    {
        const float StrikeSeconds = 0.24f, ActSeconds = 0.5f, CorpseSeconds = 1.5f, FallSeconds = 0.45f;

        readonly EffectsView fx;
        readonly Transform root, body, rock;
        readonly Puppet puppet;
        readonly List<GameObject> armour;
        readonly float height, scale, far, thick;
        public readonly ZombieState z;
        float strikeAt = -10, actAt = -10, corpse, bornAt = -1;
        bool wound;
        SkillKind act;
        Vector2 fall;

        public float hurtAt = -10;
        /// <summary>Where the last blow came from.</summary>
        public Vector2 hurtFrom;
        public Vector2 Pos { get; private set; }
        public float Height => height;
        public Vector3 Chest => root.position + Vector3.up * (height * 0.62f);

        public static Color ColorOf(ZombieType type)
        {
            switch (type)
            {
                case ZombieType.Walking: return new Color(0.45f, 0.62f, 0.38f);
                case ZombieType.Runner: return new Color(0.9f, 0.55f, 0.2f);
                case ZombieType.Tank: return new Color(0.5f, 0.32f, 0.6f);
                case ZombieType.Special: return new Color(0.9f, 0.85f, 0.25f);
                default: return new Color(0.75f, 0.15f, 0.18f);
            }
        }

        static Gait GaitOf(ZombieType type)
        {
            switch (type)
            {
                case ZombieType.Walking: return Gait.Walker;
                case ZombieType.Runner: return Gait.Runner;
                case ZombieType.Tank: return Gait.Tank;
                case ZombieType.Special: return Gait.Special;
                default: return Gait.Boss;
            }
        }

        public ZombieView(ZombieState state, ModelLibrary library, EffectsView effects, Transform parent)
        {
            z = state;
            fx = effects;
            root = BlockFactory.Group(parent, "Zombie " + z.Type);
            body = library.Make("zombie/" + z.Type, root);
            puppet = new Puppet(body, GaitOf(z.Type), z.id, Behind.Horde);
            if (z.mutation != null) armour = puppet.Wear(library, "mutation/" + z.mutation.id);
            if (z.Type == ZombieType.Tank)
            {
                rock = library.Make("shot/debris", root);
                rock.gameObject.SetActive(false);
            }
            scale = 1 + 0.07f * (z.star - 1);
            body.localScale = Vector3.one * scale;
            height = scale * (z.Type == ZombieType.Boss ? 2.35f : z.Type == ZombieType.Tank ? 1.75f : z.Type == ZombieType.Runner ? 1.3f : 1.45f);
            far = z.def.radius;
            thick = scale * (z.Type == ZombieType.Boss ? 0.4f : z.Type == ZombieType.Special ? 0.38f : z.Type == ZombieType.Tank ? 0.33f : z.Type == ZombieType.Runner ? 0.34f : 0.31f);
        }

        public void Act(SkillKind kind, float time)
        {
            act = kind;
            actAt = time;
        }

        public void Render(float alpha, float time, float dt, CellType ground, bool selected)
        {
            Pos = Vector2.Lerp(z.prevPos, z.pos, alpha);
            if (bornAt < 0) bornAt = time;
            // In single-file aisles the cart piles its passengers up against the front.
            float y = z.onCart ? 0.32f + (z.cartSlot % 3) * 0.51f : 0;
            if (z.action == ZombieAction.Leap) y = Mathf.Sin(Progress * Mathf.PI) * 1.7f;
            if (ground == CellType.Shelf || ground == CellType.Counter) y = Mathf.Max(y, StoreView.ShelfHeight);
            Vector3 at = BlockFactory.At(Pos, y);
            // Climbing on and off a shelf is quick, but not a teleport.
            float old = root.localPosition.y;
            if (!z.onCart && z.action != ZombieAction.Leap && Mathf.Abs(old - y) > 0.01f && time - bornAt > 0.1f) at.y = Mathf.MoveTowards(old, y, dt * 9);
            root.localPosition = at;

            if (z.windupLeft > 0) wound = true;
            else if (wound) { wound = false; strikeAt = time; }

            Vector2 v = (z.pos - z.prevPos) / MatchSim.TickSeconds, right = new Vector2(z.facing.y, -z.facing.x);
            if (z.onCart || z.action == ZombieAction.Leap || v.sqrMagnitude > 200) v = Vector2.zero;
            puppet.Walk(new Vector2(Vector2.Dot(v, right), Vector2.Dot(v, z.facing)) / scale, dt, time);
            Pose(time, at.y);
            body.localRotation = Quaternion.Slerp(body.localRotation, BlockFactory.Look(z.facing), 1 - Mathf.Exp(-14 * dt));
            puppet.Apply(dt);
            if (rock != null) Rock();
            if (armour != null && z.gearLost && armour.Count > 0) { foreach (GameObject g in armour) Object.Destroy(g); armour.Clear(); puppet.sole = puppet.pack = 0; puppet.Refresh(); }
            Paint(time);
            Marks(time, selected);
        }

        float Progress => z.actionTotal > 0 ? Mathf.Clamp01(1 - z.actionLeft / z.actionTotal) : 1;

        void Pose(float time, float y)
        {
            float k = Progress;
            if (z.Stunned)
            {
                float dizzy = time * 6 + z.id;
                puppet.rate = 12;
                puppet.Turn(Puppet.Spine, 16 + Mathf.Sin(dizzy) * 8, 0, Mathf.Cos(dizzy) * 12);
                puppet.Set(Puppet.Head, 8, 0, Mathf.Sin(dizzy) * 20);
                puppet.Arms(8, 0, 8, -6);
                puppet.Crouch(16);
                return;
            }
            switch (z.action)
            {
                case ZombieAction.Leap:
                    puppet.rate = 40;
                    puppet.floating = true;
                    puppet.Set(Puppet.Spine, 52);
                    puppet.Set(Puppet.Head, -40);
                    puppet.Arms(-150, 4, 14, -10);
                    puppet.Leg(Puppet.LegL, 40, 50);
                    puppet.Leg(Puppet.LegR, 20, 70);
                    return;
                case ZombieAction.RamWindup:
                    // Scrapes the floor like a bull.
                    puppet.rate = 22;
                    puppet.Set(Puppet.Spine, 38);
                    puppet.Set(Puppet.Head, -20);
                    puppet.Arms(-50, 30, 20, -80);
                    puppet.Lunge(30);
                    puppet.Leg(Puppet.LegR, Mathf.Lerp(-10, 45, Mathf.Repeat(k * 2.5f, 1)), 30, 5);
                    return;
                case ZombieAction.Ram:
                    puppet.rate = 40;
                    puppet.Set(Puppet.Spine, 46, 24);
                    puppet.Set(Puppet.Head, -24);
                    puppet.Set(Puppet.ArmR, -70, -50);
                    puppet.Set(Puppet.ForeR, -110);
                    puppet.Set(Puppet.ArmL, 50, 0, -20);
                    return;
                case ZombieAction.SlamWindup:
                case ZombieAction.SlamEcho:
                    puppet.rate = 26;
                    puppet.Set(Puppet.Spine, Mathf.Lerp(0, -20, k));
                    puppet.Arms(-176, 0, 8, -10);
                    puppet.Crouch(22, 12);
                    return;
                case ZombieAction.GrabWindup:
                    puppet.rate = 30;
                    puppet.Set(Puppet.Spine, Mathf.Lerp(-6, 40, k));
                    puppet.Arms(-92, -16 + k * 34, 0, -4);
                    puppet.Lunge(34);
                    return;
                case ZombieAction.ThrowWindup:
                    puppet.rate = 22;
                    puppet.Set(Puppet.Spine, Mathf.Lerp(30, -16, Mathf.Min(1, k * 1.6f)));
                    puppet.Arms(Mathf.Lerp(-50, -172, Mathf.Min(1, k * 1.6f)), 0, 4, -14);
                    puppet.Crouch(20, 12);
                    return;
                case ZombieAction.EmpWindup:
                    puppet.rate = 34;
                    float shake = Mathf.Sin(time * 60) * 6;
                    puppet.Set(Puppet.Spine, -14 + shake * 0.4f, 0, shake * 0.5f);
                    puppet.Set(Puppet.Head, -30, shake);
                    puppet.Arms(-20, 0, 80 + k * 40 + shake, -20);
                    return;
                case ZombieAction.Hijack:
                    puppet.rate = 30;
                    float jitter = Mathf.Sin(time * 34 + z.id) * 7;
                    puppet.Set(Puppet.Spine, 6 + jitter * 0.3f);
                    puppet.Arms(-86 + jitter, 14, 0, -16 - jitter);
                    puppet.Lunge(16);
                    return;
            }
            if (z.climbing)
            {
                puppet.rate = 26;
                float reach = Mathf.Sin(time * 11 + z.id);
                puppet.Set(Puppet.Spine, 18, 0, reach * 8);
                puppet.Set(Puppet.ArmL, -130 + reach * 35);
                puppet.Set(Puppet.ArmR, -130 - reach * 35);
                puppet.Leg(Puppet.LegL, -50 - reach * 30, 70);
                puppet.Leg(Puppet.LegR, -50 + reach * 30, 70);
                return;
            }
            if (z.crawling)
            {
                // Drags itself with one hand after another.
                puppet.rate = 20;
                float pull = Mathf.Sin(time * 6 + z.id);
                puppet.floating = true;
                puppet.lift = -0.38f;
                puppet.Set(Puppet.Hips, 0, pull * 8);
                puppet.Leg(Puppet.LegL, 84 + pull * 4, 4, -12);
                puppet.Leg(Puppet.LegR, 84 - pull * 4, 4, 12);
                puppet.Set(Puppet.FootL, 50);
                puppet.Set(Puppet.FootR, 50);
                puppet.Set(Puppet.Spine, 72, 0, pull * 8);
                puppet.Set(Puppet.Head, -56);
                puppet.Set(Puppet.ArmL, -150 + pull * 22, 0, -14);
                puppet.Set(Puppet.ArmR, -150 - pull * 22, 0, 14);
                puppet.Set(Puppet.ForeL, -12 + pull * 12);
                puppet.Set(Puppet.ForeR, -12 - pull * 12);
                if (z.mutation != null && z.mutation.id == "riot_walker" && !z.gearLost) Drag();
                if (z.windupLeft <= 0) return;
            }
            float strike = (time - strikeAt) / StrikeSeconds, skill = (time - actAt) / ActSeconds;
            if (z.windupLeft > 0) Raise(1 - Mathf.Clamp01(z.windupLeft / z.def.attackWindup));
            else if (strike < 1) Strike(strike);
            else if (skill < 1) Skill(skill, time);
            if (z.momentum > 0.3f) puppet.Turn(Puppet.Spine, 10 * z.momentum);
            if (time - hurtAt < 0.13f && z.Type != ZombieType.Boss)
            {
                puppet.rate = Mathf.Max(puppet.rate, 34);
                puppet.Turn(Puppet.Spine, z.Type == ZombieType.Tank ? -9 : -26, (z.id & 1) == 0 ? 12 : -12);
                puppet.Turn(Puppet.Head, -20);
            }
        }

        // The long shield does not fit under a lying body, so it stands in front of the hands.
        void Drag()
        {
            foreach (GameObject g in armour)
                if (g.transform.parent == puppet.bones[Puppet.Spine]) { g.transform.localPosition = new Vector3(0, 0.95f, -0.2f); g.transform.localRotation = Quaternion.Euler(-80, 0, 0); }
        }

        void Raise(float k)
        {
            puppet.rate = 26;
            bool left = (z.id & 1) == 0;
            switch (z.Type)
            {
                case ZombieType.Runner:
                    puppet.Set(left ? Puppet.ArmL : Puppet.ArmR, -150, 0, left ? -30 : 30);
                    puppet.Set(left ? Puppet.ForeL : Puppet.ForeR, -50);
                    puppet.Turn(Puppet.Spine, 0, left ? -28 : 28);
                    break;
                case ZombieType.Tank:
                case ZombieType.Boss:
                    puppet.Set(Puppet.ArmR, -165 * k, 0, 24);
                    puppet.Set(Puppet.ForeR, -40);
                    puppet.Turn(Puppet.Spine, -18 * k, 22 * k);
                    break;
                default:
                    puppet.Arms(-140 * Mathf.Max(0.5f, k), 0, 16, -30);
                    puppet.Turn(Puppet.Spine, -20 * k);
                    break;
            }
        }

        void Strike(float k)
        {
            puppet.rate = 48;
            float hit = Mathf.Clamp01(k * 2.5f);
            bool left = (z.id & 1) == 0;
            switch (z.Type)
            {
                case ZombieType.Runner:
                    puppet.Set(left ? Puppet.ArmL : Puppet.ArmR, Mathf.Lerp(-120, -40, hit), left ? 50 : -50);
                    puppet.Set(left ? Puppet.ForeL : Puppet.ForeR, -10);
                    puppet.Turn(Puppet.Spine, 14, left ? 34 : -34);
                    break;
                case ZombieType.Tank:
                case ZombieType.Boss:
                    puppet.Set(Puppet.ArmR, Mathf.Lerp(-150, -35, hit), -24);
                    puppet.Set(Puppet.ForeR, -8);
                    puppet.Turn(Puppet.Spine, 26 * hit, -26 * hit);
                    puppet.Lunge(26, 0.7f);
                    break;
                default:
                    puppet.Arms(Mathf.Lerp(-120, -48, hit), 16, 0, -6);
                    puppet.Turn(Puppet.Spine, 22);
                    puppet.Turn(Puppet.Head, -6);
                    break;
            }
        }

        void Skill(float k, float time)
        {
            puppet.rate = 32;
            float peak = Mathf.Sin(Mathf.Clamp01(k) * Mathf.PI);
            switch (act)
            {
                case SkillKind.Screech:
                    puppet.Set(Puppet.Spine, -18 + Mathf.Sin(time * 55) * 3);
                    puppet.Set(Puppet.Head, -42, Mathf.Sin(time * 50) * 6);
                    puppet.Arms(-30, 0, 85, -30);
                    break;
                case SkillKind.ShieldWall:
                case SkillKind.StoneSkin:
                    puppet.Arms(-82, 46, 0, -70);
                    puppet.Turn(Puppet.Spine, 14);
                    puppet.Crouch(24, 12);
                    break;
                case SkillKind.Zap:
                    puppet.Set(Puppet.ArmR, -90, -4);
                    puppet.Set(Puppet.ForeR, 0);
                    puppet.Turn(Puppet.Spine, 0, -26 * peak);
                    puppet.Lunge(18, 0.8f);
                    break;
                case SkillKind.CartThrow:
                case SkillKind.Throw:
                    puppet.Arms(Mathf.Lerp(-165, -40, Mathf.Clamp01(k * 3)), 6, 0, -6);
                    puppet.Turn(Puppet.Spine, 34);
                    puppet.Lunge(34);
                    break;
                case SkillKind.Slam:
                    puppet.Arms(Mathf.Lerp(-150, -30, Mathf.Clamp01(k * 5)), 14, 0, -4);
                    puppet.Set(Puppet.Spine, 58);
                    puppet.Crouch(44, 14);
                    break;
                case SkillKind.Devour:
                    puppet.Arms(-110, 30, 0, -75 + Mathf.Sin(time * 26) * 14);
                    puppet.Set(Puppet.Spine, -6);
                    puppet.Set(Puppet.Head, 16 + Mathf.Sin(time * 26) * 18);
                    break;
                case SkillKind.Emp:
                    puppet.Arms(-60, 0, 110, -4);
                    puppet.Turn(Puppet.Spine, -20 * peak);
                    break;
            }
        }

        void Rock()
        {
            bool on = z.action == ZombieAction.ThrowWindup;
            rock.gameObject.SetActive(on);
            if (!on) return;
            rock.position = (puppet.Point(Puppet.HandL, new Vector3(0, -0.12f, 0)) + puppet.Point(Puppet.HandR, new Vector3(0, -0.12f, 0))) * 0.5f + Vector3.up * 0.18f;
            rock.localScale = Vector3.one * Mathf.Clamp01(Progress * 4);
        }

        /// <summary>The trailer makes the colour of a possessed body and of rage weaker, so the model is seen.</summary>
        public static float BodyTint { get; set; } = 1;

        void Paint(float time)
        {
            // Two drawn frames: a white figure, then an inked one.
            float hurt = time - hurtAt;
            Color c = default;
            if (hurt < 0.045f) c = new Color(1.3f, 1.25f, 1.15f, 1);
            else if (hurt < 0.09f) c = new Color(0.03f, 0.02f, 0.06f, 0.75f);
            else if (z.shieldLeft > 0 && z.Type == ZombieType.Tank) c = new Color(0.42f, 0.42f, 0.46f, 0.72f);
            else if (z.rageLeft > 0) c = new Color(1.6f, 0.15f, 0.05f, (0.28f + Mathf.Sin(time * 9) * 0.12f) * BodyTint);
            else if (z.possessed) c = new Color(1.1f, 0.2f, 1.3f, 0.3f * BodyTint);
            else if (z.slowLeft > 0) c = new Color(0.45f, 0.8f, 1.2f, 0.32f);
            else if (z.hasteLeft > 0) c = new Color(1.4f, 0.75f, 0.1f, 0.16f);
            puppet.Paint(c);
        }

        void Marks(float time, bool selected)
        {
            Vector3 feet = root.position;
            var danger = new Color(1.6f, 0.22f, 0.1f, 0.75f);
            float k = Progress;
            switch (z.action)
            {
                case ZombieAction.SlamWindup:
                case ZombieAction.SlamEcho: fx.Zone(Pos, ZombieAbilities.ZoneOf(z), danger, k); break;
                case ZombieAction.EmpWindup:
                    fx.Zone(Pos, z.ability[z.actionSlot].radius, new Color(0.5f, 0.6f, 2, 0.6f), k);
                    if (Random.value < 0.3f) fx.Lightning(Chest, Chest + Random.insideUnitSphere * 0.9f, new Color(0.7f, 0.8f, 2.5f), 0.06f, 0.08f);
                    break;
                case ZombieAction.GrabWindup: fx.Zone(Pos, z.ability[z.actionSlot].radius + 0.3f, danger, k); break;
                case ZombieAction.RamWindup: fx.Lane(Pos, z.actionTo, far * 2.4f, danger, k); break;
                case ZombieAction.ThrowWindup: fx.Lane(Pos, z.actionTo, 0.8f, new Color(1.5f, 0.6f, 0.1f, 0.5f), k); break;
                case ZombieAction.Leap: fx.Zone(z.actionTo, 0.8f, danger, k); break;
                case ZombieAction.Ram:
                    if (Random.value < 0.6f) fx.Smoke(feet, new Color(0.6f, 0.56f, 0.5f, 0.5f), 1, 0.4f, 0.7f, 0.5f);
                    break;
            }
            if (z.possessed || selected)
            {
                Color ring = z.possessed ? new Color(1.5f, 0.3f, 1.7f, 0.9f) : new Color(1.3f, 0.7f, 1.2f, 0.6f);
                float size = far * 2 + 0.7f + Mathf.Sin(time * 5) * 0.06f;
                fx.Floor(FxShape.Ring, feet + Vector3.up * 0.04f, ring, size, size);
            }
            if (z.shieldLeft > 0 && z.Type == ZombieType.Walking)
            {
                Vector3 front = new Vector3(z.facing.x, 0, z.facing.y);
                fx.Now(FxShape.Bubble, Chest + front * 0.3f, new Color(0.4f, 0.9f, 0.35f, 0.3f), 1.35f, true, Mathf.Repeat(time * 0.3f, 1));
            }
            if (z.Stunned)
                for (int i = 0; i < 3; i++)
                {
                    float a = time * 5 + i * 2.1f;
                    fx.Now(FxShape.Star, feet + new Vector3(Mathf.Cos(a) * 0.35f, height + 0.12f, Mathf.Sin(a) * 0.35f), new Color(1.8f, 1.5f, 0.4f, 1), 0.34f);
                }
            if (z.Has(MutationBehaviour.Siren))
                fx.Floor(FxShape.Ring, feet + Vector3.up * 0.05f, new Color(1.5f, 0.2f, 0.15f, 0.35f * (1 - Mathf.Repeat(time, 1))), Mathf.Repeat(time, 1) * 7, Mathf.Repeat(time, 1) * 7);

            bool boss = z.Type == ZombieType.Boss;
            if (!boss && z.hp >= z.maxHp * 0.999f) return;
            fx.Bar(feet + new Vector3(0, height + 0.42f, 0), boss ? 1.9f : 0.72f, z.hp / z.maxHp, z.possessed ? new Color(0.95f, 0.35f, 1) : new Color(1, 0.32f, 0.24f), boss ? 0.14f : 0.09f);
        }

        // ---- Death

        /// <summary>The body falls away from the blow.</summary>
        public void Kill(Vector2 from)
        {
            fall = (Pos - from).sqrMagnitude > 0.01f ? (Pos - from).normalized : -z.facing;
            root.gameObject.SetActive(true);
            if (rock != null) rock.gameObject.SetActive(false);
        }

        /// <summary>Returns false when there is nothing left to draw.</summary>
        public bool RenderCorpse(float dt)
        {
            corpse += dt;
            if (corpse >= CorpseSeconds) return false;
            float k = Mathf.Clamp01(corpse / FallSeconds), drop = k * k;
            puppet.Walk(Vector2.zero, dt, z.id);
            puppet.rate = 14;
            puppet.floating = true;
            puppet.Set(Puppet.Spine, 6);
            puppet.Set(Puppet.Head, -25, 30);
            puppet.Arms(-120, 0, 30, -20);
            puppet.Leg(Puppet.LegL, -24, 34, -8);
            puppet.Leg(Puppet.LegR, -6, 6, 10);
            Pos += fall * (dt * 2.4f * (1 - k));
            root.localPosition = BlockFactory.At(Pos, Mathf.Max(0, root.localPosition.y - dt * 5));
            // Backwards: the legs point to the hero.
            body.localRotation = Quaternion.Slerp(body.localRotation, BlockFactory.Look(-fall) * Quaternion.Euler(-86 + Mathf.Max(0, puppet.pack - 0.3f) * 70, 0, 0), drop);
            body.localPosition = new Vector3(0, thick * drop, 0);
            puppet.Apply(dt);
            float melt = Mathf.Clamp01((corpse - 0.75f) / (CorpseSeconds - 0.8f));
            puppet.Paint(new Color(0.25f, 0.32f, 0.12f, 0.35f * drop), melt);
            return true;
        }

        public void Destroy() => Object.Destroy(root.gameObject);
    }
}
