using UnityEngine;

namespace TD.Entities
{
    /// <summary>A mutation must change how the type plays, not only its numbers.</summary>
    public enum MutationBehaviour : byte
    {
        None,
        /// <summary>Share of damage blocked from the front. A whirl tears the plate off.</summary>
        FrontPlate,
        /// <summary>Speed gained on a straight run.</summary>
        Momentum,
        /// <summary>Share of arrow and tower damage blocked. Melee ignores it, a whirl takes it.</summary>
        Helmet,
        /// <summary>Damage returned to a hero who hits it in melee.</summary>
        Spikes,
        /// <summary>Poison damage per second after a bite.</summary>
        ToxicBite,
        /// <summary>Towers do not notice the box until it is hit or attacks.</summary>
        Stealth,
        /// <summary>Speed of everyone around while the siren is alive.</summary>
        Siren,
        /// <summary>Seconds the towers around stay off after its death.</summary>
        Battery
    }

    public enum MutationGroup : byte { Armor, Attack, Mutation }

    [CreateAssetMenu(menuName = "TD/Mutation")]
    public sealed class MutationDef : ScriptableObject
    {
        public string id;
        public string displayName;
        [TextArea] public string description;
        public MutationGroup group;
        public ZombieType target;
        public int powerCost = 12;
        public float hpMult = 1;
        public float speedMult = 1;
        public float damageMult = 1;
        public MutationBehaviour behaviour;
        /// <summary>See the behaviour for the meaning.</summary>
        public float behaviourPower;
    }
}
