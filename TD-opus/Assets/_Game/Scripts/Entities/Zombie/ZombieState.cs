using UnityEngine;

namespace TD.Entities
{
    public enum TargetKind : byte { None, Hero, Generator, Tower, Rubble, Boards, Shelf }

    public struct AttackTarget
    {
        public TargetKind kind;
        public int id;

        public AttackTarget(TargetKind kind, int id = 0)
        {
            this.kind = kind;
            this.id = id;
        }
    }

    public enum ZombieAction : byte { None, Leap, RamWindup, Ram, Hijack, SlamWindup, GrabWindup, ThrowWindup, EmpWindup, SlamEcho }

    public sealed class ZombieState
    {
        public int id;
        public ZombieDef def;
        public MutationDef mutation;
        /// <summary>A whirl took the metal off the body.</summary>
        public bool gearLost;
        /// <summary>A stealthy zombie gave itself away.</summary>
        public bool revealed;
        public int star = 1;
        public int packId;
        public Vector2 pos, prevPos;
        public Vector2 facing = Vector2.up;
        public float hp, maxHp;
        public float speed, damage;
        public bool Alive => hp > 0;
        public ZombieType Type => def.type;

        public float attackCd, windupLeft;
        public AttackTarget attackTarget;
        public readonly float[] abilityCd = new float[3];
        /// <summary>Numbers with stars and tuning, fixed when the zombie spawns.</summary>
        public readonly SkillStar[] ability = new SkillStar[3];
        public readonly bool[] learned = new bool[3];
        /// <summary>Star of every skill: new rules come with the second and the third one.</summary>
        public readonly int[] abilityStar = { 1, 1, 1 };

        public ZombieAction action;
        public int actionSlot;
        public float actionLeft, actionTotal;
        public Vector2 actionFrom, actionTo;
        public bool actionHitHero;
        public int hijackTowerId = -1;
        /// <summary>The second jump of a runner or the second tower of a conductor was already used.</summary>
        public bool repeated;

        public float stunLeft, slowLeft, slowFactor = 1, shieldLeft, shieldPower, rageLeft, hasteLeft, haste = 1;
        /// <summary>Already took one hit. The first one may be weaker.</summary>
        public bool struck;
        /// <summary>A walker that fell and goes on with its hands.</summary>
        public bool crawling;
        /// <summary>Nothing slows or pushes it while it rages.</summary>
        public bool steady;
        public bool Steady => steady && rageLeft > 0;
        public Vector2 knock;
        public float momentum;
        public bool climbing;
        /// <summary>Freezer that slows this zombie now.</summary>
        public int chilledBy = -1;

        public bool possessed;
        public Vector2 moveInput;
        public bool carriesCore;

        public bool onCart;
        public int cartSlot;
        public bool Stunned => onCart || stunLeft > 0;
        public bool Has(MutationBehaviour b) => mutation != null && !gearLost && mutation.behaviour == b;
    }
}
