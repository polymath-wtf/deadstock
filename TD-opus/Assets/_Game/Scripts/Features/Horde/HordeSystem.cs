using System.Collections.Generic;
using TD.Entities;
using TD.Shared;
using UnityEngine;

namespace TD.Features
{
    /// <summary>
    /// Parties, doors, orders and what the horde knows. Every open door lets its own line of parties in, one by one.
    /// The horde has no map hack: the hero is known only while a zombie sees them, after a noise,
    /// or by the scent they leave on the floor.
    /// </summary>
    public sealed class HordeSystem
    {
        struct Scent { public Vector2 pos; public float time; }

        readonly MatchSim m;
        readonly List<Scent> scents = new List<Scent>();
        readonly List<Vector2Int> goals = new List<Vector2Int>();
        // Avoid an extra tick from accumulated float rounding over 150 steps.
        readonly double[] doorCd;
        readonly List<PlannedPack> layout = new List<PlannedPack>();
        readonly PackOrder[] lastOrder = new PackOrder[HordeLoadout.DeckSize];
        float scentAt, exitVersion = -1, exitAt;
        int sent;

        public readonly List<PackState> packs = new List<PackState>();
        public readonly List<PlannedPack> planned = new List<PlannedPack>();
        public readonly int[] cardUses = new int[HordeLoadout.DeckSize];
        public readonly FlowField exitField;
        /// <summary>Parties of this wave, the bonus of the horde included.</summary>
        public int Parties => m.waves.Current.packs + Mathf.RoundToInt(m.hordeProgress.Stat(StatKind.Parties));
        /// <summary>Parties without a door yet.</summary>
        public int PacksLeft => Mathf.Max(0, Parties - sent);
        /// <summary>Wave cards still in reserve, queued, entering or fighting. Extra spawns have no door.</summary>
        public int WavePacksRemaining
        {
            get
            {
                int count = PacksLeft + planned.Count;
                foreach (PackState pack in packs)
                    if (pack.entranceId >= 0 && (pack.toSpawn > 0 || pack.members.Exists(z => z.Alive)))
                        count++;
                return count;
            }
        }
        /// <summary>Seconds until the reserve goes in by itself. Any deploy or cancel winds it up again.</summary>
        public float ReserveLeft { get; private set; }

        public bool HeroSeen { get; private set; }
        public Vector2 HeroLastKnown { get; private set; }
        public float HeroKnownAt { get; private set; } = -100;
        bool lastKnownChecked = true;

        public ZombieType[] Deck => m.config.hordeLoadout.deck;
        /// <summary>One type is never more than half of a wave.</summary>
        public int CardLimit => (Parties + 1) / 2;
        /// <summary>Seconds between two parties of one door.</summary>
        public float DoorInterval => m.db.waves.partyInterval;
        public float DoorCooldown(int entrance) => Mathf.Max(0, (float)doorCd[entrance]);

        public HordeSystem(MatchSim match)
        {
            m = match;
            exitField = new FlowField(match.Grid);
            doorCd = new double[match.map.entrances.Count];
            for (int i = 0; i < lastOrder.Length; i++) lastOrder[i] = Deck[i] == ZombieType.Runner ? PackOrder.Hunt : PackOrder.Siege;
        }

        /// <summary>A new wave starts with the layout of the last one, the new parties wait in the reserve.</summary>
        public void PrepareWave()
        {
            planned.Clear();
            System.Array.Clear(cardUses, 0, cardUses.Length);
            System.Array.Clear(doorCd, 0, doorCd.Length);
            sent = 0;
            foreach (PlannedPack p in layout) Deploy(p.card, p.entranceId, p.order);
        }

        /// <summary>The reserve stays back only when the commander started the wave on purpose.</summary>
        public void StartWave(bool holdReserve)
        {
            if (!holdReserve) Spread();
            layout.Clear();
            layout.AddRange(planned);
            for (int i = 0; i < doorCd.Length; i++)
                doorCd[i] = i * m.db.waves.doorStagger;
            ReserveLeft = m.balance.reserveSeconds;
        }

        // Shares the reserve between the open doors, the types take turns.
        void Spread()
        {
            while (PacksLeft > 0)
            {
                int card = 0, door = -1, shortest = int.MaxValue;
                for (int i = 1; i < Deck.Length; i++) if (cardUses[i] < cardUses[card]) card = i;
                foreach (EntranceState e in m.map.entrances)
                {
                    int line = planned.FindAll(p => p.entranceId == e.id).Count;
                    if (!e.open || line >= shortest) continue;
                    shortest = line;
                    door = e.id;
                }
                if (Deploy(card, door, lastOrder[card]) != CommandResult.Ok) return;
            }
        }

