using System.Collections.Generic;
using TD.Entities;
using TD.Shared;
using UnityEngine;

namespace TD.Features
{
    /// <summary>Moves every zombie and swings its claws. A possessed zombie uses the same legs and claws.</summary>
    public sealed class ZombieSystem
    {
        const float SirenRadius = 5.5f;
        const float WoundSeconds = 4;
        const float BloodHp = 0.4f, BloodSpeed = 1.15f;
        const float FuryHp = 0.5f, FurySpeed = 1.25f;

        readonly MatchSim m;
        readonly List<ZombieState> sirens = new List<ZombieState>();
        bool smellsBlood;
        public ZombieSystem(MatchSim match) { m = match; }

        public void Tick(float dt)
        {
            m.abilities.Tick(dt);
            smellsBlood = m.hero.hp < m.hero.maxHp * BloodHp && m.hordeProgress.Perk(StatKind.Speed);
            sirens.Clear();
            foreach (ZombieState z in m.zombies) if (z.Alive && z.Has(MutationBehaviour.Siren)) sirens.Add(z);
            for (int i = 0; i < m.zombies.Count; i++)
            {
                ZombieState z = m.zombies[i];
                if (!z.Alive) continue;
                TickTimers(z, dt);
                if (z.onCart) continue;
                if (z.knock.sqrMagnitude > 0.01f)
                {
                    z.pos = m.Grid.Move(z.pos, z.knock * dt, z.def.radius, MaskOf(z));
                    z.knock = Vector2.MoveTowards(z.knock, Vector2.zero, 25 * dt);
                }
                if (z.Stunned) { z.momentum = 0; continue; }
                if (m.abilities.TickAction(z, dt)) continue;
                if (z.windupLeft > 0)
                {
                    z.windupLeft -= dt;
                    if (z.windupLeft <= 0) Strike(z);
                    continue;
                }
                Walk(z, z.possessed ? z.moveInput : Think(z), dt);
            }
        }

        static void TickTimers(ZombieState z, float dt)
        {
            z.attackCd -= dt;
            z.stunLeft -= dt;
            z.slowLeft -= dt;
            z.shieldLeft -= dt;
            z.rageLeft -= dt;
            z.hasteLeft -= dt;
            for (int k = 0; k < z.abilityCd.Length; k++) z.abilityCd[k] -= dt;
        }

        PassMask MaskOf(ZombieState z)
        {
            if (z.climbing) return PassMask.Climber;
            CellType t = m.Grid.At(StoreGrid.CellOf(z.pos));
            return t == CellType.Shelf || t == CellType.Counter || t == CellType.Rubble ? PassMask.Climber : PassMask.Zombie;
        }

        // ---- Decisions

        Vector2 Think(ZombieState z)
        {
            PackState p = m.horde.Pack(z.packId);
            if (p == null) return Vector2.zero;
            z.climbing = z.Type == ZombieType.Runner;
            if (z.carriesCore) return Follow(z, m.horde.exitField, p);

            Vector2 toHero = m.hero.pos - z.pos;
            float dist = toHero.magnitude;
            bool sees = dist < z.def.vision && m.Grid.HasSight(z.pos, m.hero.pos);
            if (sees && InReachOfHero(z))
            {
                StartAttack(z, new AttackTarget(TargetKind.Hero));
                return Vector2.zero;
            }
            if (m.abilities.AutoUse(z, dist, sees)) return Vector2.zero;

            bool siege = p.order == PackOrder.Siege;
            if (siege && StructureInReach(z, out AttackTarget structure))
            {
                StartAttack(z, structure);
                return Vector2.zero;
            }
            float chase = z.Type == ZombieType.Boss ? 5.5f : siege ? 2.2f : 7;
            if (sees && dist < chase && m.Grid.HasWalkLine(z.pos, m.hero.pos, z.def.radius * 0.9f, MaskOf(z))) return toHero.normalized;
            return Follow(z, p.field, p);
        }

