using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace TD.Editor
{
    /// <summary>
    /// Reads a skinned GLB from Tools/Models: joints, flat triangles, linear vertex colors, lights as emissive materials.
    /// glTF is right-handed, so x is mirrored here.
    /// </summary>
    public static class Glb
    {
        const float LightAmount = 1.2f;

        static readonly string[] bones = { "Hips", "Spine", "Head", "ArmL", "ForeL", "HandL", "ArmR", "ForeR", "HandR", "LegL", "ShinL", "FootL", "LegR", "ShinR", "FootR" };

        [Serializable] class File { public Node[] nodes; public Accessor[] accessors; public View[] bufferViews; public Mesh[] meshes; public Material[] materials; public Skin[] skins; }
        [Serializable] class Node { public string name; public float[] translation; public int[] children; }
        [Serializable] class Accessor { public int bufferView, byteOffset, componentType, count; public string type; public bool normalized; }
        [Serializable] class View { public int byteOffset, byteStride; }
        [Serializable] class Mesh { public Primitive[] primitives; }
        [Serializable] class Primitive { public Attributes attributes; public int indices, material; }
        [Serializable] class Attributes { public int POSITION, NORMAL, COLOR_0, JOINTS_0, WEIGHTS_0; }
        [Serializable] class Material { public float[] emissiveFactor; }
        [Serializable] class Skin { public int[] joints; }

        /// <summary>Light is an sRGB paint that has to glow although its material does not.</summary>
        public static Part Load(string path, string name, Color? light = null)
        {
            byte[] data = System.IO.File.ReadAllBytes(Path.Combine(Application.dataPath, "..", path));
            int json = BitConverter.ToInt32(data, 12), start = 28 + json;
            File file = JsonUtility.FromJson<File>(Encoding.UTF8.GetString(data, 20, json));

            float[] Read(int index, int width)
            {
                Accessor a = file.accessors[index];
                View v = file.bufferViews[a.bufferView];
                int size = a.componentType == 5126 ? 4 : a.componentType == 5123 ? 2 : 1, stride = v.byteStride > 0 ? v.byteStride : size * width;
                var result = new float[a.count * width];
                for (int i = 0; i < a.count; i++)
                    for (int k = 0; k < width; k++)
                    {
                        int at = start + v.byteOffset + a.byteOffset + i * stride + k * size;
                        float value = size == 4 ? BitConverter.ToSingle(data, at) : size == 2 ? BitConverter.ToUInt16(data, at) : data[at];
                        result[i * width + k] = a.normalized ? value / (size == 2 ? 65535f : 255f) : value;
                    }
                return result;
            }

            // Some models have the left hand on the other side: after the mirror their pairs change names.
            int[] joints = file.skins[0].joints;
            int Find(string bone) => Array.FindIndex(file.nodes, n => n.name == bone);
            bool swap = -file.nodes[Find("ArmL")].translation[0] > 0;
            string Named(string bone) => !swap ? bone : bone.EndsWith("L") ? bone.Substring(0, bone.Length - 1) + "R" : bone.EndsWith("R") ? bone.Substring(0, bone.Length - 1) + "L" : bone;

            var root = new Part(name) { skin = new Sculpt() };
            var parts = new Part[bones.Length];
            for (int i = 0; i < bones.Length; i++)
            {
                int node = Find(Named(bones[i])), parent = Array.FindIndex(file.nodes, n => n.children != null && Array.IndexOf(n.children, node) >= 0);
                float[] t = file.nodes[node].translation;
                Part owner = parent < 0 ? root : parts[Array.IndexOf(bones, Named(file.nodes[parent].name))];
                parts[i] = owner.Add(bones[i], new Vector3(-t[0], t[1], t[2]));
            }
            int Bone(float joint) => Array.IndexOf(bones, Named(file.nodes[joints[(int)joint]].name));

            Color lamp = light.HasValue ? light.Value.linear : default;
            foreach (Primitive p in file.meshes[0].primitives)
            {
                float[] at = Read(p.attributes.POSITION, 3), normal = Read(p.attributes.NORMAL, 3), rgb = Read(p.attributes.COLOR_0, 3), joint = Read(p.attributes.JOINTS_0, 4), weight = Read(p.attributes.WEIGHTS_0, 4);
                float[] glow = file.materials[p.material].emissiveFactor;
                bool shines = glow != null && glow.Length == 3 && glow[0] + glow[1] + glow[2] > 0;
                int count = at.Length / 3;
                var pos = new Vector3[count];
                var normals = new Vector3[count];
                var colors = new Color[count];
                var weights = new BoneWeight[count];
                for (int i = 0; i < count; i++)
                {
                    pos[i] = new Vector3(-at[i * 3], at[i * 3 + 1], at[i * 3 + 2]);
                    normals[i] = new Vector3(-normal[i * 3], normal[i * 3 + 1], normal[i * 3 + 2]);
                    float r = rgb[i * 3], g = rgb[i * 3 + 1], b = rgb[i * 3 + 2];
                    bool lit = shines || light.HasValue && Mathf.Abs(r - lamp.r) + Mathf.Abs(g - lamp.g) + Mathf.Abs(b - lamp.b) < 0.02f;
                    colors[i] = new Color(r, g, b, lit ? LightAmount : 0);
                    weights[i] = new BoneWeight { boneIndex0 = Bone(joint[i * 4]), weight0 = weight[i * 4], boneIndex1 = Bone(joint[i * 4 + 1]), weight1 = weight[i * 4 + 1] };
                }
                // JsonUtility reads a missing index as 0, and accessor 0 is never a list of indices.
                int[] tris = file.accessors[p.indices].type == "SCALAR" ? Array.ConvertAll(Read(p.indices, 1), i => (int)i) : null;
                if (tris == null)
                {
                    tris = new int[count];
                    for (int i = 0; i < count; i++) tris[i] = i;
                }
                root.skin.Raw(pos, normals, colors, weights, tris);
            }
            return root;
        }
    }
}
