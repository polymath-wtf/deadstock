using System.Collections.Generic;
using TD.Entities;
using TD.Features;
using UnityEngine;

namespace TD.Presentation
{
    /// <summary>The store and everything that lies in it: walls, shelves, entrances, stashes, clutches, generator, core.</summary>
    public sealed class StoreView
    {
        public const float ShelfHeight = 1.5f;
        public const float WallHeight = 1.7f;
        public const float PillarHeight = WallHeight + 0.55f;

        sealed class EntranceView { public Transform root, shutter; public readonly List<Transform> planks = new List<Transform>(); }

        readonly MatchSim m;
        readonly BlockFactory f;
        readonly EffectsView fx;
        readonly LevelThemeDef theme;
        readonly Transform root;
        readonly Transform[] shelves;
        readonly List<EntranceView> entrances = new List<EntranceView>();
        readonly List<Transform> stashes = new List<Transform>();
        readonly Dictionary<int, Transform> clutches = new Dictionary<int, Transform>();
        readonly List<int> stale = new List<int>();
        readonly ModelLibrary lib;
        readonly Merger still = new Merger();
        readonly System.Random rnd;
        Transform core, generatorLamp;
        int signs;
        Light generatorLight, coreLight;

        public StoreView(MatchSim match, BlockFactory factory, EffectsView effects, Transform parent)
        {
            m = match;
            f = factory;
            fx = effects;
            theme = factory.theme;
            lib = factory.library;
            rnd = new System.Random(m.map.seed);
            root = BlockFactory.Group(parent, "Store");
            shelves = new Transform[m.map.shelves.Count];
            BuildFloor();
            BuildWalls();
            BuildCity();
            still.Build(root);
            foreach (ShelfState s in m.map.shelves) shelves[s.id] = s.toppled ? Pile(s) : Standing(s);
            foreach (EntranceState e in m.map.entrances) entrances.Add(BuildEntrance(e));
            foreach (StashState s in m.map.stashes) stashes.Add(BuildStash(s));
            BuildGenerator();
        }

        // ---- Building the store

        public static BlockKind BlockOf(EntranceKind kind)
        {
            switch (kind)
            {
                case EntranceKind.Door: return BlockKind.Door;
                case EntranceKind.Window: return BlockKind.Window;
                case EntranceKind.StorageGate: return BlockKind.StorageGate;
                case EntranceKind.Breach: return BlockKind.Breach;
                case EntranceKind.Vent: return BlockKind.Vent;
                default: return BlockKind.RoofHole;
            }
        }

        static int Hash(int x, int y) => (x * 73856093 ^ y * 19349663) >> 3 & 0xFFFF;

        void Still(BlockKind kind, int length, Vector3 pos, float yaw, int pick) => still.Add(theme.PropOf(kind, length, pick), pos, yaw);

        void BuildFloor()
        {
            RectInt r = m.map.interior;
            for (int x = r.xMin; x < r.xMax; x += 2)
                for (int y = r.yMin; y < r.yMax; y += 2) Still(BlockKind.Floor, 0, new Vector3(x + 1, 0, y + 1), 0, Hash(x, y));
            const int around = 24;
            for (int x = -around; x < m.Grid.width + around; x += 4)
                for (int y = -around; y < m.Grid.height + around; y += 4)
                    if (x < r.xMin || y < r.yMin || x + 4 > r.xMax || y + 4 > r.yMax) Still(BlockKind.Ground, 0, new Vector3(x + 2, -0.04f, y + 2), 0, Hash(x + 99, y + 99));

            // Rugs, puddles and trash where nothing stands.
            int count = r.width * r.height / 20;
            var taken = new List<Vector2>();
            for (int i = 0; i < count * 6 && taken.Count < count; i++)
            {
                int x = rnd.Next(r.xMin, r.xMax - 1), y = rnd.Next(r.yMin, r.yMax - 1);
                var p = new Vector2(x + 1, y + 1);
                if (!Empty(x, y) || !Empty(x + 1, y) || !Empty(x, y + 1) || !Empty(x + 1, y + 1) || taken.Exists(o => (o - p).sqrMagnitude < 7)) continue;
                taken.Add(p);
                // Trash is everywhere, a rug is rare. The order of the kinds is the same in every theme.
                int luck = rnd.Next(100);
                Still(BlockKind.Decal, 0, BlockFactory.At(p, 0.004f), rnd.Next(4) * 90, luck < 50 ? 0 : luck < 68 ? 1 : luck < 78 ? 2 : 3);
            }
        }

