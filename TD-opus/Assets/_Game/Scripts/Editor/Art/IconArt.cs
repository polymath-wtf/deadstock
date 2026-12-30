using System;
using System.Collections.Generic;
using UnityEngine;
using static TD.Editor.ItemArt;
using static TD.Editor.StoreStyle;

namespace TD.Editor
{
    /// <summary>What an icon shows: library models in poses and shapes sculpted only for it. The camera looks along +z.</summary>
    public sealed class IconShot
    {
        public struct Thing { public string model; public Vector3 at, turn; public float scale; public string wear; public Vector3 arms; }

        public readonly string id;
        /// <summary>Soft light around the outline.</summary>
        public Color aura;
        public readonly List<Thing> things = new List<Thing>();
        public Action<Sculpt> draw;
        /// <summary>When the frame is given, the picture is cut by it. Otherwise everything is fitted into the picture.</summary>
        public Vector2 center;
        public float frame;
        /// <summary>Turns the whole picture.</summary>
        public float roll;

        public IconShot(string id, Color aura)
        {
            this.id = id;
            this.aura = aura;
        }

        public IconShot Show(string model, float pitch = 0, float yaw = 0, float roll = 0, float x = 0, float y = 0, float z = 0, float scale = 1)
        {
            things.Add(new Thing { model = model, at = new Vector3(x, y, z), turn = new Vector3(pitch, yaw, roll), scale = scale });
            return this;
        }

        /// <summary>A character with raised arms. Arms: how far forward, how far to the side, how much the elbows bend.</summary>
        public IconShot Pose(string model, float yaw, Vector3 arms, string wear = null, float pitch = 0, float x = 0, float y = 0, float z = 0, float scale = 1)
        {
            things.Add(new Thing { model = model, at = new Vector3(x, y, z), turn = new Vector3(pitch, yaw, 0), scale = scale, arms = arms, wear = wear });
            return this;
        }

        public IconShot Draw(Action<Sculpt> build)
        {
            draw = build;
            return this;
        }

        public IconShot Roll(float degrees)
        {
            roll = degrees;
            return this;
        }

        public IconShot Frame(float x, float y, float size)
        {
            center = new Vector2(x, y);
            frame = size;
            return this;
        }
    }

    /// <summary>The list of all icons of the game.</summary>
    public static class IconArt
    {
        static readonly Color HeroGlow = Hex(0x37C8FF), HordeGlow = Hex(0x8DFF3A), Warm = Hex(0xFFB03A), RedGlow = Hex(0xFF4B3A), Violet = Hex(0xB56BFF), Skin = Hex(0x86B562), SkinDark = Hex(0x567E3E),
            Gold = Hex(0xFFC63A), Bone = Hex(0xF1E8CC), Blood = Hex(0xD02A2E), Stone = Hex(0x8E95A3), Pink = Hex(0xF58CB4), Green = Hex(0x55D66A), Blue = Hex(0x3FA0FF), White = Hex(0xF6F4EC);

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        // ---- Shapes used by several icons

        static void Bolt(Sculpt s, float x, float y, float k, Color c, float roll = 0) =>
            s.Glow(c, 1).Push(V(x, y, 0), V(0, 0, roll), k).Extrude(0.16f, 0.035f, 0.12f, 0.62f, -0.34f, -0.08f, -0.06f, -0.08f, -0.18f, -0.62f, 0.34f, 0.12f, 0.06f, 0.12f, 0.3f, 0.62f).Pop();

        static void Arrow(Sculpt s, float x, float y, float k, Color c, float roll = 0, float glow = 0.55f) =>
            s.Glow(c, glow).Push(V(x, y, 0), V(0, 0, roll), k).Extrude(0.16f, 0.035f, 0, 0.5f, -0.4f, 0.06f, -0.17f, 0.06f, -0.17f, -0.45f, 0.17f, -0.45f, 0.17f, 0.06f, 0.4f, 0.06f).Pop();

        static void Chevron(Sculpt s, float x, float y, float k, Color c, float roll = 0) =>
            s.Glow(c, 0.6f).Push(V(x, y, 0), V(0, 0, roll), k).Extrude(0.14f, 0.03f, 0, 0.3f, -0.45f, -0.12f, -0.45f, -0.36f, 0, 0.05f, 0.45f, -0.36f, 0.45f, -0.12f).Pop();

        static void Star(Sculpt s, float x, float y, float k, Color c, float glow, int tips = 5, float inner = 0.46f, float depth = 0.2f)
        {
            var p = new List<Vector2>();
            for (int i = 0; i < tips * 2; i++)
            {
                float a = i * Mathf.PI / tips + Mathf.PI / 2, r = i % 2 == 0 ? 0.6f : 0.6f * inner;
                p.Add(new Vector2(Mathf.Cos(a) * r, Mathf.Sin(a) * r));
            }
            if (glow > 0) s.Glow(c, glow); else s.Paint(c, 0.7f, 0.2f);
            s.Push(V(x, y, 0), Vector3.zero, k).Extrude(depth, 0.05f, p).Pop();
        }

        static void Heart(Sculpt s, float x, float y, float k, Color c, float gloss = 0.7f)
        {
            // Two arcs and straight sides down to the tip.
            var p = new List<Vector2> { new Vector2(0, -0.6f) };
            for (int i = 0; i <= 9; i++) { float a = Mathf.Lerp(-42, 158, i / 9f) * Mathf.Deg2Rad; p.Add(new Vector2(0.28f + Mathf.Cos(a) * 0.31f, 0.18f + Mathf.Sin(a) * 0.31f)); }
            for (int i = 9; i >= 0; i--) { Vector2 q = p[i + 1]; p.Add(new Vector2(-q.x, q.y)); }
            s.Paint(c, gloss).Push(V(x, y, 0), Vector3.zero, k).Extrude(0.34f, 0.09f, p).Pop();
        }

        /// <summary>Rings of a wave as seen from the side it goes to.</summary>
        static void Waves(Sculpt s, float x, float y, int count, float first, float step, float r, Color c, float from, float to, float glow = 1)
        {
            s.Push(V(x, y, 0), V(-90, 0, 0));
            for (int i = 0; i < count; i++) s.Glow(c, glow).Torus(Vector3.zero, first + i * step, r * (1 - i * 0.16f), 18, 6, from, to);
            s.Pop();
        }

        /// <summary>Speed lines to the left of a thing that flies to the right.</summary>
        static void Streaks(Sculpt s, float x, float y, float length, float spread, int count, Color c)
        {
            s.Glow(c, 0.7f);
            for (int i = 0; i < count; i++)
            {
                float k = count == 1 ? 0 : i / (count - 1f) - 0.5f, l = length * (1 - Mathf.Abs(k) * 0.7f);
                s.Tube(V(x, y + k * spread, 0.2f), V(x - l, y + k * spread, 0.2f), 0.045f, 0.002f, 6);
            }
        }

        static void Nut(Sculpt s, float x, float y, float r, Color c, float pitch = -62, float roll = 12) =>
            s.Push(V(x, y, 0), V(pitch, 0, roll)).Paint(c, 0.8f, 0.7f).Lathe(Vector3.zero, 6, r * 0.52f, r * 0.34f, r * 0.95f, r * 0.34f, r, r * 0.26f, r, -r * 0.26f, r * 0.95f, -r * 0.34f, r * 0.52f, -r * 0.34f).Paint(Dark, 0.3f).Lathe(Vector3.zero, 12, r * 0.5f, -r * 0.34f, r * 0.5f, r * 0.34f).Pop();

