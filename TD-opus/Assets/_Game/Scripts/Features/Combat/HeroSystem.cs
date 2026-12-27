using TD.Entities;
using TD.Shared;
using UnityEngine;

namespace TD.Features
{
    /// <summary>Movement and weapons of the hero.</summary>
    public sealed class HeroSystem
    {
        const int HeavyEvery = 4;
        const float HeavyStun = 0.9f;

        readonly MatchSim m;
        HeroState H => m.hero;
        public HeroSystem(MatchSim match) { m = match; }

        public void Spawn()
        {
            HeroDef def = m.db.hero;
            H.def = def;
            H.pos = H.prevPos = m.Grid.NearestFree(m.map.heroSpawn, PassMask.Free);
            H.melee = m.db.Weapon(m.config.heroLoadout.melee);
            H.ranged = m.db.Weapon(m.config.heroLoadout.ranged);
            H.gear = m.db.Gear(m.config.heroLoadout.gear);
            H.parts = m.balance.startParts + (H.gear != null ? H.gear.startParts : 0);
            RefreshStats();
            H.hp = H.maxHp;
        }

        public void RefreshStats()
        {
            RunProgress p = m.heroProgress;
            GearDef g = H.gear;
            float max = (H.def.maxHp + p.Stat(StatKind.MaxHp)) * (g != null ? g.hpMult : 1);
            H.hp += Mathf.Max(0, max - H.maxHp);
            H.maxHp = max;
            H.damageMult = p.StatMult(StatKind.Damage);
            H.speedMult = p.StatMult(StatKind.Speed) * (g != null ? g.speedMult : 1);
            H.towerMult = p.StatMult(StatKind.TowerDamage);
            H.cooldownMult = 1 / p.StatMult(StatKind.SkillCooldown);
            H.lootMult = p.StatMult(StatKind.Loot) * (g != null ? g.lootMult : 1);
            H.regen = p.Stat(StatKind.Regen);
            H.dashFull = H.def.dashCooldown * (g != null ? g.dashCooldownMult : 1);
            H.dashCharges = p.Perk(StatKind.Speed) ? 2 : 1;
            for (int i = 0; i < HeroState.SkillCount; i++)
            {
                H.skillStars[i] = p.Stars(H.def.skills[i].id);
                H.skill[i] = p.Skill(H.def.skills[i], H.skillStars[i]);
            }
        }

        public void Tick(float dt)
        {
            H.meleeCd -= dt;
            H.rangedCd -= dt;
            H.dashCd -= dt;
            H.slowLeft -= dt;
            m.combat.TickPoison(dt);
            H.woundLeft -= dt;
            if (H.Alive && H.woundLeft <= 0) H.hp = Mathf.Min(H.maxHp, H.hp + H.regen * dt);
            if (H.Riding) return;
            if (H.Dashing)
            {
                H.dashLeft -= dt;
                H.pos = Vector2.Lerp(H.dashTo, H.dashFrom, Mathf.Clamp01(H.dashLeft / H.def.dashSeconds));
                return;
            }
            float speed = H.def.speed * H.speedMult;
            if (H.slowLeft > 0) speed *= H.slowFactor;
            if (H.carriesCore) speed *= m.balance.coreHeroSpeed;
            if (m.Grid.At(StoreGrid.CellOf(H.pos)) == CellType.Rubble) speed *= H.def.rubbleSpeed;
            Vector2 delta = (H.moveInput * speed + H.knock) * dt;
            H.knock = Vector2.MoveTowards(H.knock, Vector2.zero, 25 * dt);

            // Bodies are soft walls: a crowd really can corner the hero.
            foreach (ZombieState z in m.zombies)
            {
                if (!z.Alive) continue;
                Vector2 d = H.pos - z.pos;
                float gap = H.def.radius + z.def.radius - d.magnitude;
                if (gap > 0) delta += Geometry.SafeNormalize(d, Vector2.up) * Mathf.Min(gap * 0.5f, 0.08f);
            }
            H.pos = m.Grid.Move(H.pos, delta, H.def.radius, PassMask.Hero);
            if (!PassMask.Hero.Allows(m.Grid.At(StoreGrid.CellOf(H.pos)))) H.pos = m.Grid.NearestFree(H.pos, PassMask.Hero);
        }

