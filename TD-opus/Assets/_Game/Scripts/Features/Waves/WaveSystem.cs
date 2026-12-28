using TD.Entities;
using TD.Shared;
using UnityEngine;

namespace TD.Features
{
    public enum MatchPhase : byte { Prep, Wave, Break }

    /// <summary>The clock of the match: preparation, waves with a timer, breaks, the boss.</summary>
    public sealed class WaveSystem
    {
        readonly MatchSim m;
        readonly bool[] ready = new bool[2];
        int bossId = -1;
        bool bossCame;

        public MatchPhase Phase { get; private set; }
        public float TimeLeft { get; private set; }
        public float WaveTime { get; private set; }
        public int Index { get; private set; }
        public int WaveNumber => Index + 1;
        public int WaveCount => m.db.waves.waves.Length;
        public WaveEntry Current => m.db.waves.waves[Index];
        public bool Final => Index == WaveCount - 1;
        public bool InBreak => Phase != MatchPhase.Wave;
        public bool Overtime => Final && Phase == MatchPhase.Wave && TimeLeft <= 0;
        public bool FinalWaveSurvived { get; private set; }
        public bool BossDead => bossCame && Boss == null;
        /// <summary>The last wave counts as soon as the boss is dead.</summary>
        public int Passed => BossDead ? WaveCount : Index;
        public ZombieState Boss => bossId < 0 ? null : m.FindZombie(bossId);

        public WaveSystem(MatchSim match) { m = match; }

        public bool IsReady(Side side) => ready[(int)side];

        public void Begin() => Prepare(MatchPhase.Prep, m.db.waves.prepSeconds + m.config.extraPrep);

        void Prepare(MatchPhase phase, float seconds)
        {
            Phase = phase;
            TimeLeft = seconds;
            ready[0] = ready[1] = false;
            // Openings of the next wave are visible in the break, so both sides can plan.
            for (int i = 0; i < Current.openEntrances && i < m.map.entrances.Count; i++) Open(m.map.entrances[i]);
            m.horde.PrepareWave();
            m.Emit(MatchEventType.PhaseChanged, (int)phase, value: Index);
        }

        /// <summary>This wave is the first one for the door.</summary>
        public bool JustOpened(EntranceState e) => e.open && e.id >= (Index == 0 ? 0 : m.db.waves.waves[Index - 1].openEntrances);

        /// <summary>Cards are picked in breaks only.</summary>
        void DealCards()
        {
            m.heroProgress.Deal();
            m.hordeProgress.Deal();
        }

        void Open(EntranceState e)
        {
            if (e.open) return;
            e.open = true;
            foreach (Vector2Int c in e.cells)
            {
                if (e.boards > 0) m.Grid.Set(c, CellType.Boards, e.id);
                else m.Grid.Set(c, CellType.Floor);
            }
            m.Emit(MatchEventType.EntranceOpened, e.id, e.pos);
        }

        public CommandResult SetReady(Side side)
        {
            if (!InBreak) return CommandResult.WrongPhase;
            ready[(int)side] = true;
            return CommandResult.Ok;
        }

        public void SkipPhase() => TimeLeft = InBreak || !Final ? 0 : Mathf.Min(TimeLeft, 0.1f);

        public void Tick(float dt)
        {
            TimeLeft -= dt;
            if (InBreak)
            {
                DealCards();
                if (TimeLeft <= 0 || (ready[0] && ready[1])) StartWave();
                return;
            }
            WaveTime += dt;
            m.log.Now.seconds = WaveTime;
            if (Final) TickFinal(dt);
            else if (TimeLeft <= 0 || (m.horde.PacksLeft <= 0 && m.horde.AllDead)) EndWave();
        }

        void StartWave()
        {
            // Cards first: one of them brings more parties.
            m.heroProgress.TakeRest();
            m.hordeProgress.TakeRest();
            m.heroes.RefreshStats();
            m.horde.StartWave(IsReady(Side.Zombie));
            Phase = MatchPhase.Wave;
            TimeLeft = Current.seconds;
            WaveTime = 0;
            m.log.WaveStarted();
            m.log.Now.parties = m.horde.Parties;
            m.Emit(MatchEventType.PhaseChanged, (int)Phase, value: Index);
            m.clutches.Hatch();
        }

        void EndWave()
        {
            m.log.Now.timedOut = TimeLeft <= 0;
            m.log.Now.remaining = m.zombies.FindAll(z => z.Alive).Count;
            m.heroSkills.CancelRide();
            m.clutches.OnWaveEnd();
            m.possession.Release();
            m.horde.Vanish();
            m.heroProgress.LevelUpBy(m.balance.cardsPerLevel);
            m.hordeProgress.LevelUpBy(m.balance.cardsPerLevel);
            HeroState h = m.hero;
            float heal = Mathf.Min(h.maxHp - h.hp, h.maxHp * m.balance.breakHealShare);
            h.hp += heal;
            m.Emit(MatchEventType.HeroHealed, 0, h.pos, value: heal);
            foreach (StashState s in m.map.stashes)
                if (!s.Filled && m.rng.Chance(m.db.level.refillShare)) StoreGenerator.Refill(s, m.rng);
            Index++;
            Prepare(MatchPhase.Break, m.db.waves.breakSeconds);
        }

        void TickFinal(float dt)
        {
            if (!bossCame && WaveTime >= m.db.waves.bossDelay)
            {
                bossCame = true;
                PackState pack = m.horde.NewPack(ZombieType.Boss, PackOrder.Siege);
                bossId = m.horde.SpawnZombie(pack, ZombieType.Boss, m.map.entrances[0].spawnPos).id;
            }
            if (BossDead && (TimeLeft <= 0 || (m.horde.PacksLeft <= 0 && m.horde.AllDead))) FinalWaveSurvived = true;
            // Nobody can sit it out: with the boss alive the generator dies.
            else if (Overtime) m.combat.HurtGenerator(m.generator.maxHp * m.balance.overtimeDrainPerSecond * dt, Harm.Overtime, true);
        }
    }
}
