using System;
using System.Collections.Generic;
using UnityEngine;
using static TD.Editor.StoreStyle;

namespace TD.Editor
{
    /// <summary>
    /// Weapons, craft items, trophies and clothes. A weapon has its grip at zero and looks along +z, other things stand on y = 0.
    /// A crafted thing is built from the same pieces as its ingredients, so the recipe can be read from the look.
    /// </summary>
    public static class ItemArt
    {
        public static readonly Color Steel = Hex(0xC4CDD8), Iron = Hex(0x5B6270), Dark = Hex(0x2B2E37), Rubber = Hex(0x202127), Wood = Hex(0xA86B38), Pale = Hex(0xD0A265),
            Red = Hex(0xD5352B), Orange = Hex(0xF27A1D), Yellow = Hex(0xF7C52F), Teal = Hex(0x27A79C), Blue = Hex(0x2F6FD6), Tape = Hex(0xCDB98F), Brass = Hex(0xD0A040),
            Leather = Hex(0x54301F), White = Hex(0xF3EFE4), Cyan = Hex(0x62E8FF), Acid = Hex(0xA4EC3C), Fire = Hex(0xFFB347);

        public static readonly Dictionary<string, Action<Sculpt>> Weapons = new Dictionary<string, Action<Sculpt>>
        {
            ["katana"] = s => Katana(s, false),
            ["knife_glove"] = KnifeGlove,
            ["spiked_bat"] = s => Bat(s, true),
            ["hv_katana"] = s => Katana(s, true),
            ["chainsaw"] = Chainsaw,
            ["guitar_axe"] = GuitarAxe,
            ["bow"] = Bow,
            ["crossbow"] = s => Crossbow(s, 0),
            ["boomerang_axe"] = BoomerangAxe,
            ["vinyl_launcher"] = VinylLauncher,
            ["tesla_gun"] = TeslaGun,
            ["tnt_crossbow"] = s => Crossbow(s, 1),
            ["armature_crossbow"] = s => Crossbow(s, 2)
        };

        public static readonly Dictionary<string, Action<Sculpt>> Items = new Dictionary<string, Action<Sculpt>>
        {
            ["bat"] = s => Bat(s, false),
            ["guitar"] = Guitar,
            ["fire_axe"] = FireAxe,
            ["stun_gun"] = StunGun,
            ["steel_spring"] = s => Spring(s, V(0, 0.12f, 0), 0.9f),
            ["boxing_gloves"] = s => s.Mirror(k => { s.Push(V(k * 0.19f, 0.2f, 0), V(-60, k * 16, 0)); Glove(s, k); s.Pop(); }),
            ["car_battery"] = s => CarBattery(s, V(0, 0, 0), 1),
            ["chainsaw_motor"] = s => { s.Push(V(0, 0.2f, 0), V(0, 0, 0), 1.4f); Motor(s); s.Pop(); },
            ["boomerang"] = s => { s.Push(V(0, 0.05f, 0)); Boomerang(s); s.Pop(); },
            ["dynamite"] = s => Dynamite(s, V(0, 0, 0), 1),
            ["vinyl"] = Vinyl,
            ["leather_jacket"] = s => Jacket(s, false),
            ["new_skates"] = s => s.Mirror(k => Skate(s, V(k * 0.13f, 0, 0), true)),
            ["delivery_bag"] = s => CourierBag(s, V(0, 0, 0)),
            ["iron_lid"] = s => { s.Push(V(0, 0.32f, 0), V(-90, 0, 0)); Lid(s, false); s.Pop(); }
        };

        public static readonly Dictionary<string, Action<Sculpt>> Trophies = new Dictionary<string, Action<Sculpt>>
        {
            ["riot_shield"] = s => RiotShield(s, V(0, 0.6f, 0)),
            ["roller_skates"] = s => s.Mirror(k => Skate(s, V(k * 0.13f, 0, 0), false)),
            ["road_sign"] = s => { s.Paint(Steel, 0.6f, 0.6f).Can(0, 0, 0.02f, 0.025f, 0.7f, 6); RoadSign(s, V(0, 0.75f, 0), 0.36f); },
            ["alarm_siren"] = s => Siren(s, V(0, 0, 0), 1.5f),
            ["cardboard_box"] = s => CardBox(s, V(0, 0, 0), 0.62f, true),
            ["hard_hat"] = s => HardHat(s, V(0, 0.03f, 0), 0.3f),
            ["toxic_barrel"] = s => ToxicCan(s, V(0, 0, 0), 1),
            ["barbed_wire"] = s => BarbedWire(s, V(0, 0.2f, 0), 0.3f, 4, 0.1f),
            ["garden_claws"] = s => s.Mirror(k => { s.Push(V(k * 0.18f, 0.25f, 0), V(-70, 0, k * -14)); Claw(s); s.Pop(); }),
            ["forklift_battery"] = s => ForkliftBattery(s, V(0, 0, 0), 1)
        };

        public static readonly Dictionary<string, Action<Sculpt>> Gear = new Dictionary<string, Action<Sculpt>>
        {
            ["moto_jacket"] = s => Jacket(s, true),
            ["hero_skates"] = s => s.Mirror(k => Skate(s, V(k * 0.13f, 0, 0), true)),
            ["courier_pack"] = s => CourierBag(s, V(0, 0, 0)),
            ["lid_shield"] = s => { s.Push(V(0, 0.36f, 0), V(-90, 0, 0)); Lid(s, true); s.Pop(); }
        };

        public static readonly Dictionary<string, Action<Sculpt>> Shots = new Dictionary<string, Action<Sculpt>>
        {
            ["bow"] = s => Arrow(s, 0.75f, 0.014f, Pale, White, 1),
            ["crossbow"] = s => Arrow(s, 0.55f, 0.02f, Iron, Red, 1.3f),
            ["boomerang_axe"] = BoomerangAxe,
            ["vinyl_launcher"] = s => Record(s, V(0, 0, 0), 0.26f, Orange),
            ["tnt_crossbow"] = s => { Arrow(s, 0.5f, 0.02f, Iron, Red, 1); s.Push(V(0, 0, 0.1f), V(90, 0, 0)); Dynamite(s, V(0, -0.12f, 0), 0.7f); s.Pop(); },
            ["armature_crossbow"] = Rebar,
            ["cart"] = s => { RetroStyle.Cart(s, V(0, -0.45f, 0), 0, 1); s.Glow(Fire, 0.7f); for (int i = 0; i < 3; i++) s.Tube(V(-0.16f + i * 0.16f, 0, -0.45f), V(-0.16f + i * 0.16f, 0.02f, -0.95f - i % 2 * 0.2f), 0.07f, 0, 7); },
            ["debris"] = s => { s.Paint(Wood, 0.2f).Push(V(0, 0, 0), V(8, 20, 4)).Box(0, 0, 0, 0.7f, 0.07f, 0.4f, 0.02f).Pop(); s.Paint(Iron, 0.5f, 0.5f).Push(V(0.12f, 0.1f, 0.05f), V(20, -30, 30)).Box(0, 0, 0, 0.08f, 0.6f, 0.08f, 0.01f).Pop(); s.Paint(Pale, 0.2f).Push(V(-0.14f, -0.05f, -0.05f), V(-10, 40, 18)).Box(0, 0, 0, 0.5f, 0.05f, 0.25f, 0.01f).Pop(); },
            ["spark"] = s => { s.Glow(Cyan, 1.2f).Ball(0, 0, 0, 0.14f, 8, 6); s.Glow(White, 1); for (int i = 0; i < 6; i++) { Vector3 d = Quaternion.Euler(i * 61, i * 97, 0) * Vector3.forward; Vector3 q = Quaternion.Euler(i * 40, 30, 0) * Vector3.up * 0.07f; s.Tube(d * 0.1f, d * 0.2f + q, 0.018f, 0.014f, 4).Tube(d * 0.2f + q, d * 0.34f, 0.014f, 0, 4); } }
        };

