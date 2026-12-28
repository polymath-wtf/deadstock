using System.Collections.Generic;
using TD.Entities;
using TD.Shared;
using UnityEngine;

namespace TD.Features
{
    /// <summary>
    /// Builds a store from a seed: a dense maze of shelves around a generator, 8 entrances, stashes.
    /// Only grey blocks and rules here. Styles replace blocks later and never touch this code.
    /// </summary>
    public sealed class StoreGenerator
    {
        /// <summary>A part of the store with its own furniture. It covers the shelves closest to its center.</summary>
        struct Department
        {
            public Vector2 center;
            public ShelfKind main;
            public float mainShare;
        }

        readonly LevelGenDef def;
        readonly GameDatabase db;
        readonly Rng rng;
        readonly StoreMap map = new StoreMap();
        StoreGrid grid;
        RectInt keepClear;

        StoreGenerator(GameDatabase db, int seed)
        {
            this.db = db;
            def = db.level;
            rng = new Rng(seed);
            map.seed = seed;
        }

        public static StoreMap Generate(GameDatabase db, int seed)
        {
            // A cramped layout may not have three suitable shelf ends around the generator.
            // Retry deterministically instead of obstructing a passage or dropping a support.
            for (int attempt = 0; attempt < 32; attempt++)
            {
                var generator = new StoreGenerator(db, unchecked(seed + attempt * 1000003));
                generator.map.seed = seed;
                var result = generator.Run();
                if (result != null) return result;
            }
            throw new System.InvalidOperationException($"Cannot fit pillar layout for seed {seed}");
        }

        StoreMap Run()
        {
            BuildShell();
            PlaceGenerator();
            FillWithShelves();
            PlaceEntrances();
            CollapseSome();
            OpenPockets();
            DropRemovedShelves();
            PlaceStashes();
            return PlacePillars() ? map : null;
        }

        // Replace only solid shelf ends. No aisle, stash or entrance loses a walkable cell.
        bool PlacePillars()
        {
            var dirs = new[] { Vector2Int.left, Vector2Int.right, Vector2Int.up, Vector2Int.down };
            bool Accessible(Vector2Int c) => System.Array.Exists(dirs, d => grid.At(c + d) == CellType.Floor);
            float Radius(Vector2Int c) => Vector2.Distance(StoreGrid.Center(c), map.generatorPos);
            // Single-cell walls from the maze compete for the same slots as shelf ends.
            var ends = new List<Vector2Int>(map.pillars);
            foreach (var shelf in map.shelves)
            {
                if (!shelf.CanTopple || shelf.cells.Count < 3) continue;
                ends.Add(shelf.cells[0]);
                ends.Add(shelf.cells[shelf.cells.Count - 1]);
            }
            new Rng(map.seed ^ 0x4512).Shuffle(ends);
            var near = new List<Vector2Int>();
            var far = new List<Vector2Int>();
            var r = map.interior;
            int inset = def.pillarInset;
            foreach (var c in ends)
            {
                if (c.x < r.xMin + inset || c.x >= r.xMax - inset ||
                    c.y < r.yMin + inset || c.y >= r.yMax - inset || !Accessible(c)) continue;
                float distance = Radius(c);
                if (distance >= def.nearMin && distance <= def.nearRadius) near.Add(c);
                else if (distance >= def.farDistance) far.Add(c);
            }

            var chosen = new List<Vector2Int>();
            bool Fits(Vector2Int c) => !chosen.Exists(p => Vector2Int.Distance(p,c) < def.pillarSpacing);
            bool Surround(int start, Vector2 sum)
            {
                // Three unit directions in one semicircle always have a sum of length >= 1.
                if (chosen.Count == def.nearPillars) return chosen.Count != 3 || sum.sqrMagnitude < 0.64f;
                for (int i = start; i < near.Count; i++)
                {
                    var c = near[i];
                    if (!Fits(c)) continue;
                    chosen.Add(c);
                    if (Surround(i + 1, sum + (StoreGrid.Center(c) - map.generatorPos).normalized)) return true;
                    chosen.RemoveAt(chosen.Count - 1);
                }
                return false;
            }
            if (!Surround(0, Vector2.zero)) return false;
            int total = def.nearPillars + def.farPillars;
            foreach (var c in far)
            {
                if (chosen.Count == total) break;
                if (Fits(c)) chosen.Add(c);
            }
            if (chosen.Count != total) return false;

            foreach (var c in map.pillars)
                if (!chosen.Contains(c)) grid.Set(c, CellType.Floor);
            map.pillars.Clear();
            foreach (var c in chosen)
            {
                if (grid.At(c) == CellType.Shelf) map.shelves[grid.OccupantAt(c)].cells.Remove(c);
                grid.Set(c, CellType.Wall);
                map.pillars.Add(c);
            }
            return true;
        }