        bool Empty(int x, int y) => m.Grid.At(x, y) == CellType.Floor;

        void BuildWalls()
        {
            RectInt r = m.map.interior;
            var holes = new HashSet<Vector2Int>();
            foreach (EntranceState e in m.map.entrances) if (!e.InsideStore) holes.UnionWith(e.cells);
            Side(new Vector2Int(r.xMin, r.yMax), Vector2Int.right, r.width, 0, holes);
            Side(new Vector2Int(r.xMin, r.yMin - 1), Vector2Int.right, r.width, 180, holes);
            Side(new Vector2Int(r.xMax, r.yMin), Vector2Int.up, r.height, 90, holes);
            Side(new Vector2Int(r.xMin - 1, r.yMin), Vector2Int.up, r.height, 270, holes);
            foreach (Vector2Int c in new[] { new Vector2Int(r.xMin - 1, r.yMin - 1), new Vector2Int(r.xMax, r.yMin - 1), new Vector2Int(r.xMin - 1, r.yMax), new Vector2Int(r.xMax, r.yMax) })
                Still(BlockKind.Corner, 0, BlockFactory.At(StoreGrid.Center(c)), 0, 0);
            foreach (Vector2Int c in m.map.pillars)
            {
                Vector2 p = StoreGrid.Center(c);
                // Keep the tree canopy at the same height as the other supports.
                still.Add(theme.PropOf(BlockKind.Pillar, 0, Hash(c.x, c.y)), BlockFactory.At(p), rnd.Next(4) * 90, theme.id == "eco" ? 0.92f : 1);
            }
        }

        /// <summary>One outer wall: modules of 2 m between the entrances, signs above the north one, the name of the store on the south one.</summary>
        void Side(Vector2Int start, Vector2Int step, int count, float yaw, HashSet<Vector2Int> holes)
        {
            int longest = 0;
            Vector2 middle = Vector2.zero;
            for (int i = 0; i < count; i++)
            {
                int n = 0;
                while (i + n < count && !holes.Contains(start + step * (i + n))) n++;
                Vector2 first = StoreGrid.Center(start + step * i);
                for (int k = 0; k < n;)
                {
                    int len = n - k >= 2 ? 2 : 1;
                    Still(BlockKind.Wall, len, BlockFactory.At(first + (Vector2)step * (k + (len - 1) * 0.5f)), yaw, rnd.Next(1000));
                    k += len;
                }
                if (yaw == 0)
                    for (float k = 2; k + 1.5f < n; k += 7) Still(BlockKind.Sign, 0, BlockFactory.At(first + Vector2.right * k + Vector2.down * 0.42f, 2.07f), 0, signs++);
                if (n > longest) { longest = n; middle = first + (Vector2)step * ((n - 1) * 0.5f); }
                i += n;
            }
            if (yaw == 180 && longest >= 6) Still(BlockKind.Facade, 0, BlockFactory.At(middle + Vector2.down * 0.48f, 1.2f), 0, 0);
        }

        /// <summary>The city around: houses on three sides, street things everywhere except the ways to the entrances.</summary>
        void BuildCity()
        {
            RectInt r = m.map.interior;
            int n = 0;
            for (float x = r.xMin - 14; x < r.xMax + 16; x += 8.6f) Still(BlockKind.Building, 0, new Vector3(x, -0.04f, r.yMax + 12), 0, n++ * 2 + rnd.Next(2));
            for (float y = r.yMin - 6; y < r.yMax + 6; y += 8.6f)
            {
                Still(BlockKind.Building, 0, new Vector3(r.xMin - 13, -0.04f, y), 270, n++ + rnd.Next(2));
                Still(BlockKind.Building, 0, new Vector3(r.xMax + 13, -0.04f, y), 90, n++ + rnd.Next(2));
            }
            var taken = new List<Vector2>();
            for (int i = 0; i < 900 && taken.Count < 46; i++)
            {
                var p = new Vector2(r.xMin - 9 + (float)rnd.NextDouble() * (r.width + 18), r.yMin - 11 + (float)rnd.NextDouble() * (r.height + 19));
                if (p.x > r.xMin - 3.4f && p.x < r.xMax + 3.4f && p.y > r.yMin - 4 && p.y < r.yMax + 3.4f) continue;
                if (taken.Exists(o => (o - p).sqrMagnitude < 13) || m.map.entrances.Exists(e => !e.InsideStore && InWay(e, p))) continue;
                taken.Add(p);
                Still(BlockKind.Street, 0, BlockFactory.At(p, -0.04f), rnd.Next(8) * 45, rnd.Next(1000));
            }
        }

