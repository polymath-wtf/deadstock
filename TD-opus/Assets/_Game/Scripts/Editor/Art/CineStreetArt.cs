using System;
using System.Collections.Generic;
using UnityEngine;
using static TD.Editor.StoreStyle;

namespace TD.Editor
{
    /// <summary>The street of the trailer: a pavement with a curb, a road with paint, cars and things that stand at the curb. x goes along the street.</summary>
    public static class CineStreetArt
    {
        /// <summary>Pavement from the wall to the curb, road from curb to curb, and how much lower the road lies.</summary>
        public const float Pavement = 4.6f, Road = 8.4f, Step = 0.13f;

        static readonly Color Asphalt = Hex(0x4B484A), Patch = Hex(0x403D40), Paint = Hex(0xF1EAD6), Line = Hex(0xE8B23A), Slab = Hex(0xC2B196), Curb = Hex(0xE0D3BB), Joint = Hex(0x8D7F6B);
        static readonly Color Iron = Hex(0x33403B), Chrome = Hex(0xC9CDD0), Rubber = Hex(0x232124), Glass = Hex(0x2B3A44), Red = Hex(0xC43A26), Yellow = Hex(0xF0B02C), Teal = Hex(0x3F9C93), Wood = Hex(0xA56A3A), Green = Hex(0x5F7F3A);

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        public static readonly Dictionary<string, Action<Part>> Props = new Dictionary<string, Action<Part>>
        {
            // 4 m along the street. Its top is at zero, the wall is at z = 0, the curb looks to -z.
            ["pavement"] = p => Slabs(p.s, 4, Pavement),
            ["pavement_ramp"] = p =>
            {
                // The curb goes down to the crossing, with yellow bumps for the blind.
                Slabs(p.s, 4, Pavement);
                p.s.Paint(Line, 0.2f).Box(0, 0.006f, -Pavement + 0.72f, 3.2f, 0.016f, 0.6f, 0);
                for (int i = 0; i < 16; i++) for (int j = 0; j < 3; j++) p.s.Paint(Hex(0xC98F22), 0.2f).Can(-1.5f + i * 0.2f, 0.01f, -Pavement + 0.54f + j * 0.18f, 0.05f, 0.016f, 6);
            },
            // The road lies in the middle of its own zero.
            ["road"] = p =>
            {
                Bed(p.s);
                p.s.Paint(Line, 0.15f).Box(0, 0, 0, 2.2f, 0.012f, 0.16f, 0);
            },
            ["road_patch"] = p =>
            {
                Bed(p.s);
                p.s.Paint(Line, 0.15f).Box(0, 0, 0, 2.2f, 0.012f, 0.16f, 0);
                p.s.Paint(Patch, 0.3f).Box(0.4f, 0, 2.2f, 1.7f, 0.01f, 1.2f, 0);
                p.s.Paint(Hex(0x2F2D30), 0.5f, 0.4f).Can(-0.9f, 0, -1.9f, 0.42f, 0.012f, 18).Paint(Hex(0x6E6A66), 0.5f, 0.5f).Torus(V(-0.9f, 0.006f, -1.9f), 0.42f, 0.025f, 18, 4);
            },
            ["road_plain"] = p => Bed(p.s),
            ["crossing"] = p =>
            {
                Bed(p.s);
                for (int i = 0; i < 9; i++) p.s.Paint(Paint, 0.15f).Box(0, 0, -3.72f + i * 0.93f, 3.1f, 0.014f, 0.5f, 0);
            },
            ["stop_line"] = p =>
            {
                Bed(p.s);
                p.s.Paint(Paint, 0.15f).Box(1.4f, 0, 2.1f, 0.36f, 0.014f, 3.8f, 0).Paint(Line, 0.15f).Box(-0.7f, 0, 0, 2.4f, 0.012f, 0.16f, 0);
            },
            // ---- Cars: long along z, the front is at +z
            ["car_red"] = p => Sedan(p.s, Red, false),
            ["car_teal"] = p => Sedan(p.s, Teal, false),
            ["car_taxi"] = p => Sedan(p.s, Yellow, true),
            ["car_van"] = Van,
            // ---- Things at the curb. The front is at -z
            ["street_lamp"] = p =>
            {
                Sculpt s = p.s;
                s.Paint(Iron, 0.4f, 0.4f).Lathe(Vector3.zero, 10, 0.17f, 0, 0.17f, 0.12f, 0.1f, 0.22f, 0.06f, 0.6f, 0.045f, 3.6f, 0.001f, 3.62f).Tube(V(0, 3.45f, 0), V(0, 3.75f, -0.9f), 0.035f, -1, 7);
                s.Box(0, 3.76f, -1.05f, 0.24f, 0.1f, 0.6f, 0.03f).Glow(Hex(0xFFDFA0), 0.9f).Box(0, 3.7f, -1.08f, 0.17f, 0.04f, 0.46f, 0);
                // A basket of flowers on the post.
                s.Paint(Iron, 0.4f, 0.4f).Tube(V(0, 2.5f, 0), V(0.34f, 2.5f, 0), 0.016f, -1, 5).Paint(Wood, 0.1f).Ball(0.34f, 2.3f, 0, 0.16f, 8, 5).Paint(Green, 0.1f).Ball(0.34f, 2.4f, 0, 0.19f, 8, 5);
                foreach (Vector3 q in new[] { V(0.24f, 2.52f, -0.12f), V(0.42f, 2.54f, -0.1f), V(0.35f, 2.58f, 0.06f), V(0.46f, 2.45f, 0.1f), V(0.22f, 2.45f, 0.1f) }) s.Paint(Red, 0.1f).Ball(q.x, q.y, q.z, 0.055f, 6, 4);
            },
            ["traffic_light"] = p =>
            {
                Sculpt s = p.s;
                s.Paint(Iron, 0.4f, 0.4f).Lathe(Vector3.zero, 10, 0.15f, 0, 0.15f, 0.12f, 0.055f, 0.24f, 0.05f, 3, 0.001f, 3.02f);
                s.Paint(Yellow, 0.4f).Box(0, 2.6f, -0.13f, 0.3f, 0.86f, 0.2f, 0.03f);
                Color[] lights = { Hex(0xFF4A2E), Hex(0x6B5420), Hex(0x2A5A36) };
                for (int i = 0; i < 3; i++)
                {
                    s.Paint(Rubber, 0.3f).Tube(V(0, 2.86f - i * 0.26f, -0.22f), V(0, 2.86f - i * 0.26f, -0.32f), 0.11f, -1, 12);
                    s.Glow(lights[i], i == 0 ? 1.6f : 0.1f).Tube(V(0, 2.86f - i * 0.26f, -0.3f), V(0, 2.86f - i * 0.26f, -0.325f), 0.085f, -1, 12);
                }
            },
            ["crossing_sign"] = p =>
            {
                Sculpt s = p.s;
                s.Paint(Chrome, 0.6f, 0.6f).Can(0, 0, 0, 0.03f, 2.6f, 8).Paint(Hex(0x2F6FB0), 0.4f).Box(0, 2.35f, -0.04f, 0.62f, 0.62f, 0.03f, 0.02f);
                // A white triangle and a walking man.
                s.Paint(Paint, 0.3f).Face(V(0, 2.3f, 0), V(-0.25f, 2.12f, -0.058f), V(0, 2.6f, -0.058f), V(0.25f, 2.12f, -0.058f));
                s.Paint(Rubber, 0.2f).Tube(V(0.01f, 2.43f, -0.06f), V(0.01f, 2.43f, -0.064f), 0.032f, -1, 10);
                foreach ((Vector3 a, Vector3 b) in new[] { (V(0, 2.39f, 0), V(-0.01f, 2.27f, 0)), (V(-0.01f, 2.28f, 0), V(0.06f, 2.16f, 0)), (V(-0.01f, 2.28f, 0), V(-0.08f, 2.16f, 0)), (V(0, 2.37f, 0), V(0.07f, 2.3f, 0)), (V(0, 2.37f, 0), V(-0.07f, 2.29f, 0)) }) s.Tube(a + V(0, 0, -0.062f), b + V(0, 0, -0.062f), 0.013f, -1, 5);
            },
            ["hydrant"] = p => p.s.Paint(Red, 0.4f).Lathe(Vector3.zero, 12, 0.17f, 0, 0.17f, 0.07f, 0.12f, 0.08f, 0.12f, 0.5f, 0.15f, 0.52f, 0.15f, 0.57f, 0.08f, 0.7f, 0.001f, 0.74f).Tube(V(-0.2f, 0.4f, 0), V(0.2f, 0.4f, 0), 0.06f, -1, 9).Tube(V(0, 0.38f, 0), V(0, 0.38f, -0.19f), 0.075f, -1, 9).Paint(Chrome, 0.7f, 0.7f).Tube(V(0, 0.38f, -0.18f), V(0, 0.38f, -0.21f), 0.05f, -1, 6),
            ["bench_street"] = p =>
            {
                Sculpt s = p.s;
                for (int i = 0; i < 4; i++) s.Paint(Wood, 0.25f).Box(0, 0.46f, -0.2f + i * 0.12f, 1.7f, 0.04f, 0.1f, 0.01f);
                for (int i = 0; i < 3; i++) s.Paint(Wood, 0.25f).Box(0, 0.62f + i * 0.13f, 0.25f + i * 0.03f, 1.7f, 0.1f, 0.035f, 0.01f);
                s.Paint(Iron, 0.4f, 0.4f).Mirror(k => s.Box(k * 0.72f, 0.22f, -0.18f, 0.06f, 0.44f, 0.06f, 0).Box(k * 0.72f, 0.45f, 0.25f, 0.06f, 0.9f, 0.05f, 0).Box(k * 0.72f, 0.43f, 0.02f, 0.06f, 0.04f, 0.5f, 0).Box(k * 0.78f, 0.68f, -0.02f, 0.05f, 0.04f, 0.5f, 0));
            },
            ["bin_street"] = p => p.s.Paint(Green, 0.4f).Lathe(Vector3.zero, 12, 0.21f, 0, 0.25f, 0.72f, 0.28f, 0.74f, 0.27f, 0.8f, 0.17f, 0.98f, 0.001f, 1).Paint(Rubber, 0.2f).Box(0, 0.86f, -0.19f, 0.24f, 0.1f, 0.12f, 0.01f),
            ["news_box"] = p => p.s.Paint(Hex(0x2F6FB0), 0.5f).Box(0, 0.62f, 0, 0.46f, 0.7f, 0.4f, 0.03f).Paint(Glass, 0.8f).Box(0, 0.74f, -0.2f, 0.36f, 0.36f, 0.02f, 0).Paint(Paint, 0.1f).Box(0, 0.7f, -0.206f, 0.28f, 0.24f, 0.012f, 0).Text("NEWS", V(0, 1.03f, 0), 0.12f, 0.03f).Paint(Iron, 0.4f).Box(0, 0.14f, 0, 0.12f, 0.28f, 0.12f, 0).Box(0, 0.02f, 0, 0.4f, 0.04f, 0.36f, 0),
        };