        // ---- Frames: x of a flat drawing goes along the weapon

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        /// <summary>Drawing lies flat: x along the weapon, y to the right, front face up.</summary>
        static Sculpt Lying(Sculpt s, float up = 0)
        {
            var m = Matrix4x4.identity;
            m.SetColumn(0, new Vector4(0, 0, 1, 0));
            m.SetColumn(1, new Vector4(1, 0, 0, 0));
            m.SetColumn(2, new Vector4(0, 1, 0, 0));
            m.SetColumn(3, new Vector4(0, up, 0, 1));
            return s.Push(m);
        }

        /// <summary>Drawing stands: x along the weapon, y up.</summary>
        static Sculpt Upright(Sculpt s, float x = 0) => s.Push(V(x, 0, 0), V(0, -90, 0));

        /// <summary>The y axis of lathes goes along the weapon.</summary>
        static Sculpt Along(Sculpt s, Vector3 at = default) => s.Push(at, V(90, 0, 0));

        static void Grip(Sculpt s, float from, float to, float r, Color c, Color wrap, int turns)
        {
            Along(s).Paint(c, 0.25f).Lathe(Vector3.zero, 8, 0, from, r * 1.15f, from, r, from + 0.02f, r, to);
            s.Paint(wrap, 0.3f);
            for (int i = 0; i < turns; i++) s.Torus(V(0, Mathf.Lerp(from + 0.03f, to - 0.02f, (i + 0.5f) / turns), 0), r, r * 0.22f, 8, 4);
            s.Pop();
        }

        // ---- Blades and clubs

        static void Katana(Sculpt s, bool wired)
        {
            Grip(s, -0.2f, 0.12f, 0.034f, Rubber, wired ? Yellow : Red, 5);
            Along(s).Paint(Brass, 0.8f, 0.8f).Can(0, 0.12f, 0, 0.09f, 0.022f, 10).Can(0, 0.14f, 0, 0.045f, 0.03f, 8).Pop();
            // The back and the edge are two strips along one curve.
            const int n = 7;
            const float length = 1.02f, w = 0.075f;
            Vector2 C(int i) { float k = i / (float)n; return new Vector2(0.17f + k * length, k * k * 0.09f); }
            var back = new List<Vector2>();
            var edge = new List<Vector2>();
            for (int i = 0; i <= n; i++) { back.Add(C(i) + Vector2.up * (i == n ? 0.04f : w * 0.5f)); edge.Add(C(i) + Vector2.up * (i == n ? 0.03f : -w * 0.12f)); }
            for (int i = n; i >= 0; i--) back.Add(C(i) + Vector2.up * (i == n ? 0.03f : -w * 0.12f));
            for (int i = n; i >= 0; i--) edge.Add(C(i) + (i == n ? new Vector2(0.05f, 0.03f) : new Vector2(0, -w * 0.5f)));
            Upright(s).Paint(wired ? Iron : Steel, 0.75f, 0.6f).Extrude(0.03f, 0.006f, back);
            if (wired) s.Glow(Cyan, 1.1f); else s.Paint(White, 0.95f, 0.3f);
            s.Extrude(0.014f, 0, edge).Pop();
            if (!wired) return;
            CarBattery(s, V(0, -0.14f, -0.22f), 0.42f);
            s.Paint(Red, 0.4f).Cable(0.012f, 4, V(0.05f, -0.02f, -0.18f), V(0.09f, 0.02f, 0), V(0.05f, 0.04f, 0.2f));
            s.Paint(Brass, 0.8f, 0.8f);
            for (int i = 0; i < 9; i++) { Along(s, V(0, 0.01f + i * i * 0.0006f, 0.26f + i * 0.07f)).Torus(Vector3.zero, 0.05f, 0.009f, 8, 4).Pop(); }
        }

        static void Bat(Sculpt s, bool spiked)
        {
            Along(s).Paint(Pale, 0.45f).Lathe(Vector3.zero, 12, 0, -0.24f, 0.05f, -0.24f, 0.052f, -0.2f, 0.03f, -0.17f, 0.031f, 0.12f, 0.055f, 0.42f, 0.085f, 0.7f, 0.084f, 0.84f, 0.05f, 0.9f, 0, 0.91f);
            s.Paint(Rubber).Lathe(Vector3.zero, 10, 0.034f, -0.17f, 0.036f, 0.1f);
            s.Paint(Red, 0.4f).Lathe(Vector3.zero, 12, 0.0615f, 0.44f, 0.0665f, 0.48f);
            if (spiked)
            {
                s.Paint(Iron, 0.5f, 0.5f).Lathe(Vector3.zero, 12, 0.079f, 0.58f, 0.089f, 0.6f, 0.092f, 0.68f, 0.088f, 0.7f);
                s.Paint(Steel, 0.8f, 0.8f);
                for (int i = 0; i < 20; i++)
                {
                    float a = i * 2.4f, y = 0.54f + i * 0.0165f;
                    Vector3 d = V(Mathf.Cos(a), 0, Mathf.Sin(a)), p = d * 0.06f + Vector3.up * y;
                    s.Tube(p, p + d * 0.115f, 0.014f, 0.002f, 5);
                }
            }
            s.Pop();
        }

        static void Knife(Sculpt s, float length)
        {
            Lying(s).Paint(Steel, 0.85f, 0.7f).Extrude(0.012f, 0, 0, -0.022f, length * 0.75f, -0.022f, length, 0.018f, 0, 0.022f).Pop();
            s.Paint(Rubber).Box(0, 0, -0.03f, 0.034f, 0.03f, 0.08f, 0.006f);
        }

        /// <summary>A boxing glove around the fist, knuckles along +z.</summary>
        static void Glove(Sculpt s, float side)
        {
            s.Paint(Red, 0.6f).Loft(12, 0.25f, new Sculpt.Ring(0, -0.02f, -0.12f, 0.085f, 0.08f), new Sculpt.Ring(0, -0.01f, -0.04f, 0.1f, 0.095f), new Sculpt.Ring(0, 0, 0.08f, 0.145f, 0.125f), new Sculpt.Ring(0, 0.01f, 0.17f, 0.135f, 0.115f), new Sculpt.Ring(0, 0.01f, 0.24f, 0.07f, 0.06f));
            s.Ball(V(-side * 0.13f, 0.03f, 0.03f), V(0.05f, 0.055f, 0.09f), 8, 6);
            s.Paint(White, 0.3f).Loft(12, 0.1f, new Sculpt.Ring(0, -0.02f, -0.2f, 0.09f, 0.085f), new Sculpt.Ring(0, -0.02f, -0.11f, 0.098f, 0.092f));
            s.Paint(Dark).Loft(12, 0.1f, new Sculpt.Ring(0, -0.02f, -0.17f, 0.096f, 0.091f), new Sculpt.Ring(0, -0.02f, -0.145f, 0.099f, 0.094f));
        }

        static void KnifeGlove(Sculpt s)
        {
            Glove(s, 1);
            s.Paint(Iron, 0.5f, 0.6f).Box(0, 0.02f, 0.2f, 0.27f, 0.09f, 0.05f, 0.012f);
            for (int i = 0; i < 4; i++) { s.Push(V(-0.105f + i * 0.07f, 0.03f, 0.27f), V(-4, -9 + i * 6, 0)); Knife(s, 0.36f); s.Pop(); }
            s.Paint(Tape).Push(V(0, 0, 0.06f), V(90, 0, 0)).Torus(Vector3.zero, 0.135f, 0.02f, 12, 4).Pop();
        }

