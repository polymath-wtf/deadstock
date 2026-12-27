using System.Collections.Generic;
using System.IO;
using TD.Presentation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace TD.Editor
{
    public static partial class ArtBuilder
    {
        const string Icons = Root + "/Art/UI/Icons";
        const string StylePics = Root + "/Art/UI/Styles";
        /// <summary>Side of the picture that is rendered and of the saved icon.</summary>
        const int Big = 1024, Small = 256;

        [MenuItem("TD/Rebuild Art/Icons")]
        public static void BuildIcons() => BuildIcons("");

        /// <summary>Renders the icons whose id starts with the prefix. An empty prefix also removes icons that left the list.</summary>
        public static int BuildIcons(string prefix)
        {
            ModelLibrary lib = Library();
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.fog = false;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.62f, 0.7f, 0.86f);
            RenderSettings.ambientEquatorColor = new Color(0.5f, 0.5f, 0.6f);
            RenderSettings.ambientGroundColor = new Color(0.36f, 0.3f, 0.34f);
            Sun(new Vector3(42, 28, 0), new Color(1, 0.95f, 0.86f), 2.1f, true);
            Sun(new Vector3(-12, 215, 0), new Color(0.5f, 0.72f, 1), 1.5f, false);
            var cam = new GameObject("Icon camera").AddComponent<Camera>();
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 60;
            cam.transform.position = new Vector3(0, 0, -30);

            Directory.CreateDirectory(Icons);
            var kept = new HashSet<string>();
            var icons = new List<ModelLibrary.Icon>();
            int made = 0;
            foreach (IconShot shot in IconArt.All())
            {
                string path = $"{Icons}/{shot.id.Replace('/', '_')}.png";
                kept.Add(Path.GetFileName(path));
                if (shot.id.StartsWith(prefix))
                {
                    File.WriteAllBytes(path, Render(cam, lib, shot));
                    AssetDatabase.ImportAsset(path);
                    Import(path);
                    made++;
                }
                icons.Add(new ModelLibrary.Icon { id = shot.id, texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path) });
            }
            // Pictures of the store styles are shots of the game itself.
            Directory.CreateDirectory(StylePics);
            AssetDatabase.Refresh();
            foreach (string file in Directory.GetFiles(StylePics, "*.png"))
            {
                string path = $"{StylePics}/{Path.GetFileName(file)}";
                Import(path);
                icons.Add(new ModelLibrary.Icon { id = "theme/" + Path.GetFileNameWithoutExtension(file), texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path) });
            }
            foreach (string file in Directory.GetFiles(Icons, "*.png"))
                if (!kept.Contains(Path.GetFileName(file))) AssetDatabase.DeleteAsset($"{Icons}/{Path.GetFileName(file)}");
            // A new scene unloads assets that nothing uses, so the library is loaded again.
            lib = Library();
            lib.icons = icons.ToArray();
            EditorUtility.SetDirty(lib);
            AssetDatabase.SaveAssets();
            return made;
        }

        static void Sun(Vector3 turn, Color color, float power, bool shadows)
        {
            var l = new GameObject("Sun").AddComponent<Light>();
            l.type = LightType.Directional;
            l.color = color;
            l.intensity = power;
            l.shadows = shadows ? LightShadows.Soft : LightShadows.None;
            l.transform.rotation = Quaternion.Euler(turn);
        }

        static void Import(string path)
        {
            var i = (TextureImporter)AssetImporter.GetAtPath(path);
            i.textureType = TextureImporterType.Default;
            i.alphaIsTransparency = true;
            i.mipmapEnabled = true;
            i.wrapMode = TextureWrapMode.Clamp;
            i.maxTextureSize = Small;
            i.textureCompression = TextureImporterCompression.CompressedHQ;
            i.SaveAndReimport();
        }

        static byte[] Render(Camera cam, ModelLibrary lib, IconShot shot)
        {
            var root = new GameObject("Shot").transform;
            var trash = new List<Object>();
            foreach (IconShot.Thing t in shot.things) Place(lib, t, root);
            if (shot.draw != null)
            {
                var s = new Sculpt();
                shot.draw(s);
                if (s.VertexCount > 0)
                {
                    var g = new GameObject("Drawn");
                    g.transform.SetParent(root, false);
                    Mesh mesh = s.ToMesh("Drawn");
                    trash.Add(mesh);
                    g.AddComponent<MeshFilter>().sharedMesh = mesh;
                    g.AddComponent<MeshRenderer>().sharedMaterials = s.HasSolid && s.HasGlass ? new[] { lib.world, lib.glass } : new[] { s.HasGlass ? lib.glass : lib.world };
                }
            }

            root.rotation = Quaternion.Euler(0, 0, shot.roll);
            Color[] pixels;
            if (shot.frame > 0)
            {
                Aim(cam, shot.center, shot.frame * 0.5f);
                pixels = Shoot(cam);
            }
            else
            {
                // The first picture finds the real borders, the second one fills the frame.
                var b = new Bounds();
                bool any = false;
                foreach (Renderer r in root.GetComponentsInChildren<Renderer>())
                {
                    if (any) b.Encapsulate(r.bounds); else b = r.bounds;
                    any = true;
                }
                float half = Mathf.Max(b.extents.x, b.extents.y) * 1.1f + 0.02f;
                Aim(cam, b.center, half);
                pixels = Shoot(cam);
                int x0 = Big, x1 = 0, y0 = Big, y1 = 0;
                for (int i = 0; i < pixels.Length; i++)
                    if (pixels[i].a > 0.05f)
                    {
                        int x = i % Big, y = i / Big;
                        x0 = Mathf.Min(x0, x); x1 = Mathf.Max(x1, x); y0 = Mathf.Min(y0, y); y1 = Mathf.Max(y1, y);
                    }
                Vector2 middle = new Vector2(x0 + x1 + 1, y0 + y1 + 1) / Big - Vector2.one;
                Aim(cam, (Vector2)b.center + middle * half, half * Mathf.Max(x1 - x0, y1 - y0) / Big * 1.12f);
                pixels = Shoot(cam);
            }
            byte[] png = Finish(pixels, shot);
            Object.DestroyImmediate(root.gameObject);
            foreach (Object o in trash) Object.DestroyImmediate(o);
            return png;
        }

        static void Place(ModelLibrary lib, IconShot.Thing t, Transform root)
        {
            Transform g = lib.Make(t.model, root);
            g.localPosition = t.at;
            g.localRotation = Quaternion.Euler(t.turn);
            g.localScale = Vector3.one * t.scale;
            if (t.arms == Vector3.zero && t.wear == null) return;
            Transform Bone(string name)
            {
                foreach (Transform c in g.GetComponentsInChildren<Transform>()) if (c.name == name) return c;
                return g;
            }
            foreach (int k in new[] { -1, 1 })
            {
                string side = k < 0 ? "L" : "R";
                Bone("Arm" + side).localRotation = Quaternion.Euler(-t.arms.x, 0, k * t.arms.y);
                Bone("Fore" + side).localRotation = Quaternion.Euler(-t.arms.z, 0, 0);
            }
            if (t.wear == null) return;
            Transform suit = lib.Make(t.wear, root);
            while (suit.childCount > 0)
            {
                Transform part = suit.GetChild(0);
                part.SetParent(Bone(part.name), false);
            }
        }

        static void Aim(Camera cam, Vector2 center, float half)
        {
            cam.transform.position = new Vector3(center.x, center.y, -30);
            cam.orthographicSize = half;
        }

        /// <summary>Two pictures, on black and on white: their difference is the honest alpha of glass and light. Linear premultiplied colors.</summary>
        static Color[] Shoot(Camera cam)
        {
            Color[] black = Picture(cam, Color.black), white = Picture(cam, Color.white);
            for (int i = 0; i < black.Length; i++)
            {
                Color b = black[i], w = white[i];
                b.a = Mathf.Clamp01(1 - ((w.r - b.r) + (w.g - b.g) + (w.b - b.b)) / 3);
                black[i] = b;
            }
            return black;
        }

        static Color[] Picture(Camera cam, Color back)
        {
            var rt = new RenderTexture(Big, Big, 24, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear) { antiAliasing = 1 };
            cam.backgroundColor = back;
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            var t = new Texture2D(Big, Big, TextureFormat.RGBAFloat, false, true);
            t.ReadPixels(new Rect(0, 0, Big, Big), 0, 0);
            Color[] pixels = t.GetPixels();
            RenderTexture.active = null;
            cam.targetTexture = null;
            Object.DestroyImmediate(t);
            Object.DestroyImmediate(rt);
            return pixels;
        }

        /// <summary>Shrinks the picture, then adds a dark sticker outline and a soft light behind it.</summary>
        static byte[] Finish(Color[] big, IconShot shot)
        {
            const int k = Big / Small, n = Small;
            var c = new Color[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    Color sum = default;
                    for (int j = 0; j < k; j++) for (int i = 0; i < k; i++) sum += big[(y * k + j) * Big + x * k + i];
                    c[y * n + x] = sum / (k * k);
                }
            var alpha = new float[n * n];
            for (int i = 0; i < alpha.Length; i++) alpha[i] = c[i].a;
            float[] line = Dilate(alpha, n, 3.4f), light = Blur(Dilate(alpha, n, 5), n, 9);
            var result = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var o = new Color[n * n];
            Color ink = new Color(0.012f, 0.014f, 0.03f), aura = shot.aura.linear;
            for (int i = 0; i < o.Length; i++)
            {
                // Bright glow keeps its hue instead of turning white.
                Color p = c[i];
                float peak = Mathf.Max(p.r, Mathf.Max(p.g, p.b));
                if (peak > 0.85f) p *= Mathf.Lerp(1, (0.85f + (1 - Mathf.Exp(-(peak - 0.85f) * 1.2f)) * 0.3f) / peak, 1);
                float a = c[i].a, l = line[i] * (1 - a), g = light[i] * 0.55f * shot.aura.a * (1 - a) * (1 - l);
                float all = a + l + g;
                if (all < 0.002f) { o[i] = new Color(aura.r, aura.g, aura.b, 0).gamma; continue; }
                Color q = new Color(p.r + ink.r * l + aura.r * g, p.g + ink.g * l + aura.g * g, p.b + ink.b * l + aura.b * g) / all;
                q.a = 1;
                q = q.gamma;
                q.a = Mathf.Clamp01(all);
                o[i] = q;
            }
            result.SetPixels(o);
            byte[] png = result.EncodeToPNG();
            Object.DestroyImmediate(result);
            return png;
        }

        static float[] Dilate(float[] a, int n, float r)
        {
            var o = new float[a.Length];
            int m = Mathf.CeilToInt(r);
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float best = 0;
                    for (int j = -m; j <= m; j++)
                        for (int i = -m; i <= m; i++)
                        {
                            int u = x + i, v = y + j;
                            if (u < 0 || v < 0 || u >= n || v >= n) continue;
                            float near = Mathf.Clamp01(r + 0.5f - Mathf.Sqrt(i * i + j * j));
                            best = Mathf.Max(best, a[v * n + u] * near);
                        }
                    o[y * n + x] = best;
                }
            return o;
        }

        static float[] Blur(float[] a, int n, int r)
        {
            for (int pass = 0; pass < 4; pass++)
            {
                var o = new float[a.Length];
                bool wide = pass % 2 == 0;
                for (int y = 0; y < n; y++)
                    for (int x = 0; x < n; x++)
                    {
                        float sum = 0;
                        for (int i = -r / 2; i <= r / 2; i++)
                        {
                            int u = wide ? x + i : x, v = wide ? y : y + i;
                            if (u >= 0 && v >= 0 && u < n && v < n) sum += a[v * n + u];
                        }
                        o[y * n + x] = sum / (r / 2 * 2 + 1);
                    }
                a = o;
            }
            return a;
        }
    }
}
