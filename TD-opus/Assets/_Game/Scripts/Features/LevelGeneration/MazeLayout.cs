using System.Collections.Generic;
using TD.Shared;
using UnityEngine;

namespace TD.Features
{
    /// <summary>
    /// The plan of the aisles: a grid of small rooms and the walls between them. Every room is reachable, no room is a dead end,
    /// a few extra doors make loops, and walking along the outer walls is mostly closed.
    /// </summary>
    public sealed class MazeLayout
    {
        public struct Run
        {
            public Vector2Int from;
            public bool horizontal;
            public int length;
        }

        /// <summary>Aisles of one axis with the shelf lines between them.</summary>
        sealed class Lanes
        {
            public readonly List<int> start = new List<int>(), size = new List<int>(), wall = new List<int>();
            public int Count => start.Count;
            public int WallAt(int i) => start[i] + size[i];
        }

        const float NewestFirst = 0.7f, DoubleLine = 0.35f;
        static readonly int[] Widths = { 1, 1, 2, 2, 2, 2 };
        static readonly Vector2Int[] Dirs = { Vector2Int.right, Vector2Int.up, Vector2Int.left, Vector2Int.down };

        readonly Rng rng;
        readonly RectInt area;
        readonly Lanes cols, rows;
        /// <summary>Open doors to the right and to the upper room.</summary>
        readonly bool[,] right, up;

        public MazeLayout(RectInt area, float extraDoors, Rng rng)
        {
            this.rng = rng;
            this.area = area;
            cols = Cut(area.width);
            rows = Cut(area.height);
            right = new bool[cols.Count, rows.Count];
            up = new bool[cols.Count, rows.Count];
            Grow();
            OpenDeadEnds();
            OpenMore(extraDoors);
        }

        Lanes Cut(int length)
        {
            var l = new Lanes();
            int pos = 0;
            while (true)
            {
                int rest = length - pos;
                l.start.Add(pos);
                if (rest <= 3) { l.size.Add(rest); return l; }
                int wall = rest > 6 && rng.Chance(DoubleLine) ? 2 : 1;
                int size = Mathf.Min(rng.Pick(Widths), rest - wall - 1);
                l.size.Add(size);
                l.wall.Add(wall);
                pos += size + wall;
            }
        }

        bool Inside(Vector2Int c) => c.x >= 0 && c.y >= 0 && c.x < cols.Count && c.y < rows.Count;

        bool IsOpen(Vector2Int c, Vector2Int d) =>
            d.x > 0 ? right[c.x, c.y] : d.y > 0 ? up[c.x, c.y] : d.x < 0 ? c.x > 0 && right[c.x - 1, c.y] : c.y > 0 && up[c.x, c.y - 1];

        void Open(Vector2Int c, Vector2Int d)
        {
            if (d.x > 0) right[c.x, c.y] = true;
            else if (d.y > 0) up[c.x, c.y] = true;
            else if (d.x < 0) right[c.x - 1, c.y] = true;
            else up[c.x, c.y - 1] = true;
        }

        /// <summary>This door makes the way around the store along its walls.</summary>
        bool AlongBorder(Vector2Int c, Vector2Int d) => d.x != 0 ? c.y == 0 || c.y == rows.Count - 1 : c.x == 0 || c.x == cols.Count - 1;

        int Doors(Vector2Int c)
        {
            int n = 0;
            foreach (Vector2Int d in Dirs) if (IsOpen(c, d)) n++;
            return n;
        }

        // A growing tree: mostly from the newest room, so aisles wind, sometimes from an old one, so they fork.
        // It comes to the outer rooms only from inside. The corners have no inner neighbour and join last.
        void Grow()
        {
            var seen = new bool[cols.Count, rows.Count];
            var active = new List<Vector2Int> { new Vector2Int(cols.Count / 2, rows.Count / 2) };
            seen[active[0].x, active[0].y] = true;
            while (active.Count > 0)
            {
                int i = rng.Chance(NewestFirst) ? active.Count - 1 : rng.Range(0, active.Count);
                Vector2Int c = active[i];
                if (!Choose(c, false, n => !seen[n.x, n.y], out Vector2Int d)) { active.RemoveAt(i); continue; }
                Open(c, d);
                Vector2Int next = c + d;
                seen[next.x, next.y] = true;
                active.Add(next);
            }
            for (int y = 0; y < rows.Count; y++)
                for (int x = 0; x < cols.Count; x++)
                    if (!seen[x, y] && Choose(new Vector2Int(x, y), true, n => seen[n.x, n.y], out Vector2Int d)) Open(new Vector2Int(x, y), d);
        }

