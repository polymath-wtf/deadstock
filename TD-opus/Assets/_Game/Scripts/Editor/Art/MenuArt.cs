using UnityEngine;
using static TD.Editor.ItemArt;
using static TD.Editor.StoreStyle;

namespace TD.Editor
{
    /// <summary>Furniture of the main menu: the Workbench of the hero, the glass tube of the Mutation Lab and the round stand. The front looks at -z.</summary>
    public static class MenuArt
    {
        public const float BenchTop = 0.92f;

        static readonly Color Navy = Hex(0x26324A), Board = Hex(0xC79A5E), Paper = Hex(0x2E63B5), Rust = Hex(0x8A4A2C), Toxic = Hex(0x9BFF4A), Magenta = Hex(0xFF5CC0);

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        /// <summary>Workbench 3.8 m wide with a tool board behind it.</summary>
        public static Part Bench()
        {
            var p = new Part("bench");
            Sculpt s = p.s;

            // Table: thick planks on a steel frame.
            for (int i = 0; i < 4; i++) s.Paint(i % 2 == 0 ? Wood : Hex(0x95592C), 0.35f).Box(0, BenchTop - 0.05f, -0.36f + i * 0.24f, 3.8f, 0.1f, 0.235f, 0.014f);
            s.Paint(Iron, 0.5f, 0.6f).Box(0, BenchTop - 0.13f, -0.44f, 3.7f, 0.08f, 0.06f, 0.01f);
            s.Mirror(k =>
            {
                s.Paint(Iron, 0.5f, 0.6f).Stand(k * 1.8f, 0, -0.4f, 0.09f, BenchTop - 0.1f, 0.09f, 0.012f).Stand(k * 1.8f, 0, 0.38f, 0.09f, BenchTop - 0.1f, 0.09f, 0.012f);
                s.Box(k * 1.8f, 0.2f, 0, 0.06f, 0.06f, 0.8f, 0.01f);
                s.Paint(Yellow, 0.4f).Box(k * 1.9f, BenchTop - 0.05f, -0.02f, 0.03f, 0.12f, 1.0f, 0.008f);
            });
            s.Paint(Hex(0x7A4A26), 0.2f).Box(0.35f, 0.24f, 0, 2.7f, 0.05f, 0.74f, 0.01f);

            // Red drawers.
            s.Paint(Red, 0.6f).Stand(-1.32f, 0.04f, -0.02f, 0.8f, 0.74f, 0.74f, 0.02f);
            for (int i = 0; i < 4; i++)
            {
                s.Paint(Hex(0xB82A22), 0.6f).Box(-1.32f, 0.15f + i * 0.175f, -0.4f, 0.74f, 0.155f, 0.03f, 0.01f);
                s.Paint(Steel, 0.8f, 0.8f).Box(-1.32f, 0.18f + i * 0.175f, -0.43f, 0.5f, 0.025f, 0.03f, 0.008f);
            }

            // Boxes and a battery on the lower shelf.
            CardBox(s, V(-0.35f, 0.265f, 0), 0.4f, true);
            s.Push(V(0.3f, 0.265f, 0), V(0, 12, 0), 1.2f); CarBattery(s, Vector3.zero, 1); s.Pop();
            s.Paint(Hex(0x3F7F52), 0.4f).Stand(0.95f, 0.265f, 0.02f, 0.5f, 0.32f, 0.5f, 0.02f).Paint(White).Text("AMMO", V(0.95f, 0.44f, -0.236f), 0.11f, 0.022f);
            s.Paint(Rubber, 0.3f).Push(V(1.45f, 0.36f, 0), V(90, 0, 0)).Torus(Vector3.zero, 0.16f, 0.075f, 18, 8).Pop();

            // Tool board with holes and a steel frame.
            s.Paint(Board, 0.15f).Box(0, 1.92f, 0.5f, 3.7f, 1.85f, 0.05f, 0.01f);
            s.Paint(Hex(0x8A6438), 0.1f);
            for (int x = 0; x < 24; x++) for (int y = 0; y < 11; y++) s.Box(-1.73f + x * 0.15f, 1.12f + y * 0.16f, 0.473f, 0.018f, 0.018f, 0.004f, 0);
            s.Paint(Iron, 0.5f, 0.6f).Box(0, 2.87f, 0.49f, 3.86f, 0.08f, 0.1f, 0.012f).Box(0, 0.99f, 0.49f, 3.86f, 0.06f, 0.1f, 0.012f);
            s.Mirror(k => { s.Paint(Iron, 0.5f, 0.6f).Stand(k * 1.89f, 0, 0.49f, 0.08f, 2.9f, 0.1f, 0.012f); });

            // Common tools: hammer, wrenches, screwdrivers.
            s.Push(V(-1.62f, 2.42f, 0.44f), Vector3.zero);
            s.Paint(Wood, 0.4f).Box(0, -0.16f, 0, 0.05f, 0.42f, 0.04f, 0.012f).Paint(Steel, 0.8f, 0.8f).Box(0, 0.08f, 0, 0.24f, 0.09f, 0.08f, 0.012f);
            s.Pop();
            for (int i = 0; i < 3; i++)
            {
                s.Push(V(-1.34f + i * 0.17f, 2.4f, 0.445f), V(0, 0, 4 - i * 4), 1 - i * 0.18f);
                s.Paint(Steel, 0.85f, 0.85f).Box(0, -0.12f, 0, 0.05f, 0.42f, 0.022f, 0.008f);
                s.Push(V(0, 0.13f, 0), V(90, 0, 0)).Torus(Vector3.zero, 0.055f, 0.021f, 10, 5, 130, 410).Pop();
                s.Push(V(0, -0.36f, 0), V(90, 0, 0)).Torus(Vector3.zero, 0.04f, 0.018f, 10, 5).Pop();
                s.Pop();
            }
            for (int i = 0; i < 4; i++)
            {
                s.Paint(i % 2 == 0 ? Orange : Teal, 0.6f).Can(1.18f + i * 0.13f, 2.44f, 0.43f, 0.026f, 0.15f, 8, 0.02f);
                s.Paint(Steel, 0.85f, 0.85f).Can(1.18f + i * 0.13f, 2.24f, 0.43f, 0.009f, 0.2f, 6);
            }

            // Shelf with jars of screws.
            s.Paint(Pale, 0.3f).Box(0, 2.62f, 0.38f, 1.3f, 0.03f, 0.2f, 0.006f);
            for (int i = 0; i < 6; i++)
            {
                float x = -0.53f + i * 0.21f;
                s.Paint(i % 3 == 0 ? Brass : i % 3 == 1 ? Steel : Rust, 0.6f, 0.5f).Can(x, 2.64f, 0.37f, 0.056f, 0.08f, 8);
                s.Glass(Hex(0xD6F4FF), 0.25f, 0.05f).Can(x, 2.635f, 0.37f, 0.068f, 0.15f, 10);
                s.Paint(i % 2 == 0 ? Red : Yellow, 0.5f).Can(x, 2.785f, 0.37f, 0.07f, 0.03f, 10);
            }

            // Vice.
            s.Push(V(1.48f, BenchTop, -0.26f), V(0, 14, 0));
            s.Paint(Hex(0x2F6FA8), 0.5f, 0.3f).Stand(0, 0, 0, 0.24f, 0.09f, 0.26f, 0.02f).Stand(0, 0.08f, 0.05f, 0.2f, 0.18f, 0.12f, 0.02f).Stand(0, 0.08f, -0.14f, 0.2f, 0.18f, 0.09f, 0.02f);
            s.Paint(Steel, 0.8f, 0.8f).Box(0, 0.24f, -0.02f, 0.22f, 0.05f, 0.05f, 0.005f).Box(0, 0.24f, -0.085f, 0.22f, 0.05f, 0.03f, 0.005f);
            s.Tube(V(0, 0.14f, 0), V(0, 0.14f, -0.32f), 0.022f, -1, 8).Tube(V(-0.13f, 0.14f, -0.31f), V(0.13f, 0.14f, -0.31f), 0.011f, -1, 6);
            s.Ball(-0.13f, 0.14f, -0.31f, 0.02f, 6, 5).Ball(0.13f, 0.14f, -0.31f, 0.02f, 6, 5).Pop();

            // Blueprint and tape.
            s.Paint(Paper, 0.1f).Push(V(-0.08f, BenchTop + 0.004f, -0.1f), V(0, -5, 0)).Box(0, 0, 0, 1.15f, 0.006f, 0.68f, 0);
            s.Paint(Hex(0xCFE4FF));
            for (int i = 0; i < 9; i++) s.Box(-0.5f + i * 0.125f, 0.004f, 0, 0.005f, 0.003f, 0.62f, 0);
            for (int i = 0; i < 6; i++) s.Box(0, 0.004f, -0.28f + i * 0.112f, 1.08f, 0.003f, 0.005f, 0);
            s.Paint(White).Box(0.02f, 0.006f, 0.03f, 0.62f, 0.003f, 0.016f, 0).Box(-0.24f, 0.006f, 0.03f, 0.016f, 0.003f, 0.2f, 0).Torus(V(0.2f, 0.007f, 0.03f), 0.09f, 0.006f, 18, 4);
            s.Pop();
            s.Paint(Tape, 0.3f).Torus(V(-0.92f, BenchTop + 0.045f, -0.28f), 0.075f, 0.036f, 16, 6);

            // Soldering station.
            s.Paint(Dark, 0.4f).Stand(-1.4f, BenchTop, 0.1f, 0.36f, 0.24f, 0.3f, 0.02f).Glow(Hex(0xFF7A2A), 0.9f).Text("350", V(-1.44f, BenchTop + 0.15f, -0.053f), 0.09f, 0.016f, true);
            s.Paint(Yellow, 0.5f).Push(V(-1.28f, BenchTop + 0.08f, -0.06f), V(90, 0, 0)).Can(0, 0, 0, 0.03f, 0.02f, 10).Pop();
            s.Paint(Dark, 0.3f).Cable(0.012f, 4, V(-1.22f, BenchTop + 0.1f, 0.05f), V(-1.05f, BenchTop + 0.03f, 0.05f), V(-0.98f, BenchTop + 0.03f, -0.05f), V(-1.1f, BenchTop + 0.1f, -0.2f));
            s.Paint(Teal, 0.5f).Tube(V(-1.1f, BenchTop + 0.1f, -0.2f), V(-1.2f, BenchTop + 0.18f, -0.3f), 0.022f, 0.018f, 8);
            s.Glow(Hex(0xFF8A3A), 1, 0.6f).Tube(V(-1.2f, BenchTop + 0.18f, -0.3f), V(-1.25f, BenchTop + 0.22f, -0.35f), 0.008f, 0.003f, 6);

            // Lamp on a jointed arm.
            Vector3 foot = V(1.05f, BenchTop, 0.3f), knee = V(1.32f, BenchTop + 0.62f, 0.26f), wrist = V(0.86f, BenchTop + 1.02f, 0.02f);
            s.Paint(Dark, 0.5f).Can(foot.x, foot.y, foot.z, 0.13f, 0.04f, 14);
            s.Paint(Orange, 0.6f).Tube(foot, knee, 0.02f, -1, 8).Tube(knee, wrist, 0.02f, -1, 8).Ball(knee.x, knee.y, knee.z, 0.036f, 8, 6);
            s.Push(wrist, V(16, 20, 28)).Lathe(V(0, -0.2f, 0), 16, 0.18f, 0, 0.13f, 0.1f, 0.06f, 0.18f, 0.04f, 0.24f, 0, 0.24f);
            s.Glow(Hex(0xFFE3A0), 1.5f).Ball(0, -0.15f, 0, 0.075f, 10, 6).Pop();
            return p;
        }

