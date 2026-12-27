using TD.Entities;
using TD.Presentation;
using UnityEngine;

namespace TD.Editor
{
    /// <summary>Night konbini of a neon city: dark steel, light strips, holograms, vertical signs in kanji and katakana.</summary>
    public sealed class CyberStyle : StoreStyle
    {
        static readonly Color Steel = Hex(0x2B3147), Dim = Hex(0x1D2233), Light = Hex(0x57607F), Pale = Hex(0xA9B4D6), Black = Hex(0x12141F),
            Cyan = Hex(0x2FE0FF), Magenta = Hex(0xFF2E8C), Violet = Hex(0x8C52FF), Yellow = Hex(0xFFD93B), Lime = Hex(0x74FF7A), Amber = Hex(0xFF8B2E), White = Hex(0xE8F0FF);

        static readonly Color[] Neon = { Cyan, Magenta, Violet, Yellow, Lime, Amber };
        static readonly Color[] Packs = { Hex(0xE23B78), Hex(0x25A9C9), Hex(0xE9C53A), Hex(0x6D49D8), Hex(0xE8ECF7), Hex(0x2C3350), Hex(0x3FBF77), Hex(0xE8743A) };
        static readonly string[] Words = { "ラーメン", "スーラ", "コンビニ", "アメ", "ドア" }, Kanji = { "日本", "大王", "円山", "本田", "中水", "木人" };

        public override string Id => "cyberpunk";

        public override void Setup(LevelThemeDef t)
        {
            t.id = Id;
            t.displayName = "Киберпанк";
            t.description = "Ночной комбини: неон, голограммы, вывески на катакане и мокрый асфальт.";
            t.accent = Cyan;
            t.street = Hex(0x1A1D2B);
            t.rubble = Hex(0x4A5270);
            t.boards = Hex(0x5B6485);
            t.core = Hex(0x5CF2FF);
            t.sunColor = Hex(0x9FB4FF);
            t.sunAngles = new Vector3(58, 34, 0);
            t.sunIntensity = 1.05f;
            t.ambient = Hex(0x6E6AA8);
            t.fog = Hex(0x191433);
            t.darkFog = Hex(0x05040C);
            t.darkSunIntensity = 0.1f;
            t.darkAmbient = Hex(0x1E1C38);
            t.lampColor = Hex(0xFF5FB4);
            t.lampIntensity = 9;
            t.figureLight = new Color(0.62f, 0.56f, 0.6f);
            t.exposure = 0.25f;
            t.contrast = 14;
            t.saturation = 18;
            t.filter = Hex(0xF2F0FF);
            t.bloom = 0.95f;
            t.vignette = 0.34f;
        }

        // ---- Goods

        protected override void Good(Sculpt s, int kind, System.Random r, float w, float h)
        {
            Color a = Packs[r.Next(Packs.Length)], n = Neon[r.Next(Neon.Length)];
            float d = Mathf.Min(w, 0.15f);
            if (kind < 34)
            {
                // Box with a glowing label.
                s.Paint(a, 0.5f).Stand(0, 0, 0, w, h, d);
                s.Glow(n, 0.55f).Box(0, h * 0.62f, -d * 0.5f - 0.002f, w * 0.7f, h * 0.22f, 0.006f, 0);
                s.Paint(Black, 0.4f).Box(0, h * 0.2f, -d * 0.5f - 0.002f, w * 0.7f, h * 0.07f, 0.006f, 0);
            }
            else if (kind < 64)
            {
                // Energy cans.
                float q = Mathf.Min(w * 0.42f, 0.055f);
                h = Mathf.Min(h, 0.2f);
                s.Paint(a, 0.8f, 0.6f).Can(0, 0, 0, q, h, 8);
                s.Glow(n, 0.7f).Can(0, h * 0.4f, 0, q + 0.003f, h * 0.16f, 8);
                s.Paint(Pale, 0.8f, 0.9f).Can(0, h, 0, q * 0.8f, 0.008f, 8);
            }
            else if (kind < 84)
            {
                // Cup of instant ramen.
                float q = Mathf.Min(w * 0.45f, 0.075f);
                h = Mathf.Min(h, 0.17f);
                s.Paint(White, 0.3f).Can(0, 0, 0, q * 0.78f, h, 9, q).Paint(a, 0.3f).Can(0, h * 0.25f, 0, q * 0.86f, h * 0.4f, 9, q * 0.95f).Paint(Hex(0xE23B4A), 0.3f).Can(0, h, 0, q * 1.04f, 0.012f, 9);
            }
            else
            {
                // Bottle of something that glows.
                float q = Mathf.Min(w * 0.36f, 0.05f);
                s.Glow(n, 0.5f).Lathe(Vector3.zero, 7, q, 0, q, h * 0.6f, q * 0.4f, h * 0.78f, q * 0.4f, h * 0.9f).Paint(Black, 0.5f).Can(0, h * 0.88f, 0, q * 0.55f, h * 0.08f, 6);
            }
        }

        /// <summary>Column of signs from the top down, readable from the front.</summary>
        static void Column(Sculpt s, string text, float x, float top, float z, float size, float stroke, bool neon)
        {
            for (int i = 0; i < text.Length; i++) s.Text(text[i].ToString(), V(x, top - size * (0.55f + i * 1.2f), z), size, stroke, neon);
        }

        public override void Shelf(Sculpt s, int length)
        {
            float w = length - 0.12f;
            Color led = Pick(Cyan, Magenta, Violet, Lime);
            s.Paint(Black, 0.6f, 0.4f).Box(0, 0.07f, 0, w, 0.14f, 0.86f, 0.03f);
            s.Mirror(k => s.Glow(led, 1).Box(0, 0.045f, k * 0.432f, w - 0.1f, 0.025f, 0.012f, 0));
            s.Paint(Dim, 0.5f, 0.3f).Box(0, 0.8f, 0, w - 0.1f, 1.32f, 0.07f, 0);
            float[] y = { 0.15f, 0.6f, 1.05f }, d = { 0.86f, 0.74f, 0.62f };
            for (int i = 0; i < 3; i++)
            {
                s.Paint(Steel, 0.6f, 0.5f).Box(0, y[i], 0, w - 0.08f, 0.04f, d[i], 0);
                s.Mirror(k =>
                {
                    s.Paint(Black, 0.7f).Box(0, y[i], k * d[i] * 0.5f, w - 0.08f, 0.07f, 0.02f, 0);
                    s.Glow(led, 1.1f, i == 1 && Chance(0.25f) ? 0.7f : 0).Box(0, y[i] - 0.024f, k * (d[i] * 0.5f + 0.012f), w - 0.12f, 0.014f, 0.01f, 0);
                    // Digital prices.
                    for (float x = -w * 0.5f + 0.25f; x < w * 0.5f - 0.15f; x += R(0.35f, 0.6f)) s.Glow(Pick(Yellow, Cyan, White), 0.6f).Box(x, y[i] + 0.012f, k * (d[i] * 0.5f + 0.012f), 0.1f, 0.03f, 0.008f, 0);
                });
                Row(s, w - 0.16f, y[i] + 0.02f, d[i] * 0.5f - 0.1f, 0.36f, 0.82f);
            }
            s.Paint(Steel, 0.6f, 0.5f).Box(0, ShelfTop - 0.035f, 0, w - 0.04f, 0.07f, 0.58f, 0.02f);
            s.Mirror(k => s.Glow(led, 1.2f).Box(0, ShelfTop - 0.035f, k * 0.292f, w - 0.1f, 0.025f, 0.012f, 0));
            foreach (int e in new[] { -1, 1 })
            {
                float x = e * (w * 0.5f - 0.03f);
                s.Paint(Dim, 0.6f, 0.5f).Wedge(V(x, 0.02f, 0), new Vector2(0.06f, 0.9f), new Vector2(0.06f, 0.6f), ShelfTop - 0.03f);
                // Lightbox with kanji on the end.
                s.Paint(Black, 0.6f).Box(x + e * 0.035f, 0.85f, 0, 0.03f, 0.92f, 0.38f, 0.01f);
                s.Push(V(x + e * 0.054f, 0, 0), V(0, e > 0 ? -90 : 90, 0));
                s.Glow(led, 1.3f);
                Column(s, Pick(Kanji), 0, 1.28f, -0.004f, 0.32f, 0.04f, false);
                s.Pop();
            }
            // Cable tray on the top.
            s.Paint(Black, 0.4f).Box(0, ShelfTop + 0.012f, 0, w - 0.3f, 0.025f, 0.16f, 0);
            s.Paint(Light, 0.5f, 0.6f);
            for (float x = -w * 0.5f + 0.35f; x < w * 0.5f - 0.2f; x += 0.42f) s.Box(x, ShelfTop + 0.02f, 0, 0.05f, 0.04f, 0.2f, 0);
            s.Mirror(k => s.Paint(k > 0 ? Magenta : Cyan, 0.4f).Box(0, ShelfTop + 0.03f, k * 0.035f, w - 0.34f, 0.018f, 0.025f, 0));
            s.Ground(0.4f, 0.25f);
        }

