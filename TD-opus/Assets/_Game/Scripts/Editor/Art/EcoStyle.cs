using TD.Entities;
using TD.Presentation;
using UnityEngine;

namespace TD.Editor
{
    /// <summary>Solarpunk market in the ruins of a white metropolis: soft shells, wood, solar glass and plants that took everything back.</summary>
    public sealed class EcoStyle : StoreStyle
    {
        static readonly Color White = Hex(0xF4F1E6), Stone = Hex(0xD8D2BF), Clay = Hex(0xB9AE95), Leaf = Hex(0x6BAF45), Deep = Hex(0x3A6B34), Moss = Hex(0x86A84A),
            Wood = Hex(0xC79B63), Bark = Hex(0x7D5B3C), Solar = Hex(0x274B73), Teal = Hex(0x8FE0C8), Mint = Hex(0x6FE3B4), Gold = Hex(0xF2C14E),
            Pink = Hex(0xF08CA6), Sun = Hex(0xFFD873), Berry = Hex(0xC9425B), Water = Hex(0x4FB6C9), Soil = Hex(0x5A4430);

        static readonly Color[] Flowers = { Pink, Gold, White, Hex(0xB58AE0), Hex(0xF2784B) };
        static readonly Color[] Crop = { Hex(0xE2574C), Hex(0xF29A38), Hex(0xF2CF4A), Hex(0x8CC152), Hex(0x7E4FA0), Hex(0xE88FA5) };
        static readonly Color[] Labels = { Hex(0x7FB069), Hex(0xE6AA68), Hex(0xF4F1E6), Hex(0x86BBD8), Hex(0xE07A5F), Hex(0xF2CC8F) };

        public override string Id => "eco";

        public override void Setup(LevelThemeDef t)
        {
            t.id = Id;
            t.displayName = "Экофутуризм";
            t.description = "Солнечный рынок в руинах белого города: сады, солнечные панели и мох на полках.";
            t.accent = Mint;
            t.street = Hex(0x9DB578);
            t.rubble = Hex(0xC9C1A8);
            t.boards = Wood;
            t.core = Hex(0x7CFFC4);
            t.sunColor = Hex(0xFFEBC2);
            t.sunAngles = new Vector3(50, -38, 0);
            t.sunIntensity = 1.75f;
            t.ambient = Hex(0x93B0B8);
            t.fog = Hex(0xBFDCD0);
            t.darkFog = Hex(0x081213);
            t.darkSunIntensity = 0.12f;
            t.darkAmbient = Hex(0x1A2C33);
            t.lampColor = Hex(0xBFFFD8);
            t.lampIntensity = 4;
            t.exposure = 0.05f;
            t.contrast = 8;
            t.saturation = 12;
            t.filter = Hex(0xFFFBEF);
            t.bloom = 0.45f;
            t.vignette = 0.2f;
        }

        // ---- Plants

        void Flower(Sculpt s, float x, float y, float z, float h, Color c)
        {
            s.Leaf(Deep, 0.5f).Tube(V(x, y, z), V(x, y + h, z), 0.008f, 0.005f, 4, false);
            for (int i = 0; i < 5; i++) BigLeaf(s.Leaf(c, 0.5f), V(x, y + h, z), i * 72, h * 0.32f, h * 0.24f, h * 0.06f, 0.5f);
            s.Leaf(Sun, 0.5f).Ball(x, y + h + 0.012f, z, h * 0.09f, 5, 3);
        }

        /// <summary>Leaves that hang from an edge, on a face at z that looks at -z.</summary>
        void Vine(Sculpt s, float x, float top, float z, float length, Color c)
        {
            float px = x, y = top;
            s.Leaf(Deep, 0.4f).Tube(V(x, top, z), V(x, top - length, z), 0.009f, 0.004f, 4, false);
            while (y > top - length)
            {
                s.Leaf(Mix(c, Deep, R(0, 0.6f)), 0.7f);
                float q = R(0.05f, 0.09f), side = R(-1, 1);
                s.Push(V(px + side * 0.045f, y, z - 0.012f), V(R(-25, 10), R(-40, 40), side * 50)).Extrude(0.004f, 0, 0, q, q * 0.75f, q * 0.2f, 0, -q, -q * 0.75f, q * 0.2f).Pop();
                y -= R(0.05f, 0.09f);
            }
        }

        /// <summary>Moss and leaves that grew over an edge, on both sides.</summary>
        void Overgrow(Sculpt s, float width, float y, float z, int count)
        {
            for (int i = 0; i < count; i++)
            {
                float x = R(-width * 0.5f, width * 0.5f);
                s.Leaf(Mix(Moss, Deep, R(0, 0.6f)), 0.1f).Ball(V(x, y, R(-z, z)), V(R(0.1f, 0.24f), R(0.025f, 0.05f), R(0.07f, 0.14f)), 7, 4, 0, 1, true);
                if (Chance(0.5f)) Tuft(s, x, y + 0.02f, R(-z, z), R(0.1f, 0.18f), Leaf, 4);
                if (Chance(0.6f))
                {
                    float k = Chance(0.5f) ? 1 : -1;
                    s.Push(Vector3.zero, V(0, k > 0 ? 180 : 0, 0));
                    Vine(s, x * -k, y, -z - 0.05f, R(0.2f, 0.6f), Leaf);
                    s.Pop();
                }
            }
        }

        void Trunk(Sculpt s, Vector3 a, Vector3 b, float ra, float rb) => s.Paint(Bark, 0.15f).Tube(a, b, ra, rb, 7, false, true);

        /// <summary>Tree with a round crown.</summary>
        void Tree(Sculpt s, float x, float z, float h, float r, Color c)
        {
            Vector3 mid = V(x + R(-0.1f, 0.1f), h * 0.5f, z + R(-0.1f, 0.1f)), top = V(x + R(-0.2f, 0.2f), h * 0.82f, z);
            Trunk(s, V(x, 0, z), mid, r * 0.16f, r * 0.12f);
            Trunk(s, mid, top, r * 0.12f, r * 0.06f);
            for (int i = 0; i < 4; i++)
            {
                float a = i * 1.57f + R(-0.4f, 0.4f);
                Trunk(s, mid + Vector3.up * h * 0.08f * i * 0.5f, mid + V(Mathf.Cos(a) * r * 0.6f, h * 0.3f, Mathf.Sin(a) * r * 0.6f), r * 0.06f, r * 0.03f);
            }
            for (int i = 0; i < 9; i++)
            {
                float a = i * 0.8f, k = i == 0 ? 0 : r * R(0.35f, 0.65f), q = r * R(0.4f, 0.62f);
                s.Leaf(Mix(c, i % 3 == 0 ? Moss : Deep, R(0, 0.55f)), 0.5f).Ball(V(top.x + Mathf.Cos(a) * k, h * R(0.78f, 1.02f), top.z + Mathf.Sin(a) * k), V(q, q * 0.78f, q), 8, 5, 0, 1, true);
            }
        }

        /// <summary>Solar glass with cells, lying in the xz plane.</summary>
        static void SolarPanel(Sculpt s, float w, float d)
        {
            s.Paint(White, 0.5f).Box(0, 0, 0, w, 0.04f, d, 0.012f).Paint(Solar, 0.92f, 0.35f);
            int nx = Mathf.Max(1, Mathf.RoundToInt(w / 0.24f)), nz = Mathf.Max(1, Mathf.RoundToInt(d / 0.24f));
            float cx = (w - 0.06f) / nx, cz = (d - 0.06f) / nz;
            for (int i = 0; i < nx; i++)
                for (int j = 0; j < nz; j++) s.Box((i + 0.5f - nx * 0.5f) * cx, 0.022f, (j + 0.5f - nz * 0.5f) * cz, cx - 0.018f, 0.008f, cz - 0.018f, 0);
        }

        // ---- Goods

