using System;
using System.Collections.Generic;
using TD.Entities;
using UnityEngine;
using static TD.Editor.ItemArt;
using static TD.Editor.StoreStyle;

namespace TD.Editor
{
    /// <summary>
    /// The hero, five zombies and what they wear. Everyone shares one skeleton of 15 bones, looks along +z and hangs the arms down.
    /// Clothes and mutations are parts named after the bone they sit on, so the game can put them on and tear them off.
    /// </summary>
    public static partial class CharacterArt
    {
        const int Hips = 0, Spine = 1, Head = 2, ArmL = 3, ForeL = 4, HandL = 5, LegL = 9, ShinL = 10, FootL = 11, SideStep = 3;

        static readonly Color Reflect = Hex(0xF5F1C8);

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        static Sculpt.Ring R(float x, float y, float z, float rx, float rz, int bone, int other = 0, float blend = 0, Color? c = null) => new Sculpt.Ring(x, y, z, rx, rz, bone, other, blend, c);

        /// <summary>Bone of the left side or its pair on the right.</summary>
        static int Bone(int left, float k) => k < 0 ? left : left + SideStep;

        // ---- Zombies

        /// <summary>The bodies are ready models from Tools/Models. Their sources are in trailer/horde-review. Import them again with TD/Rebuild Art/Zombies.</summary>
        public static Part Zombie(ZombieType type)
        {
            switch (type)
            {
                case ZombieType.Walking: return Import("walker", "walking");
                case ZombieType.Runner: return Import("runner", "runner", Hex(0xFFA608));
                case ZombieType.Tank: return Import("heavy", "tank");
                case ZombieType.Special: return Import("electrician", "special");
                default: return Import("boss", "boss");
            }
        }

        static Part Import(string file, string name, Color? light = null)
        {
            Part p = Glb.Load("Tools/Models/" + file + ".glb", name, light);
            p.skin.Ground(0.45f, 0.18f);
            return p;
        }

        static Color Gold() => Hex(0xF5B92E);

