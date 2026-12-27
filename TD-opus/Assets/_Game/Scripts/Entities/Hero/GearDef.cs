using UnityEngine;

namespace TD.Entities
{
    /// <summary>Clothes of the hero. One slot, visible on the model, changes the way of playing.</summary>
    [CreateAssetMenu(menuName = "TD/Gear")]
    public sealed class GearDef : ScriptableObject
    {
        public string id;
        public string displayName;
        [TextArea] public string description;
        public int powerCost = 10;
        public float hpMult = 1;
        public float speedMult = 1;
        public float dashDistanceMult = 1;
        public float dashCooldownMult = 1;
        public float lootMult = 1;
        public int startParts;
        /// <summary>Share of damage blocked when the hero faces the attacker.</summary>
        public float frontArmor;
    }
}
