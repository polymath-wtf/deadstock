using System;
using TD.Entities;
using TD.Shared;
using UnityEngine;

namespace TD.Features
{
    public enum CommandType : byte
    {
        // Hero
        HeroMove, HeroAim, HeroAttack, HeroDash, HeroSkill, HeroBuild,
        // Horde commander
        Deploy, CancelDeploy, Order, Possess, Release,
        // Possessed zombie
        BodyMove, BodyAim, BodyAttack, BodySkill,
        // Both sides
        PickCard, Ready,
        // Debug menu
        DebugSkipPhase, DebugResources, DebugKillBoss,
        ResetLayout
    }

    public enum CommandResult : byte { Ok, WrongSide, WrongPhase, NotEnough, NotAllowed, Invalid }

    /// <summary>
    /// The only way to change a match. Players and bots send the same commands, later the network will too,
    /// so a command holds nothing but plain numbers.
    /// </summary>
    [Serializable]
    public struct Command
    {
        public Side side;
        public CommandType type;
        public int a, b, c;
        public float x, y;

        public Vector2 Point => new Vector2(x, y);

        static Command Make(CommandType type, int a = 0, int b = 0, int c = 0, Vector2 v = default) =>
            new Command { type = type, a = a, b = b, c = c, x = v.x, y = v.y };

        public static Command HeroMove(Vector2 dir) => Make(CommandType.HeroMove, v: dir);
        public static Command HeroAim(Vector2 dir) => Make(CommandType.HeroAim, v: dir);
        public static Command HeroAttack(bool ranged) => Make(CommandType.HeroAttack, ranged ? 1 : 0);
        public static Command HeroDash(Vector2 dir) => Make(CommandType.HeroDash, v: dir);
        public static Command HeroSkill(int slot, Vector2 target) => Make(CommandType.HeroSkill, slot, v: target);
        public static Command HeroBuild(int tower, Vector2Int cell) => Make(CommandType.HeroBuild, tower, cell.x, cell.y);

        public static Command Deploy(int card, int entrance, PackOrder order) => Make(CommandType.Deploy, card, entrance, (int)order);
        public static Command CancelDeploy(int plannedIndex) => Make(CommandType.CancelDeploy, plannedIndex);
        public static Command ResetLayout() => Make(CommandType.ResetLayout);
        public static Command Order(int pack, PackOrder order) => Make(CommandType.Order, pack, (int)order);
        public static Command Order(int pack, PackOrder order, Vector2 target) => Make(CommandType.Order, pack, (int)order, 1, target);
        public static Command Possess(int zombieId) => Make(CommandType.Possess, zombieId);
        public static Command Release() => Make(CommandType.Release);

        public static Command BodyMove(Vector2 dir) => Make(CommandType.BodyMove, v: dir);
        public static Command BodyAim(Vector2 dir) => Make(CommandType.BodyAim, v: dir);
        public static Command BodyAttack() => Make(CommandType.BodyAttack);
        public static Command BodySkill(int slot, Vector2 target) => Make(CommandType.BodySkill, slot, v: target);
        public static Command PickCard(int index) => Make(CommandType.PickCard, index);
        public static Command Ready() => Make(CommandType.Ready);

        public static Command DebugSkipPhase() => Make(CommandType.DebugSkipPhase);
        public static Command DebugResources() => Make(CommandType.DebugResources);
        public static Command DebugKillBoss() => Make(CommandType.DebugKillBoss);
    }

    /// <summary>A controller gets a port of its own side, so it cannot give orders for the opponent.</summary>
    public sealed class CommandPort
    {
        readonly MatchSim match;
        public readonly Side side;

        public CommandPort(MatchSim match, Side side)
        {
            this.match = match;
            this.side = side;
        }

        public CommandResult Send(Command command)
        {
            command.side = side;
            return match.Submit(command);
        }
    }

    /// <summary>Human, bot or, in stage 4, a remote player.</summary>
    public interface ISideController
    {
        void Tick(float dt);
    }
}
