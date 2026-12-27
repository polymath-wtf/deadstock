using System;
using System.Collections.Generic;
using TD.Entities;
using UnityEngine;

namespace TD.Features
{
    /// <summary>Price of entering each cell type. Negative means the unit never goes there.</summary>
    public sealed class PathProfile
    {
        readonly float[] cost;
        PathProfile(params float[] cost) { this.cost = cost; }
        public float this[CellType t] => cost[(int)t];

        //                                                        Out Wall Floor Shelf Count Rubble Tower Boards Gen
        public static readonly PathProfile Zombie = new PathProfile(1, -1, 1, -1, -1, 7, 9, 5, 12);
        public static readonly PathProfile Climber = new PathProfile(1, -1, 1, 2.2f, 1.8f, 2, 9, 5, 12);
        public static readonly PathProfile Hero = new PathProfile(-1, -1, 1, -1, -1, 2.4f, -1, -1, -1);
    }

    /// <summary>Distance from every cell to the goal. A whole pack shares one field.</summary>
    public sealed class FlowField
    {
        static readonly Vector2Int[] Dirs =
        {
            new Vector2Int(1, 0), new Vector2Int(-1, 0), new Vector2Int(0, 1), new Vector2Int(0, -1),
            new Vector2Int(1, 1), new Vector2Int(1, -1), new Vector2Int(-1, 1), new Vector2Int(-1, -1)
        };

        readonly StoreGrid grid;
        readonly float[] dist;
        readonly List<(float d, int i)> heap = new List<(float, int)>(512);
        PathProfile profile;

        public FlowField(StoreGrid grid)
        {
            this.grid = grid;
            dist = new float[grid.width * grid.height];
        }

        public void Build(PathProfile profile, Vector2Int goal) => Build(profile, new[] { goal });

        public void Build(PathProfile profile, IReadOnlyList<Vector2Int> goals)
        {
            this.profile = profile;
            Array.Fill(dist, float.PositiveInfinity);
            heap.Clear();
            foreach (Vector2Int g in goals)
            {
                if (!grid.Inside(g)) continue;
                dist[grid.Index(g)] = 0;
                Push(0, grid.Index(g));
            }
            while (heap.Count > 0)
            {
                (float d, int i) = Pop();
                if (d > dist[i]) continue;
                var c = new Vector2Int(i % grid.width, i / grid.width);
                float enter = d == 0 ? 1 : Mathf.Max(1, profile[grid.cells[i]]);
                for (int k = 0; k < Dirs.Length; k++)
                {
                    Vector2Int n = c + Dirs[k];
                    if (!grid.Inside(n)) continue;
                    int ni = grid.Index(n);
                    if (profile[grid.cells[ni]] < 0) continue;
                    if (k >= 4 && !DiagonalFree(c, Dirs[k])) continue;
                    float nd = d + enter * (k >= 4 ? 1.414f : 1f);
                    if (nd >= dist[ni]) continue;
                    dist[ni] = nd;
                    Push(nd, ni);
                }
            }
        }

        bool DiagonalFree(Vector2Int c, Vector2Int d) =>
            Walkable(grid.At(c.x + d.x, c.y)) && Walkable(grid.At(c.x, c.y + d.y)) &&
            Walkable(grid.At(c)) && Walkable(grid.At(c + d));

        static bool Walkable(CellType t) => t == CellType.Floor || t == CellType.Outside;

        public float Distance(Vector2Int c) => grid.Inside(c) ? dist[grid.Index(c)] : float.PositiveInfinity;
        public float Distance(Vector2 p) => Distance(StoreGrid.CellOf(p));

        /// <summary>Next cell on the way to the goal. Returns false at the goal or when there is no way.</summary>
        public bool Next(Vector2Int c, out Vector2Int next)
        {
            next = c;
            float here = Distance(c), best = float.PositiveInfinity;
            if (here == 0) return false;
            for (int k = 0; k < Dirs.Length; k++)
            {
                Vector2Int n = c + Dirs[k];
                float d = Distance(n);
                if (float.IsInfinity(d)) continue;
                if (k >= 4 && !DiagonalFree(c, Dirs[k])) continue;
                d += (d == 0 ? 1 : Mathf.Max(1, profile[grid.At(n)])) * (k >= 4 ? 1.414f : 1f);
                if (d < best) { best = d; next = n; }
            }
            return next != c;
        }

        void Push(float d, int i)
        {
            heap.Add((d, i));
            int c = heap.Count - 1;
            while (c > 0)
            {
                int p = (c - 1) / 2;
                if (heap[p].d <= heap[c].d) break;
                (heap[p], heap[c]) = (heap[c], heap[p]);
                c = p;
            }
        }

        (float, int) Pop()
        {
            var top = heap[0];
            int last = heap.Count - 1;
            heap[0] = heap[last];
            heap.RemoveAt(last);
            int p = 0;
            while (true)
            {
                int l = p * 2 + 1, r = l + 1, m = p;
                if (l < last && heap[l].d < heap[m].d) m = l;
                if (r < last && heap[r].d < heap[m].d) m = r;
                if (m == p) break;
                (heap[p], heap[m]) = (heap[m], heap[p]);
                p = m;
            }
            return top;
        }
    }
}