        protected override void Good(Sculpt s, int kind, System.Random r, float w, float h)
        {
            Color a = Labels[r.Next(Labels.Length)], b = Crop[r.Next(Crop.Length)];
            if (kind < 30)
            {
                // Jar with a cloth lid.
                float q = Mathf.Min(w * 0.46f, 0.08f);
                h = Mathf.Min(h, 0.22f);
                s.Paint(b, 0.75f).Lathe(Vector3.zero, 9, q * 0.9f, 0, q, h * 0.12f, q, h * 0.7f, q * 0.75f, h * 0.82f).Paint(White, 0.2f).Can(0, h * 0.28f, 0, q + 0.003f, h * 0.28f, 9);
                s.Paint(a, 0.1f).Can(0, h * 0.8f, 0, q * 0.95f, h * 0.14f, 9, q * 0.7f);
            }
            else if (kind < 52)
            {
                // Paper bag with a leaf on it.
                float d = Mathf.Min(w, 0.15f);
                s.Paint(Mix(Wood, White, 0.45f), 0.08f).Wedge(Vector3.zero, new Vector2(w, d), new Vector2(w * 0.94f, d * 0.35f), h * 0.86f).Box(0, h * 0.9f, 0, w * 0.94f, h * 0.1f, d * 0.2f, 0);
                s.Paint(Leaf, 0.2f).Push(V(0, h * 0.36f, -d * 0.44f), V(20, 0, 35)).Extrude(0.004f, 0, 0, w * 0.3f, w * 0.16f, 0, 0, -w * 0.3f, -w * 0.16f, 0).Pop();
            }
            else if (kind < 74)
            {
                // Little pot with a sprout.
                float q = Mathf.Min(w * 0.42f, 0.075f);
                s.Paint(Pick(White, Hex(0xD98A63), Stone), 0.3f).Can(0, 0, 0, q * 0.7f, 0.1f, 8, q).Paint(Soil).Can(0, 0.092f, 0, q * 0.88f, 0.01f, 8);
                for (int i = 0; i < 4; i++) BigLeaf(s.Leaf(Mix(Leaf, Deep, i * 0.2f), 0.4f), V(0, 0.1f, 0), i * 90 + r.Next(40), q * 1.3f, q * 0.8f, h * 0.35f, 0.4f);
                if (r.Next(2) == 0) s.Leaf(Flowers[r.Next(Flowers.Length)], 0.4f).Ball(0, 0.12f + h * 0.4f, 0, q * 0.35f, 6, 4);
            }
            else if (kind < 90)
            {
                // Glass bottle of juice.
                float q = Mathf.Min(w * 0.36f, 0.055f);
                s.Paint(b, 0.85f).Lathe(Vector3.zero, 8, q, 0, q, h * 0.55f, q * 0.42f, h * 0.76f, q * 0.42f, h * 0.9f).Paint(Wood, 0.2f).Can(0, h * 0.89f, 0, q * 0.45f, h * 0.08f, 6).Paint(White, 0.2f).Can(0, h * 0.15f, 0, q + 0.003f, h * 0.24f, 8);
            }
            else
            {
                float d = Mathf.Min(w, 0.15f);
                s.Paint(a, 0.25f).Stand(0, 0, 0, w, h, d, 0.012f).Paint(White, 0.2f).Can(0, 0, 0, 0.001f, 0.001f, 3).Paint(b, 0.25f).Tube(V(0, h * 0.55f, -d * 0.5f), V(0, h * 0.55f, -d * 0.5f - 0.005f), w * 0.28f, -1, 10);
            }
        }

        // ---- Furniture

        public override void Shelf(Sculpt s, int length)
        {
            float w = length - 0.12f;
            s.Paint(Stone, 0.3f).Box(0, 0.06f, 0, w, 0.12f, 0.86f, 0.05f);
            s.Mirror(k => s.Glow(Mint, 0.7f).Box(0, 0.03f, k * 0.425f, w - 0.2f, 0.016f, 0.012f, 0));
            // Woven back.
            s.Paint(Wood, 0.2f).Box(0, 0.76f, 0, w - 0.14f, 1.26f, 0.03f, 0);
            for (float x = -w * 0.5f + 0.2f; x < w * 0.5f - 0.1f; x += 0.16f) s.Paint(Mix(Wood, Bark, R(0.1f, 0.5f)), 0.2f).Box(x, 0.76f, 0, 0.05f, 1.26f, 0.05f, 0);
            float[] y = { 0.13f, 0.58f, 1.03f }, d = { 0.84f, 0.74f, 0.64f };
            for (int i = 0; i < 3; i++)
            {
                s.Paint(White, 0.45f).Box(0, y[i], 0, w - 0.08f, 0.055f, d[i], 0.024f);
                s.Mirror(k => { for (float x = -w * 0.5f + 0.3f; x < w * 0.5f - 0.2f; x += R(0.4f, 0.7f)) s.Paint(Pick(Wood, Mix(Wood, White, 0.4f)), 0.2f).Box(x, y[i] - 0.005f, k * (d[i] * 0.5f + 0.004f), 0.13f, 0.05f, 0.012f, 0); });
                if (i == 0 || Chance(0.6f)) Row(s, w - 0.2f, y[i] + 0.027f, d[i] * 0.5f - 0.11f, 0.36f, 0.78f);
                else
                {
                    // Trays of soil with greens instead of goods.
                    int q = i;
                    s.Mirror(k =>
                    {
                        s.Paint(Wood, 0.2f).Box(0, y[q] + 0.07f, k * (d[q] * 0.5f - 0.13f), w - 0.3f, 0.09f, 0.2f, 0.01f).Paint(Soil).Box(0, y[q] + 0.112f, k * (d[q] * 0.5f - 0.13f), w - 0.34f, 0.01f, 0.16f, 0);
                        for (float x = -w * 0.5f + 0.25f; x < w * 0.5f - 0.2f; x += R(0.1f, 0.16f))
                            if (Chance(0.3f)) Flower(s, x, y[q] + 0.11f, k * (d[q] * 0.5f - 0.13f), R(0.13f, 0.2f), Pick(Flowers)); else Tuft(s, x, y[q] + 0.11f, k * (d[q] * 0.5f - 0.13f), R(0.12f, 0.2f), Pick(Leaf, Moss), 5);
                    });
                }
            }
            s.Paint(White, 0.45f).Box(0, ShelfTop - 0.04f, 0, w - 0.02f, 0.08f, 0.6f, 0.035f);
            foreach (int e in new[] { -1, 1 })
            {
                // Rounded ends like a shell.
                s.Paint(White, 0.45f).Loft(12, 0.35f, new Sculpt.Ring(e * (w * 0.5f - 0.035f), 0.05f, 0, 0.05f, 0.43f), new Sculpt.Ring(e * (w * 0.5f - 0.035f), 0.7f, 0, 0.045f, 0.38f), new Sculpt.Ring(e * (w * 0.5f - 0.035f), ShelfTop - 0.03f, 0, 0.045f, 0.3f));
                s.Paint(Wood, 0.25f).Box(e * (w * 0.5f + 0.012f), 0.75f, 0, 0.02f, 0.7f, 0.2f, 0.006f);
                s.Push(V(e * (w * 0.5f + 0.025f), 1, 0), V(0, e > 0 ? -90 : 90, 0));
                s.Paint(Leaf, 0.2f).Extrude(0.008f, 0, 0, 0.16f, 0.07f, 0.02f, 0, -0.12f, -0.07f, 0.02f).Pop();
            }
            // Solar roof and moss on the top.
            s.Push(V(R(-0.15f, 0.15f) * length, ShelfTop + 0.02f, 0));
            SolarPanel(s, w * 0.45f, 0.42f);
            s.Pop();
            Overgrow(s, w - 0.3f, ShelfTop, 0.24f, length * 2);
            s.Ground(0.35f, 0.25f);
        }