        static void Slabs(Sculpt s, float w, float d)
        {
            var rnd = new System.Random(5);
            s.Paint(Joint, 0.05f).Box(0, -0.1f, -d * 0.5f, w, 0.18f, d, 0);
            int rows = 4;
            float deep = (d - 0.3f) / rows, wide = 1;
            for (int i = 0; i < 4; i++)
                for (int j = 0; j < rows; j++)
                {
                    Color c = Color.Lerp(Slab, (i + j) % 2 == 0 ? Hex(0xCDBDA2) : Hex(0xAD9C82), 0.35f + 0.65f * (float)rnd.NextDouble());
                    s.Paint(c, 0.08f).Box(-w * 0.5f + wide * (i + 0.5f), -0.02f, -deep * (j + 0.5f), wide - 0.03f, 0.04f, deep - 0.03f, 0.004f);
                }
            for (int i = 0; i < 2; i++) s.Paint(i == 0 ? Curb : Hex(0xD4C6AC), 0.12f).Box(-1 + i * 2, -0.09f, -d + 0.15f, 1.98f, 0.2f, 0.28f, 0.025f);
        }

        static void Bed(Sculpt s)
        {
            var rnd = new System.Random(3);
            for (int i = 0; i < 2; i++)
                for (int j = 0; j < 3; j++)
                {
                    float x = -1 + i * 2, z = -2.8f + j * 2.8f;
                    s.Paint(Color.Lerp(Asphalt, Hex(0x534F50), (float)rnd.NextDouble()), 0.15f).Face(V(x, -1, z), V(x - 1, 0, z - 1.4f), V(x + 1, 0, z - 1.4f), V(x + 1, 0, z + 1.4f), V(x - 1, 0, z + 1.4f));
                }
            // Darker gutters.
            foreach (float z in new[] { -Road * 0.5f + 0.16f, Road * 0.5f - 0.16f }) s.Paint(Patch, 0.3f).Box(0, 0, z, 4, 0.008f, 0.32f, 0);
        }

