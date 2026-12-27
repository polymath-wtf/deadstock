using TD.Entities;
using TD.Presentation;
using UnityEngine;

namespace TD.Editor
{
    /// <summary>Family grocery of the 1970s: mustard, orange, avocado, wood panels, chrome and a warm evening.</summary>
    public sealed class RetroStyle : StoreStyle
    {
        static readonly Color Cream = Hex(0xF2E3BF), Mustard = Hex(0xE0A32E), Orange = Hex(0xD2602A), Brown = Hex(0x6B3F22), Wood = Hex(0x9A6233),
            Avocado = Hex(0x7F8F3A), Teal = Hex(0x3F9C93), Red = Hex(0xB93426), Chrome = Hex(0xC9CCC8), Black = Hex(0x2A2422), White = Hex(0xF8F1DF), Pink = Hex(0xE79A8B);

        static readonly Color[] Packs = { Mustard, Orange, Avocado, Teal, Red, Cream, White, Pink, Hex(0x3C6E8F), Hex(0xF1C75B) };

        public override string Id => "retro";

        public override void Setup(LevelThemeDef t)
        {
            t.id = Id;
            t.displayName = "Ретро 70-х";
            t.description = "Семейный гастроном: дерево, хром, полосатые стены и старая касса.";
            t.accent = Mustard;
            t.street = Hex(0x4C4642);
            t.rubble = Hex(0x8A6A45);
            t.boards = Wood;
            t.core = Hex(0x7FF3E3);
            t.sunColor = Hex(0xFFD9A0);
            t.sunAngles = new Vector3(48, -38, 0);
            t.sunIntensity = 1.75f;
            t.ambient = Hex(0x9A8F92);
            t.fog = Hex(0xC79A6B);
            t.darkFog = Hex(0x0B0A12);
            t.darkSunIntensity = 0.12f;
            t.darkAmbient = Hex(0x26242F);
            t.lampColor = Hex(0xFFC37A);
            t.exposure = 0.12f;
            t.contrast = 10;
            t.saturation = 12;
            t.filter = Hex(0xFFF3DE);
            t.bloom = 0.55f;
            t.vignette = 0.28f;
        }

        // ---- Goods

        protected override void Good(Sculpt s, int kind, System.Random r, float w, float h)
        {
            Color a = Packs[r.Next(Packs.Length)], b = Packs[r.Next(Packs.Length)];
            float d = Mathf.Min(w, 0.16f);
            if (kind < 42)
            {
                // A cardboard box with a big round label.
                s.Paint(a, 0.15f).Stand(0, 0, 0, w, h, d);
                s.Paint(b, 0.15f).Stand(0, h * 0.18f, 0, w + 0.004f, h * 0.24f, d + 0.004f);
                s.Paint(White, 0.15f).Tube(V(0, h * 0.66f, -d * 0.5f - 0.004f), V(0, h * 0.66f, 0), Mathf.Min(w, h) * 0.26f, -1, 8);
            }
            else if (kind < 72)
            {
                float q = Mathf.Min(w * 0.46f, 0.07f);
                h = Mathf.Min(h, 0.2f);
                s.Paint(Chrome, 0.7f, 0.7f).Can(0, 0, 0, q, h, 8);
                s.Paint(a, 0.3f).Can(0, h * 0.14f, 0, q + 0.004f, h * 0.72f, 8);
                if (h < 0.17f && w > 0.13f) s.Paint(Chrome, 0.7f, 0.7f).Can(0, h, 0, q, h, 8).Paint(a, 0.3f).Can(0, h * 1.14f, 0, q + 0.004f, h * 0.72f, 8);
            }
            else if (kind < 90)
            {
                // Glass bottles with a cap.
                float q = Mathf.Min(w * 0.4f, 0.055f);
                Color glass = r.Next(2) == 0 ? Hex(0x4E7A3A) : r.Next(2) == 0 ? White : Hex(0x7A3E1C);
                s.Paint(glass, 0.85f).Lathe(Vector3.zero, 8, q, 0, q, h * 0.55f, q * 0.38f, h * 0.76f, q * 0.38f, h * 0.94f, 0.001f, h * 0.94f);
                s.Paint(a, 0.4f).Can(0, h * 0.92f, 0, q * 0.5f, h * 0.06f, 6);
                s.Paint(b, 0.2f).Can(0, h * 0.18f, 0, q + 0.003f, h * 0.25f, 8);
            }
            else
            {
                // A jar with a checked lid.
                float q = Mathf.Min(w * 0.46f, 0.075f);
                h = Mathf.Min(h, 0.2f);
                s.Paint(Mix(a, Red, 0.3f), 0.8f).Can(0, 0, 0, q, h * 0.8f, 8);
                s.Paint(White, 0.3f).Can(0, h * 0.8f, 0, q * 0.95f, h * 0.2f, 8);
            }
        }

        void Dots(Sculpt s, float x, float y, float r)
        {
            // Supergraphic circles of the seventies on the side panels.
            float d = Mathf.Sign(x) * 0.004f;
            s.Paint(Orange).Tube(V(x - d * 8, y, 0), V(x + d, y, 0), r, -1, 18);
            s.Paint(Mustard).Tube(V(x - d * 8, y, 0), V(x + d * 2, y, 0), r * 0.72f, -1, 16);
            s.Paint(Cream).Tube(V(x - d * 8, y, 0), V(x + d * 3, y, 0), r * 0.4f, -1, 12);
        }

        public override void Shelf(Sculpt s, int length)
        {
            float w = length - 0.12f;
            Color metal = Pick(Cream, White, Mix(Cream, Mustard, 0.3f)), strip = Pick(Orange, Mustard, Avocado, Teal);
            s.Paint(Brown, 0.25f).Box(0, 0.07f, 0, w - 0.06f, 0.14f, 0.82f);
            s.Paint(metal, 0.35f).Box(0, 0.8f, 0, w - 0.1f, 1.34f, 0.05f, 0);
            float[] y = { 0.15f, 0.6f, 1.05f }, d = { 0.86f, 0.74f, 0.62f };
            for (int i = 0; i < 3; i++)
            {
                s.Paint(metal, 0.4f).Box(0, y[i], 0, w - 0.08f, 0.04f, d[i], 0);
                s.Mirror(k =>
                {
                    s.Paint(strip, 0.3f).Box(0, y[i], k * d[i] * 0.5f, w - 0.08f, 0.06f, 0.02f, 0);
                    s.Paint(White, 0.2f);
                    for (float x = -w * 0.5f + 0.25f; x < w * 0.5f - 0.15f; x += R(0.35f, 0.6f)) s.Box(x, y[i] + 0.005f, k * (d[i] * 0.5f + 0.012f), 0.12f, 0.05f, 0.01f, 0);
                });
                Row(s, w - 0.16f, y[i] + 0.02f, d[i] * 0.5f - 0.11f, 0.37f, 0.82f);
            }
            s.Paint(metal, 0.4f).Box(0, ShelfTop - 0.03f, 0, w - 0.06f, 0.05f, 0.56f);
            s.Mirror(k => s.Paint(strip, 0.3f).Box(0, ShelfTop - 0.03f, k * 0.285f, w - 0.06f, 0.07f, 0.02f, 0));
            // Wooden ends with a rounded top.
            foreach (int e in new[] { -1, 1 })
            {
                float x = e * (w * 0.5f - 0.03f);
                s.Paint(Wood, 0.35f).Wedge(V(x, 0, 0), new Vector2(0.06f, 0.92f), new Vector2(0.06f, 0.6f), ShelfTop - 0.02f);
                s.Paint(Dark(Wood, 0.8f), 0.3f).Box(x, ShelfTop - 0.01f, 0, 0.07f, 0.04f, 0.62f);
                Dots(s, x + e * 0.03f, 0.82f, 0.24f);
            }
            // A few forgotten boxes on the top, low enough for a tower.
            for (int i = 0; i < length; i++)
                if (Chance(0.55f))
                {
                    s.Push(V(R(-w * 0.4f, w * 0.4f), ShelfTop, R(-0.1f, 0.1f)), V(0, R(-40, 40), 0));
                    s.Paint(Pick(Packs), 0.15f).Stand(0, 0, 0, R(0.16f, 0.3f), 0.07f, 0.16f);
                    s.Paint(White, 0.15f).Stand(0, 0.07f, 0, 0.12f, 0.004f, 0.08f).Pop();
                }
            s.Ground(0.5f, 0.35f);
        }

