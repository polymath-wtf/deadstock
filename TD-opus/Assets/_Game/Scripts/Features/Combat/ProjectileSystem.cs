using System.Collections.Generic;
using TD.Entities;
using TD.Shared;
using UnityEngine;

namespace TD.Features
{
    public enum ProjectileKind : byte { Arrow, Cart, Debris, Spark }

    public sealed class ProjectileState
    {
        public int id;
        public ProjectileKind kind;
        /// <summary>Weapon of a hero shot, null for the horde.</summary>
        public WeaponDef weapon;
        public Vector2 pos, prevPos, velocity;
        public float damage, rangeLeft, knock, stun, blast, slowSeconds, slow;
        /// <summary>Walkers inside a cart of the boss.</summary>
        public int riders;
        /// <summary>Who has thrown it at the hero.</summary>
        public Harm harm;
        public int pierce, bounces;
        public bool returns, returning;
        public readonly List<int> hit = new List<int>();
    }

    public sealed class ProjectileSystem
    {
        readonly MatchSim m;
        public ProjectileSystem(MatchSim match) { m = match; }

        public ProjectileState Spawn(ProjectileKind kind, Vector2 pos, Vector2 velocity, float damage, float range)
        {
            var p = new ProjectileState { id = m.NewId(), kind = kind, pos = pos, prevPos = pos, velocity = velocity, damage = damage, rangeLeft = range };
            m.projectiles.Add(p);
            m.Emit(MatchEventType.ProjectileSpawned, p.id, pos, velocity, (int)kind);
            return p;
        }

        public void Tick(float dt)
        {
            for (int i = m.projectiles.Count - 1; i >= 0; i--)
            {
                ProjectileState p = m.projectiles[i];
                float len = p.velocity.magnitude * dt;
                int steps = Mathf.CeilToInt(len / 0.25f);
                bool alive = true;
                for (int s = 0; s < steps && alive; s++)
                {
                    Vector2 last = p.pos;
                    p.pos += p.velocity * (dt / steps);
                    alive = Step(p, last);
                }
                p.rangeLeft -= len;
                if (alive && p.rangeLeft <= 0) alive = OutOfRange(p);
                if (alive) continue;
                m.projectiles.RemoveAt(i);
                if (p.riders > 0) Unload(p);
            }
        }

        void Unload(ProjectileState p)
        {
            PackState pack = m.horde.NewPack(ZombieType.Walking, PackOrder.Hunt);
            Vector2 back = Geometry.SafeNormalize(-p.velocity, Vector2.up), side = new Vector2(-back.y, back.x);
            for (int i = 0; i < p.riders; i++)
            {
                Vector2 at = m.Grid.NearestFree(p.pos + back * 0.7f + side * ((i - (p.riders - 1) * 0.5f) * 0.7f), PassMask.Free);
                m.horde.SpawnZombie(pack, ZombieType.Walking, at, m.balance.clutchHpShare);
                m.Emit(MatchEventType.ClutchHatched, p.id, at);
            }
        }

        bool Step(ProjectileState p, Vector2 last)
        {
            switch (p.kind)
            {
                case ProjectileKind.Arrow: return StepArrow(p, last);
                case ProjectileKind.Cart: return StepCart(p);
                default: return StepThrown(p);
            }
        }

        bool OutOfRange(ProjectileState p)
        {
            if (p.blast > 0) Explode(p);
            if (!p.returns || p.returning) return false;
            TurnBack(p);
            return true;
        }

        static bool Solid(CellType t) => t == CellType.Wall || t == CellType.Shelf || t == CellType.Boards;

        // ---- Shots of the hero

