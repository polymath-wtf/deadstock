using System;
using System.Collections.Generic;
using TD.Entities;
using UnityEngine;
using static TD.Editor.ItemArt;
using static TD.Editor.StoreStyle;

namespace TD.Editor
{
    /// <summary>
    /// Things every store has: loot stashes, the generator with its core, skill props and the towers.
    /// A stash keeps what is taken from it in the "Loot" part. A tower turns its "Head", which looks along +z.
    /// </summary>
    public static class PropArt
    {
        static readonly Color Cream = Hex(0xF2E3BF), Pink = Hex(0xF291A8), Leaf = Hex(0x4FA84A), Skin = Hex(0xE8C7A6), Gold = Hex(0xFFD04A), Ice = Hex(0xBFF1FF), Copper = Hex(0xD98544), Navy = Hex(0x2C3F66);

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        /// <summary>The mark of a full stash: a warm heap with a glowing part, seen from afar.</summary>
        static void Loot(Part p, Vector3 at, float k = 1)
        {
            Sculpt s = p.Add("Loot", at).s;
            s.Push(Vector3.zero, V(0, 20, 0), k);
            s.Paint(Steel, 0.8f, 0.7f).Push(V(-0.1f, 0.03f, 0.02f), V(0, 0, 0)).Lathe(Vector3.zero, 8, 0.05f, 0, 0.09f, 0, 0.09f, 0.05f, 0.05f, 0.05f, 0.05f, 0).Pop();
            s.Glow(Gold, 0.9f, 0.4f).Push(V(0.06f, 0.05f, -0.04f), V(0, 30, 0)).Box(0, 0, 0, 0.13f, 0.1f, 0.11f, 0.02f).Pop();
            s.Paint(Red, 0.5f).Push(V(0.02f, 0.05f, 0.1f), V(80, 0, 40)).Can(0, 0, 0, 0.035f, 0.16f, 8).Pop();
            s.Glow(Hex(0xFFB03A), 1, 0.4f).Tube(V(-0.05f, 0.09f, -0.09f), V(0.0f, 0.15f, 0.0f), 0.02f, -1, 6);
            s.Pop();
        }