        /// <summary>Glass tube for one zombie: the glass is 1.22 m in radius, the floor inside is at 0.3 m.</summary>
        public static Part Tube()
        {
            var p = new Part("tube");
            Sculpt s = p.s;
            const float floor = 0.3f, top = 3.15f, r = 1.22f;

            s.Paint(Dark, 0.5f, 0.4f).Lathe(Vector3.zero, 28, 1.62f, 0, 1.62f, 0.12f, 1.5f, 0.2f, 1.42f, 0.2f, 1.42f, floor, 0, floor);
            for (int i = 0; i < 28; i += 2) s.Push(Vector3.zero, V(0, i * 360f / 28, 0)).Paint(Yellow, 0.4f).Box(0, 0.07f, -1.615f, 0.19f, 0.09f, 0.02f, 0).Pop();
            s.Glow(Toxic, 1.1f, 0.3f).Torus(V(0, floor + 0.01f, 0), r + 0.06f, 0.028f, 32, 6);
            s.Paint(Iron, 0.6f, 0.6f).Torus(V(0, floor + 0.04f, 0), r, 0.06f, 32, 8).Torus(V(0, top, 0), r, 0.06f, 32, 8);

            // Grate under the feet with light from below.
            s.Glow(Toxic, 0.4f, 0.2f).Can(0, floor - 0.02f, 0, r - 0.1f, 0.03f, 28);
            s.Paint(Iron, 0.5f, 0.6f);
            for (int i = -6; i <= 6; i++)
            {
                float x = i * 0.16f, half = Mathf.Sqrt(1.1f - x * x);
                s.Box(x, floor + 0.022f, 0, 0.05f, 0.025f, half * 2, 0).Box(0, floor + 0.02f, x, half * 2, 0.02f, 0.03f, 0);
            }

            // Cap with a warning lamp on four posts.
            s.Paint(Dark, 0.5f, 0.4f).Lathe(V(0, top, 0), 28, 0, 0, 1.4f, 0, 1.42f, 0.14f, 1.2f, 0.3f, 0.7f, 0.42f, 0.5f, 0.6f, 0, 0.6f);
            s.Glow(Hex(0xE8FFD0), 1.2f).Torus(V(0, top - 0.02f, 0), 0.8f, 0.04f, 28, 6);
            s.Glow(Magenta, 1.1f, 0.8f).Can(0, top + 0.6f, 0, 0.13f, 0.16f, 12, 0.08f);
            for (int i = 0; i < 4; i++)
            {
                float a = (45 + i * 90) * Mathf.Deg2Rad;
                Vector3 d = V(Mathf.Cos(a), 0, Mathf.Sin(a)) * 1.36f;
                s.Paint(Iron, 0.6f, 0.6f).Tube(d + V(0, 0.2f, 0), d + V(0, top + 0.06f, 0), 0.045f, -1, 8);
                for (int k = 0; k < 3; k++) s.Paint(k == 1 ? Yellow : Steel, 0.6f, 0.5f).Tube(d + V(0, 0.9f + k * 0.75f, 0), d + V(0, 1 + k * 0.75f, 0), 0.065f, -1, 8);
            }
            s.Glass(Hex(0xB6FF9A), 0.1f, 0.05f).Lathe(Vector3.zero, 32, r, floor + 0.04f, r, top);
            s.Glass(Hex(0xE8FFF0), 0.3f, 0.1f).Push(Vector3.zero, V(0, 28, 0)).Box(0, 1.75f, -r - 0.005f, 0.09f, 2.3f, 0.01f, 0).Pop();
            s.Push(Vector3.zero, V(0, 38, 0)).Box(0, 1.6f, -r - 0.005f, 0.035f, 2, 0.01f, 0).Pop();

            // Hoses to the tank with the acid and to the console.
            s.Paint(Rubber, 0.4f).Cable(0.06f, 5, V(0.4f, top + 0.5f, 0.2f), V(1.2f, top + 0.6f, 0.5f), V(2, 2.8f, 0.6f), V(2.25f, 1.75f, 0.55f));
            s.Cable(0.05f, 5, V(-0.4f, top + 0.5f, 0.2f), V(-1.3f, top + 0.5f, 0.5f), V(-2, 2.3f, 0.5f), V(-2.2f, 1.2f, 0.45f));
            s.Push(V(2.3f, 0, 0.55f), Vector3.zero);
            s.Paint(Dark, 0.5f, 0.3f).Can(0, 0, 0, 0.42f, 0.24f, 16).Can(0, 1.56f, 0, 0.42f, 0.18f, 16, 0.26f);
            s.Glow(Toxic, 0.55f, 0.35f).Can(0, 0.24f, 0, 0.33f, 0.92f, 16);
            s.Glass(Hex(0xCFFFC0), 0.18f, 0.08f).Can(0, 0.24f, 0, 0.38f, 1.32f, 18);
            for (int i = 0; i < 3; i++) s.Push(Vector3.zero, V(0, i * 120 + 60, 0)).Paint(Steel, 0.7f, 0.7f).Stand(0, 0.2f, -0.4f, 0.05f, 1.4f, 0.03f).Pop();
            s.Pop();

            // Console with a scope, dials, buttons and a lever.
            s.Push(V(-2.25f, 0, 0.35f), V(0, -24, 0));
            s.Paint(Navy, 0.5f).Stand(0, 0, 0.1f, 1, 0.86f, 0.56f, 0.03f).Push(V(0, 0.9f, -0.08f), V(-24, 0, 0)).Box(0, 0, 0, 1, 0.07f, 0.46f, 0.02f);
            for (int i = 0; i < 6; i++) s.Glow(i % 3 == 0 ? Magenta : i % 3 == 1 ? Toxic : Yellow, 0.9f, i * 0.2f).Box(-0.36f + i * 0.11f, 0.045f, -0.12f, 0.07f, 0.03f, 0.06f, 0.008f);
            s.Paint(Steel, 0.8f, 0.8f).Tube(V(0.36f, 0.03f, 0), V(0.36f, 0.22f, -0.06f), 0.016f, -1, 6).Paint(Red, 0.7f).Ball(0.36f, 0.24f, -0.065f, 0.045f, 10, 7).Pop();
            s.Paint(Navy, 0.5f).Stand(0, 0.86f, 0.26f, 1, 0.62f, 0.24f, 0.03f).Paint(Hex(0x0B1A12), 0.8f).Box(-0.17f, 1.2f, 0.13f, 0.56f, 0.42f, 0.02f, 0.01f);
            s.Glow(Toxic, 1, 0.3f);
            float[] wave = { 0, 0, 0.02f, -0.02f, 0.15f, -0.13f, 0.05f, 0, 0, 0.08f, -0.05f, 0 };
            for (int i = 0; i + 1 < wave.Length; i++) s.Tube(V(-0.42f + i * 0.046f, 1.2f + wave[i], 0.115f), V(-0.42f + (i + 1) * 0.046f, 1.2f + wave[i + 1], 0.115f), 0.007f, -1, 4);
            for (int i = 0; i < 3; i++)
            {
                s.Paint(White, 0.5f).Push(V(0.3f, 1.35f - i * 0.17f, 0.135f), V(-90, 0, 0)).Can(0, 0, 0, 0.066f, 0.015f, 14).Pop();
                s.Paint(Red, 0.4f).Push(V(0.3f, 1.35f - i * 0.17f, 0.115f), V(0, 0, 40 - i * 55)).Box(0, 0.025f, 0, 0.01f, 0.055f, 0.006f, 0).Pop();
            }
            s.Pop();

            // Barrels and cables on the floor.
            ToxicCan(s, V(1.85f, 0, -0.75f), 1.5f);
            ToxicCan(s, V(-1.75f, 0, -1), 1.3f);
            s.Paint(Rubber, 0.4f).Cable(0.035f, 4, V(-1.8f, 0.05f, 0.3f), V(-1.62f, 0.035f, -0.4f), V(-2.3f, 0.035f, -1.1f), V(-3.1f, 0.035f, -0.8f));
            s.Paint(Magenta, 0.4f).Cable(0.028f, 4, V(1.5f, 0.06f, 0.5f), V(2, 0.03f, -0.1f), V(2.6f, 0.03f, -0.5f), V(3.2f, 0.03f, 0.1f));
            return p;
        }

