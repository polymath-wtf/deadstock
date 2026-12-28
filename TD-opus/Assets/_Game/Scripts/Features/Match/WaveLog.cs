using System;
using TD.Entities;
using UnityEngine;

namespace TD.Features
{
    /// <summary>What takes health from the hero or the generator. The first five are claws, the next five are skills of the same types.</summary>
    public enum Harm : byte
    {
        Walking, Runner, Tank, Special, Boss,
        WalkingSkill, RunnerSkill, TankSkill, SpecialSkill, BossSkill,
        Poison, Shelf, Tower, Spikes, Blackout, Overtime
    }

    /// <summary>Losses of one wave.</summary>
    public sealed class WaveStats
    {
        public static readonly int HarmCount = Enum.GetValues(typeof(Harm)).Length;

        public float seconds;
        public int parties, started, scheduled, released, skills, remaining;
        public float lastRelease, parts;
        public bool timedOut;
        /// <summary>Shares of full health, so matches with different passives can be compared.</summary>
        public float heroStart, heroLost, heroLowest = 1;
        public float generatorStart, generatorLost;
        public int towersStart, towersLost, kills;
        public readonly float[] heroBy = new float[HarmCount], generatorBy = new float[HarmCount];
    }

    /// <summary>The diary of a match for balance reports. It counts and never changes the rules.</summary>
    public sealed class WaveLog
    {
        readonly MatchSim m;
        public readonly WaveStats[] waves;
        /// <summary>The last thing that has hurt the hero. The killer, if they are dead.</summary>
        public Harm LastHarm { get; private set; }

        public WaveLog(MatchSim match)
        {
            m = match;
            waves = new WaveStats[match.db.waves.waves.Length];
            for (int i = 0; i < waves.Length; i++) waves[i] = new WaveStats();
        }

        public WaveStats Now => waves[m.waves.Index];

        public static Harm Claws(ZombieState z) => (Harm)(int)z.Type;
        public static Harm Skill(ZombieState z) => (Harm)((int)z.Type + (int)Harm.WalkingSkill);

        public void WaveStarted()
        {
            Now.heroStart = Now.heroLowest = m.hero.hp / m.hero.maxHp;
            Now.generatorStart = m.generator.hp / m.generator.maxHp;
            Now.towersStart = m.towers.Count;
        }

        public void HeroHurt(float amount, Harm by)
        {
            float share = amount / m.hero.maxHp;
            Now.heroLost += share;
            Now.heroBy[(int)by] += share;
            Now.heroLowest = Mathf.Min(Now.heroLowest, m.hero.hp / m.hero.maxHp);
            LastHarm = by;
        }

        public void GeneratorHurt(float amount, Harm by)
        {
            float share = amount / m.generator.maxHp;
            Now.generatorLost += share;
            Now.generatorBy[(int)by] += share;
        }
    }
}