        Vector2 Follow(ZombieState z, FlowField field, PackState p)
        {
            Vector2Int cell = StoreGrid.CellOf(z.pos);
            if (!field.Next(cell, out Vector2Int next)) return Vector2.zero;
            CellType t = m.Grid.At(next);
            if (!MaskOf(z).Allows(t) || (t == CellType.Rubble && !z.climbing && m.Grid.At(cell) != CellType.Rubble))
            {
                AttackTarget block = TargetAt(next, z.def);
                if (block.kind == TargetKind.None) return Vector2.zero;
                if (DistanceToCell(z.pos, next) <= z.def.attackRange)
                {
                    StartAttack(z, block);
                    return Vector2.zero;
                }
            }
            return Geometry.SafeNormalize(StoreGrid.Center(next) - z.pos, Vector2.zero);
        }

        // ---- Attacks

        public bool InReachOfHero(ZombieState z) =>
            Vector2.Distance(z.pos, m.hero.pos) <= z.def.attackRange + m.hero.def.radius && m.Grid.HasSight(z.pos, m.hero.pos);

        static float DistanceToCell(Vector2 p, Vector2Int c)
        {
            float dx = Mathf.Max(c.x - p.x, 0, p.x - c.x - 1), dy = Mathf.Max(c.y - p.y, 0, p.y - c.y - 1);
            return Mathf.Sqrt(dx * dx + dy * dy);
        }

        AttackTarget TargetAt(Vector2Int c, ZombieDef by)
        {
            int id = m.Grid.OccupantAt(c);
            switch (m.Grid.At(c))
            {
                case CellType.Generator: return new AttackTarget(TargetKind.Generator);
                case CellType.Tower: return new AttackTarget(TargetKind.Tower, id);
                case CellType.Rubble: return new AttackTarget(TargetKind.Rubble, id);
                case CellType.Boards: return new AttackTarget(TargetKind.Boards, id);
                case CellType.Shelf when by.BreaksShelves: return new AttackTarget(TargetKind.Shelf, id);
                default: return default;
            }
        }

        bool StructureInReach(ZombieState z, out AttackTarget target)
        {
            foreach (Vector2Int c in m.map.generatorCells)
                if (DistanceToCell(z.pos, c) <= z.def.attackRange) { target = new AttackTarget(TargetKind.Generator); return true; }
            foreach (TowerState t in m.towers)
            {
                if (t.hp <= 0 || t.Hijacked || (!t.InReach && !(t.OnShelf && z.def.BreaksShelves)) || DistanceToCell(z.pos, t.cell) > z.def.attackRange) continue;
                target = t.OnShelf ? new AttackTarget(TargetKind.Shelf, t.shelfId) : new AttackTarget(TargetKind.Tower, t.id);
                return true;
            }
            target = default;
            return false;
        }

        public bool StartAttack(ZombieState z, AttackTarget target)
        {
            z.momentum = 0;
            if (z.attackCd > 0 || z.windupLeft > 0) return false;
            z.attackTarget = target;
            z.windupLeft = z.def.attackWindup;
            z.attackCd = z.def.attackCooldown / m.hordeProgress.StatMult(StatKind.AttackSpeed);
            if (z.hp < z.maxHp * FuryHp && m.hordeProgress.Perk(StatKind.AttackSpeed)) z.attackCd /= FurySpeed;
            z.revealed = true;
            Vector2 at = PointOf(target, z.pos + z.facing);
            z.facing = Geometry.SafeNormalize(at - z.pos, z.facing);
            m.Emit(MatchEventType.ZombieAttack, z.id, z.pos, at, z.def.attackWindup);
            return true;
        }

        /// <summary>A swing of the player's zombie hits what is in front of it.</summary>
        public CommandResult AttackForward(ZombieState z)
        {
            if (z.attackCd > 0 || z.windupLeft > 0 || z.Stunned || z.action != ZombieAction.None) return CommandResult.NotAllowed;
            AttackTarget target = default;
            if (InReachOfHero(z)) target = new AttackTarget(TargetKind.Hero);
            else
                for (float d = 0.3f; d <= z.def.attackRange + 0.2f && target.kind == TargetKind.None; d += 0.2f)
                    target = TargetAt(StoreGrid.CellOf(z.pos + z.facing * d), z.def);
            StartAttack(z, target);
            return CommandResult.Ok;
        }