        public override void Fridge(Sculpt s, int length)
        {
            // Terrarium: a cold glass house full of plants and vegetables.
            float w = length - 0.12f;
            s.Paint(White, 0.5f).Box(0, 0.2f, 0, w, 0.4f, 0.84f, 0.07f);
            s.Mirror(k => { s.Glow(Water, 0.8f).Box(0, 0.36f, k * 0.422f, w - 0.24f, 0.02f, 0.01f, 0); s.Paint(Wood, 0.25f).Box(0, 0.17f, k * 0.425f, w - 0.4f, 0.14f, 0.015f, 0.005f); });
            s.Paint(Soil, 0.1f).Box(0, 0.42f, 0, w - 0.1f, 0.04f, 0.72f, 0);
            for (float x = -w * 0.5f + 0.18f; x < w * 0.5f - 0.1f; x += R(0.2f, 0.32f))
                for (int k = -1; k <= 1; k += 2)
                {
                    float z = k * R(0.1f, 0.24f), pick = R(0, 1);
                    if (pick < 0.3f)
                    {
                        // Cabbage.
                        s.Leaf(Mix(Leaf, White, 0.25f), 0.05f).Ball(x, 0.52f, z, 0.08f, 7, 5, true);
                        for (int i = 0; i < 6; i++) BigLeaf(s.Leaf(Mix(Leaf, Deep, R(0, 0.5f)), 0.1f), V(x, 0.44f, z), i * 60, 0.17f, 0.14f, 0.09f);
                    }
                    else if (pick < 0.6f)
                    {
                        // Tomato bush on a stick.
                        s.Paint(Wood).Tube(V(x, 0.42f, z), V(x, 1.15f, z), 0.01f, -1, 4);
                        for (int i = 0; i < 5; i++) { s.Leaf(Mix(Leaf, Deep, R(0, 0.6f)), 0.3f).Ball(V(x + R(-0.07f, 0.07f), 0.6f + i * 0.12f, z + R(-0.06f, 0.06f)), V(0.09f, 0.07f, 0.09f), 6, 4, 0, 1, true); s.Paint(Pick(Crop), 0.7f).Ball(x + R(-0.1f, 0.1f), 0.58f + i * 0.12f, z + R(-0.1f, 0.1f), 0.032f, 6, 4); }
                    }
                    else for (int i = 0; i < 6; i++) BigLeaf(s.Leaf(Mix(Leaf, i % 2 == 0 ? Moss : Deep, 0.4f), 0.4f), V(x, 0.44f, z), i * 60 + R(-15, 15), R(0.2f, 0.3f), 0.09f, R(0.3f, 0.6f));
                }
            s.Glow(Hex(0xFFD9F2), 0.9f).Box(0, 1.36f, 0, w - 0.4f, 0.02f, 0.06f, 0);
            // White ribs and glass.
            for (int i = 0; i <= length; i++)
            {
                float x = -w * 0.5f + 0.04f + i * (w - 0.08f) / length;
                s.Mirror(k => s.Paint(White, 0.5f).Tube(V(x, 0.38f, k * 0.39f), V(x, 1.18f, k * 0.37f), 0.025f, -1, 6).Tube(V(x, 1.18f, k * 0.37f), V(x, 1.42f, k * 0.2f), 0.025f, -1, 6));
            }
            s.Paint(White, 0.5f).Box(0, 1.44f, 0, w, 0.06f, 0.46f, 0.025f);
            s.Mirror(k => s.Glass(Teal, 0.16f, 0.05f).Face(V(0, 0.8f, 0), V(-w * 0.5f + 0.04f, 0.4f, k * 0.395f), V(w * 0.5f - 0.04f, 0.4f, k * 0.395f), V(w * 0.5f - 0.04f, 1.18f, k * 0.375f), V(-w * 0.5f + 0.04f, 1.18f, k * 0.375f)).Face(V(0, 0.8f, 0), V(-w * 0.5f + 0.04f, 1.18f, k * 0.375f), V(w * 0.5f - 0.04f, 1.18f, k * 0.375f), V(w * 0.5f - 0.04f, 1.43f, k * 0.21f), V(-w * 0.5f + 0.04f, 1.43f, k * 0.21f)));
            for (int i = 0; i < length; i++)
            {
                s.Push(V(-w * 0.5f + (i + 0.5f) * w / length, ShelfTop - 0.01f, 0));
                SolarPanel(s, 0.74f, 0.38f);
                s.Pop();
            }
            Overgrow(s, w - 0.3f, ShelfTop - 0.02f, 0.2f, length);
            s.Ground(0.35f, 0.2f);
        }

        public override void Produce(Sculpt s)
        {
            // Round wooden stand with baskets.
            s.Paint(White, 0.45f).Loft(16, 0.75f, new Sculpt.Ring(0, 0, 0, 0.8f, 0.34f), new Sculpt.Ring(0, 0.5f, 0, 0.88f, 0.4f), new Sculpt.Ring(0, 0.62f, 0, 0.92f, 0.43f));
            for (float x = -0.7f; x < 0.75f; x += 0.14f) s.Mirror(k => s.Paint(Mix(Wood, Bark, Mathf.Repeat(x * 7, 1) * 0.4f), 0.2f).Box(x, 0.3f, k * 0.39f, 0.1f, 0.44f, 0.03f, 0.008f));
            s.Paint(Wood, 0.25f).Box(0, 0.65f, 0, 1.88f, 0.06f, 0.86f, 0.02f);
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 2; j++)
                {
                    float x = -0.6f + i * 0.6f, z = -0.2f + j * 0.4f;
                    s.Paint(Mix(Wood, White, 0.25f), 0.15f).Box(x, 0.72f, z, 0.54f, 0.1f, 0.36f, 0.02f).Paint(Bark, 0.1f).Box(x, 0.765f, z, 0.48f, 0.02f, 0.3f, 0);
                    int what = rnd.Next(4);
                    if (what < 3) Heap(s, x, 0.775f, z, 0.46f, 0.28f, R(0.05f, 0.062f), Pick(Crop));
                    else for (int q = 0; q < 6; q++) Tuft(s, x - 0.18f + q * 0.07f, 0.77f, z + R(-0.08f, 0.08f), 0.16f, Pick(Leaf, Deep), 6);
                }
            s.Paint(Wood, 0.2f).Tube(V(0.86f, 0.66f, 0), V(0.86f, 1.05f, 0), 0.014f, -1, 5).Box(0.72f, 1.05f, 0, 0.36f, 0.18f, 0.025f, 0.008f).Paint(Deep).Text("BIO", V(0.72f, 1.05f, -0.016f), 0.1f, 0.016f);
            s.Ground(0.35f, 0.25f);
        }

        public override void Checkout(Sculpt s)
        {
            float w = 2.86f;
            s.Paint(White, 0.5f).Loft(20, 0.8f, new Sculpt.Ring(0, 0, 0, 1.32f, 0.34f), new Sculpt.Ring(0, 0.2f, 0, 1.36f, 0.38f), new Sculpt.Ring(0, 0.72f, 0, 1.42f, 0.41f));
            s.Mirror(k =>
            {
                for (float x = -1.15f; x < 1.2f; x += 0.1f) s.Paint(Mix(Wood, Bark, Mathf.Repeat(x * 9, 1) * 0.35f), 0.2f).Box(x, 0.42f, k * 0.4f, 0.07f, 0.44f, 0.03f, 0.006f);
                s.Glow(Mint, 0.9f).Box(0, 0.1f, k * 0.375f, 2.4f, 0.02f, 0.012f, 0);
            });
            s.Paint(Wood, 0.35f).Box(0, 0.76f, 0, w, 0.07f, 0.84f, 0.03f);
            s.Paint(Deep, 0.2f).Box(-0.5f, 0.8f, 0, 1.6f, 0.02f, 0.5f, 0);
            for (int i = 0; i < 6; i++)
            {
                Good(s.Push(V(R(-1.2f, 0.15f), 0.81f, R(-0.15f, 0.15f)), V(0, R(-40, 40), 0)), rnd.Next(100), rnd, R(0.12f, 0.2f), R(0.14f, 0.24f));
                s.Pop();
            }
            // Till grown from a stem: a tablet on a wooden arm.
            s.Paint(Wood, 0.25f).Cable(0.03f, 4, V(1.05f, 0.78f, 0.22f), V(1.08f, 1, 0.24f), V(0.95f, 1.14f, 0.1f)).Push(V(0.92f, 1.16f, 0.02f), V(-24, 0, 0)).Paint(White, 0.6f).Box(0, 0, 0, 0.44f, 0.3f, 0.035f, 0.014f).Glow(Mint, 0.5f).Box(0, 0, -0.02f, 0.38f, 0.24f, 0.004f, 0).Glow(White, 0.8f).Text("+7", V(0, 0, -0.026f), 0.12f, 0.018f).Pop();
            s.Paint(Stone, 0.3f).Can(1.18f, 0.79f, -0.18f, 0.1f, 0.14f, 9, 0.14f);
            for (int i = 0; i < 7; i++) BigLeaf(s.Leaf(Mix(Leaf, Deep, R(0, 0.6f)), 0.6f), V(1.18f, 0.92f, -0.18f), i * 51, R(0.2f, 0.3f), 0.1f, R(0.15f, 0.35f));
            s.Ground(0.35f, 0.25f);
        }