        public static Part Stash(StashKind kind)
        {
            var p = new Part(kind.ToString());
            Sculpt s = p.s;
            switch (kind)
            {
                case StashKind.CashRegister:
                    s.Paint(Hex(0x6B3F22), 0.4f).Stand(0, 0, 0, 0.72f, 0.5f, 0.56f, 0.02f).Paint(Hex(0x9A6233), 0.5f).Stand(0, 0.5f, 0, 0.8f, 0.06f, 0.64f, 0.015f);
                    RetroStyle.Register(s, V(0, 0.56f, 0.04f), 0);
                    s.Paint(Hex(0x39424E), 0.4f).Box(0, 0.62f, -0.34f, 0.44f, 0.09f, 0.18f, 0.01f);
                    Loot(p, V(0, 0.66f, -0.34f), 0.9f);
                    break;
                case StashKind.CeilingTile:
                    // A stepladder under a tile that hangs on its wires.
                    s.Paint(Yellow, 0.4f).Mirror(k => s.Tube(V(k * 0.24f, 0, -0.32f), V(k * 0.17f, 1.05f, -0.03f), 0.026f, -1, 6).Tube(V(k * 0.24f, 0, 0.3f), V(k * 0.17f, 1.05f, 0.04f), 0.02f, -1, 6));
                    s.Paint(Steel, 0.6f, 0.6f);
                    for (int i = 1; i < 4; i++) s.Box(0, i * 0.26f, -0.32f + i * 0.07f, 0.46f - i * 0.03f, 0.03f, 0.1f, 0.006f);
                    s.Paint(Red, 0.4f).Box(0, 1.06f, 0, 0.42f, 0.05f, 0.22f, 0.01f);
                    s.Push(V(0.02f, 1.22f, 0.08f), V(14, 8, 9));
                    s.Paint(Hex(0xE9E5D8), 0.1f).Box(0, 0, 0, 0.82f, 0.05f, 0.62f, 0.008f).Paint(Steel, 0.5f, 0.5f).Box(0, -0.025f, 0.31f, 0.86f, 0.03f, 0.03f, 0).Box(0, -0.025f, -0.31f, 0.86f, 0.03f, 0.03f, 0);
                    s.Paint(Hex(0xB9B4A4));
                    for (int i = 0; i < 10; i++) s.Box(-0.33f + i % 5 * 0.16f, 0.027f, -0.17f + i / 5 * 0.32f, 0.04f, 0.004f, 0.04f, 0);
                    s.Pop();
                    s.Paint(Dark).Cable(0.01f, 3, V(-0.36f, 1.18f, 0.3f), V(-0.42f, 1.0f, 0.36f), V(-0.36f, 0.72f, 0.34f)).Glow(Hex(0xFFC95A), 1, 1).Ball(-0.36f, 0.7f, 0.34f, 0.025f, 6, 5);
                    Loot(p, V(0.02f, 1.26f, 0.06f), 1.2f);
                    break;
                case StashKind.FreezerBottom:
                    s.Paint(White, 0.7f).Stand(0, 0, 0, 0.86f, 0.72f, 0.6f, 0.05f).Paint(Hex(0x4FB3D9), 0.5f).Stand(0, 0.2f, 0, 0.875f, 0.16f, 0.615f, 0.01f);
                    s.Paint(Hex(0x9ED9EE), 0.3f).Box(0, 0.7f, 0, 0.76f, 0.06f, 0.5f, 0);
                    s.Glow(Ice, 0.35f).Push(V(0, 0.71f, 0));
                    for (int i = 0; i < 9; i++) { s.Push(V(-0.3f + i % 5 * 0.15f, 0, -0.13f + i / 5 * 0.24f), V(i * 40, i * 73, i * 31)).Box(0, 0, 0, 0.1f, 0.1f, 0.1f, 0.015f).Pop(); }
                    s.Pop();
                    s.Paint(Steel, 0.8f, 0.7f).Box(0, 0.75f, -0.29f, 0.88f, 0.05f, 0.05f, 0.01f).Box(0, 0.75f, 0.29f, 0.88f, 0.05f, 0.05f, 0.01f);
                    s.Glass(Ice, 0.3f).Push(V(0.2f, 0.8f, 0), V(0, 0, 4)).Box(0, 0, 0, 0.44f, 0.02f, 0.58f, 0).Pop();
                    s.Paint(White, 0.7f).Text("+", V(0, 0.28f, -0.312f), 0.12f, 0.03f);
                    Loot(p, V(-0.17f, 0.75f, -0.02f), 1.2f);
                    break;
                case StashKind.VendingMachine:
                    s.Paint(Red, 0.6f).Stand(0, 0, 0.04f, 0.8f, 1.5f, 0.62f, 0.05f).Paint(Dark, 0.3f).Box(-0.09f, 0.86f, -0.262f, 0.5f, 0.9f, 0.04f, 0.01f);
                    for (int i = 0; i < 12; i++) s.Paint(i % 4 == 0 ? Yellow : i % 4 == 1 ? Teal : i % 4 == 2 ? White : Orange, 0.6f).Can(-0.27f + i % 4 * 0.12f, 0.5f + i / 4 * 0.27f, -0.29f, 0.042f, 0.15f, 8);
                    s.Paint(Steel, 0.6f, 0.6f);
                    for (int i = 0; i < 3; i++) s.Box(-0.09f, 0.49f + i * 0.27f, -0.29f, 0.48f, 0.016f, 0.07f, 0);
                    s.Glass(Ice, 0.16f, 0.1f).Box(-0.09f, 0.86f, -0.345f, 0.52f, 0.92f, 0.01f, 0);
                    s.Paint(Steel, 0.8f, 0.7f).Box(0.27f, 0.95f, -0.29f, 0.14f, 0.3f, 0.03f, 0.008f).Glow(Hex(0x7CFF9E), 0.8f).Box(0.27f, 1.04f, -0.308f, 0.1f, 0.05f, 0.005f, 0);
                    s.Glow(White, 0.7f).Box(0, 1.41f, -0.275f, 0.66f, 0.13f, 0.02f, 0).Paint(Red).Text("COLA", V(0, 1.41f, -0.29f), 0.1f, 0.022f);
                    s.Paint(Dark, 0.4f).Box(-0.05f, 0.22f, -0.275f, 0.46f, 0.2f, 0.03f, 0.01f);
                    Loot(p, V(-0.05f, 0.14f, -0.36f), 1.1f);
                    break;
                case StashKind.ClawMachine:
                    s.Paint(Hex(0xE8468A), 0.6f).Stand(0, 0, 0, 0.8f, 0.56f, 0.7f, 0.04f).Stand(0, 1.28f, 0, 0.8f, 0.2f, 0.7f, 0.04f);
                    s.Mirror(k => { s.Paint(Steel, 0.7f, 0.7f).Stand(k * 0.37f, 0.55f, 0.32f, 0.05f, 0.75f, 0.05f, 0).Stand(k * 0.37f, 0.55f, -0.32f, 0.05f, 0.75f, 0.05f, 0); });
                    s.Glass(Ice, 0.12f).Box(0, 0.92f, -0.33f, 0.72f, 0.74f, 0.01f, 0).Box(0.37f, 0.92f, 0, 0.01f, 0.74f, 0.62f, 0).Box(-0.37f, 0.92f, 0, 0.01f, 0.74f, 0.62f, 0);
                    for (int i = 0; i < 9; i++) s.Paint(i % 3 == 0 ? Yellow : i % 3 == 1 ? Teal : Hex(0xB07CE8), 0.2f).Ball(-0.24f + i % 4 * 0.16f, 0.62f + i / 4 * 0.07f, -0.16f + i / 4 * 0.15f, 0.09f, 8, 6).Ball(-0.29f + i % 4 * 0.16f, 0.71f + i / 4 * 0.07f, -0.16f + i / 4 * 0.15f, 0.03f, 6, 4).Ball(-0.19f + i % 4 * 0.16f, 0.71f + i / 4 * 0.07f, -0.16f + i / 4 * 0.15f, 0.03f, 6, 4);
                    s.Paint(Steel, 0.9f, 0.8f).Tube(V(0.05f, 1.28f, 0), V(0.05f, 1.08f, 0), 0.014f, -1, 6).Ball(0.05f, 1.07f, 0, 0.04f, 8, 6);
                    for (int i = 0; i < 3; i++) { float a = i * 2.09f; Vector3 d = V(Mathf.Cos(a), 0, Mathf.Sin(a)); s.Cable(0.01f, 2, V(0.05f, 1.06f, 0), V(0.05f, 1.02f, 0) + d * 0.09f, V(0.05f, 0.93f, 0) + d * 0.05f); }
                    s.Glow(Gold, 0.9f).Text("LUCKY", V(0, 1.38f, -0.36f), 0.13f, 0.026f);
                    s.Paint(Dark, 0.4f).Push(V(0.14f, 0.52f, -0.37f), V(-24, 0, 0)).Box(0, 0, 0, 0.3f, 0.04f, 0.14f, 0.01f).Glow(Red, 0.7f).Can(0.08f, 0.02f, 0, 0.03f, 0.03f, 8).Paint(Steel, 0.7f, 0.7f).Can(-0.06f, 0.02f, 0, 0.01f, 0.09f, 6).Paint(Red, 0.6f).Ball(-0.06f, 0.12f, 0, 0.03f, 8, 6).Pop();
                    Loot(p, V(-0.2f, 0.36f, -0.39f), 1);
                    s.Paint(Dark, 0.4f).Box(-0.2f, 0.33f, -0.36f, 0.28f, 0.05f, 0.12f, 0.008f);
                    break;
                case StashKind.Mannequin:
                    s.Paint(Steel, 0.7f, 0.7f).Can(0, 0, 0, 0.26f, 0.03f, 14).Can(0, 0.03f, 0, 0.022f, 0.5f, 6);
                    s.Paint(Skin, 0.5f).Mirror(k => s.Loft(8, 0.1f, new Sculpt.Ring(k * 0.08f, 0.06f, 0, 0.045f, 0.06f), new Sculpt.Ring(k * 0.085f, 0.4f, 0, 0.06f, 0.06f), new Sculpt.Ring(k * 0.08f, 0.75f, 0, 0.085f, 0.085f)));
                    s.Paint(Hex(0xE84F6A), 0.3f).Loft(12, 0.2f, new Sculpt.Ring(0, 0.48f, 0, 0.27f, 0.2f), new Sculpt.Ring(0, 0.78f, 0, 0.17f, 0.12f), new Sculpt.Ring(0, 0.94f, 0, 0.13f, 0.095f), new Sculpt.Ring(0, 1.2f, 0, 0.19f, 0.12f), new Sculpt.Ring(0, 1.28f, 0, 0.1f, 0.07f));
                    s.Paint(Skin, 0.5f).Can(0, 1.27f, 0, 0.045f, 0.1f, 8).Ball(V(0, 1.46f, 0), V(0.095f, 0.125f, 0.11f), 12, 8);
                    s.Loft(8, 0, new Sculpt.Ring(-0.2f, 1.2f, 0, 0.05f, 0.05f), new Sculpt.Ring(-0.29f, 1.02f, -0.03f, 0.04f, 0.04f), new Sculpt.Ring(-0.3f, 0.82f, -0.14f, 0.03f, 0.03f));
                    s.Loft(8, 0, new Sculpt.Ring(0.2f, 1.2f, 0, 0.05f, 0.05f), new Sculpt.Ring(0.3f, 1.05f, -0.02f, 0.04f, 0.04f), new Sculpt.Ring(0.33f, 1.24f, -0.14f, 0.03f, 0.03f)).Ball(0.335f, 1.28f, -0.16f, 0.04f, 7, 5);
                    s.Paint(Yellow, 0.4f).Ball(V(0, 1.53f, 0), V(0.2f, 0.022f, 0.22f), 14, 5).Ball(V(0, 1.53f, 0), V(0.11f, 0.12f, 0.12f), 12, 4, 0, 0.5f).Paint(Dark).Torus(V(0, 1.54f, 0), 0.115f, 0.014f, 14, 4);
                    s.Paint(Leather, 0.4f).Box(-0.31f, 0.68f, -0.15f, 0.2f, 0.17f, 0.1f, 0.02f).Cable(0.01f, 3, V(-0.38f, 0.76f, -0.15f), V(-0.31f, 0.86f, -0.15f), V(-0.24f, 0.76f, -0.15f));
                    Loot(p, V(-0.31f, 0.75f, -0.17f), 0.9f);
                    break;
                case StashKind.LostAndFound:
                    CardBox(s, V(0, 0, 0), 0.7f, true);
                    s.Paint(White, 0.4f).Box(0, 0.36f, -0.31f, 0.46f, 0.16f, 0.012f, 0).Paint(Red).Text("LOST?", V(0, 0.36f, -0.32f), 0.11f, 0.022f);
                    s.Paint(Navy, 0.15f).Push(V(-0.18f, 0.56f, 0.12f), V(20, 30, 0)).Ball(Vector3.zero, V(0.16f, 0.09f, 0.14f), 10, 6).Pop();
                    s.Paint(Hex(0xB07CE8), 0.15f).Cable(0.05f, 3, V(0.12f, 0.52f, 0.16f), V(0.26f, 0.6f, 0.02f), V(0.38f, 0.56f, -0.1f), V(0.4f, 0.36f, -0.14f));
                    s.Paint(Pink, 0.5f).Cable(0.018f, 3, V(0.05f, 0.5f, 0.2f), V(0.03f, 0.86f, 0.24f), V(0.1f, 0.94f, 0.22f), V(0.15f, 0.88f, 0.2f));
                    s.Paint(Hex(0xB58A5A), 0.1f).Ball(-0.2f, 0.66f, -0.1f, 0.08f, 9, 7).Mirror(k => s.Ball(-0.2f + k * 0.06f, 0.73f, -0.1f, 0.03f, 7, 5)).Paint(Dark).Mirror(k => s.Ball(-0.2f + k * 0.03f, 0.68f, -0.17f, 0.012f, 5, 4));
                    Loot(p, V(0.04f, 0.56f, -0.04f), 1.4f);
                    break;
                case StashKind.PetFoodSack:
                    s.Paint(Hex(0xE4B04A), 0.2f).Loft(12, 0.5f, new Sculpt.Ring(0, 0, 0, 0.3f, 0.2f), new Sculpt.Ring(0, 0.1f, 0, 0.35f, 0.25f), new Sculpt.Ring(0, 0.45f, 0, 0.34f, 0.23f), new Sculpt.Ring(0, 0.68f, 0, 0.32f, 0.19f), new Sculpt.Ring(0, 0.78f, 0.01f, 0.33f, 0.2f));
                    s.Paint(Teal, 0.3f).Loft(12, 0.5f, new Sculpt.Ring(0, 0.22f, 0, 0.352f, 0.248f), new Sculpt.Ring(0, 0.5f, 0, 0.345f, 0.238f));
                    s.Paint(White, 0.3f).Push(V(0, 0.36f, -0.245f)).Box(0, 0, 0, 0.18f, 0.05f, 0.02f, 0.01f).Mirror(k => s.Ball(k * 0.09f, 0.025f, 0, 0.034f, 7, 5).Ball(k * 0.09f, -0.025f, 0, 0.034f, 7, 5)).Pop();
                    s.Paint(Hex(0x8A5A32), 0.2f).Loft(12, 0.5f, new Sculpt.Ring(0, 0.7f, 0, 0.28f, 0.16f), new Sculpt.Ring(0, 0.76f, 0.01f, 0.2f, 0.1f));
                    for (int i = 0; i < 14; i++) s.Ball(V(-0.3f + i * 0.049f, i < 9 ? 0.02f : 0.76f, i < 9 ? -0.3f - i % 3 * 0.05f : -0.06f + i % 3 * 0.05f), V(0.03f, 0.022f, 0.03f), 6, 4);
                    s.Paint(Red, 0.5f).Lathe(V(0.34f, 0, -0.26f), 12, 0.13f, 0, 0.1f, 0.08f, 0.08f, 0.08f, 0.09f, 0.03f, 0, 0.03f).Paint(Hex(0x8A5A32)).Ball(V(0.34f, 0.06f, -0.26f), V(0.08f, 0.04f, 0.08f), 8, 5);
                    Loot(p, V(-0.02f, 0.78f, 0), 1.3f);
                    break;
                case StashKind.StaffLocker:
                    s.Paint(Hex(0x4B7A8C), 0.45f, 0.2f).Stand(0, 0, 0.08f, 0.84f, 1.5f, 0.42f, 0.02f);
                    s.Paint(Hex(0x24343D), 0.2f).Box(-0.2f, 0.78f, -0.135f, 0.38f, 1.38f, 0.02f, 0);
                    s.Paint(Hex(0x5C91A6), 0.45f, 0.2f).Box(0.21f, 0.78f, -0.14f, 0.39f, 1.38f, 0.03f, 0.006f).Push(V(-0.39f, 0.78f, -0.14f), V(0, 68, 0)).Box(-0.19f, 0, 0, 0.38f, 1.38f, 0.025f, 0.006f).Pop();
                    s.Paint(Hex(0x24343D));
                    for (int i = 0; i < 4; i++) s.Box(0.21f, 1.25f + i * 0.045f, -0.158f, 0.22f, 0.014f, 0.006f, 0);
                    s.Paint(Yellow, 0.4f).Box(0.21f, 1.05f, -0.158f, 0.12f, 0.08f, 0.006f, 0).Paint(Dark).Text("13", V(0.21f, 1.05f, -0.163f), 0.055f, 0.012f);
                    s.Paint(Steel, 0.8f, 0.8f).Box(0.06f, 0.8f, -0.165f, 0.025f, 0.12f, 0.03f, 0.005f).Box(-0.2f, 0.95f, -0.16f, 0.37f, 0.02f, 0.05f, 0).Tube(V(-0.36f, 1.35f, -0.1f), V(-0.04f, 1.35f, -0.1f), 0.012f, -1, 6);
                    s.Paint(Red, 0.2f).Loft(8, 0.4f, new Sculpt.Ring(-0.24f, 1.0f, -0.16f, 0.1f, 0.03f), new Sculpt.Ring(-0.24f, 1.28f, -0.16f, 0.1f, 0.04f), new Sculpt.Ring(-0.24f, 1.33f, -0.15f, 0.03f, 0.02f));
                    s.Paint(Dark, 0.4f).Ball(V(-0.27f, 0.13f, -0.18f), V(0.05f, 0.05f, 0.1f), 8, 5).Ball(V(-0.14f, 0.13f, -0.18f), V(0.05f, 0.05f, 0.1f), 8, 5);
                    Loot(p, V(-0.18f, 0.96f, -0.18f), 1);
                    break;
                case StashKind.FakePlant:
                    s.Paint(Hex(0xC9683C), 0.3f).Lathe(Vector3.zero, 14, 0, 0, 0.22f, 0, 0.32f, 0.36f, 0.35f, 0.36f, 0.35f, 0.42f, 0.3f, 0.42f, 0.28f, 0.36f, 0, 0.36f).Paint(Hex(0x4A3322)).Can(0, 0.35f, 0, 0.29f, 0.02f, 12);
                    s.Paint(Hex(0x9A7142), 0.2f);
                    for (int i = 0; i < 6; i++) s.Push(V(0.0f + i * i * 0.003f, 0.38f + i * 0.13f, 0), V(0, i * 30, -i * 1.5f)).Lathe(Vector3.zero, 7, 0.055f, 0, 0.075f, 0.12f, 0, 0.12f).Pop();
                    for (int i = 0; i < 9; i++)
                    {
                        s.Leaf(i % 2 == 0 ? Leaf : Hex(0x6CC257), 0.8f).Push(V(0.08f, 1.16f, 0), V(0, i * 40, 0));
                        for (int k = 0; k < 4; k++) { float a = 28 - k * 27; s.Push(V(0, Mathf.Sin(k * 0.7f) * 0.09f - k * k * 0.024f, 0.06f + k * 0.12f), V(-a, 0, 0)).Wedge(V(0, 0, 0), new Vector2(0.15f - k * 0.03f, 0.15f), new Vector2(0.02f, 0.15f), 0.018f, Vector2.zero).Pop(); }
                        s.Pop();
                    }
                    s.Paint(Hex(0x8A5A32), 0.5f).Ball(0.15f, 1.08f, -0.06f, 0.05f, 7, 5).Ball(0.02f, 1.07f, -0.08f, 0.05f, 7, 5);
                    Loot(p, V(0.0f, 0.38f, -0.18f), 1.2f);
                    break;
                case StashKind.PiggyBank:
                    s.Paint(Pink, 0.75f).Ball(V(0, 0.5f, 0), V(0.4f, 0.34f, 0.32f), 18, 12);
                    s.Mirror(k => s.Can(k * 0.2f, 0, -0.14f, 0.08f, 0.26f, 10, 0.07f).Can(k * 0.2f, 0, 0.14f, 0.08f, 0.26f, 10, 0.07f));
                    s.Push(V(-0.38f, 0.52f, 0), V(0, 0, 90)).Can(0, 0, 0, 0.12f, 0.08f, 12).Paint(Hex(0xC65F7C)).Mirror(k => s.Can(0, 0.075f, k * 0.045f, 0.024f, 0.012f, 7)).Pop();
                    s.Paint(Pink, 0.75f).Mirror(k => s.Push(V(-0.2f, 0.78f, k * 0.15f), V(k * 24, 0, 20)).Ball(Vector3.zero, V(0.03f, 0.1f, 0.07f), 8, 6).Pop());
                    s.Paint(Dark, 0.8f).Mirror(k => s.Ball(-0.335f, 0.63f, k * 0.12f, 0.028f, 7, 5));
                    s.Paint(Hex(0xC65F7C), 0.5f).Cable(0.022f, 4, V(0.39f, 0.52f, 0), V(0.47f, 0.6f, 0.03f), V(0.44f, 0.68f, -0.03f), V(0.5f, 0.7f, 0));
                    s.Paint(Dark).Box(0.02f, 0.835f, 0, 0.18f, 0.02f, 0.035f, 0).Paint(Gold, 0.9f, 0.8f).Push(V(0.02f, 0.88f, 0), V(90, 0, 0)).Can(0, 0, 0, 0.07f, 0.014f, 14).Pop();
                    s.Paint(White, 0.5f).Text("$", V(0.05f, 0.5f, -0.33f), 0.2f, 0.035f);
                    s.Paint(Gold, 0.9f, 0.8f);
                    for (int i = 0; i < 6; i++) s.Can(-0.34f + i * 0.12f, 0, -0.3f - i % 2 * 0.06f, 0.05f, 0.014f + i % 3 * 0.014f, 10);
                    Loot(p, V(0.12f, 0.82f, 0.02f), 1.2f);
                    break;
                default:
                    // Broken delivery drone on a dented parcel.
                    CardBox(s, V(0, 0, 0.02f), 0.5f, false);
                    s.Push(V(0, 0.54f, 0), V(8, 24, -12));
                    s.Paint(White, 0.6f).Box(0, 0, 0, 0.36f, 0.14f, 0.28f, 0.05f).Paint(Dark, 0.5f).Box(0, 0.05f, 0, 0.24f, 0.07f, 0.18f, 0.02f).Glow(Red, 1, 1).Ball(0, 0.02f, -0.15f, 0.035f, 8, 6);
                    for (int i = 0; i < 4; i++)
                    {
                        float a = 45 + i * 90;
                        s.Push(Vector3.zero, V(0, a, i == 2 ? -26 : 0)).Paint(Iron, 0.5f, 0.4f).Box(0, 0.02f, 0.28f, 0.045f, 0.03f, 0.3f, 0.006f).Paint(Dark, 0.4f).Can(0, 0.02f, 0.42f, 0.04f, 0.07f, 8);
                        s.Paint(Orange, 0.4f).Push(V(0, 0.1f, 0.42f), V(0, i * 50, 0));
                        if (i != 1) s.Box(0.09f, 0, 0, 0.18f, 0.008f, 0.035f, 0);
                        s.Box(-0.09f, 0, 0, 0.18f, 0.008f, 0.035f, 0).Pop().Pop();
                    }
                    s.Pop();
                    s.Glow(Cyan, 1, 1).Tube(V(0.16f, 0.6f, -0.12f), V(0.2f, 0.67f, -0.16f), 0.01f, -1, 4).Tube(V(0.2f, 0.67f, -0.16f), V(0.26f, 0.64f, -0.16f), 0.01f, -1, 4);
                    Loot(p, V(0.0f, 0.62f, 0.02f), 1.2f);
                    break;
            }
            return p;
        }

