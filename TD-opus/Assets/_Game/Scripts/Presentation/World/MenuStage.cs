using System.Collections.Generic;
using TD.Entities;
using TD.Features;
using UnityEngine;
using Random = UnityEngine.Random;

namespace TD.Presentation
{
    public enum MenuPlace { Hero, Horde, Bench, Lab }

    /// <summary>
    /// The store behind the main menu. It stands in the chosen style and has four places in a row: the stand of the hero, the line of the horde,
    /// the Workbench and the Mutation Lab. The camera walks between them, everybody wears what the loadout says.
    /// </summary>
    public sealed class MenuStage
    {
        const int West = -6, East = 50, South = -8, North = 12;
        const float TypeStep = 2.05f, HordeX = 15, CheerSeconds = 0.55f;

        static readonly Vector3 heroAt = new Vector3(6, 0.24f, 5.4f), benchAt = new Vector3(30, 0, 8.6f), tubeAt = new Vector3(39, 0, 7.6f);
        static readonly Vector3 fist = new Vector3(0, -0.075f, 0.015f), over = new Vector3(0, 1.62f, -0.28f);

        /// <summary>Somebody on the stage: a body that turns to the pointer drag and cheers after a change.</summary>
        sealed class Actor
        {
            public Transform root, melee, ranged;
            public Puppet puppet;
            public List<GameObject> worn = new List<GameObject>();
            public string dressed;
            public float yaw = 180, cheerAt = -10;
        }

        readonly ModelLibrary lib;
        readonly GameDatabase db;
        readonly PlayerProfile p;
        readonly Camera cam;
        readonly Light sun;
        readonly Transform home;

        LevelThemeDef theme;
        BlockFactory f;
        EffectsView fx;
        Atmosphere air;
        Merger still;
        Transform root, thing;
        Actor hero, subject;
        readonly Actor[] horde = new Actor[HordeLoadout.TypeCount + 1];
        readonly List<Actor> lurkers = new List<Actor>();
        readonly List<Transform> hung = new List<Transform>();
        string hungIds, thingId, subjectId;
        RecipeDef recipe;

        MenuPlace place;
        int type = -1;
        float shift, spin, thingAt = -10;
        Vector3 pos, aim, posSpeed, aimSpeed;
        bool placed;

        public MenuStage(Transform parent, ModelLibrary library, GameDatabase database, PlayerProfile profile, Camera camera, Light sunLight)
        {
            home = parent;
            lib = library;
            db = database;
            p = profile;
            cam = camera;
            sun = sunLight;
        }

        // ---- Building

        public void SetTheme(LevelThemeDef next)
        {
            if (next == theme && root != null) return;
            Dispose();
            theme = next;
            root = BlockFactory.Group(home, "Stage");
            f = new BlockFactory(theme, lib);
            fx = new EffectsView(root, f) { camera = cam };
            air = new Atmosphere(root, theme, sun, cam);
            still = new Merger();
            Store();
            still.Build(root);
            Furniture();
            People();
            Dress();
            Preview(recipe);
        }

        public void Dispose()
        {
            if (root == null) return;
            fx.Dispose();
            air.Dispose();
            still.Dispose();
            f.Dispose();
            Object.Destroy(root.gameObject);
            root = thing = null;
            subject = null;
            lurkers.Clear();
            hung.Clear();
            hungIds = thingId = subjectId = null;
        }

        void Still(BlockKind kind, int length, float x, float z, float yaw, int pick, float y = 0) => still.Add(theme.PropOf(kind, length, pick), new Vector3(x, y, z), yaw);

