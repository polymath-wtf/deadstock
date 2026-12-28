using TD.Entities;
using UnityEngine;

namespace TD.Features
{
    /// <summary>Building for parts at any moment of the match. Towers level up by themselves from the zombies they kill.</summary>
    public sealed class BuildingSystem
    {
        readonly MatchSim m;
        public BuildingSystem(MatchSim match) { m = match; }

        public CommandResult CanBuild(int towerIndex, Vector2Int cell)
        {
            TowerDef[] defs = m.hero.def.towers;
            if (towerIndex < 0 || towerIndex >= defs.Length || !m.Grid.Inside(cell)) return CommandResult.Invalid;
            TowerDef def = defs[towerIndex];
            if (m.towers.Count >= m.balance.maxTowers) return CommandResult.NotAllowed;
            if (Vector2.Distance(StoreGrid.Center(cell), m.hero.pos) > m.balance.buildRange) return CommandResult.NotAllowed;
            CellType t = m.Grid.At(cell);
            bool shelf = (t == CellType.Shelf || m.map.pillars.Contains(cell)) && (def.mount & MountKind.Shelf) != 0;
            bool floor = t == CellType.Floor && (def.mount & MountKind.Floor) != 0;
            if (!shelf && !floor) return CommandResult.Invalid;
            foreach (TowerState other in m.towers) if (other.cell == cell && other.hp > 0) return CommandResult.Invalid;
            if (floor)
            {
                Vector2 p = StoreGrid.Center(cell);
                if (def.kind != TowerKind.Spikes)
                {
                    if (OnCell(m.hero.pos, m.hero.def.radius, p)) return CommandResult.Invalid;
                    foreach (ZombieState z in m.zombies) if (z.Alive && OnCell(z.pos, z.def.radius, p)) return CommandResult.Invalid;
                }
                foreach (EntranceState e in m.map.entrances)
                    if (Vector2.Distance(e.pos, p) < 2) return CommandResult.Invalid;
            }
            return m.hero.parts >= def.cost ? CommandResult.Ok : CommandResult.NotEnough;
        }

        static bool OnCell(Vector2 unit, float r, Vector2 center) =>
            Mathf.Abs(unit.x - center.x) < 0.5f + r * 0.6f && Mathf.Abs(unit.y - center.y) < 0.5f + r * 0.6f;

        public CommandResult Build(int towerIndex, Vector2Int cell)
        {
            CommandResult r = CanBuild(towerIndex, cell);
            if (r != CommandResult.Ok) return r;
            TowerDef def = m.hero.def.towers[towerIndex];
            var t = new TowerState { id = m.NewId(), def = def, cell = cell, pos = StoreGrid.Center(cell) };
            if (m.heroProgress.Perk(StatKind.TowerDamage)) t.level = 2;
            t.hp = t.maxHp = t.Stats.hp;
            if (m.Grid.At(cell) == CellType.Shelf) t.shelfId = m.Grid.OccupantAt(cell);
            else if (m.map.pillars.Contains(cell)) t.onPillar = true;
            else if (!t.Flat) m.Grid.Set(cell, CellType.Tower, t.id);
            m.towers.Add(t);
            Spend(def.cost);
            m.Emit(MatchEventType.TowerBuilt, t.id, t.pos);
            return CommandResult.Ok;
        }

        /// <summary>A kill teaches the tower. Enough of them bring the next level.</summary>
        public void Learn(TowerState t, float xp)
        {
            if (t == null || t.hp <= 0) return;
            t.xp += xp;
            while (!t.MaxLevel && t.xp >= t.XpNeeded)
            {
                t.xp -= t.XpNeeded;
                t.level++;
                float share = t.hp / t.maxHp;
                t.maxHp = t.Stats.hp;
                t.hp = t.maxHp * Mathf.Max(share, 0.6f);
                m.Emit(MatchEventType.TowerUpgraded, t.id, t.pos, value: t.level);
            }
        }

        public void Spend(float parts)
        {
            m.hero.parts -= parts;
            m.hero.partsSpent += parts;
        }

        public void Remove(TowerState t)
        {
            t.hp = 0;
            if (t.Hijacked) m.abilities.FreeTower(t);
            if (t.InReach) m.Grid.Set(t.cell, CellType.Floor);
            m.Emit(MatchEventType.TowerDestroyed, t.id, t.pos);
        }
    }
}
