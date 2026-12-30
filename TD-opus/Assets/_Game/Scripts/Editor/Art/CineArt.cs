using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static TD.Editor.ItemArt;
using static TD.Editor.StoreStyle;
using Random = System.Random;

namespace TD.Editor
{
    /// <summary>Props and tall walls that only the trailer needs. In a match the store has no roof, a low camera wants one.</summary>
    public static class CineArt
    {
        public const string Folder = "Cinema";
        static readonly Color Cream = Hex(0xF2E3BF), Mustard = Hex(0xE0A32E), Rust = Hex(0xD2602A), Brown = Hex(0x6B3F22), Avocado = Hex(0x7F8F3A), Teal = Hex(0x3F9C93), Ceiling = Hex(0x3B3A40), Beam = Hex(0x55525A), Gold = Hex(0xF0B93C), Maroon = Hex(0x7A1C28);

        public const float Height = 4.4f;

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        [MenuItem("TD/Trailer/Rebuild Props")]
        public static void Build()
        {
            TD.Presentation.ModelLibrary library = ArtBuilder.Library();
            var book = new ModelBook(library.world, library.glass);
            book.Save(Folder, "civil_man", CharacterArt.Civil(false));
            book.Save(Folder, "civil_woman", CharacterArt.Civil(true));
            foreach (KeyValuePair<string, Action<Part>> p in Props)
            {
                var part = new Part(p.Key);
                p.Value(part);
                book.Save(Folder, p.Key, part);
            }
            foreach (KeyValuePair<string, Action<Part>> p in CineStreetArt.Props)
            {
                var part = new Part(p.Key);
                p.Value(part);
                book.Save(Folder, p.Key, part);
            }
            foreach (char c in "DEASTOCKPLYZMBI") book.Save(Folder, "letter_" + c, Letter(c));
            book.Finish();
            Debug.Log("Trailer props: " + book.Vertices + " vertices");
        }