        void Basket(Sculpt s, float x, float y, float z, float w, float h, float d, float yaw)
        {
            s.Push(V(x, y, z), V(0, yaw, 0));
            s.Paint(Bark, 0.1f).Box(0, h * 0.5f, 0, w - 0.06f, h - 0.02f, d - 0.06f, 0);
            for (float q = 0.05f; q < h - 0.02f; q += 0.13f)
            {
                s.Paint(Mix(Wood, White, R(0, 0.3f)), 0.2f);
                s.Mirror(k => s.Box(0, q + 0.03f, k * (d * 0.5f - 0.015f), w, 0.09f, 0.03f, 0.008f).Box(k * (w * 0.5f - 0.015f), q + 0.03f, 0, 0.03f, 0.09f, d, 0.008f));
            }
            s.Mirror(k => s.Paint(Bark, 0.2f).Box(k * w * 0.42f, h * 0.5f, -d * 0.5f - 0.006f, 0.05f, h, 0.03f, 0).Box(k * w * 0.42f, h * 0.5f, d * 0.5f + 0.006f, 0.05f, h, 0.03f, 0));
            s.Pop();
        }

        public override void Crates(Sculpt s)
        {
            Basket(s, -0.47f, 0, 0, 0.86f, 0.5f, 0.78f, R(-3, 3));
            Basket(s, 0.46f, 0, 0, 0.82f, 0.42f, 0.74f, R(-4, 4));
            Heap(s, -0.47f, 0.5f, 0, 0.66f, 0.6f, 0.08f, Pick(Crop));
            Basket(s, 0.44f, 0.42f, 0, 0.62f, 0.34f, 0.54f, R(-12, 12));
            if (Chance(0.5f)) for (int i = 0; i < 9; i++) BigLeaf(s.Leaf(Mix(Leaf, Deep, R(0, 0.7f)), 0.6f), V(0.44f, 0.74f, 0), i * 40, R(0.25f, 0.4f), 0.13f, R(0.15f, 0.4f));
            else Heap(s, 0.44f, 0.76f, 0, 0.48f, 0.4f, 0.075f, Pick(Crop));
            // Sack of grain.
            s.Paint(Mix(Wood, White, 0.5f), 0.05f).Lathe(V(-0.76f, 0.5f, 0.2f), 9, 0.14f, 0, 0.17f, 0.12f, 0.13f, 0.3f, 0.07f, 0.36f, 0.12f, 0.44f);
            Tuft(s, -0.9f, 0, -0.38f, 0.2f, Leaf);
            Tuft(s, 0.92f, 0, 0.3f, 0.24f, Moss);
            s.Ground(0.35f, 0.3f);
        }

        public override void Rubble(Sculpt s)
        {
            s.Push(V(0, 0.09f, 0.05f), V(R(-7, 7), R(-25, 25), R(-9, 9))).Paint(White, 0.4f).Box(0, 0, 0, 0.86f, 0.07f, 0.48f, 0.03f).Pop();
            s.Push(V(0.05f, 0.18f, -0.12f), V(R(-14, 14), R(40, 80), R(-14, 14))).Paint(Wood, 0.2f).Box(0, 0, 0, 0.8f, 0.05f, 0.22f, 0.012f).Pop();
            for (int i = 0; i < 4; i++)
            {
                Good(s.Push(V(R(-0.34f, 0.34f), R(0.03f, 0.2f), R(-0.34f, 0.34f)), V(Chance(0.5f) ? 90 : 0, R(0, 360), R(-20, 20))), rnd.Next(100), rnd, R(0.12f, 0.2f), R(0.12f, 0.2f));
                s.Pop();
            }
            s.Leaf(Moss, 0.1f).Ball(V(-0.2f, 0.12f, 0.1f), V(0.22f, 0.05f, 0.15f), 7, 4, 0, 1, true);
            for (int i = 0; i < 3; i++) Tuft(s, R(-0.4f, 0.4f), 0, R(-0.4f, 0.4f), R(0.2f, 0.32f), Pick(Leaf, Moss));
            s.Paint(Soil);
            for (int i = 0; i < 4; i++) Rock(s, V(R(-0.4f, 0.4f), 0, R(-0.4f, 0.4f)), V(0.07f, 0.05f, 0.06f), R(0, 90));
            s.Ground(0.3f, 0.3f);
        }

        // ---- Shell

        public override void Wall(Sculpt s, int length, int variant)
        {
            float w = length;
            s.Paint(Stone, 0.25f).Box(0, WallTop * 0.5f, 0, w, WallTop, 0.8f, 0);
            for (float x = -w * 0.5f + 0.5f; x < w * 0.5f; x += 1)
            {
                s.Paint(Mix(White, Stone, R(0, 0.35f)), 0.4f).Box(x, 0.98f, -0.41f, 0.96f, 1.24f, 0.08f, 0.035f).Paint(Mix(White, Stone, R(0.2f, 0.6f)), 0.35f).Box(x, 0.82f, 0.41f, 0.96f, 1.56f, 0.08f, 0.035f);
                s.Paint(Mix(Wood, Bark, R(0, 0.35f)), 0.22f).Box(x, 0.18f, -0.42f, 0.96f, 0.32f, 0.08f, 0.02f);
            }
            s.Paint(White, 0.4f).Box(0, WallTop, 0, w, 0.1f, 0.98f, 0.03f);
            if (length < 2)
            {
                if (Chance(0.5f)) Overgrow(s, w - 0.2f, WallTop + 0.05f, 0.36f, 2);
                return;
            }
            if (variant == 0)
            {
                // Living wall: pockets with plants.
                s.Paint(Wood, 0.2f).Box(0, 1, -0.47f, 1.6f, 0.94f, 0.05f, 0.015f);
                for (int j = 0; j < 3; j++)
                    for (int i = 0; i < 5; i++)
                    {
                        float x = -0.62f + i * 0.31f, y = 0.66f + j * 0.3f;
                        if (Chance(0.2f)) { Flower(s.Push(V(x, y, -0.53f), V(-35, 0, 0)), 0, 0, 0, 0.17f, Pick(Flowers)); s.Pop(); }
                        s.Leaf(Mix(Pick(Leaf, Moss, Deep), Deep, R(0, 0.4f)), 0.35f).Ball(V(x, y + 0.05f, -0.55f), V(0.17f, 0.14f, 0.1f), 7, 5, 0, 1, true);
                        for (int q = 0; q < 3; q++) BigLeaf(s.Leaf(Mix(Leaf, Deep, R(0, 0.6f)), 0.5f), V(x, y + 0.02f, -0.58f), 180 + R(-60, 60), R(0.1f, 0.17f), 0.07f, R(-0.02f, 0.08f));
                    }
            }
            else if (variant == 1)
            {
                // Round window with a sunny garden behind.
                s.Push(V(0, 1.02f, -0.45f), V(-90, 0, 0)).Paint(Wood, 0.3f).Torus(Vector3.zero, 0.5f, 0.05f, 28, 7).Pop();
                s.Glow(Hex(0xBFEFE0), 0.35f).Tube(V(0, 1.02f, -0.45f), V(0, 1.02f, -0.46f), 0.48f, -1, 28);
                s.Glow(Sun, 0.5f).Tube(V(0.16f, 1.2f, -0.46f), V(0.16f, 1.2f, -0.465f), 0.12f, -1, 16);
                s.Paint(Deep, 0.2f).Extrude(0.01f, 0, -0.42f, 0.8f, -0.2f, 1.02f, -0.02f, 0.86f, 0.18f, 1, 0.42f, 0.8f, 0.2f, 0.6f, -0.2f, 0.6f);
                s.Push(V(0, 0, -0.462f)).Paint(Deep, 0.2f).Extrude(0.008f, 0, -0.42f, 0.8f, -0.2f, 1.02f, -0.02f, 0.86f, 0.18f, 1, 0.42f, 0.8f, 0.2f, 0.6f, -0.2f, 0.6f).Pop();
                s.Paint(Wood, 0.3f).Box(0, 1.02f, -0.475f, 0.03f, 0.96f, 0.03f, 0).Box(0, 1.02f, -0.475f, 0.96f, 0.03f, 0.03f, 0);
                s.Mirror(k => Vine(s, k * 0.7f, WallTop, -0.5f, R(0.5f, 1), Leaf));
            }
            else if (variant == 2)
            {
                // Shelf of seeds and a water pipe.
                s.Paint(Wood, 0.25f).Box(0, 0.72f, -0.55f, 1.6f, 0.05f, 0.22f, 0.01f).Box(0, 1.14f, -0.55f, 1.6f, 0.05f, 0.22f, 0.01f);
                for (int j = 0; j < 2; j++)
                    for (int i = 0; i < 7; i++) if (Chance(0.8f)) { Good(s.Push(V(-0.66f + i * 0.22f, 0.745f + j * 0.42f, -0.56f)), rnd.Next(100), rnd, 0.18f, 0.28f); s.Pop(); }
                s.Paint(Hex(0xC98A5B), 0.7f, 0.8f).Tube(V(-w * 0.5f, 0.46f, -0.5f), V(w * 0.5f, 0.46f, -0.5f), 0.03f, -1, 7);
            }
            else
            {
                // Bare panel with a crack, roots and moss.
                s.Paint(Clay, 0.1f).Cable(0.012f, 2, V(-0.3f, 1.6f, -0.45f), V(-0.12f, 1.3f, -0.45f), V(-0.22f, 1, -0.45f), V(0.05f, 0.7f, -0.45f));
                for (int i = 0; i < 6; i++) Vine(s, R(-0.9f, 0.9f), WallTop, -0.5f, R(0.4f, 1.4f), Pick(Leaf, Moss));
                s.Leaf(Moss, 0.05f).Ball(V(0.4f, 0.1f, -0.44f), V(0.4f, 0.2f, 0.06f), 9, 5, 0, 1, true);
            }
            Overgrow(s, w - 0.3f, WallTop + 0.05f, 0.36f, 3);
        }

