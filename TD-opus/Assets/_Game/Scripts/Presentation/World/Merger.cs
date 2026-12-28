using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace TD.Presentation
{
    /// <summary>Joins props that never move into big meshes by map chunks, so a whole store is a few draw calls.</summary>
    public sealed class Merger
    {
        const float Chunk = 12;

        readonly struct Key
        {
            public readonly int x, y;
            public readonly Material material;
            public readonly bool shadows;
            public Key(Vector3 p, Material m, bool s) { x = Mathf.FloorToInt(p.x / Chunk); y = Mathf.FloorToInt(p.z / Chunk); material = m; shadows = s; }
        }

        readonly Dictionary<Key, List<CombineInstance>> parts = new Dictionary<Key, List<CombineInstance>>();
        readonly List<Mesh> made = new List<Mesh>();

        public void Add(GameObject prefab, Vector3 pos, float yaw, float heightScale = 1)
        {
            if (prefab == null) return;
            Matrix4x4 place = Matrix4x4.TRS(pos, Quaternion.Euler(0, yaw, 0), new Vector3(1, heightScale, 1)) * prefab.transform.worldToLocalMatrix;
            foreach (MeshFilter f in prefab.GetComponentsInChildren<MeshFilter>())
            {
                var r = f.GetComponent<MeshRenderer>();
                for (int i = 0; i < f.sharedMesh.subMeshCount; i++)
                {
                    var key = new Key(pos, r.sharedMaterials[i], r.shadowCastingMode != ShadowCastingMode.Off);
                    if (!parts.TryGetValue(key, out List<CombineInstance> list)) parts[key] = list = new List<CombineInstance>();
                    list.Add(new CombineInstance { mesh = f.sharedMesh, subMeshIndex = i, transform = place * f.transform.localToWorldMatrix });
                }
            }
        }

        public void Build(Transform parent)
        {
            foreach (KeyValuePair<Key, List<CombineInstance>> p in parts)
            {
                var mesh = new Mesh { name = "Chunk", indexFormat = IndexFormat.UInt32 };
                mesh.CombineMeshes(p.Value.ToArray(), true, true);
                mesh.UploadMeshData(true);
                made.Add(mesh);
                Transform t = BlockFactory.Group(parent, $"Chunk {p.Key.x} {p.Key.y}");
                t.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
                var r = t.gameObject.AddComponent<MeshRenderer>();
                r.sharedMaterial = p.Key.material;
                r.shadowCastingMode = p.Key.shadows ? ShadowCastingMode.On : ShadowCastingMode.Off;
            }
            parts.Clear();
        }

        public void Dispose()
        {
            foreach (Mesh m in made) Object.Destroy(m);
            made.Clear();
        }
    }
}