        public override void Fridge(Sculpt s, int length)
        {
            float w = length - 0.12f;
            s.Paint(Black, 0.6f, 0.3f).Box(0, 0.07f, 0, w - 0.04f, 0.14f, 0.8f);
            s.Paint(Steel, 0.7f, 0.5f).Box(0, 0.78f, 0, w - 0.06f, 1.3f, 0.5f, 0.02f);
            // One vending machine per meter on both sides.
            s.Mirror(k =>
            {
                for (int i = 0; i < length; i++)
                {
                    Color body = Pick(Hex(0xD6336C), Hex(0x1F8FB5), Hex(0xE8ECF7), Hex(0x5B3CC4), Hex(0xE0A422)), n = Pick(Cyan, Magenta, White, Yellow);
                    s.Push(V(-length * 0.5f + 0.5f + i, 0, k * 0.24f), V(0, k > 0 ? 180 : 0, 0));
                    s.Paint(body, 0.75f, 0.1f).Box(-0.41f, 0.79f, -0.1f, 0.07f, 1.32f, 0.2f, 0.02f).Box(0.41f, 0.79f, -0.1f, 0.07f, 1.32f, 0.2f, 0.02f).Box(0, 1.41f, -0.1f, 0.88f, 0.1f, 0.2f, 0.02f).Box(0, 0.27f, -0.1f, 0.8f, 0.26f, 0.2f, 0.02f);
                    s.Paint(Black, 0.5f).Box(0, 0.23f, -0.205f, 0.5f, 0.1f, 0.01f, 0);
                    s.Glow(Hex(0xCFEFFF), 0.5f).Box(0, 0.88f, -0.02f, 0.76f, 0.94f, 0.02f, 0);
                    for (int r = 0; r < 3; r++)
                    {
                        s.Paint(Pale, 0.7f, 0.7f).Box(0, 0.52f + r * 0.28f, -0.08f, 0.74f, 0.015f, 0.12f, 0);
                        for (int c = 0; c < 6; c++)
                        {
                            Color can = Pick(Packs);
                            float x = -0.3f + c * 0.12f;
                            s.Paint(can, 0.7f, 0.4f).Can(x, 0.53f + r * 0.28f, -0.09f, 0.042f, 0.17f, 7);
                            s.Glow(Pick(Neon), 0.5f).Box(x, 0.5f + r * 0.28f, -0.145f, 0.06f, 0.02f, 0.008f, 0);
                        }
                    }
                    s.Glow(n, 1.1f, Chance(0.2f) ? 0.8f : 0).Box(0, 1.41f, -0.205f, 0.8f, 0.03f, 0.01f, 0);
                    s.Glass(Hex(0x9FE8FF), 0.14f, 0.1f).Box(0, 0.88f, -0.18f, 0.76f, 0.96f, 0.01f, 0);
                    s.Pop();
                }
            });
            // Roof with fans and a red lamp.
            s.Paint(Dim, 0.6f, 0.4f).Box(0, ShelfTop - 0.02f, 0, w - 0.1f, 0.05f, 0.7f, 0.02f);
            for (int i = 0; i < length; i++)
            {
                float x = -length * 0.5f + 0.5f + i;
                if (i % 2 == 0) { s.Paint(Black, 0.4f).Can(x, ShelfTop, 0, 0.24f, 0.015f, 14); s.Paint(Light, 0.6f, 0.7f).Torus(V(x, ShelfTop + 0.02f, 0), 0.24f, 0.018f, 14, 4); for (int b = 0; b < 3; b++) s.Push(V(x, ShelfTop + 0.02f, 0), V(0, b * 60, 0)).Box(0, 0, 0, 0.46f, 0.014f, 0.03f, 0).Pop(); }
                else
                {
                    s.Paint(Light, 0.5f, 0.6f);
                    for (int b = 0; b < 5; b++) s.Box(x, ShelfTop + 0.015f, -0.2f + b * 0.1f, 0.5f, 0.02f, 0.04f, 0);
                    s.Glow(Magenta, 1).Box(x + 0.34f, ShelfTop + 0.02f, 0, 0.05f, 0.03f, 0.3f, 0);
                }
            }
            s.Ground(0.35f, 0.2f);
        }

        public override void Produce(Sculpt s)
        {
            // Sushi and ramen bar with a moving belt.
            Color led = Pick(Cyan, Magenta, Amber);
            s.Paint(Dim, 0.6f, 0.3f).Box(0, 0.35f, 0, 1.82f, 0.66f, 0.76f, 0.04f);
            s.Mirror(k =>
            {
                s.Glow(led, 1).Box(0, 0.1f, k * 0.385f, 1.7f, 0.02f, 0.01f, 0).Box(0, 0.6f, k * 0.385f, 1.7f, 0.02f, 0.01f, 0);
                s.Push(V(0, 0, k * 0.385f), V(0, k > 0 ? 180 : 0, 0)).Glow(led, 1.1f).Text(Pick(Words), V(0, 0.35f, -0.008f), 0.26f, 0.03f).Pop();
            });
            s.Paint(Steel, 0.7f, 0.5f).Box(0, 0.71f, 0, 1.88f, 0.06f, 0.84f, 0.02f).Paint(Black, 0.5f).Box(0, 0.745f, 0, 1.76f, 0.02f, 0.7f, 0);
            for (int i = 0; i < 4; i++)
                for (int j = 0; j < 2; j++)
                {
                    float x = -0.66f + i * 0.44f, z = -0.17f + j * 0.34f;
                    s.Paint(Pick(White, Hex(0xE23B4A), Hex(0x25A9C9)), 0.7f).Can(x, 0.755f, z, 0.1f, 0.025f, 12, 0.15f);
                    if (Chance(0.6f))
                        for (int q = -1; q <= 1; q += 2)
                        {
                            s.Push(V(x + q * 0.05f, 0.78f, z), V(0, 10, 0));
                            s.Paint(White, 0.1f).Stand(0, 0, 0, 0.06f, 0.04f, 0.13f, 0.012f).Paint(Pick(Hex(0xFF7A4D), Hex(0xE8455A), Yellow), 0.6f).Stand(0, 0.04f, 0, 0.068f, 0.022f, 0.15f, 0.008f).Paint(Black, 0.4f).Stand(0, 0.005f, 0, 0.072f, 0.06f, 0.025f).Pop();
                        }
                    else s.Paint(Hex(0x9C2F2A), 0.5f).Lathe(V(x, 0.78f, z), 10, 0.05f, 0, 0.1f, 0.07f).Paint(Hex(0xE8A24A), 0.6f).Can(x, 0.83f, z, 0.09f, 0.01f, 10).Paint(White, 0.3f).Ball(x + 0.03f, 0.845f, z, 0.025f, 6, 4);
                }
            // Holographic price.
            s.Glass(led, 0.22f, 1, 1).Box(0, 1.06f, 0, 0.5f, 0.26f, 0.01f, 0);
            s.Glow(White, 0.9f).Text(Pick("99", "240", "88"), V(0, 1.06f, -0.012f), 0.16f, 0.022f);
            s.Ground(0.35f, 0.2f);
        }

