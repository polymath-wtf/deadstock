using System.Collections.Generic;
using TD.Entities;
using TD.Shared;
using UnityEngine;

namespace TD.Features
{
    /// <summary>Towers shoot zombies, from a shelf also over the rows. A hijacked tower shoots the hero with the same weapon.</summary>
    public sealed class TowerSystem
    {
        readonly MatchSim m;
        readonly List<ZombieState> chain = new List<ZombieState>();
        public TowerSystem(MatchSim match) { m = match; }

        public void Tick(float dt)
        {
            for (int i = 0; i < m.towers.Count; i++)
            {
                TowerState t = m.towers[i];
                if (t.hp <= 0) continue;
                t.offLeft -= dt;
                t.powered = t.offLeft <= 0 && (!m.core.Out || Vector2.Distance(m.core.pos, t.pos) <= m.balance.corePowerRadius);
                t.cd -= m.hero.overclockLeft > 0 && !t.Hijacked ? dt * m.balance.overclockSpeed : dt;
                if (t.Flat) Bite(t);
                else if (t.Hijacked) TickHijacked(t);
                else if (t.powered) TickOwn(t);
            }
        }

        // Spikes need no power and no shield stops them, but every bite wears them out.
        void Bite(TowerState t)
        {
            t.powered = true;
            if (t.cd > 0) return;
            TowerLevel s = t.Stats;
            float wear = 0;
            for (int i = 0; i < m.zombies.Count; i++)
            {
                ZombieState z = m.zombies[i];
                if (!z.Alive || z.action == ZombieAction.Leap || Vector2.Distance(z.pos, t.pos) > s.range + z.def.radius * 0.5f) continue;
                m.combat.HurtZombie(z, s.damage * m.hero.towerMult, DamageSource.Skill, t.pos, 0, 0.1f, t);
                wear += s.special;
            }
            if (wear <= 0) return;
            m.Emit(MatchEventType.TowerFired, t.id, t.pos, t.pos, s.range);
            t.cd = s.cooldown;
            t.hp -= wear;
            if (t.hp <= 0) m.building.Remove(t);
        }

        void TickOwn(TowerState t)
        {
            TowerLevel s = t.Stats;
            s.damage *= m.hero.towerMult;
            if (t.def.kind == TowerKind.Freezer) Chill(t, s);
            if (t.cd > 0) return;
            switch (t.def.kind)
            {
                case TowerKind.Nailgun:
                {
                    ZombieState z = Nearest(t.pos, s.range, t.Elevated, null);
                    if (z == null) return;
                    t.lookDir = Geometry.SafeNormalize(z.pos - t.pos, t.lookDir);
                    m.Emit(MatchEventType.TowerFired, t.id, t.pos, z.pos);
                    m.combat.HurtZombie(z, s.damage, DamageSource.Tower, t.pos, 0.6f, 0, t);
                    break;
                }
                case TowerKind.Tesla:
                {
                    chain.Clear();
                    ZombieState z = Nearest(t.pos, s.range, t.Elevated, null);
                    if (z == null) return;
                    Vector2 from = t.pos;
                    for (int n = 0; n < (int)s.special && z != null; n++)
                    {
                        chain.Add(z);
                        m.Emit(MatchEventType.TowerFired, t.id, from, z.pos);
                        from = z.pos;
                        z = Nearest(from, 3, true, chain);
                    }
                    foreach (ZombieState hit in chain) m.combat.HurtZombie(hit, s.damage, DamageSource.Tower, t.pos, 0, 0.15f, t);
                    break;
                }
                case TowerKind.Freezer:
                {
                    if (!AnyInside(t.pos, s.range)) return;
                    m.combat.HurtZombiesAround(t.pos, s.range, s.damage, DamageSource.Tower, 0, 0, t);
                    m.Emit(MatchEventType.TowerFired, t.id, t.pos, t.pos, s.range);
                    break;
                }
            }
            t.cd = s.cooldown;
        }

        void Chill(TowerState t, TowerLevel s)
        {
            foreach (ZombieState z in m.zombies)
            {
                if (!z.Alive || Vector2.Distance(z.pos, t.pos) > s.range) continue;
                float factor = 1 - s.special * (z.Type == ZombieType.Boss ? 0.5f : 1);
                z.slowFactor = z.slowLeft > 0 ? Mathf.Min(z.slowFactor, factor) : factor;
                z.slowLeft = 0.2f;
                z.chilledBy = t.id;
            }
        }

        public static float HijackedDamage(float damage, float power) => damage * power * 0.4f;

        void TickHijacked(TowerState t)
        {
            TowerLevel s = t.Stats;
            ZombieState owner = m.FindZombie(t.hijackerId);
            if (owner == null) { m.abilities.FreeTower(t); return; }
            HeroState h = m.hero;
            if (Vector2.Distance(h.pos, t.pos) > s.range) return;
            if (!t.Elevated && !m.Grid.HasSight(t.pos, h.pos)) return;
            if (t.def.kind == TowerKind.Freezer) { h.slowLeft = 0.2f; h.slowFactor = 1 - s.special * 0.7f; }
            if (t.cd > 0) return;
            float power = owner.ability[0].power;
            t.lookDir = Geometry.SafeNormalize(h.pos - t.pos, t.lookDir);
            t.cd = s.cooldown * 1.5f;
            m.Emit(MatchEventType.TowerFired, t.id, t.pos, h.pos, s.range);
            m.combat.HurtHero(HijackedDamage(s.damage, power), t.pos, Harm.Tower, 1);
        }

        bool AnyInside(Vector2 p, float range)
        {
            foreach (ZombieState z in m.zombies)
                if (z.Alive && Vector2.Distance(z.pos, p) <= range + z.def.radius) return true;
            return false;
        }

        ZombieState Nearest(Vector2 p, float range, bool overShelves, List<ZombieState> except)
        {
            ZombieState best = null;
            float bestD = range;
            foreach (ZombieState z in m.zombies)
            {
                if (!z.Alive || (z.Has(MutationBehaviour.Stealth) && !z.revealed) || (except != null && except.Contains(z))) continue;
                float d = Vector2.Distance(z.pos, p);
                if (d >= bestD || !m.map.interior.Contains(StoreGrid.CellOf(z.pos))) continue;
                if (!overShelves && !m.Grid.HasSight(p, z.pos)) continue;
                best = z;
                bestD = d;
            }
            return best;
        }
    }
}