        static readonly Dictionary<string, Action<Part>> Props = new Dictionary<string, Action<Part>>
        {
            // ---- In hands: along +z like the weapons of the game
            ["hammer"] = p => p.s.Paint(Rust, 0.4f).Tube(V(0, 0, -0.12f), V(0, 0, 0.1f), 0.022f, 0.02f, 8).Paint(Wood, 0.2f).Tube(V(0, 0, 0.08f), V(0, 0, 0.3f), 0.016f, -1, 7)
                .Paint(Steel, 0.7f, 0.7f).Box(0, 0.01f, 0.32f, 0.05f, 0.12f, 0.055f, 0.012f).Tube(V(0, 0.06f, 0.32f), V(0, 0.115f, 0.32f), 0.032f, 0.036f, 10).Wedge(V(0, -0.14f, 0.32f), new Vector2(0.06f, 0.014f), new Vector2(0.045f, 0.045f), 0.1f),
            // Points forward. Pins the bat in S03.
            ["nail"] = p => p.s.Paint(Hex(0x555C66), 0.75f, 0.6f).Tube(V(0, 0, 0), V(0, 0, 0.36f), 0.02f, 0.018f, 8).Tube(V(0, 0, 0.36f), V(0, 0, 0.44f), 0.018f, 0.002f, 8).Tube(V(0, 0, -0.025f), V(0, 0, 0), 0.062f, 0.066f, 12),
            ["planks"] = p =>
            {
                for (int i = 0; i < 3; i++) p.s.Paint(i == 1 ? Pale : Wood, 0.15f).Push(V(i * 0.012f - 0.012f, i * 0.045f, i * 0.05f), V(0, i * 3 - 3, 0)).Box(0, 0, 0, 0.17f, 0.038f, 1.15f, 0.006f).Pop();
                p.s.Paint(Hex(0xE8D9A8), 0.1f).Box(0, 0.045f, 0.25f, 0.19f, 0.14f, 0.05f, 0.004f).Box(0, 0.045f, -0.25f, 0.19f, 0.14f, 0.05f, 0.004f);
            },
            ["nailer"] = p =>
            {
                Sculpt s = p.s;
                s.Paint(Orange, 0.55f).Box(0, 0.08f, 0.1f, 0.13f, 0.15f, 0.34f, 0.03f).Paint(ItemArt.Dark, 0.4f).Box(0, -0.04f, 0, 0.06f, 0.18f, 0.08f, 0.02f).Box(0, 0.08f, -0.08f, 0.11f, 0.12f, 0.05f, 0.012f);
                s.Paint(Steel, 0.8f, 0.7f).Tube(V(0, 0.09f, 0.26f), V(0, 0.09f, 0.48f), 0.03f, 0.026f, 9).Paint(ItemArt.Dark, 0.5f, 0.5f).Tube(V(0, 0.09f, 0.46f), V(0, 0.09f, 0.52f), 0.04f, -1, 9);
                s.Paint(Yellow, 0.5f).Tube(V(-0.045f, -0.02f, 0.18f), V(0.045f, -0.02f, 0.18f), 0.085f, -1, 12).Paint(Steel, 0.8f, 0.8f).Tube(V(-0.05f, -0.02f, 0.18f), V(0.05f, -0.02f, 0.18f), 0.034f, -1, 8);
            },
            // Lies flat: the title looks up, its top is at +z.
            ["diploma"] = p => p.s.Push(Vector3.zero, V(90, 0, 0)).Paint(Maroon, 0.45f).Box(0, 0, 0, 0.36f, 0.25f, 0.03f, 0.006f).Paint(Hex(0xF4ECD6), 0.1f).Box(0.004f, 0, 0, 0.358f, 0.238f, 0.02f, 0)
                .Paint(Gold, 0.7f, 0.5f).Text("ДИПЛОМ", V(0, -0.035f, -0.0165f), 0.05f, 0.0095f).Text("ИНЖЕНЕР", V(0, -0.088f, -0.0165f), 0.026f, 0.0052f)
                .Push(V(0, 0.058f, -0.016f), V(90, 0, 0)).Torus(Vector3.zero, 0.034f, 0.005f, 16, 5).Pop().Box(0, 0.058f, -0.016f, 0.03f, 0.03f, 0.004f, 0)
                .Box(0, 0.113f, -0.0155f, 0.33f, 0.004f, 0.002f, 0).Box(0, -0.113f, -0.0155f, 0.33f, 0.004f, 0.002f, 0).Mirror(k => p.s.Box(k * 0.165f, 0, -0.0155f, 0.004f, 0.23f, 0.002f, 0)).Pop(),
            ["gas"] = p => Gas(p.s, Vector3.zero),
            ["bag_paper"] = p =>
            {
                p.s.Paint(Hex(0xCFA56B), 0.05f).Box(0, -0.42f, 0, 0.26f, 0.32f, 0.15f, 0.004f).Paint(Hex(0x9C7444), 0.05f).Box(0, -0.27f, 0, 0.23f, 0.02f, 0.12f, 0).Torus(V(0, -0.2f, 0.05f), 0.055f, 0.007f, 10, 4);
                p.s.Paint(Avocado, 0.2f).Ball(-0.06f, -0.24f, 0, 0.05f, 8, 5).Paint(Pale, 0.2f).Tube(V(0.05f, -0.4f, 0), V(0.1f, -0.1f, 0.02f), 0.032f, 0.026f, 8);
                p.s.Push(V(0, -0.2f, 0), V(90, 0, 0)).Paint(Hex(0x9C7444), 0.05f).Torus(Vector3.zero, 0.07f, 0.008f, 12, 4).Pop();
            },
            ["bag_red"] = p => p.s.Paint(Red, 0.3f).Wedge(V(0, -0.5f, 0), new Vector2(0.3f, 0.14f), new Vector2(0.24f, 0.09f), 0.26f).Paint(Gold, 0.6f, 0.5f).Box(0, -0.3f, -0.055f, 0.05f, 0.04f, 0.02f, 0.004f).Push(V(0, -0.22f, 0), V(90, 0, 0)).Paint(Hex(0x8E1F1A), 0.3f).Torus(Vector3.zero, 0.09f, 0.011f, 14, 5).Pop(),
            ["can"] = p => p.s.Paint(Steel, 0.7f, 0.7f).Can(0, 0, 0, 0.045f, 0.13f, 10).Paint(Red, 0.3f).Can(0, 0.018f, 0, 0.047f, 0.094f, 10),
            ["cart"] = p => RetroStyle.Cart(p.s, Vector3.zero, 0, 1.15f),
            ["cart_gas"] = GasCart,
            // Open cage where the hero finds the bottles.
            ["gas_cage"] = p =>
            {
                Sculpt s = p.s;
                s.Paint(Iron, 0.4f, 0.4f).Box(0, 0.04f, 0, 1.3f, 0.06f, 0.5f, 0.008f).Mirror(k => { foreach (float z in new[] { -0.23f, 0.23f }) s.Box(k * 0.63f, 0.55f, z, 0.04f, 1.1f, 0.04f, 0); });
                foreach (float y in new[] { 0.5f, 1.08f }) s.Box(0, y, 0.23f, 1.3f, 0.035f, 0.035f, 0).Mirror(k => s.Box(k * 0.63f, y, 0, 0.035f, 0.035f, 0.5f, 0));
                for (int i = 0; i < 9; i++) s.Box(-0.56f + i * 0.14f, 0.55f, 0.23f, 0.014f, 1.06f, 0.014f, 0);
                for (int i = 0; i < 3; i++) Gas(s, V(-0.4f + i * 0.4f, 0.07f, 0));
                s.Paint(Yellow, 0.3f).Box(0, 1.2f, 0.23f, 1.1f, 0.24f, 0.03f, 0.006f).Paint(ItemArt.Dark).Text("GAS", V(0, 1.2f, 0.21f), 0.15f, 0.03f);
                s.Ground(0.4f, 0.25f);
            },
            // Rolls out of the blast.
            ["wheel"] = p => p.s.Paint(ItemArt.Dark, 0.3f).Tube(V(-0.03f, 0, 0), V(0.03f, 0, 0), 0.09f, -1, 14).Paint(Steel, 0.7f, 0.7f).Tube(V(-0.034f, 0, 0), V(0.034f, 0, 0), 0.045f, -1, 10),
            // A good idea.
            ["bulb"] = p => p.s.Glow(Hex(0xFFE27A), 1.6f, 0.1f).Ball(0, 0.2f, 0, 0.13f, 12, 8).Tube(V(0, 0.04f, 0), V(0, 0.12f, 0), 0.06f, 0.095f, 12).Paint(Steel, 0.8f, 0.8f).Tube(V(0, -0.05f, 0), V(0, 0.05f, 0), 0.055f, 0.06f, 10).Torus(V(0, 0.02f, 0), 0.06f, 0.008f, 12, 4).Torus(V(0, -0.015f, 0), 0.058f, 0.008f, 12, 4).Paint(ItemArt.Dark, 0.4f).Tube(V(0, -0.08f, 0), V(0, -0.05f, 0), 0.025f, 0.05f, 8),
            ["orange"] = p => p.s.Paint(Hex(0xF08A1E), 0.3f).Ball(0, 0, 0, 0.055f, 9, 6).Paint(Avocado, 0.2f).Box(0, 0.055f, 0, 0.03f, 0.01f, 0.02f, 0),
            ["bread"] = p => p.s.Paint(Hex(0xD9A152), 0.15f).Tube(V(0, 0, -0.24f), V(0, 0, 0.24f), 0.042f, 0.036f, 8).Paint(Pale, 0.1f).Box(0, 0.038f, -0.12f, 0.05f, 0.012f, 0.025f, 0).Box(0, 0.038f, 0, 0.05f, 0.012f, 0.025f, 0).Box(0, 0.036f, 0.12f, 0.05f, 0.012f, 0.025f, 0),
            // Three of them stand under the turret, the fourth is lost.
            ["foot"] = p => p.s.Paint(Wood, 0.2f).Box(0, 0.03f, 0, 0.12f, 0.06f, 0.12f, 0.006f),
            ["tape"] = p => p.s.Paint(ItemArt.Dark, 0.3f).Push(Vector3.zero, V(0, 0, 90)).Torus(Vector3.zero, 0.055f, 0.028f, 16, 6).Pop(),

            // ---- Furniture
            ["table"] = p =>
            {
                Sculpt s = p.s;
                s.Paint(Wood, 0.25f);
                for (int i = 0; i < 5; i++) s.Paint(i % 2 == 0 ? Wood : Hex(0xB97B44), 0.25f).Box(0, 0.88f, -0.4f + i * 0.2f, 2.4f, 0.07f, 0.192f, 0.008f);
                s.Paint(Rust, 0.4f).Mirror(k => { s.Box(k * 1.05f, 0.43f, -0.38f, 0.09f, 0.86f, 0.09f, 0.01f).Box(k * 1.05f, 0.43f, 0.38f, 0.09f, 0.86f, 0.09f, 0.01f).Box(k * 1.05f, 0.24f, 0, 0.06f, 0.06f, 0.7f, 0); });
                s.Box(0, 0.8f, -0.42f, 2.1f, 0.09f, 0.05f, 0.006f).Box(0, 0.8f, 0.42f, 2.1f, 0.09f, 0.05f, 0.006f).Paint(Hex(0x8C5C31), 0.2f).Box(0, 0.26f, 0, 2.1f, 0.04f, 0.7f, 0.004f);
                // A blue print, a jar of nails, a vice.
                s.Paint(Hex(0x2F6FB0), 0.1f).Push(V(-0.75f, 0.918f, -0.12f), V(0, 12, 0)).Box(0, 0, 0, 0.55f, 0.006f, 0.4f, 0).Paint(White).Push(V(0, 0.005f, 0), V(90, 0, 0)).Box(0, 0.08f, 0, 0.3f, 0.008f, 0.001f, 0).Box(0, -0.08f, 0, 0.3f, 0.008f, 0.001f, 0).Box(-0.15f, 0, 0, 0.008f, 0.16f, 0.001f, 0).Box(0.15f, 0, 0, 0.008f, 0.16f, 0.001f, 0).Text("TD", V(0, 0, -0.001f), 0.08f, 0.01f).Pop().Pop();
                s.Paint(Teal, 0.4f).Can(0.95f, 0.915f, 0.24f, 0.07f, 0.13f, 10).Paint(Steel, 0.7f, 0.7f);
                for (int i = 0; i < 7; i++) { float a = i * 0.9f; s.Tube(V(0.95f + Mathf.Cos(a) * 0.03f, 1f, 0.24f + Mathf.Sin(a) * 0.03f), V(0.95f + Mathf.Cos(a) * 0.07f, 1.13f, 0.24f + Mathf.Sin(a) * 0.07f), 0.006f, -1, 4); }
                s.Paint(Iron, 0.5f, 0.5f).Box(-1.02f, 0.97f, 0.25f, 0.16f, 0.12f, 0.2f, 0.015f).Box(-1.02f, 1.05f, 0.31f, 0.2f, 0.1f, 0.05f, 0.01f).Box(-1.02f, 1.05f, 0.19f, 0.2f, 0.1f, 0.05f, 0.01f).Tube(V(-1.15f, 1.0f, 0.12f), V(-0.89f, 1.0f, 0.12f), 0.011f, -1, 6);
                s.Ground(0.6f, 0.3f);
            },
            ["rack"] = Rack,

            // ---- Walls of the store. A piece is 4 m wide, the store side looks to -z.
            ["wall"] = p => Wall(p.s, 4),
            ["wall_poster"] = p =>
            {
                Wall(p.s, 4);
                p.s.Paint(Brown, 0.3f).Box(0, 2.5f, -0.12f, 2.6f, 0.9f, 0.05f, 0.01f).Paint(Mustard, 0.2f).Box(0, 2.5f, -0.15f, 2.46f, 0.76f, 0.02f, 0).Paint(Maroon).Text("SALE -50%", V(0, 2.5f, -0.165f), 0.27f, 0.055f);
            },
            ["ceiling"] = p =>
            {
                p.s.Paint(Ceiling, 0.05f).Box(0, Height + 0.06f, 0, 4, 0.12f, 4, 0);
                Beams(p.s);
            },
            // A square hole with a grid: the sun comes in here.
            ["skylight"] = p =>
            {
                p.s.Paint(Ceiling, 0.05f).Box(-1.65f, Height + 0.06f, 0, 0.7f, 0.12f, 4, 0).Box(1.65f, Height + 0.06f, 0, 0.7f, 0.12f, 4, 0).Box(0, Height + 0.06f, -1.65f, 2.6f, 0.12f, 0.7f, 0).Box(0, Height + 0.06f, 1.65f, 2.6f, 0.12f, 0.7f, 0);
                p.s.Paint(Cream, 0.3f).Mirror(k => p.s.Box(k * 1.3f, Height + 0.1f, 0, 0.08f, 0.3f, 2.68f, 0).Box(0, Height + 0.1f, k * 1.3f, 2.68f, 0.3f, 0.08f, 0));
                p.s.Box(0, Height + 0.16f, 0, 0.05f, 0.05f, 2.6f, 0).Box(0, Height + 0.16f, 0, 2.6f, 0.05f, 0.05f, 0);
                Beams(p.s);
            },
            ["lamp"] = p =>
            {
                p.shadows = false;
                p.s.Paint(Beam, 0.3f).Box(0, 3.86f, 0, 0.3f, 0.07f, 2.6f, 0.01f).Glow(Hex(0xFFF0CC), 1.25f, 0.12f).Mirror(k => p.s.Box(k * 0.07f, 3.81f, 0, 0.055f, 0.05f, 2.46f, 0.01f)).Paint(Beam, 0.3f).Box(0, 4.15f, 1, 0.015f, 0.55f, 0.015f, 0).Box(0, 4.15f, -1, 0.015f, 0.55f, 0.015f, 0);
            },
            ["pillar"] = p => p.s.Paint(Cream, 0.1f).Box(0, Height * 0.5f, 0, 0.5f, Height, 0.5f, 0.02f).Paint(Rust, 0.3f).Box(0, 0.6f, 0, 0.53f, 1.2f, 0.53f, 0.02f).Paint(Mustard, 0.3f).Box(0, 1.25f, 0, 0.54f, 0.1f, 0.54f, 0.01f),

            // ---- The front: from x -2 to 2, the street side looks to -z, the store is behind it
            ["door_frame"] = p =>
            {
                Sculpt s = p.s;
                s.Paint(Brown, 0.4f).Mirror(k => s.Box(k * 1.62f, 1.4f, 0, 0.24f, 2.8f, 0.34f, 0.02f)).Box(0, 2.76f, 0, 3.48f, 0.2f, 0.34f, 0.02f);
                s.Paint(Cream, 0.1f).Box(0, 3.6f, 0, 4, 1.6f, 0.3f, 0).Mirror(k => s.Box(k * 1.87f, 1.4f, 0, 0.26f, 2.8f, 0.3f, 0));
                s.Paint(Hex(0x6E655A), 0.1f).Box(0, 0.012f, 0, 3, 0.024f, 0.5f, 0);
                // Mat inside.
                s.Paint(Rust, 0.05f).Box(0, 0.014f, 1.2f, 2.2f, 0.022f, 1.2f, 0.005f);
            },
            // Hinge at x 0, the leaf goes to +x.
            ["door_leaf"] = p =>
            {
                Sculpt s = p.s;
                s.Paint(Rust, 0.5f).Box(0.06f, 1.32f, 0, 0.11f, 2.62f, 0.07f, 0.012f).Box(1.42f, 1.32f, 0, 0.11f, 2.62f, 0.07f, 0.012f).Box(0.74f, 2.57f, 0, 1.36f, 0.12f, 0.07f, 0.01f).Box(0.74f, 0.16f, 0, 1.36f, 0.3f, 0.07f, 0.01f).Box(0.74f, 1.1f, 0, 1.36f, 0.07f, 0.06f, 0.008f);
                s.Paint(Steel, 0.8f, 0.8f).Tube(V(1.3f, 0.85f, -0.09f), V(1.3f, 1.55f, -0.09f), 0.022f, -1, 8).Tube(V(1.3f, 0.85f, 0.09f), V(1.3f, 1.55f, 0.09f), 0.022f, -1, 8);
                s.Glass(Hex(0xBFE8F0), 0.16f).Box(0.74f, 0.69f, 0, 1.28f, 0.76f, 0.012f, 0).Box(0.74f, 1.82f, 0, 1.28f, 1.38f, 0.012f, 0);
            },
            ["window"] = p =>
            {
                Sculpt s = p.s;
                s.Paint(Cream, 0.1f).Box(0, 0.3f, 0, 4, 0.6f, 0.3f, 0).Box(0, 3.6f, 0, 4, 1.6f, 0.3f, 0).Paint(Teal, 0.2f).Box(0, 0.3f, -0.16f, 4, 0.5f, 0.04f, 0.01f);
                s.Paint(Brown, 0.4f).Mirror(k => s.Box(k * 1.92f, 1.7f, 0, 0.16f, 2.2f, 0.32f, 0.01f)).Box(0, 0.64f, 0, 4, 0.1f, 0.4f, 0.01f).Box(0, 2.76f, 0, 4, 0.1f, 0.34f, 0.01f).Box(0, 1.7f, 0, 0.09f, 2.1f, 0.16f, 0.01f);
                s.Glass(Hex(0xBFE8F0), 0.16f).Box(0, 1.7f, 0, 3.7f, 2.1f, 0.012f, 0);
            },
            ["awning"] = p =>
            {
                for (int i = 0; i < 8; i++)
                {
                    p.s.Paint(i % 2 == 0 ? Hex(0xF4B928) : Hex(0xF8F1DF), 0.1f).Push(V(-1.75f + i * 0.5f, 2.95f, -0.75f), V(-24, 0, 0)).Box(0, 0, 0, 0.5f, 0.05f, 1.4f, 0).Pop();
                    p.s.Push(V(-1.75f + i * 0.5f, 2.6f, -1.4f)).Extrude(0.03f, 0, -0.25f, 0.08f, 0.25f, 0.08f, 0.25f, -0.08f, 0, -0.18f, -0.25f, -0.08f).Pop();
                }
            },
            ["sign"] = Sign,
            ["crate"] = p =>
            {
                Sculpt s = p.s;
                s.Paint(Wood, 0.15f).Box(0, 0.35f, 0, 0.86f, 0.66f, 0.66f, 0).Paint(Pale, 0.15f);
                foreach (float y in new[] { 0.06f, 0.35f, 0.64f }) s.Box(0, y, 0, 0.92f, 0.11f, 0.72f, 0.008f);
                s.Mirror(k => s.Box(k * 0.42f, 0.35f, -0.35f, 0.1f, 0.7f, 0.04f, 0.006f).Box(k * 0.42f, 0.35f, 0.35f, 0.1f, 0.7f, 0.04f, 0.006f));
                s.Ground(0.6f, 0.3f);
            }
        };