        void BuildShell()
        {
            int m = def.margin;
            grid = map.grid = new StoreGrid(def.width + m * 2, def.height + m * 2);
            map.interior = new RectInt(m, m, def.width, def.height);
            for (int y = m - 1; y <= m + def.height; y++)
                for (int x = m - 1; x <= m + def.width; x++)
                {
                    var c = new Vector2Int(x, y);
                    grid.Set(c, map.interior.Contains(c) ? CellType.Floor : CellType.Wall);
                }
        }

        void PlaceGenerator()
        {
            int gx = map.interior.x + Mathf.RoundToInt(def.width * rng.Range(0.4f, 0.56f));
            int gy = map.interior.y + Mathf.RoundToInt(def.height * rng.Range(0.4f, 0.56f));
            for (int y = 0; y < 2; y++)
                for (int x = 0; x < 2; x++)
                {
                    var c = new Vector2Int(gx + x, gy + y);
                    grid.Set(c, CellType.Generator);
                    map.generatorCells.Add(c);
                }
            map.generatorPos = new Vector2(gx + 1, gy + 1);
            map.heroSpawn = map.generatorPos + new Vector2(0, -2);
            keepClear = new RectInt(gx - 2, gy - 2, 6, 6);
        }

        void FillWithShelves()
        {
            Department[] departments =
            {
                NewDepartment(ShelfKind.Shelf, 0.95f), NewDepartment(ShelfKind.Shelf, 0.95f),
                NewDepartment(ShelfKind.Fridge, 0.85f), NewDepartment(ShelfKind.Counter, 0.5f), NewDepartment(ShelfKind.Crate, 0.5f)
            };
            foreach (MazeLayout.Run run in new MazeLayout(map.interior, def.extraDoors, rng).Lines(keepClear))
            {
                Vector2Int step = run.horizontal ? Vector2Int.right : Vector2Int.up;
                if (run.length == 1)
                {
                    grid.Set(run.from, CellType.Wall);
                    map.pillars.Add(run.from);
                    continue;
                }
                for (int done = 0; done < run.length;)
                {
                    // Never leave one cell for the last shelf.
                    int rest = run.length - done, len = rest <= 4 ? rest : rest == 5 ? 3 : rng.Range(3, 5);
                    Vector2Int from = run.from + step * done;
                    ShelfKind kind = KindAt(departments, from);
                    // Crates are always two cells long, a counter is never longer than three.
                    if (kind == ShelfKind.Crate && len == 4) len = 2;
                    else if (kind == ShelfKind.Crate && len == 3 || kind == ShelfKind.Counter && len == 4) kind = ShelfKind.Shelf;
                    AddShelf(from.x, from.y, len, run.horizontal, kind);
                    done += len;
                }
            }
        }

        Department NewDepartment(ShelfKind main, float share) => new Department
        {
            center = new Vector2(rng.Range((float)map.interior.x, map.interior.xMax), rng.Range((float)map.interior.y, map.interior.yMax)),
            main = main, mainShare = share
        };

        ShelfKind KindAt(Department[] departments, Vector2 p)
        {
            Department best = departments[0];
            foreach (Department d in departments)
                if ((d.center - p).sqrMagnitude < (best.center - p).sqrMagnitude) best = d;
            return rng.Chance(best.mainShare) ? best.main : ShelfKind.Shelf;
        }

        void AddShelf(int x, int y, int len, bool horizontal, ShelfKind kind)
        {
            var shelf = new ShelfState { id = map.shelves.Count, kind = kind, horizontal = horizontal, hp = def.shelfHp, maxHp = def.shelfHp };
            for (int i = 0; i < len; i++)
            {
                var c = new Vector2Int(x + (horizontal ? i : 0), y + (horizontal ? 0 : i));
                if (grid.At(c) != CellType.Floor || keepClear.Contains(c)) break;
                shelf.cells.Add(c);
            }
            if (shelf.cells.Count < 2) return;
            CellType type = kind == ShelfKind.Counter ? CellType.Counter : CellType.Shelf;
            foreach (Vector2Int c in shelf.cells) grid.Set(c, type, shelf.id);
            map.shelves.Add(shelf);
        }