        public override void Checkout(Sculpt s)
        {
            float w = 2.86f;
            s.Paint(Black, 0.6f).Box(0, 0.05f, 0, w - 0.1f, 0.1f, 0.76f);
            s.Paint(Steel, 0.7f, 0.4f).Box(0, 0.44f, 0, w, 0.66f, 0.8f, 0.05f);
            s.Mirror(k => { s.Glow(Cyan, 1.1f).Box(0, 0.16f, k * 0.405f, w - 0.16f, 0.025f, 0.012f, 0); s.Glow(Magenta, 1).Box(0, 0.7f, k * 0.405f, w - 0.16f, 0.02f, 0.012f, 0); });
            s.Glow(Yellow, 0.9f).Text("コンビニ", V(-0.6f, 0.43f, -0.41f), 0.3f, 0.035f);
            s.Paint(Pale, 0.8f, 0.8f).Box(0, 0.785f, 0, w + 0.02f, 0.05f, 0.84f, 0.015f);
            s.Paint(Black, 0.5f).Box(-0.45f, 0.815f, 0, 1.75f, 0.02f, 0.54f, 0);
            s.Mirror(k => s.Glow(Cyan, 0.9f).Box(-0.45f, 0.822f, k * 0.29f, 1.75f, 0.014f, 0.02f, 0));
            for (int i = 0; i < 6; i++)
            {
                Good(s.Push(V(R(-1.2f, 0.15f), 0.825f, R(-0.15f, 0.15f)), V(0, R(-40, 40), 0)), rnd.Next(100), rnd, R(0.12f, 0.2f), R(0.14f, 0.24f));
                s.Pop();
            }
            // Scanner gate and a hologram of the bill.
            s.Paint(Dim, 0.7f, 0.5f).Box(0.42f, 1.05f, 0.33f, 0.08f, 0.5f, 0.08f, 0.02f).Box(0.42f, 1.05f, -0.33f, 0.08f, 0.5f, 0.08f, 0.02f).Box(0.42f, 1.31f, 0, 0.09f, 0.07f, 0.74f, 0.02f);
            s.Glow(Hex(0xFF3344), 1.2f).Box(0.42f, 1.27f, 0, 0.03f, 0.012f, 0.6f, 0);
            s.Paint(Dim, 0.7f, 0.5f).Box(1, 0.92f, 0.1f, 0.4f, 0.22f, 0.3f, 0.04f);
            s.Glow(Lime, 0.8f).Box(1, 0.95f, -0.052f, 0.3f, 0.1f, 0.01f, 0);
            s.Glass(Cyan, 0.25f, 1, 1).Push(V(1, 1.28f, 0.05f), V(12, 0, 0)).Box(0, 0, 0, 0.52f, 0.36f, 0.01f, 0).Glow(White, 0.8f);
            for (int i = 0; i < 4; i++) s.Box(-0.05f - i % 2 * 0.03f, 0.1f - i * 0.065f, -0.01f, 0.32f - i % 2 * 0.06f, 0.02f, 0.004f, 0);
            s.Pop();
            s.Ground(0.35f, 0.2f);
        }

        void TechBox(Sculpt s, float x, float y, float z, float w, float h, float d, float yaw, Color c, Color n)
        {
            s.Push(V(x, y, z), V(0, yaw, 0));
            s.Paint(c, 0.5f, 0.3f).Box(0, h * 0.5f, 0, w, h, d, 0.04f);
            s.Paint(Dark(c, 0.6f), 0.5f, 0.4f);
            s.Mirror(k => { s.Box(k * w * 0.36f, h * 0.5f, 0, 0.07f, h + 0.02f, d + 0.02f, 0.01f); });
            s.Glow(n, 1).Box(0, h * 0.72f, -d * 0.5f - 0.004f, w * 0.5f, 0.02f, 0.01f, 0).Box(0, h * 0.72f, d * 0.5f + 0.004f, w * 0.5f, 0.02f, 0.01f, 0).Box(0, h + 0.004f, 0, w * 0.4f, 0.01f, 0.03f, 0);
            s.Paint(Pale, 0.7f, 0.7f).Box(0, h * 0.4f, -d * 0.5f - 0.015f, w * 0.26f, 0.05f, 0.03f, 0.01f);
            s.Pop();
        }

        public override void Crates(Sculpt s)
        {
            s.Paint(Black, 0.5f, 0.3f).Box(0, 0.06f, 0, 1.84f, 0.1f, 0.84f, 0.02f);
            s.Mirror(k => { for (int i = 0; i < 9; i++) s.Paint(i % 2 == 0 ? Yellow : Black, 0.4f).Box(-0.82f + i * 0.205f, 0.07f, k * 0.422f, 0.2f, 0.06f, 0.01f, 0); });
            Color a = Pick(Hex(0x3F4A73), Hex(0x6B3A6E), Hex(0x2F6A78)), b = Pick(Hex(0xC9782F), Hex(0x4A5278), Hex(0xB23A62));
            TechBox(s, -0.46f, 0.11f, 0, 0.84f, 0.5f, 0.76f, R(-2, 2), a, Pick(Neon));
            TechBox(s, 0.46f, 0.11f, 0, 0.82f, 0.42f, 0.72f, R(-4, 4), b, Pick(Neon));
            TechBox(s, -0.4f, 0.61f, 0, 0.66f, 0.4f, 0.56f, R(-10, 10), b, Pick(Neon));
            if (Chance(0.6f)) TechBox(s, 0.42f, 0.53f, 0.02f, 0.54f, 0.34f, 0.46f, R(-20, 20), a, Pick(Neon));
            else
            {
                // Barrels with coolant.
                foreach (float x in new[] { 0.26f, 0.64f })
                {
                    s.Paint(Light, 0.6f, 0.6f).Can(x, 0.53f, 0, 0.16f, 0.44f, 12).Glow(Lime, 1).Can(x, 0.68f, 0, 0.165f, 0.12f, 12);
                    s.Paint(Black, 0.4f).Torus(V(x, 0.97f, 0), 0.14f, 0.02f, 12, 4);
                }
            }
            s.Ground(0.4f, 0.3f);
        }