        static void Beams(Sculpt s)
        {
            s.Paint(Beam, 0.2f, 0.2f).Box(0, Height - 0.1f, -1.9f, 4, 0.2f, 0.12f, 0).Box(0, Height - 0.34f, -1.9f, 4, 0.06f, 0.1f, 0);
            for (int i = 0; i < 4; i++) s.Tube(V(-2 + i, Height - 0.12f, -1.9f), V(-1.5f + i, Height - 0.34f, -1.9f), 0.02f, -1, 5).Tube(V(-1.5f + i, Height - 0.34f, -1.9f), V(-1 + i, Height - 0.12f, -1.9f), 0.02f, -1, 5);
            s.Paint(Hex(0x8B5A3C), 0.3f).Tube(V(1.5f, Height - 0.2f, -2), V(1.5f, Height - 0.2f, 2), 0.05f, -1, 8);
        }

        static void Wall(Sculpt s, float w)
        {
            s.Paint(Cream, 0.05f).Box(0, Height * 0.5f, 0, w, Height, 0.2f, 0);
            s.Paint(Brown, 0.2f).Box(0, 0.12f, -0.12f, w, 0.24f, 0.05f, 0);
            s.Paint(Avocado, 0.2f).Box(0, 2.98f, -0.11f, w, 0.16f, 0.03f, 0).Paint(Rust, 0.2f).Box(0, 3.2f, -0.115f, w, 0.22f, 0.03f, 0).Paint(Mustard, 0.2f).Box(0, 3.38f, -0.11f, w, 0.08f, 0.03f, 0);
        }

