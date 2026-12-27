using System.Collections.Generic;
using TD.Entities;
using TD.Shared;
using UnityEngine;

namespace TD.Features
{
    /// <summary>Hero is a melee hit, HeroShot flies, Skill ignores armor of the body.</summary>
    public enum DamageSource : byte { Hero, HeroShot, Skill, Tower, Shelf, Horde }

    /// <summary>All damage goes through here, so rewards and defenses are counted once.</summary>
    public sealed class CombatSystem
    {
        const float CrowdRadius = 1.7f, CrowdArmor = 0.3f;
        const int CrowdSize = 3;
        const float CrawlHp = 0.3f, CrawlSpeed = 0.55f;
        const float KillHurry = 0.4f;
        const float WreckRadius = 2.3f, WreckShare = 0.25f;

        readonly MatchSim m;
        readonly List<int> struck = new List<int>();
        public CombatSystem(MatchSim match) { m = match; }

        /// <summary>The tower is the one that learns from the kill.</summary>
        public void HurtZombie(ZombieState z, float amount, DamageSource source, Vector2 from, float knock = 0, float stun = 0, TowerState tower = null)
        {
            if (!z.Alive) return;
            bool shot = source == DamageSource.HeroShot || source == DamageSource.Tower;
            if (shot && m.abilities.Dodge(z, from)) return;
            if (z.shieldLeft > 0 && source != DamageSource.Shelf) amount *= 1 - z.shieldPower;
            if (z.star >= 3 && z.Type == ZombieType.Walking && source != DamageSource.Shelf && InCrowd(z)) amount *= 1 - CrowdArmor;
            if (!z.struck && m.hordeProgress.Perk(StatKind.MaxHp)) amount *= 0.5f;
            z.struck = true;
            if (z.Steady) knock = 0;
            Vector2 toSource = Geometry.SafeNormalize(from - z.pos, z.facing);
            if (z.Has(MutationBehaviour.FrontPlate) && source != DamageSource.Shelf && Vector2.Dot(toSource, z.facing) > 0.25f)
                amount *= 1 - z.mutation.behaviourPower;
            if (shot && z.Has(MutationBehaviour.Helmet)) amount *= 1 - z.mutation.behaviourPower;

            z.hp -= amount;
            z.revealed = true;
            z.knock -= toSource * (knock * z.def.knockbackTaken);
            if (stun > 0) Stun(z, stun);
            m.Emit(MatchEventType.ZombieHurt, z.id, z.pos, from, amount, source);
            if (z.hp <= 0 && !Falls(z, source)) Kill(z, source, tower);
        }

        bool InCrowd(ZombieState z)
        {
            int n = 0;
            foreach (ZombieState o in m.zombies)
                if (o != z && o.Alive && o.Type == ZombieType.Walking && Vector2.Distance(o.pos, z.pos) < CrowdRadius && ++n >= CrowdSize) return true;
            return false;
        }

        // A walker with the second star falls once and crawls on. A shelf kills at once.
        bool Falls(ZombieState z, DamageSource source)
        {
            if (z.Type != ZombieType.Walking || z.star < 2 || z.crawling || source == DamageSource.Shelf || source == DamageSource.Horde) return false;
            m.abilities.Interrupt(z);
            z.crawling = true;
            z.hp = z.maxHp * CrawlHp;
            z.speed *= CrawlSpeed;
            z.shieldLeft = 0;
            z.windupLeft = 0;
            z.stunLeft = Mathf.Max(z.stunLeft, 0.6f);
            m.Emit(MatchEventType.ZombieFell, z.id, z.pos);
            return true;
        }

        public void Stun(ZombieState z, float seconds)
        {
            if (z.Type == ZombieType.Boss) seconds *= 0.35f;
            z.stunLeft = Mathf.Max(z.stunLeft, seconds);
            z.windupLeft = 0;
            if (z.action == ZombieAction.Leap) return;
            m.abilities.Interrupt(z);
        }

