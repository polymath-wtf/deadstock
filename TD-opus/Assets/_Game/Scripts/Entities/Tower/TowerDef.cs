using System;
using UnityEngine;

namespace TD.Entities
{
    public enum TowerKind : byte { Nailgun, Tesla, Spikes, Freezer }

    [Flags]
    public enum MountKind : byte { Floor = 1, Shelf = 2, Any = 3 }

    [Serializable]
    public struct TowerLevel
    {
        /// <summary>Experience that brings the tower to this level. Zero for the first one.</summary>
        public int xp;
        public float hp;
        public float damage;
        public float range;
        public float cooldown;
        /// <summary>Tesla: chain length. Freezer: slow 0..1. Spikes: health lost with every bite.</summary>
        public float special;

        public TowerLevel(int xp, float hp, float damage, float range, float cooldown, float special)
        {
            this.xp = xp;
            this.hp = hp;
            this.damage = damage;
            this.range = range;
            this.cooldown = cooldown;
            this.special = special;
        }
    }

    [CreateAssetMenu(menuName = "TD/Tower")]
    public sealed class TowerDef : ScriptableObject
    {
        public string id;
        public string displayName;
        [TextArea] public string description;
        public TowerKind kind;
        public MountKind mount = MountKind.Any;
        public int cost = 30;
        public TowerLevel[] levels = new TowerLevel[3];
    }
}
