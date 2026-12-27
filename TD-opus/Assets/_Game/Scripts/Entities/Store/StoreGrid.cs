using System;
using UnityEngine;

namespace TD.Entities
{
    public enum CellType : byte { Outside, Wall, Floor, Shelf, Counter, Rubble, Tower, Boards, Generator }

    /// <summary>One cell is one square meter. Movement, sight and paths all read this grid.</summary>
    public sealed class StoreGrid
    {
        public readonly int width, height;
        public readonly CellType[] cells;
        /// <summary>Id of the shelf, tower or entrance in the cell, -1 if empty.</summary>
        public readonly int[] occupant;
        public int Version { get; private set; }

        public StoreGrid(int width, int height)
        {
            this.width = width;
            this.height = height;
            cells = new CellType[width * height];
            occupant = new int[width * height];
            Array.Fill(occupant, -1);
        }

        public int Index(Vector2Int c) => c.y * width + c.x;
        public bool Inside(Vector2Int c) => c.x >= 0 && c.y >= 0 && c.x < width && c.y < height;
        public CellType At(Vector2Int c) => At(c.x, c.y);
        public CellType At(int x, int y) => x >= 0 && y >= 0 && x < width && y < height ? cells[y * width + x] : CellType.Wall;
        public int OccupantAt(Vector2Int c) => Inside(c) ? occupant[Index(c)] : -1;

        public void Set(Vector2Int c, CellType type, int id = -1)
        {
            int i = Index(c);
            cells[i] = type;
            occupant[i] = id;
            Version++;
        }

        public static Vector2Int CellOf(Vector2 p) => new Vector2Int(Mathf.FloorToInt(p.x), Mathf.FloorToInt(p.y));
        public static Vector2 Center(Vector2Int c) => new Vector2(c.x + 0.5f, c.y + 0.5f);

        static bool BlocksSight(CellType t) => t == CellType.Wall || t == CellType.Shelf || t == CellType.Boards;

        /// <summary>Tall shelves, walls and boards hide what is behind them.</summary>
        public bool HasSight(Vector2 from, Vector2 to)
        {
            Vector2 d = to - from;
            int steps = Mathf.CeilToInt(d.magnitude / 0.25f);
            Vector2Int start = CellOf(from), end = CellOf(to);
            for (int i = 1; i < steps; i++)
            {
                Vector2Int c = CellOf(from + d * ((float)i / steps));
                if (c == start || c == end) continue;
                if (BlocksSight(At(c))) return false;
            }
            return true;
        }

        /// <summary>True when a unit can walk the straight line without touching anything.</summary>
        public bool HasWalkLine(Vector2 from, Vector2 to, float radius, PassMask mask)
        {
            Vector2 d = to - from;
            float len = d.magnitude;
            if (len < 0.01f) return true;
            Vector2 side = new Vector2(-d.y, d.x) / len * radius;
            int steps = Mathf.CeilToInt(len / 0.3f);
            for (int i = 0; i <= steps; i++)
            {
                Vector2 p = from + d * ((float)i / steps);
                if (!mask.Allows(At(CellOf(p + side))) || !mask.Allows(At(CellOf(p - side)))) return false;
            }
            return true;
        }

        /// <summary>Moves a circle and slides along blocked cells.</summary>
        public Vector2 Move(Vector2 pos, Vector2 delta, float radius, PassMask mask)
        {
            int parts = Mathf.Max(1, Mathf.CeilToInt(delta.magnitude / 0.4f));
            Vector2 step = delta / parts;
            for (int i = 0; i < parts; i++)
            {
                Vector2 x = new Vector2(pos.x + step.x, pos.y);
                if (Fits(x, pos, radius, mask)) pos = x;
                Vector2 y = new Vector2(pos.x, pos.y + step.y);
                if (Fits(y, pos, radius, mask)) pos = y;
            }
            return pos;
        }

        bool Fits(Vector2 p, Vector2 current, float r, PassMask mask)
        {
            // A cell the unit already touches never holds it, so a unit caught by a falling shelf can walk out.
            int cx0 = Mathf.FloorToInt(current.x - r), cx1 = Mathf.FloorToInt(current.x + r);
            int cy0 = Mathf.FloorToInt(current.y - r), cy1 = Mathf.FloorToInt(current.y + r);
            int x0 = Mathf.FloorToInt(p.x - r), x1 = Mathf.FloorToInt(p.x + r);
            int y0 = Mathf.FloorToInt(p.y - r), y1 = Mathf.FloorToInt(p.y + r);
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    if (mask.Allows(At(x, y))) continue;
                    if (x >= cx0 && x <= cx1 && y >= cy0 && y <= cy1 && MovesAway(p, current, x, y)) continue;
                    return false;
                }
            return true;
        }

        static bool MovesAway(Vector2 p, Vector2 current, int x, int y)
        {
            Vector2 center = new Vector2(x + 0.5f, y + 0.5f);
            return (p - center).sqrMagnitude >= (current - center).sqrMagnitude;
        }

        /// <summary>Closest free cell center, searched in growing rings.</summary>
        public Vector2 NearestFree(Vector2 pos, PassMask mask, int maxRing = 8)
        {
            Vector2Int c = CellOf(pos);
            if (mask.Allows(At(c))) return pos;
            for (int r = 1; r <= maxRing; r++)
            {
                float best = float.MaxValue;
                Vector2 found = pos;
                for (int y = -r; y <= r; y++)
                    for (int x = -r; x <= r; x++)
                    {
                        if (Mathf.Max(Mathf.Abs(x), Mathf.Abs(y)) != r) continue;
                        Vector2Int n = new Vector2Int(c.x + x, c.y + y);
                        if (!Inside(n) || !mask.Allows(At(n))) continue;
                        float d = (Center(n) - pos).sqrMagnitude;
                        if (d < best) { best = d; found = Center(n); }
                    }
                if (best < float.MaxValue) return found;
            }
            return pos;
        }
    }

    /// <summary>Set of cell types a unit can stand on.</summary>
    public readonly struct PassMask
    {
        readonly int bits;

        PassMask(int bits) { this.bits = bits; }

        public static PassMask Of(params CellType[] types)
        {
            int b = 0;
            foreach (CellType t in types) b |= 1 << (int)t;
            return new PassMask(b);
        }

        public bool Allows(CellType t) => (bits & (1 << (int)t)) != 0;

        public static readonly PassMask Hero = Of(CellType.Floor, CellType.Rubble);
        public static readonly PassMask Zombie = Of(CellType.Floor, CellType.Outside);
        public static readonly PassMask Climber = Of(CellType.Floor, CellType.Outside, CellType.Shelf, CellType.Counter, CellType.Rubble);
        public static readonly PassMask Free = Of(CellType.Floor);
    }
}
