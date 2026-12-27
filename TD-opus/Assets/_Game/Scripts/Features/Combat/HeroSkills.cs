using System.Collections.Generic;
using TD.Entities;
using TD.Shared;
using UnityEngine;

namespace TD.Features
{
    /// <summary>A burning place behind the rocket cart. It hurts only zombies.</summary>
    public sealed class FireSpot
    {
        public Vector2 pos;
        public float left;
    }

    /// <summary>
    /// Whirl: the hero spins with the blade, cannot be hurt and tears metal off everyone around.
    /// Rocket cart: a ride through the horde that ends in a shelf. Repair: fixes the whole defense at once.
    /// The second and the third star of each one add a new rule, not only numbers.
    /// </summary>
    public sealed class HeroSkills
    {
        const float WhirlPulse = 0.25f;
        const float FunnelReach = 2.2f;
        const float RideSpeed = 12;
        const float RideWidth = 0.8f;
        const float RideAgainSeconds = 3;
        const float FireStep = 0.7f, FirePulse = 0.5f;
        public const float FireRadius = 0.85f, FireSeconds = 4;
        /// <summary>Part of the healing of machines that the hero gets.</summary>
        const float HealShare = 0.6f;

        readonly MatchSim m;
        readonly List<int> ridden = new List<int>();
        public readonly List<FireSpot> fires = new List<FireSpot>();
        SkillStar whirl, ride;
        int whirlStar, rideStar;
        float pulseIn, fireIn, firePower;
        Vector2 lastFire;
        bool secondRide;
        HeroState H => m.hero;
        public HeroSkills(MatchSim match) { m = match; }

        public CommandResult Use(int slot, Vector2 target)
        {
            if (slot < 0 || slot >= HeroState.SkillCount) return CommandResult.Invalid;
            if (!H.SkillReady(slot) || H.Dashing || H.Riding) return CommandResult.NotAllowed;
            SkillDef def = H.def.skills[slot];
            SkillStar s = H.skill[slot];
            int star = H.skillStars[slot];
            bool again = false;
            switch (def.kind)
            {
                case SkillKind.Whirl:
                    H.whirlLeft = s.duration;
                    whirl = s;
                    whirlStar = star;
                    pulseIn = 0;
                    break;
                case SkillKind.RocketCart:
                    if (H.carriesCore) return CommandResult.NotAllowed;
                    again = H.rideAgainLeft > 0;
                    Ride(s, star, target, again);
                    break;
                case SkillKind.Repair:
                    if (!Repair(s, star)) return CommandResult.NotAllowed;
                    break;
                default: return CommandResult.Invalid;
            }
            if (!again) H.skillCd[slot] = s.cooldown * H.cooldownMult;
            m.Emit(MatchEventType.HeroSkill, slot, H.pos, target, s.duration);
            return CommandResult.Ok;
        }

        /// <summary>A kill brings the skills closer. The whirl waits for its own end.</summary>
        public void Hurry(float seconds)
        {
            for (int i = 0; i < HeroState.SkillCount; i++) if (!Spinning(i)) H.skillCd[i] -= seconds;
        }

        bool Spinning(int slot) => H.Whirling && H.def.skills[slot].kind == SkillKind.Whirl;

        // ---- Whirl

        void TickWhirl(float dt)
        {
            H.whirlLeft -= dt;
            pulseIn -= dt;
            float reach = H.melee.range + whirl.radius;
            if (!H.Whirling)
            {
                if (whirlStar < 3) return;
                m.combat.HurtZombiesAround(H.pos, reach + 0.4f, whirl.power * 2 * H.damageMult, DamageSource.Hero, 11, 1.2f);
                m.Emit(MatchEventType.WhirlFinish, 0, H.pos, value: reach + 0.4f);
                return;
            }
            if (pulseIn > 0) return;
            pulseIn += WhirlPulse;
            bool funnel = whirlStar >= 2;
            for (int i = 0; i < m.zombies.Count; i++)
            {
                ZombieState z = m.zombies[i];
                float d = Vector2.Distance(z.pos, H.pos);
                if (!z.Alive || d > reach + z.def.radius + (funnel ? FunnelReach : 0) || !m.Grid.HasSight(H.pos, z.pos)) continue;
                if (funnel && !z.Steady && d > H.def.radius + z.def.radius + 0.2f) z.knock = (H.pos - z.pos) / d * (5.5f * Mathf.Max(0.3f, z.def.knockbackTaken));
                if (d > reach + z.def.radius) continue;
                TearGear(z);
                m.combat.HurtZombie(z, whirl.power * H.damageMult, DamageSource.Hero, H.pos, funnel ? 0 : 2, 0.1f);
            }
            m.abilities.CutCables(H.pos, reach);
            m.Emit(MatchEventType.WhirlPulse, funnel ? 1 : 0, H.pos, value: reach);
        }

        void TearGear(ZombieState z)
        {
            if (!z.Has(MutationBehaviour.FrontPlate) && !z.Has(MutationBehaviour.Helmet)) return;
            z.gearLost = true;
            m.Emit(MatchEventType.GearTorn, z.id, z.pos, H.pos);
        }

        // ---- Repair

