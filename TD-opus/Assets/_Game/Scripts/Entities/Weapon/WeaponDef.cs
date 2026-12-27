using UnityEngine;

namespace TD.Entities
{
    [CreateAssetMenu(menuName = "TD/Weapon")]
    public sealed class WeaponDef : ScriptableObject
    {
        public string id;
        public string displayName;
        [TextArea] public string description;
        public bool ranged;
        public bool ownedFromStart;
        public int powerCost = 10;
        public float damage = 20;
        public float cooldown = 0.5f;
        public float range = 2;
        public float knockback = 2;
        /// <summary>The horde hears the hit from this distance.</summary>
        public float noise = 3;
        [Header("Melee")]
        public float arcDegrees = 120;
        [Header("Ranged")]
        /// <summary>0 is an instant hit.</summary>
        public float projectileSpeed = 18;
        public int pierce = 0;
        /// <summary>Ricochets from walls and shelves.</summary>
        public int bounces = 0;
        /// <summary>Flies back to the hero and hits again.</summary>
        public bool returns;
        public float blastRadius = 0;
        [Header("On hit")]
        public float stunSeconds = 0;
        /// <summary>Extra zombies hit by lightning.</summary>
        public int chain = 0;
    }
}
