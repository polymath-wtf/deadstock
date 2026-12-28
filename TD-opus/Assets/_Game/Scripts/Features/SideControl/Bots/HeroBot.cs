using System.Collections.Generic;
using TD.Entities;
using TD.Shared;
using UnityEngine;

namespace TD.Features
{
    /// <summary>Plays the hero with the same commands as a player: loots, builds, kites, saves the core.</summary>
    public sealed class HeroBot : ISideController
    {
        const float ThinkInterval = 0.17f;

        readonly HeroSenses s;
        readonly CommandPort port;
        readonly Rng rng;
        readonly FlowField path;
        readonly FlowField threatPath;
        readonly List<Vector2> lanes = new List<Vector2>();

        List<ZombieState> zombies = new List<ZombieState>();
        ZombieState target;
        Vector2 goal, retreat;
        bool hasGoal, kite;
        float thinkAt, pathAt, lanesAt, buildAt, retreatAt;
        int near;

        // A planned construction: the bot walks to it, then builds.
        int planTower = -1;
        Vector2Int planCell;
        float planUntil;

        public HeroBot(HeroSenses senses, CommandPort port, int seed)
        {
            s = senses;
            this.port = port;
            rng = new Rng(seed);
            path = new FlowField(senses.Grid);
            threatPath = new FlowField(senses.Grid);
        }

        public void Tick(float dt)
        {
            if (!s.Hero.Riding && s.Time >= thinkAt)
            {
                thinkAt = s.Time + ThinkInterval;
                Think();
            }
            if (s.Hero.Riding) { port.Send(Command.HeroMove(Vector2.zero)); return; }
            Fight();
            Steer();
        }

        void Think()
        {
            HeroState h = s.Hero;
            zombies = s.Zombies();
            PickTarget();
            hasGoal = false;
            kite = false;
            if (s.InBreak) PickUpgrade();
            UseSkills();
            if (h.Riding) return;
            TryBuildHere();

            bool danger = near >= 3 || (near > 0 && h.hp < h.maxHp * 0.35f);
            if (h.carriesCore) { GoInteract(s.Generator.pos, 2.2f); return; }
            if (s.Core.place == CorePlace.Ground && near < 6) { GoInteract(s.Core.pos, 1.2f); return; }
            if (s.Core.place == CorePlace.Zombie) { SetGoal(s.Core.pos); return; }
            if (danger) { Kite(); return; }

            TowerState stolen = Closest(s.Towers, 12, t => t.Hijacked);
            if (stolen != null) { GoInteract(stolen.pos, 1.3f); return; }

            int atGenerator = 0;
            foreach (ZombieState z in zombies) if (Vector2.Distance(z.pos, s.Generator.pos) < 4) atGenerator++;
            bool alarm = atGenerator > 0 || s.Time - s.Generator.hurtAt < 2;
            if (alarm)
            {
                if (target != null) HoldRange(target);
                else SetGoal(s.Generator.pos + (s.Hero.pos - s.Generator.pos).normalized * 2.5f);
                return;
            }
            if (target != null && Vector2.Distance(target.pos, h.pos) < 7) { HoldRange(target); return; }
            if (planTower >= 0)
            {
                if (s.Time > planUntil) planTower = -1;
                else { SetGoal(StoreGrid.Center(planCell)); return; }
            }
            if (PlanConstruction()) return;
            if (BurnClutch() || Loot() || BoardUp()) return;
            if (s.InBreak && s.Progress.Pending == 0) port.Send(Command.Ready());
            if (Vector2.Distance(h.pos, s.Generator.pos) > 4) SetGoal(s.Generator.pos);
        }

        // ---- Fighting

        void PickTarget()
        {
            HeroState h = s.Hero;
            target = null;
            near = 0;
            float best = 14;
            foreach (ZombieState z in zombies)
            {
                float d = Vector2.Distance(z.pos, h.pos);
                if (d < 3.2f) near += z.Type == ZombieType.Boss || z.Type == ZombieType.Tank ? 2 : 1;
                float score = d;
                if (!s.Grid.HasSight(h.pos, z.pos)) score += 5;
                if (Vector2.Distance(z.pos, s.Generator.pos) < 4) score -= 2;
                if (z.carriesCore || z.action == ZombieAction.Hijack) score -= 6;
                if (score >= best) continue;
                best = score;
                target = z;
            }
        }