        public override void Fridge(Sculpt s, int length)
        {
            float w = length - 0.12f;
            Color body = Pick(Teal, Hex(0x8FC9C0), Avocado, Hex(0xF0B8A4));
            s.Paint(Black, 0.4f).Box(0, 0.06f, 0, w - 0.1f, 0.12f, 0.74f);
            s.Paint(body, 0.7f).Box(0, 0.24f, 0, w, 0.26f, 0.86f, 0.06f);
            s.Paint(Chrome, 0.85f, 0.8f).Box(0, 0.39f, 0, w + 0.01f, 0.05f, 0.88f, 0.02f);
            // Lit inside with goods behind glass doors.
            s.Paint(White, 0.5f).Box(0, 0.8f, 0, w - 0.12f, 0.8f, 0.1f, 0);
            foreach (float y in new[] { 0.42f, 0.8f })
            {
                s.Paint(Chrome, 0.7f, 0.5f).Box(0, y, 0, w - 0.14f, 0.02f, 0.66f, 0);
                Row(s, w - 0.24f, y + 0.01f, 0.2f, 0.33f, 0.8f);
            }
            s.Mirror(k => s.Glow(Hex(0xFFF1C9), 0.9f, 0.3f).Box(0, 1.14f, k * 0.3f, w - 0.2f, 0.04f, 0.05f, 0));
            int doors = length;
            s.Mirror(k =>
            {
                for (int i = 0; i <= doors; i++) s.Paint(Chrome, 0.85f, 0.8f).Box(-w * 0.5f + 0.05f + i * (w - 0.1f) / doors, 0.78f, k * 0.38f, 0.06f, 0.78f, 0.06f, 0.015f);
                for (int i = 0; i < doors; i++) s.Paint(Chrome, 0.9f, 0.9f).Box(-w * 0.5f + 0.17f + i * (w - 0.1f) / doors, 0.8f, k * 0.43f, 0.03f, 0.34f, 0.04f, 0.01f);
                s.Glass(Hex(0xBFE6E2), 0.22f).Box(0, 0.78f, k * 0.385f, w - 0.1f, 0.74f, 0.01f, 0);
            });
            s.Paint(body, 0.7f).Box(0, 1.31f, 0, w, 0.28f, 0.86f, 0.09f);
            s.Paint(Chrome, 0.85f, 0.8f).Box(0, 1.18f, 0, w + 0.01f, 0.04f, 0.88f, 0.015f);
            s.Mirror(k =>
            {
                s.Paint(Cream, 0.5f).Push(V(0, 0, k * 0.435f), V(0, k > 0 ? 180 : 0, 0)).Text(length > 2 ? "ICE COLD" : "MILK", V(0, 1.32f, 0), 0.15f, 0.03f).Pop();
            });
            // Fans and chrome lines on the top.
            s.Paint(Dark(body, 0.8f), 0.5f).Box(0, ShelfTop - 0.03f, 0, w - 0.24f, 0.05f, 0.58f, 0.02f);
            for (int i = 0; i < length - 1; i++)
            {
                float x = -(length - 2) * 0.5f + i;
                s.Paint(Black, 0.3f).Can(x, ShelfTop - 0.01f, 0, 0.21f, 0.02f, 14);
                s.Paint(Chrome, 0.8f, 0.8f).Torus(V(x, ShelfTop + 0.01f, 0), 0.21f, 0.018f, 14, 4);
                for (int b = 0; b < 4; b++) s.Push(V(x, ShelfTop + 0.012f, 0), V(0, b * 45, 0)).Box(0, 0, 0, 0.4f, 0.012f, 0.02f, 0).Pop();
            }
            s.Ground(0.4f, 0.25f);
        }

        void Basket(Sculpt s, float x, float z, float w, float d, int kind)
        {
            // Slanted box: the back is higher.
            s.Push(V(x, 0.62f, z), V(z > 0 ? 14 : -14, 0, 0));
            s.Paint(Wood, 0.2f).Box(0, 0, 0, w, 0.03f, d, 0);
            s.Paint(Mix(Wood, Cream, 0.25f), 0.2f);
            s.Box(0, 0.08f, d * 0.5f, w, 0.16f, 0.03f, 0).Box(0, 0.08f, -d * 0.5f, w, 0.16f, 0.03f, 0).Box(w * 0.5f, 0.08f, 0, 0.03f, 0.16f, d, 0).Box(-w * 0.5f, 0.08f, 0, 0.03f, 0.16f, d, 0);
            float iw = w - 0.06f, id = d - 0.05f;
            switch (kind)
            {
                case 0: Heap(s, 0, 0.12f, 0, iw, id, 0.055f, Hex(0xE8842A)); break;
                case 1: Heap(s, 0, 0.12f, 0, iw, id, 0.055f, Hex(0xC4281F), 0.6f); break;
                case 2: Heap(s, 0, 0.12f, 0, iw, id, 0.085f, Hex(0x8DB04A), 0.15f); break;
                case 3: Heap(s, 0, 0.12f, 0, iw, id, 0.05f, Hex(0xF0C93A)); break;
                case 4: Heap(s, 0, 0.12f, 0, iw, id, 0.048f, Hex(0x5D2A4E)); break;
                case 5: Heap(s, 0, 0.12f, 0, iw, id, 0.06f, Hex(0xB08A57), 0.05f); break;
                default:
                    // Bananas.
                    for (int i = 0; i < 6; i++)
                    {
                        s.Paint(Mix(Hex(0xF3CF3D), Hex(0xB99527), R(0, 0.4f)), 0.4f);
                        s.Push(V(R(-iw, iw) * 0.3f, 0.15f, R(-id, id) * 0.25f), V(0, R(0, 180), 0)).Torus(V(0, 0, -0.1f), 0.12f, 0.025f, 5, 5, 40, 140).Torus(V(0.02f, 0.03f, -0.07f), 0.12f, 0.025f, 5, 5, 40, 140).Pop();
                    }
                    break;
            }
            s.Pop();
        }

