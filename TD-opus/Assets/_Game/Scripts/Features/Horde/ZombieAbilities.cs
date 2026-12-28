using System.Collections.Generic;
using TD.Entities;
using TD.Shared;
using UnityEngine;

namespace TD.Features
{
    /// <summary>A puddle left by a toxic body. It hurts only the hero.</summary>
    public sealed class ToxicCloud
    {
        public int id;
        public Vector2 pos;
        public float radius, left, total, perSecond;
    }

    /// <summary>
    /// Three skills of every type. The first one is always known, the others are learned from cards.
    /// Zombies use them on their own. Each has a visible warning and an answer.
    /// </summary>
    public sealed class ZombieAbilities
    {
        const float LeapSeconds = 0.45f;
        const float RamSpeed = 11;
        const float SlamWindup = 0.6f;
        const float GrabWindup = 0.4f;
        const float ThrowWindup = 0.7f;
        const float EmpWindup = 1;
        const float BatteryRadius = 5;
        // Rules of the second and the third star.
        const float EchoSeconds = 0.6f, EchoRadius = 1.5f, EchoPower = 0.6f, SlamDark = 2.5f;
        const float RamShockRadius = 3, RamDark = 3;
        const float SecondCable = 0.6f, CableDark = 3;
        const float FanDegrees = 17;
        const int CartRiders = 2;

        readonly MatchSim m;
        public readonly List<ToxicCloud> clouds = new List<ToxicCloud>();
        public ZombieAbilities(MatchSim match) { m = match; }

        public void Tick(float dt)
        {
            for (int i = clouds.Count - 1; i >= 0; i--)
            {
                ToxicCloud c = clouds[i];
                c.left -= dt;
                if (Vector2.Distance(c.pos, m.hero.pos) < c.radius) m.combat.PoisonHero(c.perSecond, 0.4f);
                if (c.left <= 0) clouds.RemoveAt(i);
            }
        }

        // ---- When the horde uses them on its own

        /// <summary>Every skill is used as soon as it is ready and has a target. No order is needed.</summary>
        public bool AutoUse(ZombieState z, float heroDistance, bool seesHero)
        {
            for (int i = 0; i < z.def.abilities.Length; i++)
            {
                if (z.abilityCd[i] > 0 || !z.learned[i]) continue;
                SkillStar s = z.ability[i];
                Vector2 target = m.hero.pos;
                bool use = false;
                switch (z.def.abilities[i].kind)
                {
                    case SkillKind.ShieldWall: use = NearTrouble(z, heroDistance); break;
                    case SkillKind.Grab: use = seesHero && heroDistance < s.radius; break;
                    case SkillKind.Pounce: use = seesHero && heroDistance > 1.8f && heroDistance < s.radius; break;
                    case SkillKind.Screech: use = seesHero && heroDistance < 9 && FriendsNear(z, s.radius) >= 2; break;
                    case SkillKind.Ram: use = RamTarget(z, s, heroDistance, seesHero, out target); break;
                    case SkillKind.Throw: use = ThrowTarget(z, s, heroDistance, seesHero, out target); break;
                    case SkillKind.StoneSkin: use = z.hp < z.maxHp * 0.7f && NearTrouble(z, heroDistance); break;
                    case SkillKind.Hijack: use = HijackTarget(z, s) != null; break;
                    case SkillKind.Zap: use = seesHero && heroDistance > 1.5f && heroDistance < s.radius; break;
                    case SkillKind.Emp: use = TowersNear(z.pos, s.radius) >= 1; break;
                    case SkillKind.Slam: use = heroDistance < s.radius * 0.8f || TowersNear(z.pos, s.radius, true) >= 2; break;
                    case SkillKind.CartThrow: use = seesHero && heroDistance > 4 && heroDistance < s.radius; break;
                    case SkillKind.Devour: use = z.hp < z.maxHp * 0.65f && Prey(z, s.radius) != null; break;
                }
                if (use && Use(z, i, target) == CommandResult.Ok) return true;
            }
            return false;
        }

