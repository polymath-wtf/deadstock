using System.Collections.Generic;
using TD.Entities;
using TD.Shared;
using UnityEngine;

namespace TD.Features
{
    /// <summary>
    /// Shelves fall, crush everyone below, push the next shelf over and leave a pile.
    /// A pile slows the hero and stops zombies until they break it, so the way to the generator always exists.
    /// </summary>
    public sealed class ShelfSystem
    {
        struct Falling { public ShelfState shelf; public Vector2 dir; public float at, power; public bool byHorde; }

        readonly MatchSim m;
        readonly List<Falling> queue = new List<Falling>();
        public ShelfSystem(MatchSim match) { m = match; }

        public void Topple(ShelfState shelf, Vector2 push, float power = 1, bool byHorde = false) => Fall(shelf, push, power, byHorde);

        public void Tick(float dt)
        {
            for (int i = queue.Count - 1; i >= 0; i--)
            {
                Falling f = queue[i];
                if (f.at > m.Time) continue;
                queue.RemoveAt(i);
                Fall(f.shelf, f.dir, f.power, f.byHorde);
            }
        }

        void Fall(ShelfState s, Vector2 push, float power, bool byHorde)
        {
            if (!s.CanTopple) return;
            Vector2Int dir = s.horizontal ? new Vector2Int(0, push.y >= 0 ? 1 : -1) : new Vector2Int(push.x >= 0 ? 1 : -1, 0);
            foreach (TowerState t in m.towers)
                if (t.shelfId == s.id && t.hp > 0) m.combat.HurtTower(t, t.hp, byHorde);

            var pile = new List<Vector2Int>();
            var next = new List<int>();
            foreach (Vector2Int c in s.cells) m.Grid.Set(c, CellType.Floor);
            foreach (Vector2Int c in s.cells)
                for (int d = 1; d <= 2; d++)
                {
                    Vector2Int n = c + dir * d;
                    CellType t = m.Grid.At(n);
                    if (t == CellType.Floor) { pile.Add(n); continue; }
                    if (t == CellType.Shelf && !next.Contains(m.Grid.OccupantAt(n))) next.Add(m.Grid.OccupantAt(n));
                    if (t == CellType.Tower) m.combat.HurtTower(m.FindTower(m.Grid.OccupantAt(n)), 60, byHorde);
                    break;
                }
            if (pile.Count == 0) pile.AddRange(s.cells);
            foreach (TowerState t in m.towers)
                if (t.Flat && t.hp > 0 && pile.Contains(t.cell)) m.combat.HurtTower(t, t.hp, byHorde);
            foreach (Vector2Int c in pile) m.Grid.Set(c, CellType.Rubble, s.id);
            s.cells = pile;
            s.toppled = true;
            s.fallDir = dir;
            s.hp = s.maxHp = m.balance.rubbleHp;

            Crush(pile, dir, power);
            foreach (int id in next)
                queue.Add(new Falling { shelf = m.map.shelves[id], dir = dir, at = m.Time + m.balance.dominoDelay, power = power, byHorde = byHorde });
            m.horde.Noise(s.Center, 14);
            m.Emit(MatchEventType.ShelfToppled, s.id, s.Center, dir);
        }

        void Crush(List<Vector2Int> pile, Vector2Int dir, float power)
        {
            for (int i = 0; i < m.zombies.Count; i++)
            {
                ZombieState z = m.zombies[i];
                if (!z.Alive || !pile.Contains(StoreGrid.CellOf(z.pos))) continue;
                Vector2 from = z.pos - (Vector2)dir;
                m.combat.HurtZombie(z, m.balance.shelfFallDamage * power, DamageSource.Shelf, from, 0, m.balance.shelfFallStun);
            }
            if (pile.Contains(StoreGrid.CellOf(m.hero.pos))) m.combat.HurtHero(m.balance.shelfFallHeroDamage, m.hero.pos - (Vector2)dir, Harm.Shelf, 3);
        }

        public void Clear(ShelfState s)
        {
            foreach (Vector2Int c in s.cells)
                if (m.Grid.At(c) == CellType.Rubble && m.Grid.OccupantAt(c) == s.id) m.Grid.Set(c, CellType.Floor);
            s.destroyed = true;
            m.Emit(MatchEventType.RubbleCleared, s.id, s.Center);
        }
    }
}
