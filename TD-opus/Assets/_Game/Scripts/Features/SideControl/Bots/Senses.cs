using System.Collections.Generic;
using TD.Entities;
using TD.Shared;
using UnityEngine;

namespace TD.Features
{
    /// <summary>What a hero player sees on the screen. The hero bot gets nothing else.</summary>
    public sealed class HeroSenses
    {
        const float ScreenRadius = 13;

        readonly MatchSim m;
        readonly List<ZombieState> visible = new List<ZombieState>();
        public HeroSenses(MatchSim match) { m = match; }

        public HeroState Hero => m.hero;
        public GeneratorState Generator => m.generator;
        public CoreState Core => m.core;
        public StoreGrid Grid => m.Grid;
        public StoreMap Map => m.map;
        public BalanceDef Balance => m.balance;
        public IReadOnlyList<TowerState> Towers => m.towers;
        public IReadOnlyList<ClutchState> Clutches => m.clutches.list;
        public RunProgress Progress => m.heroProgress;
        public bool InBreak => m.waves.InBreak;
        public float TimeLeft => m.waves.TimeLeft;
        public int WaveIndex => m.waves.Index;
        public float Time => m.Time;
        public CommandResult CanBuild(int tower, Vector2Int cell) => m.building.CanBuild(tower, cell);

        public List<ZombieState> Zombies()
        {
            visible.Clear();
            foreach (ZombieState z in m.zombies)
                if (z.Alive && Vector2.Distance(z.pos, m.hero.pos) < ScreenRadius) visible.Add(z);
            return visible;
        }
    }

    /// <summary>What the horde commander sees: own zombies, the building, and the hero only while the horde sees them.</summary>
    public sealed class HordeSenses
    {
        readonly MatchSim m;
        public HordeSenses(MatchSim match) { m = match; }

        public IReadOnlyList<PackState> Packs => m.horde.packs;
        public IReadOnlyList<PlannedPack> Planned => m.horde.planned;
        public IReadOnlyList<TowerState> Towers => m.towers;
        public StoreMap Map => m.map;
        public StoreGrid Grid => m.Grid;
        public GameDatabase Db => m.db;
        public RunProgress Progress => m.hordeProgress;
        public ZombieType[] Deck => m.horde.Deck;
        public bool CardFree(int card) => m.horde.cardUses[card] < m.horde.CardLimit;
        public int PacksLeft => m.horde.PacksLeft;
        public int Parties => m.horde.Parties;
        public bool InBreak => m.waves.InBreak;
        public bool Final => m.waves.Final;
        public float WaveTime => m.waves.WaveTime;
        public float WaveSeconds => m.waves.Current.seconds;
        public int WaveIndex => m.waves.Index;
        public float Time => m.Time;
        public Vector2 GeneratorPos => m.generator.pos;
        public bool HeroSeen => m.horde.HeroSeen;
        public Vector2 HeroLastKnown => m.horde.HeroLastKnown;
        public float HeroUnknownFor => m.Time - m.horde.HeroKnownAt;
        public ZombieState Body => m.possession.Body;
        public float PossessionCooldown => m.possession.Cooldown;

        public int Alive
        {
            get
            {
                int n = 0;
                foreach (PackState p in m.horde.packs) n += p.members.Count + p.toSpawn;
                return n;
            }
        }
    }
}