        static void AxeHead(Sculpt s, float z, float size)
        {
            // The blade looks to the left, the way of a swing.
            Lying(s).Paint(Red, 0.45f).Extrude(0.05f * size, 0.008f, z - 0.05f * size, 0.05f * size, z - 0.05f * size, -0.1f * size, z - 0.13f * size, -0.23f * size, z + 0.15f * size, -0.25f * size, z + 0.06f * size, -0.1f * size, z + 0.05f * size, 0.05f * size);
            s.Paint(Steel, 0.9f, 0.7f).Extrude(0.024f * size, 0, z - 0.13f * size, -0.22f * size, z - 0.16f * size, -0.29f * size, z, -0.325f * size, z + 0.2f * size, -0.31f * size, z + 0.15f * size, -0.24f * size);
            s.Paint(Iron, 0.6f, 0.6f).Extrude(0.034f * size, 0, z - 0.03f * size, 0.04f * size, z + 0.03f * size, 0.04f * size, z + 0.005f * size, 0.2f * size).Pop();
        }

        static void FireAxe(Sculpt s)
        {
            Along(s).Paint(Pale, 0.35f).Lathe(Vector3.zero, 8, 0, -0.26f, 0.04f, -0.26f, 0.032f, -0.2f, 0.028f, 0.3f, 0.032f, 0.74f, 0, 0.75f);
            s.Paint(Rubber).Lathe(Vector3.zero, 8, 0.036f, -0.2f, 0.034f, 0.08f).Pop();
            AxeHead(s, 0.62f, 1.15f);
        }

        static readonly float[] GuitarShape = { 0.46f, 0.05f, 0.39f, 0.15f, 0.44f, 0.22f, 0.54f, 0.19f, 0.64f, 0.135f, 0.74f, 0.17f, 0.84f, 0.22f, 0.95f, 0.18f, 1.0f, 0.02f, 0.96f, -0.17f, 0.85f, -0.23f, 0.75f, -0.18f, 0.65f, -0.14f, 0.55f, -0.18f, 0.47f, -0.19f, 0.44f, -0.13f, 0.47f, -0.05f };

        static void Guitar(Sculpt s)
        {
            Lying(s).Paint(Orange, 0.8f).Extrude(0.08f, 0.018f, GuitarShape);
            s.Paint(White, 0.6f).Push(V(0, 0, 0.041f)).Extrude(0.008f, 0, 0.55f, 0.05f, 0.5f, 0.14f, 0.62f, 0.09f, 0.8f, 0.13f, 0.86f, 0.05f, 0.8f, -0.1f, 0.6f, -0.08f).Pop();
            s.Paint(Dark, 0.4f).Box(0.62f, 0, 0.055f, 0.035f, 0.1f, 0.02f, 0.004f).Box(0.7f, 0, 0.055f, 0.035f, 0.1f, 0.02f, 0.004f);
            s.Paint(Steel, 0.9f, 0.8f).Box(0.83f, 0, 0.055f, 0.045f, 0.12f, 0.025f, 0.004f);
            s.Paint(Wood, 0.4f).Box(0.14f, 0, 0.03f, 0.74f, 0.06f, 0.045f, 0.008f);
            s.Paint(Leather, 0.3f).Box(0.16f, 0, 0.056f, 0.7f, 0.055f, 0.012f, 0);
            s.Paint(Steel, 0.8f, 0.8f);
            for (int i = 0; i < 8; i++) s.Box(-0.14f + i * 0.08f, 0, 0.064f, 0.008f, 0.055f, 0.006f, 0);
            s.Paint(Orange, 0.8f).Extrude(0.045f, 0.008f, -0.22f, -0.035f, -0.24f, -0.06f, -0.38f, -0.045f, -0.42f, 0.02f, -0.36f, 0.05f, -0.22f, 0.035f);
            s.Paint(Steel, 0.8f, 0.8f);
            for (int i = 0; i < 3; i++) s.Mirror(k => s.Box(-0.27f - i * 0.045f, k * 0.062f, 0, 0.022f, 0.03f, 0.022f, 0));
            s.Paint(White, 0.8f);
            for (int i = -1; i <= 1; i++) s.Box(0.3f, i * 0.016f, 0.071f, 1.08f, 0.004f, 0.004f, 0);
            s.Pop();
        }

        static void GuitarAxe(Sculpt s)
        {
            Guitar(s);
            s.Push(V(-0.06f, 0, 0.12f));
            AxeHead(s, 0.72f, 1.25f);
            s.Pop();
            s.Paint(Steel, 0.8f, 0.7f);
            for (int i = 0; i < 4; i++) { Vector3 p = V(0.2f, 0, 0.55f + i * 0.13f); s.Tube(p, p + V(0.12f, 0, 0.02f), 0.02f, 0.002f, 5); }
            s.Paint(Tape).Push(V(0, 0, 0.1f), V(90, 0, 0)).Lathe(Vector3.zero, 8, 0.05f, -0.1f, 0.052f, 0.06f).Pop();
        }

        /// <summary>Engine with the crankshaft along z.</summary>
        static void Motor(Sculpt s)
        {
            s.Paint(Orange, 0.6f).Box(0, 0.02f, 0, 0.2f, 0.17f, 0.28f, 0.035f);
            s.Paint(Dark, 0.3f).Box(0, 0.115f, -0.02f, 0.15f, 0.05f, 0.18f, 0.015f);
            for (int i = 0; i < 5; i++) s.Box(0.105f, 0.02f, -0.09f + i * 0.04f, 0.03f, 0.13f, 0.016f, 0);
            s.Paint(Iron, 0.5f, 0.6f).Tube(V(-0.09f, 0.03f, -0.05f), V(-0.14f, 0.03f, -0.05f), 0.07f, -1, 12).Paint(White).Tube(V(-0.13f, 0.03f, -0.05f), V(-0.15f, 0.03f, -0.05f), 0.03f, -1, 8);
            s.Paint(Steel, 0.7f, 0.8f).Tube(V(0.08f, 0.08f, 0.09f), V(0.17f, 0.11f, 0.05f), 0.026f, 0.034f, 8);
            s.Paint(Red, 0.5f).Can(-0.05f, 0.13f, 0.06f, 0.024f, 0.03f, 8);
        }

        static void Chainsaw(Sculpt s)
        {
            s.Push(V(0, 0, 0.2f), V(0, 0, 0), 1.15f);
            Motor(s);
            s.Pop();
            s.Paint(Rubber).Cable(0.026f, 3, V(0, 0.08f, 0.06f), V(0, 0.09f, -0.08f), V(0, 0.02f, -0.16f), V(0, -0.06f, -0.06f), V(0, -0.05f, 0.08f));
            s.Cable(0.02f, 3, V(-0.12f, 0, 0.28f), V(-0.14f, 0.16f, 0.27f), V(0, 0.21f, 0.27f), V(0.14f, 0.16f, 0.27f), V(0.12f, 0, 0.28f));
            Lying(s, 0.01f).Paint(Steel, 0.8f, 0.6f).Extrude(0.022f, 0, 0.34f, -0.05f, 1.0f, -0.055f, 1.07f, -0.03f, 1.08f, 0.02f, 1.0f, 0.055f, 0.34f, 0.05f);
            s.Paint(Dark, 0.5f, 0.4f);
            for (int i = 0; i < 12; i++) s.Mirror(k => s.Extrude(0.036f, 0, 0.38f + i * 0.054f, k * 0.05f, 0.415f + i * 0.054f, k * 0.05f, 0.4f + i * 0.054f, k * 0.085f));
            s.Extrude(0.036f, 0, 1.05f, -0.04f, 1.12f, -0.01f, 1.12f, 0.02f, 1.05f, 0.04f).Pop();
        }

