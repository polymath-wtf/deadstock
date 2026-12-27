using System.Collections.Generic;
using UnityEngine;

namespace TD.Presentation
{
    /// <summary>Builds blockout models from primitives without colliders. Materials are shared by color.</summary>
    public sealed class BlockFactory
    {
        readonly Dictionary<(Material, Color), Material> materials = new Dictionary<(Material, Color), Material>();
        readonly Dictionary<(FxShape, Color, bool), Material> sprites = new Dictionary<(FxShape, Color, bool), Material>();
        Mesh quad;
        readonly Mesh cube, sphere, cylinder;
        public readonly LevelThemeDef theme;

        public readonly ModelLibrary library;

        public BlockFactory(LevelThemeDef theme, ModelLibrary library)
        {
            this.theme = theme;
            this.library = library;
            cube = MeshOf(PrimitiveType.Cube);
            sphere = MeshOf(PrimitiveType.Sphere);
            cylinder = MeshOf(PrimitiveType.Cylinder);
        }

        static Mesh MeshOf(PrimitiveType type)
        {
            GameObject g = GameObject.CreatePrimitive(type);
            Mesh mesh = g.GetComponent<MeshFilter>().sharedMesh;
            Object.Destroy(g);
            return mesh;
        }

        public Material Lit(Color c) => Tint(library.lit, c);
        public Material Glow(Color c) => Tint(library.glow, c);
        public Material Clear(Color c) => Tint(library.clear, c);

        Material Tint(Material source, Color c)
        {
            if (materials.TryGetValue((source, c), out Material m)) return m;
            m = new Material(source) { color = c };
            materials[(source, c)] = m;
            return m;
        }

        public void Dispose()
        {
            foreach (Material m in materials.Values) Object.Destroy(m);
            materials.Clear();
            foreach (Material m in sprites.Values) Object.Destroy(m);
            sprites.Clear();
            if (quad != null) Object.Destroy(quad);
        }

        public static Vector3 At(Vector2 p, float y = 0) => new Vector3(p.x, y, p.y);
        public static Quaternion Look(Vector2 dir) => dir.sqrMagnitude < 1e-6f ? Quaternion.identity : Quaternion.LookRotation(new Vector3(dir.x, 0, dir.y));

        public static Transform Group(Transform parent, string name)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent, false);
            return t;
        }

        public MeshRenderer Box(Transform parent, Vector3 pos, Vector3 size, Material m) => Make(cube, parent, pos, size, m);
        public MeshRenderer Ball(Transform parent, Vector3 pos, Vector3 size, Material m) => Make(sphere, parent, pos, size, m);
        /// <summary>Size y is the full height.</summary>
        public MeshRenderer Tube(Transform parent, Vector3 pos, Vector3 size, Material m) => Make(cylinder, parent, pos, new Vector3(size.x, size.y * 0.5f, size.z), m);
        public MeshRenderer Disc(Transform parent, Vector3 pos, float radius, Material m)
        {
            MeshRenderer r = Tube(parent, pos, new Vector3(radius * 2, 0.02f, radius * 2), m);
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return r;
        }

        static MeshRenderer Make(Mesh mesh, Transform parent, Vector3 pos, Vector3 size, Material m)
        {
            var g = new GameObject(mesh.name);
            g.transform.SetParent(parent, false);
            g.transform.localPosition = pos;
            g.transform.localScale = size;
            g.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = g.AddComponent<MeshRenderer>();
            r.sharedMaterial = m;
            return r;
        }

        /// <summary>A prop with the pivot at the bottom center, or a grey box of the given size when the theme has none.</summary>
        public Transform Block(Transform parent, GameObject prefab, Vector3 bottom, float yaw, Vector3 size)
        {
            Transform t;
            if (prefab != null)
            {
                t = Object.Instantiate(prefab).transform;
                t.name = prefab.name;
                t.SetParent(parent, false);
            }
            else
            {
                t = Group(parent, "Block");
                Box(t, new Vector3(0, size.y * 0.5f, 0), size, Lit(theme.rubble));
            }
            t.localPosition = bottom;
            t.localRotation = Quaternion.Euler(0, yaw, 0);
            return t;
        }

        /// <summary>A soft ring on the floor under a thing.</summary>
        public Transform Mark(Transform parent, Color c, float radius)
        {
            MeshRenderer r = Flat(parent, new Vector3(0, 0.03f, 0), new Vector2(radius, radius) * 2, FxShape.Ring, c, true);
            return r.transform;
        }

        /// <summary>A quad on the floor drawn by the effects shader. Size is width along x and length along z.</summary>
        public MeshRenderer Flat(Transform parent, Vector3 pos, Vector2 size, FxShape shape, Color c, bool add = false)
        {
            MeshRenderer r = Make(Quad(), parent, pos, new Vector3(size.x, 1, size.y), Fx(shape, c, add));
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return r;
        }

        public Material Fx(FxShape shape, Color c, bool add)
        {
            if (sprites.TryGetValue((shape, c, add), out Material m)) return m;
            m = new Material(add ? library.fxAdd : library.fxBlend);
            m.SetFloat("_Shape", (int)shape);
            m.SetColor("_Tint", c);
            sprites[(shape, c, add)] = m;
            return m;
        }

        Mesh Quad()
        {
            if (quad != null) return quad;
            quad = new Mesh { name = "Quad" };
            quad.vertices = new[] { new Vector3(-0.5f, 0, -0.5f), new Vector3(-0.5f, 0, 0.5f), new Vector3(0.5f, 0, 0.5f), new Vector3(0.5f, 0, -0.5f) };
            quad.normals = new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up };
            quad.colors = new[] { Color.white, Color.white, Color.white, Color.white };
            quad.SetUVs(0, new[] { new Vector4(0, 0, 0, 0), new Vector4(0, 1, 0, 0), new Vector4(1, 1, 0, 0), new Vector4(1, 0, 0, 0) });
            quad.triangles = new[] { 0, 1, 2, 0, 2, 3 };
            return quad;
        }
    }

    /// <summary>Shapes the effects shader can draw. The order is the same as in Fx.shader.</summary>
    public enum FxShape { Dot, Ring, Streak, Smoke, Star, Danger, Plain, Arc, Beam, Bubble, Flame, Burst, Wave, Drop, Spike, Dots, Shard }
}