        void PlaceEntrances()
        {
            // Six openings around the walls. The first two are on opposite sides of the store.
            var kinds = new List<EntranceKind> { EntranceKind.Window, EntranceKind.StorageGate, EntranceKind.Window, EntranceKind.Breach };
            rng.Shuffle(kinds);
            kinds.Insert(0, EntranceKind.Door);
            kinds.Insert(1, EntranceKind.Door);
            float start = rng.Value;
            int[] slots = { 0, 3, 1, 4, 2, 5 };
            if (rng.Chance(0.5f)) slots = new[] { 0, 3, 5, 2, 4, 1 };
            for (int i = 0; i < 6; i++) AddWallEntrance(kinds[i], (start + slots[i] / 6f + rng.Range(-0.03f, 0.03f)) % 1f);
            // Late surprises that skip the walls.
            AddInnerEntrance(EntranceKind.Vent, 9);
            AddInnerEntrance(EntranceKind.RoofHole, 7);
            for (int i = 0; i < map.entrances.Count; i++) map.entrances[i].id = i;
        }

        void AddWallEntrance(EntranceKind kind, float t)
        {
            RectInt r = map.interior;
            int w = r.width - 6, h = r.height - 6;
            float along = Mathf.Repeat(t, 1) * 2 * (w + h);
            Vector2Int a, step, outward;
            if (along < w) { a = new Vector2Int(r.x + 3 + (int)along, r.y - 1); step = Vector2Int.right; outward = Vector2Int.down; }
            else if (along < w + h) { a = new Vector2Int(r.xMax, r.y + 3 + (int)(along - w)); step = Vector2Int.up; outward = Vector2Int.right; }
            else if (along < 2 * w + h) { a = new Vector2Int(r.xMax - 4 - (int)(along - w - h), r.yMax); step = Vector2Int.right; outward = Vector2Int.up; }
            else { a = new Vector2Int(r.x - 1, r.yMax - 4 - (int)(along - 2 * w - h)); step = Vector2Int.up; outward = Vector2Int.left; }

            a = FacingAnAisle(a, step, outward);
            float boards = kind == EntranceKind.StorageGate ? def.gateBoards : kind == EntranceKind.Window ? def.windowBoards : kind == EntranceKind.Breach ? 0 : def.doorBoards;
            var e = new EntranceState { kind = kind, outward = outward, boards = boards, maxBoards = Mathf.Max(boards, def.windowBoards) };
            e.cells.Add(a);
            e.cells.Add(a + step);
            e.pos = (StoreGrid.Center(a) + StoreGrid.Center(a + step)) * 0.5f;
            e.spawnPos = e.pos + (Vector2)outward * 1.6f;
            // A shelf must not close the opening from the inside.
            foreach (Vector2Int c in e.cells)
                ClearCell(c - outward);
            map.entrances.Add(e);
        }

        /// <summary>Moves an opening a little, so it leads into an aisle and not into a shelf.</summary>
        Vector2Int FacingAnAisle(Vector2Int a, Vector2Int step, Vector2Int outward)
        {
            for (int i = 0; i < 7; i++)
            {
                Vector2Int at = a + step * (i % 2 == 0 ? i / 2 : -(i + 1) / 2);
                if (grid.At(at - outward) == CellType.Floor && grid.At(at + step - outward) == CellType.Floor) return at;
            }
            return a;
        }

        void AddInnerEntrance(EntranceKind kind, float minDistance)
        {
            Vector2 best = StoreGrid.Center(new Vector2Int(map.interior.x, map.interior.y));
            for (int i = 0; i < 80; i++)
            {
                var c = new Vector2Int(rng.Range(map.interior.x + 1, map.interior.xMax - 1), rng.Range(map.interior.y + 1, map.interior.yMax - 1));
                if (grid.At(c) != CellType.Floor) continue;
                best = StoreGrid.Center(c);
                if (Vector2.Distance(best, map.generatorPos) >= minDistance) break;
            }
            map.entrances.Add(new EntranceState { kind = kind, pos = best, spawnPos = best });
        }

        void ClearCell(Vector2Int c)
        {
            CellType t = grid.At(c);
            if (t == CellType.Shelf || t == CellType.Counter) RemoveShelf(grid.OccupantAt(c));
            else if (t == CellType.Wall && map.pillars.Remove(c)) grid.Set(c, CellType.Floor);
        }

        void RemoveShelf(int id)
        {
            ShelfState s = map.shelves[id];
            foreach (Vector2Int c in s.cells) grid.Set(c, CellType.Floor);
            s.cells.Clear();
            s.destroyed = true;
        }