        bool NearTrouble(ZombieState z, float heroDistance)
        {
            if (heroDistance < 6) return true;
            return TowersNear(z.pos, 7) > 0;
        }

        int TowersNear(Vector2 p, float range, bool inReach = false)
        {
            int n = 0;
            foreach (TowerState t in m.towers) if (t.hp > 0 && t.powered && (inReach ? t.InReach : !t.Flat) && Vector2.Distance(t.pos, p) <= range) n++;
            return n;
        }

        int FriendsNear(ZombieState z, float range)
        {
            int n = 0;
            foreach (ZombieState o in m.zombies) if (o != z && o.Alive && o.hasteLeft <= 0 && Vector2.Distance(o.pos, z.pos) <= range) n++;
            return n;
        }

        bool RamTarget(ZombieState z, SkillStar s, float heroDistance, bool seesHero, out Vector2 target)
        {
            target = m.hero.pos;
            if (seesHero && heroDistance > 2 && heroDistance < s.radius) return true;
            // The hero hides behind a shelf: drop it on them.
            if (heroDistance < 5 && m.Grid.At(StoreGrid.CellOf(z.pos + (target - z.pos).normalized)) == CellType.Shelf) return true;
            TowerState t = m.horde.TowerNear(z.pos, s.radius * 0.8f, skipPillars: true);
            if (t != null && m.Grid.HasSight(z.pos, t.pos)) { target = t.pos; return true; }
            foreach (EntranceState e in m.map.entrances)
                if (e.open && e.boards > 0 && Vector2.Distance(e.pos, z.pos) < 4 && m.Grid.At(StoreGrid.CellOf(z.pos)) == CellType.Outside) { target = e.pos; return true; }
            return false;
        }

        bool ThrowTarget(ZombieState z, SkillStar s, float heroDistance, bool seesHero, out Vector2 target)
        {
            target = m.hero.pos;
            if (seesHero && heroDistance > 3 && heroDistance < s.radius) return true;
            TowerState t = m.horde.TowerNear(z.pos, s.radius * 0.8f, true);
            if (t == null || !m.Grid.HasSight(z.pos, t.pos)) return false;
            target = t.pos;
            return true;
        }

        TowerState HijackTarget(ZombieState z, SkillStar s)
        {
            TowerState t = m.horde.TowerNear(z.pos, s.radius);
            return t != null && t.powered && m.Grid.HasSight(z.pos, t.pos) ? t : null;
        }

        TowerState NextTower(ZombieState z, TowerState last, float range)
        {
            TowerState best = null;
            foreach (TowerState t in m.towers)
            {
                float d = Vector2.Distance(t.pos, z.pos);
                if (t == last || t.hp <= 0 || t.Flat || t.Hijacked || !t.powered || d > range || !m.Grid.HasSight(z.pos, t.pos)) continue;
                range = d;
                best = t;
            }
            return best;
        }

        void Plug(ZombieState z, TowerState t, float seconds)
        {
            Begin(z, ZombieAction.Hijack, seconds, t.pos);
            z.hijackTowerId = t.id;
            t.hijackerId = z.id;
            m.Emit(MatchEventType.TowerHijacked, t.id, z.pos, t.pos);
        }

        // The cable burned out by itself: nobody has cut it.
        void CableEnds(ZombieState z, TowerState t, SkillStar s, int star)
        {
            FreeTower(t);
            if (star >= 3)
            {
                t.offLeft = CableDark;
                m.Emit(MatchEventType.TowerDisabled, t.id, t.pos, z.pos, CableDark);
            }
            if (star < 2 || z.repeated) return;
            TowerState next = NextTower(z, t, s.radius);
            if (next == null) return;
            z.repeated = true;
            Plug(z, next, s.duration * SecondCable);
        }