        void Fight()
        {
            HeroState h = s.Hero;
            if (target == null || !target.Alive) return;
            Vector2 d = target.pos - h.pos;
            float dist = d.magnitude;
            bool sight = s.Grid.HasSight(h.pos, target.pos);
            if (dist < h.melee.range + target.def.radius)
            {
                port.Send(Command.HeroAim(d));
                if (h.meleeCd <= 0) port.Send(Command.HeroAttack(false));
            }
            else if (sight && dist < h.ranged.range)
            {
                Vector2 velocity = (target.pos - target.prevPos) / MatchSim.TickSeconds;
                Vector2 lead = target.pos + (h.ranged.projectileSpeed > 0 ? velocity * (dist / h.ranged.projectileSpeed) : Vector2.zero);
                port.Send(Command.HeroAim(lead - h.pos));
                if (h.rangedCd <= 0) port.Send(Command.HeroAttack(true));
            }
            // Roll away from telegraphed hits.
            foreach (ZombieState z in zombies)
            {
                bool slam = (z.action == ZombieAction.SlamWindup || z.action == ZombieAction.SlamEcho) && Vector2.Distance(z.pos, h.pos) < ZombieAbilities.ZoneOf(z) + 1;
                bool ram = z.action == ZombieAction.Ram && Vector2.Distance(z.pos, h.pos) < 4 && Vector2.Dot((h.pos - z.pos).normalized, z.facing) > 0.8f;
                bool grab = z.action == ZombieAction.GrabWindup && Vector2.Distance(z.pos, h.pos) < 2.4f;
                if (!slam && !ram && !grab || h.DashWait > 0 || rng.Chance(0.9f)) continue;
                Vector2 away = (h.pos - z.pos).normalized;
                port.Send(Command.HeroDash(ram ? new Vector2(-away.y, away.x) : away));
                return;
            }
        }

        void UseSkills()
        {
            HeroState h = s.Hero;
            int close = 0;
            foreach (ZombieState z in zombies)
                if (Vector2.Distance(z.pos, h.pos) < h.melee.range + z.def.radius) close += z.Type == ZombieType.Boss || z.Type == ZombieType.Tank ? 2 : 1;
            for (int i = 0; i < HeroState.SkillCount; i++)
            {
                if (!h.SkillReady(i)) continue;
                switch (h.def.skills[i].kind)
                {
                    case SkillKind.Whirl:
                        if (close >= 2) port.Send(Command.HeroSkill(i, h.pos + h.aim));
                        break;
                    case SkillKind.Repair:
                        if (NeedRepair() || (h.skillStars[i] >= 2 && h.hp < h.maxHp * 0.55f)) port.Send(Command.HeroSkill(i, h.pos));
                        break;
                    case SkillKind.RocketCart:
                        if (!h.carriesCore && zombies.Count >= 3) AimCart(i);
                        break;
                }
            }
        }

        bool NeedRepair()
        {
            float missing = 0;
            foreach (TowerState t in s.Towers) missing += t.Hijacked || t.offLeft > 2 ? 0.8f : 1 - t.hp / t.maxHp;
            return missing >= 1 || s.Generator.hp < s.Generator.maxHp * 0.8f;
        }

        void AimCart(int slot)
        {
            Vector2 start = s.Hero.pos, best = start;
            int count = 2;
            foreach (var candidate in zombies)
            {
                Vector2 dir = (candidate.pos - start).normalized;
                Vector2 end = start;
                for (int i = 1; i <= 16; i++)
                {
                    Vector2 p = start + dir * (i * 0.5f);
                    if (!PassMask.Hero.Allows(s.Grid.At(StoreGrid.CellOf(p)))) break;
                    end = p;
                }
                int hits = 0;
                foreach (var z in zombies)
                    if (z.Alive && z.Type != ZombieType.Boss && Geometry.DistanceToSegment(z.pos, start, end) < 0.8f + z.def.radius
                        && s.Grid.HasSight(start, z.pos)) hits++;
                if (hits <= count || start == end) continue;
                count = hits;
                best = end;
            }
            if (count >= 3) port.Send(Command.HeroSkill(slot, best));
        }

        void HoldRange(ZombieState z)
        {
            HeroState h = s.Hero;
            float d = Vector2.Distance(z.pos, h.pos);
            float want = z.Type == ZombieType.Boss || z.Type == ZombieType.Tank ? 5 : near >= 2 ? 3.5f : h.melee.range * 0.8f;
            if (d > want + 1 || !s.Grid.HasSight(h.pos, z.pos)) SetGoal(z.pos);
            else if (d < want - 0.7f) Kite();
        }