        static bool InWay(EntranceState e, Vector2 p)
        {
            Vector2 d = p - e.pos, o = e.outward;
            float along = Mathf.Clamp(Vector2.Dot(d, o), 0, 7);
            return (d - o * along).sqrMagnitude < 5.5f;
        }

        static void Bounds(List<Vector2Int> cells, out Vector2 center, out Vector2 size)
        {
            Vector2Int min = cells[0], max = cells[0];
            foreach (Vector2Int c in cells) { min = Vector2Int.Min(min, c); max = Vector2Int.Max(max, c); }
            size = max - min + Vector2Int.one;
            center = min + size * 0.5f;
        }

        Transform Standing(ShelfState s)
        {
            Bounds(s.cells, out Vector2 center, out _);
            int length = s.cells.Count;
            BlockKind kind = s.kind == ShelfKind.Shelf ? BlockKind.Shelf : s.kind == ShelfKind.Fridge ? BlockKind.Fridge : s.kind == ShelfKind.Crate ? BlockKind.Crate : length >= 3 ? BlockKind.Checkout : BlockKind.Produce;
            float height = s.kind == ShelfKind.Counter ? 0.9f : s.kind == ShelfKind.Crate ? 1.1f : ShelfHeight;
            return f.Block(root, theme.PropOf(kind, length, Hash(s.cells[0].x, s.cells[0].y)), BlockFactory.At(center), s.horizontal ? 0 : 90, new Vector3(length - 0.12f, height, 0.88f));
        }

        Transform Pile(ShelfState s)
        {
            Transform t = BlockFactory.Group(root, "Rubble");
            foreach (Vector2Int c in s.cells)
                f.Block(t, theme.PropOf(BlockKind.Rubble, 0, Hash(c.x, c.y)), BlockFactory.At(StoreGrid.Center(c)), Hash(c.y, c.x) % 4 * 90, new Vector3(0.92f, 0.32f, 0.92f));
            return t;
        }

        EntranceView BuildEntrance(EntranceState e)
        {
            var v = new EntranceView();
            BlockKind kind = BlockOf(e.kind);
            Vector2 center = e.spawnPos;
            if (!e.InsideStore) Bounds(e.cells, out center, out _);
            float yaw = e.InsideStore ? 0 : BlockFactory.Look(e.outward).eulerAngles.y;
            v.root = f.Block(root, theme.PropOf(kind, 0, 0), BlockFactory.At(center), yaw, new Vector3(2, 0.05f, 1));
            v.shutter = v.root.Find("Shutter");
            if (e.InsideStore) return v;
            for (int i = 0; i < 4; i++)
            {
                // Nailed to the posts from the inside.
                Transform t = f.Block(v.root, theme.PropOf(BlockKind.Plank, 0, i), new Vector3(0, 0.28f + i * 0.38f, -0.5f), 0, new Vector3(2.16f, 0.22f, 0.07f));
                t.localRotation = Quaternion.Euler(0, i % 3 * 180, i % 2 == 0 ? 4 : -5);
                v.planks.Add(t);
            }
            return v;
        }

        Transform BuildStash(StashState s)
        {
            Transform t = lib.Make("stash/" + s.def.kind, root);
            t.localPosition = BlockFactory.At(s.pos);
            t.localRotation = Quaternion.Euler(0, Hash((int)(s.pos.x * 7), (int)(s.pos.y * 5)) % 40 - 20, 0);
            return t;
        }

