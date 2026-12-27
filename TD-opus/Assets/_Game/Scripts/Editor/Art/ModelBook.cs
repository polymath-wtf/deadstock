using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace TD.Editor
{
    /// <summary>A piece of a model with its own pivot, so the game can turn or hide it. Bones are parts too.</summary>
    public sealed class Part
    {
        public readonly string name;
        public Vector3 at;
        public Quaternion turn;
        public readonly Sculpt s = new Sculpt();
        public readonly List<Part> parts = new List<Part>();
        /// <summary>Skin over the parts below: every vertex follows a bone by its index in <see cref="Bones"/>.</summary>
        public Sculpt skin;
        public bool shadows = true;

        public Part(string name, Vector3 at = default, Vector3 euler = default)
        {
            this.name = name;
            this.at = at;
            turn = Quaternion.Euler(euler);
        }

        public Part Add(string child, Vector3 pivot = default, Vector3 euler = default)
        {
            var p = new Part(child, pivot, euler);
            parts.Add(p);
            return p;
        }

        /// <summary>All parts below, depth first.</summary>
        public List<Part> Bones()
        {
            var list = new List<Part>();
            void Walk(Part p) { foreach (Part c in p.parts) { list.Add(c); Walk(c); } }
            Walk(this);
            return list;
        }

        /// <summary>Everything as one still mesh, for icons and combined props.</summary>
        public Sculpt Flat()
        {
            var all = new Sculpt();
            void Walk(Part p, Matrix4x4 m)
            {
                m *= Matrix4x4.TRS(p.at, p.turn, Vector3.one);
                all.Push(m).Put(p.s).Pop();
                foreach (Part c in p.parts) Walk(c, m);
            }
            Walk(this, Matrix4x4.identity);
            return all;
        }
    }

    /// <summary>Saves handmade models as meshes and prefabs. Assets are updated in place, so links to them survive.</summary>
    public sealed class ModelBook
    {
        const string Art = "Assets/_Game/Art/", Prefabs = "Assets/_Game/Prefabs/";

        readonly Material world, glass;
        readonly Dictionary<string, Dictionary<string, Mesh>> boxes = new Dictionary<string, Dictionary<string, Mesh>>();
        readonly HashSet<Mesh> used = new HashSet<Mesh>();
        public int Vertices { get; private set; }

        public ModelBook(Material world, Material glass)
        {
            this.world = world;
            this.glass = glass;
        }

        public GameObject Save(string folder, string name, Part model)
        {
            var root = new GameObject(name);
            var made = new Dictionary<Part, Transform> { [model] = root.transform };
            Fill(folder, name, model, root.transform, made);
            foreach (Part p in made.Keys) if (p.skin != null) { Skin(folder, name, p, made); break; }
            Directory.CreateDirectory(Prefabs + folder);
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, $"{Prefabs}{folder}/{name}.prefab");
            Object.DestroyImmediate(root);
            return prefab;
        }

        void Fill(string folder, string name, Part p, Transform t, Dictionary<Part, Transform> made)
        {
            if (p.s.VertexCount > 0)
            {
                Mesh mesh = Store(folder, p.s.ToMesh(p.name == name ? name : $"{name}.{p.name}"));
                t.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
                var r = t.gameObject.AddComponent<MeshRenderer>();
                r.sharedMaterials = Materials(p.s);
                r.shadowCastingMode = p.shadows && p.s.HasSolid ? ShadowCastingMode.On : ShadowCastingMode.Off;
            }
            foreach (Part c in p.parts)
            {
                Transform child = new GameObject(c.name).transform;
                child.SetParent(t, false);
                child.localPosition = c.at;
                child.localRotation = c.turn;
                made[c] = child;
                Fill(folder, name, c, child, made);
            }
        }

        void Skin(string folder, string name, Part p, Dictionary<Part, Transform> made)
        {
            List<Part> list = p.Bones();
            var bones = new Transform[list.Count];
            var poses = new Matrix4x4[list.Count];
            Transform root = made[p];
            for (int i = 0; i < bones.Length; i++)
            {
                bones[i] = made[list[i]];
                poses[i] = bones[i].worldToLocalMatrix * root.localToWorldMatrix;
            }
            Mesh mesh = p.skin.ToMesh(name + ".Skin", true);
            mesh.bindposes = poses;
            mesh = Store(folder, mesh);
            var skin = new GameObject("Skin").AddComponent<SkinnedMeshRenderer>();
            skin.transform.SetParent(root, false);
            skin.sharedMesh = mesh;
            skin.bones = bones;
            skin.rootBone = bones[0];
            skin.sharedMaterials = Materials(p.skin);
            skin.quality = SkinQuality.Bone2;
            skin.updateWhenOffscreen = false;
            // Arms and jumps leave the bind pose, so the bounds get air around them.
            Bounds b = mesh.bounds;
            b.Expand(1.2f);
            b.center -= bones[0].localPosition;
            skin.localBounds = b;
        }

        Material[] Materials(Sculpt s) => s.HasSolid && s.HasGlass ? new[] { world, glass } : new[] { s.HasGlass ? glass : world };

        Mesh Store(string folder, Mesh fresh)
        {
            Vertices += fresh.vertexCount;
            string path = $"{Art}{folder}/Meshes.asset";
            if (!boxes.TryGetValue(path, out Dictionary<string, Mesh> box))
            {
                boxes[path] = box = new Dictionary<string, Mesh>();
                Directory.CreateDirectory(Art + folder);
                foreach (Object o in AssetDatabase.LoadAllAssetsAtPath(path)) if (o is Mesh old) box[old.name] = old;
            }
            if (box.TryGetValue(fresh.name, out Mesh saved))
            {
                Refill(saved, fresh);
                Object.DestroyImmediate(fresh);
            }
            else
            {
                saved = fresh;
                if (box.Count == 0) AssetDatabase.CreateAsset(saved, path);
                else AssetDatabase.AddObjectToAsset(saved, path);
                box[saved.name] = saved;
            }
            EditorUtility.SetDirty(saved);
            used.Add(saved);
            return saved;
        }

        /// <summary>Keeps the asset, so prefabs keep their link. CopySerialized would leave the old index buffer in a mesh that got smaller.</summary>
        static void Refill(Mesh to, Mesh from)
        {
            to.Clear();
            to.indexFormat = from.indexFormat;
            to.vertices = from.vertices;
            to.normals = from.normals;
            to.colors = from.colors;
            var look = new List<Vector4>();
            from.GetUVs(0, look);
            to.SetUVs(0, look);
            to.subMeshCount = from.subMeshCount;
            for (int i = 0; i < from.subMeshCount; i++) to.SetTriangles(from.GetTriangles(i), i);
            if (from.bindposes.Length > 0)
            {
                to.bindposes = from.bindposes;
                to.boneWeights = from.boneWeights;
            }
            to.RecalculateBounds();
        }

        /// <summary>Removes meshes that no model of this run uses.</summary>
        public void Finish()
        {
            foreach (Dictionary<string, Mesh> box in boxes.Values)
                foreach (Mesh m in new List<Mesh>(box.Values))
                    if (m != null && !used.Contains(m)) Object.DestroyImmediate(m, true);
            AssetDatabase.SaveAssets();
        }
    }
}
