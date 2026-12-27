namespace TD.Shared
{
    public enum Side : byte { Hero = 0, Zombie = 1 }

    public static class SideExtensions
    {
        public static Side Opponent(this Side side) => side == Side.Hero ? Side.Zombie : Side.Hero;
    }
}