        /// <summary>The boss with the third star of devouring needs bodies to raise.</summary>
        public bool RoarRaises
        {
            get
            {
                foreach (SkillDef s in m.db.Zombie(ZombieType.Boss).abilities)
                    if (s.kind == SkillKind.Devour) return m.hordeProgress.Stars(s.id) >= 3;
                return false;
            }
        }

        ZombieState Prey(ZombieState boss, float range)
        {
            ZombieState best = null;
            foreach (ZombieState z in m.zombies)
            {
                float d = Vector2.Distance(z.pos, boss.pos);
                if (z == boss || !z.Alive || z.possessed || z.carriesCore || d > range) continue;
                range = d;
                best = z;
            }
            return best;
        }

        // ---- Start

        public CommandResult Use(ZombieState z, int slot, Vector2 target)
        {
            if (slot < 0 || slot >= z.def.abilities.Length) return CommandResult.Invalid;
            SkillDef def = z.def.abilities[slot];
            if (def.Passive || !z.learned[slot]) return CommandResult.NotAllowed;
            if (z.abilityCd[slot] > 0 || z.Stunned || z.action != ZombieAction.None || z.carriesCore) return CommandResult.NotAllowed;
            SkillStar s = z.ability[slot];
            Vector2 dir = Geometry.SafeNormalize(target - z.pos, z.facing);
            z.actionSlot = slot;
            z.repeated = false;
            int star = z.abilityStar[slot];
            switch (def.kind)
            {
                case SkillKind.ShieldWall:
                    foreach (ZombieState o in m.zombies)
                    {
                        if (!o.Alive || o.Type != ZombieType.Walking || Vector2.Distance(o.pos, z.pos) > s.radius) continue;
                        o.shieldLeft = s.duration;
                        o.shieldPower = s.power;
                        o.abilityCd[slot] = s.cooldown;
                    }
                    break;
                case SkillKind.Grab:
                    Begin(z, ZombieAction.GrabWindup, GrabWindup, target);
                    break;
                case SkillKind.Pounce:
                    Leap(z, target, s.radius);
                    break;
                case SkillKind.Screech:
                    foreach (ZombieState o in m.zombies)
                    {
                        if (!o.Alive || Vector2.Distance(o.pos, z.pos) > s.radius) continue;
                        o.hasteLeft = s.duration;
                        o.haste = 1 + s.power;
                    }
                    break;
                case SkillKind.Ram:
                    Begin(z, ZombieAction.RamWindup, s.duration, z.pos + dir * s.radius);
                    break;
                case SkillKind.Throw:
                    Begin(z, ZombieAction.ThrowWindup, ThrowWindup, z.pos + dir * s.radius);
                    break;
                case SkillKind.StoneSkin:
                    z.shieldLeft = s.duration;
                    z.shieldPower = Mathf.Min(0.85f, s.power);
                    break;
                case SkillKind.Hijack:
                    TowerState t = HijackTarget(z, s);
                    if (t == null) return CommandResult.Invalid;
                    Plug(z, t, s.duration);
                    break;
                case SkillKind.Zap:
                    ProjectileState spark = m.shots.Spawn(ProjectileKind.Spark, z.pos + dir * (z.def.radius + 0.3f), dir * 8.5f, s.power, s.radius);
                    spark.harm = WaveLog.Skill(z);
                    spark.slowSeconds = s.duration;
                    spark.slow = s.slow;
                    break;
                case SkillKind.Emp:
                    Begin(z, ZombieAction.EmpWindup, EmpWindup, z.pos);
                    break;
                case SkillKind.Slam:
                    Begin(z, ZombieAction.SlamWindup, SlamWindup, z.pos);
                    break;
                case SkillKind.CartThrow:
                    for (int i = star >= 3 ? -1 : 0; i <= (star >= 3 ? 1 : 0); i++)
                    {
                        Vector2 way = Turn(dir, i * FanDegrees);
                        ProjectileState cart = m.shots.Spawn(ProjectileKind.Cart, z.pos + way * (z.def.radius + 0.4f), way * 11, s.power, s.radius);
                        cart.harm = WaveLog.Skill(z);
                        cart.knock = 7;
                        if (star >= 2 && i == 0) cart.riders = CartRiders;
                    }
                    break;
                case SkillKind.Devour:
                    ZombieState prey = Prey(z, s.radius);
                    if (prey == null) return CommandResult.Invalid;
                    z.steady = star >= 2;
                    if (star >= 3) m.clutches.Hatch();
                    m.combat.HurtZombie(prey, 9999, DamageSource.Horde, z.pos);
                    z.hp = Mathf.Min(z.maxHp, z.hp + s.power);
                    z.rageLeft = s.duration;
                    break;
                default: return CommandResult.Invalid;
            }
            z.facing = dir;
            z.windupLeft = 0;
            z.revealed = true;
            z.abilityCd[slot] = s.cooldown;
            m.Emit(MatchEventType.ZombieSkill, z.id, z.pos, target, (int)def.kind);
            return CommandResult.Ok;
        }

