using TD.Entities;
using TD.Shared;
using UnityEngine;

namespace TD.Features
{
    /// <summary>The commander plays one zombie by hand. Its death returns to the commander view, not to the menu.</summary>
    public sealed class PossessionSystem
    {
        readonly MatchSim m;
        public int BodyId { get; private set; } = -1;
        public float Cooldown { get; private set; }
        public ZombieState Body => BodyId < 0 ? null : m.FindZombie(BodyId);

        public PossessionSystem(MatchSim match) { m = match; }

        public CommandResult Possess(int zombieId)
        {
            if (Cooldown > 0) return CommandResult.NotAllowed;
            ZombieState z = m.FindZombie(zombieId);
            if (z == null) return CommandResult.Invalid;
            if (BodyId == zombieId) return CommandResult.Ok;
            Leave();
            BodyId = z.id;
            z.possessed = true;
            z.climbing = z.Type == ZombieType.Runner;
            z.moveInput = Vector2.zero;
            m.Emit(MatchEventType.Possessed, z.id, z.pos);
            return CommandResult.Ok;
        }

        public CommandResult Release()
        {
            if (BodyId < 0) return CommandResult.Invalid;
            Leave();
            return CommandResult.Ok;
        }

        void Leave()
        {
            if (BodyId < 0) return;
            ZombieState z = m.zombies.Find(o => o.id == BodyId);
            BodyId = -1;
            Cooldown = m.balance.possessionCooldown;
            if (z == null) return;
            z.possessed = false;
            z.moveInput = Vector2.zero;
            m.Emit(MatchEventType.Released, z.id, z.pos);
        }

        public void OnZombieDied(ZombieState z)
        {
            if (z.id == BodyId) Leave();
        }

        public CommandResult Drive(in Command c)
        {
            ZombieState z = Body;
            if (z == null) return CommandResult.Invalid;
            if (z.onCart) return CommandResult.NotAllowed;
            switch (c.type)
            {
                case CommandType.BodyMove: z.moveInput = Vector2.ClampMagnitude(c.Point, 1); return CommandResult.Ok;
                case CommandType.BodyAim: z.facing = Geometry.SafeNormalize(c.Point, z.facing); return CommandResult.Ok;
                case CommandType.BodyAttack: return m.zombieSystem.AttackForward(z);
                case CommandType.BodySkill: return m.abilities.Use(z, c.a, c.Point);
            }
            return CommandResult.Invalid;
        }

        public void Tick(float dt) => Cooldown -= dt;
    }
}
