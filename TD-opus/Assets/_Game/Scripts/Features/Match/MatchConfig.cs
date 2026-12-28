using System;
using TD.Entities;
using TD.Shared;

namespace TD.Features
{
    public enum ControllerKind : byte { Human, Bot, Remote }

    /// <summary>All differences between PVE, PVP and a balance test are here, never in the combat code.</summary>
    [Serializable]
    public sealed class MatchConfig
    {
        public int seed = 1;
        public ControllerKind hero = ControllerKind.Human;
        public ControllerKind zombie = ControllerKind.Bot;
        public int powerBudget = 100;
        public HeroLoadout heroLoadout = new HeroLoadout();
        public HordeLoadout hordeLoadout = new HordeLoadout();
        /// <summary>More time before the first wave for a player who still learns.</summary>
        public float extraPrep;
        public bool allowDebug;

        public ControllerKind Of(Side side) => side == Side.Hero ? hero : zombie;
    }

    public enum EndReason : byte { HeroDied, GeneratorDestroyed, CoreStolen, BossKilled }

    [Serializable]
    public sealed class MatchResult
    {
        public Side winner;
        public EndReason reason;
        public int seed;
        public int wave;
        public int wavesPassed;
        public float seconds;
        public int kills;
        public float partsSpent;
        public float heroDamageTaken;
        public float generatorHpLeft;
        public VictoryLoot Loot { get; internal set; }
        // Local matches have one profile per side. Reopening the result reuses its receipt.
        internal MatchReward heroReward, hordeReward;
    }

    public sealed class VictoryLoot
    {
        public string Guaranteed { get; }
        public bool BonusEligible { get; }
        public string Bonus { get; }

        public VictoryLoot(GameDatabase db, Side winner, bool eligible, Rng rng)
        {
            BonusEligible = eligible;
            bool bonus = eligible && rng.Chance(db.balance.victoryBonusChance);
            var pool = db.Items(winner == Side.Hero ? ItemKind.Rare : ItemKind.Trophy);
            if (pool.Count == 0) throw new InvalidOperationException($"No victory items for {winner}");
            int index = rng.Range(0, pool.Count);
            Guaranteed = pool[index].id;
            if (!bonus) return;
            if (pool.Count > 1) pool.RemoveAt(index);
            Bonus = rng.Pick(pool).id;
        }
    }
}
