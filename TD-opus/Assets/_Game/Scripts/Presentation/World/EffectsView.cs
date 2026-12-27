using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Rendering;
using Random = UnityEngine.Random;

namespace TD.Presentation
{
    /// <summary>How a particle stands in the world: looks at the camera, lies on the floor, stretches along its way.</summary>
    public enum FxPose : byte { Face, Floor, Stretch }

    /// <summary>One particle. Size goes from <see cref="size"/> to <see cref="grow"/>, alpha fades out at the end of life.</summary>
    public struct Bit
    {
        public Vector3 pos, vel;
        public Color color;
        public float size, grow, life, age, delay, angle, spin, gravity, drag, fadeIn;
        /// <summary>From -0.4 to 0.4, makes every drawing different.</summary>
        public float seed;
        public FxShape shape;
        public FxPose pose;
        public bool add;
    }

    /// <summary>
    /// All short-lived and flat things of a match in three meshes: glowing sprites, smoky sprites and solid chunks.
    /// Particles live on their own. Shapes drawn with Now, Beam, Zone and Bar live for one frame and are drawn again by their owners.
    /// </summary>
    public sealed class EffectsView
    {
        const int MaxBits = 1500, MaxQuads = 2600, MaxChunks = 260, LightCount = 5;
        /// <summary>Drawn shapes change like frames of a cartoon, not smoothly.</summary>
        const float DrawnFps = 24, PuffFps = 13;
        /// <summary>Great blows are rare, or the picture would only blink.</summary>
        const float ImpactPause = 0.55f, ImpactHold = 0.055f, ImpactSwap = 0.045f;
        /// <summary>Above this number small blows are drawn with less.</summary>
        const int Crowded = 700;
        static readonly int impactId = Shader.PropertyToID("_Impact"), impactColorId = Shader.PropertyToID("_ImpactColor");

        [StructLayout(LayoutKind.Sequential)]
        struct Vertex { public Vector3 p; public Vector4 c; public Vector4 uv; }

        [StructLayout(LayoutKind.Sequential)]
        struct ChunkVertex { public Vector3 p, n; public Vector4 c; public Vector4 look; }

        struct Chunk { public Vector3 pos, vel, axis, size; public Vector4 color; public float angle, spin, age, life; }

        /// <summary>One draw call of quads.</summary>
        sealed class Sheet
        {
            public readonly Vertex[] v = new Vertex[MaxQuads * 4];
            public readonly Mesh mesh = new Mesh { name = "Effects" };
            public int count;

            public Sheet(Transform parent, string name, Material m)
            {
                var g = new GameObject(name);
                g.transform.SetParent(parent, false);
                mesh.MarkDynamic();
                mesh.SetVertexBufferParams(MaxQuads * 4, new VertexAttributeDescriptor(VertexAttribute.Position), new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.Float32, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 4));
                var index = new ushort[MaxQuads * 6];
                for (int i = 0; i < MaxQuads; i++)
                {
                    int k = i * 6, q = i * 4;
                    index[k] = (ushort)q; index[k + 1] = (ushort)(q + 1); index[k + 2] = (ushort)(q + 2);
                    index[k + 3] = (ushort)q; index[k + 4] = (ushort)(q + 2); index[k + 5] = (ushort)(q + 3);
                }
                mesh.SetIndexBufferParams(index.Length, IndexFormat.UInt16);
                mesh.SetIndexBufferData(index, 0, 0, index.Length);
                Attach(g, mesh, m);
            }

            public void Quad(Vector3 c, Vector3 right, Vector3 up, Vector4 color, FxShape look, float age, float seed = 0)
            {
                float shape = (int)look + seed;
                if (count >= MaxQuads) return;
                int i = count++ * 4;
                v[i] = new Vertex { p = c - right - up, c = color, uv = new Vector4(0, 0, shape, age) };
                v[i + 1] = new Vertex { p = c - right + up, c = color, uv = new Vector4(0, 1, shape, age) };
                v[i + 2] = new Vertex { p = c + right + up, c = color, uv = new Vector4(1, 1, shape, age) };
                v[i + 3] = new Vertex { p = c + right - up, c = color, uv = new Vector4(1, 0, shape, age) };
            }

