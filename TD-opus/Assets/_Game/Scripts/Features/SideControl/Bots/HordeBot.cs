using System.Collections.Generic;
using TD.Entities;
using TD.Shared;
using UnityEngine;

namespace TD.Features
{
    /// <summary>Commands the horde with cards, orders and possession, like a player. Picks a tactic for every wave.</summary>
    public sealed class HordeBot : ISideController
    {
        /// <summary>
        /// Fist: everything through one door. Pincer: hunters and breakers from opposite sides.
        /// Flood: a bit from every door. Lure: breakers call the hero, runners come later from behind.
        /// </summary>
        enum Tactic { Fist, Pincer, Flood, Lure }

        const float ThinkInterval = 0.5f, ReserveShare = 0.25f;

        readonly HordeSenses s;
        readonly CommandPort port;
        readonly Rng rng;
        readonly FlowField bodyPath;
        Tactic tactic;
        EntranceState front, back;
        int plannedWave = -1;
        float thinkAt, readyAt, bodyPathAt, bodyUntil, pulse, nextPulse;
        int nextDoor;

        public HordeBot(HordeSenses senses, CommandPort port, int seed)
        {
            s = senses;
            this.port = port;
            rng = new Rng(seed);
            bodyPath = new FlowField(senses.Grid);
        }

        public void Tick(float dt)
        {
            if (s.Body != null) DriveBody();
            if (s.Time < thinkAt) return;
            thinkAt = s.Time + ThinkInterval;
            if (s.InBreak)
            {
                SpendBrains();
                // Cards first: one of them brings more parties to plan with.
                if (s.Progress.offer.Count > 0) return;
                if (plannedWave != s.WaveIndex) PlanWave();
                else if (s.Time > readyAt) port.Send(Command.Ready());
                return;
            }
            Reinforce();
            Reorder();
            TryPossess();
        }

        void SpendBrains()
        {
            // One card a tick is enough: a break is longer than any row of levels.
            List<RunCard> offer = s.Progress.offer;
            int pick = -1;
            float best = 0;
            for (int i = 0; i < offer.Count; i++)
            {
                float score = CardValue(offer[i].kind) + rng.Value;
                if (score <= best) continue;
                best = score;
                pick = i;
            }
            if (pick >= 0) port.Send(Command.PickCard(pick));
        }

        static float CardValue(CardKind kind) => kind == CardKind.Star ? 1.6f : kind == CardKind.Learn ? 1.4f : kind == CardKind.Passive ? 1 : 0.8f;

        // ---- Plan of the wave

        void PlanWave()
        {
            plannedWave = s.WaveIndex;
            // Every wave gets a fresh plan, the old layout would be easy to read.
            while (s.Planned.Count > 0 && port.Send(Command.CancelDeploy(0)) == CommandResult.Ok) { }
            readyAt = s.Time + 4;
            tactic = (Tactic)rng.Range(0, 4);
            List<EntranceState> open = OpenEntrances();
            front = rng.Pick(open);
            back = Farthest(open, front);
            int reserve = Mathf.RoundToInt(s.PacksLeft * ReserveShare);
            // Faster than the clock of the reserve, so the bot decides itself where it goes.
            pulse = Mathf.Min(12, s.WaveSeconds * 0.5f / (reserve + 1));
            nextPulse = pulse;
            // The slow and the strong go first, so the crowd walks behind them.
            Play(ZombieType.Tank, front, PackOrder.Siege);
            if (tactic == Tactic.Pincer) Play(ZombieType.Runner, back, PackOrder.Hunt);
            while (s.PacksLeft > reserve && PlayAny()) { }
        }

        List<EntranceState> OpenEntrances()
        {
            var list = new List<EntranceState>();
            foreach (EntranceState e in s.Map.entrances) if (e.open) list.Add(e);
            return list;
        }

        static EntranceState Farthest(List<EntranceState> list, EntranceState from)
        {
            EntranceState best = from;
            foreach (EntranceState e in list)
                if (Vector2.Distance(e.pos, from.pos) > Vector2.Distance(best.pos, from.pos)) best = e;
            return best;
        }

        bool Play(ZombieType type, EntranceState e, PackOrder order)
        {
            for (int i = 0; i < s.Deck.Length; i++)
                if (s.Deck[i] == type && s.CardFree(i))
                    return port.Send(Command.Deploy(i, e.id, order)) == CommandResult.Ok;
            return false;
        }

        /// <summary>A random free card goes where the tactic wants it.</summary>
        bool PlayAny()
        {
            int start = rng.Range(0, s.Deck.Length);
            for (int k = 0; k < s.Deck.Length; k++)
            {
                int i = (start + k) % s.Deck.Length;
                if (!s.CardFree(i)) continue;
                PackOrder order = OrderFor(s.Deck[i]);
                return port.Send(Command.Deploy(i, DoorFor(order).id, order)) == CommandResult.Ok;
            }
            return false;
        }