        void Kill(ZombieState z, DamageSource source, TowerState tower)
        {
            z.hp = 0;
            m.abilities.Interrupt(z);
            m.blackout.OnZombieDied(z);
            m.possession.OnZombieDied(z);
            m.clutches.OnZombieDied(z);
            m.abilities.OnZombieDied(z);
            if (source != DamageSource.Horde)
            {
                m.building.Learn(tower, z.def.xp);
                if (z.slowLeft > 0 && z.chilledBy >= 0 && z.chilledBy != tower?.id) m.building.Learn(m.FindTower(z.chilledBy), z.def.xp * m.balance.freezerXpShare);
                m.DropRare(z.pos);
                if (m.heroProgress.Perk(StatKind.SkillCooldown)) m.heroSkills.Hurry(KillHurry);
            }
            m.result.kills++;
            m.log.Now.kills++;
            m.Emit(MatchEventType.ZombieDied, z.id, z.pos, value: (int)z.Type);
        }

        /// <summary>Returns false when the hero dodged.</summary>
        public bool HurtHero(float amount, Vector2 from, Harm by, float knock = 0)
        {
            HeroState h = m.hero;
            if (!h.Alive || h.Untouchable) return false;
            if (h.gear != null && Vector2.Dot((from - h.pos).normalized, h.aim) > 0.3f) amount *= 1 - h.gear.frontArmor;
            amount = Mathf.Min(amount, h.hp);
            h.hp -= amount;
            h.hurtAt = m.Time;
            h.interactProgress *= 0.7f;
            h.knock += Geometry.SafeNormalize(h.pos - from, Vector2.up) * knock;
            m.result.heroDamageTaken += amount;
            m.log.HeroHurt(amount, by);
            m.Emit(MatchEventType.HeroHurt, 0, h.pos, from, amount);
            return true;
        }

        /// <summary>A roll shakes the slow off.</summary>
        public void SlowHero(float factor, float seconds)
        {
            HeroState h = m.hero;
            h.slowFactor = h.slowLeft > 0 ? Mathf.Min(h.slowFactor, factor) : factor;
            h.slowLeft = Mathf.Max(h.slowLeft, seconds);
            m.Emit(MatchEventType.HeroSlowed, 0, h.pos, value: seconds);
        }

        public void PoisonHero(float perSecond, float seconds)
        {
            HeroState h = m.hero;
            if (h.Untouchable) return;
            if (h.poisonLeft <= 0) m.Emit(MatchEventType.HeroPoisoned, 0, h.pos, value: seconds);
            h.poisonPerSecond = h.poisonLeft > 0 ? Mathf.Max(h.poisonPerSecond, perSecond) : perSecond;
            h.poisonLeft = Mathf.Max(h.poisonLeft, seconds);
        }

        /// <summary>Poison does not push and does not break the work the hero is doing.</summary>
        public void TickPoison(float dt)
        {
            HeroState h = m.hero;
            if (h.poisonLeft <= 0) return;
            h.poisonLeft -= dt;
            if (h.Untouchable) return;
            float amount = Mathf.Min(h.hp, h.poisonPerSecond * dt);
            h.hp -= amount;
            m.result.heroDamageTaken += amount;
            m.log.HeroHurt(amount, Harm.Poison);
        }

        /// <summary>A silent loss is not a hit: nobody has to run to the generator.</summary>
        public void HurtGenerator(float amount, Harm by, bool silent = false)
        {
            GeneratorState g = m.generator;
            if (!g.Alive) return;
            amount = Mathf.Min(amount, g.hp);
            g.hp -= amount;
            m.log.GeneratorHurt(amount, by);
            if (silent) return;
            g.hurtAt = m.Time;
            m.Emit(MatchEventType.GeneratorHurt, 0, g.pos, value: amount);
        }

