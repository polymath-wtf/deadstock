using System;
using System.Collections.Generic;
using System.IO;
using TD.Entities;
using TD.Presentation;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace TD.Editor
{
    /// <summary>Builds every handmade model, theme and the library from the code of this folder. Safe to repeat.</summary>
    public static partial class ArtBuilder
    {
        const string Root = "Assets/_Game", Materials = Root + "/Art/Materials", Themes = Root + "/Data/LevelThemes";
        public const string LibraryPath = Root + "/Data/ModelLibrary.asset";

        public static StoreStyle[] Styles => new StoreStyle[] { new RetroStyle(), new CyberStyle(), new EcoStyle() };

        [MenuItem("TD/Rebuild Art/Stores")]
        public static void BuildThemes()
        {
            Library();
            foreach (StoreStyle s in Styles) Theme(s);
            AssetDatabase.SaveAssets();
        }

        public static string ThemePath(string id) => $"{Themes}/{id}.asset";

        // ---- Materials and the library

        public static Material Mat(string name, string shader, Action<Material> setup = null)
        {
            Directory.CreateDirectory(Materials);
            string path = $"{Materials}/{name}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null) AssetDatabase.CreateAsset(m = new Material(Shader.Find(shader)), path);
            m.shader = Shader.Find(shader);
            setup?.Invoke(m);
            EditorUtility.SetDirty(m);
            return m;
        }

        public static ModelLibrary Library()
        {
            Directory.CreateDirectory(Root + "/Data");
            var lib = AssetDatabase.LoadAssetAtPath<ModelLibrary>(LibraryPath);
            if (lib == null) AssetDatabase.CreateAsset(lib = ScriptableObject.CreateInstance<ModelLibrary>(), LibraryPath);
            lib.world = Mat("World", "TD/World");
            lib.world.SetShaderPassEnabled("SRPDefaultUnlit", false);
            lib.glass = Mat("Glass", "TD/Glass");
            lib.fxAdd = Mat("FxAdd", "TD/Fx", m => m.SetFloat("_Dst", 1));
            lib.fxBlend = Mat("FxBlend", "TD/Fx", m => m.SetFloat("_Dst", 10));
            lib.lit = Mat("BlockLit", "Universal Render Pipeline/Lit", m => m.SetFloat("_Smoothness", 0.15f));
            lib.glow = Mat("BlockGlow", "Universal Render Pipeline/Unlit");
            lib.clear = Mat("BlockClear", "Universal Render Pipeline/Unlit", m =>
            {
                m.SetFloat("_Surface", 1);
                m.SetFloat("_ZWrite", 0);
                m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
                m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
                m.SetOverrideTag("RenderType", "Transparent");
                m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                m.renderQueue = (int)RenderQueue.Transparent;
            });
            EditorUtility.SetDirty(lib);
            return lib;
        }

        // ---- Stores

        public static LevelThemeDef Theme(StoreStyle style)
        {
            ModelLibrary lib = Library();
            Directory.CreateDirectory(Themes);
            var theme = AssetDatabase.LoadAssetAtPath<LevelThemeDef>(ThemePath(style.Id));
            if (theme == null) AssetDatabase.CreateAsset(theme = ScriptableObject.CreateInstance<LevelThemeDef>(), ThemePath(style.Id));
            style.Setup(theme);
            string folder = "Environment/" + style.Id;
            var book = new ModelBook(lib.world, lib.glass);
            var slots = new List<LevelThemeDef.Slot>();
            int seed = 0;

            void Add(BlockKind kind, int length, int count, Action<Part, int> build, bool shadows = true)
            {
                var props = new GameObject[count];
                for (int v = 0; v < count; v++)
                {
                    string name = kind + (length > 0 ? "_" + length : "") + (count > 1 ? "_" + (char)('a' + v) : "");
                    var p = new Part(name) { shadows = shadows };
                    style.Seed(seed++);
                    build(p, v);
                    props[v] = book.Save(folder, name, p);
                }
                slots.Add(new LevelThemeDef.Slot { block = kind, length = length, variants = props });
            }

            for (int len = 2; len <= 4; len++)
            {
                int n = len;
                Add(BlockKind.Shelf, n, 3, (p, v) => style.Shelf(p.s, n));
                Add(BlockKind.Fridge, n, 2, (p, v) => style.Fridge(p.s, n));
            }
            Add(BlockKind.Produce, 2, 3, (p, v) => style.Produce(p.s));
            Add(BlockKind.Checkout, 3, 2, (p, v) => style.Checkout(p.s));
            Add(BlockKind.Crate, 2, 3, (p, v) => style.Crates(p.s));
            Add(BlockKind.Rubble, 0, 4, (p, v) => style.Rubble(p.s));
            Add(BlockKind.Wall, 1, 1, (p, v) => style.Wall(p.s, 1, 0));
            Add(BlockKind.Wall, 2, style.WallVariants, (p, v) => style.Wall(p.s, 2, v));
            Add(BlockKind.Corner, 0, 1, (p, v) => style.Corner(p.s));
            Add(BlockKind.Pillar, 0, 2, (p, v) => style.Pillar(p.s));
            foreach (EntranceKind e in (EntranceKind[])Enum.GetValues(typeof(EntranceKind))) Add(EntranceBlock(e), 0, 1, (p, v) => style.Entrance(p, e));
            Add(BlockKind.Plank, 0, 2, (p, v) => style.Plank(p.s));
            Add(BlockKind.Floor, 0, 4, (p, v) => style.Floor(p.s, v), false);
            Add(BlockKind.Decal, 0, style.DecalVariants, (p, v) => style.Decal(p.s, v));
            Add(BlockKind.Ground, 0, 4, (p, v) => style.Ground(p.s, v), false);
            Add(BlockKind.Street, 0, style.StreetVariants, (p, v) => style.Street(p.s, v));
            Add(BlockKind.Building, 0, 3, (p, v) => style.Building(p.s, v));
            Add(BlockKind.Facade, 0, 1, (p, v) => style.Facade(p.s));
            Add(BlockKind.Sign, 0, style.SignVariants, (p, v) => style.Sign(p.s, v));

            theme.slots = slots.ToArray();
            EditorUtility.SetDirty(theme);
            book.Finish();
            Debug.Log($"{style.Id}: {seed} props, {book.Vertices} vertices");
            return theme;
        }

        static BlockKind EntranceBlock(EntranceKind e) => StoreView.BlockOf(e);
    }
}