        /// <summary>
        /// Power is a percent of the full health. The second star also patches the hero, the third one speeds towers up.
        /// Returns false when there is nothing to do.
        /// </summary>
        bool Repair(SkillStar s, int star)
        {
            GeneratorState g = m.generator;
            bool heals = star >= 2 && (H.hp < H.maxHp - 1 || H.woundLeft > 0);
            bool useful = heals || g.hp < g.maxHp - 1;
            foreach (TowerState t in m.towers)
                if (t.hp > 0 && (s.duration > 0 || t.Hijacked || t.offLeft > 0 || t.hp < t.maxHp - 1)) useful = true;
            if (!useful) return false;
            float share = s.power * 0.01f;
            foreach (TowerState t in m.towers)
            {
                if (t.hp <= 0) continue;
                m.abilities.FreeTower(t);
                t.offLeft = 0;
                t.hp = Mathf.Min(t.maxHp, t.hp + t.maxHp * share);
            }
            g.hp = Mathf.Min(g.maxHp, g.hp + g.maxHp * share * m.balance.generatorRepairShare);
            H.overclockLeft = s.duration;
            if (!heals) return true;
            float before = H.hp;
            H.hp = Mathf.Min(H.maxHp, H.hp + H.maxHp * share * HealShare);
            H.woundLeft = H.poisonLeft = 0;
            m.Emit(MatchEventType.HeroHealed, 0, H.pos, value: H.hp - before);
            return true;
        }

        // ---- Rocket cart

        void Ride(SkillStar s, int star, Vector2 target, bool again)
        {
            ride = s;
            rideStar = star;
            secondRide = again;
            H.rideAgainLeft = 0;
            H.whirlLeft = 0;
            ridden.Clear();
            H.rideDir = Geometry.SafeNormalize(target - H.pos, H.aim);
            H.rideLeft = s.duration;
            H.knock = Vector2.zero;
            firePower = s.power * 0.35f;
            lastFire = H.pos;
        }

        void TickRide(float dt)
        {
            H.rideLeft -= dt;
            // The wheels turn a little, so the player can still steer into the crowd.
            H.rideDir = Geometry.SafeNormalize(H.rideDir + H.moveInput * (2.2f * dt), H.rideDir);
            H.aim = H.rideDir;
            Vector2 step = H.rideDir * (RideSpeed * dt);
            for (int i = 0; i < m.zombies.Count; i++)
            {
                ZombieState z = m.zombies[i];
                if (!z.Alive || ridden.Contains(z.id) || Vector2.Distance(z.pos, H.pos + step) > RideWidth + z.def.radius) continue;
                ridden.Add(z.id);
                m.combat.HurtZombie(z, ride.power, DamageSource.Skill, H.pos, 10, 0.6f);
            }
            Vector2Int ahead = StoreGrid.CellOf(H.pos + H.rideDir * (H.def.radius + 0.3f) + step);
            CellType t = m.Grid.At(ahead);
            if (PassMask.Hero.Allows(t)) H.pos = m.Grid.Move(H.pos, step, H.def.radius * 0.8f, PassMask.Hero);
            else
            {
                if (t == CellType.Shelf) m.shelves.Topple(m.map.shelves[m.Grid.OccupantAt(ahead)], H.rideDir, 1.4f);
                H.rideLeft = 0;
            }
            if (rideStar >= 2 && Vector2.Distance(lastFire, H.pos) >= FireStep) Burn(H.pos);
            if (!H.Riding) Crash();
        }

        void Burn(Vector2 at)
        {
            lastFire = at;
            fires.Add(new FireSpot { pos = at, left = FireSeconds });
        }

        // Fires overlap, but a zombie burns only once.
        void TickFires(float dt)
        {
            for (int i = fires.Count - 1; i >= 0; i--)
                if ((fires[i].left -= dt) <= 0) fires.RemoveAt(i);
            fireIn -= dt;
            if (fires.Count == 0 || fireIn > 0) return;
            fireIn = FirePulse;
            for (int i = 0; i < m.zombies.Count; i++)
            {
                ZombieState z = m.zombies[i];
                if (!z.Alive || z.action == ZombieAction.Leap) continue;
                foreach (FireSpot f in fires)
                {
                    if (Vector2.Distance(f.pos, z.pos) > FireRadius + z.def.radius * 0.5f) continue;
                    m.combat.HurtZombie(z, firePower * FirePulse, DamageSource.Skill, f.pos);
                    break;
                }
            }
        }

        /// <summary>The cart blows up. The hero may jump off with a dash before that.</summary>
        public void Crash()
        {
            H.rideLeft = 0;
            m.combat.HurtZombiesAround(H.pos + H.rideDir * 0.6f, ride.radius, ride.power * 0.6f, DamageSource.Skill, 7, 1);
            if (rideStar >= 2) Burn(H.pos);
            if (rideStar >= 3 && !secondRide) H.rideAgainLeft = RideAgainSeconds;
            m.Emit(MatchEventType.CartCrashed, 0, H.pos, H.rideDir, ride.radius);
            m.horde.Noise(H.pos, 14);
        }

        public void Tick(float dt)
        {
            // The whirl starts to recharge only after it stops, or the hero could spin forever.
            Hurry(dt);
            H.overclockLeft -= dt;
            H.rideAgainLeft -= dt;
            if (H.Whirling) TickWhirl(dt);
            if (H.Riding) TickRide(dt);
            TickFires(dt);
        }
    }
}