        /// <summary>Tool wall, 3 m: hooks full of tools above, boxes below. Free hooks are left for what the hero takes.</summary>
        static void Rack(Part p)
        {
            Sculpt s = p.s;
            var r = new Random(7);
            float F(float a, float b) => a + (float)r.NextDouble() * (b - a);
            s.Paint(Rust, 0.4f).Mirror(k => s.Box(k * 1.46f, 1.2f, 0, 0.09f, 2.4f, 0.5f, 0.012f)).Box(0, 2.36f, 0, 2.9f, 0.1f, 0.5f, 0.01f).Box(0, 0.08f, 0, 2.9f, 0.16f, 0.6f, 0.01f);
            s.Paint(Hex(0xE8D7AE), 0.1f).Box(0, 1.6f, 0.06f, 2.86f, 1.42f, 0.05f, 0);
            s.Paint(Hex(0xB9A67B), 0.1f);
            for (int i = 0; i < 17; i++) for (int j = 0; j < 8; j++) s.Box(-1.28f + i * 0.16f, 1.02f + j * 0.16f, 0.03f, 0.022f, 0.022f, 0.012f, 0);
            s.Paint(Rust, 0.4f).Box(0, 0.84f, -0.06f, 2.86f, 0.06f, 0.56f, 0.008f).Box(0, 0.45f, -0.06f, 2.86f, 0.05f, 0.56f, 0.008f);
            Color[] paint = { Red, Yellow, Teal, Orange, Avocado, Hex(0x3E6FA8) };
            // Boxes and tins on the low shelves.
            for (int row = 0; row < 3; row++)
            {
                float y = row == 0 ? 0.16f : row == 1 ? 0.475f : 0.87f;
                for (float x = -1.34f; x < 1.2f;)
                {
                    float w = F(0.14f, 0.3f), h = row == 2 ? F(0.08f, 0.13f) : F(0.16f, 0.27f);
                    Color c = paint[r.Next(paint.Length)];
                    if (r.Next(3) == 0) s.Paint(Steel, 0.6f, 0.6f).Can(x + w * 0.5f, y, -0.16f, Mathf.Min(w * 0.45f, 0.1f), h, 10).Paint(c, 0.3f).Can(x + w * 0.5f, y + h * 0.18f, -0.16f, Mathf.Min(w * 0.45f, 0.1f) + 0.004f, h * 0.6f, 10);
                    else s.Paint(c, 0.25f).Stand(x + w * 0.5f, y, -0.12f, w - 0.02f, h, 0.32f, 0.008f).Paint(Cream).Stand(x + w * 0.5f, y + h * 0.3f, -0.284f, w * 0.6f, h * 0.36f, 0.006f);
                    x += w;
                }
            }
            // Tools on the hooks.
            for (int i = 0; i < 9; i++)
            {
                float x = -1.24f + i * 0.31f;
                s.Paint(Steel, 0.7f, 0.7f).Tube(V(x, 2.08f, 0.04f), V(x, 2.1f, -0.1f), 0.01f, -1, 5);
                // Two hooks are free: the hero takes his things from there.
                if (i == 1 || i == 4) continue;
                s.Push(V(x, 2.05f, -0.04f), V(0, 0, F(-4, 4)));
                switch ((i * 5 + 2) % 6)
                {
                    case 0: s.Paint(Red, 0.4f).Box(0, -0.12f, 0, 0.05f, 0.26f, 0.035f, 0.012f).Paint(Steel, 0.7f, 0.7f).Tube(V(0, -0.24f, 0), V(0, -0.52f, 0), 0.012f, 0.008f, 6); break;
                    case 1: s.Paint(Wood, 0.2f).Box(0, -0.06f, 0, 0.13f, 0.16f, 0.035f, 0.02f).Paint(Steel, 0.8f, 0.8f).Extrude(0.012f, 0, -0.07f, -0.12f, 0.07f, -0.12f, 0.03f, -0.66f, -0.06f, -0.66f); break;
                    case 2: s.Paint(Steel, 0.8f, 0.8f).Box(0, -0.26f, 0, 0.045f, 0.4f, 0.025f, 0.008f).Box(0, -0.06f, 0, 0.13f, 0.07f, 0.03f, 0.01f).Mirror(k => s.Box(k * 0.045f, 0, 0, 0.035f, 0.07f, 0.03f, 0.006f)).Box(0, -0.48f, 0, 0.1f, 0.07f, 0.03f, 0.02f); break;
                    case 3: s.Paint(Yellow, 0.4f).Box(0, -0.32f, 0, 0.09f, 0.6f, 0.04f, 0.01f).Glow(Hex(0x9BE070), 0.4f).Box(0, -0.3f, -0.022f, 0.05f, 0.05f, 0.006f, 0); break;
                    case 4: s.Paint(Orange, 0.4f).Tube(V(0, -0.02f, 0), V(0, -0.5f, 0), 0.02f, -1, 7).Paint(Steel, 0.7f, 0.7f).Box(0, -0.02f, 0, 0.22f, 0.07f, 0.06f, 0.012f); break;
                    default: s.Paint(Rubber, 0.2f).Push(V(0, -0.2f, 0), V(90, 0, 0)).Torus(Vector3.zero, 0.15f, 0.028f, 16, 6).Torus(V(0, 0.05f, 0), 0.13f, 0.026f, 16, 6).Pop(); break;
                }
                s.Pop();
            }
            s.Paint(Brown, 0.3f).Box(0, 2.62f, -0.12f, 1.7f, 0.42f, 0.06f, 0.012f).Paint(Mustard).Text("TOOLS", V(0, 2.62f, -0.155f), 0.27f, 0.05f);
            s.Ground(0.5f, 0.25f);
        }