        /// <summary>Round stand 0.24 m high, 1.4 m in radius.</summary>
        public static Part Podium()
        {
            var p = new Part("podium");
            Sculpt s = p.s;
            s.Paint(Dark, 0.5f, 0.3f).Lathe(Vector3.zero, 32, 1.42f, 0, 1.42f, 0.1f, 1.34f, 0.14f, 1.3f, 0.14f, 1.3f, 0.22f, 1.24f, 0.24f, 0, 0.24f);
            for (int i = 0; i < 32; i += 2) s.Push(Vector3.zero, V(0, i * 11.25f, 0)).Paint(Yellow, 0.4f).Box(0, 0.05f, -1.415f, 0.17f, 0.08f, 0.02f, 0).Pop();
            s.Glow(Hex(0xFFD27A), 1.1f).Torus(V(0, 0.145f, 0), 1.335f, 0.022f, 40, 6);
            s.Paint(Iron, 0.6f, 0.6f).Torus(V(0, 0.235f, 0), 1, 0.018f, 36, 6).Torus(V(0, 0.235f, 0), 0.5f, 0.014f, 28, 6);
            for (int i = 0; i < 8; i++)
                s.Push(Vector3.zero, V(0, i * 45, 0)).Paint(Steel, 0.7f, 0.7f).Can(0, 0.235f, -1.12f, 0.035f, 0.018f, 6).Paint(Hex(0x3A3E4A), 0.5f, 0.4f).Box(0, 0.241f, -0.75f, 0.03f, 0.006f, 0.42f, 0).Pop();
            return p;
        }
    }
}