        Vector2 PointOf(AttackTarget t, Vector2 fallback)
        {
            switch (t.kind)
            {
                case TargetKind.Hero: return m.hero.pos;
                case TargetKind.Generator: return m.generator.pos;
                case TargetKind.Tower: return m.FindTower(t.id)?.pos ?? fallback;
                case TargetKind.Shelf:
                case TargetKind.Rubble: return m.map.shelves[t.id].Center;
                case TargetKind.Boards: return m.map.entrances[t.id].pos;
                default: return fallback;
            }
        }

        void Strike(ZombieState z)
        {
            z.windupLeft = 0;
            // The windup is the hero's chance to step back.
            if (z.attackTarget.kind == TargetKind.Hero &&
                Vector2.Distance(z.pos, m.hero.pos) > z.def.attackRange + m.hero.def.radius + 0.25f) return;
            float damage = z.damage * (z.possessed ? m.balance.possessedDamage : 1) * (z.rageLeft > 0 ? 1.25f : 1);
            bool bitten = m.combat.Hurt(z.attackTarget, damage, z.def.structureDamage * m.hordeProgress.StatMult(StatKind.Structure), z.pos, WaveLog.Claws(z));
            if (bitten && m.hordeProgress.Perk(StatKind.Damage)) m.hero.woundLeft = WoundSeconds;
            if (bitten && z.Has(MutationBehaviour.ToxicBite)) m.combat.PoisonHero(z.mutation.behaviourPower, 4);
        }

        // ---- Legs

        void Walk(ZombieState z, Vector2 dir, float dt)
        {
            CellType under = m.Grid.At(StoreGrid.CellOf(z.pos));
            if (under == CellType.Wall || under == CellType.Tower || under == CellType.Boards || under == CellType.Generator)
                z.pos = m.Grid.NearestFree(z.pos, PassMask.Zombie);

            float speed = z.speed;
            if (z.possessed) speed *= m.balance.possessedSpeed;
            if (z.slowLeft > 0 && !z.Steady) speed *= z.slowFactor;
            if (smellsBlood) speed *= BloodSpeed;
            if (z.rageLeft > 0) speed *= m.balance.rageSpeed;
            if (z.shieldLeft > 0) speed *= 0.8f;
            if (z.hasteLeft > 0) speed *= z.haste;
            foreach (ZombieState o in sirens)
            {
                if (Vector2.Distance(o.pos, z.pos) > SirenRadius) continue;
                speed *= 1 + o.mutation.behaviourPower;
                break;
            }
            if (z.carriesCore) speed *= m.balance.coreZombieSpeed;
            if (under == CellType.Shelf || under == CellType.Counter) speed *= 0.65f;
            else if (under == CellType.Rubble) speed *= 0.75f;
            speed *= Momentum(z, dir, dt);

            bool moving = dir.sqrMagnitude > 0.01f;
            if (moving)
            {
                Vector2 look = z.possessed ? z.facing : dir;
                z.facing = Geometry.SafeNormalize(Vector2.Lerp(z.facing, look, 10 * dt), look);
            }
            Vector2 delta = dir * speed * dt;
            foreach (ZombieState o in m.zombies)
            {
                if (o == z || !o.Alive) continue;
                Vector2 d = z.pos - o.pos;
                float gap = z.def.radius + o.def.radius;
                if (d.sqrMagnitude >= gap * gap) continue;
                gap -= d.magnitude;
                Vector2 away = Geometry.SafeNormalize(d, z.id > o.id ? Vector2.right : Vector2.left);
                delta += away * Mathf.Min(gap * 0.35f, 0.06f) * (o.def.radius / z.def.radius);
            }
            z.pos = m.Grid.Move(z.pos, delta, z.def.radius * 0.9f, MaskOf(z));
        }

        // Rollerblades: fast on a straight aisle, clumsy in turns.
        static float Momentum(ZombieState z, Vector2 dir, float dt)
        {
            if (!z.Has(MutationBehaviour.Momentum)) return 1;
            bool straight = dir.sqrMagnitude > 0.01f && Vector2.Dot(dir.normalized, z.facing) > 0.9f;
            z.momentum = Mathf.Clamp01(z.momentum + (straight ? dt * 0.6f : -dt * 3));
            return 0.85f + z.momentum * z.mutation.behaviourPower;
        }
    }
}