        static void Screw(Sculpt s, Vector3 at, Vector3 turn, float k, Color c)
        {
            s.Push(at, turn, k).Paint(c, 0.8f, 0.7f).Lathe(Vector3.zero, 6, 0, 0.5f, 0.2f, 0.5f, 0.22f, 0.46f, 0.22f, 0.34f, 0.1f, 0.34f);
            for (int i = 0; i < 7; i++) s.Lathe(V(0, 0.22f - i * 0.1f, 0), 9, 0.085f, 0.1f, 0.115f, 0.06f, 0.085f, 0);
            s.Pop();
        }

        /// <summary>Open wrench along +y.</summary>
        static void Wrench(Sculpt s, Vector3 at, float roll, float k, Color c) =>
            s.Push(at, V(0, 0, roll), k).Paint(c, 0.8f, 0.75f).Extrude(0.12f, 0.03f, -0.09f, -0.6f, 0.09f, -0.6f, 0.09f, 0.3f, 0.25f, 0.44f, 0.25f, 0.74f, 0.1f, 0.8f, 0.1f, 0.56f, -0.1f, 0.56f, -0.1f, 0.8f, -0.25f, 0.74f, -0.25f, 0.44f, -0.09f, 0.3f)
                .Push(V(0, -0.62f, 0), V(-90, 0, 0)).Torus(Vector3.zero, 0.13f, 0.06f, 12, 6).Pop().Pop();

        /// <summary>Big rotten hand reaching up, the palm to the viewer.</summary>
        static void RottenHand(Sculpt s, Color skin, Color claw, float curl)
        {
            s.Paint(skin, 0.35f).Loft(10, 0.4f, new Sculpt.Ring(0, -0.75f, 0, 0.17f, 0.13f), new Sculpt.Ring(0, -0.38f, 0, 0.18f, 0.14f), new Sculpt.Ring(0, -0.2f, 0, 0.3f, 0.15f), new Sculpt.Ring(0, 0.08f, 0, 0.33f, 0.15f), new Sculpt.Ring(0, 0.16f, 0, 0.26f, 0.1f));
            for (int i = 0; i < 4; i++)
            {
                float x = -0.25f + i * 0.165f, lean = x * 0.75f, l = i == 0 || i == 3 ? 0.2f : 0.26f;
                Vector3 a = V(x, 0.1f, 0), b = a + V(lean * 0.6f, l, -0.05f), c = b + V(lean * 0.2f, l * (1 - curl), -0.24f * (0.4f + curl)), d = c + V(0, -0.14f * curl + 0.03f, -0.13f);
                s.Paint(skin, 0.35f).Tube(a, b, 0.085f, 0.075f, 8).Ball(b, Vector3.one * 0.08f, 8, 6).Tube(b, c, 0.075f, 0.062f, 8).Ball(c, Vector3.one * 0.064f, 8, 6);
                s.Paint(claw, 0.6f).Tube(c, d + (d - c) * 0.4f, 0.055f, 0.004f, 7);
            }
            s.Paint(skin, 0.35f).Tube(V(0.25f, -0.15f, -0.03f), V(0.48f, 0.05f, -0.12f), 0.095f, 0.075f, 8).Ball(V(0.48f, 0.05f, -0.12f), Vector3.one * 0.078f, 8, 6).Tube(V(0.48f, 0.05f, -0.12f), V(0.5f, 0.22f, -0.26f), 0.072f, 0.06f, 8).Paint(claw, 0.6f).Tube(V(0.5f, 0.22f, -0.26f), V(0.46f, 0.36f, -0.4f), 0.054f, 0.004f, 7);
            // A torn sleeve and stitches.
            s.Paint(Hex(0x6B4B8A), 0.2f).Loft(10, 0.3f, new Sculpt.Ring(0, -0.86f, 0, 0.26f, 0.22f), new Sculpt.Ring(0, -0.6f, 0, 0.23f, 0.19f));
            for (int i = 0; i < 6; i++) s.Tube(V(-0.2f + i * 0.08f, -0.62f, -0.17f), V(-0.2f + i * 0.08f, -0.5f + i % 2 * 0.06f, -0.17f), 0.045f, 0.002f, 4);
            s.Paint(Hex(0x4A2028), 0.3f);
            for (int i = 0; i < 3; i++) s.Box(-0.08f + i * 0.08f, -0.05f - i * 0.03f, -0.155f, 0.02f, 0.13f, 0.03f, 0.005f);
            s.Push(V(0, -0.08f, -0.15f), V(0, 0, -20)).Box(0, 0, 0, 0.27f, 0.018f, 0.03f, 0.004f).Pop();
        }

        static void Skull(Sculpt s, float x, float y, float k, Color c, Color eye)
        {
            s.Push(V(x, y, 0), Vector3.zero, k).Paint(c, 0.45f).Ball(V(0, 0.12f, 0), V(0.46f, 0.44f, 0.4f), 16, 11).Loft(12, 0.5f, new Sculpt.Ring(0, -0.42f, -0.06f, 0.2f, 0.2f), new Sculpt.Ring(0, -0.2f, -0.06f, 0.28f, 0.28f), new Sculpt.Ring(0, 0, -0.04f, 0.32f, 0.3f));
            s.Paint(Hex(0x241420), 0.4f).Mirror(q => s.Ball(V(q * 0.17f, 0.06f, -0.33f), V(0.125f, 0.135f, 0.09f), 10, 7)).Push(V(0, -0.1f, -0.38f), Vector3.zero).Extrude(0.06f, 0, 0, 0.09f, -0.055f, -0.04f, 0.055f, -0.04f).Pop();
            s.Glow(eye, 1.3f).Mirror(q => s.Ball(V(q * 0.165f, 0.05f, -0.41f), Vector3.one * 0.052f, 8, 6));
            s.Paint(Hex(0x241420), 0.4f);
            for (int i = 0; i < 4; i++) s.Box(-0.12f + i * 0.08f, -0.35f, -0.26f, 0.016f, 0.13f, 0.03f, 0);
            s.Pop();
        }

        static void Watch(Sculpt s, Color body, Color hand)
        {
            s.Push(Vector3.zero, V(-90, 0, 0)).Paint(body, 0.8f, 0.6f).Lathe(Vector3.zero, 24, 0, -0.12f, 0.52f, -0.12f, 0.56f, -0.06f, 0.56f, 0.08f, 0.5f, 0.14f, 0.45f, 0.14f, 0.45f, 0.1f).Paint(White, 0.4f).Lathe(Vector3.zero, 24, 0.46f, 0.1f, 0, 0.1f).Pop();
            s.Paint(body, 0.8f, 0.6f).Can(0, 0.55f, 0, 0.07f, 0.12f, 10).Can(0, 0.66f, 0, 0.13f, 0.08f, 12).Push(V(0.36f, 0.47f, 0), V(0, 0, -40)).Can(0, 0, 0, 0.055f, 0.1f, 8).Pop();
            s.Paint(Dark, 0.4f);
            for (int i = 0; i < 12; i++) { float a = i * Mathf.PI / 6; s.Push(V(Mathf.Sin(a) * 0.37f, Mathf.Cos(a) * 0.37f, -0.11f), V(0, 0, -i * 30)).Box(0, 0, 0, 0.026f, i % 3 == 0 ? 0.1f : 0.05f, 0.02f, 0).Pop(); }
            s.Glow(hand, 0.5f).Push(V(0, 0, -0.14f), V(0, 0, -48)).Box(0, 0.15f, 0, 0.05f, 0.34f, 0.03f, 0.01f).Pop().Push(V(0, 0, -0.14f), Vector3.zero).Box(0, 0.09f, 0, 0.06f, 0.22f, 0.03f, 0.01f).Pop().Paint(Dark).Ball(V(0, 0, -0.15f), Vector3.one * 0.05f, 10, 6);
        }