        // ---- Commands

        /// <summary>Puts a party in the line of a door. Any number of them may go to the same one.</summary>
        public CommandResult Deploy(int card, int entrance, PackOrder order)
        {
            if (order > PackOrder.Siege) return CommandResult.Invalid;
            if (card < 0 || card >= Deck.Length || entrance < 0 || entrance >= m.map.entrances.Count) return CommandResult.Invalid;
            if (!m.map.entrances[entrance].open) return CommandResult.NotAllowed;
            if (PacksLeft <= 0 || cardUses[card] >= CardLimit) return CommandResult.NotEnough;
            planned.Add(new PlannedPack { card = card, entranceId = entrance, order = order });
            sent++;
            cardUses[card]++;
            lastOrder[card] = order;
            ReserveLeft = m.balance.reserveSeconds;
            return CommandResult.Ok;
        }

        /// <summary>A party can be called back until it leaves the door.</summary>
        public CommandResult CancelDeploy(int index)
        {
            if (index < 0 || index >= planned.Count) return CommandResult.Invalid;
            cardUses[planned[index].card]--;
            planned.RemoveAt(index);
            sent--;
            ReserveLeft = m.balance.reserveSeconds;
            return CommandResult.Ok;
        }

        public CommandResult ResetLayout()
        {
            // OpenDoors already removed every started pack. Keep the start-of-wave snapshot.
            while (planned.Count > 0) CancelDeploy(planned.Count - 1);
            return CommandResult.Ok;
        }

        public CommandResult SetOrder(int packId, PackOrder order, bool hasTarget, Vector2 target)
        {
            PackState p = Pack(packId);
            if (p == null || order > PackOrder.Siege) return CommandResult.Invalid;
            p.order = order;
            p.hasTarget = hasTarget;
            p.target = target;
            p.thinkAt = 0;
            return CommandResult.Ok;
        }

        // ---- Spawning

        // Doors work at the same time, each one with its own line and its own cooldown.
        void OpenDoors(float dt)
        {
            for (int i = 0; i < doorCd.Length; i++)
            {
                doorCd[i] -= dt;
                if (doorCd[i] > 0) continue;
                int next = planned.FindIndex(p => p.entranceId == i);
                if (next < 0) continue;
                SpawnPack(planned[next].card, i, planned[next].order);
                planned.RemoveAt(next);
                doorCd[i] = DoorInterval;
            }
        }

        void SpawnPack(int card, int entrance, PackOrder order)
        {
            ZombieDef def = m.db.Zombie(Deck[card]);
            PackState p = NewPack(def.type, order);
            p.entranceId = entrance;
            p.toSpawn = Mathf.Max(1, Mathf.RoundToInt(def.packSize * m.waves.Current.packSizeMult));
            m.log.Now.started++;
            m.log.Now.scheduled += p.toSpawn;
        }

        public PackState NewPack(ZombieType type, PackOrder order)
        {
            var p = new PackState { id = m.NewId(), type = type, order = order, field = new FlowField(m.Grid) };
            packs.Add(p);
            return p;
        }

        public ZombieState SpawnZombie(PackState pack, ZombieType type, Vector2 pos, float hpShare = 1)
        {
            ZombieDef def = m.db.Zombie(type);
            RunProgress run = m.hordeProgress;
            bool boss = type == ZombieType.Boss;
            var z = new ZombieState { id = m.NewId(), def = def, packId = pack.id, pos = pos, prevPos = pos };
            z.star = boss ? 1 : run.Stars(def.id);
            z.mutation = boss ? null : m.db.Mutation(m.config.hordeLoadout.mutations[(int)type]);
            for (int i = 0; i < def.abilities.Length; i++)
            {
                z.abilityStar[i] = boss ? run.Stars(def.abilities[i].id) : z.star;
                z.ability[i] = run.Skill(def.abilities[i], z.abilityStar[i]);
                z.learned[i] = boss || i == 0 || run.Learned(def.abilities[i]);
                z.abilityCd[i] = m.rng.Range(0.5f, 2.5f);
            }
            ZombieStar star = def.At(z.star);
            MutationDef mut = z.mutation;
            z.maxHp = def.maxHp * star.hp * m.waves.Current.hpMult * run.StatMult(StatKind.MaxHp) * (mut != null ? mut.hpMult : 1);
            z.hp = z.maxHp * hpShare;
            z.speed = def.speed * star.speed * run.StatMult(StatKind.Speed) * (mut != null ? mut.speedMult : 1) * m.rng.Range(0.94f, 1.06f);
            z.damage = def.damage * star.damage * run.StatMult(StatKind.Damage) * (mut != null ? mut.damageMult : 1);
            z.facing = Geometry.SafeNormalize(m.generator.pos - pos, Vector2.up);
            pack.members.Add(z);
            m.zombies.Add(z);
            m.Emit(MatchEventType.ZombieSpawned, z.id, pos, value: (int)type);
            return z;
        }