        public override void Produce(Sculpt s)
        {
            s.Paint(Brown, 0.25f).Box(0, 0.28f, 0, 1.8f, 0.56f, 0.76f);
            s.Mirror(k =>
            {
                for (float x = -0.8f; x < 0.85f; x += 0.2f) s.Paint(Mix(Wood, Mustard, R(0, 0.25f)), 0.25f).Box(x, 0.28f, k * 0.39f, 0.18f, 0.5f, 0.025f, 0.008f);
                s.Paint(Avocado, 0.2f).Box(0, 0.56f, k * 0.4f, 1.86f, 0.07f, 0.04f);
                for (int i = 0; i < 3; i++) Basket(s, (i - 1) * 0.61f, k * 0.21f, 0.58f, 0.4f, rnd.Next(7));
            });
            // Price flags on wires.
            for (int i = 0; i < 2; i++)
            {
                float x = i == 0 ? -0.3f : 0.32f;
                s.Paint(Chrome, 0.7f, 0.7f).Can(x, 0.7f, 0, 0.01f, 0.32f, 5);
                s.Push(V(x, 1.06f, 0), V(28, 0, 0)).Paint(White, 0.2f).Box(0, 0, 0, 0.3f, 0.2f, 0.015f, 0).Paint(Red).Text(Pick("19", "25", "49", "7"), V(0, 0, -0.01f), 0.13f, 0.022f).Pop();
            }
            s.Ground(0.4f, 0.35f);
        }

        public override void Checkout(Sculpt s)
        {
            float w = 2.86f;
            s.Paint(Brown, 0.3f).Box(0, 0.05f, 0, w - 0.1f, 0.1f, 0.74f);
            s.Paint(Orange, 0.4f).Box(0, 0.42f, 0, w, 0.66f, 0.8f, 0.04f);
            s.Paint(Mustard, 0.4f).Box(0, 0.5f, 0, w + 0.01f, 0.1f, 0.815f, 0).Paint(Cream, 0.4f).Box(0, 0.37f, 0, w + 0.01f, 0.05f, 0.815f, 0);
            s.Paint(Chrome, 0.8f, 0.7f).Box(0, 0.77f, 0, w + 0.03f, 0.06f, 0.84f, 0.02f);
            // Belt with somebody's groceries.
            s.Paint(Black, 0.35f).Box(-0.45f, 0.8f, 0, 1.75f, 0.03f, 0.56f, 0.01f);
            for (int i = 0; i < 9; i++) s.Paint(Hex(0x3B3431), 0.3f).Box(-1.22f + i * 0.19f, 0.818f, 0, 0.012f, 0.006f, 0.56f, 0);
            for (int i = 0; i < 6; i++)
            {
                Good(s.Push(V(R(-1.2f, 0.2f), 0.82f, R(-0.16f, 0.16f)), V(0, R(-40, 40), 0)), rnd.Next(100), rnd, R(0.12f, 0.2f), R(0.14f, 0.26f));
                s.Pop();
            }
            Register(s, V(0.85f, 0.8f, 0.05f), 0);
            // Lane lamp on a pole.
            s.Paint(Chrome, 0.8f, 0.8f).Can(1.3f, 0.8f, -0.25f, 0.025f, 0.7f, 8);
            s.Glow(Hex(0xFFE2A0), 0.8f, 0.4f).Box(1.3f, 1.62f, -0.25f, 0.3f, 0.3f, 0.16f, 0.04f);
            s.Paint(Red).Text(Pick("1", "2", "3", "4"), V(1.3f, 1.62f, -0.335f), 0.2f, 0.035f);
            // Sweets for those who wait.
            for (int i = 0; i < 6; i++) s.Paint(Packs[rnd.Next(Packs.Length)], 0.3f).Box(-1.3f + i * 0.13f, 0.62f + i % 2 * 0.1f, -0.42f, 0.1f, 0.08f, 0.06f, 0.01f);
            s.Ground(0.4f, 0.3f);
        }

        /// <summary>Mechanical cash register with round keys.</summary>
        public static void Register(Sculpt s, Vector3 at, float yaw)
        {
            s.Push(at, new Vector3(0, yaw, 0));
            s.Paint(Brown, 0.4f).Box(0, 0.07f, 0, 0.5f, 0.14f, 0.42f);
            s.Paint(Chrome, 0.8f, 0.7f).Box(0, 0.07f, -0.215f, 0.42f, 0.09f, 0.01f, 0);
            s.Paint(Hex(0xA8432C), 0.6f).Wedge(V(0, 0.14f, 0), new Vector2(0.44f, 0.38f), new Vector2(0.4f, 0.16f), 0.22f, new Vector2(0, 0.08f));
            s.Paint(Hex(0xA8432C), 0.6f).Box(0, 0.42f, 0.1f, 0.42f, 0.14f, 0.14f, 0.04f);
            s.Glow(Hex(0xFFE9A8), 0.7f).Box(0, 0.43f, 0.025f, 0.3f, 0.08f, 0.01f, 0);
            s.Paint(Black).Text("0.99", V(0, 0.43f, 0.018f), 0.06f, 0.012f);
            for (int i = 0; i < 4; i++)
                for (int j = 0; j < 3; j++)
                    s.Paint(j == 0 && i == 3 ? Red : White, 0.6f).Can(-0.14f + i * 0.09f, 0.2f + j * 0.05f, -0.13f + j * 0.055f, 0.03f, 0.035f, 7);
            s.Paint(Chrome, 0.8f, 0.8f).Tube(V(0.23f, 0.24f, 0.02f), V(0.3f, 0.36f, -0.06f), 0.014f, -1, 6).Paint(Black, 0.6f).Ball(0.3f, 0.37f, -0.07f, 0.03f, 6, 4);
            s.Pop();
        }

        void WoodBox(Sculpt s, float x, float y, float z, float w, float h, float d, float yaw)
        {
            s.Push(V(x, y, z), V(0, yaw, 0));
            s.Paint(Dark(Wood, 0.55f), 0.1f).Stand(0, 0.02f, 0, w - 0.05f, h - 0.04f, d - 0.05f);
            int n = Mathf.Max(2, Mathf.RoundToInt(h / 0.13f));
            for (int i = 0; i < n; i++)
            {
                float q = (i + 0.5f) * h / n, t = h / n - 0.02f;
                s.Paint(Mix(Wood, Cream, R(0.1f, 0.35f)), 0.15f);
                s.Box(0, q, d * 0.5f, w, t, 0.02f, 0).Box(0, q, -d * 0.5f, w, t, 0.02f, 0).Box(w * 0.5f, q, 0, 0.02f, t, d, 0).Box(-w * 0.5f, q, 0, 0.02f, t, d, 0);
            }
            for (int i = 0; i < 4; i++) s.Paint(Mix(Wood, Cream, R(0.15f, 0.4f)), 0.15f).Box(0, h, -d * 0.5f + (i + 0.5f) * d / 4, w, 0.02f, d / 4 - 0.02f, 0);
            s.Pop();
        }

        void Carton(Sculpt s, float x, float y, float z, float w, float h, float d, float yaw)
        {
            s.Push(V(x, y, z), V(0, yaw, 0));
            s.Paint(Mix(Hex(0xC79A62), Hex(0xA87C48), R(0, 1)), 0.1f).Stand(0, 0, 0, w, h, d, 0.012f);
            s.Paint(Hex(0xE2C48F), 0.4f).Box(0, h + 0.002f, 0, w * 0.98f, 0.006f, 0.07f, 0).Box(0, h * 0.8f, -d * 0.5f - 0.002f, 0.07f, h * 0.4f, 0.006f, 0);
            s.Paint(Pick(Red, Teal, Brown), 0.1f).Box(w * 0.22f, h * 0.35f, -d * 0.5f - 0.003f, w * 0.3f, h * 0.25f, 0.006f, 0);
            s.Pop();
        }