        static Vector2 Turn(Vector2 d, float degrees)
        {
            float a = degrees * Mathf.Deg2Rad, c = Mathf.Cos(a), s = Mathf.Sin(a);
            return new Vector2(d.x * c - d.y * s, d.x * s + d.y * c);
        }

        void Leap(ZombieState z, Vector2 target, float range) =>
            Begin(z, ZombieAction.Leap, LeapSeconds, m.Grid.NearestFree(z.pos + Vector2.ClampMagnitude(target - z.pos, range), PassMask.Zombie));

        static void Begin(ZombieState z, ZombieAction action, float seconds, Vector2 to)
        {
            z.action = action;
            z.actionLeft = z.actionTotal = seconds;
            z.actionFrom = z.pos;
            z.actionTo = to;
            z.actionHitHero = false;
        }

        // ---- Progress

        /// <summary>Returns true while the zombie is busy with an ability.</summary>
        public bool TickAction(ZombieState z, float dt)
        {
            if (z.action == ZombieAction.None) return false;
            z.actionLeft -= dt;
            SkillStar s = z.ability[z.actionSlot];
            int star = z.abilityStar[z.actionSlot];
            switch (z.action)
            {
                case ZombieAction.Leap:
                    z.pos = Vector2.Lerp(z.actionTo, z.actionFrom, Mathf.Clamp01(z.actionLeft / z.actionTotal));
                    if (z.actionLeft > 0) return true;
                    z.action = ZombieAction.None;
                    if (Vector2.Distance(z.pos, m.hero.pos) < 1.1f && m.combat.HurtHero(s.power, z.actionFrom, WaveLog.Skill(z), 3))
                    {
                        if (star >= 2) m.combat.SlowHero(1 - s.slow, s.duration);
                    }
                    else if (star >= 3 && !z.repeated && Vector2.Distance(z.pos, m.hero.pos) < s.radius)
                    {
                        z.repeated = true;
                        Leap(z, m.hero.pos, s.radius);
                    }
                    return true;
                case ZombieAction.RamWindup:
                    if (z.actionLeft > 0) return true;
                    Begin(z, ZombieAction.Ram, s.radius / RamSpeed, z.actionTo);
                    return true;
                case ZombieAction.Ram:
                    if (Ram(z, s, star, dt) && z.actionLeft > 0) return true;
                    z.action = ZombieAction.None;
                    if (star >= 3 && !z.Stunned) Darken(z.pos, RamShockRadius, RamDark);
                    return true;
                case ZombieAction.Hijack:
                    TowerState t = m.FindTower(z.hijackTowerId);
                    if (t == null) { z.action = ZombieAction.None; z.hijackTowerId = -1; }
                    else if (z.actionLeft <= 0) CableEnds(z, t, s, star);
                    return true;
            }
            if (z.actionLeft > 0) return true;
            ZombieAction done = z.action;
            z.action = ZombieAction.None;
            switch (done)
            {
                case ZombieAction.GrabWindup:
                    if (Vector2.Distance(z.pos, m.hero.pos) < s.radius + 0.3f && m.combat.HurtHero(s.power, z.pos, WaveLog.Skill(z))) m.combat.SlowHero(0.25f, s.duration);
                    break;
                case ZombieAction.ThrowWindup:
                    Vector2 dir = Geometry.SafeNormalize(z.actionTo - z.pos, z.facing);
                    ProjectileState debris = m.shots.Spawn(ProjectileKind.Debris, z.pos + dir * (z.def.radius + 0.4f), dir * 10, s.power, s.radius);
                    debris.knock = 6;
                    debris.harm = WaveLog.Skill(z);
                    break;
                case ZombieAction.EmpWindup:
                    SwitchOff(z.pos, s.radius, s.duration);
                    m.Emit(MatchEventType.SkillHit, z.id, z.pos, z.pos, s.radius);
                    break;
                case ZombieAction.SlamWindup:
                    Slam(z, s.radius, s.power, star);
                    if (star >= 2) Begin(z, ZombieAction.SlamEcho, EchoSeconds, z.pos);
                    break;
                case ZombieAction.SlamEcho:
                    Slam(z, s.radius * EchoRadius, s.power * EchoPower, star);
                    break;
            }
            return true;
        }