        // The store was looted before us: some shelves already lie on the floor.
        void CollapseSome()
        {
            for (int i = 0, left = def.collapsedShelves; i < 40 && left > 0 && map.shelves.Count > 0; i++)
            {
                ShelfState s = map.shelves[rng.Range(0, map.shelves.Count)];
                if (!s.CanTopple) continue;
                Vector2Int dir = s.horizontal ? Vector2Int.up : Vector2Int.right;
                if (rng.Chance(0.5f)) dir = -dir;
                var pile = new List<Vector2Int>();
                foreach (Vector2Int c in s.cells)
                    for (int d = 1; d <= 2 && grid.At(c + dir * d) == CellType.Floor; d++) pile.Add(c + dir * d);
                if (pile.Count < s.cells.Count) continue;
                foreach (Vector2Int c in s.cells) grid.Set(c, CellType.Floor);
                foreach (Vector2Int c in pile) grid.Set(c, CellType.Rubble, s.id);
                s.cells = pile;
                s.toppled = true;
                s.fallDir = dir;
                left--;
            }
        }

        // Every free cell must be reachable without breaking anything, or a stash could be locked away.
        void OpenPockets()
        {
            var goals = new List<Vector2Int> { StoreGrid.CellOf(map.heroSpawn) };
            var field = new FlowField(grid);
            for (int guard = 0; guard < 60; guard++)
            {
                field.Build(PathProfile.Hero, goals);
                int blocker = -1;
                for (int y = map.interior.y; y < map.interior.yMax && blocker < 0; y++)
                    for (int x = map.interior.x; x < map.interior.xMax && blocker < 0; x++)
                    {
                        var c = new Vector2Int(x, y);
                        if (grid.At(c) != CellType.Floor || !float.IsInfinity(field.Distance(c))) continue;
                        blocker = BlockerNear(c);
                        if (blocker < 0) grid.Set(c, CellType.Wall);
                    }
                if (blocker < 0) return;
                RemoveShelf(blocker);
            }
        }

        // The finished map holds only real shelves, so nobody has to check for empty ones.
        void DropRemovedShelves()
        {
            map.shelves.RemoveAll(s => s.destroyed);
            for (int i = 0; i < map.shelves.Count; i++)
            {
                ShelfState s = map.shelves[i];
                s.id = i;
                foreach (Vector2Int c in s.cells) grid.Set(c, grid.At(c), i);
            }
        }

        int BlockerNear(Vector2Int c)
        {
            foreach (Vector2Int d in new[] { Vector2Int.right, Vector2Int.left, Vector2Int.up, Vector2Int.down })
            {
                CellType t = grid.At(c + d);
                if (t == CellType.Shelf || t == CellType.Counter) return grid.OccupantAt(c + d);
            }
            return -1;
        }

        void PlaceStashes()
        {
            var spots = new List<Vector2Int>();
            for (int y = map.interior.y; y < map.interior.yMax; y++)
                for (int x = map.interior.x; x < map.interior.xMax; x++)
                {
                    var c = new Vector2Int(x, y);
                    if (grid.At(c) == CellType.Floor && TouchesFurniture(c) &&
                        Vector2.Distance(StoreGrid.Center(c), map.generatorPos) >= def.stashMinDistance) spots.Add(c);
                }
            rng.Shuffle(spots);
            float spacing = 5;
            while (map.stashes.Count < def.stashCount && spacing > 1)
            {
                foreach (Vector2Int c in spots)
                {
                    if (map.stashes.Count >= def.stashCount) break;
                    Vector2 p = StoreGrid.Center(c);
                    if (map.stashes.Exists(s => Vector2.Distance(s.pos, p) < spacing)) continue;
                    map.stashes.Add(new StashState { id = map.stashes.Count, pos = p, def = rng.Pick(def.stashes) });
                }
                spacing -= 1;
            }

            var walk = new FlowField(grid);
            walk.Build(PathProfile.Hero, StoreGrid.CellOf(map.heroSpawn));
            float far = 1;
            foreach (StashState s in map.stashes) far = Mathf.Max(far, walk.Distance(s.pos));
            foreach (StashState s in map.stashes)
            {
                s.remoteness = Mathf.Clamp01(walk.Distance(s.pos) / far);
                Refill(s, rng);
            }
        }

        public static void Refill(StashState s, Rng rng) =>
            s.parts = Mathf.RoundToInt(rng.Range(s.def.minParts, s.def.maxParts + 1) * (0.8f + 0.6f * s.remoteness));

        bool TouchesFurniture(Vector2Int c)
        {
            foreach (Vector2Int d in new[] { Vector2Int.right, Vector2Int.left, Vector2Int.up, Vector2Int.down })
            {
                CellType t = grid.At(c + d);
                if (t == CellType.Shelf || t == CellType.Counter || t == CellType.Wall) return true;
            }
            return false;
        }
    }
}
