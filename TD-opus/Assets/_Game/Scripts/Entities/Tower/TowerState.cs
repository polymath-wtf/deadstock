using UnityEngine;

namespace TD.Entities
{
    public sealed class TowerState
    {
        public int id;
        public TowerDef def;
        public int level = 1;
        public Vector2Int cell;
        public Vector2 pos;
        public int shelfId = -1;
        public bool OnShelf => shelfId >= 0;
        public bool onPillar;
        public bool Elevated => OnShelf || onPillar;
        /// <summary>Lies on the floor: zombies walk over it and cannot hit or hijack it.</summary>
        public bool Flat => def.kind == TowerKind.Spikes;
        /// <summary>Claws reach only what stands on the floor. A shelf has to be brought down.</summary>
        public bool InReach => !Elevated && !Flat;
        public float xp;
        public float hp, maxHp;
        public float cd;
        /// <summary>Seconds without power after an EMP.</summary>
        public float offLeft;
        public bool powered = true;
        /// <summary>Zombie that turned this tower against the hero, or -1.</summary>
        public int hijackerId = -1;
        public bool Hijacked => hijackerId >= 0;
        public Vector2 lookDir = Vector2.up;
        public TowerLevel Stats => def.levels[level - 1];
        public bool MaxLevel => level >= def.levels.Length;
        public int XpNeeded => MaxLevel ? 0 : def.levels[level].xp;
    }
}
