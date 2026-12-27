using TD.Entities;
using TD.Presentation;
using UnityEngine;

namespace TD.Editor
{
    /// <summary>
    /// Handmade set of props for one look of the store. Every prop fills the same place as the grey block of the generator.
    /// Furniture is long along x, both sides are front. Walls look at the store with their -z side.
    /// </summary>
    public abstract class StoreStyle
    {
        protected const float ShelfTop = StoreView.ShelfHeight, WallTop = StoreView.WallHeight;
        protected System.Random rnd = new System.Random(1);

        public abstract string Id { get; }
        public abstract void Setup(LevelThemeDef theme);

        public abstract void Shelf(Sculpt s, int length);
        public abstract void Fridge(Sculpt s, int length);
        /// <summary>Stand with food, 2 m.</summary>
        public abstract void Produce(Sculpt s);
        /// <summary>Till with a belt, 3 m.</summary>
        public abstract void Checkout(Sculpt s);
        /// <summary>Boxes of the storage, 2 m.</summary>
        public abstract void Crates(Sculpt s);
        /// <summary>One cell of a fallen shelf, up to 0.35 m high.</summary>
        public abstract void Rubble(Sculpt s);
        public abstract void Wall(Sculpt s, int length, int variant);
        public abstract void Corner(Sculpt s);
        public abstract void Pillar(Sculpt s);
        /// <summary>Frame of a 2 m opening, or a hole in the floor or the roof. The part "Shutter" goes away when it opens.</summary>
        public abstract void Entrance(Part p, EntranceKind kind);
        /// <summary>One barricade plank, 2.2 m, centered.</summary>
        public abstract void Plank(Sculpt s);
        /// <summary>Floor of 2x2 m with the top at zero.</summary>
        public abstract void Floor(Sculpt s, int variant);
        /// <summary>Something flat on the floor of 2x2 m.</summary>
        public abstract void Decal(Sculpt s, int variant);
        /// <summary>Street of 4x4 m.</summary>
        public abstract void Ground(Sculpt s, int variant);
        /// <summary>Street furniture inside a 2.4 m circle.</summary>
        public abstract void Street(Sculpt s, int variant);
        /// <summary>House over the street, 8 m wide and 6 m deep, with the front at -z.</summary>
        public abstract void Building(Sculpt s, int variant);
        /// <summary>Name of the store over the entrance, 6 m, on a wall face at z = 0.</summary>
        public abstract void Facade(Sculpt s);
        /// <summary>Inner sign on a wall face at z = 0, up to 3 m.</summary>
        public abstract void Sign(Sculpt s, int variant);

        public virtual int WallVariants => 4;
        public virtual int StreetVariants => 5;
        public virtual int DecalVariants => 4;
        public virtual int SignVariants => 4;

        public void Seed(int seed) => rnd = new System.Random(seed * 7919 + 13);

        // ---- Shared helpers

        protected float R(float a, float b) => a + (float)rnd.NextDouble() * (b - a);
        protected bool Chance(float p) => rnd.NextDouble() < p;
        protected T Pick<T>(params T[] list) => list[rnd.Next(list.Length)];
        protected static Color Mix(Color a, Color b, float k) => Color.Lerp(a, b, k);
        protected static Color Dark(Color c, float k = 0.7f) => new Color(c.r * k, c.g * k, c.b * k);

        public static Color Hex(int rgb) => new Color((rgb >> 16 & 255) / 255f, (rgb >> 8 & 255) / 255f, (rgb & 255) / 255f);

        protected static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        /// <summary>Goods on both sides of a shelf board.</summary>
        protected void Row(Sculpt s, float width, float y, float z, float height, float fill)
        {
            for (int side = -1; side <= 1; side += 2)
            {
                float x = -width * 0.5f;
                while (x < width * 0.5f - 0.08f)
                {
                    if (!Chance(fill)) { x += R(0.1f, 0.35f); continue; }
                    // The same product stands in a row, like in a real store.
                    int same = rnd.Next(1, 4), kind = rnd.Next(100), seed = rnd.Next();
                    float w = R(0.11f, 0.24f), h = height * R(0.55f, 0.95f);
                    for (int i = 0; i < same && x + w < width * 0.5f; i++)
                    {
                        if (Chance(0.88f)) Good(s.Push(V(x + w * 0.5f, y, z * side), V(0, (side > 0 ? 180 : 0) + R(-7, 7), 0)), kind, new System.Random(seed), w * 0.92f, h);
                        else s.Push(Vector3.zero);
                        s.Pop();
                        x += w;
                    }
                }
            }
        }

        /// <summary>One product with the front at -z. The generator gives the same look to neighbours.</summary>
        protected abstract void Good(Sculpt s, int kind, System.Random same, float w, float h);

        protected static float R(System.Random r, float a, float b) => a + (float)r.NextDouble() * (b - a);

        /// <summary>Half ball: enough for a pile of fruit.</summary>
        protected static void Fruit(Sculpt s, float x, float y, float z, float r) => s.Ball(V(x, y, z), V(r, r, r), 7, 3, 0, 0.62f);