        // ---- Shooters

        static void Arrow(Sculpt s, float length, float r, Color shaft, Color feather, float tip)
        {
            s.Paint(shaft, 0.4f).Tube(V(0, 0, -length * 0.5f), V(0, 0, length * 0.5f), r, -1, 6);
            s.Paint(Steel, 0.9f, 0.6f).Tube(V(0, 0, length * 0.5f), V(0, 0, length * 0.5f + 0.12f * tip), 0.04f * tip, 0, 6);
            s.Paint(feather);
            for (int i = 0; i < 3; i++) s.Push(V(0, 0, -length * 0.42f), V(0, 0, i * 120)).Box(0, 0.022f, 0, 0.006f, 0.045f, 0.1f, 0).Pop();
        }

        static void Rebar(Sculpt s)
        {
            s.Paint(Hex(0x8A5A42), 0.4f, 0.5f).Tube(V(0, 0, -0.55f), V(0, 0, 0.55f), 0.03f, -1, 7).Tube(V(0, 0, 0.55f), V(0, 0, 0.72f), 0.03f, 0.002f, 7);
            s.Paint(Hex(0xA5705A), 0.4f, 0.5f);
            for (int i = 0; i < 9; i++) Along(s, V(0, 0, -0.48f + i * 0.12f)).Torus(Vector3.zero, 0.031f, 0.008f, 7, 4).Pop();
        }

        static void Bow(Sculpt s)
        {
            // It is held flat, so it can be read from above.
            var p = new Vector3[9];
            for (int i = 0; i < 9; i++) { float k = (i - 4) / 4f; p[i] = V(k * 0.55f, 0, 0.12f - k * k * 0.3f + Mathf.Pow(Mathf.Abs(k), 6) * 0.08f); }
            s.Paint(Wood, 0.45f).Cable(0.024f, 2, p);
            s.Paint(Red, 0.4f).Tube(V(-0.09f, 0, 0.12f), V(0.09f, 0, 0.12f), 0.035f, -1, 8);
            s.Paint(Teal).Tube(V(-0.3f, 0, 0.055f), V(-0.24f, 0, 0.075f), 0.032f, -1, 8).Tube(V(0.3f, 0, 0.055f), V(0.24f, 0, 0.075f), 0.032f, -1, 8);
            s.Paint(White, 0.5f).Mirror(k => s.Tube(V(k * 0.55f, 0, -0.1f), V(0, 0, -0.26f), 0.006f, -1, 4));
            s.Push(V(0, 0.03f, 0.08f));
            Arrow(s, 0.62f, 0.012f, Pale, Red, 1);
            s.Pop();
        }

        /// <summary>Pack of car springs: arcs one over another, along x.</summary>
        static void Spring(Sculpt s, Vector3 at, float width)
        {
            s.Push(at);
            for (int i = 0; i < 4; i++)
            {
                float half = width * 0.5f * (1 - i * 0.2f);
                s.Paint(i % 2 == 0 ? Iron : Hex(0x6E7686), 0.6f, 0.7f);
                for (int k = 0; k < 6; k++)
                {
                    float a = Mathf.Lerp(-half, half, k / 6f), b = Mathf.Lerp(-half, half, (k + 1) / 6f);
                    float Y(float x) => x * x * 0.6f / width - i * 0.03f;
                    s.Push(V((a + b) * 0.5f, (Y(a) + Y(b)) * 0.5f, 0), V(0, 0, Mathf.Atan2(Y(b) - Y(a), b - a) * Mathf.Rad2Deg)).Box(0, 0, 0, (b - a) * 1.06f, 0.024f, 0.09f, 0.004f).Pop();
                }
            }
            s.Paint(Red, 0.4f).Box(0, -0.045f, 0, 0.06f, 0.15f, 0.12f, 0.01f);
            s.Paint(Steel, 0.8f, 0.8f).Mirror(k => s.Tube(V(k * width * 0.5f, 0.15f * width, -0.06f), V(k * width * 0.5f, 0.15f * width, 0.06f), 0.034f, -1, 8));
            s.Pop();
        }

        /// <summary>0 light, 1 with dynamite, 2 huge with a rebar.</summary>
        static void Crossbow(Sculpt s, int kind)
        {
            float k = kind == 2 ? 1.3f : 1;
            s.Paint(kind == 2 ? Dark : Wood, 0.4f, kind == 2 ? 0.4f : 0).Box(0, 0, 0.16f, 0.07f * k, 0.07f, 0.72f * k, 0.014f);
            s.Paint(kind == 2 ? Iron : Leather, 0.3f).Push(V(0, -0.03f, -0.26f * k), V(8, 0, 0)).Box(0, 0, 0, 0.075f * k, 0.14f, 0.2f, 0.02f).Pop();
            s.Paint(Rubber).Push(V(0, -0.09f, 0), V(-18, 0, 0)).Box(0, 0, 0, 0.05f, 0.14f, 0.06f, 0.012f).Pop();
            // Limbs made of a car spring look forward.
            s.Push(V(0, 0.01f, 0.44f * k), V(-90, 0, 0));
            Spring(s, Vector3.zero, 0.82f * k);
            s.Pop();
            s.Paint(White, 0.5f).Mirror(q => s.Tube(V(q * 0.4f * k, 0.03f, 0.33f * k), V(0, 0.045f, 0.02f), 0.008f, -1, 4));
            s.Paint(Steel, 0.8f, 0.8f).Box(0, 0.05f, 0.01f, 0.05f, 0.03f, 0.05f, 0.006f);
            if (kind == 0)
            {
                s.Push(V(0, 0.055f, 0.3f));
                Arrow(s, 0.5f, 0.016f, Iron, Red, 1.1f);
                s.Pop();
                s.Paint(Dark, 0.4f).Tube(V(0, 0.12f, -0.12f), V(0, 0.12f, 0.1f), 0.03f, -1, 8).Glow(Red, 0.8f).Tube(V(0, 0.12f, 0.1f), V(0, 0.12f, 0.105f), 0.022f, -1, 8);
            }
            else if (kind == 1)
            {
                s.Push(V(0, 0.06f, 0.42f), V(90, 0, 0));
                Dynamite(s, V(0, -0.14f, 0), 0.72f);
                s.Pop();
                s.Paint(Yellow, 0.4f).Box(0, 0.01f, -0.06f, 0.09f, 0.085f, 0.05f, 0.01f).Box(0, 0.01f, 0.1f, 0.09f, 0.085f, 0.05f, 0.01f);
            }
            else
            {
                s.Push(V(0, 0.07f, 0.34f));
                Rebar(s);
                s.Pop();
                s.Push(V(0, -0.05f, 0.62f), V(-90, 0, 0));
                Spring(s, Vector3.zero, 0.8f);
                s.Pop();
                CarBattery(s, V(0, 0.04f, -0.3f), 0.5f);
                s.Paint(Yellow, 0.4f).Tube(V(-0.13f, 0.02f, 0.02f), V(0.13f, 0.02f, 0.02f), 0.05f, -1, 10).Paint(Steel, 0.8f, 0.8f).Tube(V(0.13f, 0.02f, 0.02f), V(0.2f, 0.02f, 0.02f), 0.016f, -1, 6).Tube(V(0.2f, 0.02f, 0.02f), V(0.2f, 0.12f, -0.04f), 0.014f, -1, 6);
                s.Glow(Orange, 0.9f).Box(0.068f, 0.02f, 0.2f, 0.01f, 0.025f, 0.24f, 0);
            }
        }