        // ---- Generator, core, clutch

        public static Part Core(string name)
        {
            var p = new Part(name);
            Sculpt s = p.s;
            s.Glow(Hex(0x9FF6FF), 1.3f, 0.25f).Lathe(V(0, 0.22f, 0), 8, 0, 0, 0.13f, 0.12f, 0.15f, 0.4f, 0.1f, 0.6f, 0, 0.72f);
            s.Glass(Hex(0x7FEFFF), 0.25f, 0.5f, 0.3f).Lathe(V(0, 0.14f, 0), 12, 0.21f, 0, 0.23f, 0.44f, 0.21f, 0.86f);
            s.Paint(Iron, 0.7f, 0.7f).Lathe(Vector3.zero, 12, 0, 0, 0.22f, 0, 0.26f, 0.05f, 0.26f, 0.15f, 0.2f, 0.19f, 0, 0.19f).Lathe(V(0, 0.96f, 0), 12, 0, 0, 0.2f, 0, 0.26f, 0.04f, 0.26f, 0.12f, 0.12f, 0.17f, 0, 0.17f);
            s.Paint(Yellow, 0.5f);
            for (int i = 0; i < 3; i++) s.Push(Vector3.zero, V(0, i * 120, 0)).Box(0, 0.55f, 0.235f, 0.055f, 0.86f, 0.03f, 0.006f).Pop();
            s.Paint(Steel, 0.8f, 0.8f).Cable(0.024f, 4, V(-0.12f, 1.1f, 0), V(-0.1f, 1.26f, 0), V(0.1f, 1.26f, 0), V(0.12f, 1.1f, 0));
            return p;
        }

