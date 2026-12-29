using System.Collections.Generic;
using System.Linq;
using TD.Presentation;
using TD.Presentation.Cinematic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Random = System.Random;

namespace TD.Editor.Cinematic
{
    /// <summary>
    /// Builds Trailer.unity: the street, the tall store with a roof, and an object for every shot.
    /// x goes right, z goes into the store, the doors stand at zero. The match store has no roof, so the low camera needs its own.
    /// </summary>
    public static class TrailerSet
    {
        public const string ScenePath = "Assets/_Game/Scenes/Trailer.unity";
        const string Retro = "Assets/_Game/Prefabs/Environment/retro/", Props = "Assets/_Game/Prefabs/Cinema/";
        static readonly System.Type[] shots =
        {
            typeof(ShotStreet), typeof(ShotTools), typeof(ShotBench), typeof(ShotDiploma), typeof(ShotBreach),
            typeof(ShotBat), typeof(ShotHorde), typeof(ShotRam), typeof(ShotLogo),
        };
        static Transform set;
        static Random random;

        [MenuItem("TD/Trailer/Rebuild Scene, Keep Cameras And Light", priority = 20)]
        public static void Rebuild() => Build(true);

        [MenuItem("TD/Trailer/Rebuild Scene As Staged In Code", priority = 21)]
        public static void Reset() => Build(false);