        bool StepArrow(ProjectileState p, Vector2 last)
        {
            if (p.returning)
            {
                Vector2 home = m.hero.pos - p.pos;
                if (home.magnitude < 0.5f) return false;
                p.velocity = home.normalized * p.velocity.magnitude;
            }
            else if (Solid(m.Grid.At(StoreGrid.CellOf(p.pos))))
            {
                if (p.blast > 0) { Explode(p); return false; }
                if (p.bounces > 0) { Bounce(p, last); return true; }
                if (!p.returns) return false;
                TurnBack(p);
                return true;
            }
            foreach (ZombieState z in m.zombies)
            {
                if (!z.Alive || p.hit.Contains(z.id) || Vector2.Distance(z.pos, p.pos) > z.def.radius + 0.15f) continue;
                if (p.blast > 0) { Explode(p); return false; }
                p.hit.Add(z.id);
                m.combat.HurtZombie(z, p.damage, DamageSource.HeroShot, p.pos - p.velocity, p.knock, p.stun);
                if (p.pierce-- > 0 || p.returning) continue;
                if (!p.returns) return false;
                TurnBack(p);
                return true;
            }
            return true;
        }

        static void TurnBack(ProjectileState p)
        {
            p.returning = true;
            p.rangeLeft = 40;
            p.hit.Clear();
        }

        void Bounce(ProjectileState p, Vector2 last)
        {
            bool x = Solid(m.Grid.At(StoreGrid.CellOf(new Vector2(p.pos.x, last.y))));
            bool y = Solid(m.Grid.At(StoreGrid.CellOf(new Vector2(last.x, p.pos.y))));
            if (x || !y) p.velocity.x = -p.velocity.x;
            if (y || !x) p.velocity.y = -p.velocity.y;
            p.pos = last;
            p.bounces--;
            p.hit.Clear();
        }

        // Dynamite does not care about furniture.
        void Explode(ProjectileState p)
        {
            Vector2Int c = StoreGrid.CellOf(p.pos);
            if (m.Grid.At(c) == CellType.Shelf) m.shelves.Topple(m.map.shelves[m.Grid.OccupantAt(c)], p.velocity);
            m.Emit(MatchEventType.Blast, p.id, p.pos, value: p.blast);
            m.combat.HurtZombiesAround(p.pos, p.blast, p.damage, DamageSource.HeroShot, p.knock, p.stun);
            m.horde.Noise(p.pos, 14);
            p.blast = 0;
        }

        // ---- Things the horde throws

        // Debris of a tank or a spark of a conductor: both fly slowly enough to step aside.
        bool StepThrown(ProjectileState p)
        {
            Vector2Int c = StoreGrid.CellOf(p.pos);
            CellType t = m.Grid.At(c);
            if (t == CellType.Tower)
            {
                m.combat.HurtTower(m.FindTower(m.Grid.OccupantAt(c)), p.damage * 1.5f);
                return false;
            }
            if (Solid(t) || t == CellType.Generator) return false;
            if (Vector2.Distance(p.pos, m.hero.pos) > 0.65f) return true;
            if (!m.combat.HurtHero(p.damage, p.pos - p.velocity, p.harm, p.knock)) return true;
            if (p.slowSeconds > 0) m.combat.SlowHero(1 - p.slow, p.slowSeconds);
            return false;
        }

        // The boss throws a shopping cart: it knocks shelves over on the way.
        bool StepCart(ProjectileState p)
        {
            Vector2Int c = StoreGrid.CellOf(p.pos);
            CellType t = m.Grid.At(c);
            if (t == CellType.Shelf)
            {
                m.shelves.Topple(m.map.shelves[m.Grid.OccupantAt(c)], p.velocity, 1, true);
                return false;
            }
            if (t == CellType.Tower)
            {
                m.combat.HurtTower(m.FindTower(m.Grid.OccupantAt(c)), p.damage * 2);
                return false;
            }
            if (t == CellType.Wall || t == CellType.Counter || t == CellType.Boards || t == CellType.Generator) return false;
            if (Vector2.Distance(p.pos, m.hero.pos) > 0.75f) return true;
            return !m.combat.HurtHero(p.damage, p.pos - p.velocity, p.harm, p.knock);
        }
    }
}