        static void Boomerang(Sculpt s)
        {
            Lying(s).Paint(Wood, 0.55f).Extrude(0.035f, 0.01f, 0.1f, 0, 0.02f, 0.14f, -0.13f, 0.36f, -0.2f, 0.42f, -0.24f, 0.36f, -0.16f, 0.2f, -0.05f, 0.0f, -0.16f, -0.2f, -0.24f, -0.36f, -0.2f, -0.42f, -0.13f, -0.36f, 0.02f, -0.14f);
            s.Paint(Yellow, 0.4f).Mirror(k => s.Extrude(0.04f, 0, -0.14f, k * 0.255f, -0.055f, k * 0.255f, -0.08f, k * 0.29f, -0.17f, k * 0.29f));
            s.Paint(Teal, 0.4f).Mirror(k => s.Extrude(0.04f, 0, -0.175f, k * 0.31f, -0.095f, k * 0.31f, -0.11f, k * 0.335f, -0.195f, k * 0.335f));
            s.Paint(Red, 0.4f).Extrude(0.04f, 0, 0.085f, 0, 0.05f, 0.05f, -0.02f, 0.05f, -0.045f, 0, -0.02f, -0.05f, 0.05f, -0.05f).Pop();
        }

        static void BoomerangAxe(Sculpt s)
        {
            Boomerang(s);
            Lying(s).Paint(Steel, 0.9f, 0.6f).Mirror(k => s.Extrude(0.022f, 0, -0.05f, k * 0.3f, 0.08f, k * 0.32f, 0.12f, k * 0.46f, 0.02f, k * 0.56f, -0.12f, k * 0.54f, -0.17f, k * 0.4f));
            s.Paint(Red, 0.4f).Mirror(k => s.Extrude(0.045f, 0.005f, -0.08f, k * 0.29f, 0.02f, k * 0.33f, 0.0f, k * 0.45f, -0.12f, k * 0.44f, -0.18f, k * 0.38f)).Pop();
        }

        static void Record(Sculpt s, Vector3 at, float r, Color label)
        {
            s.Paint(Rubber, 0.85f).Can(at.x, at.y - 0.008f, at.z, r, 0.016f, 22);
            s.Paint(Hex(0x3A3B45), 0.6f).Torus(at + Vector3.up * 0.008f, r * 0.8f, 0.003f, 22, 3).Torus(at + Vector3.up * 0.008f, r * 0.6f, 0.003f, 22, 3);
            s.Paint(label, 0.4f).Can(at.x, at.y - 0.01f, at.z, r * 0.36f, 0.021f, 14).Paint(White).Can(at.x, at.y - 0.01f, at.z, r * 0.07f, 0.025f, 6);
        }

        static void Vinyl(Sculpt s)
        {
            s.Push(V(0, 0.34f, 0.02f), V(-82, 0, 8));
            s.Paint(Teal, 0.4f).Box(-0.08f, 0, 0, 0.6f, 0.025f, 0.6f, 0.004f);
            s.Paint(Yellow, 0.4f).Can(-0.08f, 0.013f, 0, 0.2f, 0.004f, 20).Paint(Red).Can(-0.08f, 0.017f, 0, 0.13f, 0.004f, 20).Paint(White).Can(-0.08f, 0.02f, 0, 0.05f, 0.004f, 14);
            Record(s, V(0.17f, -0.006f, 0), 0.28f, Orange);
            s.Pop();
        }

        static void VinylLauncher(Sculpt s)
        {
            s.Paint(Hex(0x7A3F22), 0.5f).Box(0, 0, 0.2f, 0.34f, 0.09f, 0.52f, 0.02f);
            s.Paint(Tape, 0.4f).Box(0, 0.045f, 0.2f, 0.3f, 0.012f, 0.48f, 0);
            for (int i = 0; i < 4; i++) Record(s, V(0, 0.07f + i * 0.022f, 0.24f), 0.21f, i == 3 ? Orange : Teal);
            s.Paint(Steel, 0.85f, 0.8f).Can(0, 0.05f, 0.24f, 0.012f, 0.13f, 6).Tube(V(0.14f, 0.16f, 0.03f), V(0.06f, 0.165f, 0.2f), 0.012f, -1, 6).Can(0.14f, 0.05f, 0.03f, 0.022f, 0.12f, 8);
            s.Paint(Dark, 0.4f).Box(0, 0.02f, 0.5f, 0.4f, 0.09f, 0.1f, 0.015f).Glow(Orange, 0.9f).Box(0, 0.03f, 0.552f, 0.32f, 0.026f, 0.01f, 0);
            s.Paint(Rubber).Push(V(0, -0.1f, 0.0f), V(-14, 0, 0)).Box(0, 0, 0, 0.055f, 0.16f, 0.07f, 0.014f).Pop().Box(0, -0.02f, -0.16f, 0.07f, 0.1f, 0.24f, 0.02f);
            s.Paint(Brass, 0.8f, 0.8f).Push(V(-0.17f, 0.03f, 0.1f), V(0, 0, 90)).Lathe(Vector3.zero, 10, 0.025f, 0, 0.03f, 0.08f, 0.09f, 0.16f).Pop();
        }

        static void Coil(Sculpt s, Vector3 a, Vector3 b, float r, int turns, Color c)
        {
            s.Paint(c, 0.75f, 0.8f).Push(Matrix4x4.TRS(a, Quaternion.FromToRotation(Vector3.up, b - a), Vector3.one));
            for (int i = 0; i < turns; i++) s.Torus(V(0, (i + 0.5f) / turns * Vector3.Distance(a, b), 0), r, r * 0.22f, 10, 4);
            s.Pop();
        }

        public static void CoilOn(Sculpt s, Vector3 a, Vector3 b, float r, int turns, Color c) => Coil(s, a, b, r, turns, c);

        static void TeslaGun(Sculpt s)
        {
            s.Paint(Yellow, 0.5f).Box(0, 0.02f, 0.12f, 0.13f, 0.13f, 0.34f, 0.03f);
            s.Paint(Dark, 0.4f).Box(0, 0.02f, 0.13f, 0.14f, 0.05f, 0.3f, 0.01f).Push(V(0, -0.1f, 0), V(-14, 0, 0)).Box(0, 0, 0, 0.06f, 0.16f, 0.075f, 0.014f).Pop();
            CarBattery(s, V(0, -0.02f, -0.16f), 0.6f);
            Along(s).Paint(Iron, 0.5f, 0.5f).Can(0, 0.28f, 0, 0.05f, 0.34f, 10).Pop();
            Coil(s, V(0, 0, 0.32f), V(0, 0, 0.6f), 0.075f, 6, Hex(0xE08A3C));
            s.Glow(Cyan, 1.2f).Ball(0, 0, 0.7f, 0.085f, 10, 7);
            s.Paint(Steel, 0.8f, 0.8f).Mirror(k => s.Cable(0.014f, 3, V(k * 0.05f, 0, 0.58f), V(k * 0.14f, 0, 0.66f), V(k * 0.12f, 0, 0.82f), V(k * 0.05f, 0, 0.86f)));
            s.Paint(Red, 0.4f).Cable(0.013f, 4, V(0.06f, 0.13f, -0.16f), V(0.13f, 0.17f, 0.05f), V(0.05f, 0.08f, 0.3f));
            s.Glow(Acid, 0.8f).Box(0, 0.087f, 0.16f, 0.07f, 0.008f, 0.05f, 0).Box(0, 0.087f, 0.08f, 0.07f, 0.008f, 0.05f, 0);
        }

        // ---- Ingredients