        // Runs to the point that is far from zombies but not a dead end.
        void Kite()
        {
            HeroState h = s.Hero;
            kite = true;
            if (h.DashWait <= 0 && near >= 4)
            {
                Vector2 away = Vector2.zero;
                foreach (ZombieState z in zombies)
                {
                    Vector2 d = h.pos - z.pos;
                    if (d.magnitude < 4) away += d.normalized / Mathf.Max(0.5f, d.magnitude);
                }
                port.Send(Command.HeroDash(away));
            }
            if (s.Time >= retreatAt)
            {
                retreatAt = s.Time + 0.7f;
                float best = float.MinValue;
                for (int i = 0; i < 16; i++)
                {
                    float a = i / 16f * Mathf.PI * 2;
                    Vector2 p = h.pos + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 5;
                    Vector2Int c = StoreGrid.CellOf(p);
                    if (s.Grid.At(c) != CellType.Floor) continue;
                    float score = -Vector2.Distance(p, s.Generator.pos) * 0.12f;
                    foreach (ZombieState z in zombies)
                    {
                        score -= 6 / Mathf.Max(1, Vector2.Distance(p, z.pos));
                        score -= 4 / Mathf.Max(1, Vector2.Distance((p + h.pos) * 0.5f, z.pos));
                    }
                    foreach (TowerState t in s.Towers) if (!t.Hijacked && Vector2.Distance(t.pos, p) < 4) score += 0.5f;
                    if (score <= best) continue;
                    best = score;
                    retreat = p;
                }
            }
            SetGoal(retreat);
        }

        // ---- Economy

        void PickUpgrade()
        {
            List<RunCard> offer = s.Progress.offer;
            int pick = -1;
            float best = 0;
            for (int i = 0; i < offer.Count; i++)
            {
                float score = (offer[i].kind == CardKind.Star ? 1.6f : offer[i].kind == CardKind.Passive ? 1.1f : 0.9f) + rng.Value * 0.7f;
                if (score <= best) continue;
                best = score;
                pick = i;
            }
            if (pick >= 0) port.Send(Command.PickCard(pick));
        }

        bool Loot()
        {
            HeroState h = s.Hero;
            StashState best = null;
            float bestScore = 0;
            foreach (StashState st in s.Map.stashes)
            {
                if (!st.Filled) continue;
                float d = Vector2.Distance(st.pos, h.pos);
                float back = Vector2.Distance(st.pos, s.Generator.pos);
                float value = st.parts;
                if (!s.InBreak) value *= back > 14 ? 0.35f : 0.8f;
                float risk = 1;
                foreach (ZombieState z in zombies) if (Vector2.Distance(z.pos, st.pos) < 5) risk += 1;
                float score = value / (4 + d + st.def.holdSeconds * 3) / risk;
                if (score <= bestScore) continue;
                bestScore = score;
                best = st;
            }
            if (best == null || (!s.InBreak && bestScore < 0.4f)) return false;
            GoInteract(best.pos, 1);
            return true;
        }

        bool BurnClutch()
        {
            ClutchState best = null;
            float reach = s.InBreak ? 16 : 5;
            foreach (ClutchState c in s.Clutches)
            {
                float d = Vector2.Distance(c.pos, s.Hero.pos);
                if (d >= reach) continue;
                reach = d;
                best = c;
            }
            if (best == null) return false;
            GoInteract(best.pos, 1);
            return true;
        }

        bool BoardUp()
        {
            if (!s.InBreak) return false;
            foreach (EntranceState e in s.Map.entrances)
            {
                if (!e.open || e.InsideStore || e.boards >= e.maxBoards * 0.5f) continue;
                GoInteract(e.pos, 1);
                return true;
            }
            return false;
        }

        // ---- Building

        bool PlanConstruction()
        {
            if (s.Time < buildAt) return false;
            buildAt = s.Time + 0.8f;
            HeroState h = s.Hero;
            if (s.Towers.Count >= s.Balance.maxTowers) return false;
            int kind = rng.Range(0, h.def.towers.Length);
            if (s.Towers.Count < 2) kind = 0;
            if (h.def.towers[kind].cost > h.parts || !FindSite(h.def.towers[kind], out planCell)) return false;
            planTower = kind;
            planUntil = s.Time + 8;
            SetGoal(StoreGrid.Center(planCell));
            return true;
        }

        void TryBuildHere()
        {
            if (planTower < 0 || Vector2.Distance(StoreGrid.Center(planCell), s.Hero.pos) > s.Balance.buildRange - 0.2f) return;
            CommandResult r = port.Send(Command.HeroBuild(planTower, planCell));
            if (r != CommandResult.NotAllowed) planTower = -1;
        }