        public override void Crates(Sculpt s)
        {
            // A pallet with crates and cartons.
            for (int i = 0; i < 5; i++) s.Paint(Mix(Wood, Cream, R(0.05f, 0.3f)), 0.1f).Box(0, 0.12f, -0.36f + i * 0.18f, 1.84f, 0.03f, 0.14f, 0);
            foreach (float x in new[] { -0.8f, 0, 0.8f }) s.Paint(Dark(Wood), 0.1f).Box(x, 0.055f, 0, 0.12f, 0.1f, 0.84f, 0);
            WoodBox(s, -0.48f, 0.14f, 0, 0.8f, 0.48f, 0.74f, R(-3, 3));
            Carton(s, 0.42f, 0.14f, 0.02f, 0.78f, 0.42f, 0.7f, R(-4, 4));
            if (Chance(0.5f)) Carton(s, -0.45f, 0.63f, 0, 0.62f, 0.4f, 0.58f, R(-12, 12));
            else
            {
                WoodBox(s, -0.5f, 0.63f, 0.02f, 0.62f, 0.34f, 0.56f, R(-9, 9));
                Heap(s, -0.5f, 0.98f, 0.02f, 0.5f, 0.42f, 0.05f, Pick(Orange, Red, Hex(0xF0C93A)));
            }
            Carton(s, 0.3f, 0.57f, 0.05f, 0.5f, 0.3f, 0.45f, R(-14, 14));
            if (Chance(0.6f)) Carton(s, 0.36f, 0.88f, 0, 0.36f, 0.2f, 0.32f, R(-30, 30));
            s.Ground(0.5f, 0.4f);
        }

        public override void Rubble(Sculpt s)
        {
            s.Push(V(0, 0.09f, 0.05f), V(R(-7, 7), R(-20, 20), R(-8, 8))).Paint(Wood, 0.3f).Box(0, 0, 0, 0.86f, 0.05f, 0.5f, 0.01f).Paint(Orange).Can(0.1f, 0.026f, 0, 0.17f, 0.005f, 14).Paint(Mustard).Can(0.1f, 0.028f, 0, 0.11f, 0.006f, 12).Pop();
            s.Push(V(R(-0.1f, 0.1f), 0.17f, -0.12f), V(R(-12, 12), R(30, 70), R(-12, 12))).Paint(Cream, 0.4f).Box(0, 0, 0, 0.8f, 0.03f, 0.3f, 0).Paint(Orange, 0.3f).Box(0, 0, 0.15f, 0.8f, 0.05f, 0.02f, 0).Pop();
            for (int i = 0; i < 6; i++)
            {
                Good(s.Push(V(R(-0.34f, 0.34f), R(0.03f, 0.2f), R(-0.34f, 0.34f)), V(Chance(0.5f) ? 90 : 0, R(0, 360), R(-20, 20))), rnd.Next(100), rnd, R(0.12f, 0.2f), R(0.12f, 0.22f));
                s.Pop();
            }
            Litter(s, 0.44f, 5, White, Mustard, Red);
            s.Ground(0.3f, 0.4f);
        }

        // ---- Shell of the store

        void Panel(Sculpt s, float w, float side)
        {
            // Painted waves of the seventies: cream, then orange, mustard, brown and wood below.
            float z = side * 0.42f;
            s.Paint(Orange).Box(0, 1.24f, z, w, 0.12f, 0.02f, 0).Paint(Mustard).Box(0, 1.1f, z, w, 0.12f, 0.02f, 0).Paint(Avocado).Box(0, 0.97f, z, w, 0.08f, 0.02f, 0);
            for (float x = -w * 0.5f + 0.125f; x < w * 0.5f; x += 0.25f) s.Paint(Mix(Wood, Brown, R(0, 0.5f)), 0.3f).Box(x, 0.45f, z, 0.23f, 0.9f, 0.035f, 0.01f);
            s.Paint(Brown, 0.3f).Box(0, 0.06f, side * 0.44f, w, 0.12f, 0.03f, 0).Box(0, 0.91f, side * 0.435f, w, 0.05f, 0.03f, 0);
        }

        public override void Wall(Sculpt s, int length, int variant)
        {
            float w = length;
            s.Paint(Cream, 0.1f).Box(0, WallTop * 0.5f, 0, w, WallTop, 0.84f, 0);
            Panel(s, w, -1);
            // Brick outside.
            for (int row = 0; row < 8; row++)
                for (float x = -w * 0.5f + (row % 2 == 0 ? 0.25f : 0.125f); x < w * 0.5f - 0.05f; x += 0.5f)
                {
                    float left = Mathf.Max(-w * 0.5f, x - 0.24f), right = Mathf.Min(w * 0.5f, x + 0.24f);
                    s.Paint(Mix(Hex(0x9C4A2E), Hex(0x6F3322), R(0, 1)), 0.05f).Box((left + right) * 0.5f, 0.1f + row * 0.2f, 0.43f, right - left, 0.18f, 0.03f, 0);
                }
            s.Paint(Hex(0x7A4A2B), 0.2f).Box(0, WallTop + 0.03f, 0, w, 0.07f, 0.98f, 0);
            s.Paint(Mustard, 0.25f).Box(0, WallTop + 0.01f, -0.49f, w, 0.05f, 0.03f, 0);
            if (length < 2) return;
            if (variant == 1)
            {
                // Poster with a smiling sun.
                s.Paint(Brown, 0.4f).Box(0, 1.16f, -0.45f, 0.86f, 0.86f, 0.03f).Paint(Teal).Box(0, 1.16f, -0.468f, 0.76f, 0.76f, 0.01f, 0);
                s.Paint(Mustard).Tube(V(0, 1.12f, -0.47f), V(0, 1.12f, -0.48f), 0.2f, -1, 14);
                for (int i = 0; i < 10; i++) s.Push(V(0, 1.12f, -0.474f), V(0, 0, i * 36)).Box(0, 0.28f, 0, 0.05f, 0.09f, 0.006f, 0).Pop();
                s.Paint(Brown).Ball(V(-0.07f, 1.16f, -0.48f), V(0.02f, 0.03f, 0.01f), 6, 4).Ball(V(0.07f, 1.16f, -0.48f), V(0.02f, 0.03f, 0.01f), 6, 4).Box(0, 1.05f, -0.483f, 0.14f, 0.02f, 0.006f, 0);
            }
            else if (variant == 2)
            {
                // Clock with rays.
                for (int i = 0; i < 12; i++) s.Push(V(0, 1.2f, -0.46f), V(0, 0, i * 30)).Paint(i % 2 == 0 ? Wood : Chrome, 0.6f, i % 2).Box(0, 0.32f, 0, 0.035f, i % 2 == 0 ? 0.26f : 0.18f, 0.02f, 0).Pop();
                s.Paint(Brown, 0.5f).Tube(V(0, 1.2f, -0.44f), V(0, 1.2f, -0.5f), 0.24f, -1, 18).Paint(Cream).Tube(V(0, 1.2f, -0.5f), V(0, 1.2f, -0.505f), 0.2f, -1, 18);
                s.Paint(Black).Box(0, 1.26f, -0.51f, 0.02f, 0.13f, 0.006f, 0).Box(0.05f, 1.2f, -0.51f, 0.1f, 0.02f, 0.006f, 0);
            }
            else if (variant == 3)
            {
                // Wall shelf with jars and a lamp.
                s.Paint(Wood, 0.35f).Box(0, 1.02f, -0.56f, 1.3f, 0.05f, 0.24f);
                for (int i = 0; i < 6; i++) { Good(s.Push(V(-0.5f + i * 0.2f, 1.045f, -0.56f)), 40 + rnd.Next(60), rnd, 0.16f, 0.24f); s.Pop(); }
                s.Paint(Orange, 0.5f).Lathe(V(0, 1.5f, -0.62f), 12, 0.2f, 0, 0.12f, 0.14f, 0.03f, 0.17f).Glow(Hex(0xFFE0A0), 1.2f).Ball(0, 1.51f, -0.62f, 0.07f, 8, 5);
            }
        }

