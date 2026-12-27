using TD.Shared;

namespace TD.Features
{
    /// <summary>Creates a match and puts a human or a bot on each side.</summary>
    public static class MatchFactory
    {
        public static MatchSim Create(GameDatabase db, MatchConfig config)
        {
            var match = new MatchSim(db, config);
            match.heroController = Controller(match, config.hero, Side.Hero);
            match.hordeController = Controller(match, config.zombie, Side.Zombie);
            return match;
        }

        static ISideController Controller(MatchSim match, ControllerKind kind, Side side)
        {
            var port = new CommandPort(match, side);
            switch (kind)
            {
                case ControllerKind.Human: return new HumanController(port);
                case ControllerKind.Bot:
                    int seed = match.config.seed * 31 + (int)side;
                    return side == Side.Hero
                        ? (ISideController)new HeroBot(new HeroSenses(match), port, seed)
                        : new HordeBot(new HordeSenses(match), port, seed);
                default: throw new System.NotSupportedException("Remote controller arrives in stage 4.");
            }
        }
    }
}