        public CommandResult Attack(bool ranged)
        {
            WeaponDef w = ranged ? H.ranged : H.melee;
            if (w == null || H.Dashing || H.Riding) return CommandResult.Invalid;
            if (H.Whirling || (ranged ? H.rangedCd : H.meleeCd) > 0) return CommandResult.NotAllowed;
            m.horde.Noise(H.pos, w.noise);
            float stun = w.stunSeconds;
            if (++H.blows % HeavyEvery == 0 && m.heroProgress.Perk(StatKind.Damage)) stun = Mathf.Max(stun, HeavyStun);
            if (ranged)
            {
                H.rangedCd = w.cooldown;
                m.Emit(MatchEventType.HeroShot, 0, H.pos, H.aim);
                if (w.projectileSpeed > 0) Shoot(w, stun);
                else Zap(w, stun);
                return CommandResult.Ok;
            }
            H.meleeCd = w.cooldown;
            float cos = Mathf.Cos(w.arcDegrees * 0.5f * Mathf.Deg2Rad);
            float spikes = 0;
            ZombieState first = null;
            foreach (ZombieState z in m.zombies)
            {
                Vector2 d = z.pos - H.pos;
                if (!z.Alive || d.magnitude > w.range + z.def.radius) continue;
                if (d.magnitude > 0.6f && Vector2.Dot(d.normalized, H.aim) < cos) continue;
                if (!m.Grid.HasSight(H.pos, z.pos)) continue;
                if (z.Has(MutationBehaviour.Spikes)) spikes = Mathf.Max(spikes, z.mutation.behaviourPower);
                first = first ?? z;
                m.combat.HurtZombie(z, w.damage * H.damageMult, DamageSource.Hero, H.pos, w.knockback, stun);
            }
            if (first != null && w.chain > 0) m.combat.Chain(first, w.chain, w.damage * H.damageMult * 0.5f, DamageSource.Skill, 0.25f);
            // One swing pays the spikes once, however many of them it touched.
            if (spikes > 0) m.combat.HurtHero(spikes, first.pos, Harm.Spikes);
            m.abilities.CutCables(H.pos + H.aim * (w.range * 0.6f), w.range * 0.6f);
            m.Emit(MatchEventType.HeroMelee, 0, H.pos, H.aim, w.range);
            return CommandResult.Ok;
        }

        void Shoot(WeaponDef w, float stun)
        {
            ProjectileState p = m.shots.Spawn(ProjectileKind.Arrow, H.pos + H.aim * 0.3f, H.aim * w.projectileSpeed, w.damage * H.damageMult, w.range);
            p.weapon = w;
            p.pierce = w.pierce;
            p.knock = w.knockback;
            p.stun = stun;
            p.bounces = w.bounces;
            p.returns = w.returns;
            p.blast = w.blastRadius;
        }

        void Zap(WeaponDef w, float stun)
        {
            ZombieState target = null;
            float best = w.range;
            foreach (ZombieState z in m.zombies)
            {
                Vector2 d = z.pos - H.pos;
                if (!z.Alive || d.magnitude >= best || Vector2.Dot(d.normalized, H.aim) < 0.85f || !m.Grid.HasSight(H.pos, z.pos)) continue;
                best = d.magnitude;
                target = z;
            }
            m.Emit(MatchEventType.Lightning, 0, H.pos, target != null ? target.pos : H.pos + H.aim * (w.range * 0.6f));
            if (target == null) return;
            m.combat.HurtZombie(target, w.damage * H.damageMult, DamageSource.HeroShot, H.pos, w.knockback, stun);
            m.combat.Chain(target, w.chain, w.damage * H.damageMult * 0.7f, DamageSource.HeroShot, w.stunSeconds);
        }

        /// <summary>A short roll with no damage taken. Aimed at a shelf, it becomes a vault to the next aisle.</summary>
        public CommandResult Dash(Vector2 dir)
        {
            if (H.DashWait > 0 || H.Dashing) return CommandResult.NotAllowed;
            if (H.carriesCore) return CommandResult.NotAllowed;
            if (H.Riding) m.heroSkills.Crash();
            H.slowLeft = 0;
            dir = Geometry.SafeNormalize(dir, H.aim);
            float distance = H.def.dashDistance * (H.gear != null ? H.gear.dashDistanceMult : 1);
            Vector2 to = m.Grid.Move(H.pos, dir * distance, H.def.radius, PassMask.Hero);
            if (Vector2.Distance(H.pos, to) < distance * 0.6f)
            {
                for (float d = distance; d >= 1.4f; d -= 0.2f)
                {
                    Vector2 land = H.pos + dir * d;
                    if (!OnlyFurnitureBetween(H.pos, land) || !m.Grid.HasWalkLine(land, land + dir * 0.02f, H.def.radius, PassMask.Hero)) continue;
                    to = land;
                    break;
                }
            }
            H.dashFrom = H.pos;
            H.dashTo = to;
            H.dashLeft = H.def.dashSeconds;
            H.dashCd = Mathf.Max(0, H.dashCd) + H.dashFull;
            m.Emit(MatchEventType.HeroDash, 0, H.dashFrom, H.dashTo);
            return CommandResult.Ok;
        }

        bool OnlyFurnitureBetween(Vector2 a, Vector2 b)
        {
            int steps = Mathf.CeilToInt(Vector2.Distance(a, b) / 0.25f);
            for (int i = 0; i <= steps; i++)
            {
                CellType t = m.Grid.At(StoreGrid.CellOf(Vector2.Lerp(a, b, (float)i / steps)));
                if (t == CellType.Wall || t == CellType.Outside || t == CellType.Boards || t == CellType.Generator) return false;
            }
            return true;
        }
    }
}