        static void Wheels(Sculpt s, float x, float front, float back, float r)
        {
            foreach (float z in new[] { front, back })
                foreach (float k in new[] { -1f, 1 })
                    s.Paint(Rubber, 0.2f).Tube(V(k * (x - 0.2f), r, z), V(k * x, r, z), r, -1, 14).Paint(Chrome, 0.8f, 0.7f).Tube(V(k * x, r, z), V(k * (x + 0.012f), r, z), r * 0.6f, -1, 12).Paint(Iron, 0.4f).Tube(V(k * x, r, z), V(k * (x + 0.02f), r, z), r * 0.2f, -1, 8);
        }

        static void Sedan(Sculpt s, Color c, bool taxi)
        {
            var dark = new Color(c.r * 0.7f, c.g * 0.7f, c.b * 0.7f);
            s.Paint(c, 0.7f, 0.1f).Box(0, 0.56f, 0, 1.72f, 0.4f, 4.2f, 0.11f).Box(0, 0.76f, 1.4f, 1.5f, 0.1f, 1.2f, 0.045f).Box(0, 0.76f, -1.65f, 1.5f, 0.1f, 0.8f, 0.045f);
            s.Paint(dark, 0.4f).Box(0, 0.36f, 0, 1.66f, 0.16f, 4, 0.03f);
            s.Paint(Glass, 0.9f).Wedge(V(0, 0.74f, -0.25f), new Vector2(1.52f, 2.3f), new Vector2(1.2f, 1.45f), 0.5f);
            s.Paint(c, 0.7f, 0.1f).Box(0, 1.27f, -0.25f, 1.24f, 0.08f, 1.52f, 0.035f);
            s.Mirror(k => s.Push(V(k * 0.685f, 1, -0.3f), V(0, 0, k * 17)).Box(0, 0, 0, 0.05f, 0.54f, 0.1f, 0.01f).Pop().Box(k * 0.865f, 0.72f, 0.05f, 0.012f, 0.03f, 0.16f, 0).Box(k * 0.865f, 0.72f, -0.75f, 0.012f, 0.03f, 0.16f, 0));
            s.Paint(Chrome, 0.85f, 0.8f).Box(0, 0.42f, 2.12f, 1.74f, 0.13f, 0.1f, 0.03f).Box(0, 0.42f, -2.12f, 1.74f, 0.13f, 0.1f, 0.03f).Box(0, 0.62f, 2.09f, 0.9f, 0.14f, 0.03f, 0);
            s.Mirror(k => s.Glow(Hex(0xFFF0C4), 0.5f).Tube(V(k * 0.64f, 0.62f, 2.05f), V(k * 0.64f, 0.62f, 2.115f), 0.1f, -1, 12).Glow(Hex(0xE0301C), 0.5f).Box(k * 0.64f, 0.63f, -2.1f, 0.3f, 0.12f, 0.03f, 0));
            s.Mirror(k => s.Paint(c, 0.7f).Box(k * 0.9f, 0.86f, 0.6f, 0.14f, 0.1f, 0.07f, 0.02f));
            Wheels(s, 0.88f, 1.32f, -1.3f, 0.33f);
            if (taxi)
            {
                for (int i = 0; i < 18; i++) s.Mirror(k => s.Paint(i % 2 == 0 ? Rubber : Paint, 0.3f).Box(k * 0.863f, 0.6f, -1.02f + i * 0.12f, 0.008f, 0.09f, 0.12f, 0));
                s.Glow(Hex(0xFFE7A0), 0.8f).Box(0, 1.4f, -0.2f, 0.5f, 0.17f, 0.18f, 0.02f).Paint(Rubber).Text("TAXI", V(0, 1.4f, -0.296f), 0.12f, 0.025f);
            }
            s.Ground(0.5f, 0.3f);
        }