        public override void Corner(Sculpt s)
        {
            s.Paint(White, 0.4f).Box(0, WallTop * 0.5f + 0.03f, 0, 1, WallTop + 0.06f, 1, 0.12f).Paint(Wood, 0.25f).Box(0, 0.18f, 0, 1.03f, 0.3f, 1.03f, 0.06f);
            s.Paint(Stone, 0.3f).Can(0, WallTop + 0.05f, 0, 0.34f, 0.2f, 12, 0.42f).Paint(Soil).Can(0, WallTop + 0.24f, 0, 0.38f, 0.02f, 12);
            Bush(s, V(0, WallTop + 0.2f, 0), 0.4f, Leaf);
            s.Glow(Mint, 0.9f).Box(0, 0.36f, 0, 1.01f, 0.02f, 1.01f, 0.006f);
        }

        public override void Pillar(Sculpt s)
        {
            // A tree that holds the roof.
            float h = WallTop + 0.55f;
            s.Paint(White, 0.45f).Lathe(Vector3.zero, 16, 0.46f, 0, 0.47f, 0.16f, 0.42f, 0.24f, 0.36f, 0.24f).Paint(Soil).Can(0, 0.2f, 0, 0.36f, 0.03f, 14).Glow(Mint, 0.8f).Torus(V(0, 0.12f, 0), 0.468f, 0.012f, 20, 4);
            for (int i = 0; i < 5; i++)
            {
                float a = i * 1.257f;
                Vector3 low = V(Mathf.Cos(a) * 0.3f, 0.2f, Mathf.Sin(a) * 0.3f), mid = V(Mathf.Cos(a + 0.6f) * 0.13f, h * 0.45f, Mathf.Sin(a + 0.6f) * 0.13f), top = V(Mathf.Cos(a + 1.3f) * 0.42f, h, Mathf.Sin(a + 1.3f) * 0.42f);
                Trunk(s, low, mid, 0.11f, 0.13f);
                Trunk(s, mid, top, 0.13f, 0.05f);
            }
            for (int i = 0; i < 7; i++) { float a = i * 0.9f; s.Leaf(Mix(Leaf, Deep, R(0, 0.7f)), 0.4f).Ball(V(Mathf.Cos(a) * 0.32f, h + R(-0.12f, 0.1f), Mathf.Sin(a) * 0.32f), V(0.26f, 0.18f, 0.26f), 7, 5, 0, 1, true); }
            for (int i = 0; i < 5; i++) { float a = i * 1.257f + 0.6f; Tuft(s, Mathf.Cos(a) * 0.26f, 0.22f, Mathf.Sin(a) * 0.26f, 0.2f, Pick(Leaf, Moss)); }
            for (int i = 0; i < 4; i++) { float a = i * 1.57f + 0.3f; s.Glow(Sun, 1.3f).Ball(Mathf.Cos(a) * 0.46f, h - 0.36f - i % 2 * 0.15f, Mathf.Sin(a) * 0.46f, 0.045f, 7, 5).Paint(Bark).Tube(V(Mathf.Cos(a) * 0.46f, h - 0.3f - i % 2 * 0.15f, Mathf.Sin(a) * 0.46f), V(Mathf.Cos(a) * 0.4f, h - 0.05f, Mathf.Sin(a) * 0.4f), 0.006f, -1, 4); }
            s.Ground(0.4f, 0.2f);
        }