        /// <summary>Radius of the danger zone that the current action shows on the floor.</summary>
        public static float ZoneOf(ZombieState z) => z.ability[z.actionSlot].radius * (z.action == ZombieAction.SlamEcho ? EchoRadius : 1);

        void Slam(ZombieState z, float radius, float power, int star)
        {
            if (Vector2.Distance(z.pos, m.hero.pos) < radius + m.hero.def.radius) m.combat.HurtHero(power, z.pos, WaveLog.Skill(z), 9);
            for (int i = 0; i < m.towers.Count; i++)
                if (m.towers[i].InReach && Vector2.Distance(z.pos, m.towers[i].pos) < radius) m.combat.HurtTower(m.towers[i], power * 1.5f);
            m.Emit(MatchEventType.SkillHit, z.id, z.pos, z.pos, radius);
            if (star >= 3) Darken(z.pos, radius, SlamDark);
        }

        void Darken(Vector2 p, float radius, float seconds)
        {
            SwitchOff(p, radius, seconds);
            m.Emit(MatchEventType.Shock, 0, p, value: radius);
        }

        void SwitchOff(Vector2 p, float radius, float seconds)
        {
            foreach (TowerState t in m.towers)
            {
                if (t.hp <= 0 || t.Flat || Vector2.Distance(t.pos, p) > radius) continue;
                t.offLeft = Mathf.Max(t.offLeft, seconds);
                m.Emit(MatchEventType.TowerDisabled, t.id, t.pos, p, seconds);
            }
        }

        // Returns false when the run is over.
        bool Ram(ZombieState z, SkillStar s, int star, float dt)
        {
            Vector2 dir = Geometry.SafeNormalize(z.actionTo - z.actionFrom, z.facing);
            Vector2 step = dir * (RamSpeed * dt);
            Vector2Int ahead = StoreGrid.CellOf(z.pos + dir * (z.def.radius + 0.25f) + step);
            if (!z.actionHitHero && Vector2.Distance(z.pos + step, m.hero.pos) < z.def.radius + m.hero.def.radius + 0.2f)
                z.actionHitHero = m.combat.HurtHero(s.power, z.pos, WaveLog.Skill(z), 10);
            switch (m.Grid.At(ahead))
            {
                case CellType.Floor:
                case CellType.Outside:
                    z.pos = m.Grid.Move(z.pos, step, z.def.radius * 0.8f, PassMask.Climber);
                    return true;
                case CellType.Rubble:
                    m.combat.HurtRubble(m.map.shelves[m.Grid.OccupantAt(ahead)], 1000);
                    return true;
                case CellType.Boards:
                    m.combat.HurtBoards(m.map.entrances[m.Grid.OccupantAt(ahead)], s.power * 5);
                    return m.Grid.At(ahead) != CellType.Boards;
                case CellType.Tower:
                    m.combat.HurtTower(m.FindTower(m.Grid.OccupantAt(ahead)), s.power * 3);
                    return false;
                case CellType.Shelf:
                    ShelfState shelf = m.map.shelves[m.Grid.OccupantAt(ahead)];
                    if (!shelf.CanTopple) break;
                    m.shelves.Topple(shelf, dir, 1, true);
                    // With the second star the shelf is only a door for him.
                    return star >= 2;
                case CellType.Generator:
                    m.combat.HurtGenerator(s.power * 1.5f, WaveLog.Skill(z));
                    break;
            }
            // Bait the charge into a wall and he is yours.
            m.combat.Stun(z, 2);
            return false;
        }