        // Towers go next to the lanes from open entrances to the generator.
        bool FindSite(TowerDef def, out Vector2Int site)
        {
            RefreshLanes();
            site = default;
            float best = 0;
            Vector2Int g = StoreGrid.CellOf(s.Generator.pos);
            float range = def.levels[0].range;
            for (int y = -8; y <= 8; y++)
                for (int x = -8; x <= 8; x++)
                {
                    var c = new Vector2Int(g.x + x, g.y + y);
                    CellType t = s.Grid.At(c);
                    bool pillar = t == CellType.Wall && s.Map.pillars.Contains(c);
                    bool ok = ((pillar || t == CellType.Shelf) && (def.mount & MountKind.Shelf) != 0) || (t == CellType.Floor && (def.mount & MountKind.Floor) != 0);
                    Vector2 p = StoreGrid.Center(c);
                    if (!ok || Vector2.Distance(p, s.Generator.pos) < 2.2f) continue;
                    // Claws do not reach a shelf.
                    float score = pillar ? 4 : t == CellType.Shelf ? 3 : 0;
                    foreach (Vector2 lane in lanes)
                    {
                        float d = Vector2.Distance(lane, p);
                        if (d < 0.7f) score += def.kind == TowerKind.Spikes ? 2 : -2;
                        else if (d < range) score += 0.5f;
                    }
                    bool taken = false;
                    foreach (TowerState o in s.Towers)
                    {
                        if (o.cell == c) taken = true;
                        if (Vector2.Distance(o.pos, p) < 2.5f) score -= 1.5f;
                    }
                    score += rng.Value * 1.5f;
                    if (taken || score <= best) continue;
                    best = score;
                    site = c;
                }
            return best > 0;
        }

        void RefreshLanes()
        {
            if (s.Time < lanesAt) return;
            lanesAt = s.Time + 6;
            lanes.Clear();
            threatPath.Build(PathProfile.Zombie, s.Map.generatorCells);
            foreach (EntranceState e in s.Map.entrances)
            {
                if (!e.open) continue;
                Vector2Int c = StoreGrid.CellOf(e.spawnPos);
                for (int i = 0; i < 80 && threatPath.Next(c, out Vector2Int next); i++)
                {
                    c = next;
                    Vector2 p = StoreGrid.Center(c);
                    float d = Vector2.Distance(p, s.Generator.pos);
                    if (d < 9 && d > 1.5f) lanes.Add(p);
                }
            }
        }

        // ---- Legs

        void SetGoal(Vector2 p)
        {
            goal = p;
            hasGoal = true;
        }

        void GoInteract(Vector2 p, float reach)
        {
            SetGoal(p);
            // Work starts by itself, it is enough to stand still.
            if (Vector2.Distance(p, s.Hero.pos) <= reach) hasGoal = false;
        }

        void Steer()
        {
            HeroState h = s.Hero;
            if (!hasGoal) { port.Send(Command.HeroMove(Vector2.zero)); return; }
            if (s.Time >= pathAt)
            {
                pathAt = s.Time + 0.3f;
                path.Build(PathProfile.Hero, StoreGrid.CellOf(goal));
            }
            Vector2 dir;
            if (s.Grid.HasWalkLine(h.pos, goal, h.def.radius, PassMask.Free)) dir = goal - h.pos;
            else if (path.Next(StoreGrid.CellOf(h.pos), out Vector2Int next)) dir = StoreGrid.Center(next) - h.pos;
            else dir = Vector2.zero;
            dir = Geometry.SafeNormalize(dir, Vector2.zero);
            if (Vector2.Distance(goal, h.pos) < 0.3f) dir = Vector2.zero;
            if (kite || near > 0)
                foreach (ZombieState z in zombies)
                {
                    Vector2 d = h.pos - z.pos;
                    if (z.Alive && d.magnitude < 2.4f) dir += d.normalized * (0.5f / Mathf.Max(0.6f, d.magnitude));
                }
            port.Send(Command.HeroMove(Vector2.ClampMagnitude(dir, 1)));
        }

        TowerState Closest(IReadOnlyList<TowerState> list, float range, System.Predicate<TowerState> match)
        {
            TowerState best = null;
            foreach (TowerState t in list)
            {
                float d = Vector2.Distance(t.pos, s.Hero.pos);
                if (d >= range || !match(t)) continue;
                best = t;
                range = d;
            }
            return best;
        }
    }
}