        public override void Corner(Sculpt s)
        {
            s.Paint(Brown, 0.3f).Box(0, WallTop * 0.5f, 0, 0.98f, WallTop, 0.98f);
            s.Paint(Orange).Box(0, 1.24f, 0, 1.0f, 0.12f, 1.0f, 0).Paint(Mustard).Box(0, 1.1f, 0, 1.0f, 0.12f, 1.0f, 0).Paint(Avocado).Box(0, 0.97f, 0, 1.0f, 0.08f, 1.0f, 0);
            s.Paint(Hex(0x7A4A2B), 0.2f).Box(0, WallTop + 0.05f, 0, 1.06f, 0.11f, 1.06f);
        }

        public override void Pillar(Sculpt s)
        {
            float h = WallTop + 0.5f;
            s.Paint(Brown, 0.3f).Box(0, 0.12f, 0, 0.92f, 0.24f, 0.92f);
            for (int i = 0; i < 12; i++)
            {
                float a = i * 30;
                s.Push(Vector3.zero, V(0, a, 0)).Paint(i % 2 == 0 ? Wood : Mix(Wood, Brown, 0.4f), 0.35f).Box(0, h * 0.5f, 0.34f, 0.19f, h - 0.1f, 0.05f, 0.015f).Pop();
            }
            foreach ((float y, Color c) in new[] { (1.3f, Orange), (1.45f, Mustard), (1.6f, Cream) }) s.Paint(c, 0.4f).Can(0, y, 0, 0.39f, 0.12f, 18);
            s.Paint(Brown, 0.3f).Box(0, h, 0, 0.8f, 0.12f, 0.8f, 0.04f);
            s.Glow(Hex(0xFFE0A0), 0.9f).Torus(V(0, h - 0.12f, 0), 0.42f, 0.03f, 18, 5);
            // A note board.
            s.Paint(Cream, 0.1f).Box(0, 0.85f, -0.41f, 0.4f, 0.5f, 0.03f).Paint(Red).Text("SALE", V(0, 0.93f, -0.43f), 0.1f, 0.02f).Paint(Brown).Text("-50%", V(0, 0.76f, -0.43f), 0.1f, 0.02f);
            s.Ground(0.5f, 0.3f);
        }

        public override void Entrance(Part p, EntranceKind kind)
        {
            Sculpt s = p.s;
            Part shutter = p.Add("Shutter");
            Sculpt d = shutter.s;
            if (kind == EntranceKind.Vent || kind == EntranceKind.RoofHole) { Hole(s, d, kind); return; }
            float h = WallTop + 0.1f;
            s.Mirror(k => s.Paint(kind == EntranceKind.StorageGate ? Dark(Mustard, 0.8f) : Wood, 0.35f).Box(k * 0.98f, h * 0.5f, 0, 0.12f, h, 0.96f));
            s.Paint(Hex(0x5B4636), 0.1f).Box(0, 0.012f, 0, 1.84f, 0.024f, 1, 0);
            switch (kind)
            {
                case EntranceKind.Door:
                    s.Paint(Orange, 0.3f).Box(0, h + 0.05f, 0, 2.1f, 0.14f, 1.0f);
                    // Striped awning outside.
                    for (int i = 0; i < 8; i++) s.Push(V(-0.91f + i * 0.26f, h, 0.78f), V(24, 0, 0)).Paint(i % 2 == 0 ? Red : White, 0.1f).Box(0, 0, 0, 0.26f, 0.03f, 0.7f, 0).Pop();
                    d.Mirror(k =>
                    {
                        d.Paint(Chrome, 0.8f, 0.7f).Box(k * 0.46f, 0.78f, 0, 0.9f, 0.08f, 0.08f, 0.01f).Box(k * 0.46f, 0.06f, 0, 0.9f, 0.12f, 0.08f, 0.01f).Box(k * 0.46f, 1.6f, 0, 0.9f, 0.1f, 0.08f, 0.01f);
                        d.Box(k * 0.05f, 0.82f, 0, 0.07f, 1.6f, 0.08f, 0.01f).Box(k * 0.88f, 0.82f, 0, 0.07f, 1.6f, 0.08f, 0.01f);
                        d.Paint(White, 0.2f).Box(k * 0.46f, 1.15f, -0.03f, 0.4f, 0.26f, 0.02f, 0).Paint(Red).Text(k < 0 ? "OPEN" : "24 H", V(k * 0.46f, 1.15f, -0.045f), 0.12f, 0.022f);
                        d.Glass(Hex(0xBFE0DC), 0.28f).Box(k * 0.46f, 0.83f, 0, 0.78f, 1.48f, 0.02f, 0);
                    });
                    break;
                case EntranceKind.Window:
                    s.Paint(Wood, 0.35f).Box(0, h, 0, 2.1f, 0.12f, 0.96f);
                    d.Paint(Hex(0x9C4A2E), 0.05f).Box(0, 0.22f, 0, 1.84f, 0.44f, 0.8f).Paint(Cream, 0.3f).Box(0, 0.46f, 0, 1.9f, 0.06f, 0.96f);
                    d.Paint(Wood, 0.35f).Box(0, 1.1f, 0, 0.07f, 1.24f, 0.1f, 0).Box(0, 1.1f, 0, 1.84f, 0.07f, 0.1f, 0);
                    d.Glass(Hex(0xBFE0DC), 0.3f).Box(0, 1.1f, 0, 1.84f, 1.24f, 0.03f, 0);
                    for (int i = 0; i < 4; i++) { Good(d.Push(V(-0.65f + i * 0.42f, 0.49f, -0.2f)), rnd.Next(100), rnd, 0.24f, 0.34f); d.Pop(); }
                    break;
                case EntranceKind.StorageGate:
                    s.Paint(Dark(Mustard, 0.8f), 0.4f).Box(0, h + 0.02f, 0, 2.1f, 0.26f, 0.7f, 0.06f);
                    for (int i = 0; i < 9; i++) d.Paint(Mix(Hex(0x8C8F88), Hex(0x6E6A5C), i % 2), 0.5f, 0.4f).Box(0, 0.1f + i * 0.18f, 0, 1.84f, 0.17f, 0.1f, 0.03f);
                    d.Paint(Red).Text("STORAGE", V(0, 0.95f, -0.06f), 0.2f, 0.035f);
                    break;
                case EntranceKind.Breach:
                    // Cracked bricks around a hole.
                    for (int i = 0; i < 12; i++)
                    {
                        float k = i < 6 ? -1 : 1;
                        s.Push(V(k * R(0.78f, 0.95f), 0.12f + i % 6 * 0.28f, R(-0.25f, 0.25f)), V(R(-14, 14), R(-25, 25), R(-14, 14))).Paint(Mix(Hex(0x9C4A2E), Hex(0x6F3322), R(0, 1)), 0.05f).Box(0, 0, 0, R(0.2f, 0.36f), 0.2f, R(0.4f, 0.7f), 0.02f).Pop();
                    }
                    for (int i = 0; i < 9; i++) d.Push(V(R(-0.7f, 0.7f), 0.15f + i / 3 * 0.42f, R(-0.1f, 0.1f)), V(R(-10, 10), R(-20, 20), R(-10, 10))).Paint(Mix(Hex(0x9C4A2E), Cream, R(0, 0.5f)), 0.05f).Box(0, 0, 0, 0.66f, 0.42f, 0.5f, 0.03f).Pop();
                    break;
            }
        }