        public override void Entrance(Part p, EntranceKind kind)
        {
            Sculpt s = p.s;
            Sculpt d = p.Add("Shutter").s;
            float h = WallTop + 0.1f;
            if (kind == EntranceKind.Vent)
            {
                s.Paint(Hex(0x1C2A22)).Can(0, 0.002f, 0, 0.62f, 0.008f, 20).Paint(White, 0.45f).Torus(V(0, 0.03f, 0), 0.68f, 0.07f, 24, 7).Glow(Mint, 0.8f).Torus(V(0, 0.085f, 0), 0.68f, 0.014f, 24, 4);
                for (int i = 0; i < 6; i++) Tuft(s, Mathf.Cos(i) * 0.8f, 0, Mathf.Sin(i) * 0.8f, 0.2f, Pick(Leaf, Moss));
                d.Paint(Wood, 0.25f);
                for (int i = 0; i < 6; i++) { float x = -0.5f + i * 0.2f; d.Box(x, 0.07f, 0, 0.13f, 0.05f, 2 * Mathf.Sqrt(0.38f - x * x), 0.012f); }
                return;
            }
            if (kind == EntranceKind.RoofHole)
            {
                for (int i = 0; i < 10; i++)
                {
                    float a = i * 0.63f, r = R(0.6f, 1);
                    s.Paint(Pick(White, Stone, Clay), 0.3f);
                    Rock(s, V(Mathf.Cos(a) * r, 0, Mathf.Sin(a) * r), V(R(0.1f, 0.22f), R(0.07f, 0.14f), R(0.1f, 0.2f)), R(0, 180));
                }
                for (int i = 0; i < 6; i++) Tuft(s, Mathf.Cos(i * 1.1f) * 0.9f, 0, Mathf.Sin(i * 1.1f) * 0.9f, 0.26f, Pick(Leaf, Moss));
                // Lianas and sun from above.
                s.Leaf(Deep, 0.3f).Cable(0.03f, 5, V(-0.4f, 4, 0.2f), V(-0.2f, 2.6f, 0.1f), V(-0.4f, 1.3f, 0), V(-0.3f, 0.5f, 0.1f)).Cable(0.022f, 5, V(0.5f, 4, 0.3f), V(0.35f, 2.8f, 0.2f), V(0.45f, 1.7f, 0.1f));
                for (int i = 0; i < 9; i++) BigLeaf(s.Leaf(Mix(Leaf, Deep, R(0, 0.6f)), 0.6f), V(-0.32f, 0.7f + i * 0.32f, 0.1f), i * 97, 0.24f, 0.13f, 0.05f);
                s.Glass(Sun, 0.1f, 0.7f).Tube(V(0, 0.02f, 0), V(0.4f, 4, 0.4f), 0.85f, 0.7f, 18, false);
                d.Paint(Gold, 0.4f).Can(0, 0.02f, 0, 0.62f, 0.05f, 20).Paint(Bark).Push(V(0, 0.075f, 0), V(90, 0, 0)).Text("!", Vector3.zero, 0.7f, 0.11f).Pop();
                return;
            }
            s.Paint(Clay, 0.2f).Box(0, 0.012f, 0, 1.84f, 0.024f, 1, 0);
            s.Mirror(k =>
            {
                s.Paint(kind == EntranceKind.StorageGate ? White : Wood, 0.3f).Box(k * 0.95f, h * 0.5f, 0, 0.16f, h, 0.94f, 0.05f);
                Vine(s, k * 0.95f, h, -0.5f, R(0.6f, 1.5f), Leaf);
            });
            if (kind != EntranceKind.Breach)
            {
                s.Paint(White, 0.4f).Box(0, h + 0.05f, 0, 2.1f, 0.18f, 0.96f, 0.06f);
                Overgrow(s, 1.7f, h + 0.14f, 0.34f, 5);
            }
            switch (kind)
            {
                case EntranceKind.Door:
                    s.Glow(Mint, 1).Box(0, h - 0.05f, -0.42f, 1.7f, 0.02f, 0.02f, 0);
                    s.Paint(Wood, 0.3f).Box(0, h + 0.36f, 0.3f, 1.3f, 0.34f, 0.07f, 0.02f).Push(V(0, h + 0.36f, 0.342f), V(0, 180, 0)).Paint(White).Text("MARKET", Vector3.zero, 0.2f, 0.03f).Pop();
                    d.Mirror(k =>
                    {
                        d.Paint(Wood, 0.3f).Box(k * 0.44f, 0.07f, 0, 0.86f, 0.12f, 0.08f, 0.015f).Box(k * 0.44f, 1.68f, 0, 0.86f, 0.1f, 0.08f, 0.015f).Box(k * 0.05f, 0.87f, 0, 0.07f, 1.6f, 0.08f, 0.015f).Box(k * 0.82f, 0.87f, 0, 0.07f, 1.6f, 0.08f, 0.015f).Box(k * 0.44f, 0.7f, 0, 0.8f, 0.05f, 0.05f, 0);
                        d.Paint(Gold, 0.7f, 0.8f).Tube(V(k * 0.13f, 0.8f, -0.07f), V(k * 0.13f, 1.05f, -0.07f), 0.015f, -1, 6);
                        d.Glass(Teal, 0.24f, 0.05f).Box(k * 0.44f, 0.87f, 0, 0.74f, 1.5f, 0.015f, 0);
                    });
                    break;
                case EntranceKind.Window:
                    d.Paint(White, 0.4f).Box(0, 0.24f, 0, 1.76f, 0.48f, 0.7f, 0.05f).Paint(Wood, 0.25f).Box(0, 0.5f, -0.12f, 1.8f, 0.05f, 0.6f, 0.015f);
                    d.Glass(Teal, 0.22f, 0.05f).Box(0, 1.14f, 0, 1.76f, 1.22f, 0.02f, 0);
                    d.Paint(Wood, 0.25f).Box(0, 1.14f, 0, 0.05f, 1.22f, 0.07f, 0).Box(0, 1.14f, 0, 1.76f, 0.05f, 0.07f, 0);
                    for (int i = 0; i < 6; i++) if (Chance(0.5f)) Flower(d, -0.75f + i * 0.3f, 0.52f, -0.28f, R(0.16f, 0.26f), Pick(Flowers)); else Tuft(d, -0.75f + i * 0.3f, 0.52f, -0.28f, 0.2f, Leaf);
                    break;
                case EntranceKind.StorageGate:
                    for (int i = 0; i < 8; i++) d.Paint(Mix(Wood, Bark, i % 2 * 0.3f), 0.25f).Box(-0.79f + i * 0.225f, 0.87f, 0, 0.21f, 1.7f, 0.1f, 0.02f);
                    d.Paint(White, 0.4f).Box(0, 0.3f, -0.07f, 1.78f, 0.13f, 0.05f, 0.015f).Box(0, 1.44f, -0.07f, 1.78f, 0.13f, 0.05f, 0.015f).Push(V(0, 0.87f, -0.07f), V(0, 0, 32)).Box(0, 0, 0, 1.9f, 0.13f, 0.04f, 0.01f).Pop();
                    break;
                case EntranceKind.Breach:
                    for (int i = 0; i < 12; i++)
                    {
                        float k = i < 6 ? -1 : 1;
                        s.Paint(Pick(White, Stone, Clay), 0.25f);
                        Rock(s, V(k * R(0.76f, 0.94f), i % 6 * 0.28f, R(-0.3f, 0.3f)), V(R(0.14f, 0.24f), 0.2f, R(0.2f, 0.36f)), R(0, 180));
                    }
                    for (int i = 0; i < 5; i++) Tuft(s, R(-0.8f, 0.8f), 0.02f, R(-0.45f, 0.45f), R(0.16f, 0.3f), Pick(Leaf, Moss));
                    // Roots hold the hole shut.
                    for (int i = 0; i < 6; i++) d.Paint(Mix(Bark, Wood, R(0, 0.4f)), 0.15f).Cable(R(0.05f, 0.09f), 4, V(-0.9f, R(0, 1.5f), R(-0.1f, 0.1f)), V(-0.3f, R(0.2f, 1.5f), R(-0.15f, 0.15f)), V(0.3f, R(0.2f, 1.5f), R(-0.15f, 0.15f)), V(0.9f, R(0, 1.5f), R(-0.1f, 0.1f)));
                    Bush(d, V(0, 0, 0), 0.6f, Leaf);
                    break;
            }
        }

        public override void Plank(Sculpt s)
        {
            s.Paint(Mix(Wood, Bark, R(0, 0.4f)), 0.15f).Loft(8, 0.7f, new Sculpt.Ring(-1.08f, 0, 0, 0.1f, 0.035f), new Sculpt.Ring(-0.3f, 0.012f, 0, 0.12f, 0.042f), new Sculpt.Ring(0.4f, -0.01f, 0, 0.11f, 0.04f), new Sculpt.Ring(1.08f, 0, 0, 0.095f, 0.035f));
            foreach (float x in new[] { -0.92f, 0.92f }) s.Paint(Mix(Wood, White, 0.6f), 0.05f).Box(x, 0, 0, 0.05f, 0.27f, 0.1f, 0.02f).Box(x + 0.06f, 0, 0, 0.04f, 0.26f, 0.095f, 0.02f);
            if (Chance(0.7f)) Vine(s, R(-0.5f, 0.5f), 0.02f, -0.045f, 0.22f, Leaf);
        }

        // ---- Floor and street

        public override void Floor(Sculpt s, int variant)
        {
            // Big stone hexagon-like slabs with grass between them.
            s.Paint(Mix(Moss, Deep, 0.35f), 0.05f).Face(V(0, -1, 0), V(-1, -0.012f, -1), V(1, -0.012f, -1), V(1, -0.012f, 1), V(-1, -0.012f, 1));
            float cut = variant == 0 ? 0 : variant == 1 ? 0.18f : -0.14f;
            void Slab(float x0, float z0, float x1, float z1)
            {
                const float g = 0.022f, c = 0.05f;
                x0 += g; z0 += g; x1 -= g; z1 -= g;
                s.Paint(Mix(Hex(0xDCD5C0), Hex(0xC4BCA4), R(0, 0.9f)), 0.3f).Face(V((x0 + x1) * 0.5f, -1, (z0 + z1) * 0.5f), V(x0 + c, 0, z0), V(x1 - c, 0, z0), V(x1, 0, z0 + c), V(x1, 0, z1 - c), V(x1 - c, 0, z1), V(x0 + c, 0, z1), V(x0, 0, z1 - c), V(x0, 0, z0 + c));
            }
            Slab(-1, -1, cut, 0);
            Slab(cut, -1, 1, 0);
            Slab(-1, 0, -cut, 1);
            Slab(-cut, 0, 1, 1);
            if (variant == 3) for (int i = 0; i < 4; i++) Tuft(s, R(-0.9f, 0.9f), 0, Pick(-0.98f, 0.01f, 0.97f), R(0.07f, 0.12f), Pick(Leaf, Moss), 4);
        }

