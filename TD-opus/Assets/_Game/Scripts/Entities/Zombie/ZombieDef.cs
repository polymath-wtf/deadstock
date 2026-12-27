using System;
using UnityEngine;

namespace TD.Entities
{
    public enum ZombieType : byte { Walking, Runner, Tank, Special, Boss }

    /// <summary>Multipliers of the star level.</summary>
    [Serializable]
    public struct ZombieStar
    {
        public float hp;
        public float speed;
        public float damage;

        public ZombieStar(float hp, float speed, float damage)
        {
            this.hp = hp;
            this.speed = speed;
            this.damage = damage;
        }
    }

    /// <summary>One class for the four horde types and the boss. A new type is a new asset.</summary>
    [CreateAssetMenu(menuName = "TD/Zombie")]
    public sealed class ZombieDef : ScriptableObject
    {
        public string id;
        public string displayName;
        [TextArea] public string description;
        public ZombieType type;
        /// <summary>Strong enough to bring a shelf down with its hands.</summary>
        public bool BreaksShelves => type == ZombieType.Tank || type == ZombieType.Boss;
        public float maxHp = 40;
        public float speed = 2.2f;
        public float damage = 8;
        public float attackCooldown = 1.1f;
        public float attackWindup = 0.3f;
        public float attackRange = 0.9f;
        public float structureDamage = 0.65f;
        public float radius = 0.34f;
        public float vision = 10;
        public float knockbackTaken = 1;
        public int packSize = 6;
        /// <summary>Experience of the tower that kills it.</summary>
        public int xp = 4;
        public int cardPower = 8;
        public ZombieStar[] stars = new ZombieStar[StarTrack.MaxStars];
        /// <summary>New rule of the second and the third star.</summary>
        public string[] starTexts = new string[0];
        public string StarText(int star) => StarTrack.TextOf(starTexts, star);
        public StarTrack track = new StarTrack();
        /// <summary>Horde types know the first one and learn the other two during the run.</summary>
        public SkillDef[] abilities = new SkillDef[3];

        public ZombieStar At(int star) => stars[Mathf.Clamp(star, 1, stars.Length) - 1];
    }
}