            public void Flush() => EffectsView.Flush(mesh, v, count * 4, count * 6);
        }

        sealed class Motion
        {
            public Transform t;
            public float age, life;
            public Action<Transform, float> step;
            public Action done;
        }

        sealed class Lamp { public Light light; public float age, life, power; }

        readonly List<Motion> motions = new List<Motion>();
        readonly Bit[] bits = new Bit[MaxBits];
        readonly Chunk[] chunks = new Chunk[MaxChunks];
        readonly ChunkVertex[] chunkVertices = new ChunkVertex[MaxChunks * 24];
        readonly Mesh chunkMesh = new Mesh { name = "Chunks" };
        readonly Sheet glow, soft;
        readonly Lamp[] lamps = new Lamp[LightCount];
        readonly Transform root;
        int bitCount, chunkCount, nextLamp;
        Bit spare;
        Vector3 camRight = Vector3.right, camUp = Vector3.up, camForward = Vector3.forward;
        Vector2 lampFocus;
        Vector3 impact;
        Color impactColor;
        int impactFrame;
        float impactLeft, lastImpact = -10;

        /// <summary>Sprites look at it.</summary>
        public Camera camera;

        public EffectsView(Transform parent, BlockFactory f)
        {
            root = BlockFactory.Group(parent, "Effects");
            soft = new Sheet(root, "Soft", f.library.fxBlend);
            glow = new Sheet(root, "Glow", f.library.fxAdd);
            BuildChunks(f.library.world);
            for (int i = 0; i < LightCount; i++)
            {
                var l = new GameObject("Flash").AddComponent<Light>();
                l.transform.SetParent(root, false);
                l.type = LightType.Point;
                l.enabled = false;
                lamps[i] = new Lamp { light = l };
            }
        }