        EntranceState DoorFor(PackOrder order)
        {
            switch (tactic)
            {
                case Tactic.Fist: return front;
                case Tactic.Flood:
                    List<EntranceState> open = OpenEntrances();
                    return open[nextDoor++ % open.Count];
                default: return order == PackOrder.Hunt ? back : front;
            }
        }

        PackOrder OrderFor(ZombieType type)
        {
            switch (type)
            {
                case ZombieType.Special: return s.Towers.Count > 0 ? PackOrder.Siege : PackOrder.Hunt;
                case ZombieType.Tank: return rng.Chance(0.75f) ? PackOrder.Siege : PackOrder.Hunt;
                case ZombieType.Runner: return rng.Chance(0.8f) ? PackOrder.Hunt : PackOrder.Siege;
                default: return rng.Chance(0.55f) ? PackOrder.Siege : PackOrder.Hunt;
            }
        }

        // ---- During the wave

        void Reinforce()
        {
            if (s.PacksLeft <= 0) return;
            if ((s.Alive >= 3 || s.Planned.Count > 0) && s.WaveTime < nextPulse) return;
            nextPulse = s.WaveTime + pulse;
            // The reserve of a lure strikes from the other side.
            if (tactic != Tactic.Lure || !Play(ZombieType.Runner, back, PackOrder.Hunt)) PlayAny();
        }

        void Reorder()
        {
            foreach (PackState p in s.Packs)
            {
                if (p.members.Count == 0 || p.type == ZombieType.Boss) continue;
                if (p.order == PackOrder.Hunt && s.HeroUnknownFor > 10) port.Send(Command.Order(p.id, PackOrder.Siege));
                else if (p.order == PackOrder.Siege && s.HeroSeen && Vector2.Distance(p.center, s.HeroLastKnown) < 6 && rng.Chance(0.15f)) port.Send(Command.Order(p.id, PackOrder.Hunt));
            }
        }

        void TryPossess()
        {
            if (s.Body != null)
            {
                if (s.Time > bodyUntil) port.Send(Command.Release());
                return;
            }
            if (s.PossessionCooldown > 0 || !s.HeroSeen || rng.Chance(0.8f)) return;
            ZombieState best = null;
            float range = 9;
            foreach (PackState p in s.Packs)
                foreach (ZombieState z in p.members)
                {
                    float d = Vector2.Distance(z.pos, s.HeroLastKnown);
                    if (!z.Alive || z.action != ZombieAction.None || z.Type == ZombieType.Boss || d >= range) continue;
                    range = d;
                    best = z;
                }
            if (best != null && port.Send(Command.Possess(best.id)) == CommandResult.Ok) bodyUntil = s.Time + 9;
        }

        void DriveBody()
        {
            ZombieState z = s.Body;
            Vector2 goal = s.HeroUnknownFor < 4 ? s.HeroLastKnown : s.GeneratorPos;
            Vector2 to = goal - z.pos;
            if (s.Time > bodyPathAt)
            {
                bodyPathAt = s.Time + 0.4f;
                bodyPath.Build(z.climbing ? PathProfile.Climber : PathProfile.Zombie, StoreGrid.CellOf(goal));
            }
            Vector2 dir = to;
            if (!s.Grid.HasWalkLine(z.pos, goal, z.def.radius, PassMask.Zombie) && bodyPath.Next(StoreGrid.CellOf(z.pos), out Vector2Int next))
                dir = StoreGrid.Center(next) - z.pos;
            port.Send(Command.BodyAim(dir));
            port.Send(Command.BodyMove(dir.normalized));
            for (int i = 0; i < z.def.abilities.Length; i++)
                if (z.learned[i] && z.abilityCd[i] <= 0 && WantsSkill(z, z.def.abilities[i].kind, z.ability[i].radius, to.magnitude)) port.Send(Command.BodySkill(i, goal));
            Vector2Int ahead = StoreGrid.CellOf(z.pos + z.facing * 0.8f);
            CellType t = s.Grid.At(ahead);
            if (to.magnitude < z.def.attackRange + 0.4f || t == CellType.Tower || t == CellType.Boards || t == CellType.Rubble || t == CellType.Generator)
                port.Send(Command.BodyAttack());
        }

        bool WantsSkill(ZombieState z, SkillKind kind, float radius, float distance)
        {
            switch (kind)
            {
                case SkillKind.Hijack:
                case SkillKind.Emp:
                    foreach (TowerState t in s.Towers) if (t.powered && !t.Hijacked && Vector2.Distance(t.pos, z.pos) < radius) return true;
                    return false;
                case SkillKind.StoneSkin: return z.hp < z.maxHp * 0.6f;
                case SkillKind.Grab: return s.HeroSeen && distance < radius;
                default: return s.HeroSeen && distance > 2 && distance < Mathf.Min(radius, 6);
            }
        }
    }
}