        /// <summary>A tower broken by the horde may leave a trophy. The hero's own mess may not.</summary>
        public void HurtTower(TowerState t, float amount, bool byHorde = true)
        {
            if (t == null || t.hp <= 0) return;
            t.hp -= amount;
            if (t.hp > 0) return;
            m.building.Remove(t);
            m.log.Now.towersLost++;
            if (!byHorde) return;
            m.DropTrophy(t.pos);
            if (!m.hordeProgress.Perk(StatKind.Structure)) return;
            m.Emit(MatchEventType.Blast, t.id, t.pos, value: WreckRadius);
            foreach (TowerState o in m.towers)
                if (o.hp > 0 && !o.Flat && Vector2.Distance(o.pos, t.pos) <= WreckRadius) HurtTower(o, o.maxHp * WreckShare);
        }

        /// <summary>The only way to towers on a shelf is to bring the shelf down.</summary>
        public void HurtShelf(ShelfState s, float amount, Vector2 from)
        {
            if (s == null || !s.CanTopple) return;
            s.hp -= amount;
            m.Emit(MatchEventType.ShelfHurt, s.id, s.Center, from, amount);
            if (s.hp <= 0) m.shelves.Topple(s, s.Center - from, 1, true);
        }

        public void HurtRubble(ShelfState s, float amount)
        {
            if (s == null || !s.toppled || s.destroyed) return;
            s.hp -= amount;
            if (s.hp <= 0) m.shelves.Clear(s);
        }

        public void HurtBoards(EntranceState e, float amount)
        {
            if (e == null || e.boards <= 0) return;
            e.boards -= amount;
            m.Emit(MatchEventType.BoardsHurt, e.id, e.pos, value: amount);
            if (e.boards > 0) return;
            e.boards = 0;
            foreach (Vector2Int c in e.cells) m.Grid.Set(c, CellType.Floor);
            m.Emit(MatchEventType.BoardsBroken, e.id, e.pos);
        }

        /// <summary>Returns true when the hero was hit.</summary>
        public bool Hurt(AttackTarget t, float amount, float structureMult, Vector2 from, Harm by)
        {
            switch (t.kind)
            {
                case TargetKind.Hero: return HurtHero(amount, from, by, 2);
                case TargetKind.Generator: HurtGenerator(amount * structureMult, by); break;
                case TargetKind.Tower: HurtTower(m.FindTower(t.id), amount * structureMult); break;
                case TargetKind.Shelf: HurtShelf(m.map.shelves[t.id], amount * structureMult, from); break;
                case TargetKind.Rubble: HurtRubble(m.map.shelves[t.id], amount * structureMult); break;
                case TargetKind.Boards: HurtBoards(m.map.entrances[t.id], amount * structureMult); break;
            }
            return false;
        }

        /// <summary>Lightning jumps from the first zombie to the next closest ones.</summary>
        public void Chain(ZombieState first, int jumps, float damage, DamageSource source, float stun)
        {
            struck.Clear();
            struck.Add(first.id);
            Vector2 from = first.pos;
            for (int n = 0; n < jumps; n++)
            {
                ZombieState next = null;
                float best = 3.2f;
                foreach (ZombieState z in m.zombies)
                {
                    float d = Vector2.Distance(z.pos, from);
                    if (!z.Alive || d >= best || struck.Contains(z.id)) continue;
                    best = d;
                    next = z;
                }
                if (next == null) return;
                struck.Add(next.id);
                m.Emit(MatchEventType.Lightning, next.id, from, next.pos);
                from = next.pos;
                HurtZombie(next, damage, source, from, 0, stun);
            }
        }

        public void HurtZombiesAround(Vector2 p, float radius, float amount, DamageSource source, float knock, float stun, TowerState tower = null)
        {
            for (int i = 0; i < m.zombies.Count; i++)
            {
                ZombieState z = m.zombies[i];
                if (z.Alive && Vector2.Distance(z.pos, p) <= radius + z.def.radius) HurtZombie(z, amount, source, p, knock, stun, tower);
            }
        }
    }
}