        public static Part Generator()
        {
            var p = new Part("generator");
            Sculpt s = p.s;
            // Skid with the hazard border, body with a well for the core, turbine and an exhaust.
            s.Paint(Dark, 0.4f, 0.3f).Stand(0, 0, 0, 1.94f, 0.14f, 1.94f, 0.03f).Paint(Yellow, 0.4f).Stand(0, 0.06f, 0, 1.96f, 0.05f, 1.96f, 0.005f);
            s.Paint(Dark);
            for (int i = 0; i < 9; i++) s.Push(V(-0.88f + i * 0.22f, 0.085f, -0.982f), V(0, 0, 40)).Box(0, 0, 0, 0.035f, 0.075f, 0.004f, 0).Pop();
            s.Paint(Hex(0x2F8F7E), 0.5f, 0.15f).Stand(0, 0.14f, 0.32f, 1.6f, 0.8f, 0.95f, 0.06f).Paint(Hex(0x256F63), 0.5f, 0.15f).Stand(-0.55f, 0.14f, -0.42f, 0.55f, 0.62f, 0.7f, 0.05f).Stand(0.55f, 0.14f, -0.42f, 0.55f, 0.62f, 0.7f, 0.05f);
            s.Paint(Iron, 0.6f, 0.6f).Lathe(V(0, 0.14f, -0.2f), 16, 0.46f, 0, 0.46f, 0.34f, 0.4f, 0.42f, 0.3f, 0.42f, 0.28f, 0.2f, 0, 0.2f);
            s.Glow(Hex(0x7FEFFF), 0.8f, 0.2f).Torus(V(0, 0.57f, -0.2f), 0.35f, 0.022f, 20, 5);
            // Turbine housing.
            s.Push(V(-0.42f, 1.02f, 0.36f), V(0, 0, 90)).Paint(Steel, 0.7f, 0.7f).Lathe(V(0, -0.36f, 0), 16, 0.2f, 0, 0.3f, 0.05f, 0.31f, 0.3f, 0.26f, 0.36f, 0.26f, 0.62f, 0.12f, 0.7f, 0, 0.7f);
            s.Paint(Copper, 0.8f, 0.8f);
            for (int i = 0; i < 6; i++) s.Torus(V(0, 0.04f + i * 0.045f, 0), 0.268f, 0.018f, 16, 4);
            s.Pop();
            s.Paint(Steel, 0.7f, 0.7f).Can(0.55f, 0.92f, 0.5f, 0.11f, 0.5f, 12).Paint(Dark, 0.4f).Lathe(V(0.55f, 1.4f, 0.5f), 12, 0.13f, 0, 0.15f, 0.04f, 0.15f, 0.12f, 0.1f, 0.12f, 0.1f, 0.02f);
            s.Paint(Orange, 0.4f, 0.3f).Cable(0.05f, 4, V(0.2f, 1.0f, 0.4f), V(0.35f, 1.18f, 0.35f), V(0.62f, 1.05f, 0.1f), V(0.66f, 0.8f, -0.12f), V(0.6f, 0.75f, -0.3f));
            s.Paint(Red, 0.4f).Cable(0.03f, 4, V(-0.55f, 0.76f, -0.3f), V(-0.4f, 0.92f, -0.36f), V(-0.32f, 0.7f, -0.3f), V(-0.3f, 0.5f, -0.24f));
            // Control desk: dials, screen, lever.
            s.Paint(Hex(0xE9E2CC), 0.4f).Push(V(0.55f, 0.77f, -0.5f), V(-24, 0, 0)).Box(0, 0, 0, 0.44f, 0.05f, 0.36f, 0.015f).Glow(Hex(0x7CFF9E), 0.7f).Box(-0.08f, 0.03f, 0.07f, 0.2f, 0.01f, 0.13f, 0).Glow(Red, 0.8f, 1).Can(0.13f, 0.02f, 0.1f, 0.03f, 0.02f, 8).Glow(Gold, 0.8f).Can(0.13f, 0.02f, 0.02f, 0.03f, 0.02f, 8).Paint(Dark).Box(-0.12f, 0.03f, -0.1f, 0.03f, 0.03f, 0.1f, 0).Box(0, 0.03f, -0.1f, 0.03f, 0.03f, 0.1f, 0).Pop();
            s.Paint(White, 0.5f).Push(V(-0.55f, 0.48f, -0.775f)).Box(0, 0, 0, 0.36f, 0.2f, 0.01f, 0).Paint(Dark).Text("12KV", V(0, 0, -0.01f), 0.085f, 0.018f).Pop();
            s.Paint(Yellow, 0.4f).Push(V(0.55f, 0.42f, -0.775f)).Extrude(0.012f, 0, -0.15f, -0.12f, 0.15f, -0.12f, 0, 0.15f).Paint(Dark).Text("!", V(0.01f, -0.03f, -0.012f), 0.14f, 0.03f).Pop();
            s.Paint(Steel, 0.8f, 0.7f).Mirror(k => { s.Can(k * 0.72f, 0.94f, 0.7f, 0.05f, 0.06f, 8).Can(k * 0.72f, 0.94f, -0.02f, 0.05f, 0.06f, 8); });
            for (int i = 0; i < 5; i++) s.Paint(Dark, 0.3f).Box(0.42f + i * 0.09f, 0.945f, 0.15f, 0.045f, 0.02f, 0.24f, 0);
            Part core = Core("Core");
            core.at = V(0, 0.34f, -0.2f);
            p.parts.Add(core);
            return p;
        }