        /// <summary>Red bottle that stands on y, 0.72 high.</summary>
        static void Gas(Sculpt s, Vector3 at)
        {
            s.Push(at).Paint(Red, 0.5f).Lathe(Vector3.zero, 16, 0.1f, 0, 0.15f, 0.03f, 0.155f, 0.06f, 0.155f, 0.5f, 0.13f, 0.57f, 0.06f, 0.61f, 0.05f, 0.64f);
            s.Paint(Hex(0x9A1F1A), 0.4f).Lathe(Vector3.zero, 16, 0.158f, 0.3f, 0.16f, 0.32f, 0.158f, 0.34f).Paint(Hex(0xF8F1DF), 0.2f);
            // The letters bend around the bottle.
            for (int i = -1; i <= 1; i++) s.Push(Vector3.zero, V(0, -i * 40, 0)).Text(i < 0 ? "G" : i == 0 ? "A" : "S", V(0, 0.2f, -0.158f), 0.12f, 0.024f).Pop();
            s.Paint(Brass, 0.7f, 0.7f).Can(0, 0.62f, 0, 0.032f, 0.09f, 8).Tube(V(0, 0.67f, 0), V(0, 0.67f, -0.09f), 0.018f, -1, 7).Paint(Steel, 0.7f, 0.7f).Push(V(0, 0.73f, 0)).Torus(Vector3.zero, 0.045f, 0.011f, 12, 5).Pop();
            s.Paint(Steel, 0.6f, 0.6f).Mirror(k => s.Box(k * 0.09f, 0.66f, 0.02f, 0.014f, 0.14f, 0.05f, 0)).Pop();
        }