        // ---- Skills without a button

        static int SlotOf(ZombieState z, SkillKind kind)
        {
            for (int i = 0; i < z.def.abilities.Length; i++)
                if (z.learned[i] && z.def.abilities[i].kind == kind) return i;
            return -1;
        }

        /// <summary>A runner hops away from one shot, then has to catch its breath. Melee and shelves always hit.</summary>
        public bool Dodge(ZombieState z, Vector2 from)
        {
            int slot = SlotOf(z, SkillKind.Evade);
            if (slot < 0 || z.abilityCd[slot] > 0 || z.Stunned) return false;
            z.abilityCd[slot] = z.ability[slot].cooldown;
            Vector2 d = Geometry.SafeNormalize(z.pos - from, z.facing);
            z.knock += new Vector2(-d.y, d.x) * ((z.id & 1) == 0 ? z.ability[slot].power : -z.ability[slot].power);
            m.Emit(MatchEventType.ZombieSkill, z.id, z.pos, from, (int)SkillKind.Evade);
            return true;
        }

        public void OnZombieDied(ZombieState z)
        {
            int slot = SlotOf(z, SkillKind.ToxicDeath);
            if (slot >= 0)
            {
                SkillStar s = z.ability[slot];
                clouds.Add(new ToxicCloud { id = m.NewId(), pos = z.pos, radius = s.radius, left = s.duration, total = s.duration, perSecond = s.power });
                m.Emit(MatchEventType.ToxicCloud, z.id, z.pos, value: s.radius);
            }
            if (z.Has(MutationBehaviour.Battery)) SwitchOff(z.pos, BatteryRadius, z.mutation.behaviourPower);
        }

        // ---- Interruption

        public void Interrupt(ZombieState z)
        {
            if (z.action == ZombieAction.Hijack)
            {
                TowerState t = m.FindTower(z.hijackTowerId);
                if (t != null) { FreeTower(t); return; }
                z.hijackTowerId = -1;
            }
            z.action = ZombieAction.None;
        }

        public void FreeTower(TowerState t)
        {
            if (t == null || !t.Hijacked) return;
            ZombieState z = m.FindZombie(t.hijackerId) ?? m.zombies.Find(o => o.id == t.hijackerId);
            t.hijackerId = -1;
            if (z != null)
            {
                z.action = ZombieAction.None;
                z.hijackTowerId = -1;
            }
            m.Emit(MatchEventType.TowerFreed, t.id, t.pos);
        }

        /// <summary>A melee swing through the cable frees the tower and shocks the thief.</summary>
        public void CutCables(Vector2 at, float radius)
        {
            for (int i = 0; i < m.towers.Count; i++)
            {
                TowerState t = m.towers[i];
                ZombieState z = t.Hijacked ? m.FindZombie(t.hijackerId) : null;
                if (z == null || Geometry.DistanceToSegment(at, z.pos, t.pos) > radius) continue;
                FreeTower(t);
                m.combat.Stun(z, 1.5f);
            }
        }
    }
}
