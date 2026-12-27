using TD.Shared;
using UnityEngine;

namespace TD.Entities
{
    public enum StatKind
    {
        MaxHp, Damage, Speed,
        // Hero
        TowerDamage, SkillCooldown, Loot, Regen,
        // Horde
        Structure, AttackSpeed, Parties
    }

    /// <summary>Run passive. One card of every level is a passive.</summary>
    [CreateAssetMenu(menuName = "TD/Passive")]
    public sealed class PassiveDef : ScriptableObject
    {
        public string id;
        public string displayName;
        [TextArea] public string description;
        public Side side;
        public StatKind stat;
        /// <summary>What every level adds. A share, or a plain number for health of the hero, regeneration and parties.</summary>
        public float[] steps = { 0.1f, 0.1f, 0.1f };
        /// <summary>A new rule that the last level gives. Empty when the numbers are enough.</summary>
        public string perk = "";

        public int MaxLevel => steps.Length;
        public bool Plain => stat == StatKind.Parties || stat == StatKind.Regen || (stat == StatKind.MaxHp && side == Side.Hero);

        public float At(int level)
        {
            float sum = 0;
            for (int i = 0; i < level && i < steps.Length; i++) sum += steps[i];
            return sum;
        }
    }
}