        static void StunGun(Sculpt s)
        {
            s.Push(V(0, 0.33f, 0), V(0, 0, -14), 1.5f);
            s.Paint(Dark, 0.4f).Box(0, -0.04f, 0, 0.12f, 0.3f, 0.07f, 0.02f).Paint(Yellow, 0.5f).Box(0, 0.08f, 0, 0.13f, 0.12f, 0.08f, 0.02f);
            s.Paint(Steel, 0.9f, 0.8f).Mirror(k => s.Tube(V(k * 0.04f, 0.13f, 0), V(k * 0.04f, 0.2f, 0), 0.012f, 0.007f, 6));
            s.Glow(Cyan, 1.2f, 0.5f).Tube(V(-0.04f, 0.2f, 0), V(-0.012f, 0.22f, 0), 0.007f, -1, 4).Tube(V(-0.012f, 0.22f, 0), V(0.01f, 0.185f, 0), 0.007f, -1, 4).Tube(V(0.01f, 0.185f, 0), V(0.04f, 0.2f, 0), 0.007f, -1, 4);
            s.Paint(Red, 0.5f).Box(0, 0.0f, -0.037f, 0.045f, 0.06f, 0.015f, 0.005f);
            s.Pop();
        }

        public static void CarBattery(Sculpt s, Vector3 at, float k)
        {
            s.Push(at, Vector3.zero, k);
            s.Paint(Dark, 0.4f).Stand(0, 0, 0, 0.46f, 0.26f, 0.26f, 0.02f).Paint(Hex(0x3C4252), 0.4f).Stand(0, 0.25f, 0, 0.48f, 0.05f, 0.28f, 0.012f);
            s.Paint(Yellow, 0.4f).Box(0, 0.14f, -0.132f, 0.3f, 0.12f, 0.008f, 0).Box(0, 0.14f, 0.132f, 0.3f, 0.12f, 0.008f, 0).Paint(Dark).Text("12V", V(0, 0.14f, -0.138f), 0.075f, 0.014f);
            s.Paint(Red, 0.4f).Can(-0.15f, 0.29f, 0, 0.05f, 0.05f, 10).Paint(Steel, 0.8f, 0.8f).Can(-0.15f, 0.33f, 0, 0.026f, 0.05f, 8);
            s.Paint(Blue, 0.4f).Can(0.15f, 0.29f, 0, 0.05f, 0.05f, 10).Paint(Steel, 0.8f, 0.8f).Can(0.15f, 0.33f, 0, 0.026f, 0.05f, 8);
            s.Pop();
        }

        public static void Dynamite(Sculpt s, Vector3 at, float k)
        {
            s.Push(at, Vector3.zero, k);
            for (int i = 0; i < 7; i++)
            {
                float a = i * Mathf.PI / 3, r = i == 6 ? 0 : 0.1f, x = Mathf.Cos(a) * r, z = Mathf.Sin(a) * r;
                s.Paint(Red, 0.4f).Can(x, 0, z, 0.05f, 0.4f, 10).Paint(Tape).Can(x, 0.4f, z, 0.04f, 0.012f, 8);
            }
            s.Paint(Dark, 0.3f).Lathe(Vector3.zero, 12, 0.153f, 0.1f, 0.153f, 0.15f).Lathe(Vector3.zero, 12, 0.153f, 0.26f, 0.153f, 0.31f);
            s.Paint(Tape).Cable(0.012f, 3, V(0, 0.4f, 0), V(0.03f, 0.49f, 0), V(0.1f, 0.5f, 0.02f), V(0.13f, 0.57f, 0));
            s.Glow(Fire, 1.3f, 0.6f).Ball(0.13f, 0.58f, 0, 0.035f, 7, 5);
            s.Paint(White, 0.3f).Box(0, 0.205f, -0.155f, 0.15f, 0.09f, 0.01f, 0).Paint(Dark).Text("TNT", V(0, 0.205f, -0.162f), 0.055f, 0.011f);
            s.Pop();
        }

        /// <summary>Jacket on a hanger. The biker one has plates and spikes.</summary>
        static void Jacket(Sculpt s, bool biker)
        {
            Color c = biker ? Hex(0x2A2626) : Hex(0x6B3B25), light = biker ? Red : Hex(0x8A5236);
            s.Paint(Steel, 0.8f, 0.8f).Cable(0.012f, 4, V(0, 0.86f, 0), V(0, 0.94f, 0), V(0.05f, 0.98f, 0), V(0.08f, 0.93f, 0));
            s.Paint(c, 0.55f).Loft(12, 0.45f, new Sculpt.Ring(0, 0.14f, 0, 0.25f, 0.12f), new Sculpt.Ring(0, 0.3f, 0, 0.24f, 0.12f), new Sculpt.Ring(0, 0.6f, 0, 0.28f, 0.14f), new Sculpt.Ring(0, 0.76f, 0, 0.25f, 0.13f), new Sculpt.Ring(0, 0.84f, 0, 0.1f, 0.09f));
            s.Mirror(k =>
            {
                s.Paint(c, 0.55f).Loft(10, 0.2f, new Sculpt.Ring(k * 0.22f, 0.74f, 0, 0.1f, 0.1f), new Sculpt.Ring(k * 0.33f, 0.62f, -0.01f, 0.09f, 0.09f), new Sculpt.Ring(k * 0.4f, 0.42f, -0.03f, 0.075f, 0.075f), new Sculpt.Ring(k * 0.42f, 0.2f, -0.06f, 0.07f, 0.07f));
                s.Paint(light, 0.5f).Loft(10, 0.2f, new Sculpt.Ring(k * 0.418f, 0.24f, -0.055f, 0.078f, 0.078f), new Sculpt.Ring(k * 0.42f, 0.19f, -0.062f, 0.078f, 0.078f));
                s.Paint(light, 0.5f).Push(V(k * 0.07f, 0.74f, -0.125f), V(-8, 0, k * -24)).Box(0, 0, 0, 0.07f, 0.2f, 0.025f, 0.008f).Pop();
                if (!biker) return;
                s.Paint(Iron, 0.6f, 0.6f).Ball(V(k * 0.27f, 0.75f, 0), V(0.12f, 0.08f, 0.12f), 10, 4, 0, 0.55f);
                s.Paint(Steel, 0.9f, 0.8f);
                for (int i = 0; i < 4; i++) { Vector3 p = V(k * (0.2f + i * 0.05f), 0.82f - i * i * 0.012f, 0); s.Tube(p, p + V(k * (0.02f + i * 0.015f), 0.08f, 0), 0.02f, 0.001f, 5); }
            });
            s.Paint(Brass, 0.8f, 0.8f).Push(V(0.02f, 0.46f, -0.135f), V(0, 0, 4)).Box(0, 0, 0, 0.018f, 0.6f, 0.015f, 0).Pop();
            s.Paint(light, 0.5f).Box(0, 0.16f, 0, 0.5f, 0.05f, 0.25f, 0.01f);
            if (biker) s.Paint(White, 0.4f).Push(V(-0.14f, 0.5f, -0.14f), V(0, 6, 0)).Box(0, 0, 0, 0.1f, 0.06f, 0.01f, 0).Pop();
        }