        public override void Decal(Sculpt s, int variant)
        {
            switch (variant)
            {
                case 0:
                    // Fallen leaves and petals.
                    for (int i = 0; i < 16; i++) { float q = R(0.03f, 0.07f); s.Leaf(Pick(Leaf, Moss, Gold, Pink, Hex(0xE08A3E)), 0).Push(V(R(-0.9f, 0.9f), 0.012f, R(-0.9f, 0.9f)), V(90, R(0, 360), 0)).Extrude(0.003f, 0, 0, q, q * 0.6f, 0, 0, -q, -q * 0.6f, 0).Pop(); }
                    break;
                case 1:
                    // Moss island with flowers.
                    for (int i = 0; i < 5; i++) s.Leaf(Mix(Moss, Deep, R(0, 0.5f)), 0).Ball(V(R(-0.4f, 0.4f), 0, R(-0.4f, 0.4f)), V(R(0.18f, 0.34f), 0.035f, R(0.18f, 0.34f)), 9, 3, 0, 0.5f, true);
                    for (int i = 0; i < 7; i++) if (Chance(0.45f)) Flower(s, R(-0.5f, 0.5f), 0.02f, R(-0.5f, 0.5f), R(0.12f, 0.2f), Pick(Flowers)); else Tuft(s, R(-0.5f, 0.5f), 0.02f, R(-0.5f, 0.5f), R(0.1f, 0.2f), Leaf);
                    break;
                case 2:
                    // Woven round rug.
                    for (int i = 0; i < 5; i++) s.Paint(new[] { Hex(0xE07A5F), White, Hex(0x81B29A), Gold, Hex(0x3D6B70) }[i], 0.05f).Can(0, 0.002f + i * 0.0012f, 0, 0.82f - i * 0.16f, 0.002f, 26);
                    break;
                default:
                    // A puddle with lily pads.
                    s.Paint(Water, 0.96f, 0.25f);
                    for (int i = 0; i < 5; i++) s.Can(R(-0.3f, 0.3f), 0.002f + i * 0.0005f, R(-0.3f, 0.3f), R(0.2f, 0.42f), 0.003f, 16);
                    for (int i = 0; i < 4; i++) s.Leaf(Mix(Leaf, Deep, R(0, 0.5f)), 0).Can(R(-0.4f, 0.4f), 0.009f, R(-0.4f, 0.4f), R(0.05f, 0.1f), 0.004f, 9);
                    break;
            }
        }

        public override void Ground(Sculpt s, int variant)
        {
            for (int i = 0; i < 2; i++)
                for (int j = 0; j < 2; j++)
                {
                    float x = -1 + i * 2, z = -1 + j * 2;
                    s.Paint(Mix(Hex(0x8DB05A), Hex(0x769A4C), R(0, 1)), 0.05f).Face(V(x, -1, z), V(x - 1, 0, z - 1), V(x + 1, 0, z - 1), V(x + 1, 0, z + 1), V(x - 1, 0, z + 1));
                }
            if (variant == 0)
            {
                // Old road slabs under the grass.
                for (int i = 0; i < 5; i++) s.Push(V(R(-1.4f, 1.4f), 0.006f, R(-1.4f, 1.4f)), V(R(-1, 1), R(0, 90), R(-1, 1))).Paint(Mix(Stone, Clay, R(0, 0.8f)), 0.15f).Box(0, 0, 0, R(0.6f, 1.1f), 0.03f, R(0.5f, 0.9f), 0.012f).Pop();
            }
            else if (variant == 1) for (int i = 0; i < 6; i++) Flower(s, R(-1.8f, 1.8f), 0, R(-1.8f, 1.8f), R(0.18f, 0.3f), Pick(Flowers));
            else if (variant == 2) { s.Paint(Stone, 0.15f); for (int i = 0; i < 4; i++) Rock(s, V(R(-1.7f, 1.7f), 0, R(-1.7f, 1.7f)), V(R(0.1f, 0.28f), R(0.08f, 0.2f), R(0.1f, 0.24f)), R(0, 180)); }
            for (int i = 0; i < 6; i++) Tuft(s, R(-1.9f, 1.9f), 0, R(-1.9f, 1.9f), R(0.16f, 0.36f), Pick(Leaf, Moss, Deep), 4);
        }

        public override void Street(Sculpt s, int variant)
        {
            switch (variant)
            {
                case 0: Tree(s, 0, 0, 3.6f, 1.35f, Leaf); for (int i = 0; i < 5; i++) Tuft(s, Mathf.Cos(i * 1.3f) * 0.6f, 0, Mathf.Sin(i * 1.3f) * 0.6f, 0.35f, Moss); break;
                case 1:
                    // Wind flower: a vertical turbine.
                    s.Paint(White, 0.5f).Lathe(Vector3.zero, 14, 0.42f, 0, 0.36f, 0.2f, 0.1f, 0.5f, 0.07f, 3.9f, 0.02f, 4);
                    for (int i = 0; i < 3; i++)
                    {
                        s.Push(Vector3.zero, V(0, i * 120, 0));
                        s.Paint(White, 0.5f).Loft(8, 0.3f, new Sculpt.Ring(0.1f, 1.9f, 0, 0.03f, 0.1f), new Sculpt.Ring(0.62f, 2.4f, 0.12f, 0.04f, 0.16f), new Sculpt.Ring(0.66f, 3.1f, 0.3f, 0.04f, 0.16f), new Sculpt.Ring(0.1f, 3.75f, 0.36f, 0.03f, 0.1f));
                        s.Pop();
                    }
                    s.Glow(Mint, 1.2f).Torus(V(0, 0.52f, 0), 0.13f, 0.02f, 14, 5);
                    Bush(s, V(0.55f, 0, -0.35f), 0.4f, Leaf);
                    break;
                case 2:
                    // Old pod car that became a flower bed.
                    s.Push(V(0, 0, 0), V(0, 0, 4));
                    s.Paint(White, 0.6f).Loft(14, 0.5f, true, new Sculpt.Ring(0, 0.1f, 0, 0.75f, 1.1f), new Sculpt.Ring(0, 0.4f, 0, 0.85f, 1.25f), new Sculpt.Ring(0, 0.72f, 0, 0.8f, 1.15f));
                    s.Paint(Soil).Loft(14, 0.5f, new Sculpt.Ring(0, 0.7f, 0, 0.72f, 1.05f), new Sculpt.Ring(0, 0.76f, 0, 0.68f, 1));
                    s.Glass(Teal, 0.22f).Ball(V(0, 0.72f, -0.15f), V(0.72f, 0.62f, 0.85f), 14, 5, 0, 0.5f);
                    s.Pop();
                    for (int i = 0; i < 9; i++) if (Chance(0.5f)) Flower(s, R(-0.45f, 0.45f), 0.75f, R(-0.75f, 0.75f), R(0.25f, 0.4f), Pick(Flowers)); else Tuft(s, R(-0.45f, 0.45f), 0.75f, R(-0.7f, 0.7f), 0.36f, Leaf);
                    for (int i = 0; i < 5; i++) Tuft(s, Mathf.Cos(i * 1.3f) * 0.95f, 0, Mathf.Sin(i * 1.3f) * 1.2f, 0.4f, Moss);
                    break;
                case 3:
                    // Solar tree.
                    s.Paint(White, 0.5f).Cable(0.08f, 5, V(0, 0, 0), V(0.05f, 1.2f, 0), V(-0.05f, 2.4f, 0.05f)).Lathe(Vector3.zero, 14, 0.5f, 0, 0.46f, 0.32f, 0.38f, 0.36f);
                    for (int i = 0; i < 4; i++)
                    {
                        float a = i * 90 + 20;
                        Vector3 end = Quaternion.Euler(0, a, 0) * V(0, 2.5f + i * 0.22f, 0.72f);
                        s.Paint(White, 0.5f).Tube(V(-0.03f, 1.9f + i * 0.12f, 0.02f), end, 0.045f, 0.03f, 7);
                        s.Push(end + Vector3.up * 0.04f, V(-16, a, 0));
                        SolarPanel(s, 0.8f, 0.8f);
                        s.Pop();
                    }
                    Bush(s, V(0, 0.3f, 0), 0.42f, Moss, 6);
                    break;
                default:
                    // Broken white arch in the grass.
                    s.Paint(White, 0.35f);
                    for (int i = 0; i < 6; i++)
                    {
                        float a = i * 26 * Mathf.Deg2Rad, b = (i + 1) * 26 * Mathf.Deg2Rad;
                        s.Paint(Mix(White, Stone, R(0, 0.6f)), 0.35f).Tube(V(0.95f - Mathf.Cos(a) * 1.5f + 0.2f, Mathf.Sin(a) * 1.9f, 0), V(0.95f - Mathf.Cos(b) * 1.5f + 0.2f, Mathf.Sin(b) * 1.9f, 0), 0.24f, 0.22f, 8, true, true);
                    }
                    s.Paint(Stone, 0.2f);
                    for (int i = 0; i < 4; i++) Rock(s, V(R(0.3f, 1.1f), 0, R(-0.7f, 0.7f)), V(R(0.16f, 0.34f), R(0.14f, 0.3f), 0.24f), R(0, 180));
                    s.Push(V(-0.1f, 1.86f, 0));
                    Overgrow(s, 0.8f, 0.12f, 0.1f, 6);
                    s.Pop();
                    Bush(s, V(-0.5f, 0, 0.35f), 0.45f, Leaf);
                    break;
            }
            s.Ground(0.4f, 0.2f);
        }