        static void Van(Part p)
        {
            Sculpt s = p.s;
            Color c = Hex(0xEFE4CB);
            s.Paint(c, 0.5f).Box(0, 1.22f, -0.5f, 1.86f, 1.76f, 3.4f, 0.09f).Box(0, 0.72f, 1.55f, 1.8f, 0.76f, 1.1f, 0.12f);
            s.Paint(Teal, 0.4f).Box(0, 0.86f, -0.5f, 1.885f, 0.26f, 3.38f, 0).Paint(Rubber, 0.3f).Box(0, 0.38f, 0, 1.76f, 0.12f, 4.1f, 0.02f);
            s.Paint(Glass, 0.9f).Push(V(0, 1.52f, 1.3f), V(-32, 0, 0)).Box(0, 0, 0, 1.6f, 0.86f, 0.06f, 0.02f).Pop();
            s.Mirror(k => s.Paint(Glass, 0.9f).Box(k * 0.93f, 1.55f, 0.72f, 0.02f, 0.56f, 0.72f, 0.01f));
            // The bakery drives bread around.
            foreach (float k in new[] { -1f, 1 }) s.Push(V(k * 0.94f, 1.6f, -0.95f), V(0, k > 0 ? -90 : 90, 0)).Paint(Red, 0.3f).Text("BREAD", V(0, 0, -0.01f), 0.42f, 0.08f).Pop();
            s.Paint(Chrome, 0.8f, 0.8f).Box(0, 0.45f, 2.12f, 1.82f, 0.14f, 0.1f, 0.03f).Box(0, 0.45f, -2.24f, 1.82f, 0.14f, 0.08f, 0.03f);
            s.Mirror(k => s.Glow(Hex(0xFFF0C4), 0.5f).Tube(V(k * 0.66f, 0.76f, 2.06f), V(k * 0.66f, 0.76f, 2.12f), 0.11f, -1, 12).Glow(Hex(0xE0301C), 0.5f).Box(k * 0.8f, 0.8f, -2.21f, 0.14f, 0.3f, 0.02f, 0));
            Wheels(s, 0.93f, 1.35f, -1.35f, 0.35f);
            s.Ground(0.5f, 0.3f);
        }
    }
}