        public override void Rubble(Sculpt s)
        {
            Color n = Pick(Neon);
            s.Push(V(0, 0.1f, 0.05f), V(R(-7, 7), R(-25, 25), R(-9, 9))).Paint(Steel, 0.6f, 0.5f).Box(0, 0, 0, 0.88f, 0.05f, 0.5f, 0.01f).Glow(n, 0.9f, 1).Box(0, 0, -0.256f, 0.8f, 0.02f, 0.01f, 0).Pop();
            s.Push(V(0.05f, 0.2f, -0.12f), V(R(-14, 14), R(40, 80), R(-14, 14))).Paint(Dim, 0.6f, 0.5f).Box(0, 0, 0, 0.82f, 0.05f, 0.3f, 0.01f).Glow(n, 0.8f, 1).Box(0, 0.028f, 0, 0.5f, 0.01f, 0.04f, 0).Pop();
            for (int i = 0; i < 6; i++)
            {
                Good(s.Push(V(R(-0.34f, 0.34f), R(0.03f, 0.2f), R(-0.34f, 0.34f)), V(Chance(0.5f) ? 90 : 0, R(0, 360), R(-20, 20))), rnd.Next(100), rnd, R(0.12f, 0.2f), R(0.12f, 0.2f));
                s.Pop();
            }
            s.Paint(Black, 0.4f).Cable(0.016f, 3, V(-0.4f, 0.02f, -0.2f), V(-0.2f, 0.26f, 0.05f), V(0.15f, 0.22f, 0.2f), V(0.42f, 0.02f, 0.3f));
            s.Ground(0.3f, 0.3f);
        }

        // ---- Shell

        public override void Wall(Sculpt s, int length, int variant)
        {
            float w = length;
            s.Paint(Dim, 0.5f, 0.2f).Box(0, WallTop * 0.5f, 0, w, WallTop, 0.84f, 0);
            for (float x = -w * 0.5f + 0.5f; x < w * 0.5f; x += 1)
            {
                s.Paint(Mix(Steel, Light, R(0, 0.25f)), 0.55f, 0.35f).Box(x, 0.98f, -0.43f, 0.94f, 1.2f, 0.05f, 0.02f);
                s.Paint(Mix(Steel, Dim, 0.4f), 0.5f, 0.35f).Box(x, 0.2f, -0.44f, 0.94f, 0.3f, 0.07f, 0.02f);
                s.Paint(Steel, 0.4f, 0.4f).Box(x, 0.85f, 0.43f, 0.94f, 1.5f, 0.05f, 0.02f);
            }
            s.Glow(Cyan, 1).Box(0, 0.36f, -0.47f, w, 0.025f, 0.012f, 0);
            s.Paint(Steel, 0.6f, 0.5f).Box(0, WallTop + 0.03f, 0, w, 0.07f, 0.98f, 0);
            s.Glow(Magenta, 1.2f).Box(0, WallTop + 0.03f, -0.495f, w, 0.03f, 0.014f, 0).Box(0, WallTop + 0.068f, 0.36f, w, 0.012f, 0.04f, 0);
            if (length < 2) return;
            Color n = Pick(Neon);
            if (variant == 0)
            {
                // Pipes with a valve.
                foreach (float y in new[] { 0.62f, 0.75f }) s.Paint(y > 0.7f ? Light : Hex(0x7A4A3A), 0.6f, 0.7f).Tube(V(-w * 0.5f, y, -0.53f), V(w * 0.5f, y, -0.53f), 0.04f, -1, 8);
                s.Paint(Pale, 0.6f, 0.7f).Box(-0.6f, 0.69f, -0.52f, 0.08f, 0.26f, 0.12f, 0.02f).Box(0.6f, 0.69f, -0.52f, 0.08f, 0.26f, 0.12f, 0.02f);
                s.Paint(Hex(0xE23B4A), 0.5f).Push(V(0.2f, 0.75f, -0.62f), V(90, 0, 0)).Torus(Vector3.zero, 0.08f, 0.014f, 12, 5).Pop();
            }
            else if (variant == 1)
            {
                // Advertising screen with an anime face made of simple shapes.
                s.Paint(Black, 0.7f).Box(0, 1.1f, -0.49f, 1.5f, 0.9f, 0.08f, 0.03f);
                s.Glow(Hex(0x5B2A9E), 0.7f).Box(0, 1.1f, -0.533f, 1.4f, 0.8f, 0.01f, 0);
                s.Glow(Hex(0xFFD9C8), 0.6f).Tube(V(-0.32f, 1.06f, -0.535f), V(-0.32f, 1.06f, -0.545f), 0.23f, -1, 16);
                s.Glow(Cyan, 0.9f).Tube(V(-0.32f, 1.17f, -0.54f), V(-0.32f, 1.17f, -0.55f), 0.2f, -1, 3).Box(-0.52f, 1.02f, -0.545f, 0.08f, 0.42f, 0.01f, 0).Box(-0.12f, 1.02f, -0.545f, 0.08f, 0.42f, 0.01f, 0);
                s.Glow(Magenta, 1).Box(-0.4f, 1.05f, -0.553f, 0.06f, 0.08f, 0.008f, 0).Box(-0.24f, 1.05f, -0.553f, 0.06f, 0.08f, 0.008f, 0);
                s.Glow(Yellow, 1.2f).Text("スーラ", V(0.34f, 1.22f, -0.55f), 0.22f, 0.03f).Glow(White, 0.8f).Text("+100", V(0.34f, 0.94f, -0.55f), 0.15f, 0.022f);
            }
            else if (variant == 2)
            {
                // Lightboxes hanging side by side.
                for (int i = 0; i < 3; i++)
                {
                    Color c = Neon[(rnd.Next(6) + i) % 6];
                    float x = -0.6f + i * 0.6f, h = 0.94f - i % 2 * 0.14f;
                    s.Paint(Black, 0.6f).Box(x, 1.05f, -0.55f, 0.4f, h, 0.16f, 0.03f).Glow(c, 0.75f, i == 1 ? 0.7f : 0).Box(x, 1.05f, -0.635f, 0.34f, h - 0.08f, 0.01f, 0);
                    s.Paint(Black, 0.3f);
                    Column(s, Kanji[(i * 2 + rnd.Next(6)) % 6], x, 1.44f - i % 2 * 0.06f, -0.645f, 0.3f, 0.04f, false);
                }
            }
            else
            {
                // Neon word on the bare panels.
                s.Glow(n, 1.4f).Text(Pick("ラーメン", "コンビニ", "メトロ"), V(0, 1.16f, -0.5f), 0.36f, 0.035f, true);
                s.Glow(n == Cyan ? Magenta : Cyan, 1.2f).Tube(V(-0.8f, 0.86f, -0.5f), V(0.8f, 0.86f, -0.5f), 0.015f, -1, 5).Tube(V(-0.8f, 1.46f, -0.5f), V(0.8f, 1.46f, -0.5f), 0.015f, -1, 5);
            }
        }

        public override void Corner(Sculpt s)
        {
            s.Paint(Steel, 0.6f, 0.4f).Box(0, WallTop * 0.5f + 0.05f, 0, 1, WallTop + 0.1f, 1, 0.08f);
            foreach (float y in new[] { 0.36f, 1.2f, WallTop + 0.02f }) s.Glow(y < 1 ? Cyan : Magenta, 1.1f).Box(0, y, 0, 1.01f, 0.025f, 1.01f, 0.004f);
            s.Paint(Black, 0.5f).Box(0, WallTop + 0.12f, 0, 0.6f, 0.06f, 0.6f, 0.02f).Glow(Hex(0xFF3344), 1.5f, 1).Ball(0, WallTop + 0.2f, 0, 0.07f, 8, 5);
        }