        /// <summary>Boot with wheels, toe along -z. New ones are bright and glow.</summary>
        public static void Skate(Sculpt s, Vector3 at, bool fresh)
        {
            Color boot = fresh ? Teal : Hex(0xE8E0CF), trim = fresh ? Yellow : Red;
            s.Push(at);
            s.Paint(boot, 0.5f).Loft(10, 0.35f, new Sculpt.Ring(0, 0.12f, -0.02f, 0.075f, 0.16f), new Sculpt.Ring(0, 0.19f, -0.01f, 0.078f, 0.15f), new Sculpt.Ring(0, 0.25f, 0.03f, 0.07f, 0.105f), new Sculpt.Ring(0, 0.42f, 0.05f, 0.075f, 0.085f));
            s.Paint(trim, 0.4f).Box(0, 0.11f, -0.015f, 0.13f, 0.03f, 0.33f, 0.008f).Loft(10, 0.35f, new Sculpt.Ring(0, 0.4f, 0.05f, 0.08f, 0.09f), new Sculpt.Ring(0, 0.44f, 0.05f, 0.08f, 0.09f));
            for (int i = 0; i < 3; i++) s.Paint(White, 0.3f).Box(0, 0.23f + i * 0.055f, -0.08f + i * 0.035f, 0.1f, 0.014f, 0.02f, 0);
            s.Paint(Steel, 0.8f, 0.7f).Box(0, 0.08f, 0, 0.05f, 0.05f, 0.26f, 0.006f);
            s.Mirror(k =>
            {
                for (int z = -1; z <= 1; z += 2)
                {
                    if (fresh) s.Glow(Hex(0xFF5CA8), 0.7f); else s.Paint(Red, 0.5f);
                    s.Tube(V(k * 0.035f, 0.045f, z * 0.1f), V(k * 0.08f, 0.045f, z * 0.1f), 0.045f, -1, 10);
                    s.Paint(Steel, 0.8f, 0.8f).Tube(V(k * 0.08f, 0.045f, z * 0.1f), V(k * 0.086f, 0.045f, z * 0.1f), 0.018f, -1, 6);
                }
            });
            s.Pop();
        }

        public static void CourierBag(Sculpt s, Vector3 at)
        {
            s.Push(at);
            s.Paint(Hex(0x16A8A0), 0.35f).Stand(0, 0, 0, 0.52f, 0.54f, 0.42f, 0.035f);
            s.Paint(Yellow, 0.35f).Stand(0, 0.4f, 0, 0.535f, 0.05f, 0.435f, 0.01f).Box(0, 0.24f, -0.213f, 0.34f, 0.2f, 0.01f, 0);
            s.Paint(Hex(0x0E6F6B)).Text("GO!", V(-0.01f, 0.24f, -0.221f), 0.13f, 0.026f);
            s.Paint(White, 0.5f).Stand(0, 0.538f, 0, 0.46f, 0.012f, 0.36f, 0);
            s.Paint(Dark, 0.3f).Mirror(k => s.Cable(0.024f, 3, V(k * 0.14f, 0.48f, 0.2f), V(k * 0.15f, 0.46f, 0.3f), V(k * 0.15f, 0.2f, 0.32f), V(k * 0.15f, 0.06f, 0.21f)));
            s.Pop();
        }

        /// <summary>Pan lid: the outer side looks along +y.</summary>
        public static void Lid(Sculpt s, bool shield)
        {
            s.Paint(Hex(0x3A3D45), 0.55f, 0.55f).Lathe(Vector3.zero, 18, 0, -0.012f, 0.3f, -0.03f, 0.32f, -0.02f, 0.32f, 0.01f, 0.28f, 0.025f, 0.12f, 0.06f, 0, 0.065f);
            s.Paint(Hex(0x5A5F6B), 0.6f, 0.6f).Torus(V(0, 0.032f, 0), 0.25f, 0.01f, 18, 4).Torus(V(0, 0.056f, 0), 0.15f, 0.008f, 18, 4);
            if (!shield) { s.Paint(Wood, 0.4f).Can(0, 0.06f, 0, 0.022f, 0.05f, 8).Ball(V(0, 0.125f, 0), V(0.055f, 0.03f, 0.055f), 10, 6); return; }
            s.Paint(Red, 0.4f).Can(0, 0.062f, 0, 0.1f, 0.008f, 16).Paint(White, 0.4f).Push(V(0, 0.071f, 0), V(90, 0, 0)).Text("+", Vector3.zero, 0.1f, 0.03f).Pop();
            s.Paint(Steel, 0.85f, 0.8f);
            for (int i = 0; i < 9; i++) { float a = i * 6.283f / 9; Vector3 p = V(Mathf.Cos(a) * 0.255f, 0.025f, Mathf.Sin(a) * 0.255f); s.Tube(p, p + V(Mathf.Cos(a) * 0.05f, 0.09f, Mathf.Sin(a) * 0.05f), 0.024f, 0.001f, 6); }
        }

        // ---- Trophies

        /// <summary>Bent plastic shield, the outer side looks along -z.</summary>
        public static void RiotShield(Sculpt s, Vector3 at)
        {
            s.Push(at);
            const int n = 5;
            for (int i = 0; i < n; i++)
            {
                float a = (i - 2) * 0.2f, x = Mathf.Sin(a) * 0.62f, z = 0.62f - Mathf.Cos(a) * 0.62f;
                s.Push(V(x, 0, z), V(0, -a * Mathf.Rad2Deg, 0));
                s.Glass(Hex(0x9FD8F2), 0.38f, 0.05f).Box(0, 0, 0, 0.128f, 1.02f, 0.02f, 0);
                s.Paint(Dark, 0.4f).Box(0, 0.52f, 0, 0.13f, 0.05f, 0.035f, 0.006f).Box(0, -0.52f, 0, 0.13f, 0.05f, 0.035f, 0.006f);
                if (i == 0 || i == n - 1) s.Box(i == 0 ? -0.06f : 0.06f, 0, 0, 0.03f, 1.06f, 0.035f, 0.006f);
                s.Paint(Hex(0x1F3F7A), 0.4f).Box(0, 0.18f, -0.012f, 0.128f, 0.17f, 0.012f, 0);
                s.Pop();
            }
            s.Glow(White, 0.35f).Text("GUARD", V(0.01f, 0.18f, -0.03f), 0.1f, 0.02f);
            s.Paint(Rubber).Tube(V(-0.12f, -0.05f, 0.07f), V(0.12f, -0.05f, 0.07f), 0.022f, -1, 6);
            s.Pop();
        }

        /// <summary>STOP sign, the face looks along -z.</summary>
        public static void RoadSign(Sculpt s, Vector3 at, float r)
        {
            s.Push(at);
            float[] Oct(float q) { var p = new float[16]; for (int i = 0; i < 8; i++) { float a = (i + 0.5f) * Mathf.PI / 4; p[i * 2] = Mathf.Cos(a) * q; p[i * 2 + 1] = Mathf.Sin(a) * q; } return p; }
            s.Paint(White, 0.5f).Extrude(0.035f, 0.004f, Oct(r)).Paint(Red, 0.5f).Push(V(0, 0, -0.006f)).Extrude(0.035f, 0, Oct(r * 0.9f)).Pop();
            s.Paint(White, 0.5f).Text("STOP", V(0, 0, -0.026f), r * 0.44f, r * 0.095f);
            s.Paint(Iron, 0.5f, 0.6f).Box(0, 0, 0.03f, r * 1.2f, 0.04f, 0.025f, 0).Box(0, -r * 0.4f, 0.03f, r * 1.2f, 0.04f, 0.025f, 0);
            s.Pop();
        }

        public static void Siren(Sculpt s, Vector3 at, float k)
        {
            s.Push(at, Vector3.zero, k);
            s.Paint(Dark, 0.4f).Can(0, 0, 0, 0.15f, 0.05f, 12).Paint(Steel, 0.7f, 0.7f).Can(0, 0.05f, 0, 0.13f, 0.02f, 12);
            s.Glow(Hex(0xFF3A2A), 1, 0.7f).Can(0, 0.07f, 0, 0.05f, 0.12f, 8).Paint(White, 0.9f, 0.6f).Box(0.03f, 0.13f, 0, 0.02f, 0.1f, 0.09f, 0);
            s.Glass(Hex(0xFF4A35), 0.5f, 0.5f).Lathe(Vector3.zero, 12, 0.115f, 0.07f, 0.112f, 0.17f, 0.08f, 0.225f, 0, 0.24f);
            s.Pop();
        }

