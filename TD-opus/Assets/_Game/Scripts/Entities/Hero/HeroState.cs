using UnityEngine;

namespace TD.Entities
{
    public enum InteractKind : byte { None, Core, InsertCore, Loot, Clutch, Unplug, Boards }

    public sealed class HeroState
    {
        public const int SkillCount = 3;

        public HeroDef def;
        public Vector2 pos, prevPos;
        public Vector2 moveInput;
        public Vector2 aim = Vector2.up;
        public float hp, maxHp;
        public float damageMult = 1, speedMult = 1, towerMult = 1, cooldownMult = 1, lootMult = 1, regen;
        public bool Alive => hp > 0;

        public WeaponDef melee, ranged;
        public GearDef gear;
        public float meleeCd, rangedCd;
        public readonly int[] skillStars = { 1, 1, 1 };
        /// <summary>Numbers with stars and tuning.</summary>
        public readonly SkillStar[] skill = new SkillStar[SkillCount];
        public readonly float[] skillCd = new float[SkillCount];

        /// <summary>Seconds until all charges of the dash are back.</summary>
        public float dashCd, dashLeft;
        public float dashFull = 1;
        public int dashCharges = 1;
        /// <summary>Seconds until the next dash.</summary>
        public float DashWait => Mathf.Max(0, dashCd - (dashCharges - 1) * dashFull);
        public Vector2 dashFrom, dashTo;
        public bool Dashing => dashLeft > 0;
        /// <summary>The hero rides a rocket cart: untouchable, but cannot fight.</summary>
        public float rideLeft;
        public Vector2 rideDir;
        public bool Riding => rideLeft > 0;
        /// <summary>A short time after the blast when the cart can start again for free.</summary>
        public float rideAgainLeft;
        /// <summary>The hero spins with the blade: walks and cannot be hurt, but cannot swing or shoot.</summary>
        public float whirlLeft;
        public bool Whirling => whirlLeft > 0;
        public bool Untouchable => Dashing || Riding || Whirling;
        /// <summary>Towers shoot faster after a good repair.</summary>
        public float overclockLeft;
        public float slowLeft, slowFactor = 1;
        public float poisonLeft, poisonPerSecond;
        /// <summary>A bite of an angry horde stops the regeneration.</summary>
        public float woundLeft;
        /// <summary>Counts attacks: every fourth one may stun.</summary>
        public int blows;
        public Vector2 knock;
        public float hurtAt = -100;

        /// <summary>Work starts by itself when the hero stands next to something.</summary>
        public InteractKind interactKind;
        public int interactId = -1;
        public float interactProgress, interactNeeded;

        public float parts;
        public float partsSpent;
        public bool carriesCore;

        public bool SkillReady(int i) => skillCd[i] <= 0 || (rideAgainLeft > 0 && def.skills[i].kind == SkillKind.RocketCart);
    }
}
