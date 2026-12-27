using System.Collections.Generic;
using TD.Entities;
using UnityEngine;

namespace TD.Features
{
    public sealed class ClutchState
    {
        public int id;
        public ZombieType type;
        public Vector2 pos;
    }

    /// <summary>
    /// Some of the dead stay on the floor as clutches and rise with the next wave where they fell, behind the hero's lines.
    /// Burning them costs time that looting also wants.
    /// </summary>
    public sealed class ClutchSystem
    {
        readonly MatchSim m;
        public readonly List<ClutchState> list = new List<ClutchState>();
        public ClutchSystem(MatchSim match) { m = match; }

        int Cap => m.balance.clutchCapBase + m.balance.clutchCapPerWave * m.waves.Index;

        public void OnZombieDied(ZombieState z)
        {
            // The last wave leaves bodies only for the roar of the boss. The hero can burn them before it.
            if (z.Type == ZombieType.Boss || (m.waves.Final && !m.abilities.RoarRaises)) return;
            if (z.possessed || (list.Count < Cap && m.rng.Chance(m.balance.clutchChance))) Lay(z);
        }

        /// <summary>Survivors of the timer burrow where they stand.</summary>
        public void OnWaveEnd()
        {
            foreach (ZombieState z in m.zombies)
                if (z.Alive && list.Count < Cap) Lay(z);
        }

        void Lay(ZombieState z)
        {
            if (!m.map.interior.Contains(StoreGrid.CellOf(z.pos))) return;
            Vector2 pos = m.Grid.NearestFree(z.pos, PassMask.Free);
            if (Vector2.Distance(pos, m.generator.pos) < 4) return;
            var c = new ClutchState { id = m.NewId(), type = z.Type, pos = pos };
            list.Add(c);
            m.Emit(MatchEventType.ClutchLaid, c.id, c.pos);
        }

        public void Burn(int id)
        {
            ClutchState c = list.Find(o => o.id == id);
            if (c == null) return;
            list.Remove(c);
            m.hero.parts += m.balance.clutchBurnParts;
            m.Emit(MatchEventType.ClutchBurned, c.id, c.pos);
        }

        public void Hatch()
        {
            if (list.Count == 0) return;
            PackState pack = m.horde.NewPack(ZombieType.Walking, PackOrder.Hunt);
            foreach (ClutchState c in list)
            {
                m.Emit(MatchEventType.ClutchHatched, c.id, c.pos);
                m.horde.SpawnZombie(pack, c.type, c.pos, m.balance.clutchHpShare);
            }
            list.Clear();
        }
    }
}