        public override void Building(Sculpt s, int variant)
        {
            // White terraced tower: every floor is a garden.
            int floors = 3 + variant;
            float y = 0;
            for (int f = 0; f < floors; f++)
            {
                float w = 7.6f - f * 0.75f, d = 5.8f - f * 0.6f, x = (variant % 2 == 0 ? 1 : -1) * f * 0.25f, h = f == 0 ? 2.6f : 2;
                s.Push(V(x, y, f * 0.22f));
                s.Paint(Mix(White, Stone, R(0, 0.3f)), 0.35f).Box(0, h * 0.5f, 0, w - 0.5f, h, d - 0.5f, 0.1f);
                s.Paint(White, 0.45f).Box(0, h, 0, w, 0.24f, d, 0.1f);
                for (float q = -w * 0.5f + 0.9f; q < w * 0.5f - 0.6f; q += 1.05f)
                {
                    bool broken = Chance(0.15f);
                    s.Push(V(q, h * 0.5f, -d * 0.5f + 0.25f));
                    s.Paint(Wood, 0.3f).Box(0, 0, -0.015f, 0.84f, h * 0.66f, 0.06f, 0.02f);
                    if (broken) s.Paint(Hex(0x2C3B38), 0.2f); else if (Chance(0.4f)) s.Glow(Hex(0xFFE9B0), 0.3f); else s.Paint(Hex(0x7FB8B4), 0.93f, 0.3f);
                    s.Box(0, 0, -0.05f, 0.7f, h * 0.56f, 0.02f, 0).Pop();
                }
                s.Paint(Soil).Box(0, h + 0.12f, -d * 0.5f + 0.35f, w - 0.4f, 0.04f, 0.4f, 0);
                for (float q = -w * 0.5f + 0.4f; q < w * 0.5f - 0.3f; q += R(0.4f, 0.7f))
                {
                    s.Leaf(Mix(Pick(Leaf, Moss), Deep, R(0, 0.6f)), 0.35f).Ball(V(q, h + 0.25f, -d * 0.5f + 0.32f), V(R(0.2f, 0.36f), R(0.16f, 0.3f), 0.24f), 7, 5, 0, 1, true);
                    if (Chance(0.6f)) { s.Push(Vector3.zero, default, 2.4f); Vine(s, q / 2.4f, (h + 0.1f) / 2.4f, (-d * 0.5f - 0.03f) / 2.4f, R(0.2f, 0.6f), Leaf); s.Pop(); }
                }
                s.Pop();
                y += h;
            }
            float top = 7.6f - (floors - 1) * 0.75f, tx = (variant % 2 == 0 ? 1 : -1) * (floors - 1) * 0.25f, tz = (floors - 1) * 0.22f;
            s.Push(V(tx, y + 0.15f, tz));
            if (variant % 2 == 0)
            {
                // Glass dome with a palm.
                s.Paint(White, 0.5f).Torus(Vector3.zero, 1.6f, 0.1f, 28, 6);
                Tree(s, 0, 0, 1.7f, 0.8f, Leaf);
                for (int i = 0; i < 4; i++) s.Push(Vector3.zero, V(-90, i * 45, 0)).Paint(White, 0.5f).Torus(Vector3.zero, 1.6f, 0.035f, 18, 5, 0, 180).Pop();
                s.Glass(Teal, 0.16f, 0.05f).Ball(Vector3.zero, V(1.6f, 1.6f, 1.6f), 18, 6, 0, 0.5f);
            }
            else for (int i = 0; i < 4; i++)
                {
                    s.Push(V(-top * 0.5f + 0.9f + i * (top - 1.8f) / 3, 0.45f, 0.3f), V(-24, 0, 0));
                    SolarPanel(s, (top - 1.8f) / 3 - 0.12f, 1.9f);
                    s.Pop();
                }
            s.Pop();
            s.Ground(1, 0.2f);
        }

        public override void Facade(Sculpt s)
        {
            s.Paint(Wood, 0.3f).Box(0, 0, -0.08f, 6, 0.84f, 0.14f, 0.05f);
            for (int i = 0; i < 4; i++) s.Paint(Mix(Wood, Bark, 0.25f + i % 2 * 0.2f), 0.25f).Box(0, -0.28f + i * 0.19f, -0.155f, 5.8f, 0.17f, 0.02f, 0.006f);
            s.Paint(White, 0.5f).Text("GREEN MARKET", V(0.35f, 0, -0.185f), 0.44f, 0.075f);
            s.Glow(Mint, 1).Box(0, -0.4f, -0.17f, 5.7f, 0.02f, 0.02f, 0);
            s.Push(V(-2.45f, 0, -0.19f)).Paint(Leaf, 0.3f).Extrude(0.03f, 0.008f, 0, 0.32f, 0.2f, 0.06f, 0.14f, -0.16f, 0, -0.3f, -0.14f, -0.16f, -0.2f, 0.06f).Paint(White, 0.3f).Box(0, -0.04f, -0.02f, 0.02f, 0.5f, 0.01f, 0).Pop();
            for (int i = 0; i < 9; i++) Vine(s, R(-2.9f, 2.9f), 0.42f, -0.2f, R(0.1f, 0.34f), Leaf);
            for (int i = 0; i < 12; i++) s.Leaf(Mix(Pick(Leaf, Moss), Deep, R(0, 0.6f)), 0.3f).Ball(V(-2.8f + i * 0.5f, 0.44f, -0.08f), V(0.3f, 0.12f, 0.16f), 7, 4, 0, 1, true);
        }

        public override void Sign(Sculpt s, int variant)
        {
            s.Paint(Wood, 0.3f).Box(0, 0, -0.045f, 2.5f, 0.52f, 0.07f, 0.025f).Paint(White, 0.45f).Box(0, 0, -0.085f, 2.38f, 0.42f, 0.02f, 0.008f);
            s.Paint(Deep, 0.3f).Text(new[] { "FRUITS", "SEEDS", "HERBS", "WATER" }[variant % 4], V(0.22f, 0, -0.1f), 0.24f, 0.042f);
            s.Push(V(-0.92f, 0, -0.105f)).Paint(new[] { Berry, Gold, Leaf, Water }[variant % 4], 0.4f).Tube(V(0, 0, 0), V(0, 0, -0.02f), 0.13f, -1, 16).Paint(Leaf).Extrude(0.02f, 0, 0, 0.1f, 0.12f, 0.2f, 0.02f, 0.2f).Pop();
            Vine(s, -1.18f, 0.24f, -0.1f, 0.4f, Leaf);
            Vine(s, 1.16f, 0.24f, -0.1f, 0.3f, Moss);
        }
    }
}