        void Store()
        {
            var rnd = new System.Random(5);
            for (int x = West; x < East; x += 2) for (int z = South; z < North; z += 2) Still(BlockKind.Floor, 0, x + 1, z + 1, 0, rnd.Next(1000));
            for (int x = West - 24; x < East + 24; x += 4)
                for (int z = South; z < North + 24; z += 4)
                    if (x < West || x + 4 > East || z + 4 > North) Still(BlockKind.Ground, 0, x + 2, z + 2, 0, rnd.Next(1000), -0.04f);

            // The north wall has windows, the city is behind it.
            for (int x = West; x < East; x += 2)
            {
                bool window = x == 2 || x == 14 || x == 24 || x == 34;
                Still(window ? BlockKind.Window : BlockKind.Wall, window ? 0 : 2, x + 1, North + 0.5f, 0, rnd.Next(1000));
            }
            for (int z = South; z < North; z += 2)
            {
                Still(BlockKind.Wall, 2, West - 0.5f, z + 1, 270, rnd.Next(1000));
                Still(BlockKind.Wall, 2, East + 0.5f, z + 1, 90, rnd.Next(1000));
            }
            Still(BlockKind.Corner, 0, West - 0.5f, North + 0.5f, 270, 0);
            Still(BlockKind.Corner, 0, East + 0.5f, North + 0.5f, 0, 0);
            int sign = 0, house = 0;
            for (int x = West + 4; x < East - 2; x += 7) Still(BlockKind.Sign, 0, x, North + 0.08f, 0, sign++, 2.07f);
            for (float x = West - 12; x < East + 14; x += 8.6f) Still(BlockKind.Building, 0, x, North + 12, 0, house++ * 2 + rnd.Next(2), -0.04f);
            for (int x = West - 4; x < East + 4; x += 5)
                Still(BlockKind.Street, 0, x + (float)rnd.NextDouble() * 2, North + 4 + (float)rnd.NextDouble() * 2, rnd.Next(8) * 45, rnd.Next(1000), -0.04f);

            // Shelves along the wall and a row between the places.
            for (float x = West + 2.2f; x < East - 2; x += 4.4f)
                if (Mathf.Abs(x - benchAt.x) > 4.2f && Mathf.Abs(x - tubeAt.x) > 4.6f) Still(rnd.Next(3) == 0 ? BlockKind.Fridge : BlockKind.Shelf, 4, x, 11.3f, 0, rnd.Next(1000));
            Still(BlockKind.Shelf, 3, 1.4f, 8.4f, 0, 1);
            Still(BlockKind.Shelf, 3, 10.4f, 8.6f, 0, 2);
            Still(BlockKind.Fridge, 3, -2.8f, 8.4f, 0, 0);
            Still(BlockKind.Checkout, 3, 0.6f, 5.2f, 90, 0);
            Still(BlockKind.Produce, 2, 11.4f, 5.6f, 0, 1);
            Still(BlockKind.Shelf, 4, 16.4f, 9.2f, 0, 3);
            Still(BlockKind.Shelf, 4, 21.8f, 9.2f, 0, 4);
            Still(BlockKind.Crate, 2, 25.6f, 8.8f, 0, 1);
            Still(BlockKind.Crate, 2, 26.2f, 10.2f, 90, 2);
            Still(BlockKind.Crate, 2, 34, 9.4f, 90, 0);
            Still(BlockKind.Fridge, 3, 34.6f, 11.3f, 0, 1);
            Still(BlockKind.Fridge, 4, 43.8f, 10.4f, 0, 2);
            foreach (float x in new[] { 12.9f, 25, 34.6f, 44 }) Still(BlockKind.Pillar, 0, x, 7.2f, 0, 0);
            for (int i = 0; i < 26; i++)
            {
                float x = West + 2 + i * 2.05f, z = i % 3 * 2.3f + 1.2f + (float)rnd.NextDouble();
                if (Mathf.Abs(x - heroAt.x) > 2 && Mathf.Abs(x - tubeAt.x) > 3) Still(BlockKind.Decal, 0, x, z, rnd.Next(4) * 90, i % 5 == 0 ? 1 : i % 4 == 0 ? 2 : 0, 0.004f);
            }
        }

        void Furniture()
        {
            lib.Make("menu/podium", root).localPosition = new Vector3(heroAt.x, 0, heroAt.z);
            lib.Make("menu/bench", root).localPosition = benchAt;
            lib.Make("menu/tube", root).localPosition = tubeAt;
            air.Lamp(heroAt + new Vector3(-1.6f, 3.1f, -2.2f), 8, 1.3f);
            air.Lamp(heroAt + new Vector3(2.6f, 2.6f, 2.4f), 7);
            air.Lamp(new Vector3(HordeX + 2, 3.2f, 3.6f), 9, 1.1f);
            air.Lamp(new Vector3(HordeX + 6.6f, 3.2f, 3.6f), 9, 1.1f);
            air.Lamp(benchAt + new Vector3(0.7f, 2.6f, -1.5f), 6, 1.4f);
            air.Lamp(benchAt + new Vector3(-1.5f, 2.6f, -2), 6, 0.9f);
            air.Lamp(tubeAt + new Vector3(0, 2.4f, -2.4f), 7, 1.1f).color = new Color(0.66f, 1, 0.42f);
            air.Lamp(tubeAt + new Vector3(2.8f, 2.2f, -1.6f), 6, 0.8f).color = new Color(1, 0.4f, 0.8f);
        }