        /// <summary>Clenched fist, the forearm goes down. The knuckles look at the viewer.</summary>
        static void Fist(Sculpt s, float x, float y, float k, Color c, Color nail, bool cracked, float roll = 0)
        {
            float gloss = cracked ? 0.12f : 0.4f;
            Color dark = Color.Lerp(c, Color.black, 0.22f);
            s.Push(V(x, y, 0), V(0, 0, roll), k).Push(Vector3.zero, V(12, 20, 0));
            s.Paint(c, gloss).Loft(10, 0.45f, cracked, new Sculpt.Ring(0, -0.86f, 0.04f, 0.24f, 0.2f), new Sculpt.Ring(0, -0.5f, 0.04f, 0.23f, 0.19f), new Sculpt.Ring(0, -0.28f, 0.04f, 0.2f, 0.17f), new Sculpt.Ring(0, -0.12f, 0.02f, 0.31f, 0.22f), new Sculpt.Ring(0, 0.2f, 0.02f, 0.35f, 0.24f), new Sculpt.Ring(0, 0.34f, 0.02f, 0.3f, 0.19f));
            for (int i = 0; i < 4; i++)
            {
                float u = -0.27f + i * 0.18f, h = 0.03f * (i == 1 || i == 2 ? 1 : -0.6f);
                s.Paint(c, gloss).Ball(V(u, 0.27f + h, -0.12f), V(0.098f, 0.12f, 0.16f), 9, 7, 0, 1, cracked).Ball(V(u, 0.11f + h, -0.27f), V(0.094f, 0.13f, 0.1f), 9, 7, 0, 1, cracked);
                s.Paint(dark, gloss).Ball(V(u, -0.04f + h, -0.22f), V(0.088f, 0.07f, 0.09f), 8, 6, 0, 1, cracked);
            }
            s.Paint(c, gloss).Tube(V(0.36f, -0.14f, -0.1f), V(0.2f, -0.1f, -0.3f), 0.115f, 0.1f, 9, true, cracked).Ball(V(0.2f, -0.1f, -0.3f), Vector3.one * 0.102f, 9, 6, 0, 1, cracked).Tube(V(0.2f, -0.1f, -0.3f), V(-0.04f, -0.07f, -0.34f), 0.1f, 0.075f, 9, true, cracked).Ball(V(-0.04f, -0.07f, -0.34f), Vector3.one * 0.077f, 9, 6, 0, 1, cracked);
            if (cracked) s.Glow(nail, 1.1f).Cable(0.02f, 1, V(-0.33f, 0.02f, -0.18f), V(-0.2f, -0.12f, -0.23f), V(-0.24f, -0.26f, -0.2f), V(-0.09f, -0.4f, -0.17f), V(-0.12f, -0.58f, -0.18f), V(0.02f, -0.74f, -0.19f)).Cable(0.015f, 1, V(-0.09f, -0.4f, -0.17f), V(0.06f, -0.34f, -0.17f), V(0.14f, -0.46f, -0.16f)).Cable(0.018f, 1, V(-0.2f, 0.36f, -0.25f), V(-0.1f, 0.24f, -0.33f), V(-0.12f, 0.12f, -0.38f), V(0.0f, 0.03f, -0.36f));
            else s.Paint(nail, 0.6f).Push(V(-0.03f, -0.06f, -0.41f), V(0, 0, 0)).Ball(Vector3.zero, V(0.05f, 0.04f, 0.02f), 8, 5).Pop();
            s.Pop().Pop();
        }

        static void Shoe(Sculpt s, Color c, Color stripe)
        {
            s.Paint(White, 0.4f).Extrude(0.34f, 0.05f, -0.55f, -0.3f, 0.6f, -0.3f, 0.66f, -0.18f, 0.6f, -0.12f, -0.55f, -0.12f);
            s.Paint(c, 0.4f).Extrude(0.3f, 0.07f, -0.52f, -0.14f, 0.58f, -0.14f, 0.55f, 0.02f, 0.32f, 0.1f, 0.05f, 0.24f, -0.02f, 0.42f, -0.36f, 0.44f, -0.5f, 0.36f, -0.46f, 0.1f);
            s.Glow(stripe, 0.4f).Push(V(0, 0, -0.155f), Vector3.zero).Extrude(0.03f, 0, -0.3f, -0.1f, -0.2f, -0.1f, -0.04f, 0.14f, -0.13f, 0.18f).Extrude(0.03f, 0, -0.12f, -0.1f, -0.02f, -0.1f, 0.12f, 0.1f, 0.03f, 0.13f).Pop();
            s.Paint(White, 0.3f);
            for (int i = 0; i < 3; i++) s.Push(V(0.1f + i * 0.09f, 0.2f - i * 0.05f, 0), V(0, 0, -28)).Box(0, 0, 0, 0.035f, 0.05f, 0.24f, 0.01f).Pop();
        }

        static void Wing(Sculpt s, float x, float y, Color c)
        {
            s.Paint(c, 0.4f);
            for (int i = 0; i < 4; i++) s.Push(V(x, y + i * 0.09f, -0.12f + i * 0.03f), V(0, 0, 62 - i * 14)).Extrude(0.05f, 0.015f, -0.06f, 0, 0.06f, 0, 0.09f, 0.34f + i * 0.07f, 0, 0.5f + i * 0.09f, -0.07f, 0.3f + i * 0.06f).Pop();
        }

        static void Bricks(Sculpt s)
        {
            Color a = Hex(0xC05A3E), b = Hex(0xA9482F);
            for (int row = 0; row < 4; row++)
                for (int i = 0; i < 4; i++)
                {
                    float x = -0.57f + i * 0.33f + row % 2 * 0.16f, y = -0.45f + row * 0.23f;
                    if (x > 0.52f || row == 3 && i > 1 || row == 2 && i == 3 || row == 1 && i == 3) continue;
                    s.Paint((i + row) % 2 == 0 ? a : b, 0.15f).Box(x, y, 0, 0.3f, 0.2f, 0.26f, 0.03f);
                }
            s.Push(V(0.42f, 0.2f, -0.1f), V(20, 30, 32)).Box(0, 0, 0, 0.28f, 0.19f, 0.22f, 0.03f).Pop().Push(V(0.62f, -0.12f, -0.12f), V(10, -30, -20)).Box(0, 0, 0, 0.2f, 0.17f, 0.2f, 0.03f).Pop();
        }

        static void Impact(Sculpt s, float x, float y, float k, Color outer, Color inner)
        {
            s.Push(V(0, 0, 0.35f), Vector3.zero);
            Star(s, x, y, k, outer, 0.8f, 9, 0.6f, 0.06f);
            s.Push(V(0, 0, -0.08f), Vector3.zero);
            Star(s, x, y, k * 0.68f, inner, 1.1f, 9, 0.6f, 0.06f);
            s.Pop().Pop();
        }

        static void Bubbles(Sculpt s, Color c, params float[] xyr)
        {
            s.Glow(c, 0.5f);
            for (int i = 0; i + 2 < xyr.Length; i += 3) s.Ball(xyr[i], xyr[i + 1], 0.25f, xyr[i + 2], 12, 8);
        }

        static void Jaws(Sculpt s)
        {
            s.Paint(Hex(0x8C2434), 0.5f).Push(V(0, 0, 0.12f), V(-90, 0, 0)).Lathe(Vector3.zero, 18, 0, -0.05f, 0.5f, -0.05f, 0.54f, 0.02f, 0.5f, 0.06f).Paint(Hex(0x2A0A12), 0.3f).Lathe(Vector3.zero, 18, 0.5f, 0.05f, 0, 0.05f).Pop();
            s.Paint(Hex(0xC5404E), 0.6f).Push(V(0, 0, 0), V(-90, 0, 0)).Torus(Vector3.zero, 0.55f, 0.11f, 24, 8).Pop();
            s.Paint(Hex(0xE8667A), 0.6f).Ball(V(0, -0.28f, -0.02f), V(0.26f, 0.13f, 0.12f), 12, 7);
            s.Paint(Bone, 0.6f);
            for (int i = 0; i < 7; i++)
            {
                float x = -0.39f + i * 0.13f, h = Mathf.Sqrt(Mathf.Max(0, 0.25f - x * x)), l = i % 2 == 0 ? 0.3f : 0.2f;
                s.Tube(V(x, h + 0.04f, -0.06f), V(x * 0.85f, h - l, -0.12f), 0.075f, 0.004f, 6).Tube(V(x, -h - 0.04f, -0.06f), V(x * 0.85f, -h + l * 0.8f, -0.12f), 0.07f, 0.004f, 6);
            }
        }

