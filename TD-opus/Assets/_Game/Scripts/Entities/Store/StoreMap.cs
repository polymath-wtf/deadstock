using System.Collections.Generic;
using UnityEngine;

namespace TD.Entities
{
    public enum ShelfKind : byte { Shelf, Fridge, Counter, Crate }

    public sealed class ShelfState
    {
        public int id;
        public ShelfKind kind;
        public bool horizontal;
        /// <summary>Standing cells, or the cells of the pile after the shelf fell.</summary>
        public List<Vector2Int> cells = new List<Vector2Int>();
        public bool toppled;
        public bool destroyed;
        public Vector2Int fallDir;
        public float hp, maxHp;
        public bool CanTopple => !toppled && !destroyed && kind != ShelfKind.Counter;

        public Vector2 Center
        {
            get
            {
                Vector2 sum = Vector2.zero;
                foreach (Vector2Int c in cells) sum += StoreGrid.Center(c);
                return cells.Count > 0 ? sum / cells.Count : sum;
            }
        }
    }

    public enum EntranceKind : byte { Door, Window, StorageGate, Breach, Vent, RoofHole }

    public sealed class EntranceState
    {
        public int id;
        public EntranceKind kind;
        /// <summary>Wall cells of the opening. Empty for vents and roof holes.</summary>
        public List<Vector2Int> cells = new List<Vector2Int>();
        public Vector2Int outward;
        public Vector2 pos;
        public Vector2 spawnPos;
        public bool open;
        public float boards, maxBoards;
        public bool InsideStore => cells.Count == 0;
    }

    /// <summary>Everything the generator builds from the seed.</summary>
    public sealed class StoreMap
    {
        public int seed;
        public StoreGrid grid;
        public readonly List<ShelfState> shelves = new List<ShelfState>();
        /// <summary>In the order they open.</summary>
        public readonly List<EntranceState> entrances = new List<EntranceState>();
        public readonly List<StashState> stashes = new List<StashState>();
        public readonly List<Vector2Int> pillars = new List<Vector2Int>();
        public readonly List<Vector2Int> generatorCells = new List<Vector2Int>();
        public RectInt interior;
        public Vector2 generatorPos;
        public Vector2 heroSpawn;
    }
}