        protected void Heap(Sculpt s, float x, float y, float z, float w, float d, float r, Color c, float gloss = 0.4f)
        {
            int nx = Mathf.Max(1, Mathf.FloorToInt(w / (r * 1.9f))), nz = Mathf.Max(1, Mathf.FloorToInt(d / (r * 1.9f)));
            for (int i = 0; i < nx; i++)
                for (int j = 0; j < nz; j++)
                {
                    float px = (i + 0.5f) / nx - 0.5f, pz = (j + 0.5f) / nz - 0.5f;
                    s.Paint(Mix(c, Dark(c, 0.7f), R(0, 0.5f)), gloss);
                    Fruit(s, x + px * w + R(-0.01f, 0.01f), y + (0.5f - px * px - pz * pz) * r * 1.6f, z + pz * d, r * R(0.92f, 1.1f));
                }
        }

        protected static void Rock(Sculpt s, Vector3 at, Vector3 size, float yaw) =>
            s.Push(at, new Vector3(0, yaw, 0)).Ball(Vector3.zero, size, 6, 4, 0, 0.75f, true).Pop();

        /// <summary>Tuft of grass blades.</summary>
        protected void Tuft(Sculpt s, float x, float y, float z, float h, Color c, int blades = 5)
        {
            for (int i = 0; i < blades; i++)
            {
                float a = R(0, 6.28f), lean = R(0.2f, 0.6f) * h, r = R(0, 0.06f), k = R(0.6f, 1.1f) * h, w = h * 0.09f;
                Vector3 root = V(x + Mathf.Cos(a) * r, y, z + Mathf.Sin(a) * r), side = V(-Mathf.Sin(a), 0, Mathf.Cos(a)) * w;
                Vector3 tip = root + V(Mathf.Cos(a) * lean, k, Mathf.Sin(a) * lean), back = V(Mathf.Cos(a), 0, Mathf.Sin(a)) * (w * 0.6f);
                s.Leaf(Mix(c, Dark(c, 0.6f), R(0, 0.7f)), 0.35f);
                Vector3 inside = root + Vector3.up * k * 0.3f;
                s.Face(inside, root - side, root + side, tip);
                s.Face(inside, root + side, root - back, tip);
                s.Face(inside, root - side, root - back, tip);
            }
        }

        /// <summary>A leaf bent down, from the root outward.</summary>
        protected static void BigLeaf(Sculpt s, Vector3 root, float yaw, float length, float width, float up, float sway = 0.8f)
        {
            Vector3 d = Quaternion.Euler(0, yaw, 0) * Vector3.forward, side = Quaternion.Euler(0, yaw, 0) * Vector3.right * width * 0.5f;
            Vector3 mid = root + d * (length * 0.5f) + Vector3.up * up, tip = root + d * length + Vector3.up * (up * 0.25f);
            Vector3 low = Vector3.up * (width * 0.22f), below = mid + Vector3.down * 4;
            s.Face(below, root, mid - side + low, mid);
            s.Face(below, root, mid + side + low, mid);
            s.Face(below, tip, mid - side + low, mid);
            s.Face(below, tip, mid + side + low, mid);
            Vector3 above = mid + Vector3.up * 4;
            s.Face(above, root, mid - side + low, tip, mid + side + low);
        }

        protected void Bush(Sculpt s, Vector3 at, float r, Color c, int balls = 5)
        {
            for (int i = 0; i < balls; i++)
            {
                float a = i * 6.28f / balls + R(-0.4f, 0.4f), k = i == 0 ? 0 : r * 0.55f;
                s.Leaf(Mix(c, Dark(c, 0.65f), R(0, 0.8f)), 0.4f);
                float q = r * R(0.5f, 0.75f);
                s.Ball(at + V(Mathf.Cos(a) * k, r * R(0.35f, 0.75f), Mathf.Sin(a) * k), V(q, q * 0.85f, q), 7, 5, 0, 1, true);
            }
        }

        /// <summary>Crumpled paper and pieces on the floor.</summary>
        protected void Litter(Sculpt s, float half, int count, params Color[] colors)
        {
            for (int i = 0; i < count; i++)
            {
                s.Paint(colors[rnd.Next(colors.Length)], 0.1f);
                float w = R(0.06f, 0.2f);
                s.Push(V(R(-half, half), 0.008f + i * 0.0006f, R(-half, half)), V(R(-4, 4), R(0, 180), R(-4, 4))).Box(0, 0.004f, 0, w, 0.006f, w * R(0.6f, 1.4f), 0).Pop();
            }
        }

        /// <summary>A window with a frame on a face at z = 0 that looks at -z.</summary>
        protected static void Pane(Sculpt s, float x, float y, float w, float h, Color frame, Color light, float glow)
        {
            if (glow > 0) s.Glow(light, glow); else s.Paint(light, 0.9f, 0.1f);
            s.Box(x, y, -0.01f, w, h, 0.02f, 0);
            s.Paint(frame, 0.3f);
            s.Box(x, y + h * 0.5f, -0.03f, w + 0.12f, 0.08f, 0.08f, 0).Box(x, y - h * 0.5f, -0.04f, w + 0.16f, 0.08f, 0.12f, 0);
            s.Box(x - w * 0.5f, y, -0.03f, 0.08f, h, 0.08f, 0).Box(x + w * 0.5f, y, -0.03f, 0.08f, h, 0.08f, 0).Box(x, y, -0.025f, 0.04f, h, 0.05f, 0);
        }
    }
}