        /// <summary>A glowing brain cluster: the side that holds it for a moment gets the reward.</summary>
        public static Part Clutch()
        {
            var p = new Part("clutch");
            Sculpt s = p.s;
            for (int i = 0; i < 7; i++)
            {
                float a = i * 0.9f, r = i == 0 ? 0 : 0.17f + i % 2 * 0.05f;
                s.Glow(i % 2 == 0 ? Hex(0xFF7AC0) : Hex(0xC45CFF), 0.75f, 0.3f).Ball(V(Mathf.Cos(a) * r, 0.14f + (i == 0 ? 0.12f : 0), Mathf.Sin(a) * r), V(0.13f, 0.16f, 0.13f), 9, 7);
            }
            s.Paint(Hex(0x6A2A68), 0.7f);
            for (int i = 0; i < 6; i++) { float a = i * 1.047f + 0.3f; Vector3 d = V(Mathf.Cos(a), 0, Mathf.Sin(a)); s.Cable(0.035f, 3, d * 0.2f + Vector3.up * 0.16f, d * 0.34f + Vector3.up * 0.1f, d * 0.46f + V(0.04f, 0.02f, 0)); }
            s.Paint(Hex(0x4A1F4C), 0.8f).Ball(V(0, 0.01f, 0), V(0.36f, 0.035f, 0.36f), 14, 4);
            return p;
        }