        static Gait GaitOf(ZombieType t)
        {
            switch (t)
            {
                case ZombieType.Walking: return Gait.Walker;
                case ZombieType.Runner: return Gait.Runner;
                case ZombieType.Tank: return Gait.Tank;
                case ZombieType.Special: return Gait.Special;
                default: return Gait.Boss;
            }
        }

        Actor Body(string model, Gait gait, Vector3 at, int seed)
        {
            var a = new Actor { root = lib.Make(model, root) };
            a.root.localPosition = at;
            a.root.localRotation = Quaternion.Euler(0, 180, 0);
            a.puppet = new Puppet(a.root, gait, seed);
            return a;
        }

        void People()
        {
            hero = Body("hero", Gait.Hero, heroAt, 3);
            for (int i = 0; i < horde.Length; i++) horde[i] = Body("zombie/" + (ZombieType)i, GaitOf((ZombieType)i), TypeAt(i), 11 + i * 7);
            // Somebody is already between the shelves.
            ZombieType[] who = { ZombieType.Walking, ZombieType.Runner, ZombieType.Walking, ZombieType.Special };
            Vector3[] where = { new Vector3(3.4f, 0, 10), new Vector3(8.4f, 0, 9.9f), new Vector3(-0.6f, 0, 9.9f), new Vector3(24, 0, 10.3f) };
            for (int i = 0; i < who.Length; i++)
            {
                Actor a = Body("zombie/" + who[i], GaitOf(who[i]), where[i], 40 + i);
                a.yaw = 160 + i * 17;
                lurkers.Add(a);
            }
        }

        static Vector3 TypeAt(int i) => new Vector3(HordeX + i * TypeStep + (i == 4 ? 0.35f : 0), 0, i % 2 == 0 ? 6 : 6.5f);

        // ---- What everybody wears

        /// <summary>Reads the loadouts of the profile. Only changed bodies are dressed again.</summary>
        public void Dress()
        {
            if (root == null) return;
            HeroLoadout l = p.hero;
            string look = $"{l.melee} {l.ranged} {l.gear}";
            if (hero.dressed != look)
            {
                bool first = hero.dressed == null;
                hero.dressed = look;
                Undress(hero);
                if (!string.IsNullOrEmpty(l.gear)) hero.worn.AddRange(hero.puppet.Wear(lib, "wear/" + l.gear));
                hero.melee = Weapon(l.melee);
                hero.ranged = Weapon(l.ranged);
                hero.puppet.Hold(hero.melee, Puppet.HandR, fist, Quaternion.identity);
                hero.puppet.Hold(hero.ranged, Puppet.Spine, HeroView.OnBack(l.gear, -0.16f, 0.1f), Quaternion.LookRotation(new Vector3(0.5f, 0.86f, 0), Vector3.back));
                hero.puppet.Refresh();
                if (!first) Cheer(hero, new Color(1, 0.8f, 0.3f));
            }
            for (int i = 0; i < HordeLoadout.TypeCount; i++)
            {
                look = p.horde.mutations[i] ?? "";
                horde[i].root.localScale = Vector3.one * (1 + 0.07f * (p.horde.typeCaps[i] - 1));
                if (horde[i].dressed == look) continue;
                bool first = horde[i].dressed == null;
                horde[i].dressed = look;
                Undress(horde[i]);
                if (look != "") horde[i].worn.AddRange(horde[i].puppet.Wear(lib, "mutation/" + look));
                horde[i].puppet.Refresh();
                if (!first) Cheer(horde[i], new Color(0.7f, 1, 0.35f));
            }
            Hang();
        }

        Transform Weapon(string id)
        {
            Transform t = lib.Make("weapon/" + id, root);
            hero.worn.Add(t.gameObject);
            return t;
        }

        static void Undress(Actor a)
        {
            foreach (GameObject g in a.worn)
            {
                if (g == null) continue;
                // Destroy works at the end of the frame, the puppet must not find these renderers now.
                g.transform.SetParent(null, false);
                Object.Destroy(g);
            }
            a.worn.Clear();
        }