        void Hole(Sculpt s, Sculpt lid, EntranceKind kind)
        {
            if (kind == EntranceKind.Vent)
            {
                s.Paint(Black, 0.1f).Box(0, 0.006f, 0, 1.3f, 0.012f, 1.3f, 0);
                s.Paint(Chrome, 0.6f, 0.6f);
                s.Mirror(k => s.Box(k * 0.68f, 0.04f, 0, 0.1f, 0.08f, 1.46f).Box(0, 0.04f, k * 0.68f, 1.46f, 0.08f, 0.1f));
                for (int i = 0; i < 9; i++) lid.Paint(Hex(0x9A9C94), 0.6f, 0.6f).Push(V(0, 0.07f, -0.56f + i * 0.14f), V(28, 0, 0)).Box(0, 0, 0, 1.3f, 0.02f, 0.12f, 0).Pop();
                return;
            }
            // Pieces of the ceiling with a beam of light from above.
            s.Paint(Hex(0x4A3B33), 0.05f).Can(0, 0.002f, 0, 0.95f, 0.01f, 18);
            for (int i = 0; i < 11; i++)
            {
                float a = i * 0.57f + R(-0.2f, 0.2f), r = R(0.55f, 1);
                s.Push(V(Mathf.Cos(a) * r, 0.05f, Mathf.Sin(a) * r), V(R(-20, 20), R(0, 180), R(-20, 20))).Paint(Pick(Cream, White, Wood), 0.05f).Box(0, 0, 0, R(0.2f, 0.45f), 0.06f, R(0.15f, 0.35f), 0.01f).Pop();
            }
            s.Glass(Hex(0xFFE6B0), 0.1f, 1).Tube(V(0, 0.02f, 0), V(0, 4, 0), 0.85f, 0.7f, 18, false);
            lid.Paint(Mustard, 0.2f).Box(0, 0.05f, 0, 1.3f, 0.06f, 1.3f, 0.02f).Paint(Black).Push(V(0, 0.085f, 0), V(90, 0, 0)).Text("!", Vector3.zero, 0.7f, 0.11f).Pop();
        }

        public override void Plank(Sculpt s)
        {
            s.Paint(Mix(Wood, Cream, R(0, 0.3f)), 0.15f).Box(0, 0, 0, 2.16f, 0.22f, 0.07f, 0.015f);
            s.Paint(Dark(Wood, 0.7f), 0.1f).Box(R(-0.4f, 0.4f), 0.03f, -0.037f, 1.2f, 0.012f, 0.004f, 0).Box(R(-0.3f, 0.3f), -0.05f, -0.037f, 0.8f, 0.01f, 0.004f, 0);
            s.Paint(Chrome, 0.7f, 0.8f);
            foreach (float x in new[] { -0.98f, 0.98f }) s.Tube(V(x, 0.05f, -0.03f), V(x, 0.05f, -0.05f), 0.02f, -1, 6).Tube(V(x, -0.05f, -0.03f), V(x, -0.05f, -0.05f), 0.02f, -1, 6);
        }

        // ---- Floor and street

        public override void Floor(Sculpt s, int variant)
        {
            // Checked linoleum, worn in some places.
            for (int i = 0; i < 2; i++)
                for (int j = 0; j < 2; j++)
                {
                    Color c = (i + j) % 2 == 0 ? Hex(0xDCCBA6) : Hex(0xC49A6C);
                    if (variant == 2 && Chance(0.4f)) c = Mix(c, Hex(0x8A6A4C), 0.35f);
                    s.Paint(Mix(c, Hex(0x8A6A48), R(0, 0.12f)), 0.45f);
                    float x = -0.5f + i, z = -0.5f + j, h = 0.492f;
                    if (variant == 1 && i == j) s.Push(V(x, 0.001f, z)).Paint(Hex(0xB98A3E), 0.4f).Face(V(0, -1, 0), V(-0.22f, 0, 0), V(0, 0, -0.22f), V(0.22f, 0, 0), V(0, 0, 0.22f)).Paint(Mix(c, Hex(0x8A6A48), 0.05f), 0.45f).Pop();
                    s.Face(V(x, -1, z), V(x - h, 0, z - h), V(x + h, 0, z - h), V(x + h, 0, z + h), V(x - h, 0, z + h));
                }
            s.Paint(Hex(0x7D5A3C), 0.1f).Face(V(0, -1, 0), V(-1, -0.006f, -1), V(1, -0.006f, -1), V(1, -0.006f, 1), V(-1, -0.006f, 1));
        }

        public override void Decal(Sculpt s, int variant)
        {
            switch (variant)
            {
                case 0: Litter(s, 0.9f, 9, White, Mustard, Pink, Cream); break;
                case 1:
                    // A spilled can of paint-red sauce.
                    s.Paint(Hex(0x9E2B1C), 0.75f);
                    for (int i = 0; i < 6; i++) s.Can(R(-0.35f, 0.35f), 0.003f + i * 0.0007f, R(-0.35f, 0.35f), R(0.08f, 0.3f), 0.004f, 14);
                    s.Push(V(0.4f, 0.08f, 0.1f), V(0, 30, 90)).Paint(Chrome, 0.7f, 0.7f).Can(0, 0, 0, 0.08f, 0.2f, 10).Paint(Red).Can(0, 0.03f, 0, 0.084f, 0.14f, 10).Pop();
                    break;
                case 2:
                    // Round rug with rings.
                    foreach ((float r, Color c) in new[] { (0.95f, Brown), (0.85f, Orange), (0.65f, Mustard), (0.45f, Cream), (0.25f, Orange) }) s.Paint(c, 0.02f).Can(0, 0.003f, 0, r, 0.018f - r * 0.01f, 26);
                    break;
                default:
                    // Shopping basket on its side.
                    s.Push(V(0, 0.16f, 0), V(0, R(0, 360), 78)).Paint(Red, 0.4f).Wedge(V(0, -0.14f, 0), new Vector2(0.34f, 0.24f), new Vector2(0.44f, 0.32f), 0.02f);
                    for (int i = 0; i < 5; i++) { float y = -0.12f + i * 0.06f, k = 0.34f + i * 0.02f; s.Mirror(q => s.Box(0, y, q * k * 0.36f, k, 0.02f, 0.015f, 0).Box(q * k * 0.5f, y, 0, 0.015f, 0.02f, k * 0.72f, 0)); }
                    s.Paint(Chrome, 0.8f, 0.8f).Push(V(0, 0.13f, 0), V(90, 0, 0)).Torus(Vector3.zero, 0.2f, 0.01f, 10, 4, 0, 180).Pop().Pop();
                    Litter(s, 0.6f, 3, White, Mustard);
                    break;
            }
        }

        public override void Ground(Sculpt s, int variant)
        {
            Color asphalt = Hex(0x5A5350);
            for (int i = 0; i < 2; i++)
                for (int j = 0; j < 2; j++)
                {
                    float x = -1 + i * 2, z = -1 + j * 2;
                    s.Paint(Mix(asphalt, Hex(0x463F3D), R(0, 0.5f)), 0.12f).Face(V(x, -1, z), V(x - 1, 0, z - 1), V(x + 1, 0, z - 1), V(x + 1, 0, z + 1), V(x - 1, 0, z + 1));
                }
            if (variant == 0) s.Paint(Hex(0xE9D9A8), 0.1f).Box(0, 0.004f, 0, 0.14f, 0.004f, 3, 0);
            else if (variant == 1) for (int i = 0; i < 5; i++) Tuft(s, R(-1.8f, 1.8f), 0, R(-1.8f, 1.8f), 0.24f, Avocado, 4);
            else if (variant == 2) { s.Paint(Hex(0x3C3634), 0.5f).Can(0.4f, 0.001f, -0.3f, 0.42f, 0.006f, 16).Paint(Hex(0x6E6660), 0.4f, 0.4f).Torus(V(0.4f, 0.004f, -0.3f), 0.42f, 0.03f, 16, 4); }
        }