        /// <summary>Wrench that flies up from repaired things.</summary>
        public static Part Wrench()
        {
            var p = new Part("wrench");
            Sculpt s = p.s;
            s.Paint(Red, 0.6f).Box(0, -0.02f, 0, 0.11f, 0.5f, 0.07f, 0.025f).Paint(Steel, 0.8f, 0.8f).Box(0, 0.26f, 0, 0.09f, 0.14f, 0.06f, 0.015f);
            // Open jaws on one end, a ring on the other.
            s.Box(0, 0.35f, 0, 0.26f, 0.1f, 0.08f, 0.02f).Mirror(k => s.Box(k * 0.1f, 0.44f, 0, 0.07f, 0.14f, 0.08f, 0.015f));
            s.Push(V(0, -0.36f, 0), V(90, 0, 0)).Torus(Vector3.zero, 0.095f, 0.035f, 14, 7).Pop();
            return p;
        }

        /// <summary>The cart the hero rides: rockets made of fire extinguishers.</summary>
        public static Part RocketCart()
        {
            var p = new Part("rocket_cart");
            Sculpt s = p.s;
            RetroStyle.Cart(s, Vector3.zero, 0, 1);
            s.Mirror(k =>
            {
                s.Paint(Red, 0.6f).Push(V(k * 0.34f, 0.5f, -0.12f), V(90, 0, 0)).Lathe(V(0, -0.34f, 0), 12, 0, 0, 0.1f, 0.02f, 0.11f, 0.1f, 0.11f, 0.52f, 0.05f, 0.62f, 0, 0.62f).Paint(Yellow, 0.4f).Lathe(V(0, -0.34f, 0), 12, 0.113f, 0.2f, 0.113f, 0.28f).Paint(Dark, 0.4f, 0.4f).Lathe(V(0, -0.46f, 0), 10, 0.1f, 0, 0.055f, 0.13f).Pop();
                Sculpt fire = p.Add(k < 0 ? "FireL" : "FireR", V(k * 0.34f, 0.5f, -0.58f)).s;
                fire.Glow(Hex(0xFF7A1F), 1.3f, 1).Tube(Vector3.zero, V(0, 0, -0.5f), 0.09f, 0.0f, 8).Glow(Hex(0xFFE27A), 1.6f, 1).Tube(V(0, 0, 0.01f), V(0, 0, -0.28f), 0.055f, 0, 8);
            });
            s.Paint(Steel, 0.8f, 0.7f).Wedge(V(0, 0.28f, 0.44f), new Vector2(0.6f, 0.08f), new Vector2(0.44f, 0.04f), 0.34f, new Vector2(0, 0.05f));
            for (int i = 0; i < 4; i++) s.Tube(V(-0.2f + i * 0.135f, 0.44f, 0.5f), V(-0.2f + i * 0.135f, 0.47f, 0.68f), 0.035f, 0.002f, 6);
            return p;
        }

        // ---- Towers

        static void Pallet(Sculpt s, int level)
        {
            s.Paint(Wood, 0.2f);
            for (int i = 0; i < 4; i++) s.Box(-0.33f + i * 0.22f, 0.135f, 0, 0.17f, 0.035f, 0.84f, 0.006f);
            s.Paint(Hex(0x7E4E28), 0.2f);
            for (int i = 0; i < 3; i++) s.Box(0, 0.06f, -0.34f + i * 0.34f, 0.84f, 0.115f, 0.1f, 0.008f);
            if (level < 2) return;
            // The armoured base of an upgraded tower.
            s.Paint(level > 2 ? Yellow : Iron, 0.5f, level > 2 ? 0.1f : 0.5f).Mirror(k => { s.Box(k * 0.41f, 0.12f, 0, 0.05f, 0.18f, 0.7f, 0.012f).Box(0, 0.12f, k * 0.41f, 0.7f, 0.18f, 0.05f, 0.012f); });
            s.Paint(Steel, 0.8f, 0.8f);
            for (int i = 0; i < 4; i++) s.Can((i % 2 - 0.5f) * 0.78f, 0.03f, (i / 2 - 0.5f) * 0.78f, 0.055f, 0.2f, 8);
        }

        public static Part Tower(TowerKind kind, int level)
        {
            var p = new Part(kind.ToString() + level);
            switch (kind)
            {
                case TowerKind.Nailgun: Nailgun(p, level); break;
                case TowerKind.Tesla: Microwave(p, level); break;
                case TowerKind.Spikes: Spikes(p, level); break;
                default: Freezer(p, level); break;
            }
            return p;
        }