        public static void CardBox(Sculpt s, Vector3 at, float w, bool open)
        {
            s.Push(at);
            Color c = Hex(0xC49458), d = Hex(0xA97A42);
            s.Paint(c, 0.12f).Stand(0, 0, 0, w, w * 0.8f, w * 0.85f, 0.008f);
            s.Paint(Hex(0xE4C78C), 0.4f).Box(0, w * 0.4f, 0, w * 0.13f, w * 0.81f, w * 0.86f, 0);
            s.Paint(Hex(0x6E4A25)).Text("FRAGILE", V(0, w * 0.2f, -w * 0.43f), w * 0.1f, w * 0.018f);
            s.Paint(Hex(0x3A2614)).Mirror(k => s.Box(k * w * 0.2f, w * 0.52f, -w * 0.426f, w * 0.17f, w * 0.12f, 0.006f, 0));
            if (open) s.Paint(d, 0.12f).Mirror(k => { s.Push(V(k * w * 0.5f, w * 0.8f, 0), V(0, 0, k * -38)).Box(k * w * 0.2f, 0, 0, w * 0.4f, 0.012f, w * 0.83f, 0).Pop(); s.Push(V(0, w * 0.8f, k * w * 0.425f), V(k * 32, 0, 0)).Box(0, 0, k * w * 0.18f, w * 0.96f, 0.012f, w * 0.36f, 0).Pop(); });
            s.Pop();
        }

        /// <summary>Helmet with the peak along +z. The head center is at zero height plus a little.</summary>
        public static void HardHat(Sculpt s, Vector3 at, float r)
        {
            s.Push(at);
            s.Paint(Yellow, 0.7f).Ball(Vector3.zero, V(r, r * 0.85f, r * 1.1f), 14, 5, 0, 0.5f);
            s.Can(0, -0.015f, 0, r * 1.16f, 0.03f, 16).Push(V(0, -0.002f, r * 0.75f)).Ball(Vector3.zero, V(r * 0.85f, 0.022f, r * 0.75f), 12, 4).Pop();
            s.Paint(Hex(0xE0A81C), 0.6f).Push(V(0, 0, 0), V(0, 0, 90)).Torus(Vector3.zero, r * 0.93f, r * 0.09f, 12, 5, -80, 80).Pop();
            s.Paint(Dark, 0.3f).Box(0, r * 0.35f, r * 1.04f, r * 0.42f, r * 0.24f, r * 0.12f, 0.01f).Glow(Hex(0xFFF1B0), 1).Push(V(0, r * 0.35f, r * 1.1f), V(90, 0, 0)).Can(0, 0, 0, r * 0.13f, 0.02f, 10).Pop();
            s.Pop();
        }

        public static void ToxicCan(Sculpt s, Vector3 at, float k)
        {
            s.Push(at, Vector3.zero, k);
            s.Paint(Hex(0x3E7F2E), 0.5f).Stand(0, 0, 0, 0.42f, 0.5f, 0.24f, 0.045f).Paint(Hex(0x2F6424), 0.4f).Push(V(0, 0.26f, 0)).Mirror(q => s.Box(0, 0, q * 0.122f, 0.32f, 0.4f, 0.012f, 0.01f)).Pop();
            s.Paint(Yellow, 0.4f).Box(0, 0.26f, -0.131f, 0.24f, 0.24f, 0.008f, 0).Paint(Dark).Text("!", V(0.01f, 0.26f, -0.137f), 0.17f, 0.035f);
            s.Paint(Dark, 0.4f).Can(0.13f, 0.5f, 0, 0.05f, 0.07f, 10).Cable(0.022f, 3, V(-0.16f, 0.48f, 0), V(-0.12f, 0.57f, 0), V(0, 0.58f, 0), V(0.04f, 0.49f, 0));
            s.Glow(Acid, 1, 0.3f).Ball(V(0.13f, 0.58f, 0), V(0.045f, 0.03f, 0.045f), 8, 5).Tube(V(0.17f, 0.52f, -0.06f), V(0.18f, 0.24f, -0.13f), 0.018f, 0.026f, 6).Ball(0.18f, 0.22f, -0.13f, 0.03f, 7, 5);
            s.Pop();
        }

        public static void BarbedWire(Sculpt s, Vector3 at, float r, int loops, float width)
        {
            s.Push(at);
            for (int i = 0; i < loops; i++)
            {
                float y = loops == 1 ? 0 : Mathf.Lerp(-width, width, i / (loops - 1f)), q = r * (1 - i % 2 * 0.06f);
                s.Paint(Hex(0x8B8F98), 0.6f, 0.7f).Push(V(0, y, 0), V(i * 5 - 6, i * 37, i * 4 - 5)).Torus(Vector3.zero, q, 0.012f, 16, 4);
                s.Paint(Steel, 0.8f, 0.8f);
                for (int k = 0; k < 9; k++)
                {
                    float a = k * 6.283f / 9;
                    Vector3 p = V(Mathf.Cos(a), 0, Mathf.Sin(a)) * q, o = V(Mathf.Cos(a) * 0.05f, 0.045f, Mathf.Sin(a) * 0.05f);
                    s.Tube(p - o, p + o, 0.009f, 0.001f, 4).Tube(p + V(-o.x, o.y, -o.z), p + V(o.x, -o.y, o.z), 0.009f, 0.001f, 4);
                }
                s.Pop();
            }
            s.Pop();
        }

        /// <summary>Garden rake for a hand, teeth along +z.</summary>
        public static void Claw(Sculpt s)
        {
            Along(s).Paint(Hex(0x3FA34A), 0.45f).Lathe(Vector3.zero, 8, 0, -0.2f, 0.035f, -0.19f, 0.028f, -0.1f, 0.034f, 0.02f, 0.02f, 0.05f).Pop();
            s.Paint(Steel, 0.8f, 0.8f).Tube(V(0, 0, 0.04f), V(0, 0, 0.13f), 0.016f, -1, 6);
            for (int i = -1; i <= 1; i++) s.Cable(0.016f, 3, V(0, 0, 0.12f), V(i * 0.08f, 0.03f, 0.2f), V(i * 0.11f, 0.02f, 0.32f), V(i * 0.1f, -0.07f, 0.4f)).Tube(V(i * 0.1f, -0.065f, 0.395f), V(i * 0.095f, -0.13f, 0.415f), 0.016f, 0.001f, 6);
        }

        public static void ForkliftBattery(Sculpt s, Vector3 at, float k)
        {
            s.Push(at, Vector3.zero, k);
            s.Paint(Hex(0x2D3340), 0.45f, 0.2f).Stand(0, 0, 0, 0.62f, 0.4f, 0.4f, 0.03f).Paint(Yellow, 0.45f).Stand(0, 0.12f, 0, 0.635f, 0.14f, 0.415f, 0.008f);
            s.Paint(Dark);
            for (int i = 0; i < 5; i++) s.Push(V(-0.24f + i * 0.12f, 0.19f, -0.209f), V(0, 0, 35)).Box(0, 0, 0, 0.035f, 0.15f, 0.004f, 0).Pop();
            for (int i = 0; i < 6; i++) s.Paint(i % 2 == 0 ? Red : Blue, 0.4f).Can(-0.2f + i % 3 * 0.2f, 0.4f, -0.09f + i / 3 * 0.18f, 0.045f, 0.045f, 8);
            s.Paint(Rubber).Cable(0.02f, 3, V(-0.2f, 0.45f, -0.09f), V(-0.1f, 0.54f, -0.05f), V(0, 0.45f, 0.09f)).Cable(0.02f, 3, V(0, 0.45f, -0.09f), V(0.1f, 0.55f, 0), V(0.2f, 0.45f, 0.09f));
            s.Glow(Cyan, 1.1f, 0.4f).Box(0, 0.32f, -0.203f, 0.4f, 0.045f, 0.01f, 0);
            s.Pop();
        }
    }
}
