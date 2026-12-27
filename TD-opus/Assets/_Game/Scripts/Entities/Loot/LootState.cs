using System;
using UnityEngine;

namespace TD.Entities
{
    /// <summary>Everything valuable left the shelves long ago, so loot sits in odd places.</summary>
    public enum StashKind : byte
    {
        CashRegister, CeilingTile, FreezerBottom, VendingMachine, ClawMachine, Mannequin,
        LostAndFound, PetFoodSack, StaffLocker, FakePlant, PiggyBank, BrokenDrone
    }

    [Serializable]
    public struct StashDef
    {
        public StashKind kind;
        public string displayName;
        public float holdSeconds;
        public int minParts;
        public int maxParts;
        /// <summary>Loud stashes pay more, but the horde hears them.</summary>
        public float noise;

        public StashDef(StashKind kind, string displayName, float holdSeconds, int minParts, int maxParts, float noise)
        {
            this.kind = kind;
            this.displayName = displayName;
            this.holdSeconds = holdSeconds;
            this.minParts = minParts;
            this.maxParts = maxParts;
            this.noise = noise;
        }
    }

    public sealed class StashState
    {
        public int id;
        public StashDef def;
        public Vector2 pos;
        public int parts;
        public bool Filled => parts > 0;
        /// <summary>0 near the generator, 1 at the farthest stash.</summary>
        public float remoteness;
    }
}
