using System.Collections.Generic;
using TD.Entities;
using TD.Features;
using UnityEngine;

namespace TD.Presentation
{
    /// <summary>Who looks at the match. It changes only what is drawn, never the rules.</summary>
    public enum Viewpoint { Hero, Commander, Spectator }

    /// <summary>Draws a match. Reads the state and listens to events, but never changes them.</summary>
    public sealed class MatchView : MonoBehaviour
    {
        MatchSim m;
        BlockFactory f;
        EffectsView fx;
        StoreView store;
        MatchFx effects;
        ShotsView shotsView;
        HeroView hero;
        CameraRig rig;
        Atmosphere air;
        Transform units, ghost, preview;
        Transform[] previewModels;
        MeshRenderer previewCell, previewCircle;
        readonly Dictionary<int, ZombieView> zombies = new Dictionary<int, ZombieView>();
        readonly Dictionary<int, TowerView> towers = new Dictionary<int, TowerView>();
        readonly List<ZombieView> corpses = new List<ZombieView>();
        readonly List<int> stale = new List<int>();
        float dark;
        public Viewpoint View { get; private set; }
        public int SelectedPack { get; set; } = -1;
        public Vector2 HeroPos => hero.Pos;
        public HeroView Hero => hero;
        public bool HeroVisible => View != Viewpoint.Commander || m.horde.HeroSeen;

        public void Init(MatchSim match, LevelThemeDef theme, ModelLibrary library, Viewpoint view, CameraRig cameraRig, Light sunLight)
        {
            m = match;
            View = view;
            rig = cameraRig;
            f = new BlockFactory(theme, library);
            fx = new EffectsView(transform, f) { camera = rig.Camera };
            store = new StoreView(m, f, fx, transform);
            air = new Atmosphere(transform, theme, sunLight, rig.Camera);
            RectInt r = m.map.interior;
            for (int x = 0; x < 4; x++)
                for (int y = 0; y < 2; y++) air.Lamp(new Vector3(r.xMin + (x + 0.5f) * r.width / 4, 5, r.yMin + (y + 0.5f) * r.height / 2), 14);
            units = BlockFactory.Group(transform, "Units");
            hero = new HeroView(m, library, fx, units);
            shotsView = new ShotsView(m, library, fx, units);
            effects = new MatchFx(m, this, fx, store, rig, theme, library, units);
            ghost = library.Make("hero", units);
            foreach (Renderer part in ghost.GetComponentsInChildren<Renderer>())
            {
                part.sharedMaterial = f.Clear(new Color(0.3f, 0.75f, 1, 0.35f));
                part.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            BuildPreview();
            m.OnEvent += effects.OnEvent;
        }

        void OnDestroy()
        {
            if (m != null) m.OnEvent -= effects.OnEvent;
            store?.Dispose();
            fx?.Dispose();
            air?.Dispose();
            f?.Dispose();
        }

        void BuildPreview()
        {
            preview = BlockFactory.Group(transform, "Build Preview");
            previewCell = f.Flat(preview, new Vector3(0, 0.05f, 0), new Vector2(1.15f, 1.15f), FxShape.Plain, Color.green, true);
            previewCircle = f.Flat(preview, new Vector3(0, 0.03f, 0), Vector2.one, FxShape.Danger, Color.green, true);
            previewModels = new Transform[m.hero.def.towers.Length];
            for (int i = 0; i < previewModels.Length; i++) previewModels[i] = f.library.Make($"tower/{m.hero.def.towers[i].kind}/1", preview);
            preview.gameObject.SetActive(false);
        }

        public void ShowPreview(int tower, Vector2Int cell)
        {
            preview.gameObject.SetActive(tower >= 0);
            if (tower < 0) return;
            bool ok = m.building.CanBuild(tower, cell) == CommandResult.Ok;
            float y = m.map.pillars.Contains(cell) ? StoreView.PillarHeight : m.Grid.At(cell) == CellType.Shelf ? StoreView.ShelfHeight : 0;
            preview.localPosition = BlockFactory.At(StoreGrid.Center(cell), y);
            Color c = ok ? new Color(0.2f, 1.4f, 0.5f, 0.45f) : new Color(1.8f, 0.2f, 0.12f, 0.5f);
            previewCell.sharedMaterial = f.Fx(FxShape.Plain, c, true);
            previewCircle.sharedMaterial = f.Fx(FxShape.Danger, new Color(c.r, c.g, c.b, 0.25f), true);
            float r = m.hero.def.towers[tower].levels[0].range;
            previewCircle.transform.localScale = new Vector3(r * 2, 1, r * 2);
            for (int i = 0; i < previewModels.Length; i++) previewModels[i].gameObject.SetActive(i == tower);
        }

        public ZombieView ZombieOf(int id) => zombies.TryGetValue(id, out ZombieView v) ? v : null;
        public TowerView TowerOf(int id) => towers.TryGetValue(id, out TowerView v) ? v : null;
        public Vector2 PosOf(ZombieState z) => zombies.TryGetValue(z.id, out ZombieView v) ? v.Pos : z.pos;

        // ---- Every frame

        public void Render(float alpha, float dt)
        {
            if (fx.Held(dt)) return;
            float time = m.Time + alpha * MatchSim.TickSeconds;
            fx.Update(dt);
            store.Render(time);
            hero.Render(alpha, time, dt, HeroVisible);
            ghost.gameObject.SetActive(View == Viewpoint.Commander && !m.horde.HeroSeen && m.Time - m.horde.HeroKnownAt < 12);
            ghost.localPosition = BlockFactory.At(m.horde.HeroLastKnown);
            RenderZombies(alpha, time, dt);
            RenderTowers(time, dt);
            shotsView.Render(alpha, time, dt);
            effects.Render(time, dt);
            fx.Flush();

            dark = Mathf.MoveTowards(dark, m.core.Out ? 1 : 0, dt * 1.6f);
            air.Render(dark, rig.Distance, time);
        }

        void RenderZombies(float alpha, float time, float dt)
        {
            Stale(zombies.Keys);
            foreach (ZombieState z in m.zombies)
            {
                if (!z.Alive) continue;
                stale.Remove(z.id);
                if (!zombies.TryGetValue(z.id, out ZombieView v)) zombies[z.id] = v = new ZombieView(z, f.library, fx, units);
                v.Render(alpha, time, dt, m.Grid.At(StoreGrid.CellOf(z.pos)), View == Viewpoint.Commander && z.packId == SelectedPack);
            }
            foreach (int id in stale)
            {
                ZombieView v = zombies[id];
                v.Kill(v.hurtFrom);
                corpses.Add(v);
                zombies.Remove(id);
            }
            for (int i = corpses.Count - 1; i >= 0; i--)
            {
                if (corpses[i].RenderCorpse(dt)) continue;
                corpses[i].Destroy();
                corpses.RemoveAt(i);
            }
        }

        void RenderTowers(float time, float dt)
        {
            Stale(towers.Keys);
            foreach (TowerState t in m.towers)
            {
                stale.Remove(t.id);
                if (!towers.TryGetValue(t.id, out TowerView v)) towers[t.id] = v = new TowerView(t, f.library, fx, units);
                ZombieState thief = t.Hijacked ? m.FindZombie(t.hijackerId) : null;
                v.Render(time, dt, thief != null ? BlockFactory.At(PosOf(thief), 0.95f) : (Vector3?)null);
            }
            foreach (int id in stale) { towers[id].Destroy(); towers.Remove(id); }
        }

        void Stale(IEnumerable<int> ids)
        {
            stale.Clear();
            stale.AddRange(ids);
        }
    }
}