        public override void Pillar(Sculpt s)
        {
            float h = WallTop + 0.5f;
            Color n = Pick(Magenta, Cyan, Amber);
            s.Paint(Dim, 0.6f, 0.5f).Box(0, h * 0.5f, 0, 0.7f, h, 0.7f, 0.1f);
            s.Paint(Steel, 0.6f, 0.5f).Box(0, 0.14f, 0, 0.92f, 0.28f, 0.92f, 0.05f).Box(0, h - 0.05f, 0, 0.86f, 0.12f, 0.86f, 0.04f);
            s.Glow(n, 1.1f).Box(0, 0.29f, 0, 0.8f, 0.02f, 0.8f, 0);
            for (int side = 0; side < 4; side++)
            {
                s.Push(Vector3.zero, V(0, side * 90, 0));
                if (side % 2 == 0)
                {
                    s.Paint(Black, 0.6f).Box(0, 1.22f, -0.42f, 0.5f, 1.5f, 0.14f, 0.03f).Glow(n, 0.35f).Box(0, 1.22f, -0.493f, 0.42f, 1.42f, 0.01f, 0);
                    s.Glow(White, 1.3f);
                    Column(s, Pick("日本円", "大王水", "中山田"), 0, 1.9f, -0.505f, 0.36f, 0.045f, true);
                }
                else
                {
                    s.Paint(Black, 0.5f).Tube(V(-0.12f, 0.3f, -0.38f), V(-0.12f, h - 0.1f, -0.38f), 0.03f, -1, 6).Paint(Light, 0.6f, 0.6f).Tube(V(0.02f, 0.3f, -0.38f), V(0.02f, h - 0.1f, -0.38f), 0.04f, -1, 6);
                    s.Glow(Cyan, 1).Box(0.2f, 1.2f, -0.355f, 0.03f, 1.5f, 0.02f, 0);
                }
                s.Pop();
            }
            s.Ground(0.4f, 0.2f);
        }

        public override void Entrance(Part p, EntranceKind kind)
        {
            Sculpt s = p.s;
            Sculpt d = p.Add("Shutter").s;
            float h = WallTop + 0.1f;
            if (kind == EntranceKind.Vent)
            {
                s.Paint(Black, 0.1f).Box(0, 0.006f, 0, 1.3f, 0.012f, 1.3f, 0).Glow(Magenta, 0.4f).Box(0, 0.01f, 0, 0.9f, 0.012f, 0.9f, 0);
                s.Paint(Steel, 0.6f, 0.6f).Mirror(k => s.Box(k * 0.68f, 0.05f, 0, 0.12f, 0.1f, 1.48f, 0.02f).Box(0, 0.05f, k * 0.68f, 1.48f, 0.1f, 0.12f, 0.02f));
                d.Paint(Light, 0.6f, 0.6f);
                for (int i = 0; i < 7; i++) d.Box(-0.54f + i * 0.18f, 0.07f, 0, 0.05f, 0.05f, 1.3f, 0.01f).Box(0, 0.075f, -0.54f + i * 0.18f, 1.3f, 0.03f, 0.03f, 0);
                return;
            }
            if (kind == EntranceKind.RoofHole)
            {
                s.Paint(Black, 0.6f).Can(0, 0.002f, 0, 0.95f, 0.01f, 18);
                for (int i = 0; i < 10; i++)
                {
                    float a = i * 0.63f, r = R(0.6f, 1);
                    s.Push(V(Mathf.Cos(a) * r, 0.05f, Mathf.Sin(a) * r), V(R(-20, 20), R(0, 180), R(-20, 20))).Paint(Pick(Steel, Light, Dim), 0.5f, 0.4f).Box(0, 0, 0, R(0.2f, 0.45f), 0.05f, R(0.15f, 0.35f), 0.01f).Pop();
                }
                s.Paint(Black, 0.4f).Cable(0.02f, 4, V(-0.4f, 4, 0.2f), V(-0.2f, 2.4f, 0.1f), V(-0.35f, 1.2f, 0)).Glow(Yellow, 1.5f, 1).Ball(-0.35f, 1.18f, 0, 0.04f, 6, 4);
                s.Glass(Violet, 0.12f, 1).Tube(V(0, 0.02f, 0), V(0, 4, 0), 0.85f, 0.7f, 18, false);
                d.Paint(Yellow, 0.4f).Box(0, 0.06f, 0, 1.3f, 0.06f, 1.3f, 0.02f).Paint(Black).Push(V(0, 0.095f, 0), V(90, 0, 0)).Text("!", Vector3.zero, 0.7f, 0.11f).Pop();
                return;
            }
            s.Paint(Black, 0.5f).Box(0, 0.012f, 0, 1.84f, 0.024f, 1, 0);
            Color n = kind == EntranceKind.Door ? Cyan : kind == EntranceKind.Window ? Magenta : Amber;
            s.Mirror(k => { s.Paint(Steel, 0.6f, 0.5f).Box(k * 0.96f, h * 0.5f, 0, 0.14f, h, 0.96f, 0.03f); s.Glow(n, 1.2f).Box(k * 0.885f, h * 0.5f, -0.4f, 0.014f, h - 0.1f, 0.03f, 0).Box(k * 0.885f, h * 0.5f, 0.4f, 0.014f, h - 0.1f, 0.03f, 0); });
            if (kind != EntranceKind.Breach) s.Paint(Steel, 0.6f, 0.5f).Box(0, h + 0.05f, 0, 2.1f, 0.16f, 0.98f, 0.03f);
            switch (kind)
            {
                case EntranceKind.Door:
                    s.Paint(Black, 0.6f).Box(0, h + 0.32f, 0.3f, 1.5f, 0.4f, 0.12f, 0.03f).Push(V(0, 0, 0.37f), V(0, 180, 0)).Glow(Cyan, 1.3f).Text("コンビニ", V(0, h + 0.32f, 0), 0.27f, 0.03f, true).Pop();
                    d.Mirror(k =>
                    {
                        d.Paint(Light, 0.7f, 0.7f).Box(k * 0.44f, 0.06f, 0, 0.86f, 0.1f, 0.08f, 0.01f).Box(k * 0.44f, 1.68f, 0, 0.86f, 0.1f, 0.08f, 0.01f).Box(k * 0.04f, 0.87f, 0, 0.05f, 1.6f, 0.08f, 0.01f);
                        d.Glow(Cyan, 1).Box(k * 0.44f, 1, -0.02f, 0.7f, 0.03f, 0.02f, 0);
                        d.Glass(Cyan, 0.22f, 0.4f, 0.4f).Box(k * 0.44f, 0.87f, 0, 0.8f, 1.5f, 0.02f, 0);
                    });
                    break;
                case EntranceKind.Window:
                    d.Paint(Steel, 0.6f, 0.4f).Box(0, 0.24f, 0, 1.8f, 0.48f, 0.7f, 0.03f).Glow(Magenta, 1).Box(0, 0.49f, -0.3f, 1.7f, 0.02f, 0.03f, 0);
                    d.Glass(Magenta, 0.18f, 0.4f, 0.8f).Box(0, 1.12f, 0, 1.8f, 1.24f, 0.03f, 0);
                    d.Paint(Light, 0.6f, 0.6f).Box(0, 1.12f, 0, 0.05f, 1.24f, 0.08f, 0);
                    d.Glow(White, 0.9f).Text("24 H", V(-0.45f, 1.2f, -0.03f), 0.22f, 0.028f);
                    break;
                case EntranceKind.StorageGate:
                    for (int i = 0; i < 6; i++) d.Paint(i % 2 == 0 ? Steel : Light, 0.6f, 0.5f).Box(0, 0.15f + i * 0.28f, 0, 1.8f, 0.26f, 0.12f, 0.03f);
                    for (int i = 0; i < 9; i++) d.Push(V(-0.8f + i * 0.2f, 0.16f, -0.065f), V(0, 0, 30)).Paint(i % 2 == 0 ? Yellow : Black, 0.4f).Box(0, 0, 0, 0.14f, 0.24f, 0.01f, 0).Pop();
                    d.Glow(Amber, 1.2f).Text("GATE 7", V(0, 0.98f, -0.07f), 0.24f, 0.035f);
                    break;
                case EntranceKind.Breach:
                    for (int i = 0; i < 12; i++)
                    {
                        float k = i < 6 ? -1 : 1;
                        s.Push(V(k * R(0.76f, 0.92f), 0.14f + i % 6 * 0.28f, R(-0.3f, 0.3f)), V(R(-25, 25), R(-30, 30), R(-25, 25))).Paint(Pick(Dim, Steel, Light), 0.5f, 0.4f).Box(0, 0, 0, R(0.2f, 0.4f), 0.16f, R(0.3f, 0.6f), 0.02f).Pop();
                    }
                    s.Glow(Yellow, 1.4f, 1).Ball(-0.72f, 1.1f, -0.3f, 0.035f, 6, 4).Ball(0.7f, 0.7f, 0.3f, 0.035f, 6, 4);
                    for (int i = 0; i < 6; i++) d.Push(V(R(-0.3f, 0.3f), 0.2f + i * 0.27f, R(-0.1f, 0.1f)), V(R(-10, 10), R(-10, 10), R(-9, 9))).Paint(Pick(Steel, Light, Dim), 0.5f, 0.4f).Box(0, 0, 0, 1.5f, 0.3f, 0.3f, 0.03f).Pop();
                    break;
            }
        }