        static void Nailgun(Part p, int level)
        {
            Pallet(p.s, level);
            p.s.Paint(Iron, 0.5f, 0.5f);
            for (int i = 0; i < 3; i++) { float a = i * 2.094f + 0.52f; p.s.Tube(V(Mathf.Cos(a) * 0.32f, 0.15f, Mathf.Sin(a) * 0.32f), V(0, 0.52f, 0), 0.032f, 0.026f, 7); }
            p.s.Paint(Steel, 0.8f, 0.7f).Can(0, 0.48f, 0, 0.09f, 0.08f, 12);
            Sculpt s = p.Add("Head", V(0, 0.64f, 0)).s;
            int guns = level == 1 ? 1 : level == 2 ? 2 : 3;
            for (int g = 0; g < guns; g++)
            {
                float x = guns == 1 ? 0 : guns == 2 ? (g - 0.5f) * 0.3f : (g - 1) * 0.29f, y = guns == 3 && g == 1 ? 0.18f : 0.02f;
                s.Push(V(x, y, 0));
                s.Paint(level == 3 ? Red : Orange, 0.55f).Box(0, 0.06f, 0.02f, 0.19f, 0.2f, 0.42f, 0.04f).Paint(Dark, 0.4f).Box(0, 0.06f, -0.2f, 0.16f, 0.16f, 0.06f, 0.015f).Box(0, 0.17f, 0.04f, 0.1f, 0.03f, 0.26f, 0.008f);
                s.Paint(Steel, 0.8f, 0.7f).Tube(V(0, 0.07f, 0.22f), V(0, 0.07f, 0.56f), 0.042f, 0.036f, 10).Paint(Dark, 0.5f, 0.5f).Tube(V(0, 0.07f, 0.52f), V(0, 0.07f, 0.6f), 0.056f, -1, 10);
                // Drum with the nails.
                s.Paint(Yellow, 0.5f).Tube(V(-0.06f, -0.07f, 0.14f), V(0.06f, -0.07f, 0.14f), 0.12f, -1, 12).Paint(Steel, 0.8f, 0.8f).Tube(V(-0.065f, -0.07f, 0.14f), V(0.065f, -0.07f, 0.14f), 0.05f, -1, 8);
                s.Pop();
            }
            s.Paint(Iron, 0.5f, 0.5f).Box(0, -0.07f, -0.02f, 0.2f + guns * 0.1f, 0.06f, 0.24f, 0.015f);
            if (level == 1) s.Paint(Tape).Box(0, 0.08f, 0.1f, 0.2f, 0.21f, 0.05f, 0.03f);
            if (level >= 2)
            {
                s.Paint(Hex(0x4F6B7A), 0.5f, 0.4f).Mirror(k => { s.Push(V(k * (guns == 3 ? 0.36f : 0.31f), 0.1f, 0.2f), V(0, k * 24, 0)).Box(0, 0, 0, 0.22f, 0.4f, 0.035f, 0.01f).Paint(Yellow).Box(0, 0.13f, 0.02f, 0.18f, 0.04f, 0.006f, 0).Paint(Hex(0x4F6B7A), 0.5f, 0.4f).Pop(); });
                s.Paint(Rubber).Cable(0.024f, 4, V(-0.16f, 0.05f, -0.22f), V(-0.24f, -0.12f, -0.34f), V(0, -0.24f, -0.3f), V(0.02f, -0.12f, -0.1f));
            }
            if (level == 3)
            {
                s.Paint(Dark, 0.4f).Box(0, 0.36f, -0.06f, 0.14f, 0.1f, 0.2f, 0.02f).Glow(Hex(0xFF4A35), 1.2f).Push(V(0, 0.36f, 0.045f), V(90, 0, 0)).Can(0, 0, 0, 0.035f, 0.015f, 8).Pop();
                s.Paint(Steel, 0.8f, 0.8f).Tube(V(0.12f, 0.3f, -0.1f), V(0.16f, 0.62f, -0.14f), 0.01f, 0.004f, 5).Glow(Red, 1.2f, 1).Ball(0.16f, 0.63f, -0.14f, 0.02f, 6, 5);
            }
        }

        static void Microwave(Part p, int level)
        {
            Pallet(p.s, level);
            CarBattery(p.s, V(level > 1 ? -0.2f : 0, 0.15f, 0.12f), 0.85f);
            if (level > 1) CarBattery(p.s, V(0.2f, 0.15f, -0.1f), 0.85f);
            p.s.Paint(Iron, 0.5f, 0.5f).Mirror(k => p.s.Stand(k * 0.32f, 0.15f, 0, 0.05f, 0.36f, 0.4f, 0.008f)).Box(0, 0.51f, 0, 0.72f, 0.04f, 0.46f, 0.01f);
            Sculpt s = p.Add("Head", V(0, 0.53f, 0)).s;
            s.Paint(level == 3 ? Hex(0x35384A) : Cream, 0.6f).Stand(0, 0, 0, 0.66f, 0.38f, 0.44f, 0.035f);
            s.Paint(Dark, 0.7f).Box(-0.09f, 0.2f, 0.225f, 0.42f, 0.28f, 0.02f, 0.01f);
            s.Glow(level == 3 ? Hex(0xC68BFF) : Cyan, 0.9f, 0.4f).Box(-0.09f, 0.2f, 0.237f, 0.32f, 0.19f, 0.006f, 0);
            s.Paint(Dark);
            for (int i = 0; i < 5; i++) s.Box(-0.21f + i * 0.06f, 0.2f, 0.242f, 0.008f, 0.19f, 0.004f, 0);
            s.Paint(Steel, 0.8f, 0.8f).Box(0.135f, 0.2f, 0.245f, 0.022f, 0.24f, 0.03f, 0.006f).Paint(Red, 0.5f).Box(0.235f, 0.28f, 0.225f, 0.09f, 0.045f, 0.012f, 0).Glow(Hex(0x7CFF9E), 0.8f).Box(0.235f, 0.33f, 0.225f, 0.1f, 0.035f, 0.01f, 0).Paint(Steel, 0.6f, 0.6f).Tube(V(0.235f, 0.17f, 0.22f), V(0.235f, 0.17f, 0.245f), 0.035f, -1, 10);
            // The coil grows with the level.
            float h = 0.16f + level * 0.08f;
            s.Paint(Hex(0xE8E2D0), 0.7f).Lathe(V(0, 0.38f, 0), 12, 0.13f, 0, 0.13f, 0.03f, 0.06f, 0.05f, 0.05f, h, 0, h);
            CoilOn(s, V(0, 0.42f, 0), V(0, 0.38f + h, 0), 0.075f + level * 0.006f, 3 + level * 2, Copper);
            s.Glow(level == 3 ? Hex(0xD9A8FF) : Hex(0xA9F1FF), 1.3f, 0.3f).Ball(0, 0.42f + h, 0, 0.075f + level * 0.018f, 12, 9);
            if (level >= 2)
            {
                s.Paint(Steel, 0.9f, 0.8f).Torus(V(0, 0.4f + h, 0), 0.19f, 0.024f, 16, 6);
                s.Mirror(k => { s.Paint(Copper, 0.8f, 0.8f).Tube(V(k * 0.24f, 0.38f, -0.1f), V(k * 0.24f, 0.6f, -0.1f), 0.022f, -1, 7).Glow(Hex(0xA9F1FF), 1.2f, 1).Ball(k * 0.24f, 0.63f, -0.1f, 0.045f, 8, 6); });
            }
            if (level == 3)
            {
                s.Paint(Steel, 0.9f, 0.8f).Torus(V(0, 0.28f + h, 0), 0.24f, 0.02f, 16, 6);
                s.Paint(Yellow, 0.4f).Mirror(k => s.Push(V(k * 0.34f, 0.19f, 0), V(0, 90, 0)).Extrude(0.012f, 0, -0.1f, -0.08f, 0.1f, -0.08f, 0, 0.1f).Pop());
                s.Mirror(k => s.Paint(Steel, 0.8f, 0.8f).Cable(0.02f, 3, V(k * 0.33f, 0.3f, 0.12f), V(k * 0.46f, 0.36f, 0.2f), V(k * 0.44f, 0.38f, 0.38f)).Glow(Hex(0xD9A8FF), 1.2f, 1).Ball(k * 0.44f, 0.38f, 0.4f, 0.035f, 7, 5));
            }
        }