        /// <summary>What the hero builds from a cart and two gas bottles. They hang low beside the wheels: valves look back, nails look forward.</summary>
        static void GasCart(Part p)
        {
            Sculpt s = p.s;
            RetroStyle.Cart(s, Vector3.zero, 0, 1.15f);
            s.Mirror(k =>
            {
                float x = k * 0.43f, y = 0.27f;
                s.Push(V(x, y, 0.46f), V(-90, 0, 0), 1.25f).Push(Vector3.zero, V(0, k * -90, 0));
                Gas(s, Vector3.zero);
                s.Pop().Pop();
                foreach (float z in new[] { 0.28f, -0.1f })
                    s.Paint(Tape, 0.3f).Push(V(x, y, z), V(90, 0, 0)).Torus(Vector3.zero, 0.2f, 0.026f, 18, 5).Pop().Box(k * 0.27f, y + 0.14f, z, 0.2f, 0.07f, 0.07f, 0.01f);
                s.Paint(ItemArt.Dark, 0.4f, 0.4f).Push(V(x, y, -0.44f), V(-90, 0, 0)).Lathe(Vector3.zero, 12, 0.05f, 0, 0.13f, 0.15f, 0.115f, 0.15f).Pop();
                Sculpt fire = p.Add(k < 0 ? "FireL" : "FireR", V(x, y, -0.58f)).s;
                fire.Glow(Hex(0xFF7A1F), 1.3f, 0.5f).Tube(Vector3.zero, V(0, 0, -1.05f), 0.12f, 0, 10).Glow(Hex(0xFFE27A), 1.7f, 0.5f).Tube(V(0, 0, 0.01f), V(0, 0, -0.55f), 0.07f, 0, 10);
            });
            // A ram of two planks, and a board for the rider.
            s.Paint(Wood, 0.15f).Push(V(0, 0.4f, 0.56f), V(-8, 0, 0)).Box(0, 0.13f, 0, 0.92f, 0.16f, 0.05f, 0.006f).Paint(Pale, 0.15f).Box(0, -0.07f, 0.01f, 1, 0.16f, 0.05f, 0.006f).Pop();
            s.Paint(Steel, 0.8f, 0.7f);
            for (int i = 0; i < 6; i++) s.Tube(V(-0.4f + i * 0.16f, i % 2 == 0 ? 0.53f : 0.33f, 0.56f), V(-0.4f + i * 0.16f, i % 2 == 0 ? 0.56f : 0.34f, 0.78f), 0.022f, 0.001f, 6);
            s.Paint(Wood, 0.2f).Box(0, 0.17f, -0.62f, 0.5f, 0.04f, 0.4f, 0.006f).Paint(Steel, 0.6f, 0.6f).Mirror(k => s.Box(k * 0.2f, 0.14f, -0.5f, 0.03f, 0.03f, 0.5f, 0));
        }