        public override void Plank(Sculpt s)
        {
            s.Paint(Mix(Light, Steel, R(0, 0.7f)), 0.6f, 0.6f).Box(0, 0, 0, 2.16f, 0.22f, 0.07f, 0.015f);
            for (int i = 0; i < 4; i++) s.Push(V(-0.3f + i * 0.2f, 0, -0.037f), V(0, 0, 30)).Paint(i % 2 == 0 ? Yellow : Black, 0.4f).Box(0, 0, 0, 0.1f, 0.2f, 0.006f, 0).Pop();
            foreach (float x in new[] { -0.98f, 0.98f }) s.Paint(Pale, 0.8f, 0.9f).Tube(V(x, 0, -0.03f), V(x, 0, -0.055f), 0.035f, -1, 6).Glow(Hex(0xFF3344), 1, 0.6f).Box(x * 0.86f, 0, -0.04f, 0.03f, 0.08f, 0.01f, 0);
        }

        // ---- Floor and street

        public override void Floor(Sculpt s, int variant)
        {
            Color a = Hex(0x3A4160), b = Hex(0x333955);
            for (int i = 0; i < 2; i++)
                for (int j = 0; j < 2; j++)
                {
                    float x = -0.5f + i, z = -0.5f + j, h = 0.485f;
                    s.Paint(Mix(a, b, (i + j) % 2 + R(-0.2f, 0.2f)), 0.62f, 0.25f).Face(V(x, -1, z), V(x - h, 0, z - h), V(x + h, 0, z - h), V(x + h, 0, z + h), V(x - h, 0, z + h));
                    if (variant == 2 && i == j)
                    {
                        s.Paint(Dark(b, 0.8f), 0.5f, 0.5f);
                        for (int k = 0; k < 5; k++) s.Box(x, 0.003f, z - 0.32f + k * 0.16f, 0.72f, 0.004f, 0.05f, 0);
                    }
                }
            // Light under the seams.
            Color seam = variant == 1 ? Magenta : Hex(0x2B8FD0);
            s.Glow(seam, variant == 3 ? 0.12f : 0.45f).Face(V(0, -1, 0), V(-1, -0.008f, -1), V(1, -0.008f, -1), V(1, -0.008f, 1), V(-1, -0.008f, 1));
            if (variant != 3) return;
            // Way sign on the floor.
            for (int i = 0; i < 3; i++) s.Push(V(-0.5f, 0.004f, -0.72f + i * 0.2f)).Glow(Yellow, 0.4f).Box(-0.09f, 0, 0, 0.2f, 0.004f, 0.05f, 0).Box(0.09f, 0, 0, 0.2f, 0.004f, 0.05f, 0).Pop();
        }

        public override void Decal(Sculpt s, int variant)
        {
            switch (variant)
            {
                case 0: Litter(s, 0.9f, 9, Hex(0xE23B78), White, Cyan, Yellow); break;
                case 1:
                    // Puddle that mirrors the signs.
                    s.Paint(Hex(0x232A48), 0.97f, 0.7f);
                    for (int i = 0; i < 6; i++) s.Can(R(-0.4f, 0.4f), 0.003f + i * 0.0006f, R(-0.4f, 0.4f), R(0.15f, 0.42f), 0.003f, 16);
                    break;
                case 2:
                    // Projected circle with a word.
                    s.Glass(Cyan, 0.3f, 1).Torus(V(0, 0.012f, 0), 0.85f, 0.02f, 28, 3).Torus(V(0, 0.012f, 0), 0.74f, 0.01f, 28, 3).Push(V(0, 0.014f, 0), V(90, 0, 0)).Text("コンビニ", Vector3.zero, 0.28f, 0.035f).Pop();
                    break;
                default:
                    // Broken cleaning robot with a wire.
                    s.Push(V(0, 0, 0), V(0, R(0, 360), 0)).Paint(White, 0.7f).Lathe(Vector3.zero, 16, 0.3f, 0.03f, 0.32f, 0.1f, 0.26f, 0.17f, 0.001f, 0.19f).Paint(Black, 0.6f).Can(0, 0.17f, 0, 0.1f, 0.03f, 12).Glow(Hex(0xFF3344), 1.4f, 1).Torus(V(0, 0.2f, 0), 0.08f, 0.012f, 12, 4).Pop();
                    s.Paint(Black, 0.4f).Cable(0.014f, 4, V(0.3f, 0.05f, 0), V(0.55f, 0.02f, 0.2f), V(0.5f, 0.02f, 0.55f), V(0.8f, 0.02f, 0.7f));
                    break;
            }
        }

        public override void Ground(Sculpt s, int variant)
        {
            Color wet = Hex(0x232739);
            for (int i = 0; i < 2; i++)
                for (int j = 0; j < 2; j++)
                {
                    float x = -1 + i * 2, z = -1 + j * 2;
                    s.Paint(Mix(wet, Hex(0x1A1D2C), R(0, 0.8f)), 0.75f, 0.1f).Face(V(x, -1, z), V(x - 1, 0, z - 1), V(x + 1, 0, z - 1), V(x + 1, 0, z + 1), V(x - 1, 0, z + 1));
                }
            if (variant == 0) for (int i = 0; i < 4; i++) s.Glow(White, 0.18f).Box(0, 0.004f, -1.5f + i, 0.16f, 0.004f, 0.6f, 0);
            else if (variant == 1) { s.Paint(Hex(0x2A3052), 0.98f, 0.8f); for (int i = 0; i < 5; i++) s.Can(R(-0.8f, 0.8f), 0.002f + i * 0.0005f, R(-0.8f, 0.8f), R(0.3f, 0.8f), 0.003f, 18); }
            else if (variant == 2) { s.Paint(Black, 0.5f, 0.5f).Box(0.5f, 0.004f, 0.4f, 1.2f, 0.008f, 0.6f, 0).Glow(Amber, 0.35f); for (int i = 0; i < 6; i++) s.Box(0.02f + i * 0.19f, 0.01f, 0.4f, 0.05f, 0.004f, 0.5f, 0); }
        }

