using System.Collections.Generic;
using TD.Entities;
using UnityEngine;

namespace TD.Features
{
    /// <summary>Hunt goes for the hero, Siege for towers and the generator.</summary>
    public enum PackOrder : byte { Hunt, Siege }

    /// <summary>A party on the field: one type, one order.</summary>
    public sealed class PackState
    {
        public int id;
        public ZombieType type;
        public int entranceId = -1;
        public PackOrder order;
        public bool hasTarget;
        public Vector2 target;
        public int toSpawn;
        public float spawnCd;

        public readonly List<ZombieState> members = new List<ZombieState>();
        public Vector2 center;
        public FlowField field;
        public Vector2 goal;
        public float thinkAt;
        public float scentTime = -1;
        public Vector2 wander;
        public float wanderUntil;

        public bool Empty => toSpawn <= 0 && members.Count == 0;
    }

    /// <summary>A party that waits behind its door.</summary>
    public struct PlannedPack
    {
        public int card;
        public int entranceId;
        public PackOrder order;
    }
}
