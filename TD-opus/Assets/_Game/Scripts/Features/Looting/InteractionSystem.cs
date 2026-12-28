using TD.Entities;
using UnityEngine;

namespace TD.Features
{
    /// <summary>Work starts by itself when the hero is close: loot, burn, unplug, board up, carry the core. A hit slows it down.</summary>
    public sealed class InteractionSystem
    {
        readonly MatchSim m;
        HeroState H => m.hero;
        public InteractionSystem(MatchSim match) { m = match; }

        public void Tick(float dt)
        {
            (InteractKind kind, int id, float needed) = FindTarget();
            if (kind != H.interactKind || id != H.interactId)
            {
                H.interactKind = kind;
                H.interactId = id;
                H.interactProgress = 0;
            }
            H.interactNeeded = needed;
            if (kind == InteractKind.None || H.Dashing || H.Riding) return;
            H.interactProgress += dt;
            if (H.interactProgress < needed) return;
            H.interactProgress = 0;
            Complete(kind, id);
        }

        (InteractKind, int, float) FindTarget()
        {
            BalanceDef b = m.balance;
            float reach = b.interactRange;
            if (m.core.place == CorePlace.Ground && Near(m.core.pos, reach)) return (InteractKind.Core, 0, 0.25f);
            if (H.carriesCore) return Near(m.generator.pos, reach + 1) ? (InteractKind.InsertCore, 0, b.coreInsertSeconds) : (InteractKind.None, -1, 0);

            var best = (InteractKind.None, -1, 0f);
            float bestD = reach;
            foreach (StashState s in m.map.stashes)
                if (s.Filled && Closer(s.pos, ref bestD)) best = (InteractKind.Loot, s.id, s.def.holdSeconds * (m.heroProgress.Perk(StatKind.Loot) ? 0.5f : 1));
            foreach (ClutchState c in m.clutches.list)
                if (Closer(c.pos, ref bestD)) best = (InteractKind.Clutch, c.id, b.clutchBurnSeconds);
            foreach (TowerState t in m.towers)
                if (t.Hijacked && Closer(t.pos, ref bestD)) best = (InteractKind.Unplug, t.id, 0.7f);
            if (best.Item1 != InteractKind.None) return best;

            foreach (EntranceState e in m.map.entrances)
                if (e.open && !e.InsideStore && e.boards < e.maxBoards * 0.5f && Closer(e.pos, ref bestD) && !Crowded(e))
                    best = (InteractKind.Boards, e.id, b.boardsRepairSeconds);
            return best;
        }

        bool Near(Vector2 p, float range) => Vector2.Distance(p, H.pos) <= range;

        bool Closer(Vector2 p, ref float best)
        {
            float d = Vector2.Distance(p, H.pos);
            if (d > best) return false;
            best = d;
            return true;
        }

        bool Crowded(EntranceState e)
        {
            foreach (ZombieState z in m.zombies)
                if (z.Alive && Vector2.Distance(z.pos, e.pos) < 1.4f) return true;
            return false;
        }

        void Complete(InteractKind kind, int id)
        {
            switch (kind)
            {
                case InteractKind.Loot: Loot(m.map.stashes[id]); break;
                case InteractKind.Clutch: m.clutches.Burn(id); break;
                case InteractKind.Unplug: m.abilities.FreeTower(m.FindTower(id)); break;
                case InteractKind.Core: m.blackout.HeroTakes(); break;
                case InteractKind.InsertCore: m.blackout.Restore(); break;
                case InteractKind.Boards:
                    EntranceState e = m.map.entrances[id];
                    e.boards = e.maxBoards;
                    foreach (Vector2Int c in e.cells) m.Grid.Set(c, CellType.Boards, e.id);
                    m.Emit(MatchEventType.BoardsRepaired, e.id, e.pos);
                    break;
            }
        }

        void Loot(StashState s)
        {
            float parts = Mathf.Round(s.parts * H.lootMult);
            H.parts += parts;
            if (!m.waves.InBreak) m.log.Now.parts += parts;
            m.Emit(MatchEventType.StashLooted, s.id, s.pos, value: parts);
            s.parts = 0;
            m.horde.Noise(s.pos, s.def.noise);
        }
    }
}