        void Car(Sculpt s, Color c, Color n)
        {
            // Hover car: a low wedge over a pool of light.
            s.Paint(c, 0.85f, 0.4f).Box(0, 0.55f, 0, 1.6f, 0.28f, 3.9f, 0.1f).Wedge(V(0, 0.6f, 1.2f), new Vector2(1.5f, 1.5f), new Vector2(1.3f, 1), 0.2f, new Vector2(0, -0.2f));
            s.Paint(Black, 0.95f, 0.2f).Wedge(V(0, 0.68f, -0.25f), new Vector2(1.42f, 2.2f), new Vector2(1.05f, 1.1f), 0.46f, new Vector2(0, -0.15f));
            s.Paint(c, 0.85f, 0.4f).Box(0, 1.15f, -0.4f, 1, 0.05f, 1, 0.02f).Box(0, 0.98f, -1.8f, 1.6f, 0.05f, 0.3f, 0.02f);
            s.Mirror(k =>
            {
                s.Paint(c, 0.85f, 0.4f).Box(k * 0.7f, 0.82f, -1.8f, 0.06f, 0.3f, 0.24f, 0.02f);
                s.Paint(Dim, 0.7f, 0.6f).Box(k * 0.8f, 0.42f, 1.2f, 0.22f, 0.22f, 0.8f, 0.06f).Box(k * 0.8f, 0.42f, -1.2f, 0.22f, 0.22f, 0.8f, 0.06f);
                s.Glow(n, 1.5f).Box(k * 0.8f, 0.3f, 1.2f, 0.16f, 0.02f, 0.7f, 0).Box(k * 0.8f, 0.3f, -1.2f, 0.16f, 0.02f, 0.7f, 0).Box(k * 0.81f, 0.56f, 0, 0.01f, 0.03f, 3.4f, 0);
                s.Glow(White, 1.4f).Box(k * 0.55f, 0.56f, 1.95f, 0.4f, 0.05f, 0.03f, 0);
            });
            s.Glow(Hex(0xFF2438), 1.5f).Box(0, 0.6f, -1.955f, 1.4f, 0.04f, 0.02f, 0);
            s.Glass(n, 0.28f, 1).Box(0, 0.02f, 0, 1.3f, 0.01f, 3.3f, 0);
        }

        public override void Street(Sculpt s, int variant)
        {
            switch (variant)
            {
                case 0: Car(s, Pick(Hex(0xB02A5E), Hex(0x2A3C8F), Hex(0xD8DEEF), Hex(0xC98A1F)), Pick(Cyan, Magenta, Violet)); break;
                case 1:
                    // Street lamp: two arms with light bars.
                    s.Paint(Dim, 0.6f, 0.6f).Box(0, 0.15f, 0, 0.4f, 0.3f, 0.4f, 0.04f).Box(0, 1.8f, 0, 0.12f, 3.4f, 0.12f, 0.02f).Box(0, 3.45f, 0, 1.7f, 0.1f, 0.14f, 0.02f);
                    s.Mirror(k => s.Glow(Cyan, 1.8f).Box(k * 0.55f, 3.38f, 0, 0.55f, 0.03f, 0.1f, 0)).Glow(Magenta, 1).Box(0, 1.8f, -0.065f, 0.03f, 2.8f, 0.01f, 0);
                    s.Paint(Black, 0.6f).Box(0.3f, 2.4f, 0, 0.42f, 1.3f, 0.12f, 0.03f).Glow(Yellow, 1.3f);
                    Column(s, "中木", 0.3f, 2.98f, -0.07f, 0.42f, 0.045f, true);
                    break;
                case 2:
                    // Ramen stall with lanterns.
                    s.Paint(Hex(0x5A2C35), 0.3f).Box(0, 0.45f, 0, 1.9f, 0.9f, 0.9f, 0.03f).Paint(Hex(0xB9834E), 0.5f).Box(0, 0.93f, -0.1f, 2, 0.06f, 1.1f, 0.01f);
                    s.Mirror(k => s.Paint(Hex(0x4A2A2C), 0.3f).Box(k * 0.92f, 1.4f, 0.35f, 0.08f, 1.9f, 0.08f, 0).Box(k * 0.92f, 1.4f, -0.4f, 0.08f, 1.9f, 0.08f, 0));
                    s.Push(V(0, 2.42f, 0), V(-7, 0, 0)).Paint(Hex(0x8E2338), 0.3f).Box(0, 0, 0, 2.3f, 0.09f, 1.5f, 0.02f).Pop();
                    for (int i = 0; i < 4; i++) { s.Paint(Hex(0xD9344F), 0.1f).Box(-0.7f + i * 0.47f, 2.08f, -0.62f, 0.44f, 0.4f, 0.02f, 0); s.Paint(White).Text("ラーメン"[i].ToString(), V(-0.7f + i * 0.47f, 2.08f, -0.635f), 0.24f, 0.035f); }
                    s.Mirror(k => s.Glow(Hex(0xFF7A3A), 1.2f).Ball(V(k * 1.1f, 1.9f, -0.6f), V(0.16f, 0.2f, 0.16f), 10, 7).Paint(Black).Can(k * 1.1f, 2.08f, -0.6f, 0.06f, 0.04f, 8));
                    s.Paint(Light, 0.7f, 0.8f).Can(0.4f, 0.96f, 0.1f, 0.22f, 0.26f, 14).Paint(White, 0.6f).Lathe(V(-0.4f, 0.96f, -0.25f), 12, 0.07f, 0, 0.15f, 0.1f);
                    break;
                case 3:
                    // Holographic koi over a projector.
                    s.Paint(Dim, 0.6f, 0.5f).Can(0, 0, 0, 0.7f, 0.22f, 20, 0.6f).Glow(Cyan, 1.4f).Torus(V(0, 0.24f, 0), 0.5f, 0.03f, 24, 5);
                    s.Glass(Cyan, 0.1f, 1, 0.6f).Tube(V(0, 0.24f, 0), V(0, 2.8f, 0), 0.45f, 0.95f, 20, false);
                    s.Glass(Magenta, 0.42f, 1, 0.6f).Push(V(0, 1.75f, 0), V(0, 0, 18)).Ball(Vector3.zero, V(0.62f, 0.24f, 0.2f), 14, 8).Extrude(0.04f, 0, -0.5f, 0, -1, 0.34f, -0.86f, 0, -1, -0.34f).Extrude(0.04f, 0, -0.2f, 0.18f, 0.2f, 0.2f, -0.1f, 0.46f).Pop();
                    break;
                default:
                    // Barrier and a guard robot that ran out of charge.
                    s.Paint(Yellow, 0.4f).Box(-0.5f, 0.7f, 0.3f, 1.1f, 0.2f, 0.06f, 0.01f);
                    for (int i = 0; i < 4; i++) s.Push(V(-0.9f + i * 0.27f, 0.7f, 0.268f), V(0, 0, 30)).Paint(Black, 0.4f).Box(0, 0, 0, 0.1f, 0.2f, 0.006f, 0).Pop();
                    s.Paint(Light, 0.5f, 0.5f).Box(-0.95f, 0.4f, 0.3f, 0.06f, 0.8f, 0.3f, 0.01f).Box(-0.05f, 0.4f, 0.3f, 0.06f, 0.8f, 0.3f, 0.01f).Glow(Amber, 1.5f, 1).Ball(-0.95f, 0.86f, 0.3f, 0.07f, 8, 5).Ball(-0.05f, 0.86f, 0.3f, 0.07f, 8, 5);
                    s.Paint(White, 0.7f, 0.2f).Box(0.62f, 0.75f, -0.2f, 0.5f, 0.6f, 0.4f, 0.12f).Box(0.62f, 1.22f, -0.2f, 0.36f, 0.28f, 0.32f, 0.08f).Paint(Black, 0.9f).Box(0.62f, 1.23f, -0.36f, 0.28f, 0.14f, 0.03f, 0.02f).Glow(Hex(0xFF3344), 1.3f, 1).Box(0.62f, 1.23f, -0.378f, 0.16f, 0.03f, 0.01f, 0);
                    s.Mirror(k => s.Paint(Dim, 0.5f, 0.5f).Box(0.62f + k * 0.15f, 0.25f, -0.2f, 0.14f, 0.5f, 0.2f, 0.04f).Paint(White, 0.7f, 0.2f).Box(0.62f + k * 0.33f, 0.72f, -0.2f, 0.12f, 0.5f, 0.16f, 0.04f));
                    break;
            }
            s.Ground(0.4f, 0.2f);
        }