        // ---- Knowledge

        public void Noise(Vector2 pos, float radius)
        {
            if (radius <= 0) return;
            m.Emit(MatchEventType.Noise, 0, pos, value: radius);
            if (HeroSeen) return;
            foreach (ZombieState z in m.zombies)
                if (z.Alive && Vector2.Distance(z.pos, pos) <= radius) { Learn(pos); return; }
        }

        void Learn(Vector2 pos)
        {
            HeroLastKnown = pos;
            HeroKnownAt = m.Time;
            lastKnownChecked = false;
        }

        void Look()
        {
            HeroSeen = false;
            float dark = m.core.Out ? 0.6f : 1;
            Vector2 hero = m.hero.pos;
            foreach (ZombieState z in m.zombies)
            {
                if (!z.Alive || z.Stunned) continue;
                float d = Vector2.Distance(z.pos, hero);
                if (d > z.def.vision * dark || !m.Grid.HasSight(z.pos, hero)) continue;
                HeroSeen = true;
                Learn(hero);
                break;
            }
            if (m.Time < scentAt) return;
            scentAt = m.Time + m.balance.scentInterval;
            scents.Add(new Scent { pos = hero, time = m.Time });
            scents.RemoveAll(s => m.Time - s.time > m.balance.scentLife);
        }

        // ---- Tick

        public void Tick(float dt)
        {
            if (!m.waves.InBreak)
            {
                if (PacksLeft > 0 && (ReserveLeft -= dt) <= 0) Spread();
                OpenDoors(dt);
            }
            if ((m.TickIndex & 1) == 0) Look();
            for (int i = packs.Count - 1; i >= 0; i--)
            {
                PackState p = packs[i];
                p.members.RemoveAll(z => !z.Alive);
                if (p.toSpawn > 0) SpawnNext(p, dt);
                if (p.Empty) { packs.RemoveAt(i); continue; }
                if (p.members.Count == 0) continue;
                p.center = Vector2.zero;
                foreach (ZombieState z in p.members) p.center += z.pos;
                p.center /= p.members.Count;
                if (m.Time >= p.thinkAt) Think(p);
            }
            if (m.core.Out) RefreshExits();
        }

        void SpawnNext(PackState p, float dt)
        {
            p.spawnCd -= dt;
            if (p.spawnCd > 0) return;
            p.spawnCd = m.db.waves.zombieInterval;
            p.toSpawn--;
            m.log.Now.released++;
            m.log.Now.lastRelease = m.waves.WaveTime;
            EntranceState e = m.map.entrances[p.entranceId];
            Vector2 side = new Vector2(-e.outward.y, e.outward.x) * m.rng.Range(-0.8f, 0.8f);
            Vector2 pos = m.Grid.NearestFree(e.spawnPos + side, PassMask.Zombie);
            SpawnZombie(p, p.type, pos);
        }

        void Think(PackState p)
        {
            p.thinkAt = m.Time + 0.35f + m.rng.Value * 0.15f;
            goals.Clear();
            if (p.order == PackOrder.Hunt) HuntGoal(p);
            else SiegeGoal(p);
            p.field.Build(p.type == ZombieType.Runner ? PathProfile.Climber : PathProfile.Zombie, goals);
        }

