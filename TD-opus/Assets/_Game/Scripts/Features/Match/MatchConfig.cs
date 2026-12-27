using System;
using System.Collections.Generic;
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
        public List<string> rareItems = new List<string>();
        public List<string> trophies = new List<string>();
    }
}