        /// <summary>A random closed door to a room that fits.</summary>
        bool Choose(Vector2Int c, bool alongBorder, System.Predicate<Vector2Int> fits, out Vector2Int dir)
        {
            int found = 0;
            dir = default;
            foreach (Vector2Int d in Dirs)
            {
                if (!Inside(c + d) || IsOpen(c, d) || !alongBorder && AlongBorder(c, d) || !fits(c + d)) continue;
                if (rng.Range(0, ++found) == 0) dir = d;
            }
            return found > 0;
        }

        void OpenDeadEnds()
        {
            for (int y = 0; y < rows.Count; y++)
                for (int x = 0; x < cols.Count; x++)
                {
                    var c = new Vector2Int(x, y);
                    if (Doors(c) < 2 && (Choose(c, true, n => Doors(n) < 2, out Vector2Int d) || Choose(c, false, n => true, out d) || Choose(c, true, n => true, out d))) Open(c, d);
                }
        }

        void OpenMore(float share)
        {
            for (int y = 0; y < rows.Count; y++)
                for (int x = 0; x < cols.Count; x++)
                    foreach (Vector2Int d in new[] { Vector2Int.right, Vector2Int.up })
                    {
                        var c = new Vector2Int(x, y);
                        if (Inside(c + d) && !IsOpen(c, d) && !AlongBorder(c, d) && rng.Chance(share)) Open(c, d);
                    }
        }

        // ---- From the plan to shelf lines

        /// <summary>Straight lines of closed cells. A line stops where the skipped place begins.</summary>
        public List<Run> Lines(RectInt skip)
        {
            var result = new List<Run>();
            for (int j = 0; j < rows.Count - 1; j++)
                for (int k = 0; k < rows.wall[j]; k++)
                    Collect(result, skip, true, rows.WallAt(j) + k, area.width, x => ClosedAcross(x, j));
            for (int i = 0; i < cols.Count - 1; i++)
                for (int k = 0; k < cols.wall[i]; k++)
                    Collect(result, skip, false, cols.WallAt(i) + k, area.height, y => ClosedAlong(i, y));
            return result;
        }

        void Collect(List<Run> result, RectInt skip, bool horizontal, int line, int length, System.Predicate<int> closed)
        {
            int from = -1;
            for (int i = 0; i <= length; i++)
            {
                Vector2Int c = area.position + (horizontal ? new Vector2Int(i, line) : new Vector2Int(line, i));
                bool solid = i < length && closed(i) && !skip.Contains(c);
                if (solid && from < 0) from = i;
                if (solid || from < 0) continue;
                result.Add(new Run { from = c - (horizontal ? Vector2Int.right : Vector2Int.up) * (i - from), horizontal = horizontal, length = i - from });
                from = -1;
            }
        }

        static bool Locate(Lanes l, int at, out int lane)
        {
            for (lane = l.Count - 1; l.start[lane] > at; ) lane--;
            return at < l.start[lane] + l.size[lane];
        }

        bool ClosedAcross(int x, int j)
        {
            bool aisle = Locate(cols, x, out int i);
            return aisle ? !up[i, j] : CornerAcross(i, j);
        }

        bool ClosedAlong(int i, int y)
        {
            bool aisle = Locate(rows, y, out int j);
            return aisle ? !right[i, j] : !CornerAcross(i, j) && (!right[i, j] || !right[i, j + 1]);
        }

        /// <summary>The corner between four rooms belongs to the line across when that line comes to it.</summary>
        bool CornerAcross(int i, int j) => !up[i, j] || !up[i + 1, j];
    }
}