        static void Spikes(Part p, int level)
        {
            // A floor grate from the storeroom. Blades wait under it and jump out.
            Sculpt b = p.s;
            b.Paint(Hex(0x262B35), 0.15f).Stand(0, 0, 0, 0.94f, 0.035f, 0.94f, 0.01f);
            b.Paint(level == 1 ? Wood : level == 2 ? Orange : Red, 0.4f, 0.1f).Mirror(k => b.Box(k * 0.44f, 0.05f, 0, 0.06f, 0.045f, 0.94f, 0.008f).Box(0, 0.05f, k * 0.44f, 0.82f, 0.045f, 0.06f, 0.008f));
            b.Paint(Dark, 0.4f);
            for (int i = 0; i < 4; i++) b.Box(0, 0.045f, -0.3f + i * 0.2f, 0.82f, 0.02f, 0.05f, 0.003f);
            Sculpt s = p.Add("Head", V(0, 0.04f, 0)).s;
            int side = level == 1 ? 3 : 4;
            float step = 0.7f / (side - 1), height = 0.14f + level * 0.035f;
            for (int x = 0; x < side; x++)
                for (int z = 0; z < side; z++)
                {
                    Vector3 at = V(-0.35f + x * step, 0, -0.35f + z * step);
                    s.Paint(White, 0.4f, 0.1f).Tube(at, at + V((x + z) % 2 * 0.03f - 0.015f, height, 0), 0.075f, 0.002f, 5);
                    s.Paint(level == 1 ? Yellow : level == 2 ? Orange : Red, 0.4f).Tube(at, at + V(0, 0.03f, 0), 0.095f, 0.08f, 5);
                }
        }

        static void Freezer(Part p, int level)
        {
            Pallet(p.s, level);
            p.s.Paint(Iron, 0.5f, 0.5f).Can(0, 0.15f, 0, 0.2f, 0.1f, 14);
            Sculpt s = p.Add("Head", V(0, 0.26f, 0)).s;
            Color body = level == 3 ? Hex(0x2E6FA8) : White;
            s.Paint(body, 0.7f).Stand(0, 0, -0.04f, 0.72f, 0.44f, 0.56f, 0.05f).Paint(Hex(0x4FB3D9), 0.5f).Stand(0, 0.08f, -0.04f, 0.735f, 0.1f, 0.575f, 0.01f);
            // Ice under a half open lid.
            s.Glow(Ice, 0.5f, 0.1f);
            for (int i = 0; i < 10; i++) s.Push(V(-0.26f + i % 5 * 0.13f, 0.45f, -0.16f + i / 5 * 0.22f), V(i * 37, i * 71, i * 53)).Box(0, 0, 0, 0.12f, 0.12f, 0.12f, 0.015f).Pop();
            s.Paint(body, 0.7f).Push(V(0, 0.47f, -0.32f), V(-52, 0, 0)).Box(0, 0.02f, 0.27f, 0.72f, 0.05f, 0.54f, 0.02f).Glow(Ice, 0.4f).Box(0, -0.008f, 0.27f, 0.6f, 0.01f, 0.42f, 0).Pop();
            // The fan blows the cold forward.
            int fans = level == 1 ? 1 : 2;
            for (int f = 0; f < fans; f++)
            {
                float x = fans == 1 ? 0 : (f - 0.5f) * 0.36f, r = fans == 1 ? 0.17f : 0.16f;
                s.Push(V(x, 0.24f, 0.25f), V(90, 0, 0)).Paint(Steel, 0.8f, 0.7f).Lathe(Vector3.zero, 16, r, 0, r + 0.025f, 0, r + 0.03f, 0.1f, r, 0.1f, r - 0.01f, 0.02f).Paint(Dark).Can(0, 0.01f, 0, r, 0.01f, 14).Glow(Hex(0x7FE6FF), 0.9f).Can(0, 0.04f, 0, 0.035f, 0.05f, 8);
                for (int k = 0; k < 5; k++) s.Push(V(0, 0.045f, 0), V(0, k * 72, 0)).Push(V(0, 0, r * 0.55f), V(0, 0, 28)).Box(0, 0, 0, 0.075f, 0.01f, r * 0.8f, 0).Pop().Pop();
                s.Pop();
            }
            if (level >= 2)
            {
                s.Mirror(k => s.Paint(Hex(0x7FB9D9), 0.6f, 0.4f).Lathe(V(k * 0.43f, 0.02f, -0.12f), 12, 0, 0, 0.085f, 0.01f, 0.085f, 0.36f, 0.04f, 0.43f, 0.025f, 0.5f, 0, 0.5f).Paint(Steel, 0.8f, 0.8f).Cable(0.016f, 3, V(k * 0.43f, 0.5f, -0.12f), V(k * 0.4f, 0.58f, 0), V(k * 0.33f, 0.42f, 0.1f)));
            }
            if (level == 3)
            {
                for (int i = 0; i < 7; i++) s.Glow(Ice, 0.7f, 0.1f).Push(V(-0.3f + i * 0.1f, 0.42f, -0.34f), V(-20 - i % 3 * 12, 0, (3 - i) * 9)).Lathe(Vector3.zero, 5, 0.055f, 0, 0.04f, 0.2f + i % 2 * 0.12f, 0, 0.32f + i % 2 * 0.14f).Pop();
                s.Paint(Dark, 0.4f).Tube(V(0, 0.5f, 0.12f), V(0, 0.5f, 0.42f), 0.07f, 0.1f, 12).Glow(Hex(0x7FE6FF), 1.2f, 0.4f).Tube(V(0, 0.5f, 0.41f), V(0, 0.5f, 0.425f), 0.08f, -1, 12);
            }
        }
    }
}