        void HuntGoal(PackState p)
        {
            if (HeroSeen) { SetGoal(p, HeroLastKnown); return; }

            // Fresh scent near any of the pack leads to the hero step by step.
            float freshest = p.scentTime;
            Vector2 lead = default;
            foreach (Scent s in scents)
            {
                if (s.time <= freshest) continue;
                foreach (ZombieState z in p.members)
                {
                    if (Vector2.Distance(z.pos, s.pos) > m.balance.scentSense) continue;
                    freshest = s.time;
                    lead = s.pos;
                    break;
                }
            }
            if (freshest > p.scentTime && freshest > HeroKnownAt)
            {
                p.scentTime = freshest;
                p.wanderUntil = m.Time + 3;
                p.wander = lead;
                SetGoal(p, lead);
                return;
            }
            if (!lastKnownChecked)
            {
                if (Vector2.Distance(p.center, HeroLastKnown) < 2.5f) lastKnownChecked = true;
                SetGoal(p, HeroLastKnown);
                return;
            }
            if (p.hasTarget)
            {
                if (Vector2.Distance(p.center, p.target) < 2.5f) p.hasTarget = false;
                SetGoal(p, p.target);
                return;
            }
            if (m.Time > p.wanderUntil || Vector2.Distance(p.center, p.wander) < 2)
            {
                p.wander = m.rng.Chance(0.4f) ? m.generator.pos : m.rng.Pick(m.map.stashes).pos;
                p.wanderUntil = m.Time + 9;
            }
            SetGoal(p, p.wander);
        }

        // The closest building wins: a tower on the floor in the way takes the hits instead of the generator.
        void SiegeGoal(PackState p)
        {
            if (p.type == ZombieType.Special && !p.hasTarget)
            {
                TowerState prey = TowerNear(p.center, 100, skipPillars: true);
                if (prey != null) { AddTowerGoal(p, prey); return; }
            }
            if (p.hasTarget)
            {
                TowerState t = TowerNear(p.target, 1.6f, !m.db.Zombie(p.type).BreaksShelves && p.type != ZombieType.Special, skipPillars: true);
                if (t != null) { AddTowerGoal(p, t); return; }
                p.hasTarget = false;
            }
            p.goal = m.generator.pos;
            goals.AddRange(m.map.generatorCells);
            if (p.type == ZombieType.Boss) return;
            foreach (TowerState t in m.towers)
                if (t.hp > 0 && !t.Hijacked && (t.InReach || (t.OnShelf && p.type == ZombieType.Tank))) goals.Add(t.cell);
        }

        void AddTowerGoal(PackState p, TowerState t)
        {
            p.goal = t.pos;
            goals.Add(t.cell);
        }

        void SetGoal(PackState p, Vector2 goal)
        {
            p.goal = goal;
            goals.Add(StoreGrid.CellOf(goal));
        }

        /// <summary>The closest tower above the floor, or only the one that claws can reach.</summary>
        public TowerState TowerNear(Vector2 pos, float range, bool inReach = false, bool skipPillars = false)
        {
            TowerState best = null;
            foreach (TowerState t in m.towers)
            {
                float d = Vector2.Distance(t.pos, pos);
                if (t.hp <= 0 || t.Hijacked || t.Flat || (skipPillars && t.onPillar) || (inReach && !t.InReach) || d >= range) continue;
                best = t;
                range = d;
            }
            return best;
        }

        // Where a zombie with the core runs to.
        void RefreshExits()
        {
            if (m.Time < exitAt || exitVersion == m.Grid.Version) return;
            exitAt = m.Time + 0.5f;
            exitVersion = m.Grid.Version;
            goals.Clear();
            foreach (EntranceState e in m.map.entrances)
                if (e.open) goals.Add(StoreGrid.CellOf(e.spawnPos));
            exitField.Build(PathProfile.Zombie, goals);
        }

        public EntranceState ExitAt(Vector2 pos)
        {
            foreach (EntranceState e in m.map.entrances)
                if (e.open && Vector2.Distance(e.spawnPos, pos) < 1.1f) return e;
            return null;
        }

        public PackState Pack(int id)
        {
            foreach (PackState p in packs) if (p.id == id) return p;
            return null;
        }

        /// <summary>Nobody is in the store and nobody waits behind a door.</summary>
        public bool AllDead
        {
            get
            {
                if (planned.Count > 0) return false;
                foreach (PackState p in packs) if (p.toSpawn > 0) return false;
                foreach (ZombieState z in m.zombies) if (z.Alive) return false;
                return true;
            }
        }

        public void Vanish()
        {
            foreach (ZombieState z in m.zombies)
            {
                m.abilities.Interrupt(z);
                z.hp = 0;
            }
            packs.Clear();
            scents.Clear();
            m.abilities.clouds.Clear();
            HeroSeen = false;
            lastKnownChecked = true;
        }
    }
}