        public override void Building(Sculpt s, int variant)
        {
            float h = 6.5f + variant * 1.8f;
            Color wall = new[] { Hex(0x252B45), Hex(0x2E2444), Hex(0x1F3346) }[variant % 3], n = new[] { Magenta, Cyan, Amber }[variant % 3];
            s.Paint(wall, 0.4f, 0.2f).Box(0, h * 0.5f, 0, 7.8f, h, 6, 0);
            s.Push(V(0, 0, -3));
            for (float y = 2.9f; y < h - 0.8f; y += 0.85f)
                for (int i = 0; i < 9; i++)
                {
                    if (Chance(0.12f)) continue;
                    if (Chance(0.55f)) s.Glow(Pick(Hex(0xFFD08A), Cyan, Hex(0xB18CFF), Hex(0xFFE8C0)), R(0.25f, 0.8f), Chance(0.05f) ? 1 : 0); else s.Paint(Black, 0.9f, 0.2f);
                    s.Box(-3.4f + i * 0.78f, y, -0.01f, 0.52f, 0.42f, 0.03f, 0);
                }
            for (float y = 2.5f; y < h; y += 1.7f) s.Paint(Mix(wall, Light, 0.35f), 0.5f, 0.4f).Box(0, y, -0.12f, 7.9f, 0.1f, 0.26f, 0);
            // Shops below.
            s.Paint(Black, 0.6f).Box(0, 1.1f, -0.06f, 7.4f, 2.1f, 0.1f, 0);
            for (int i = 0; i < 3; i++) { Color c = Neon[(variant + i * 2) % 6]; s.Glow(c, 0.35f).Box(-2.4f + i * 2.4f, 1, -0.12f, 1.9f, 1.5f, 0.02f, 0).Glow(c, 1.4f).Text(Words[(variant + i) % Words.Length], V(-2.4f + i * 2.4f, 2.05f, -0.2f), 0.4f, 0.045f, true); }
            // Big vertical sign that sticks out.
            s.Paint(Black, 0.6f).Box(2.9f, h * 0.62f, -0.75f, 1, 3.6f, 0.24f, 0.05f).Glow(n, 0.4f).Box(2.9f, h * 0.62f, -0.88f, 0.86f, 3.46f, 0.02f, 0).Glow(White, 1.5f);
            Column(s, new[] { "大日本", "コメト", "中山水" }[variant % 3], 2.9f, h * 0.62f + 1.68f, -0.92f, 0.86f, 0.1f, true);
            s.Glow(n, 1.6f).Tube(V(2.36f, h * 0.62f - 1.8f, -0.75f), V(2.36f, h * 0.62f + 1.8f, -0.75f), 0.035f, -1, 5).Tube(V(3.44f, h * 0.62f - 1.8f, -0.75f), V(3.44f, h * 0.62f + 1.8f, -0.75f), 0.035f, -1, 5);
            s.Pop();
            s.Paint(Dark(wall, 0.7f), 0.3f).Box(0, h + 0.03f, 0, 7.5f, 0.08f, 5.7f, 0);
            s.Mirror(k => s.Glow(n, 1.3f).Box(0, h + 0.05f, k * 2.98f, 7.8f, 0.06f, 0.05f, 0).Box(k * 3.88f, h + 0.05f, 0, 0.05f, 0.06f, 5.9f, 0));
            s.Paint(Light, 0.5f, 0.5f);
            for (int i = 0; i < 3; i++) s.Paint(Light, 0.5f, 0.5f).Box(-2.4f + i * 1.3f, h + 0.35f, 0.9f, 0.9f, 0.6f, 0.9f, 0.03f).Paint(Black, 0.4f).Can(-2.4f + i * 1.3f, h + 0.65f, 0.9f, 0.32f, 0.03f, 12);
            s.Paint(Light, 0.6f, 0.7f).Tube(V(2.6f, h, 1.5f), V(2.6f, h + 2.2f, 1.5f), 0.05f, 0.02f, 6).Glow(Hex(0xFF3344), 1.6f, 1).Ball(2.6f, h + 2.2f, 1.5f, 0.08f, 6, 4);
            s.Glass(n, 0.2f, 1, 1).Push(V(-1, h + 1.7f, -1.6f), V(8, 0, 0)).Box(0, 0, 0, 3, 1.4f, 0.02f, 0).Glow(White, 1.1f).Text(new[] { "ドラゴ", "メトロ", "コーラ" }[variant % 3].Replace("ー", "ラ").Replace("ゴ", "ア"), V(0, 0, -0.04f), 0.7f, 0.08f, true).Pop();
        }

        public override void Facade(Sculpt s)
        {
            s.Paint(Black, 0.7f, 0.3f).Box(0, 0, -0.1f, 6, 0.86f, 0.18f, 0.05f);
            s.Glow(Cyan, 1.5f).Text("コンビニ", V(-1.55f, 0, -0.24f), 0.5f, 0.05f, true).Glow(Magenta, 1.6f).Text("NEO 24", V(1.35f, 0, -0.24f), 0.5f, 0.055f, true);
            s.Glow(Violet, 1.4f);
            s.Mirror(k => s.Tube(V(-2.9f, k * 0.37f, -0.21f), V(2.9f, k * 0.37f, -0.21f), 0.022f, -1, 5).Tube(V(k * 2.9f, -0.37f, -0.21f), V(k * 2.9f, 0.37f, -0.21f), 0.022f, -1, 5));
        }

        public override void Sign(Sculpt s, int variant)
        {
            Color c = Neon[variant % 4], o = Neon[(variant + 1) % 4];
            s.Paint(Black, 0.6f, 0.3f).Box(0, 0, -0.05f, 2.6f, 0.54f, 0.1f, 0.04f);
            s.Glow(c, 1.4f).Text(new[] { "ラーメン", "スーラ", "アメニド", "コンビニ" }[variant % 4], V(-0.55f, 0, -0.13f), 0.32f, 0.035f, true).Glow(o, 1.3f).Text(new[] { "HOT", "SALE", "24 H", "OPEN" }[variant % 4], V(0.82f, 0, -0.13f), 0.24f, 0.03f, true);
            s.Mirror(k => s.Glow(o, 1.2f).Tube(V(-1.24f, k * 0.23f, -0.11f), V(1.24f, k * 0.23f, -0.11f), 0.012f, -1, 5));
        }
    }
}