        /// <summary>Owned weapons hang on the board of the Workbench.</summary>
        void Hang()
        {
            var ids = new List<string>();
            foreach (WeaponDef w in db.weapons) if (p.Owns(w)) ids.Add(w.id);
            string all = string.Join(" ", ids);
            if (all == hungIds) return;
            hungIds = all;
            foreach (Transform t in hung) Object.Destroy(t.gameObject);
            hung.Clear();
            for (int i = 0; i < ids.Count; i++)
            {
                float side = i % 2 == 0 ? -1 : 1, x = side * (1.62f - i / 2 * 0.27f);
                Transform box = Fit("weapon/" + ids[i], 0.92f, Quaternion.LookRotation(Vector3.up, Vector3.right));
                box.localPosition = benchAt + new Vector3(x, 1.68f, 0.4f);
                hung.Add(box);
            }
        }

        /// <summary>A model in a box with the pivot in its middle and the given longest side.</summary>
        Transform Fit(string id, float size, Quaternion turn)
        {
            Transform box = BlockFactory.Group(root, id), model = lib.Make(id, box);
            model.localRotation = turn;
            Bounds b = default;
            bool any = false;
            foreach (Renderer r in model.GetComponentsInChildren<Renderer>())
            {
                if (any) b.Encapsulate(r.bounds);
                else b = r.bounds;
                any = true;
            }
            float k = size / Mathf.Max(0.01f, Mathf.Max(b.size.x, Mathf.Max(b.size.y, b.size.z)));
            model.localPosition = (model.localPosition - (b.center - box.position)) * k;
            model.localScale *= k;
            return box;
        }

        void Cheer(Actor a, Color c)
        {
            a.cheerAt = Time.unscaledTime;
            Vector3 at = a.root.position;
            fx.Ring(new Vector2(at.x, at.z), 1.5f, c, 0.45f);
            fx.Sparks(at + Vector3.up, c, 16, 3.4f, 0.07f, 0.5f);
            fx.Flash(at + new Vector3(0, 1.4f, -1), c, 4, 5, 0.25f);
        }

        // ---- Camera and preview

        /// <summary>The camera goes to a place. The shift moves the subject to the part of the screen that panels leave free, -1..1.</summary>
        public void Look(MenuPlace where, int hordeType, float toSide)
        {
            if (where != place || hordeType != type) spin = 0;
            place = where;
            type = hordeType;
            shift = toSide;
        }

        /// <summary>The result of a recipe above the Workbench or inside the tube.</summary>
        public void Preview(RecipeDef r)
        {
            recipe = r;
            if (r == null || root == null) return;
            string id = r.weapon != null ? "weapon/" + r.weapon.id : r.gear != null ? "gear/" + r.gear.id : "mutation/" + r.mutation.id;
            if (r.mutation == null)
            {
                if (thingId == id) return;
                thingId = id;
                if (thing != null) Object.Destroy(thing.gameObject);
                thing = Fit(id, r.weapon != null ? 1.65f : 1.15f, r.weapon != null ? Quaternion.Euler(-14, 90, 0) : Quaternion.Euler(0, 180, 0));
                thingAt = Time.unscaledTime;
                return;
            }
            if (subjectId == id) return;
            subjectId = id;
            if (subject != null) Object.Destroy(subject.root.gameObject);
            ZombieType t = r.mutation.target;
            subject = Body("zombie/" + t, GaitOf(t), tubeAt + new Vector3(0, 0.33f, 0), 5);
            subject.puppet.Wear(lib, id);
            subject.puppet.Refresh();
            subject.root.localScale = Vector3.one * (t == ZombieType.Tank ? 1.12f : 1.3f);
            thingAt = Time.unscaledTime;
        }

        /// <summary>Lights after a craft.</summary>
        public void Made()
        {
            bool lab = place == MenuPlace.Lab;
            Color c = lab ? new Color(0.62f, 1, 0.3f) : new Color(1, 0.75f, 0.25f);
            Vector3 at = lab ? tubeAt + new Vector3(0, 1.6f, -1.2f) : benchAt + over;
            fx.Flash(at + Vector3.back * 0.7f, c, 7, 14, 0.5f);
            fx.Glow(at, c, 3.4f, 0.5f);
            fx.Glow(at + Vector3.back * 0.2f, Color.white, 2.2f, 0.3f, FxShape.Star);
            fx.Sparks(at, c, 60, 5.5f, 0.08f, 0.8f);
            fx.Smoke(at + Vector3.down * 0.5f, new Color(c.r, c.g, c.b, 0.4f), 10, 0.9f, 0.9f, 1.2f);
            if (lab && subject != null) subject.cheerAt = Time.unscaledTime;
            thingAt = Time.unscaledTime;
        }

