using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace TD.Editor
{
    /// <summary>
    /// Handmade modelling in code: beveled boxes, lathes, lofts, extruded shapes and stroke letters painted per vertex.
    /// The results are saved as meshes, so the game itself only loads them.
    /// </summary>
    public sealed class Sculpt
    {
        /// <summary>A cross-section of a loft: an ellipse with bone weights.</summary>
        public struct Ring
        {
            public Vector3 center;
            public Vector2 radii;
            public int bone, other;
            /// <summary>Share of the other bone.</summary>
            public float blend;
            public Color? color;

            public Ring(float x, float y, float z, float rx, float rz, int bone = 0, int other = 0, float blend = 0, Color? color = null)
            {
                center = new Vector3(x, y, z);
                radii = new Vector2(rx, rz);
                this.bone = bone;
                this.other = other;
                this.blend = blend;
                this.color = color;
            }
        }

        readonly List<Vector3> pos = new List<Vector3>();
        readonly List<Vector3> normals = new List<Vector3>();
        readonly List<Color> colors = new List<Color>();
        readonly List<Vector4> look = new List<Vector4>();
        readonly List<BoneWeight> weights = new List<BoneWeight>();
        readonly List<int> solid = new List<int>(), glass = new List<int>();
        readonly Stack<Matrix4x4> stack = new Stack<Matrix4x4>();
        Matrix4x4 m = Matrix4x4.identity, normalMatrix = Matrix4x4.identity;
        Color paint = Color.white;
        Vector4 paintLook = new Vector4(0.2f, 0, 0, 0);
        bool isGlass;
        int faces;

        /// <summary>Bone of everything built from now on.</summary>
        public int bone;
        /// <summary>Tiny difference of brightness between faces, like a brush would leave.</summary>
        public float jitter = 0.05f;

        public int VertexCount => pos.Count;

        // ---- Brush

        // Vertex colors are not converted by the engine, so the palette is written in sRGB and stored linear.
        static Color Linear(Color c, float a)
        {
            c = c.linear;
            c.a = a;
            return c;
        }

        public Sculpt Paint(Color c, float gloss = 0.2f, float metal = 0)
        {
            paint = Linear(c, 0);
            paintLook = new Vector4(gloss, metal, 0, 0);
            isGlass = false;
            return this;
        }

        /// <summary>Emissive paint. Pulse 1 makes it blink like an old tube.</summary>
        public Sculpt Glow(Color c, float amount = 1, float pulse = 0)
        {
            paint = Linear(c, amount);
            paintLook = new Vector4(0.3f, 0, pulse, 0);
            isGlass = false;
            return this;
        }

        /// <summary>Paint that moves in the wind.</summary>
        public Sculpt Leaf(Color c, float sway = 1)
        {
            paint = Linear(c, 0);
            paintLook = new Vector4(0.15f, 0, 0, sway);
            isGlass = false;
            return this;
        }

        public Sculpt Glass(Color c, float opacity = 0.3f, float glow = 0, float scan = 0)
        {
            paint = Linear(c, opacity);
            paintLook = new Vector4(0.8f, glow, 0, scan);
            isGlass = true;
            return this;
        }

        // ---- Transform stack

        public Sculpt Push(Vector3 at, Vector3 euler = default, float scale = 1) => Push(Matrix4x4.TRS(at, Quaternion.Euler(euler), Vector3.one * scale));

        public Sculpt Push(Matrix4x4 local)
        {
            stack.Push(m);
            SetMatrix(m * local);
            return this;
        }

        public Sculpt Pop()
        {
            SetMatrix(stack.Pop());
            return this;
        }

        void SetMatrix(Matrix4x4 value)
        {
            m = value;
            normalMatrix = value.inverse.transpose;
        }

        /// <summary>Builds the same thing twice, the second one mirrored along x.</summary>
        public Sculpt Mirror(Action<float> build)
        {
            build(1);
            build(-1);
            return this;
        }

        // ---- Raw faces

        int Add(Vector3 p, Vector3 n, Color c, BoneWeight w)
        {
            // Vector3.normalized gives zero for the normals of tiny bevels, and the shader turns zero into white squares.
            n = normalMatrix.MultiplyVector(n);
            float length = n.magnitude;
            pos.Add(m.MultiplyPoint3x4(p));
            normals.Add(length > 0 ? n / length : Vector3.up);
            colors.Add(c);
            look.Add(paintLook);
            weights.Add(w);
            return pos.Count - 1;
        }

        BoneWeight Weight() => new BoneWeight { boneIndex0 = bone, weight0 = 1 };

        Color Shade()
        {
            faces++;
            float k = 1 + (Mathf.Repeat(Mathf.Sin(faces * 78.233f) * 43758.55f, 1) - 0.5f) * 2 * jitter;
            return isGlass ? paint : new Color(paint.r * k, paint.g * k, paint.b * k, paint.a);
        }

        void Triangle(int a, int b, int c)
        {
            List<int> tris = isGlass ? glass : solid;
            Vector3 face = Vector3.Cross(pos[b] - pos[a], pos[c] - pos[a]);
            if (face.sqrMagnitude < 1e-14f) return;
            bool front = Vector3.Dot(face, normals[a] + normals[b] + normals[c]) >= 0;
            tris.Add(a);
            tris.Add(front ? b : c);
            tris.Add(front ? c : b);
        }

        /// <summary>Flat convex polygon that looks away from the inside point.</summary>
        public Sculpt Face(Vector3 inside, params Vector3[] p)
        {
            Vector3 n = Vector3.zero, center = Vector3.zero;
            for (int i = 0; i < p.Length; i++)
            {
                n += Vector3.Cross(p[i] - p[0], p[(i + 1) % p.Length] - p[0]);
                center += p[i] / p.Length;
            }
            if (Vector3.Dot(n, center - inside) < 0) n = -n;
            Color c = Shade();
            int first = pos.Count;
            foreach (Vector3 v in p) Add(v, n, c, Weight());
            for (int i = 1; i < p.Length - 1; i++) Triangle(first, first + i, first + i + 1);
            return this;
        }

        /// <summary>Triangles of a ready model. The colors are already linear, alpha is the glow.</summary>
        public Sculpt Raw(Vector3[] p, Vector3[] n, Color[] c, BoneWeight[] w, int[] tris)
        {
            isGlass = false;
            int first = pos.Count;
            for (int i = 0; i < p.Length; i++)
            {
                paintLook = new Vector4(c[i].a > 0 ? 0.3f : 0.2f, 0, 0, 0);
                Add(p[i], n[i], c[i], w[i]);
            }
            for (int i = 0; i + 2 < tris.Length; i += 3) Triangle(first + tris[i], first + tris[i + 1], first + tris[i + 2]);
            return this;
        }

        // ---- Boxes

        /// <summary>Box by its center. A bevel catches light on the edges, zero gives the cheapest box.</summary>
        public Sculpt Box(Vector3 c, Vector3 size, float bevel = -1)
        {
            Vector3 h = size * 0.5f;
            if (bevel < 0) bevel = 0.025f;
            bevel = Mathf.Min(bevel, Mathf.Min(h.x, Mathf.Min(h.y, h.z)) * 0.7f);
            Vector3 P(int x, int y, int z, int full) => c + new Vector3(
                x * (h.x - (full == 0 ? 0 : bevel)), y * (h.y - (full == 1 ? 0 : bevel)), z * (h.z - (full == 2 ? 0 : bevel)));
            for (int s = -1; s <= 1; s += 2)
            {
                Face(c, P(s, -1, -1, 0), P(s, -1, 1, 0), P(s, 1, 1, 0), P(s, 1, -1, 0));
                Face(c, P(-1, s, -1, 1), P(-1, s, 1, 1), P(1, s, 1, 1), P(1, s, -1, 1));
                Face(c, P(-1, -1, s, 2), P(-1, 1, s, 2), P(1, 1, s, 2), P(1, -1, s, 2));
            }
            if (bevel < 1e-4f) return this;
            for (int a = -1; a <= 1; a += 2)
                for (int b = -1; b <= 1; b += 2)
                {
                    Face(c, P(a, b, -1, 0), P(a, b, 1, 0), P(a, b, 1, 1), P(a, b, -1, 1));
                    Face(c, P(a, -1, b, 0), P(a, 1, b, 0), P(a, 1, b, 2), P(a, -1, b, 2));
                    Face(c, P(-1, a, b, 1), P(1, a, b, 1), P(1, a, b, 2), P(-1, a, b, 2));
                    for (int d = -1; d <= 1; d += 2) Face(c, P(a, b, d, 0), P(a, b, d, 1), P(a, b, d, 2));
                }
            return this;
        }

        public Sculpt Box(float x, float y, float z, float w, float h, float d, float bevel = -1) => Box(new Vector3(x, y, z), new Vector3(w, h, d), bevel);

        /// <summary>Box standing on y: comfortable for furniture and goods.</summary>
        public Sculpt Stand(float x, float y, float z, float w, float h, float d, float bevel = 0) => Box(new Vector3(x, y + h * 0.5f, z), new Vector3(w, h, d), bevel);

        /// <summary>Box with a smaller or bigger top.</summary>
        public Sculpt Wedge(Vector3 bottom, Vector2 low, Vector2 high, float height, Vector2 shift = default)
        {
            Vector3 top = bottom + new Vector3(shift.x, height, shift.y), inside = (bottom + top) * 0.5f;
            Vector3 L(int x, int z) => bottom + new Vector3(x * low.x * 0.5f, 0, z * low.y * 0.5f);
            Vector3 H(int x, int z) => top + new Vector3(x * high.x * 0.5f, 0, z * high.y * 0.5f);
            Face(inside, L(-1, -1), L(1, -1), L(1, 1), L(-1, 1));
            Face(inside, H(-1, -1), H(1, -1), H(1, 1), H(-1, 1));
            for (int s = -1; s <= 1; s += 2)
            {
                Face(inside, L(s, -1), L(s, 1), H(s, 1), H(s, -1));
                Face(inside, L(-1, s), L(1, s), H(1, s), H(-1, s));
            }
            return this;
        }

        // ---- Round shapes

        public Sculpt Tube(Vector3 a, Vector3 b, float ra, float rb = -1, int sides = 10, bool caps = true, bool flat = false)
        {
            if (rb < 0) rb = ra;
            Vector3 axis = (b - a).normalized;
            Vector3 u = Vector3.Cross(axis, Mathf.Abs(axis.y) < 0.9f ? Vector3.up : Vector3.right).normalized, v = Vector3.Cross(axis, u);
            Vector3 D(int i)
            {
                float t = i * Mathf.PI * 2 / sides;
                return u * Mathf.Cos(t) + v * Mathf.Sin(t);
            }
            Vector3 lean = axis * ((ra - rb) / Mathf.Max(0.001f, (b - a).magnitude));
            BoneWeight w = Weight();
            for (int i = 0; i < sides; i++)
            {
                Vector3 d0 = D(i), d1 = D(i + 1), n0 = d0 + lean, n1 = d1 + lean;
                if (flat) n0 = n1 = n0 + n1;
                Color c = flat ? Shade() : paint;
                int k = Add(a + d0 * ra, n0, c, w);
                Add(a + d1 * ra, n1, c, w);
                Add(b + d1 * rb, n1, c, w);
                Add(b + d0 * rb, n0, c, w);
                Triangle(k, k + 1, k + 2);
                Triangle(k, k + 2, k + 3);
            }
            if (!caps) return this;
            for (int end = 0; end < 2; end++)
            {
                float r = end == 0 ? ra : rb;
                if (r < 0.002f) continue;
                Color c = Shade();
                int first = pos.Count;
                for (int i = 0; i < sides; i++) Add((end == 0 ? a : b) + D(i) * r, end == 0 ? -axis : axis, c, w);
                for (int i = 1; i < sides - 1; i++) Triangle(first, first + i, first + i + 1);
            }
            return this;
        }

        /// <summary>Upright cylinder by its bottom.</summary>
        public Sculpt Can(float x, float y, float z, float r, float h, int sides = 8, float top = -1) =>
            Tube(new Vector3(x, y, z), new Vector3(x, y + h, z), r, top, sides);

        public Sculpt Ball(Vector3 c, Vector3 radii, int seg = 10, int rings = 6, float from = 0, float to = 1, bool flat = false)
        {
            Vector3 Dir(int i, int j)
            {
                float a = i * Mathf.PI * 2 / seg, b = Mathf.Lerp(from, to, j / (float)rings) * Mathf.PI;
                return new Vector3(Mathf.Cos(a) * Mathf.Sin(b), Mathf.Cos(b), Mathf.Sin(a) * Mathf.Sin(b));
            }
            Vector3 N(Vector3 d) => new Vector3(d.x / radii.x, d.y / radii.y, d.z / radii.z).normalized;
            BoneWeight w = Weight();
            for (int j = 0; j < rings; j++)
                for (int i = 0; i < seg; i++)
                {
                    Vector3 a = Dir(i, j), b = Dir(i + 1, j), e = Dir(i + 1, j + 1), d = Dir(i, j + 1);
                    Vector3 f = N(a + b + e + d);
                    Color col = flat ? Shade() : paint;
                    int k = Add(c + Vector3.Scale(a, radii), flat ? f : N(a), col, w);
                    Add(c + Vector3.Scale(b, radii), flat ? f : N(b), col, w);
                    Add(c + Vector3.Scale(e, radii), flat ? f : N(e), col, w);
                    Add(c + Vector3.Scale(d, radii), flat ? f : N(d), col, w);
                    Triangle(k, k + 1, k + 2);
                    Triangle(k, k + 2, k + 3);
                }
            return this;
        }

        public Sculpt Ball(float x, float y, float z, float r, int seg = 10, int rings = 6, bool flat = false) =>
            Ball(new Vector3(x, y, z), Vector3.one * r, seg, rings, 0, 1, flat);

        /// <summary>Turned shape around y: pairs of radius and height from the bottom up.</summary>
        public Sculpt Lathe(Vector3 c, int sides, params float[] profile)
        {
            BoneWeight w = Weight();
            for (int j = 0; j + 3 < profile.Length; j += 2)
            {
                float r0 = profile[j], y0 = profile[j + 1], r1 = profile[j + 2], y1 = profile[j + 3];
                Vector2 slope = new Vector2(y1 - y0, r0 - r1).normalized;
                for (int i = 0; i < sides; i++)
                {
                    float a = i * Mathf.PI * 2 / sides, b = (i + 1) * Mathf.PI * 2 / sides;
                    Vector3 d0 = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)), d1 = new Vector3(Mathf.Cos(b), 0, Mathf.Sin(b));
                    Vector3 up = Vector3.up * slope.y;
                    int k = Add(c + d0 * r0 + Vector3.up * y0, d0 * slope.x + up, paint, w);
                    Add(c + d1 * r0 + Vector3.up * y0, d1 * slope.x + up, paint, w);
                    Add(c + d1 * r1 + Vector3.up * y1, d1 * slope.x + up, paint, w);
                    Add(c + d0 * r1 + Vector3.up * y1, d0 * slope.x + up, paint, w);
                    Triangle(k, k + 1, k + 2);
                    Triangle(k, k + 2, k + 3);
                }
            }
            return this;
        }

        /// <summary>Ring in the xz plane, or an arc of it in degrees.</summary>
        public Sculpt Torus(Vector3 c, float radius, float r, int seg = 16, int sides = 6, float from = 0, float to = 360)
        {
            BoneWeight w = Weight();
            Vector3 Dir(int i) { float a = Mathf.Lerp(from, to, i / (float)seg) * Mathf.Deg2Rad; return new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)); }
            Vector3 N(Vector3 d, int j) { float a = j * Mathf.PI * 2 / sides; return d * Mathf.Cos(a) + Vector3.up * Mathf.Sin(a); }
            for (int i = 0; i < seg; i++)
                for (int j = 0; j < sides; j++)
                {
                    Vector3 d0 = Dir(i), d1 = Dir(i + 1);
                    int k = Add(c + d0 * radius + N(d0, j) * r, N(d0, j), paint, w);
                    Add(c + d1 * radius + N(d1, j) * r, N(d1, j), paint, w);
                    Add(c + d1 * radius + N(d1, j + 1) * r, N(d1, j + 1), paint, w);
                    Add(c + d0 * radius + N(d0, j + 1) * r, N(d0, j + 1), paint, w);
                    Triangle(k, k + 1, k + 2);
                    Triangle(k, k + 2, k + 3);
                }
            if (to - from < 359)
                for (int end = 0; end < 2; end++)
                {
                    Vector3 d = Dir(end == 0 ? 0 : seg);
                    var ring = new Vector3[sides];
                    for (int j = 0; j < sides; j++) ring[j] = c + d * radius + N(d, j) * r;
                    Face(c + Dir(seg / 2) * radius, ring);
                }
            return this;
        }

        /// <summary>Bent tube through points, rounded by a spline.</summary>
        public Sculpt Cable(float r, int steps, params Vector3[] p)
        {
            Vector3 At(int i) => p[Mathf.Clamp(i, 0, p.Length - 1)];
            Vector3 last = p[0];
            for (int i = 0; i < p.Length - 1; i++)
                for (int k = 1; k <= steps; k++)
                {
                    float t = k / (float)steps, t2 = t * t, t3 = t2 * t;
                    Vector3 a = At(i - 1), b = At(i), c = At(i + 1), d = At(i + 2);
                    Vector3 q = 0.5f * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t2 + (3 * b - a - 3 * c + d) * t3);
                    Tube(last, q + (q - last) * 0.08f, r, r, 6, k == 1 && i == 0 || k == steps && i == p.Length - 2);
                    last = q;
                }
            return this;
        }

        /// <summary>Organic body part: smooth skin over cross-sections. Boxy 0 is an ellipse, 1 is almost a box.</summary>
        public Sculpt Loft(int sides, float boxy, params Ring[] rings) => Loft(sides, boxy, false, rings);

        public Sculpt Loft(int sides, float boxy, bool flat, params Ring[] rings)
        {
            // Rings stand across the path, so a bent arm keeps its thickness.
            var points = new Vector3[rings.Length, sides];
            for (int j = 0; j < rings.Length; j++)
            {
                Vector3 path = rings[Mathf.Min(j + 1, rings.Length - 1)].center - rings[Mathf.Max(j - 1, 0)].center;
                Quaternion turn = Quaternion.FromToRotation(path.y >= 0 ? Vector3.up : Vector3.down, path.sqrMagnitude < 1e-8f ? Vector3.up : path.normalized);
                for (int i = 0; i < sides; i++)
                {
                    float a = (i + 0.5f) * Mathf.PI * 2 / sides, c = Mathf.Cos(a), s = Mathf.Sin(a);
                    float k = Mathf.Lerp(1, 1 / Mathf.Max(Mathf.Abs(c), Mathf.Abs(s)), boxy * 0.8f);
                    points[j, i] = rings[j].center + turn * new Vector3(c * k * rings[j].radii.x, 0, s * k * rings[j].radii.y);
                }
            }
            Vector3 Normal(int j, int i)
            {
                Vector3 along = points[Mathf.Min(j + 1, rings.Length - 1), i] - points[Mathf.Max(j - 1, 0), i];
                Vector3 around = points[j, (i + 1) % sides] - points[j, (i + sides - 1) % sides];
                Vector3 n = Vector3.Cross(along, around);
                if (n.sqrMagnitude < 1e-12f) n = points[j, i] - rings[j].center;
                return Vector3.Dot(n, points[j, i] - rings[j].center) < 0 ? -n.normalized : n.normalized;
            }
            BoneWeight W(int j) => new BoneWeight { boneIndex0 = rings[j].bone, weight0 = 1 - rings[j].blend, boneIndex1 = rings[j].other, weight1 = rings[j].blend };
            Color C(int j) => rings[j].color.HasValue ? Linear(rings[j].color.Value, paint.a) : paint;
            for (int j = 0; j < rings.Length - 1; j++)
                for (int i = 0; i < sides; i++)
                {
                    int next = (i + 1) % sides;
                    Vector3 a = Normal(j, i), b = Normal(j, next), c = Normal(j + 1, next), d = Normal(j + 1, i);
                    if (flat) a = b = c = d = a + b + c + d;
                    // The color belongs to the segment, so a sleeve ends with a sharp line.
                    Color col = C(j);
                    int k = Add(points[j, i], a, col, W(j));
                    Add(points[j, next], b, col, W(j));
                    Add(points[j + 1, next], c, col, W(j + 1));
                    Add(points[j + 1, i], d, col, W(j + 1));
                    Triangle(k, k + 1, k + 2);
                    Triangle(k, k + 2, k + 3);
                }
            for (int end = 0; end < 2; end++)
            {
                int j = end == 0 ? 0 : rings.Length - 1;
                Vector3 n = end == 0 ? rings[0].center - rings[1].center : rings[j].center - rings[j - 1].center;
                int first = pos.Count;
                for (int i = 0; i < sides; i++) Add(points[j, i], n, C(end == 0 ? 0 : j - 1), W(j));
                for (int i = 1; i < sides - 1; i++) Triangle(first, first + i, first + i + 1);
            }
            return this;
        }

        /// <summary>
        /// Low-poly skin over a net of points: rows go along the body, columns around it. Every facet is flat, like folded paper.
        /// The rings give only bones and colors of the rows, the color belongs to the segment that starts at the row.
        /// </summary>
        public Sculpt Net(Vector3[,] p, Ring[] rows, bool closed = true, bool caps = false, Vector3? inside = null)
        {
            int n = p.GetLength(0), sides = p.GetLength(1), cells = closed ? sides : sides - 1;
            var middle = new Vector3[n];
            for (int j = 0; j < n; j++)
                for (int i = 0; i < sides; i++) middle[j] += p[j, i] / sides;
            BoneWeight W(int j) => new BoneWeight { boneIndex0 = rows[j].bone, weight0 = 1 - rows[j].blend, boneIndex1 = rows[j].other, weight1 = rows[j].blend };
            float side = 0;
            for (int j = 0; j < n - 1; j++)
                for (int i = 0; i < cells; i++)
                {
                    int next = (i + 1) % sides;
                    Vector3 from = inside ?? (middle[j] + middle[j + 1]) * 0.5f;
                    side += Vector3.Dot(Vector3.Cross(p[j + 1, next] - p[j, i], p[j + 1, i] - p[j, next]), (p[j, i] + p[j + 1, next]) * 0.5f - from);
                }
            Color was = paint;
            void Facet(Vector3 normal, params (int j, int i)[] at)
            {
                if (normal.sqrMagnitude < 1e-14f) return;
                Color c = Shade();
                int first = pos.Count;
                foreach ((int j, int i) in at) Add(p[j, i], side < 0 ? -normal : normal, c, W(j));
                for (int k = 1; k < at.Length - 1; k++) Triangle(first, first + k, first + k + 1);
            }
            for (int j = 0; j < n - 1; j++)
            {
                paint = rows[j].color.HasValue ? Linear(rows[j].color.Value, was.a) : was;
                for (int i = 0; i < cells; i++)
                {
                    int next = (i + 1) % sides;
                    Vector3 a = p[j, i], b = p[j, next], c = p[j + 1, next], d = p[j + 1, i];
                    Vector3 abc = Vector3.Cross(b - a, c - a), acd = Vector3.Cross(c - a, d - a);
                    if (Vector3.Dot(abc.normalized, acd.normalized) > 0.9995f) { Facet(abc + acd, (j, i), (j, next), (j + 1, next), (j + 1, i)); continue; }
                    // The fold goes along the diagonal that stands out.
                    Vector3 from = inside ?? (middle[j] + middle[j + 1]) * 0.5f;
                    if (((a + c) * 0.5f - from).sqrMagnitude >= ((b + d) * 0.5f - from).sqrMagnitude)
                    {
                        Facet(abc, (j, i), (j, next), (j + 1, next));
                        Facet(acd, (j, i), (j + 1, next), (j + 1, i));
                    }
                    else
                    {
                        Facet(Vector3.Cross(b - a, d - a), (j, i), (j, next), (j + 1, i));
                        Facet(Vector3.Cross(c - b, d - b), (j, next), (j + 1, next), (j + 1, i));
                    }
                }
            }
            if (caps)
                for (int end = 0; end < 2; end++)
                {
                    int j = end == 0 ? 0 : n - 1;
                    int k = end == 0 ? 0 : n - 2;
                    paint = rows[k].color.HasValue ? Linear(rows[k].color.Value, was.a) : was;
                    Color c = Shade();
                    int first = pos.Count;
                    for (int i = 0; i < sides; i++) Add(p[j, i], end == 0 ? middle[0] - middle[1] : middle[j] - middle[j - 1], c, W(j));
                    for (int i = 1; i < sides - 1; i++) Triangle(first, first + i, first + i + 1);
                }
            paint = was;
            return this;
        }

        // ---- Flat shapes

        /// <summary>Polygon in the xy plane pulled along z, with an optional bevel on the front and back edges.</summary>
        public Sculpt Extrude(float depth, float bevel, params float[] xy)
        {
            var p = new List<Vector2>();
            for (int i = 0; i + 1 < xy.Length; i += 2) p.Add(new Vector2(xy[i], xy[i + 1]));
            return Extrude(depth, bevel, p);
        }

        public Sculpt Extrude(float depth, float bevel, List<Vector2> p)
        {
            float area = 0;
            for (int i = 0; i < p.Count; i++) { Vector2 a = p[i], b = p[(i + 1) % p.Count]; area += a.x * b.y - b.x * a.y; }
            if (area < 0) p.Reverse();
            int n = p.Count;
            var inner = new Vector2[n];
            for (int i = 0; i < n; i++)
            {
                Vector2 a = (p[i] - p[(i + n - 1) % n]).normalized, b = (p[(i + 1) % n] - p[i]).normalized;
                Vector2 na = new Vector2(-a.y, a.x), nb = new Vector2(-b.y, b.x);
                Vector2 dir = (na + nb).normalized;
                inner[i] = p[i] + dir * (bevel / Mathf.Max(0.4f, Vector2.Dot(dir, na)));
            }
            float h = depth * 0.5f, hb = h - bevel * 0.8f;
            BoneWeight w = Weight();
            List<int> ears = Ears(p);
            for (int side = -1; side <= 1; side += 2)
            {
                Color c = Shade();
                int first = pos.Count;
                for (int i = 0; i < n; i++) Add(new Vector3(inner[i].x, inner[i].y, side * h), Vector3.forward * side, c, w);
                for (int i = 0; i < ears.Count; i += 3) Triangle(first + ears[i], first + ears[i + 1], first + ears[i + 2]);
            }
            void Strip(Vector2 a, Vector2 b, float za, Vector2 d, Vector2 e, float zb, Vector3 normal)
            {
                Color c = Shade();
                int k = Add(new Vector3(a.x, a.y, za), normal, c, w);
                Add(new Vector3(b.x, b.y, za), normal, c, w);
                Add(new Vector3(e.x, e.y, zb), normal, c, w);
                Add(new Vector3(d.x, d.y, zb), normal, c, w);
                Triangle(k, k + 1, k + 2);
                Triangle(k, k + 2, k + 3);
            }
            for (int i = 0; i < n; i++)
            {
                int j = (i + 1) % n;
                Vector2 e = (p[j] - p[i]).normalized;
                Vector3 outward = new Vector3(e.y, -e.x, 0);
                Strip(p[i], p[j], -hb, p[i], p[j], hb, outward);
                if (bevel <= 0) continue;
                Strip(p[i], p[j], hb, inner[i], inner[j], h, outward + Vector3.forward);
                Strip(p[i], p[j], -hb, inner[i], inner[j], -h, outward + Vector3.back);
            }
            return this;
        }

        static List<int> Ears(List<Vector2> p)
        {
            var result = new List<int>();
            var left = new List<int>();
            for (int i = 0; i < p.Count; i++) left.Add(i);
            float Cross(Vector2 a, Vector2 b, Vector2 c) => (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);
            for (int guard = 0; left.Count > 3 && guard < 2000; guard++)
            {
                bool cut = false;
                for (int i = 0; i < left.Count; i++)
                {
                    int a = left[(i + left.Count - 1) % left.Count], b = left[i], c = left[(i + 1) % left.Count];
                    if (Cross(p[a], p[b], p[c]) <= 1e-9f) continue;
                    bool blocked = false;
                    foreach (int k in left)
                        if (k != a && k != b && k != c && Cross(p[a], p[b], p[k]) >= 0 && Cross(p[b], p[c], p[k]) >= 0 && Cross(p[c], p[a], p[k]) >= 0) { blocked = true; break; }
                    if (blocked) continue;
                    result.AddRange(new[] { a, b, c });
                    left.RemoveAt(i);
                    cut = true;
                    break;
                }
                if (!cut) break;
            }
            if (left.Count >= 3) for (int i = 1; i < left.Count - 1; i++) result.AddRange(new[] { left[0], left[i], left[i + 1] });
            return result;
        }

        /// <summary>One line of stroke letters in the xy plane, centered. Round strokes look like neon tubes.</summary>
        public Sculpt Text(string text, Vector3 center, float height, float stroke = 0.03f, bool neon = false)
        {
            float unit = height / 6, step = unit * 5.6f, x = center.x - (text.Length * step - unit * 1.6f) * 0.5f;
            foreach (char ch in text)
            {
                foreach (Vector2[] line in StrokeFont.Glyph(ch))
                    for (int i = 0; i < line.Length - 1; i++)
                    {
                        Vector3 a = new Vector3(x + line[i].x * unit, center.y + (line[i].y - 3) * unit, center.z), b = new Vector3(x + line[i + 1].x * unit, center.y + (line[i + 1].y - 3) * unit, center.z);
                        if (neon) Tube(a, b, stroke * 0.5f, stroke * 0.5f, 5);
                        else
                        {
                            Vector3 d = b - a, side = Vector3.Cross(d.normalized, Vector3.forward) * (stroke * 0.5f), over = d.normalized * (stroke * 0.5f);
                            Face(center + Vector3.forward, a - side - over, a + side - over, b + side + over, b - side + over);
                        }
                    }
                x += step;
            }
            return this;
        }

        // ---- Result

        /// <summary>Darkens what is close to the floor: cheap ambient occlusion that is always there.</summary>
        public Sculpt Ground(float height = 0.6f, float strength = 0.35f)
        {
            for (int i = 0; i < pos.Count; i++)
            {
                float k = Mathf.Lerp(1 - strength, 1, Mathf.SmoothStep(0, 1, pos[i].y / height));
                Color c = colors[i];
                if (c.a <= 0) colors[i] = new Color(c.r * k, c.g * k, c.b * k, c.a);
            }
            return this;
        }

        /// <summary>Copies another sculpt into this one through the current matrix.</summary>
        public Sculpt Put(Sculpt other)
        {
            int first = pos.Count;
            for (int i = 0; i < other.pos.Count; i++)
            {
                pos.Add(m.MultiplyPoint3x4(other.pos[i]));
                normals.Add(normalMatrix.MultiplyVector(other.normals[i]).normalized);
                colors.Add(other.colors[i]);
                look.Add(other.look[i]);
                weights.Add(Weight());
            }
            bool flip = m.determinant < 0;
            void Copy(List<int> from, List<int> to)
            {
                for (int i = 0; i < from.Count; i += 3)
                {
                    to.Add(first + from[i]);
                    to.Add(first + from[i + (flip ? 2 : 1)]);
                    to.Add(first + from[i + (flip ? 1 : 2)]);
                }
            }
            Copy(other.solid, solid);
            Copy(other.glass, glass);
            return this;
        }

        public bool HasSolid => solid.Count > 0;
        public bool HasGlass => glass.Count > 0;

        public Mesh ToMesh(string name, bool skinned = false)
        {
            var mesh = new Mesh { name = name, indexFormat = pos.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            mesh.SetVertices(pos);
            mesh.SetNormals(normals);
            mesh.SetColors(colors);
            mesh.SetUVs(0, look);
            if (skinned) mesh.boneWeights = weights.ToArray();
            int sub = 0;
            mesh.subMeshCount = (HasSolid ? 1 : 0) + (HasGlass ? 1 : 0);
            if (HasSolid) mesh.SetTriangles(solid, sub++);
            if (HasGlass) mesh.SetTriangles(glass, sub);
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