        /// <summary>Yellow board with crossed hammers over a basket. 3.4 m wide, looks to -z.</summary>
        static void Sign(Part p)
        {
            Sculpt s = p.s;
            s.Paint(Brown, 0.4f).Box(0, 0, 0, 3.5f, 1.3f, 0.16f, 0.05f).Paint(Hex(0xF4B928), 0.4f).Box(0, 0, -0.05f, 3.3f, 1.1f, 0.12f, 0.04f);
            s.Paint(Brown, 0.3f).Text("DIY", V(-0.98f, 0, -0.118f), 0.44f, 0.1f).Text("24H", V(0.98f, 0, -0.118f), 0.44f, 0.1f);
            for (int k = -1; k <= 1; k += 2)
            {
                s.Push(V(0, 0.08f, -0.14f - (k + 1) * 0.02f), V(0, 0, k * 42)).Paint(Wood, 0.2f).Box(0, -0.05f, 0, 0.075f, 0.74f, 0.05f, 0.01f).Paint(Iron, 0.6f, 0.5f).Box(0, 0.34f, 0, 0.34f, 0.15f, 0.08f, 0.02f).Pop();
            }
            s.Paint(Red, 0.4f).Push(V(0, -0.3f, -0.2f)).Extrude(0.05f, 0.01f, -0.36f, 0.1f, 0.36f, 0.1f, 0.26f, -0.15f, -0.26f, -0.15f).Pop();
            for (int i = 0; i < 14; i++) s.Mirror(k => s.Glow(Hex(0xFFD070), 1.2f, 0.6f).Ball(-1.6f + i * 0.246f, k * 0.58f, -0.12f, 0.035f, 6, 4));
        }

        /// <summary>Block letter of the logo, 1 m high, looks to -z. Cream face, dark back.</summary>
        static Part Letter(char c)
        {
            var p = new Part("letter_" + c);
            Sculpt s = p.s;
            void Strokes(float width, float depth, float z, float bevel)
            {
                foreach (Vector2[] line in StrokeFont.Glyph(c))
                    for (int i = 0; i < line.Length - 1; i++)
                    {
                        Vector2 a = (line[i] - new Vector2(2, 3)) * 0.152f, b = (line[i + 1] - new Vector2(2, 3)) * 0.152f, d = b - a;
                        s.Push(V((a.x + b.x) * 0.5f, (a.y + b.y) * 0.5f, z), V(0, 0, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg)).Box(0, 0, 0, d.magnitude + width * 0.72f, width, depth, bevel).Pop();
                    }
            }
            s.Paint(Hex(0x1C1518), 0.3f);
            Strokes(0.27f, 0.2f, 0.08f, 0.02f);
            s.Paint(Rust, 0.4f);
            Strokes(0.215f, 0.2f, 0, 0.02f);
            s.Glow(Hex(0xFFE7B8), 0.16f);
            Strokes(0.165f, 0.05f, -0.1f, 0.012f);
            return p;
        }
    }
}