        void BuildGenerator()
        {
            Bounds(m.map.generatorCells, out Vector2 center, out _);
            Transform t = lib.Make("generator", root);
            t.localPosition = BlockFactory.At(center);
            generatorLamp = t.Find("Core");
            generatorLight = PointLight(t, new Vector3(0, 2.6f, -0.4f), theme.core, 11, 12);
            core = lib.Make("core", root);
            f.Mark(core, new Color(theme.core.r, theme.core.g, theme.core.b, 0.55f), m.balance.corePowerRadius);
            coreLight = PointLight(core, new Vector3(0, 2.4f, 0), theme.core, m.balance.corePowerRadius * 1.7f, 30);
        }

        static Light PointLight(Transform parent, Vector3 pos, Color c, float range, float intensity)
        {
            var l = new GameObject("Light").AddComponent<Light>();
            l.transform.SetParent(parent, false);
            l.transform.localPosition = pos;
            l.type = LightType.Point;
            l.color = c;
            l.range = range;
            l.intensity = intensity;
            return l;
        }

        // ---- Events

        public void OnShelfToppled(int id, Vector2 dir)
        {
            Transform old = shelves[id];
            shelves[id] = Pile(m.map.shelves[id]);
            Transform pile = shelves[id];
            pile.gameObject.SetActive(false);
            Vector3 axis = Vector3.Cross(Vector3.up, new Vector3(dir.x, 0, dir.y));
            Quaternion from = old.rotation;
            fx.Run(old, 0.3f, (t, k) => t.rotation = Quaternion.AngleAxis(k * k * 88, axis) * from, () =>
            {
                Object.Destroy(old.gameObject);
                if (pile != null) pile.gameObject.SetActive(true);
                foreach (Vector2Int c in m.map.shelves[id].cells) Dust(StoreGrid.Center(c), 5);
            });
        }

        public void OnRubbleCleared(int id)
        {
            foreach (Vector2Int c in m.map.shelves[id].cells) Dust(StoreGrid.Center(c), 4);
            Object.Destroy(shelves[id].gameObject);
        }

        void Dust(Vector2 p, int count)
        {
            fx.Smoke(BlockFactory.At(p, 0.3f), new Color(0.6f, 0.56f, 0.5f, 0.55f), 3, 0.9f, 1, 0.9f);
            fx.Chunks(BlockFactory.At(p, 0.5f), theme.rubble, count, 0.22f, 3);
        }

        public void Dispose() => still.Dispose();

        // ---- Every frame

        public void Render(float time)
        {
            for (int i = 0; i < entrances.Count; i++)
            {
                EntranceState e = m.map.entrances[i];
                EntranceView v = entrances[i];
                if (v.shutter != null) v.shutter.gameObject.SetActive(!e.open);
                int planks = e.open && e.maxBoards > 0 ? Mathf.CeilToInt(e.boards / e.maxBoards * v.planks.Count) : 0;
                for (int k = 0; k < v.planks.Count; k++) v.planks[k].gameObject.SetActive(k < planks);
            }
            for (int i = 0; i < stashes.Count; i++)
            {
                Transform loot = stashes[i].Find("Loot");
                if (loot != null) loot.gameObject.SetActive(m.map.stashes[i].Filled);
            }
            RenderClutches(time);

            CoreState c = m.core;
            core.gameObject.SetActive(c.Out);
            core.localPosition = BlockFactory.At(c.place == CorePlace.Hero ? m.hero.pos : c.pos, c.place == CorePlace.Ground ? 0 : 0.6f);
            core.localRotation = Quaternion.Euler(0, time * 50, 0);
            coreLight.intensity = 28 + Mathf.Sin(time * 6) * 5;
            if (generatorLamp != null)
            {
                generatorLamp.gameObject.SetActive(!c.Out);
                generatorLamp.localRotation = Quaternion.Euler(0, time * 60, 0);
            }
            generatorLight.enabled = !c.Out;
        }

        void RenderClutches(float time)
        {
            stale.Clear();
            stale.AddRange(clutches.Keys);
            foreach (ClutchState c in m.clutches.list)
            {
                stale.Remove(c.id);
                if (!clutches.TryGetValue(c.id, out Transform t))
                {
                    t = lib.Make("clutch", root);
                    t.localPosition = BlockFactory.At(c.pos);
                    clutches[c.id] = t;
                }
                t.localScale = Vector3.one * (1 + Mathf.Sin(time * 3 + c.id) * 0.08f);
            }
            foreach (int id in stale)
            {
                Object.Destroy(clutches[id].gameObject);
                clutches.Remove(id);
            }
        }
    }
}
