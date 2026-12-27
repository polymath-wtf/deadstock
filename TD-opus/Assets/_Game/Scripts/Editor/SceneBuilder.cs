using System.IO;
using TD.App;
using TD.Features;
using TD.Presentation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements;

namespace TD.Editor
{
    /// <summary>Creates the UI panel, the app prefab and the three scenes. Scenes hold only entry points, so rebuilding them is safe.</summary>
    public static class SceneBuilder
    {
        const string Root = "Assets/_Game", Scenes = Root + "/Scenes", Art = Root + "/Art";
        const string PanelPath = Root + "/Settings/GamePanel.asset", AppPath = Root + "/Prefabs/GameApp.prefab";

        [MenuItem("TD/Rebuild Scenes")]
        static void Menu()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) Build();
        }

        public static void Build()
        {
            foreach (string f in new[] { Scenes, Art + "/Materials", Art + "/UI", Root + "/Prefabs", Root + "/Settings", Root + "/Audio" })
                Directory.CreateDirectory(f);
            AssetDatabase.Refresh();
            var db = AssetDatabase.LoadAssetAtPath<GameDatabase>(DefaultContentBuilder.DatabasePath);
            if (AssetDatabase.LoadAssetAtPath<ModelLibrary>(ArtBuilder.LibraryPath) == null) ArtBuilder.BuildThemes();
            App(db);
            Panel();

            NewScene("Boot", false);
            Set(new GameObject("Boot").AddComponent<BootEntry>(), ("app", LoadApp()));
            Save("Boot");

            NewScene("MainMenu", true);
            UIDocument menuUi = Document();
            Set(menuUi.gameObject.AddComponent<MenuEntry>(), ("app", LoadApp()), ("document", menuUi), ("sun", Sun()));
            Save("MainMenu");

            Camera cam = NewScene("Match", true);
            Light sun = Sun();
            UIDocument matchUi = Document();
            Set(new GameObject("Match Runner").AddComponent<MatchRunner>(),
                ("app", LoadApp()), ("document", matchUi), ("rig", cam.gameObject.AddComponent<CameraRig>()), ("sun", sun));
            Save("Match");

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(Scenes + "/Boot.unity", true),
                new EditorBuildSettingsScene(Scenes + "/MainMenu.unity", true),
                new EditorBuildSettingsScene(Scenes + "/Match.unity", true)
            };
            AssetDatabase.SaveAssets();
        }

        static Camera NewScene(string name, bool post)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var cam = new GameObject("Camera") { tag = "MainCamera" }.AddComponent<Camera>();
            cam.gameObject.AddComponent<AudioListener>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.05f, 0.055f, 0.075f);
            cam.fieldOfView = 42;
            cam.farClipPlane = 120;
            cam.GetUniversalAdditionalCameraData().renderPostProcessing = post;
            return cam;
        }

        static Light Sun()
        {
            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.shadows = LightShadows.Soft;
            sun.color = new Color(1, 0.96f, 0.9f);
            sun.transform.rotation = Quaternion.Euler(56, -32, 0);
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.skybox = null;
            RenderSettings.sun = sun;
            return sun;
        }

        static void Save(string name) => EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), $"{Scenes}/{name}.unity");

        static UIDocument Document()
        {
            var doc = new GameObject("UI").AddComponent<UIDocument>();
            doc.panelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>(PanelPath);
            return doc;
        }

        static void Panel()
        {
            var p = AssetDatabase.LoadAssetAtPath<PanelSettings>(PanelPath);
            if (p == null) AssetDatabase.CreateAsset(p = ScriptableObject.CreateInstance<PanelSettings>(), PanelPath);
            p.themeStyleSheet = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(Art + "/UI/Game.tss");
            p.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            p.referenceResolution = new Vector2Int(1600, 900);
            p.match = 0.5f;
            EditorUtility.SetDirty(p);
        }

        static void App(GameDatabase db)
        {
            var temp = new GameObject("GameApp");
            var app = temp.AddComponent<GameApp>();
            Set(app, ("database", db), ("library", AssetDatabase.LoadAssetAtPath<ModelLibrary>(ArtBuilder.LibraryPath)));
            var so = new SerializedObject(app);
            SerializedProperty list = so.FindProperty("themes");
            StoreStyle[] styles = ArtBuilder.Styles;
            list.arraySize = styles.Length;
            for (int i = 0; i < styles.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = AssetDatabase.LoadAssetAtPath<LevelThemeDef>(ArtBuilder.ThemePath(styles[i].Id));
            so.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.SaveAsPrefabAsset(temp, AppPath);
            Object.DestroyImmediate(temp);
        }

        // Loaded again for every scene: NewScene unloads assets that nothing in a scene uses.
        static GameApp LoadApp() => AssetDatabase.LoadAssetAtPath<GameObject>(AppPath).GetComponent<GameApp>();

        static void Set(Component c, params (string field, Object value)[] values)
        {
            var so = new SerializedObject(c);
            foreach ((string field, Object value) in values) so.FindProperty(field).objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