        void Wheel(Sculpt s, float x, float z, float r)
        {
            float k = Mathf.Sign(x);
            s.Paint(Black, 0.2f).Tube(V(x - k * 0.1f, r, z), V(x + k * 0.1f, r, z), r, -1, 14).Paint(White, 0.3f).Tube(V(x, r, z), V(x + k * 0.105f, r, z), r * 0.72f, -1, 14).Paint(Chrome, 0.85f, 0.8f).Tube(V(x, r, z), V(x + k * 0.115f, r, z), r * 0.5f, -1, 12);
        }

        void Car(Sculpt s, Color c)
        {
            // A long station wagon with wooden sides.
            s.Paint(c, 0.75f, 0.1f).Box(0, 0.52f, 0, 1.6f, 0.42f, 4.1f, 0.09f);
            s.Paint(Wood, 0.4f).Box(0, 0.5f, -0.3f, 1.63f, 0.2f, 2.9f, 0.01f);
            s.Paint(Black, 0.85f).Wedge(V(0, 0.72f, -0.55f), new Vector2(1.46f, 2.7f), new Vector2(1.18f, 2.1f), 0.46f);
            s.Paint(c, 0.75f, 0.1f).Box(0, 1.2f, -0.55f, 1.24f, 0.07f, 2.16f, 0.03f);
            foreach (float z in new[] { 0.62f, -0.55f, -1.62f }) s.Mirror(k => s.Push(V(k * 0.66f, 0.95f, z), V(0, 0, k * 17)).Box(0, 0, 0, 0.06f, 0.52f, 0.09f, 0.01f).Pop());
            s.Paint(Chrome, 0.9f, 0.9f).Box(0, 0.38f, 2.08f, 1.66f, 0.13f, 0.1f, 0.03f).Box(0, 0.38f, -2.08f, 1.66f, 0.13f, 0.1f, 0.03f).Box(0, 0.6f, 2.06f, 1.1f, 0.14f, 0.03f, 0);
            s.Mirror(k => s.Glow(Hex(0xFFEBB8), 0.4f).Tube(V(k * 0.64f, 0.6f, 2.02f), V(k * 0.64f, 0.6f, 2.09f), 0.1f, -1, 10).Glow(Hex(0xC23220), 0.3f).Box(k * 0.68f, 0.6f, -2.06f, 0.16f, 0.16f, 0.03f, 0));
            foreach (float z in new[] { 1.3f, -1.3f }) { Wheel(s, 0.74f, z, 0.3f); Wheel(s, -0.74f, z, 0.3f); }
            s.Paint(Chrome, 0.8f, 0.7f).Mirror(k => s.Box(k * 0.42f, 1.29f, -0.6f, 0.04f, 0.05f, 1.7f, 0.01f)).Paint(Hex(0xB8864B), 0.3f).Box(0, 1.4f, -0.7f, 0.74f, 0.2f, 0.9f, 0.03f);
        }

        public override void Street(Sculpt s, int variant)
        {
            switch (variant)
            {
                case 0: Car(s, Pick(Mustard, Avocado, Teal, Red)); break;
                case 1:
                    // Lamp post with two globes.
                    s.Paint(Hex(0x3B4A42), 0.4f, 0.3f).Lathe(Vector3.zero, 10, 0.18f, 0, 0.18f, 0.1f, 0.08f, 0.25f, 0.05f, 0.5f, 0.045f, 3.1f, 0.001f, 3.1f).Tube(V(-0.5f, 2.9f, 0), V(0.5f, 2.9f, 0), 0.03f, -1, 6);
                    s.Mirror(k => s.Glow(Hex(0xFFD58A), 1.3f).Ball(k * 0.5f, 3.1f, 0, 0.18f, 10, 7).Paint(Hex(0x3B4A42), 0.4f).Can(k * 0.5f, 2.88f, 0, 0.08f, 0.08f, 8));
                    break;
                case 2:
                    // Phone booth.
                    s.Paint(Red, 0.5f).Box(0, 0.06f, 0, 0.94f, 0.12f, 0.94f).Box(0, 2.2f, 0, 0.98f, 0.24f, 0.98f, 0.04f);
                    s.Mirror(k => { s.Paint(Red, 0.5f).Box(k * 0.43f, 1.1f, 0.43f, 0.08f, 2, 0.08f, 0).Box(k * 0.43f, 1.1f, -0.43f, 0.08f, 2, 0.08f, 0); s.Box(k * 0.43f, 0.7f, 0, 0.05f, 0.05f, 0.8f, 0).Box(k * 0.43f, 1.4f, 0, 0.05f, 0.05f, 0.8f, 0); });
                    s.Glow(Hex(0xFFF0C0), 0.9f, 0.6f).Box(0, 2.2f, -0.495f, 0.7f, 0.15f, 0.01f, 0).Paint(Black).Text("PHONE", V(0, 2.2f, -0.503f), 0.1f, 0.02f);
                    s.Paint(Black, 0.6f).Box(0, 1.25f, 0.36f, 0.3f, 0.42f, 0.12f).Paint(Chrome, 0.8f, 0.8f).Tube(V(0, 1.3f, 0.3f), V(0, 1.3f, 0.28f), 0.09f, -1, 12);
                    s.Glass(Hex(0xBFE0DC), 0.18f).Box(0.43f, 1.1f, 0, 0.02f, 1.9f, 0.8f, 0).Box(-0.43f, 1.1f, 0, 0.02f, 1.9f, 0.8f, 0).Box(0, 1.1f, 0.43f, 0.8f, 1.9f, 0.02f, 0);
                    break;
                case 3:
                    // Autumn tree in a round bed.
                    s.Paint(Hex(0x8A6A54), 0.1f).Torus(V(0, 0.08f, 0), 0.72f, 0.09f, 16, 6).Paint(Hex(0x4A3224), 0.05f).Can(0, 0.02f, 0, 0.68f, 0.06f, 16);
                    s.Paint(Brown, 0.1f).Tube(V(0, 0, 0), V(0.08f, 1.5f, 0.05f), 0.14f, 0.09f, 8).Tube(V(0.08f, 1.4f, 0.05f), V(0.6f, 2.1f, 0.2f), 0.07f, 0.03f, 6).Tube(V(0.05f, 1.3f, 0.05f), V(-0.5f, 2, -0.1f), 0.07f, 0.03f, 6);
                    foreach ((Vector3 q, float r) in new[] { (V(0, 1.9f, 0), 0.75f), (V(0.62f, 1.8f, 0.2f), 0.52f), (V(-0.55f, 1.75f, -0.1f), 0.55f) }) Bush(s, q, r, Pick(Hex(0xD98A2B), Hex(0xC4602A), Hex(0xB99A35)), 5);
                    for (int i = 0; i < 9; i++) s.Paint(Pick(Orange, Mustard)).Push(V(R(-1.1f, 1.1f), 0.01f, R(-1.1f, 1.1f)), V(0, R(0, 180), 0)).Box(0, 0, 0, 0.09f, 0.006f, 0.06f, 0).Pop();
                    break;
                default:
                    // Trolleys under a small sign and a bin.
                    for (int i = 0; i < 3; i++) Cart(s, V(-0.3f, 0, -0.7f + i * 0.34f), 0);
                    s.Paint(Avocado, 0.4f).Lathe(V(0.75f, 0, 0), 12, 0.24f, 0, 0.28f, 0.7f, 0.3f, 0.72f, 0.2f, 0.9f, 0.001f, 0.92f).Paint(Black).Box(0.75f, 0.72f, -0.25f, 0.26f, 0.1f, 0.06f, 0.01f);
                    break;
            }
            s.Ground(0.5f, 0.3f);
        }