        /// <summary>A star was unlocked for the one the camera looks at.</summary>
        public void Grown()
        {
            Actor a = place == MenuPlace.Horde && type >= 0 ? horde[type] : hero;
            Cheer(a, new Color(1, 0.82f, 0.3f));
            fx.Glow(a.root.position + Vector3.up * 1.2f, new Color(1, 0.82f, 0.3f), 3, 0.5f, FxShape.Star);
        }

        /// <summary>The player turns the one in front of the camera by dragging.</summary>
        public void Drag(float pixels) => spin -= pixels * 0.5f;

        void Shot(out Vector3 eye, out Vector3 at, out float distance)
        {
            switch (place)
            {
                case MenuPlace.Hero: at = heroAt + new Vector3(0, 0.98f, 0); distance = 4.9f; break;
                case MenuPlace.Horde when type < 0: at = new Vector3(HordeX + TypeStep * 2, 1.15f, 6.2f); distance = 9.4f; break;
                case MenuPlace.Horde: at = TypeAt(type) + new Vector3(0, type == 4 ? 1.28f : type == 2 ? 0.98f : 0.86f, 0); distance = type == 4 ? 6.4f : 5.1f; break;
                case MenuPlace.Bench: at = benchAt + new Vector3(0, 1.45f, 0); distance = 4.5f; break;
                default: at = tubeAt + new Vector3(0, 1.6f, 0); distance = 6.9f; break;
            }
            Vector3 back = Quaternion.Euler(place == MenuPlace.Bench ? 9 : 7, 0, 0) * Vector3.back;
            at += Vector3.left * (shift * distance * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad) * cam.aspect);
            eye = at + back * distance;
        }

        // ---- Frame

        public void Frame(float dt)
        {
            if (root == null) return;
            float time = Time.unscaledTime;
            Shot(out Vector3 eye, out Vector3 to, out float distance);
            if (!placed) { pos = eye; aim = to; placed = true; }
            pos = Vector3.SmoothDamp(pos, eye, ref posSpeed, 0.32f, 200, Mathf.Max(dt, 1e-4f));
            aim = Vector3.SmoothDamp(aim, to, ref aimSpeed, 0.28f, 200, Mathf.Max(dt, 1e-4f));
            Vector2 lean = Vector2.zero;
            if (Pc.Ready) lean = new Vector2(Mathf.Clamp01(Pc.Mouse2D.x / Screen.width) - 0.5f, Mathf.Clamp01(Pc.Mouse2D.y / Screen.height) - 0.5f);
            Vector3 from = pos + new Vector3(lean.x * 0.55f, lean.y * 0.3f + Mathf.Sin(time * 0.6f) * 0.03f, 0);
            cam.transform.SetPositionAndRotation(from, Quaternion.LookRotation(aim - from));
            air.Render(0, distance, time);

            HeroPose(time, dt);
            for (int i = 0; i < horde.Length; i++)
            {
                bool chosen = place == MenuPlace.Horde && type == i;
                ZombiePose(horde[i], time, dt, chosen ? 180 + spin : 180 + (2 - i) * 5, i);
                float wide = i == 4 ? 2.6f : 1.9f;
                if (chosen) fx.Floor(FxShape.Ring, TypeAt(i) + Vector3.up * 0.03f, new Color(1, 0.4f, 0.75f, 0.8f), wide, wide, time * 20);
            }
            foreach (Actor a in lurkers) ZombiePose(a, time, dt, a.yaw + Mathf.Sin(time * 0.3f + a.yaw) * 24, 7);
            Bench(time);
            Lab(time, dt);
            fx.Update(dt);
            fx.Flush();
        }