        // ---- The list

        public static List<IconShot> All()
        {
            var list = new List<IconShot>();
            IconShot Add(string id, Color aura) { var i = new IconShot(id, aura); list.Add(i); return i; }

            // Hero skills.
            Add("skill/whirl", HeroGlow).Show("weapon/katana", -58, 62, 0, -0.12f, -0.12f, 0, 1.05f).Draw(s => { for (int i = 0; i < 3; i++) { s.Push(Vector3.zero, V(0, 0, i * 120)); Waves(s, 0, 0, 1, 0.72f, 0.1f, 0.07f, i == 0 ? Gold : HeroGlow, 15, 110); s.Pop(); } });
            Add("skill/repair", HeroGlow).Show("wrench", 0, 0, -38).Draw(s => { s.Push(V(0.52f, 0.5f, -0.4f), Vector3.zero); s.Glow(Hex(0x7CFF8A), 1.4f).Box(0, 0, 0, 0.44f, 0.14f, 0.1f, 0.02f).Box(0, 0, 0, 0.14f, 0.44f, 0.1f, 0.02f); s.Pop(); });
            Add("skill/rocket_cart", HeroGlow).Show("rocket_cart", -16, 128, 8, 0.1f, -0.4f, 0).Draw(s =>
            {
                for (int i = 0; i < 3; i++) s.Glow(i == 1 ? Hex(0xFFE27A) : Hex(0xFF7A2A), 1.2f).Tube(V(-0.42f, -0.02f + (i - 1) * 0.12f, 0.1f), V(-1.05f + i % 2 * 0.2f, -0.12f + (i - 1) * 0.2f, 0.1f), 0.12f, 0.003f, 8);
            });
            // Horde skills.
            Add("skill/shield_wall", HordeGlow).Show("trophy/riot_shield", 0, 18, 6, -0.38f, 0, 0.12f).Show("trophy/riot_shield", 0, -18, -6, 0.38f, 0, 0.12f).Show("trophy/riot_shield", 0, 0, 0, 0, -0.04f, -0.2f, 1.12f);
            Add("skill/grab", HordeGlow).Draw(s => { s.Push(Vector3.zero, V(0, 0, 14)); RottenHand(s, Skin, Hex(0x3C4028), 0.55f); s.Pop(); });
            Add("skill/toxic_death", HordeGlow).Draw(s => { Skull(s, 0, 0.08f, 1, Hex(0xDDF0B0), Hex(0xB6FF3A)); Bubbles(s, Hex(0x6FD52A), -0.55f, -0.38f, 0.26f, -0.26f, -0.52f, 0.24f, 0.08f, -0.55f, 0.27f, 0.42f, -0.48f, 0.25f, 0.62f, -0.28f, 0.2f, -0.62f, 0.02f, 0.14f, 0.62f, 0.12f, 0.11f); });
            Add("skill/pounce", HordeGlow).Pose("zombie/Runner", 128, V(95, 25, 20), null, 34).Draw(s => { s.Push(V(0.3f, 0.78f, 0.6f), V(0, 0, 40)); Streaks(s, -0.35f, 0.1f, 0.6f, 0.7f, 5, Hex(0xB6FF3A)); s.Pop(); }).Frame(0.52f, 0.66f, 1.74f);
            Add("skill/evade", HordeGlow).Draw(s => { s.Push(V(0.15f, 0.05f, 0), V(0, 0, 14)); Shoe(s, Hex(0xE8F03A), Hex(0xFF5A2A)); s.Pop(); Streaks(s, -0.45f, -0.05f, 0.6f, 0.55f, 4, White); });
            Add("skill/screech", HordeGlow).Pose("zombie/Runner", 208, V(0, 10, 0)).Draw(s => { s.Push(V(0.02f, 1.02f, -0.45f), V(0, 0, 0)); Waves(s, 0, 0, 3, 0.27f, 0.11f, 0.03f, Hex(0xFFD23A), 142, 218); Waves(s, 0, 0, 3, 0.27f, 0.11f, 0.03f, Hex(0xFFD23A), -38, 38); s.Pop(); }).Frame(0.0f, 1.04f, 1.1f);
            Add("skill/ram", HordeGlow).Pose("zombie/Tank", 118, V(40, 10, 60), null, 28).Draw(s => { s.Push(V(1.38f, 1.02f, 0), Vector3.zero); Impact(s, 0, 0, 1.15f, Hex(0xFF7A2A), Hex(0xFFE27A)); s.Pop(); Streaks(s, -0.02f, 1.0f, 0.55f, 0.9f, 4, White); }).Frame(0.72f, 1.0f, 2.15f);
            Add("skill/throw", HordeGlow).Show("shot/debris", -34, 52, 24, 0.22f, 0.16f, 0, 2.1f).Draw(s =>
            {
                s.Push(V(0.1f, 0, 0.35f), V(0, 0, 38)); Streaks(s, -0.12f, 0, 1.0f, 0.62f, 5, Hex(0xFFC23A)); s.Pop().Paint(Stone, 0.15f);
                for (int i = 0; i < 5; i++) s.Push(V(-0.5f + i * 0.19f, 0.34f - i * 0.21f, -0.1f), V(i * 50, i * 80, i * 33)).Box(0, 0, 0, 0.13f, 0.11f, 0.12f, 0.02f).Pop();
            });
            Add("skill/stone_skin", HordeGlow).Draw(s => Fist(s, 0, 0, 1, Stone, Hex(0xFF9A3A), true));
            Add("skill/hijack", HordeGlow).Show("tower/Nailgun/1", 14, 215, 0, 0.12f, -0.55f, 0, 0.9f).Draw(s =>
            {
                s.Glow(Hex(0xFF3A2A), 0.7f).Cable(0.05f, 6, V(-0.85f, -0.55f, -0.4f), V(-0.62f, -0.1f, -0.5f), V(-0.75f, 0.35f, -0.4f), V(-0.32f, 0.42f, -0.45f));
                s.Push(V(-0.3f, 0.42f, -0.45f), V(0, 0, -90)).Paint(Hex(0xD8322C), 0.5f).Can(0, 0, 0, 0.12f, 0.2f, 10).Paint(Steel, 0.8f, 0.8f).Can(-0.05f, 0.2f, 0, 0.022f, 0.12f, 6).Can(0.05f, 0.2f, 0, 0.022f, 0.12f, 6).Pop();
            });
            Add("skill/zap", HordeGlow).Draw(s => { Bolt(s, 0, 0, 1, Hex(0x6FE8FF), -8); s.Push(V(0, 0, 0.2f), Vector3.zero); Bolt(s, -0.42f, -0.12f, 0.5f, Hex(0x3FA0FF), 14); Bolt(s, 0.46f, 0.16f, 0.5f, Hex(0x3FA0FF), -26); s.Pop(); });
            Add("skill/emp", HordeGlow).Draw(s =>
            {
                s.Push(V(0, 0, 0), V(-68, 0, 14)).Glow(Hex(0x6FE8FF), 0.9f).Torus(Vector3.zero, 0.62f, 0.045f, 30, 6).Glow(Hex(0xB56BFF), 0.9f).Torus(Vector3.zero, 0.82f, 0.03f, 34, 6).Pop();
                s.Glow(Hex(0xBFF6FF), 1.1f).Ball(0, 0, 0, 0.27f, 14, 10);
                for (int i = 0; i < 6; i++) { float a = i * 1.047f + 0.4f; s.Glow(Hex(0x8A7BFF), 1).Cable(0.02f, 1, V(Mathf.Cos(a) * 0.26f, Mathf.Sin(a) * 0.26f, -0.1f), V(Mathf.Cos(a + 0.18f) * 0.4f, Mathf.Sin(a + 0.18f) * 0.4f, -0.1f), V(Mathf.Cos(a - 0.05f) * 0.52f, Mathf.Sin(a - 0.05f) * 0.52f, -0.1f), V(Mathf.Cos(a + 0.1f) * 0.68f, Mathf.Sin(a + 0.1f) * 0.68f, -0.1f)); }
            });
            Add("skill/slam", RedGlow).Draw(s =>
            {
                Fist(s, 0, 0.1f, 0.95f, Hex(0xC2474A), Bone, false, 180);
                s.Push(V(0, -0.36f, 0), V(-14, 0, 0)).Glow(Hex(0xFF7A2A), 0.9f).Torus(Vector3.zero, 0.55f, 0.05f, 26, 6).Glow(Hex(0xFFC63A), 0.7f).Torus(Vector3.zero, 0.8f, 0.035f, 30, 6).Paint(Stone, 0.2f);
                for (int i = 0; i < 9; i++) { float a = i * 0.698f; s.Push(V(Mathf.Cos(a) * 0.62f, 0.04f + i % 3 * 0.07f, Mathf.Sin(a) * 0.62f), V(i * 40, i * 70, i * 30)).Box(0, 0, 0, 0.14f, 0.1f, 0.12f, 0.02f).Pop(); }
                s.Pop();
            });
            Add("skill/cart_throw", RedGlow).Show("shot/cart", -20, 115, 32, 0.2f, -0.2f, 0, 1).Draw(s => Streaks(s, -0.35f, 0.05f, 0.75f, 0.7f, 5, Hex(0xFF9A3A)));
            Add("skill/devour", RedGlow).Draw(Jaws);

            // Passives.
            Add("passive/hero_hp", HeroGlow).Draw(s => { Heart(s, 0, 0, 1, Hex(0xE8323C)); s.Paint(White, 0.4f).Push(V(0.02f, 0.06f, -0.2f), V(0, 0, 0)).Box(0, 0, 0, 0.14f, 0.44f, 0.06f, 0.02f).Box(0, 0, 0, 0.44f, 0.14f, 0.06f, 0.02f).Pop(); });
            Add("passive/hero_damage", HeroGlow).Show("weapon/katana", -48, 90, 0, -0.42f, -0.45f, 0, 1.15f).Show("weapon/spiked_bat", -48, -90, 0, 0.42f, -0.45f, 0.3f, 1.3f);
            Add("passive/hero_speed", HeroGlow).Draw(s => { s.Push(V(0.1f, -0.1f, 0), V(0, 0, 10)); Shoe(s, Hex(0x2FA8E8), Hex(0xFFC63A)); Wing(s, -0.36f, 0.16f, White); s.Pop(); });
            Add("passive/hero_towers", HeroGlow).Show("tower/Nailgun/2", 16, 208, 0, 0, -0.55f, 0.6f, 0.95f).Draw(s => Wrench(s, V(0.42f, 0.05f, -0.4f), -32, 0.72f, Gold));
            Add("passive/hero_cooldown", HeroGlow).Draw(s => { Watch(s, Hex(0x2FA8E8), Hex(0xFF5A2A)); s.Push(V(0.36f, -0.36f, -0.3f), Vector3.zero); Bolt(s, 0, 0, 0.62f, Hex(0xFFE04A), -10); s.Pop(); });
            Add("passive/hero_loot", HeroGlow).Show("trophy/cardboard_box", -24, 24, 0, 0, -0.35f, 0.1f, 1.1f).Draw(s => { Nut(s, -0.24f, 0.34f, 0.2f, Gold); Nut(s, 0.2f, 0.46f, 0.23f, Steel, -40, -20); Screw(s, V(0.02f, 0.72f, 0), V(0, 0, 32), 0.5f, Gold); });
            Add("passive/hero_regen", HeroGlow).Draw(s =>
            {
                s.Push(Vector3.zero, V(-14, 22, 0)).Paint(Hex(0xE8323C), 0.5f).Box(0, 0, 0, 1.05f, 0.74f, 0.36f, 0.08f).Paint(White, 0.4f).Box(0, 0, -0.19f, 0.2f, 0.52f, 0.04f, 0.015f).Box(0, 0, -0.19f, 0.52f, 0.2f, 0.04f, 0.015f).Paint(Dark, 0.4f).Cable(0.045f, 4, V(-0.2f, 0.37f, 0), V(-0.19f, 0.54f, 0), V(0.19f, 0.54f, 0), V(0.2f, 0.37f, 0)).Paint(Steel, 0.8f, 0.8f).Mirror(k => s.Box(k * 0.34f, 0.24f, -0.19f, 0.1f, 0.12f, 0.03f, 0.01f)).Pop();
                s.Push(V(0.48f, 0.42f, -0.35f), Vector3.zero); s.Glow(Green, 0.7f).Box(0, 0, 0, 0.12f, 0.38f, 0.1f, 0.03f).Box(0, 0, 0, 0.38f, 0.12f, 0.1f, 0.03f); s.Pop();
            });
            Add("passive/horde_hp", HordeGlow).Draw(s =>
            {
                Heart(s, 0, 0, 1, Hex(0x6FA544), 0.5f);
                s.Paint(Hex(0x3A5A28), 0.3f).Push(V(-0.18f, 0.08f, -0.2f), V(0, 0, 24)).Box(0, 0, 0, 0.03f, 0.46f, 0.04f, 0.008f);
                for (int i = 0; i < 4; i++) s.Box(0, -0.17f + i * 0.11f, 0, 0.17f, 0.026f, 0.05f, 0.006f);
                s.Pop().Paint(Blood, 0.7f).Ball(V(0.24f, 0.2f, -0.13f), V(0.14f, 0.11f, 0.08f), 10, 6).Tube(V(0.24f, 0.16f, -0.18f), V(0.24f, -0.1f, -0.2f), 0.035f, 0.05f, 7).Ball(V(0.24f, -0.12f, -0.2f), Vector3.one * 0.052f, 8, 6);
            });
            Add("passive/horde_damage", RedGlow).Draw(s =>
            {
                for (int i = 0; i < 3; i++)
                {
                    float x = -0.36f + i * 0.36f, l = i == 1 ? 0.78f : 0.62f;
                    s.Push(V(x, 0, 0), V(0, 0, -24)).Glow(Hex(0xFF4030), 0.65f).Extrude(0.14f, 0.03f, 0, l, -0.13f, 0.14f, -0.09f, -0.2f, 0, -l, 0.05f, -0.2f, 0.07f, 0.14f).Pop();
                }
            });
            Add("passive/horde_speed", HordeGlow).Draw(s =>
            {
                s.Push(V(0.15f, -0.05f, 0), V(0, 0, 6)); Shoe(s, Hex(0x7FB24A), Hex(0xD02A2E)); s.Pop();
                for (int i = 0; i < 4; i++) s.Glow(i % 2 == 0 ? Hex(0xFF7A2A) : Hex(0xFFD23A), 1).Tube(V(-0.36f, -0.28f + i * 0.13f, 0.08f), V(-0.95f + i % 2 * 0.16f, -0.18f + i * 0.2f, 0.08f), 0.11f, 0.003f, 7);
            });
            Add("passive/horde_structure", HordeGlow).Draw(s => { Bricks(s); s.Push(V(0.12f, 0.42f, -0.35f), V(0, 0, 38)).Paint(Wood, 0.3f).Can(0, -0.62f, 0, 0.055f, 0.78f, 8).Paint(Iron, 0.7f, 0.6f).Box(0, 0.24f, 0, 0.56f, 0.24f, 0.24f, 0.05f).Pop(); });
            Add("passive/horde_attack", RedGlow).Draw(s => { s.Push(V(-0.26f, 0.1f, 0.3f), V(0, 0, 30)); Fist(s, 0, 0, 0.72f, Hex(0x5E8646), Bone, false); s.Pop(); Fist(s, 0.2f, -0.08f, 0.9f, Skin, Bone, false, -14); Streaks(s, -0.42f, -0.42f, 0.4f, 0.34f, 3, Hex(0xFF5A3A)); });
            Add("passive/horde_pack", HordeGlow).Pose("zombie/Walking", 200, V(0, 8, 0), null, 0, -0.36f, -0.05f, 0.4f).Pose("zombie/Runner", 160, V(0, 8, 0), null, 0, 0.36f, 0.05f, 0.4f).Pose("zombie/Walking", 180, V(0, 8, 0), null, 0, 0, -0.12f, 0).Frame(0, 1, 1.12f);

            // Small signs of the interface.
            Add("stat/power", Warm).Draw(s => Star(s, 0, 0, 1, Hex(0xFF6A3A), 0.6f, 8, 0.55f));
            Add("stat/radius", Warm).Draw(s => { s.Push(Vector3.zero, V(-90, 0, 0)).Glow(Blue, 0.7f).Torus(Vector3.zero, 0.5f, 0.06f, 28, 6).Pop(); for (int i = 0; i < 4; i++) { float a = i * 90; s.Push(Vector3.zero, V(0, 0, a)); Arrow(s, 0, 0.3f, 0.4f, White, 0, 0.4f); s.Pop(); } });
            Add("stat/duration", Warm).Draw(s =>
            {
                s.Paint(Wood, 0.4f).Box(0, 0.52f, 0, 0.66f, 0.12f, 0.3f, 0.03f).Box(0, -0.52f, 0, 0.66f, 0.12f, 0.3f, 0.03f).Mirror(k => s.Can(k * 0.28f, -0.5f, 0, 0.035f, 1, 7));
                s.Glow(Hex(0xFFD23A), 0.4f).Lathe(Vector3.zero, 14, 0.2f, -0.46f, 0.2f, -0.36f, 0.02f, -0.12f, 0.015f, 0.05f, 0.13f, 0.22f, 0, 0.23f).Glass(Hex(0xBFF1FF), 0.35f).Lathe(Vector3.zero, 14, 0.24f, -0.46f, 0.24f, -0.32f, 0.04f, 0, 0.24f, 0.32f, 0.24f, 0.46f);
            });
            Add("stat/cooldown", Warm).Draw(s => Watch(s, Hex(0x2FA8E8), Hex(0xFF5A2A)));
            Add("stat/hp", RedGlow).Draw(s => Heart(s, 0, 0, 1, Hex(0xF0353F)));
            Add("stat/damage", RedGlow).Draw(s =>
            {
                s.Push(Vector3.zero, V(0, 0, -42)).Glow(White, 0.35f).Extrude(0.14f, 0.04f, 0, 0.86f, -0.15f, 0.62f, -0.15f, -0.2f, 0.15f, -0.2f, 0.15f, 0.62f);
                s.Glow(Hex(0xFF5A3A), 0.5f).Box(0, -0.27f, 0, 0.66f, 0.15f, 0.2f, 0.04f).Paint(Wood, 0.4f).Box(0, -0.54f, 0, 0.16f, 0.42f, 0.16f, 0.04f).Pop();
            });
            Add("stat/speed", Green).Draw(s => { Chevron(s, -0.3f, 0, 1.25f, Hex(0x55D66A), -90); Chevron(s, 0.22f, 0, 1.25f, Hex(0xB8FF8A), -90); });
            Add("stat/rate", Warm).Draw(s => Bolt(s, 0, 0, 1.1f, Hex(0xFFD93A)));
            Add("stat/range", HeroGlow).Draw(s => { Arrow(s, 0.12f, 0, 1.15f, Hex(0x5FD0FF), -90); s.Glow(White, 0.4f).Box(-0.62f, 0, 0, 0.13f, 0.8f, 0.16f, 0.03f); });
            Add("stat/shield", HeroGlow).Draw(s =>
            {
                s.Glow(White, 0.35f).Extrude(0.14f, 0.04f, -0.6f, 0.52f, -0.6f, -0.05f, -0.34f, -0.46f, 0, -0.7f, 0.34f, -0.46f, 0.6f, -0.05f, 0.6f, 0.52f, 0, 0.68f);
                s.Push(V(0, 0, -0.1f), Vector3.zero, 0.74f).Glow(Blue, 0.5f).Extrude(0.14f, 0.04f, -0.6f, 0.52f, -0.6f, -0.05f, -0.34f, -0.46f, 0, -0.7f, 0.34f, -0.46f, 0.6f, -0.05f, 0.6f, 0.52f, 0, 0.68f).Pop();
            });
            Add("stat/repair", Green).Draw(s => Wrench(s, Vector3.zero, -38, 1, Hex(0x7BE08A)));
            Add("stat/loot", Warm).Draw(s => Nut(s, 0, 0, 0.6f, Gold));
            Add("stat/noise", Violet).Draw(s => { s.Glow(White, 0.35f).Extrude(0.24f, 0.04f, -0.6f, 0.2f, -0.6f, -0.2f, -0.36f, -0.2f, 0, -0.5f, 0, 0.5f, -0.36f, 0.2f); Waves(s, 0.02f, 0, 2, 0.32f, 0.26f, 0.07f, Hex(0xC98BFF), -45, 45, 0.6f); });

            Add("ui/scrap", Warm).Draw(s => { Nut(s, -0.2f, 0.16f, 0.42f, Steel, -46, 20); Nut(s, 0.32f, -0.2f, 0.36f, Gold, -50, -18); Screw(s, V(-0.22f, -0.42f, -0.2f), V(0, 0, 72), 0.72f, Hex(0xE08A4A)); });
            Add("ui/brains", Violet).Draw(s =>
            {
                s.Paint(Hex(0xF07FA8), 0.55f).Ball(V(0, 0, 0), V(0.56f, 0.44f, 0.4f), 16, 10);
                for (int i = 0; i < 17; i++) { float a = i * 2.4f, r = 0.1f + i * 0.026f; Vector3 p = V(Mathf.Cos(a) * r, Mathf.Sin(a) * r * 0.76f, 0); p.z = -0.4f * Mathf.Sqrt(Mathf.Max(0, 1 - p.x * p.x / 0.32f - p.y * p.y / 0.2f)); s.Paint(i % 2 == 0 ? Hex(0xFF9CC0) : Hex(0xE8709A), 0.6f).Push(p, V(0, 0, i * 51)).Ball(Vector3.zero, V(0.18f, 0.085f, 0.09f), 9, 6).Pop(); }
                s.Paint(Hex(0xA83A62), 0.4f).Box(0, 0.05f, -0.42f, 0.03f, 0.66f, 0.12f, 0.01f).Paint(Hex(0xD0648C), 0.5f).Tube(V(0.1f, -0.36f, 0.05f), V(0.18f, -0.62f, 0.05f), 0.13f, 0.08f, 9);
            });
            Add("ui/parts", Warm).Draw(s => { Wrench(s, V(-0.05f, 0, 0), 38, 0.95f, Steel); Nut(s, 0.3f, 0.32f, 0.3f, Gold); });
            Add("ui/star", Warm).Draw(s => Star(s, 0, 0, 1, Gold, 0.35f));
            Add("ui/star_off", new Color(0, 0, 0, 0)).Draw(s => Star(s, 0, 0, 1, Hex(0x3C4358), 0));
            Add("ui/lock", Warm).Draw(s => s.Paint(Steel, 0.8f, 0.7f).Cable(0.085f, 5, V(-0.27f, 0, 0), V(-0.28f, 0.42f, 0), V(0, 0.64f, 0), V(0.28f, 0.42f, 0), V(0.27f, 0, 0)).Paint(Gold, 0.6f, 0.3f).Box(0, -0.24f, 0, 0.86f, 0.68f, 0.34f, 0.08f).Paint(Dark, 0.4f).Push(V(0, -0.18f, -0.18f), V(-90, 0, 0)).Can(0, -0.01f, 0, 0.1f, 0.03f, 14).Pop().Push(V(0, -0.32f, -0.185f), Vector3.zero).Extrude(0.03f, 0, -0.05f, 0.12f, 0.05f, 0.12f, 0.075f, -0.12f, -0.075f, -0.12f).Pop());
            Add("ui/skull", RedGlow).Draw(s => Skull(s, 0, 0.05f, 1.15f, Bone, Hex(0xFF4A3A)));
            Add("ui/level", Warm).Draw(s => { Chevron(s, 0, 0.3f, 1, Hex(0xFFE27A)); Chevron(s, 0, -0.04f, 1, Gold); Chevron(s, 0, -0.38f, 1, Hex(0xFF8A2A)); });
            Add("ui/check", Green).Draw(s => s.Glow(Green, 0.6f).Extrude(0.18f, 0.04f, -0.55f, 0.02f, -0.38f, 0.2f, -0.14f, -0.06f, 0.4f, 0.5f, 0.58f, 0.32f, -0.14f, -0.42f));
            Add("ui/cross", RedGlow).Draw(s => s.Glow(Hex(0xFF5A4A), 0.5f).Push(Vector3.zero, V(0, 0, 45)).Box(0, 0, 0, 0.24f, 1.1f, 0.18f, 0.05f).Box(0, 0, 0, 1.1f, 0.24f, 0.18f, 0.05f).Pop());
            Add("ui/play", Green).Draw(s => s.Glow(White, 0.35f).Extrude(0.2f, 0.05f, -0.36f, 0.52f, -0.36f, -0.52f, 0.52f, 0));
            Add("ui/pause", HeroGlow).Draw(s => s.Glow(White, 0.35f).Box(-0.24f, 0, 0, 0.26f, 0.95f, 0.18f, 0.05f).Box(0.24f, 0, 0, 0.26f, 0.95f, 0.18f, 0.05f));
            Add("ui/restart", HeroGlow).Draw(s => s.Glow(White, 0.35f).Push(Vector3.zero, V(-90, 0, 0)).Torus(Vector3.zero, 0.42f, 0.09f, 24, 7, 60, 345).Pop().Push(V(0.43f, 0.04f, 0), V(0, 0, 16)).Extrude(0.18f, 0.03f, -0.28f, 0, 0.28f, 0, 0, -0.32f).Pop());
            Add("ui/home", HeroGlow).Draw(s => s.Paint(White, 0.4f).Box(0, -0.22f, 0, 0.72f, 0.56f, 0.34f, 0.03f).Paint(Hex(0xE8523C), 0.4f).Extrude(0.44f, 0.05f, -0.62f, 0, 0.62f, 0, 0, 0.56f).Paint(Hex(0x7A4B2A), 0.4f).Box(0, -0.32f, -0.17f, 0.2f, 0.36f, 0.04f, 0.01f));
            Add("ui/sound", HeroGlow).Draw(s => { s.Paint(White, 0.4f).Extrude(0.3f, 0.04f, -0.5f, 0.16f, -0.5f, -0.16f, -0.28f, -0.16f, 0.04f, -0.42f, 0.04f, 0.42f, -0.28f, 0.16f); Waves(s, 0.05f, 0, 3, 0.2f, 0.17f, 0.045f, HeroGlow, -42, 42); });
            Add("ui/dice", Violet).Draw(s =>
            {
                s.Push(Vector3.zero, V(-24, 38, 8)).Paint(White, 0.5f).Box(0, 0, 0, 0.82f, 0.82f, 0.82f, 0.09f).Paint(Hex(0xE8323C), 0.5f);
                s.Ball(V(0, 0, -0.41f), V(0.12f, 0.12f, 0.03f), 12, 6).Mirror(k => s.Ball(V(k * 0.2f, 0.41f, k * 0.2f), V(0.09f, 0.03f, 0.09f), 10, 6)).Mirror(k => s.Ball(V(-0.41f, k * 0.2f, k * 0.2f), V(0.03f, 0.09f, 0.09f), 10, 6).Ball(V(0.41f, k * 0.2f, k * 0.2f), V(0.03f, 0.09f, 0.09f), 10, 6)).Pop();
            });
            Add("ui/hammer", Warm).Draw(s => { s.Push(V(0, 0, -0.05f), V(0, 0, -40)).Paint(Wood, 0.3f).Can(0, -0.78f, 0, 0.065f, 1.05f, 8).Paint(Iron, 0.8f, 0.7f).Box(0, 0.38f, 0, 0.62f, 0.27f, 0.27f, 0.06f).Paint(Hex(0xE8323C), 0.5f).Box(0.21f, 0.38f, 0, 0.1f, 0.29f, 0.29f, 0.03f).Pop(); Wrench(s, V(0, -0.05f, 0.25f), 40, 0.95f, Steel); });
            Add("ui/flask", HordeGlow).Draw(s =>
            {
                s.Glow(Hex(0x8DFF3A), 0.6f).Lathe(V(0, 0, 0), 16, 0, -0.5f, 0.42f, -0.5f, 0.47f, -0.42f, 0.27f, -0.06f, 0, -0.05f).Ball(0.12f, 0.1f, 0, 0.055f, 9, 6).Ball(-0.07f, 0.26f, 0, 0.04f, 8, 6).Ball(0.03f, 0.75f, 0, 0.05f, 8, 6);
                s.Glass(Hex(0xBFF1FF), 0.28f).Lathe(Vector3.zero, 18, 0, -0.54f, 0.48f, -0.54f, 0.54f, -0.44f, 0.15f, 0.2f, 0.15f, 0.52f).Paint(White, 0.6f).Push(V(0, 0.54f, 0), Vector3.zero).Torus(Vector3.zero, 0.16f, 0.04f, 16, 6).Pop();
            });
            Add("ui/core", HeroGlow).Show("core", -10, 24, 14, 0, -0.3f, 0, 1);
            Add("ui/generator", Warm).Show("generator", 22, 210);
            Add("ui/theme_random", Violet).Draw(s => s.Glow(White, 0.4f).Cable(0.1f, 6, V(-0.28f, 0.24f, 0), V(-0.18f, 0.52f, 0), V(0.14f, 0.56f, 0), V(0.3f, 0.3f, 0), V(0.1f, 0.05f, 0), V(0, -0.18f, 0)).Ball(0, -0.47f, 0, 0.125f, 12, 8));
            Add("ui/gear", HeroGlow).Draw(s => { s.Paint(Steel, 0.8f, 0.6f); for (int i = 0; i < 8; i++) s.Push(Vector3.zero, V(0, 0, i * 45)).Box(0, 0.5f, 0, 0.22f, 0.26f, 0.24f, 0.04f).Pop(); s.Push(Vector3.zero, V(-90, 0, 0)).Torus(Vector3.zero, 0.33f, 0.14f, 28, 9).Pop(); });
            Add("ui/bots", HeroGlow).Draw(s =>
            {
                // Two robots of the two sides look at each other.
                for (int k = -1; k <= 1; k += 2)
                {
                    Color skin = k < 0 ? Gold : Hex(0xF05CB2);
                    s.Push(V(k * 0.42f, -0.12f, 0), V(0, k * 32, 0)).Paint(skin, 0.6f, 0.2f).Box(0, 0, 0, 0.66f, 0.62f, 0.5f, 0.1f).Paint(Steel, 0.8f, 0.6f).Box(0, 0.4f, 0, 0.06f, 0.24f, 0.06f, 0.01f).Box(k * 0.36f, 0, 0, 0.1f, 0.24f, 0.24f, 0.03f);
                    s.Paint(Dark, 0.5f).Box(0, 0.06f, -0.25f, 0.5f, 0.24f, 0.04f, 0.02f).Box(0, -0.18f, -0.25f, 0.34f, 0.07f, 0.04f, 0.01f).Glow(White, 0.8f).Mirror(e => s.Ball(e * 0.12f, 0.06f, -0.28f, 0.065f, 10, 7)).Glow(skin, 0.8f).Ball(0, 0.56f, 0, 0.09f, 10, 7).Pop();
                }
                Bolt(s, 0, 0.5f, 0.5f, White);
            });
            Color none = new Color(0, 0, 0, 0);
            Add("ui/flag_ru", none).Draw(s => s.Paint(White, 0.2f).Box(0, 0.27f, 0, 1.2f, 0.27f, 0.06f, 0).Paint(Hex(0x1F4FC8), 0.2f).Box(0, 0, 0, 1.2f, 0.27f, 0.06f, 0).Paint(Hex(0xE02B2B), 0.2f).Box(0, -0.27f, 0, 1.2f, 0.27f, 0.06f, 0));
            Add("ui/flag_en", none).Draw(s =>
            {
                void Diagonals(float z, float a, float b) => s.Push(V(0, 0, z), Vector3.zero)
                    .Extrude(0.02f, 0, -0.6f, 0.4f, -0.6f, 0.4f - b, 0.6f - a, -0.4f, 0.6f, -0.4f, 0.6f, -0.4f + b, -0.6f + a, 0.4f)
                    .Extrude(0.02f, 0, 0.6f, 0.4f, 0.6f - a, 0.4f, -0.6f, -0.4f + b, -0.6f, -0.4f, -0.6f + a, -0.4f, 0.6f, 0.4f - b).Pop();
                s.Paint(Hex(0x1F3C9C), 0.2f).Box(0, 0, 0, 1.2f, 0.8f, 0.04f, 0).Paint(White, 0.2f);
                Diagonals(-0.03f, 0.144f, 0.096f);
                s.Paint(Hex(0xD8203A), 0.2f);
                Diagonals(-0.05f, 0.054f, 0.036f);
                s.Paint(White, 0.2f).Box(0, 0, -0.07f, 0.28f, 0.8f, 0.02f, 0).Box(0, 0, -0.07f, 1.2f, 0.28f, 0.02f, 0).Paint(Hex(0xD8203A), 0.2f).Box(0, 0, -0.09f, 0.16f, 0.8f, 0.02f, 0).Box(0, 0, -0.09f, 1.2f, 0.16f, 0.02f, 0);
            });
            // Orders of the horde.
            Add("order/Hunt", RedGlow).Draw(s => { s.Push(Vector3.zero, V(-90, 0, 0)).Glow(Hex(0xFF4A3A), 0.7f).Torus(Vector3.zero, 0.46f, 0.055f, 28, 6).Torus(Vector3.zero, 0.2f, 0.04f, 20, 6).Pop(); for (int i = 0; i < 4; i++) s.Push(Vector3.zero, V(0, 0, i * 90)).Box(0, 0.5f, 0, 0.07f, 0.34f, 0.1f, 0.02f).Pop(); });
            Add("order/Siege", Warm).Draw(Bricks);

            // People.
            Add("hero", HeroGlow).Pose("hero", 204, V(0, 8, 0)).Frame(0.02f, 1.36f, 0.86f);
            void Portrait(string type, string id, float x, float y, float size, float yaw = 200)
            {
                Add("zombie/" + id, type == "Boss" ? RedGlow : HordeGlow).Pose("zombie/" + type, yaw, V(0, 8, 0)).Frame(x, y, size);
            }
            Portrait("Walking", "walking", 0, 1.1f, 0.74f);
            Portrait("Runner", "runner", 0, 0.99f, 0.7f, 206);
            Portrait("Tank", "tank", 0.03f, 1.34f, 1.14f, 206);
            Portrait("Special", "special", 0, 1.18f, 0.78f);
            Portrait("Boss", "boss", -0.06f, 1.84f, 1.3f);
            void Mutant(string type, string id, float yaw, float x, float y, float size, Vector3 arms, float pitch = -8)
            {
                Add("mutation/" + id, HordeGlow).Pose("zombie/" + type, yaw, arms, "mutation/" + id, pitch).Frame(x, y, size);
            }
            Mutant("Walking", "riot_walker", 214, -0.1f, 0.88f, 1.2f, V(40, 10, 40));
            Mutant("Walking", "helmet_walker", 208, 0, 1.18f, 0.72f, V(0, 8, 0));
            Mutant("Walking", "toxic_walker", 122, -0.1f, 1.0f, 1.08f, V(0, 8, 0));
            Mutant("Runner", "rollerblade_runner", 146, 0, 0.62f, 1.55f, V(0, 26, 20));
            Mutant("Runner", "claws_runner", 200, 0.02f, 0.98f, 1.38f, V(34, 48, 62));
            Mutant("Tank", "sign_tank", 212, -0.2f, 1.05f, 1.75f, V(20, 10, 40));
            Mutant("Tank", "spiked_tank", 206, 0, 1.15f, 1.5f, V(0, 14, 0));
            Mutant("Special", "siren_special", 206, 0, 1.22f, 0.86f, V(0, 8, 0));
            Mutant("Special", "box_special", 206, 0, 0.84f, 1.36f, V(88, 4, 16));
            Mutant("Special", "battery_special", 128, -0.16f, 1.06f, 1.16f, V(0, 8, 0));

            // Things straight from the library.
            void Lay(string group, IEnumerable<string> ids, Color aura, float pitch, float yaw, float roll)
            {
                foreach (string id in ids)
                {
                    Vector3 t = turns.TryGetValue(id, out Vector3 own) ? own : V(pitch, yaw, roll);
                    Add($"{group}/{id}", aura).Show($"{group}/{id}", t.x, t.y, t.z).Roll(group == "weapon" ? -17 : 0);
                }
            }
            Lay("weapon", Weapons.Keys, HeroGlow, -58, 62, 0);
            Lay("gear", Gear.Keys, HeroGlow, -14, 26, 0);
            Lay("item", Items.Keys, Warm, -22, 28, 0);
            Lay("trophy", Trophies.Keys, Violet, -18, 26, 0);
            foreach (string t in new[] { "Nailgun", "Tesla", "Spikes", "Freezer" })
                for (int l = 1; l <= 3; l++) Add($"tower/{t}/{l}", HeroGlow).Show($"tower/{t}/{l}", 22, 214);
            return list;
        }

        /// <summary>Angles for things that look poor from the common side.</summary>
        static readonly Dictionary<string, Vector3> turns = new Dictionary<string, Vector3>
        {
            ["moto_jacket"] = V(-10, 16, 0), ["leather_jacket"] = V(-10, 16, 0), ["hero_skates"] = V(-14, 120, 0), ["new_skates"] = V(-14, 120, 0), ["roller_skates"] = V(-14, 120, 0),
            ["courier_pack"] = V(-16, 30, 0), ["lid_shield"] = V(-10, 20, 0), ["iron_lid"] = V(-10, 20, 0), ["riot_shield"] = V(0, 20, 4), ["road_sign"] = V(0, 12, 6), ["hard_hat"] = V(-22, 24, 0),
            ["vinyl"] = V(0, 16, 6)
        };
    }
}