        /// <summary>Wire shopping cart that rolls along z.</summary>
        public static void Cart(Sculpt s, Vector3 at, float yaw, float scale = 1)
        {
            s.Push(at, new Vector3(0, yaw, 0), scale);
            Color wire = Chrome;
            s.Paint(wire, 0.8f, 0.8f);
            for (int i = 0; i < 5; i++)
            {
                float y = 0.46f + i * 0.1f, w = 0.42f + i * 0.02f, zf = 0.38f + i * 0.02f, zb = -0.38f;
                s.Mirror(k => s.Box(k * w * 0.5f, y, (zf + zb) * 0.5f, 0.014f, 0.014f, zf - zb, 0));
                s.Box(0, y, zf, w, 0.014f, 0.014f, 0).Box(0, y, zb, w, 0.014f, 0.014f, 0);
            }
            for (int i = 0; i < 7; i++) s.Mirror(k => s.Box(k * 0.225f, 0.66f, -0.36f + i * 0.125f, 0.012f, 0.42f, 0.012f, 0));
            for (int i = 0; i < 4; i++) s.Box(-0.18f + i * 0.12f, 0.66f, 0.41f, 0.012f, 0.42f, 0.012f, 0).Box(-0.18f + i * 0.12f, 0.45f, 0, 0.012f, 0.012f, 0.78f, 0);
            s.Mirror(k => s.Tube(V(k * 0.2f, 0.45f, -0.36f), V(k * 0.23f, 0.98f, -0.5f), 0.016f, -1, 6).Tube(V(k * 0.2f, 0.45f, -0.3f), V(k * 0.2f, 0.14f, -0.36f), 0.016f, -1, 6).Tube(V(k * 0.2f, 0.16f, -0.36f), V(k * 0.2f, 0.16f, 0.36f), 0.016f, -1, 6));
            s.Paint(Red, 0.6f).Tube(V(-0.26f, 0.98f, -0.5f), V(0.26f, 0.98f, -0.5f), 0.026f, -1, 8);
            s.Mirror(k => { foreach (float z in new[] { -0.36f, 0.34f }) s.Paint(Black, 0.3f).Tube(V(k * 0.2f - 0.02f, 0.07f, z), V(k * 0.2f + 0.02f, 0.07f, z), 0.07f, -1, 10); });
            s.Pop();
        }

        public override void Building(Sculpt s, int variant)
        {
            float h = 4.2f + variant * 1.1f;
            Color wall = new[] { Hex(0xB5653C), Hex(0xCBB083), Hex(0x8C7A52) }[variant % 3];
            s.Paint(wall, 0.05f).Box(0, h * 0.5f, 0, 7.8f, h, 6, 0);
            s.Push(V(0, 0, -3));
            s.Paint(Dark(wall, 0.75f), 0.1f).Box(0, 0.2f, -0.05f, 7.9f, 0.4f, 0.1f, 0).Box(0, h - 0.1f, -0.15f, 8, 0.34f, 0.3f, 0).Box(0, 2.35f, -0.08f, 7.9f, 0.14f, 0.16f, 0);
            for (float y = 3.2f; y < h - 0.7f; y += 1.35f)
                for (int i = 0; i < 5; i++) Pane(s, -3 + i * 1.5f, y, 0.8f, 0.95f, Cream, Chance(0.45f) ? Hex(0xFFCF7A) : Hex(0x2C3A42), Chance(0.45f) ? 0.7f : 0);
            // Shop on the ground floor.
            Pane(s, -2.2f, 1.2f, 2.4f, 1.4f, Brown, Hex(0xFFD98C), 0.6f);
            Pane(s, 2.2f, 1.2f, 2.4f, 1.4f, Brown, Hex(0xFFD98C), 0.45f);
            s.Paint(Teal, 0.4f).Box(0, 1.05f, -0.05f, 1, 2.1f, 0.1f);
            for (int i = 0; i < 16; i++) s.Push(V(-3.75f + i * 0.5f, 2.1f, -0.42f), V(-26, 0, 0)).Paint(i % 2 == 0 ? new[] { Red, Avocado, Orange }[variant % 3] : White, 0.1f).Box(0, 0, 0, 0.5f, 0.04f, 0.9f, 0).Pop();
            s.Paint(Brown, 0.3f).Box(0, 2.7f, -0.14f, 4.4f, 0.6f, 0.12f).Paint(Mustard).Text(new[] { "BAKERY", "RECORDS", "DISCO BAR" }[variant % 3], V(0, 2.7f, -0.21f), 0.4f, 0.07f);
            s.Pop();
            s.Paint(Dark(wall, 0.55f), 0.05f).Box(0, h + 0.03f, 0, 7.4f, 0.08f, 5.6f, 0);
            s.Paint(Hex(0x9A4B32), 0.05f).Box(2.6f, h + 0.5f, 1, 0.7f, 1, 0.7f, 0);
            s.Paint(Wood, 0.1f).Lathe(V(-2, h + 0.5f, 0.6f), 12, 0.8f, 0, 0.8f, 1.1f, 0.001f, 1.6f);
            s.Mirror(k => s.Box(-2 + k * 0.5f, h + 0.25f, 0.6f, 0.1f, 0.5f, 0.1f, 0));
        }

        public override void Facade(Sculpt s)
        {
            s.Paint(Orange, 0.4f).Box(0, 0, -0.12f, 6, 0.86f, 0.2f, 0.09f).Paint(Mustard, 0.4f).Box(0, 0, -0.17f, 5.8f, 0.68f, 0.14f, 0.06f).Paint(Brown, 0.4f).Box(0, 0, -0.2f, 5.6f, 0.52f, 0.12f, 0.04f);
            s.Glow(Hex(0xFFE9B0), 1.1f).Text("SUNNY MART", V(0, 0, -0.275f), 0.36f, 0.07f, true);
            for (int i = 0; i < 20; i++) s.Mirror(k => s.Glow(Hex(0xFFC860), 1.2f, 0.6f).Ball(-2.85f + i * 0.3f, k * 0.38f, -0.25f, 0.035f, 6, 4));
        }

        public override void Sign(Sculpt s, int variant)
        {
            string text = new[] { "GROCERIES", "FRESH MILK", "BARGAIN", "FROZEN" }[variant % 4];
            Color c = new[] { Teal, Orange, Red, Avocado }[variant % 4];
            s.Paint(White, 0.3f).Box(0, 0, -0.05f, 2.7f, 0.52f, 0.08f, 0.04f).Paint(c, 0.3f).Box(0, 0, -0.08f, 2.58f, 0.42f, 0.06f, 0.03f);
            s.Paint(White, 0.3f).Text(text, V(0, 0, -0.115f), 0.24f, 0.045f);
            s.Mirror(k => s.Paint(Mustard, 0.3f).Tube(V(k * 1.36f, 0, -0.02f), V(k * 1.36f, 0, -0.12f), 0.16f, -1, 14).Paint(c, 0.3f).Tube(V(k * 1.36f, 0, -0.1f), V(k * 1.36f, 0, -0.13f), 0.09f, -1, 12));
        }
    }
}