        void HeroPose(float time, float dt)
        {
            hero.puppet.Walk(Vector2.zero, dt, time);
            hero.puppet.Set(Puppet.HandR, 25);
            hero.puppet.Turn(Puppet.ArmR, -14, 0, 4);
            hero.puppet.Turn(Puppet.Head, Mathf.Sin(time * 0.43f) * 4, Mathf.Sin(time * 0.31f) * 16);
            float k = (time - hero.cheerAt) / CheerSeconds;
            if (k < 1)
            {
                float up = Mathf.Sin(k * Mathf.PI);
                hero.puppet.Turn(Puppet.ArmR, -95 * up, 0, 14 * up);
                hero.puppet.Turn(Puppet.Spine, -8 * up);
            }
            hero.puppet.Apply(dt);
            Turn(hero, 194 + (place == MenuPlace.Hero ? spin : 0) + Mathf.Sin(time * 0.24f) * 7, dt);
        }

        static void ZombiePose(Actor a, float time, float dt, float yaw, int seed)
        {
            a.puppet.Walk(Vector2.zero, dt, time + seed * 1.7f);
            float k = (time - a.cheerAt) / (CheerSeconds * 1.6f);
            if (k < 1)
            {
                float up = Mathf.Sin(k * Mathf.PI);
                a.puppet.Turn(Puppet.ArmL, -110 * up);
                a.puppet.Turn(Puppet.ArmR, -110 * up);
                a.puppet.Turn(Puppet.Spine, -20 * up);
                a.puppet.Turn(Puppet.Head, -18 * up);
            }
            a.puppet.Apply(dt);
            Turn(a, yaw, dt);
        }

        static void Turn(Actor a, float yaw, float dt) =>
            a.root.localRotation = Quaternion.Slerp(a.root.localRotation, Quaternion.Euler(0, yaw, 0), 1 - Mathf.Exp(-9 * dt));

        void Bench(float time)
        {
            if (place != MenuPlace.Bench || thing == null) return;
            float born = Mathf.Clamp01((time - thingAt) / 0.35f), pop = 1 - Mathf.Pow(1 - born, 3);
            Vector3 at = benchAt + over;
            thing.localPosition = at + Vector3.up * (Mathf.Sin(time * 1.4f) * 0.03f);
            thing.localScale = Vector3.one * (pop * (1 + Mathf.Sin(born * Mathf.PI) * 0.18f));
            thing.localRotation = Quaternion.Euler(0, time * 26 + spin, 0);
            var c = new Color(1, 0.72f, 0.25f);
            fx.Now(FxShape.Dot, at + Vector3.forward * 0.5f, new Color(c.r, c.g, c.b, 0.3f), 2.4f);
            fx.Floor(FxShape.Ring, benchAt + new Vector3(0, 0.95f, over.z), c, 0.95f, 0.95f, time * 30);
            if (Random.value < 0.05f) fx.Sparks(benchAt + new Vector3(-1.25f, 1.15f, -0.35f), c, 7, 1.7f, 0.035f, 0.35f);
        }

        void Lab(float time, float dt)
        {
            if (place != MenuPlace.Lab || subject == null) return;
            float born = Mathf.Clamp01((time - thingAt) / 0.5f);
            ZombiePose(subject, time, dt, 180 + Mathf.Sin(time * 0.35f) * 30 + spin, 2);
            subject.root.localPosition = tubeAt + new Vector3(0, 0.33f + (1 - born) * (1 - born) * 0.5f, 0);
            var c = new Color(0.6f, 1, 0.3f);
            if (Random.value < dt * 14)
            {
                Vector2 around = Random.insideUnitCircle * 1.05f;
                ref Bit b = ref fx.Add(FxShape.Bubble, tubeAt + new Vector3(around.x, 0.36f, around.y), new Color(c.r, c.g, c.b, 0.7f), Random.Range(0.05f, 0.16f), 2.3f);
                b.vel = Vector3.up * Random.Range(0.8f, 1.2f);
            }
            fx.Now(FxShape.Dot, tubeAt + new Vector3(0, 1.6f, 1), new Color(c.r, c.g, c.b, 0.16f + Mathf.Sin(time * 2) * 0.03f), 4.2f);
            if (born < 1) fx.Now(FxShape.Dot, tubeAt + new Vector3(0, 1.4f, -0.4f), new Color(c.r, c.g, c.b, 1 - born), 3.4f);
            if (Random.value < 0.012f) fx.Lightning(tubeAt + new Vector3(-0.9f, 3.05f, -0.3f), tubeAt + new Vector3(0.8f, 2.7f, -0.6f), new Color(0.8f, 1, 0.6f));
        }
    }
}