        static void Attach(GameObject g, Mesh mesh, Material m)
        {
            mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 1000);
            g.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = g.AddComponent<MeshRenderer>();
            r.sharedMaterial = m;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = true;
        }

        static void Flush<T>(Mesh mesh, T[] v, int vertices, int indices) where T : struct
        {
            const MeshUpdateFlags quiet = MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontNotifyMeshUsers;
            if (vertices > 0) mesh.SetVertexBufferData(v, 0, 0, vertices, 0, quiet);
            mesh.subMeshCount = 1;
            mesh.SetSubMesh(0, new SubMeshDescriptor(0, indices), quiet);
        }

        public void Dispose()
        {
            UnityEngine.Object.Destroy(glow.mesh);
            UnityEngine.Object.Destroy(soft.mesh);
            UnityEngine.Object.Destroy(chunkMesh);
            Shader.SetGlobalVector(impactId, Vector4.zero);
        }

        /// <summary>Two drawn frames of flat color around a great blow. The first one holds the picture.</summary>
        public void Impact(Vector2 p, float radius, Color c)
        {
            if (Time.unscaledTime - lastImpact < ImpactPause) return;
            lastImpact = Time.unscaledTime;
            impact = new Vector3(p.x, p.y, radius);
            impactColor = c;
            impactFrame = 1;
            impactLeft = 0;
        }

        /// <summary>True while the first frame of a great blow stands still. Only the picture waits, the match goes on.</summary>
        public bool Held(float dt)
        {
            if (impactFrame != 1 || impactLeft <= 0) return false;
            impactLeft -= dt;
            return impactLeft > 0;
        }

        void DrawImpact(float dt)
        {
            if (impactFrame == 0) return;
            if (impactFrame == 1 && impactLeft == 0) impactLeft = ImpactHold;
            else if (impactFrame == 1) { impactFrame = 2; impactLeft = ImpactSwap; }
            else if ((impactLeft -= dt) <= 0) impactFrame = 0;
            Shader.SetGlobalColor(impactColorId, impactColor);
            Shader.SetGlobalVector(impactId, new Vector4(impact.x, impact.y, impact.z, impactFrame));
        }

        static Vector4 Paint(Color c)
        {
            Color l = c.linear;
            return new Vector4(l.r, l.g, l.b, c.a);
        }

        // ---- Particles

        /// <summary>Adds a particle and returns it, so the caller can set more fields.</summary>
        public ref Bit Add(FxShape shape, Vector3 pos, Color color, float size, float life, bool add = true)
        {
            if (bitCount >= MaxBits) return ref spare;
            ref Bit b = ref bits[bitCount++];
            b = new Bit { shape = shape, pos = pos, color = color, size = size, grow = size, life = life, add = add, seed = Random.Range(-0.4f, 0.4f) };
            return ref b;
        }

        /// <summary>Sparks in all directions.</summary>
        public void Sparks(Vector3 p, Color c, int count, float speed, float size = 0.09f, float life = 0.35f, Vector3 push = default)
        {
            for (int i = 0; i < count; i++)
            {
                ref Bit b = ref Add(FxShape.Streak, p, c * Random.Range(0.9f, 1.3f), size, life * Random.Range(0.6f, 1.2f));
                b.color.a = 1;
                b.vel = push + Random.onUnitSphere * speed * Random.Range(0.4f, 1.2f);
                b.vel.y = Mathf.Abs(b.vel.y) * 0.9f;
                b.add = false;
                b.pose = FxPose.Stretch;
                b.gravity = 9;
                b.drag = 1.5f;
                b.grow = size * 0.3f;
                b.fadeIn = -1;
            }
        }

        public bool Busy => bitCount > Crowded;

        /// <summary>Speed lines that run out of a blow. With a direction they keep to it within the spread in degrees.</summary>
        public void Spikes(Vector3 p, Color c, int count, float from, float to, Vector3 way = default, float spread = 180, float width = 0.1f, float life = 0.17f)
        {
            // Great ones stand closer to the camera, or the floor would cut them.
            Vector3 near = p - camForward * (0.55f + to * 0.45f);
            float first = way == default ? Random.value * 360 : Mathf.Atan2(Vector3.Dot(way, camUp), Vector3.Dot(way, camRight)) * Mathf.Rad2Deg;
            for (int i = 0; i < count; i++)
            {
                float a = (first + (count > 1 ? Mathf.Lerp(-spread, spread, (i + Random.Range(0.1f, 0.9f)) / count) : 0)) * Mathf.Deg2Rad;
                Vector3 d = camRight * Mathf.Cos(a) + camUp * Mathf.Sin(a);
                float end = Mathf.Lerp(from, to, Random.Range(0.55f, 1));
                ref Bit b = ref Add(FxShape.Spike, near + d * ((from + end) * 0.5f), c, width * Random.Range(0.7f, 1.3f) * 1.5f, life, false);
                b.vel = d * (end - from);
                b.pose = FxPose.Stretch;
                b.drag = -1;
                b.fadeIn = -1;
            }
        }

        /// <summary>A thin cut through a body, from one side to the other.</summary>
        public void Cut(Vector3 p, Color c, Vector3 way, float length, float width = 0.12f, float life = 0.17f)
        {
            Spikes(p, c, 1, 0, length, way, 0, width, life);
            Spikes(p, c, 1, 0, length, -way, 0, width, life);
        }

        /// <summary>Printed dots under a star. Square ones look like a broken screen.</summary>
        public void Dots(Vector3 p, Color c, float size, bool square = false, float life = 0.25f)
        {
            ref Bit b = ref Add(FxShape.Dots, p - camForward * (0.3f + size * 0.3f), c, size, life, false);
            b.grow = size * 1.25f;
            b.angle = Random.value * 90;
            b.fadeIn = -1;
            b.seed = Mathf.Abs(b.seed) * (square ? -1 : 1);
        }

        /// <summary>Square pieces of the picture that jump away.</summary>
        public void Shards(Vector3 p, Color c, int count, float speed, Vector3 push = default, float size = 0.13f)
        {
            for (int i = 0; i < count; i++)
            {
                ref Bit b = ref Add(FxShape.Shard, p, c, size * Random.Range(0.6f, 1.3f), Random.Range(0.22f, 0.45f), false);
                b.vel = push + Random.onUnitSphere * speed * Random.Range(0.5f, 1.2f);
                b.vel.y = Mathf.Abs(b.vel.y);
                b.gravity = 9;
                b.drag = 2.5f;
                b.grow = b.size * 0.4f;
                b.fadeIn = -1;
            }
        }

        /// <summary>A star of a hit: opens at once and is gone in a few frames.</summary>
        public void Burst(Vector3 p, Color c, float size, float life = 0.16f)
        {
            ref Bit b = ref Add(FxShape.Burst, p - camForward * (0.4f + size * 0.3f), c, size * 0.8f, life, false);
            b.grow = size;
            b.angle = Random.value * 360;
            b.fadeIn = -1;
        }

        /// <summary>Flat drops that fly and fall.</summary>
        public void Drops(Vector3 p, Color c, int count, float speed, Vector3 push = default, float size = 0.17f)
        {
            for (int i = 0; i < count; i++)
            {
                ref Bit b = ref Add(FxShape.Drop, p, c, size * Random.Range(0.6f, 1.2f), Random.Range(0.3f, 0.6f), false);
                b.vel = push + Random.insideUnitSphere * speed;
                b.gravity = 10;
                b.drag = 0.9f;
                b.grow = b.size * 0.4f;
                b.fadeIn = -1;
            }
        }

        /// <summary>A puff that opens and melts.</summary>
        public void Smoke(Vector3 p, Color c, int count, float spread, float size, float life = 0.8f, float rise = 0.6f)
        {
            for (int i = 0; i < count; i++)
            {
                Vector3 d = Random.insideUnitSphere;
                ref Bit b = ref Add(FxShape.Smoke, p + d * (spread * 0.35f), c, size * Random.Range(0.6f, 1), life * Random.Range(0.7f, 1.2f), false);
                b.vel = d * (spread * 2) + Vector3.up * rise;
                b.drag = 3;
                b.grow = b.size * 1.9f;
                b.angle = Random.value * 360;
                b.spin = Random.Range(-40f, 40f);
                b.fadeIn = -2;
            }
        }

        public void Fire(Vector3 p, int count, float spread, float size, float life = 0.45f)
        {
            for (int i = 0; i < count; i++)
            {
                Vector3 d = Random.insideUnitSphere * spread;
                ref Bit b = ref Add(FxShape.Flame, p + d, Color.Lerp(new Color(1.3f, 0.36f, 0.08f), new Color(1.5f, 0.75f, 0.12f), Random.value), size * Random.Range(0.6f, 1.1f), life * Random.Range(0.6f, 1.2f), false);
                b.vel = d * 2 + Vector3.up * Random.Range(0.8f, 2.2f);
                b.drag = 2;
                b.grow = size * 0.25f;
                b.color.a = 1;
                b.fadeIn = -2;
            }
        }

        /// <summary>Solid pieces that fall and bounce.</summary>
        public void Chunks(Vector3 p, Color c, int count, float size, float speed = 3, Vector3 push = default)
        {
            for (int i = 0; i < count && chunkCount < MaxChunks; i++)
            {
                Vector3 v = Random.insideUnitSphere * speed + push;
                v.y = Mathf.Abs(v.y) + speed * 0.6f;
                Vector4 paint = Paint(Color.Lerp(c, c * 0.55f, Random.value));
                paint.w = 0;
                chunks[chunkCount++] = new Chunk
                {
                    pos = p + Random.insideUnitSphere * 0.2f,
                    vel = v,
                    axis = Random.onUnitSphere,
                    size = new Vector3(Random.Range(0.5f, 1), Random.Range(0.3f, 0.8f), Random.Range(0.5f, 1)) * size,
                    color = paint,
                    spin = Random.Range(-700f, 700f),
                    life = Random.Range(0.6f, 1.2f)
                };
            }
        }

        /// <summary>A ring that runs over the floor.</summary>
        public void Ring(Vector2 p, float radius, Color c, float life = 0.4f, float from = 0.15f)
        {
            ref Bit b = ref Add(FxShape.Wave, BlockFactory.At(p, 0.07f), c, radius * 2 * from, life, false);
            b.grow = radius * 2;
            b.pose = FxPose.Floor;
            b.angle = Random.value * 360;
            b.fadeIn = -1;
        }

        public void Glow(Vector3 p, Color c, float size, float life = 0.12f, FxShape shape = FxShape.Dot)
        {
            ref Bit b = ref Add(shape, p, c, size, life);
            b.grow = size * 0.5f;
        }

        /// <summary>A short light on the things around.</summary>
        public void Flash(Vector3 p, Color c, float range, float power, float life = 0.18f)
        {
            Lamp l = lamps[nextLamp++ % LightCount];
            l.age = 0;
            l.life = life;
            l.power = power;
            l.light.transform.position = p;
            l.light.color = c;
            l.light.range = range;
            l.light.enabled = true;
        }

        /// <summary>The trace of a blade. Side is 1 for a swing from the right to the left.</summary>
        public void Slash(Vector2 p, Vector2 dir, float range, Color c, int side, float life = 0.25f, float teeth = 0.2f)
        {
            ref Bit b = ref Add(FxShape.Arc, BlockFactory.At(p, 0.95f), c, range * 2.1f * side, life, false);
            b.grow = b.size * 1.08f;
            b.pose = FxPose.Floor;
            b.angle = BlockFactory.Look(dir).eulerAngles.y;
            b.fadeIn = -1;
            b.seed = Mathf.Lerp(-0.4f, 0.4f, teeth);
        }

        public void Lightning(Vector3 a, Vector3 b, Color c, float width = 0.16f, float life = 0.16f)
        {
            // Few long breaks look sharper than many small ones.
            int n = Mathf.Clamp(Mathf.CeilToInt(Vector3.Distance(a, b) * 1.1f), 2, 8);
            for (int twig = 0; twig < 2; twig++)
            {
                Vector3 last = a;
                for (int i = 1; i <= n; i++)
                {
                    Vector3 next = Vector3.Lerp(a, b, (float)i / n) + (i < n ? Random.onUnitSphere * 0.34f : Vector3.zero);
                    Segment(last, next, c, width * (twig == 0 ? 1 : 0.5f), life * Random.Range(0.7f, 1.2f));
                    last = next;
                }
            }
        }

        public void Segment(Vector3 a, Vector3 b, Color c, float width, float life)
        {
            ref Bit s = ref Add(FxShape.Beam, (a + b) * 0.5f, c, width, life, false);
            s.color.a = 1;
            s.grow = width * 0.5f;
            s.fadeIn = -1;
            s.pose = FxPose.Stretch;
            s.vel = b - a;
            s.drag = -1;
        }

        // ---- One frame shapes

        static Vector4 Hot(Color c) => Paint(c);

        public void Now(FxShape shape, Vector3 p, Color c, float size, bool add = true, float age = 0) =>
            (add ? glow : soft).Quad(p, camRight * (size * 0.5f), camUp * (size * 0.5f), Hot(c), shape, age);

        /// <summary>Lies on the floor. Yaw turns its +y towards the direction.</summary>
        public void Floor(FxShape shape, Vector3 p, Color c, float width, float length, float yaw = 0, bool add = true, float age = 0)
        {
            Quaternion q = Quaternion.Euler(0, yaw, 0);
            (add ? glow : soft).Quad(p, q * Vector3.right * (width * 0.5f), q * Vector3.forward * (length * 0.5f), Hot(c), shape, age);
        }

        /// <summary>A place that will be hit. Fill goes to 1 at the moment of the blow.</summary>
        public void Zone(Vector2 p, float radius, Color c, float fill) => Floor(FxShape.Danger, BlockFactory.At(p, 0.06f), c, radius * 2, radius * 2, 0, true, Mathf.Clamp01(fill));

        /// <summary>A lane that will be hit.</summary>
        public void Lane(Vector2 from, Vector2 to, float width, Color c, float fill)
        {
            Vector2 d = to - from;
            float len = d.magnitude, yaw = Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg;
            Color dim = c;
            dim.a *= 0.28f;
            Floor(FxShape.Plain, BlockFactory.At((from + to) * 0.5f, 0.06f), dim, width, len, yaw);
            Floor(FxShape.Plain, BlockFactory.At(from + d * (fill * 0.5f), 0.065f), dim, width, len * fill, yaw);
            for (int i = 0; i < 4; i++)
                Floor(FxShape.Streak, BlockFactory.At(from + d * ((i + Mathf.Repeat(Time.time * 1.6f, 1)) / 4), 0.07f), c, width * 1.1f, 0.35f, yaw);
        }

        public void Beam(Vector3 a, Vector3 b, Color c, float width, bool add = true)
        {
            Vector3 d = b - a;
            Vector3 side = Vector3.Cross(d, camForward).normalized * (width * 0.5f);
            (add ? glow : soft).Quad((a + b) * 0.5f, side, d * 0.5f, Hot(c), FxShape.Beam, 0);
        }

        /// <summary>A health bar with a dark edge.</summary>
        public void Bar(Vector3 p, float width, float share, Color c, float height = 0.1f)
        {
            share = Mathf.Clamp01(share);
            Vector3 near = p - camForward * 0.4f;
            soft.Quad(near, camRight * (width * 0.5f + 0.035f), camUp * (height * 0.5f + 0.035f), new Vector4(0.004f, 0.005f, 0.01f, 0.85f), FxShape.Plain, 0);
            if (share <= 0) return;
            soft.Quad(near - camRight * (width * (1 - share) * 0.5f), camRight * (width * share * 0.5f), camUp * (height * 0.5f), Paint(c), FxShape.Plain, 0);
            Color light = Color.Lerp(c, Color.white, 0.45f);
            light.a = 0.55f;
            soft.Quad(near - camRight * (width * (1 - share) * 0.5f) + camUp * (height * 0.25f), camRight * (width * share * 0.5f), camUp * (height * 0.16f), Paint(light), FxShape.Plain, 0);
        }

        // ---- Moving objects

        /// <summary>Animates t from 0 to 1 and destroys it unless a done action takes it over.</summary>
        public void Run(Transform t, float life, Action<Transform, float> step, Action done = null)
        {
            step(t, 0);
            motions.Add(new Motion { t = t, life = life, step = step, done = done });
        }

        // ---- Frame

        /// <summary>Moves everything that lives. One frame shapes are drawn after it and before <see cref="Flush()"/>.</summary>
        public void Update(float dt)
        {
            glow.count = soft.count = 0;
            DrawImpact(dt);
            if (camera != null)
            {
                camRight = camera.transform.right;
                camUp = camera.transform.up;
                camForward = camera.transform.forward;
            }
            for (int i = motions.Count - 1; i >= 0; i--)
            {
                Motion m = motions[i];
                m.age += dt;
                if (m.t != null) m.step(m.t, Mathf.Clamp01(m.age / m.life));
                if (m.age < m.life) continue;
                motions.RemoveAt(i);
                if (m.done != null) m.done();
                else if (m.t != null) UnityEngine.Object.Destroy(m.t.gameObject);
            }
            for (int i = bitCount - 1; i >= 0; i--)
            {
                ref Bit b = ref bits[i];
                if (b.delay > 0) { b.delay -= dt; continue; }
                b.age += dt;
                if (b.age >= b.life) { b = bits[--bitCount]; continue; }
                // Drawn things jump from frame to frame.
                float step = b.fadeIn == -1 ? (Mathf.Floor(b.age * DrawnFps) - Mathf.Floor((b.age - dt) * DrawnFps)) / DrawnFps : dt;
                if (b.drag >= 0 && step > 0)
                {
                    b.vel *= Mathf.Exp(-b.drag * step);
                    b.vel.y -= b.gravity * step;
                    b.pos += b.vel * step;
                    if (b.gravity > 0 && b.pos.y < 0.03f) { b.pos.y = 0.03f; b.vel.y *= -0.3f; }
                }
                b.angle += b.spin * dt;
                Draw(in b);
            }
            foreach (Lamp l in lamps)
            {
                if (!l.light.enabled) continue;
                l.age += dt;
                float k = 1 - l.age / l.life;
                l.light.enabled = k > 0;
                l.light.intensity = l.power * k * k;
            }
            MoveChunks(dt);
        }

        void Draw(in Bit b)
        {
            float k = b.age / b.life;
            if (b.fadeIn < 0)
            {
                float frames = Mathf.Max(3, Mathf.Round(b.life * (b.fadeIn == -1 ? DrawnFps : PuffFps)));
                k = Mathf.Floor(k * frames) / frames;
            }
            float size = Mathf.Lerp(b.size, b.grow, 1 - (1 - k) * (1 - k)) * 0.5f;
            Vector4 c = Paint(b.color);
            // A negative fade means the shape ends itself by age: -1 in quick drawn frames, -2 in slower ones.
            if (b.fadeIn >= 0) c.w *= Mathf.Min(1, (1 - k) * 1.8f) * (b.fadeIn > 0 ? Mathf.Clamp01(k / b.fadeIn) : 1);
            Sheet s = b.add ? glow : soft;
            Vector3 right, up;
            switch (b.pose)
            {
                case FxPose.Floor:
                    Quaternion q = Quaternion.Euler(0, b.angle, 0);
                    right = q * Vector3.right * size;
                    up = q * Vector3.forward * Mathf.Abs(size);
                    break;
                case FxPose.Stretch:
                    // A segment keeps its length in the velocity, a spark is as long as it is fast.
                    up = b.drag < 0 ? b.vel * 0.5f : b.vel * 0.045f + b.vel.normalized * size;
                    right = Vector3.Cross(up, camForward).normalized * size;
                    break;
                default:
                    float a = b.angle * Mathf.Deg2Rad, cos = Mathf.Cos(a) * size, sin = Mathf.Sin(a) * size;
                    right = camRight * cos + camUp * sin;
                    up = camUp * cos - camRight * sin;
                    break;
            }
            s.Quad(b.pos, right, up, c, b.shape, k, b.seed);
        }

        public void Flush()
        {
            glow.Flush();
            soft.Flush();
        }

        // ---- Chunks

        static readonly Vector3[] faces = { Vector3.up, Vector3.down, Vector3.left, Vector3.right, Vector3.forward, Vector3.back };

        void BuildChunks(Material m)
        {
            var g = new GameObject("Chunks");
            g.transform.SetParent(root, false);
            chunkMesh.MarkDynamic();
            chunkMesh.SetVertexBufferParams(chunkVertices.Length, new VertexAttributeDescriptor(VertexAttribute.Position), new VertexAttributeDescriptor(VertexAttribute.Normal), new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.Float32, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 4));
            var index = new ushort[MaxChunks * 36];
            for (int i = 0; i < MaxChunks * 6; i++)
            {
                int k = i * 6, q = i * 4;
                index[k] = (ushort)q; index[k + 1] = (ushort)(q + 1); index[k + 2] = (ushort)(q + 2);
                index[k + 3] = (ushort)q; index[k + 4] = (ushort)(q + 2); index[k + 5] = (ushort)(q + 3);
            }
            chunkMesh.SetIndexBufferParams(index.Length, IndexFormat.UInt16);
            chunkMesh.SetIndexBufferData(index, 0, 0, index.Length);
            Attach(g, chunkMesh, m);
        }

        void MoveChunks(float dt)
        {
            int v = 0;
            for (int i = chunkCount - 1; i >= 0; i--)
            {
                ref Chunk c = ref chunks[i];
                c.age += dt;
                if (c.age >= c.life) { c = chunks[--chunkCount]; continue; }
                c.vel.y -= 13 * dt;
                c.pos += c.vel * dt;
                c.angle += c.spin * dt;
                if (c.pos.y < c.size.y * 0.5f && c.vel.y < 0)
                {
                    c.pos.y = c.size.y * 0.5f;
                    c.vel = new Vector3(c.vel.x * 0.55f, c.vel.y * -0.35f, c.vel.z * 0.55f);
                    c.spin *= 0.4f;
                }
            }
            for (int i = 0; i < chunkCount; i++)
            {
                ref Chunk c = ref chunks[i];
                Quaternion q = Quaternion.AngleAxis(c.angle, c.axis);
                Vector3 half = c.size * (0.5f * Mathf.Min(1, (c.life - c.age) * 4));
                foreach (Vector3 n in faces)
                {
                    Vector3 a = new Vector3(n.y, n.z, n.x), b = Vector3.Cross(a, n), wn = q * n;
                    for (int k = 0; k < 4; k++)
                    {
                        float x = k == 0 || k == 3 ? -1 : 1, y = k < 2 ? -1 : 1;
                        chunkVertices[v++] = new ChunkVertex { p = c.pos + q * Vector3.Scale(n + a * y + b * x, half), n = wn, c = c.color, look = new Vector4(0.2f, 0, 0, 0) };
                    }
                }
            }
            Flush(chunkMesh, chunkVertices, v, v / 4 * 6);
        }
    }
}