        /// <summary>Mutations by the id of their data. Each fits its own zombie. "Plate" parts disappear when a magnet tears them off.</summary>
        public static readonly Dictionary<string, Func<Part>> Mutations = new Dictionary<string, Func<Part>>
        {
            ["riot_walker"] = () => Wear("riot_walker", p => RiotShieldFront(p.Add("Spine", V(0, -0.02f, 0.48f)).s)),
            ["helmet_walker"] = () => Wear("helmet_walker", p => HardHat(p.Add("Head", V(0, 0.22f, 0.16f)).s, Vector3.zero, 0.2f)),
            ["toxic_walker"] = () => Wear("toxic_walker", p =>
            {
                Sculpt s = p.Add("Spine", V(0, 0.04f, -0.27f)).s;
                ToxicCan(s, V(0, -0.05f, 0), 0.8f);
                s.Paint(Rubber).Cable(0.022f, 4, V(0.1f, 0.38f, 0), V(0.2f, 0.52f, 0.08f), V(0.22f, 0.48f, 0.4f), V(0.08f, 0.36f, 0.56f));
                Sculpt h = p.Add("Head", V(0, -0.02f, 0.15f)).s;
                h.Glow(Acid, 1, 0.3f).Ball(0.02f, 0.02f, 0.19f, 0.035f, 7, 5).Tube(V(0.02f, 0.02f, 0.2f), V(0.03f, -0.1f, 0.2f), 0.016f, 0.024f, 5).Tube(V(-0.05f, 0.03f, 0.18f), V(-0.05f, -0.05f, 0.19f), 0.012f, 0.018f, 5);
                Sculpt b = p.Add("Hips").s;
                b.Glow(Acid, 0.8f, 0.3f).Ball(0.17f, 0.12f, 0.12f, 0.04f, 7, 5).Ball(-0.2f, 0.16f, 0.03f, 0.05f, 7, 5).Ball(0.1f, 0.05f, -0.18f, 0.035f, 7, 5);
            }),
            ["rollerblade_runner"] = () => Wear("rollerblade_runner", p =>
            {
                foreach (string q in new[] { "FootL", "FootR" }) { Sculpt s = p.Add(q).s; s.Push(V(0, -0.07f, 0.045f), V(0, 180, 0), 1.0f); Skate(s, V(0, -0.075f, 0), false); s.Pop(); }
            }),
            ["claws_runner"] = () => Wear("claws_runner", p =>
            {
                foreach (string q in new[] { "HandL", "HandR" }) { Sculpt s = p.Add(q).s; s.Push(V(0, -0.04f, 0.01f), V(90, 0, 0), 0.95f); Claw(s); s.Pop(); }
            }),
            ["sign_tank"] = () => Wear("sign_tank", p =>
            {
                Sculpt s = p.Add("Spine", V(0, 0.18f, 0.52f)).s;
                s.Push(Vector3.zero, V(0, 180, 0));
                RoadSign(s, Vector3.zero, 0.46f);
                s.Pop();
                s.Paint(Steel, 0.6f, 0.6f).Tube(V(0, -0.75f, -0.03f), V(0, 0.3f, -0.03f), 0.03f, -1, 7).Paint(Hex(0x8A8F98), 0.4f).Ball(V(0, -0.72f, -0.03f), V(0.1f, 0.07f, 0.1f), 8, 5);
            }),
            ["spiked_tank"] = () => Wear("spiked_tank", p =>
            {
                BarbedWire(p.Add("Spine", V(0, 0.32f, 0)).s, Vector3.zero, 0.45f, 5, 0.17f);
                foreach (string q in new[] { "ForeL", "ForeR" }) BarbedWire(p.Add(q, V(0, -0.12f, 0.08f)).s, Vector3.zero, 0.21f, 3, 0.07f);
                Sculpt s = p.Add("Head").s;
                s.Paint(Steel, 0.8f, 0.8f);
                for (int i = 0; i < 5; i++) s.Tube(V(0, 0.32f - i * i * 0.01f, 0.27f - i * 0.06f), V(0, 0.52f - i * i * 0.014f, 0.26f - i * 0.08f), 0.032f, 0.001f, 6);
            }),
            ["siren_special"] = () => Wear("siren_special", p =>
            {
                Siren(p.Add("Head", V(0, 0.36f, 0.02f)).s, Vector3.zero, 0.75f);
                Sculpt s = p.Add("Spine", V(0.24f, 0.42f, 0)).s;
                s.Paint(White, 0.5f).Push(Vector3.zero, V(90, 0, 0)).Lathe(Vector3.zero, 10, 0.03f, -0.08f, 0.035f, 0, 0.1f, 0.12f, 0.085f, 0.12f, 0.02f, 0.01f).Pop();
            }),
            ["box_special"] = () => Wear("box_special", p =>
            {
                Sculpt s = p.Add("Hips", V(0, 0.0f, 0)).s;
                s.Push(V(0, -0.32f, 0), V(0, 180, 0));
                CardBox(s, Vector3.zero, 0.78f, false);
                s.Pop();
            }),
            ["battery_special"] = () => Wear("battery_special", p =>
            {
                ForkliftBattery(p.Add("Spine", V(0, -0.02f, -0.43f)).s, Vector3.zero, 0.72f);
                Sculpt s = p.Add("Head").s;
                s.Paint(Hex(0xD98544), 0.8f, 0.8f).Torus(V(0, 0.3f, 0.02f), 0.17f, 0.018f, 14, 5).Glow(Cyan, 1.3f, 1).Ball(0.17f, 0.3f, 0.02f, 0.03f, 7, 5).Ball(-0.17f, 0.3f, 0.02f, 0.03f, 7, 5);
            })
        };

        static void RiotShieldFront(Sculpt s)
        {
            s.Push(Vector3.zero, V(0, 180, 0), 0.92f);
            RiotShield(s, Vector3.zero);
            s.Pop();
        }

        static Part Wear(string id, Action<Part> build)
        {
            var p = new Part("mutation_" + id);
            build(p);
            return p;
        }
    }
}