        public static void Build(bool keep)
        {
            var kept = new Dictionary<string, string>();
            if (keep && AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null)
            {
                EditorSceneManager.OpenScene(ScenePath);
                foreach (CineShot s in Object.FindObjectsByType<CineShot>(FindObjectsInactive.Include)) kept[s.GetType().Name] = EditorJsonUtility.ToJson(s);
            }
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var cam = new GameObject("Camera") { tag = "MainCamera" }.AddComponent<Camera>();
            cam.gameObject.AddComponent<AudioListener>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 120;
            cam.GetUniversalAdditionalCameraData().renderPostProcessing = true;
            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.shadows = LightShadows.Soft;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.skybox = null;
            RenderSettings.sun = sun;

            random = new Random(7);
            set = new GameObject("Set").transform;
            Store();
            Street();

            var director = new GameObject("Trailer").AddComponent<CineDirector>();
            director.theme = AssetDatabase.LoadAssetAtPath<LevelThemeDef>(ArtBuilder.ThemePath("retro"));
            director.library = AssetDatabase.LoadAssetAtPath<ModelLibrary>(ArtBuilder.LibraryPath);
            director.view = cam;
            director.sun = sun;
            director.set = set.gameObject;
            director.props = AssetDatabase.FindAssets("t:Prefab", new[] { Props.TrimEnd('/') }).Select(g => AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(g))).ToArray();
            foreach (System.Type type in shots)
            {
                var go = new GameObject();
                go.transform.SetParent(director.transform, false);
                var shot = (CineShot)go.AddComponent(type);
                shot.Defaults();
                if (kept.TryGetValue(type.Name, out string json)) EditorJsonUtility.FromJsonOverwrite(json, shot);
                go.name = shot.code + " " + type.Name.Substring(4);
            }
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), ScenePath);
        }

        static Transform Group(string name)
        {
            var g = new GameObject(name).transform;
            g.SetParent(set, false);
            return g;
        }

        static Transform Put(Transform parent, string id, float x, float y, float z, float yaw = 0)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Props + id + ".prefab");
            if (prefab == null) prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Retro + id + ".prefab");
            if (prefab == null) { Debug.LogError("Нет декорации " + id); return new GameObject(id).transform; }
            Transform t = ((GameObject)PrefabUtility.InstantiatePrefab(prefab)).transform;
            t.SetParent(parent, false);
            t.localPosition = new Vector3(x, y, z);
            t.localRotation = Quaternion.Euler(0, yaw, 0);
            return t;
        }

        static string Any(string id, string kinds) => id + "_" + kinds[random.Next(kinds.Length)];

        /// <summary>A tall shelf: one on another. Turn 0 looks to the street.</summary>
        static Transform Shelf(Transform parent, float x, float z, float yaw, int cells = 4, string name = null)
        {
            var t = new GameObject(name ?? "shelf").transform;
            t.SetParent(parent, false);
            t.localPosition = new Vector3(x, 0, z);
            t.localRotation = Quaternion.Euler(0, yaw, 0);
            Put(t, Any("Shelf_" + cells, "abc"), 0, 0, 0);
            Put(t, Any("Shelf_" + cells, "abc"), 0, 1.5f, 0);
            return t;
        }

        static void Store()
        {
            Transform floor = Group("Floor"), shell = Group("Shell"), left = Group("ShellLeft"), roof = Group("Roof"), front = Group("Front"), frontLeft = Group("FrontLeft");
            for (int x = -11; x <= 11; x += 2)
                for (int z = 1; z < 40; z += 2) Put(x < -8 ? left : floor, Any("Floor", "abcd"), x, 0, z, random.Next(4) * 90);
            for (int x = -10; x <= 10; x += 4) Put(shell, "wall", x, 0, 40);
            for (int z = 2; z < 40; z += 4)
            {
                Put(left, "wall", -11, 0, z, -90);
                Put(shell, z % 12 == 6 ? "wall_poster" : "wall", 11, 0, z, 90);
            }
            for (int x = -10; x <= 10; x += 4)
                for (int z = 2; z < 40; z += 4) Put(x < -8 ? left : roof, x == 6 && (z == 18 || z == 22) ? "skylight" : "ceiling", x, 0, z);
            foreach (float x in new[] { -8f, -1, 6.9f })
                for (int z = 4; z < 40; z += 5) Put(x < -7 ? left : roof, "lamp", x, 0, z);

            Put(front, "door_frame", 0, 0, 0);
            Transform a = Put(front, "door_leaf", -1.5f, 0, 0), b = Put(front, "door_leaf", 1.5f, 0, 0, 180);
            a.name = "door_l";
            b.name = "door_r";
            Put(front, "window", 4, 0, 0);
            Put(front, "window", 8, 0, 0);
            Put(front, "window", -4, 0, 0);
            Put(front, "wall", -7, 0, 0, 180);
            Put(frontLeft, "wall", -10, 0, 0, 180);
            Put(front, "sign", 0, 3.55f, -0.35f).name = "sign";
            Put(front, "awning", 4.2f, 0, 0);
            Put(front, "awning", -4.2f, 0, 0);

            Transform tools = Group("Tools");
            foreach (int z in new[] { 3, 6, 9 }) Put(tools, "rack", -3, 0, z, -90).name = "rack" + z;

            Transform bench = Group("Bench");
            Put(bench, "table", -1, 0, 14).name = "bench";

            Transform middle = Group("Middle");
            Transform low = Put(middle, "Shelf_4_b", 4, 0, 9.5f);
            low.name = "gondola";
            low.localScale = new Vector3(1, 0.8f, 1);
            Put(middle, "Checkout_3_a", 6, 0, 4, 90);
            Put(middle, "Crate_2_a", -2, 0, 11.8f, 40);
            foreach (int z in new[] { 19, 24, 29 }) foreach (int x in new[] { -3, 1 }) Shelf(middle, x, z, 0);

            Transform fight = Group("Fight");
            for (int z = 16; z <= 32; z += 4)
            {
                Shelf(fight, 5.2f, z, -90);
                if (z != 20) Shelf(fight, 9.3f, z, 90);
            }
            Shelf(fight, 9.3f, 19, 90, 2);
            foreach (int x in new[] { 6, 9 }) Shelf(fight, x, 37, 0, 3);
            Put(fight, "Produce_2_a", 8.6f, 0, 12.4f, 90);

            Transform aisle = Group("Long");
            for (int z = 6; z <= 26; z += 4)
            {
                Put(aisle, Any("Fridge_4", "ab"), -10.4f, 0, z, -90);
                Shelf(aisle, -5.6f, z + 1, 90);
            }
            for (int i = 0; i < 3; i++) Domino(aisle, i);
            Put(aisle, "gas_cage", -10.1f, 0, 11.7f, -90);

            // The far end of the hall behind the last shelves.
            Transform back = Group("Back");
            foreach (int x in new[] { -2, 2 }) Shelf(back, x, 36, 0);
        }

        // Falls over its rear foot, so that is where its pivot stands.
        static void Domino(Transform parent, int i)
        {
            var t = new GameObject("domino" + (i + 1)).transform;
            t.SetParent(parent, false);
            t.localPosition = new Vector3(-8, 0, 31.4f + i * 2);
            if (i == 0) Put(t, "rack", 0, 0, -0.4f);
            else { Shelf(t, -1, -0.45f, 0, 2); Shelf(t, 1, -0.45f, 0, 2); }
        }

        static void Street()
        {
            Transform street = Group("Street"), alley = Group("Alley");
            for (int x = -46; x <= 18; x += 4)
                for (int z = -18; z <= -2; z += 4) Put(street, Any("Ground", "abcd"), x, -0.02f, z, random.Next(4) * 90);
            for (int i = 0; i < 6; i++) Put(street, Any("Building", "abc"), -30 + i * 8, 0, -18, 180);
            Put(street, "Street_a", 10, 0, -5.4f, 180);
            Put(street, "Street_a", -19, 0, -5.2f, 180);
            Put(street, "Street_c", -13.5f, 0, -4.6f);
            Put(street, "Street_c", 5, 0, -4.4f);
            Put(street, "Street_e", -20, 0, -7.5f, 80);
            Put(street, "Street_e", -9.5f, 0, -9, 100);
            Put(street, "Street_d", 6, 0, -1.4f);
            Put(street, "Street_b", -14.6f, 0, -1.2f);

            for (int x = -10; x <= -10; x += 4)
                for (int z = 2; z <= 14; z += 4) Put(alley, Any("Ground", "abcd"), x, -0.02f, z);
            for (int z = 2; z <= 14; z += 4) Put(alley, "wall", -8.1f, 0, z, 90);
            Put(alley, "Building_b", -16, 0, 4);
            Put(alley, "Building_a", -24, 0, 4);
            Put(alley, "Building_c", -32, 0, 4);
            Put(alley, "Building_c", -10, 0, 18);
            Put(alley, "Building_a", -46, 0, -4, -90);
            Put(alley, "Building_b", -46, 0, -12, -90);
            Put(alley, "Crate_2_b", -9, 0, 6, 80);
        }
    }
}
