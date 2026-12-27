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
    public static class CharacterArt
    {
        const int Hips = 0, Spine = 1, Head = 2, ArmL = 3, ForeL = 4, HandL = 5, LegL = 9, ShinL = 10, FootL = 11, SideStep = 3;

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        static Sculpt.Ring R(float x, float y, float z, float rx, float rz, int bone, int other = 0, float blend = 0, Color? c = null) => new Sculpt.Ring(x, y, z, rx, rz, bone, other, blend, c);

        /// <summary>Joints of a body in its rest pose.</summary>
        sealed class Body
        {
            public readonly Part root;
            public readonly Sculpt s = new Sculpt();
            public readonly float hip, neck, shoulderX, shoulderY, legX, upper, lower, thigh, ankle;

            public Body(string name, float hip, float neck, float shoulderX, float shoulderY, float legX, float upper, float lower, float ankle = 0.08f)
            {
                this.hip = hip;
                this.neck = neck;
                this.shoulderX = shoulderX;
                this.shoulderY = shoulderY;
                this.legX = legX;
                this.upper = upper;
                this.lower = lower;
                this.ankle = ankle;
                thigh = (hip - ankle) * 0.5f;
                root = new Part(name) { skin = s };
                Part hips = root.Add("Hips", V(0, hip, 0));
                float waist = hip + 0.08f;
                Part spine = hips.Add("Spine", V(0, waist - hip, 0));
                spine.Add("Head", V(0, neck - waist, 0));
                foreach (int k in new[] { -1, 1 })
                {
                    string q = k < 0 ? "L" : "R";
                    spine.Add("Arm" + q, V(k * shoulderX, shoulderY - waist, 0)).Add("Fore" + q, V(k * 0.03f, -upper, 0)).Add("Hand" + q, V(k * 0.01f, -lower, 0));
                }
                foreach (int k in new[] { -1, 1 })
                {
                    string q = k < 0 ? "L" : "R";
                    hips.Add("Leg" + q, V(k * legX, 0, 0)).Add("Shin" + q, V(0, -thigh, 0)).Add("Foot" + q, V(0, -thigh, 0));
                }
            }

            public static int Side(int bone, float k) => k < 0 ? bone : bone + SideStep;

            public Vector3 Elbow(float k) => V(k * (shoulderX + 0.03f), shoulderY - upper, 0);
            public Vector3 Wrist(float k) => V(k * (shoulderX + 0.04f), shoulderY - upper - lower, 0);

            public void Arm(float k, int sides, float r, Color sleeve, Color fore, float gloss = 0.2f, float wrist = 0.7f, float elbow = 0.92f)
            {
                int a = Side(ArmL, k), f = Side(ForeL, k), h = Side(HandL, k);
                Vector3 e = Elbow(k), w = Wrist(k);
                s.Paint(sleeve, gloss).Loft(sides, 0.12f,
                    R(k * (shoulderX - r * 0.3f), shoulderY + r * 0.78f, 0, r * 0.35f, r * 0.4f, Spine, a, 0.5f),
                    R(k * (shoulderX - r * 0.15f), shoulderY + r * 0.6f, 0, r * 0.8f, r * 0.85f, Spine, a, 0.5f),
                    R(k * (shoulderX - r * 0.05f), shoulderY + r * 0.15f, 0, r * 1.12f, r * 1.15f, a, Spine, 0.35f),
                    R(k * (shoulderX + 0.01f), shoulderY - r * 0.5f, 0, r * 1.15f, r * 1.18f, a),
                    R(e.x, e.y + upper * 0.25f, 0, r * 1.02f, r * 1.02f, a, f, 0.12f),
                    R(e.x, e.y, 0, r * elbow, r * elbow, a, f, 0.5f, fore),
                    R(e.x, e.y - lower * 0.3f, 0, r * 0.98f, r * 0.98f, f, a, 0.1f, fore),
                    R(w.x, w.y + 0.01f, 0, r * wrist, r * wrist, f, h, 0.4f, fore));
            }

            public void Leg(float k, int sides, float r, Color cloth, Color low, float gloss = 0.15f, float foot = 0.8f)
            {
                int l = Side(LegL, k), n = Side(ShinL, k), f = Side(FootL, k);
                s.Paint(cloth, gloss).Loft(sides, 0.15f,
                    R(k * legX * 0.92f, hip + r * 0.4f, 0, r * 1.05f, r * 1.2f, Hips, l, 0.4f),
                    R(k * legX, hip - thigh * 0.35f, 0, r * 1.12f, r * 1.15f, l, Hips, 0.1f),
                    R(k * legX, hip - thigh * 0.8f, 0.005f, r, r, l, n, 0.2f),
                    R(k * legX, hip - thigh, 0.01f, r * 0.95f, r * 0.95f, l, n, 0.5f, low),
                    R(k * legX, hip - thigh * 1.35f, 0, r * 0.98f, r * 0.98f, n, 0, 0, low),
                    R(k * legX, ankle, 0, r * foot, r * foot, n, f, 0.4f, low));
            }

            public void Shoe(float k, Color c, Color sole, float w, float length, float h, float gloss = 0.4f)
            {
                s.bone = Side(FootL, k);
                s.Paint(c, gloss).Loft(8, 0.5f, R(k * legX, 0.025f, length * 0.2f, w, length * 0.5f, s.bone), R(k * legX, h * 0.55f, length * 0.19f, w * 0.98f, length * 0.49f, s.bone), R(k * legX, h, length * 0.02f, w * 0.75f, length * 0.27f, s.bone));
                s.Paint(sole, 0.3f).Box(k * legX, 0.016f, length * 0.2f, w * 2.05f, 0.032f, length * 1.02f, 0.008f);
                s.bone = 0;
            }

            /// <summary>Palm with fingers that end in claws when they are not in gloves.</summary>
            public void Hand(float k, Color c, float size, Color? claw, bool fist = false)
            {
                Vector3 w = Wrist(k);
                s.bone = Side(HandL, k);
                s.Push(w, V(0, 0, 0), size).Paint(c, 0.3f).Box(0, -0.055f, 0.01f, 0.07f, 0.1f, 0.12f, 0.022f);
                for (int i = 0; i < 3; i++)
                {
                    float z = -0.03f + i * 0.042f;
                    if (fist) s.Box(-k * 0.022f, -0.105f, z, 0.075f, 0.055f, 0.038f, 0.012f);
                    else
                    {
                        s.Tube(V(0, -0.1f, z), V(-k * 0.015f, -0.165f, z * 1.25f + 0.008f), 0.02f, 0.016f, 6);
                        if (claw.HasValue) s.Paint(claw.Value, 0.6f).Tube(V(-k * 0.015f, -0.16f, z * 1.25f + 0.008f), V(-k * 0.035f, -0.215f, z * 1.3f + 0.012f), 0.014f, 0.001f, 5).Paint(c, 0.3f);
                    }
                }
                s.Tube(V(-k * 0.02f, -0.04f, 0.06f), V(-k * 0.045f, -0.1f, 0.085f), 0.02f, 0.015f, 6).Pop();
                s.bone = 0;
            }

            /// <summary>Rags at the end of a sleeve or a shirt.</summary>
            public void Rags(Vector3 at, float rx, float rz, int count, float length, int bone, Color c)
            {
                s.bone = bone;
                s.Paint(c, 0.1f);
                for (int i = 0; i < count; i++)
                {
                    float a = i * 6.283f / count, n = 0.55f + (i * 7 % 5) * 0.16f;
                    Vector3 p = at + V(Mathf.Cos(a) * rx, 0.015f, Mathf.Sin(a) * rz);
                    s.Tube(p, p + V(Mathf.Cos(a) * 0.012f, -length * n, Mathf.Sin(a) * 0.012f), rx * 2.4f / count + 0.014f, 0.002f, 3, false);
                }
                s.bone = 0;
            }

            /// <summary>Torn skin with ribs.</summary>
            public void Wound(Vector3 at, Vector3 euler, float w, float h, int ribs, int bone)
            {
                s.bone = bone;
                s.Push(at, euler).Paint(Hex(0x7A1C22), 0.6f).Ball(Vector3.zero, V(w, h, 0.02f), 9, 6).Paint(Hex(0xE9DFC4), 0.4f);
                for (int i = 0; i < ribs; i++) s.Cable(0.011f, 2, V(-w * 0.8f, h * (0.6f - i * 1.2f / ribs), 0.006f), V(0, h * (0.52f - i * 1.2f / ribs), 0.03f), V(w * 0.8f, h * (0.6f - i * 1.2f / ribs), 0.006f));
                s.Pop();
                s.bone = 0;
            }

            /// <summary>Jaw with teeth and glowing eyes. The face looks along +z from the center of the head.</summary>
            public void Face(Vector3 c, float r, Color skin, Color eye, float jaw, float eyeSize = 0.2f)
            {
                s.bone = Head;
                s.Paint(Hex(0x2A1218), 0.5f).Ball(c + V(0, -r * 0.42f, r * 0.62f), V(r * 0.5f, r * (0.16f + jaw), r * 0.32f), 9, 6);
                s.Paint(Hex(0xEFE6C8), 0.5f);
                for (int i = 0; i < 5; i++) s.Tube(c + V((i - 2) * r * 0.17f, -r * (0.32f - jaw * 0.6f), r * 0.93f), c + V((i - 2) * r * 0.17f, -r * (0.5f - jaw * 0.4f), r * 0.93f), r * 0.075f, r * 0.03f, 4);
                s.Paint(Color.Lerp(skin, Color.black, 0.15f), 0.3f).Ball(c + V(0, -r * (0.62f + jaw), r * 0.42f), V(r * 0.6f, r * 0.24f, r * 0.55f), 10, 6);
                s.Paint(Hex(0xEFE6C8), 0.5f);
                for (int i = 0; i < 4; i++) s.Tube(c + V((i - 1.5f) * r * 0.2f, -r * (0.48f + jaw), r * 0.86f), c + V((i - 1.5f) * r * 0.2f, -r * (0.3f + jaw), r * 0.88f), r * 0.07f, r * 0.02f, 4);
                s.Mirror(k =>
                {
                    s.Paint(Hex(0x1E1418), 0.4f).Ball(c + V(k * r * 0.4f, r * 0.1f, r * 0.76f), V(r * eyeSize * 1.5f, r * eyeSize * 1.3f, r * 0.2f), 9, 6);
                    s.Glow(eye, 1.25f).Ball(c + V(k * r * 0.4f, r * 0.09f, r * 0.88f), Vector3.one * r * eyeSize, 8, 6);
                });
                s.Paint(Color.Lerp(skin, Color.black, 0.2f), 0.3f).Mirror(k => { s.Push(c + V(k * r * 0.42f, r * 0.38f, r * 0.82f), V(-10, 0, k * 20)).Box(0, 0, 0, r * 0.6f, r * 0.17f, r * 0.26f, r * 0.05f).Pop(); });
                s.bone = 0;
            }

            public Part Done(float shade = 0.3f)
            {
                s.Ground(0.5f, shade);
                return root;
            }
        }

        // ---- The hero

        static readonly Color HeroSkin = Hex(0xF0BC92), Hair = Hex(0x5A3320), Denim = Hex(0x2F6FA8), Vest = Hex(0xFF7A1F), Cargo = Hex(0x4B5340), Glove = Hex(0x7A4B2A), Boot = Hex(0x4A2F22), Reflect = Hex(0xF5F1C8);

        public static Part Hero()
        {
            var b = new Body("hero", 0.72f, 1.2f, 0.235f, 1.14f, 0.105f, 0.25f, 0.23f, 0.1f);
            Sculpt s = b.s;
            s.Paint(Cargo, 0.15f).Loft(14, 0.35f, R(0, 0.64f, 0, 0.16f, 0.12f, Hips), R(0, 0.72f, 0, 0.19f, 0.135f, Hips), R(0, 0.8f, 0, 0.18f, 0.13f, Hips, Spine, 0.5f));
            s.Paint(Denim, 0.2f).Loft(14, 0.35f, R(0, 0.78f, 0, 0.185f, 0.135f, Hips, Spine, 0.5f), R(0, 0.92f, 0.005f, 0.2f, 0.14f, Spine), R(0, 1.05f, 0.008f, 0.23f, 0.15f, Spine), R(0, 1.15f, 0, 0.215f, 0.135f, Spine), R(0, 1.2f, 0, 0.1f, 0.09f, Spine));
            // A bright vest with reflective strips makes the hero easy to find in a crowd.
            s.Paint(Vest, 0.3f).Loft(14, 0.35f, R(0, 0.84f, 0, 0.2f, 0.148f, Spine), R(0, 0.95f, 0.005f, 0.212f, 0.152f, Spine), R(0, 1.06f, 0.008f, 0.238f, 0.16f, Spine), R(0, 1.165f, 0, 0.2f, 0.138f, Spine));
            s.Glow(Reflect, 0.35f).Loft(14, 0.35f, R(0, 0.905f, 0, 0.213f, 0.155f, Spine), R(0, 0.94f, 0.004f, 0.216f, 0.158f, Spine));
            s.bone = Spine;
            s.Glow(Reflect, 0.35f).Mirror(k => s.Box(k * 0.12f, 1.06f, 0.155f, 0.035f, 0.22f, 0.02f, 0.004f).Box(k * 0.12f, 1.06f, -0.148f, 0.035f, 0.22f, 0.02f, 0.004f).Push(V(k * 0.12f, 1.165f, 0), V(0, 0, k * -16)).Box(0, 0.006f, 0, 0.036f, 0.02f, 0.25f, 0.004f).Pop());
            s.Paint(Denim, 0.2f).Box(0, 1.0f, 0.158f, 0.05f, 0.34f, 0.012f, 0);
            // Scarf.
            s.Paint(Hex(0xD8322C), 0.15f).Torus(V(0, 1.2f, 0.005f), 0.095f, 0.042f, 14, 7).Push(V(-0.04f, 1.13f, 0.15f), V(18, 0, 12)).Box(0, 0, 0, 0.07f, 0.13f, 0.02f, 0.006f).Pop();
            // Backpack: a toolbox with a rolled mat and a wrench.
            s.Paint(Hex(0x6A7748), 0.2f).Box(0, 1.0f, -0.23f, 0.3f, 0.34f, 0.16f, 0.04f).Paint(Hex(0x55603A), 0.2f).Box(0, 0.93f, -0.325f, 0.22f, 0.15f, 0.06f, 0.02f).Paint(Hex(0xC9A15A), 0.2f).Tube(V(-0.19f, 1.2f, -0.24f), V(0.19f, 1.2f, -0.24f), 0.06f, -1, 12).Paint(Leather, 0.3f).Mirror(k => s.Tube(V(k * 0.1f, 1.2f, -0.24f), V(k * 0.12f, 1.2f, -0.24f), 0.064f, -1, 12).Box(k * 0.09f, 0.98f, -0.315f, 0.025f, 0.32f, 0.02f, 0));
            s.Paint(Steel, 0.8f, 0.8f).Push(V(0.18f, 1.02f, -0.24f), V(0, 90, 12)).Box(0, 0, 0, 0.035f, 0.3f, 0.02f, 0.005f).Box(0.03f, 0.18f, 0, 0.03f, 0.09f, 0.022f, 0.004f).Box(-0.03f, 0.18f, 0, 0.03f, 0.09f, 0.022f, 0.004f).Pop();
            // Tool belt.
            s.bone = Hips;
            s.Paint(Leather, 0.4f).Loft(14, 0.35f, R(0, 0.75f, 0, 0.2f, 0.145f, Hips), R(0, 0.8f, 0, 0.2f, 0.145f, Hips)).Paint(Brass, 0.8f, 0.8f).Box(0, 0.775f, 0.148f, 0.06f, 0.045f, 0.015f, 0.004f);
            s.Paint(Glove, 0.3f).Box(-0.17f, 0.7f, 0.07f, 0.07f, 0.12f, 0.1f, 0.015f).Box(0.18f, 0.7f, 0.03f, 0.07f, 0.12f, 0.12f, 0.015f).Paint(Yellow, 0.4f).Box(-0.175f, 0.79f, 0.07f, 0.025f, 0.1f, 0.03f, 0.006f).Paint(Red, 0.5f).Can(0.185f, 0.74f, 0.05f, 0.016f, 0.1f, 6);
            s.Mirror(k =>
            {
                b.Arm(k, 12, 0.072f, Denim, Denim);
                Vector3 w = b.Wrist(k), e = b.Elbow(k);
                int f = Body.Side(ForeL, k);
                s.Paint(Glove, 0.35f).Loft(12, 0.1f, R(w.x, w.y + 0.09f, 0, 0.08f, 0.08f, f), R(w.x, w.y + 0.02f, 0, 0.066f, 0.066f, f, f + 1, 0.4f));
                s.bone = f;
                s.Paint(Iron, 0.5f, 0.4f).Ball(e + V(0, 0, -0.06f), V(0.05f, 0.06f, 0.035f), 9, 6);
                b.Hand(k, Glove, 1.05f, null, true);
                b.Leg(k, 12, 0.088f, Cargo, Cargo);
                s.bone = Body.Side(LegL, k);
                s.Paint(Hex(0x3F4635), 0.15f).Box(k * 0.19f, 0.52f, 0, 0.045f, 0.13f, 0.12f, 0.012f);
                s.bone = Body.Side(ShinL, k);
                s.Paint(Dark, 0.4f).Ball(V(k * 0.105f, b.hip - b.thigh, 0.075f), V(0.065f, 0.075f, 0.035f), 10, 6);
                s.Paint(Boot, 0.35f).Loft(12, 0.2f, R(k * 0.105f, 0.09f, 0, 0.078f, 0.085f, s.bone + 1), R(k * 0.105f, 0.24f, 0, 0.09f, 0.095f, s.bone), R(k * 0.105f, 0.27f, 0, 0.094f, 0.099f, s.bone));
                b.Shoe(k, Boot, Rubber, 0.075f, 0.27f, 0.13f);
            });
            // Head: big enough to read the face from above.
            s.bone = Head;
            var c = V(0, 1.37f, 0.01f);
            s.Paint(HeroSkin, 0.25f).Can(0, 1.18f, 0, 0.065f, 0.08f, 10).Ball(c, V(0.155f, 0.165f, 0.155f), 16, 11).Ball(c + V(0, -0.07f, 0.035f), V(0.118f, 0.1f, 0.115f), 14, 8).Ball(c + V(0, -0.02f, 0.165f), V(0.024f, 0.032f, 0.03f), 8, 6).Mirror(k => s.Ball(c + V(k * 0.153f, -0.015f, 0), V(0.024f, 0.042f, 0.032f), 8, 6));
            s.Mirror(k =>
            {
                s.Paint(White, 0.7f).Ball(c + V(k * 0.06f, 0.015f, 0.135f), V(0.034f, 0.036f, 0.022f), 10, 7).Paint(Hex(0x2B4B3A), 0.9f).Ball(c + V(k * 0.058f, 0.013f, 0.152f), V(0.017f, 0.021f, 0.01f), 8, 6);
                s.Paint(Hair, 0.2f).Push(c + V(k * 0.062f, 0.068f, 0.142f), V(-14, k * 14, k * -9)).Box(0, 0, 0, 0.07f, 0.02f, 0.02f, 0.005f).Pop();
            });
            s.Paint(Hex(0x8C4438), 0.3f).Box(0, c.y - 0.085f, 0.158f, 0.06f, 0.012f, 0.012f, 0);
            s.Paint(Hex(0xD9A078), 0.2f).Ball(c + V(0, -0.115f, 0.075f), V(0.095f, 0.05f, 0.075f), 12, 6);
            // Messy hair with the goggles pushed up.
            s.Paint(Hair, 0.3f).Ball(c + V(0, 0.025f, -0.018f), V(0.166f, 0.17f, 0.166f), 14, 6, 0, 0.5f).Ball(c + V(0, -0.02f, -0.06f), V(0.158f, 0.13f, 0.12f), 12, 7);
            for (int i = 0; i < 13; i++) { float a = i * 2.4f, r = 0.03f + i * 0.0085f; Vector3 p = c + V(Mathf.Cos(a) * r, 0.17f - r * r * 5, Mathf.Sin(a) * r - 0.02f); s.Tube(p, p + V(Mathf.Cos(a) * 0.045f, 0.045f, Mathf.Sin(a) * 0.045f + 0.02f), 0.036f, 0.004f, 5); }
            s.Paint(Leather, 0.4f).Push(c + V(0, 0.085f, 0), V(-14, 0, 0)).Loft(14, 0, R(0, -0.02f, 0, 0.166f, 0.17f, Head), R(0, 0.02f, 0, 0.163f, 0.167f, Head)).Mirror(k => s.Paint(Brass, 0.8f, 0.7f).Push(V(k * 0.062f, 0, 0.158f), V(82, k * 16, 0)).Can(0, 0, 0, 0.054f, 0.036f, 12).Glow(Hex(0x59D8E8), 0.5f).Can(0, 0.034f, 0, 0.042f, 0.007f, 12).Pop()).Pop();
            return b.Done(0.2f);
        }

        /// <summary>What the hero puts on. Children are named after bones.</summary>
        public static readonly Dictionary<string, Func<Part>> HeroWear = new Dictionary<string, Func<Part>>
        {
            ["moto_jacket"] = () =>
            {
                var p = new Part("wear_moto_jacket");
                Sculpt s = p.Add("Spine").s;
                Color c = Hex(0x25262E);
                s.Push(V(0, -0.8f, 0)).Paint(c, 0.6f).Loft(14, 0.35f, R(0, 0.79f, 0, 0.215f, 0.165f, 0), R(0, 0.95f, 0, 0.226f, 0.168f, 0), R(0, 1.06f, 0.008f, 0.252f, 0.174f, 0), R(0, 1.18f, 0, 0.215f, 0.15f, 0), R(0, 1.21f, 0, 0.13f, 0.11f, 0));
                s.Paint(Red, 0.5f).Loft(14, 0.35f, R(0, 0.87f, 0, 0.226f, 0.173f, 0), R(0, 0.91f, 0, 0.229f, 0.174f, 0)).Paint(Steel, 0.8f, 0.8f).Push(V(0.03f, 1, 0.172f), V(0, 0, 8)).Box(0, 0, 0, 0.014f, 0.36f, 0.012f, 0).Pop().Paint(Red, 0.5f).Mirror(k => s.Push(V(k * 0.075f, 1.15f, 0.158f), V(-14, 0, k * -28)).Box(0, 0, 0, 0.055f, 0.13f, 0.02f, 0.005f).Pop()).Pop();
                foreach (int k in new[] { -1, 1 })
                {
                    string q = k < 0 ? "L" : "R";
                    Sculpt a = p.Add("Arm" + q).s;
                    a.Paint(c, 0.6f).Loft(10, 0.1f, R(0, 0.02f, 0, 0.098f, 0.1f, 0), R(k * 0.01f, -0.08f, 0, 0.094f, 0.094f, 0), R(k * 0.026f, -0.22f, 0, 0.083f, 0.083f, 0));
                    a.Paint(Iron, 0.6f, 0.6f).Ball(V(k * 0.02f, 0.02f, 0), V(0.12f, 0.085f, 0.125f), 12, 5, 0, 0.55f).Paint(Steel, 0.9f, 0.8f);
                    for (int i = 0; i < 5; i++) { float t = i * 0.5f - 1; Vector3 d = V(k * Mathf.Cos(t) * 0.075f, 0.075f, Mathf.Sin(t) * 0.085f); a.Tube(d, d * 1.75f, 0.018f, 0.001f, 5); }
                    p.Add("Fore" + q).s.Paint(c, 0.6f).Loft(10, 0.1f, R(0, 0.02f, 0, 0.082f, 0.082f, 0), R(k * 0.01f, -0.13f, 0, 0.082f, 0.082f, 0)).Paint(Red, 0.5f).Loft(10, 0.1f, R(k * 0.01f, -0.11f, 0, 0.087f, 0.087f, 0), R(k * 0.01f, -0.14f, 0, 0.087f, 0.087f, 0));
                }
                return p;
            },
            ["hero_skates"] = () =>
            {
                var p = new Part("wear_hero_skates");
                foreach (string q in new[] { "FootL", "FootR" }) { Sculpt s = p.Add(q).s; s.Push(V(0, -0.1f, 0.05f), V(0, 180, 0), 1.18f); Skate(s, V(0, -0.075f, 0), true); s.Pop(); }
                return p;
            },
            ["courier_pack"] = () =>
            {
                var p = new Part("wear_courier_pack");
                CourierBag(p.Add("Spine", V(0, -0.02f, -0.36f)).s, V(0, 0, 0));
                return p;
            },
            ["lid_shield"] = () =>
            {
                var p = new Part("wear_lid_shield");
                Sculpt s = p.Add("ForeL", V(-0.1f, -0.13f, 0)).s;
                s.Push(Vector3.zero, V(0, 0, 90), 1.05f);
                Lid(s, true);
                s.Pop();
                return p;
            }
        };

        // ---- Zombies

        public static Part Zombie(ZombieType type)
        {
            switch (type)
            {
                case ZombieType.Walking: return Walker();
                case ZombieType.Runner: return Runner();
                case ZombieType.Tank: return Tank();
                case ZombieType.Special: return Conductor();
                default: return Boss();
            }
        }

        /// <summary>A shop assistant in what is left of the uniform.</summary>
        static Part Walker()
        {
            var b = new Body("walking", 0.62f, 1.06f, 0.21f, 1.0f, 0.095f, 0.23f, 0.22f);
            Sculpt s = b.s;
            Color skin = Hex(0x8DB36A), shirt = Hex(0xE8DCBC), apron = Hex(0xB83A2E), pants = Hex(0x4A5568);
            s.Paint(pants, 0.15f).Loft(9, 0.35f, R(0, 0.55f, 0, 0.14f, 0.1f, Hips), R(0, 0.63f, 0, 0.165f, 0.12f, Hips), R(0, 0.7f, 0, 0.155f, 0.115f, Hips, Spine, 0.5f));
            s.Paint(shirt, 0.15f).Loft(9, 0.35f, R(0, 0.66f, 0, 0.17f, 0.125f, Hips, Spine, 0.4f), R(0, 0.82f, 0.01f, 0.18f, 0.13f, Spine), R(0, 0.95f, 0.005f, 0.2f, 0.13f, Spine), R(0, 1.03f, 0, 0.16f, 0.11f, Spine), R(0, 1.07f, 0.01f, 0.075f, 0.07f, Spine));
            b.Rags(V(0, 0.67f, 0), 0.165f, 0.12f, 9, 0.09f, Hips, shirt);
            // Apron with a pocket and a name tag.
            s.bone = Spine;
            s.Paint(apron, 0.2f).Push(V(0.01f, 0.83f, 0.137f), V(-4, 0, 2)).Extrude(0.016f, 0, -0.13f, -0.3f, -0.05f, -0.24f, 0.02f, -0.32f, 0.08f, -0.25f, 0.14f, -0.3f, 0.145f, 0.02f, 0.085f, 0.15f, -0.085f, 0.15f, -0.145f, 0.02f).Paint(Hex(0x8F2A22), 0.2f).Box(0, -0.1f, 0.012f, 0.16f, 0.09f, 0.012f, 0.003f).Paint(White, 0.4f).Box(0.055f, 0.08f, 0.012f, 0.07f, 0.035f, 0.01f, 0).Paint(Yellow, 0.4f).Box(0.055f, 0.092f, 0.013f, 0.07f, 0.012f, 0.012f, 0).Pop();
            s.Paint(apron, 0.2f).Mirror(k => s.Tube(V(k * 0.08f, 0.97f, 0.125f), V(k * 0.07f, 1.06f, 0.0f), 0.014f, -1, 5)).Box(0, 0.76f, -0.125f, 0.2f, 0.03f, 0.02f, 0);
            b.Wound(V(-0.12f, 0.86f, -0.115f), V(0, 200, 0), 0.07f, 0.09f, 3, Spine);
            s.Mirror(k =>
            {
                b.Arm(k, 8, 0.058f, shirt, skin);
                b.Rags(b.Elbow(k) + V(0, 0.01f, 0), 0.06f, 0.06f, 6, 0.07f, Body.Side(ForeL, k), shirt);
                b.Hand(k, skin, 1.1f, Hex(0x3B4028));
                b.Leg(k, 8, 0.075f, pants, k > 0 ? pants : skin);
                b.Shoe(k, k > 0 ? Hex(0x2E2A2C) : skin, k > 0 ? Rubber : Hex(0x6E8F52), 0.06f, 0.23f, 0.1f);
            });
            b.Rags(V(-0.095f, b.hip - b.thigh + 0.02f, 0.01f), 0.075f, 0.075f, 7, 0.08f, ShinL, pants);
            var c = V(0, 1.22f, 0.03f);
            s.bone = Head;
            s.Paint(skin, 0.3f).Can(0, 1.03f, 0.01f, 0.055f, 0.1f, 8).Ball(c, V(0.155f, 0.165f, 0.155f), 12, 8).Mirror(k => s.Ball(c + V(k * 0.155f, 0, -0.01f), V(0.022f, 0.042f, 0.03f), 7, 5));
            b.Face(c, 0.16f, skin, Hex(0xF6FF7A), 0.14f);
            // A paper cap and hair around it, an open skull on the side.
            s.bone = Head;
            s.Paint(Hex(0x4B3A2A), 0.2f);
            for (int i = 0; i < 9; i++) { float a = i * 0.6f + 2.2f; Vector3 p = c + V(Mathf.Cos(a) * 0.135f, 0.075f, Mathf.Sin(a) * 0.13f); s.Tube(p, p + V(Mathf.Cos(a) * 0.055f, -0.05f, Mathf.Sin(a) * 0.055f), 0.035f, 0.005f, 4); }
            s.Paint(apron, 0.2f).Push(c + V(0, 0.11f, -0.01f), V(-8, 0, 7)).Loft(10, 0.1f, R(0, -0.02f, 0, 0.15f, 0.155f, Head), R(0, 0.05f, 0, 0.14f, 0.15f, Head), R(0, 0.085f, 0, 0.09f, 0.1f, Head)).Paint(White, 0.3f).Loft(10, 0.1f, R(0, -0.03f, 0, 0.158f, 0.163f, Head), R(0, 0.005f, 0, 0.157f, 0.162f, Head)).Paint(apron, 0.2f).Push(V(0, -0.012f, 0.17f), V(10, 0, 0)).Box(0, 0, 0, 0.2f, 0.018f, 0.12f, 0.006f).Pop().Pop();
            return b.Done();
        }

        /// <summary>A jogger who never stopped: thin, bent forward, all legs.</summary>
        static Part Runner()
        {
            var b = new Body("runner", 0.6f, 0.94f, 0.165f, 0.9f, 0.08f, 0.24f, 0.25f, 0.07f);
            Sculpt s = b.s;
            Color skin = Hex(0x9FC4B0), suit = Hex(0xF07A1C), stripe = White, shorts = Hex(0x283C6E);
            s.Paint(shorts, 0.3f).Loft(8, 0.3f, R(0, 0.52f, 0, 0.12f, 0.095f, Hips), R(0, 0.62f, 0, 0.128f, 0.1f, Hips), R(0, 0.69f, 0, 0.11f, 0.085f, Hips, Spine, 0.5f));
            s.Paint(skin, 0.3f).Loft(8, 0.2f, R(0, 0.66f, 0, 0.1f, 0.075f, Hips, Spine, 0.5f), R(0, 0.74f, 0.01f, 0.095f, 0.07f, Spine));
            s.Paint(suit, 0.3f).Loft(8, 0.3f, R(0, 0.72f, 0.01f, 0.115f, 0.085f, Spine), R(0, 0.82f, 0.01f, 0.145f, 0.1f, Spine), R(0, 0.91f, 0, 0.13f, 0.09f, Spine), R(0, 0.95f, 0.01f, 0.055f, 0.055f, Spine));
            b.Rags(V(0, 0.735f, 0.01f), 0.115f, 0.085f, 8, 0.07f, Spine, suit);
            s.bone = Spine;
            s.Paint(stripe, 0.3f).Box(0, 0.83f, 0.105f, 0.13f, 0.1f, 0.014f, 0).Paint(Dark).Push(V(0, 0.83f, 0.115f), V(0, 180, 0)).Text("13", Vector3.zero, 0.075f, 0.018f).Pop();
            s.Paint(stripe, 0.3f).Box(0, 0.85f, -0.095f, 0.15f, 0.1f, 0.014f, 0).Paint(Dark).Text("13", V(0, 0.85f, -0.105f), 0.075f, 0.018f);
            // The spine sticks out.
            s.Paint(Hex(0xE9DFC4), 0.4f);
            for (int i = 0; i < 3; i++) s.Tube(V(0, 0.68f + i * 0.035f, -0.06f), V(0, 0.695f + i * 0.035f, -0.12f), 0.02f, 0.004f, 5);
            s.Mirror(k =>
            {
                b.Arm(k, 7, 0.04f, suit, skin, 0.3f, 0.75f);
                s.bone = Body.Side(ArmL, k);
                s.Paint(stripe, 0.3f).Box(k * (0.165f + 0.055f), 0.79f, 0, 0.012f, 0.18f, 0.022f, 0);
                b.Rags(b.Elbow(k), 0.042f, 0.042f, 5, 0.05f, Body.Side(ForeL, k), suit);
                b.Hand(k, skin, 1.05f, Hex(0x2F3A38));
                b.Leg(k, 7, 0.06f, shorts, skin, 0.3f, 0.7f);
                s.bone = Body.Side(ShinL, k);
                s.Paint(stripe, 0.3f).Loft(8, 0, R(k * 0.08f, 0.09f, 0, 0.052f, 0.052f, s.bone), R(k * 0.08f, 0.19f, 0, 0.058f, 0.058f, s.bone)).Paint(suit, 0.3f).Loft(8, 0, R(k * 0.08f, 0.14f, 0, 0.06f, 0.06f, s.bone), R(k * 0.08f, 0.165f, 0, 0.061f, 0.061f, s.bone));
                b.Shoe(k, Hex(0xE8F03A), White, 0.055f, 0.25f, 0.095f, 0.5f);
            });
            var c = V(0, 1.07f, 0.045f);
            s.bone = Head;
            s.Paint(skin, 0.3f).Can(0, 0.9f, 0.015f, 0.042f, 0.09f, 7).Ball(c, V(0.128f, 0.145f, 0.14f), 11, 8).Mirror(k => s.Ball(c + V(k * 0.128f, 0, -0.01f), V(0.018f, 0.04f, 0.026f), 6, 5));
            b.Face(c, 0.138f, skin, Hex(0xFFB23A), 0.3f, 0.21f);
            s.bone = Head;
            s.Paint(Hex(0xE3342E), 0.3f).Loft(11, 0, R(0, c.y + 0.045f, c.z, 0.136f, 0.147f, Head), R(0, c.y + 0.085f, c.z, 0.126f, 0.136f, Head)).Cable(0.016f, 3, c + V(0.02f, 0.06f, -0.14f), c + V(0.05f, 0.08f, -0.22f), c + V(0.03f, 0.03f, -0.3f)).Cable(0.014f, 3, c + V(-0.01f, 0.06f, -0.14f), c + V(-0.03f, 0.05f, -0.22f), c + V(-0.06f, 0.0f, -0.27f));
            s.Paint(Hex(0xC9C04A), 0.3f);
            for (int i = 0; i < 6; i++) s.Tube(c + V(0, 0.12f - Mathf.Abs(i - 1.5f) * 0.012f, 0.08f - i * 0.042f), c + V(0, 0.225f - Mathf.Abs(i - 2) * 0.016f, 0.06f - i * 0.058f), 0.034f, 0.006f, 5);
            return b.Done();
        }

        /// <summary>A forklift driver who became a forklift.</summary>
        static Part Tank()
        {
            var b = new Body("tank", 0.66f, 1.36f, 0.42f, 1.28f, 0.17f, 0.36f, 0.34f, 0.1f);
            Sculpt s = b.s;
            Color skin = Hex(0x9A78B8), vest = Hex(0xF2C41E), pants = Hex(0x3D4A63), dirty = Hex(0x6E5188);
            s.Paint(pants, 0.15f).Loft(10, 0.4f, R(0, 0.54f, 0, 0.25f, 0.2f, Hips), R(0, 0.68f, 0, 0.31f, 0.25f, Hips), R(0, 0.78f, 0.02f, 0.32f, 0.26f, Hips, Spine, 0.4f));
            s.Paint(skin, 0.25f).Loft(10, 0.3f, R(0, 0.72f, 0.02f, 0.32f, 0.27f, Hips, Spine, 0.5f), R(0, 0.9f, 0.04f, 0.36f, 0.31f, Spine), R(0, 1.1f, 0.0f, 0.4f, 0.28f, Spine), R(0, 1.3f, -0.03f, 0.4f, 0.24f, Spine), R(0, 1.42f, -0.02f, 0.2f, 0.16f, Spine));
            // Vest on the sides, the belly stays open.
            s.bone = Spine;
            s.Paint(vest, 0.3f).Loft(10, 0.3f, R(0, 0.98f, -0.03f, 0.392f, 0.285f, Spine), R(0, 1.12f, -0.03f, 0.415f, 0.275f, Spine), R(0, 1.32f, -0.05f, 0.415f, 0.25f, Spine), R(0, 1.4f, -0.04f, 0.27f, 0.19f, Spine));
            b.Rags(V(0, 0.99f, -0.03f), 0.375f, 0.27f, 12, 0.12f, Spine, vest);
            s.bone = Spine;
            s.Glow(Reflect, 0.35f).Loft(10, 0.3f, R(0, 1.1f, -0.03f, 0.42f, 0.288f, Spine), R(0, 1.15f, -0.03f, 0.425f, 0.287f, Spine));
            s.Glow(Reflect, 0.35f).Mirror(k => s.Box(k * 0.2f, 1.26f, 0.2f, 0.05f, 0.22f, 0.02f, 0).Box(k * 0.2f, 1.27f, -0.29f, 0.05f, 0.24f, 0.02f, 0));
            b.Wound(V(0.1f, 0.88f, 0.335f), V(6, 14, 0), 0.11f, 0.1f, 3, Spine);
            // A tyre worn like a sash and a tow chain.
            s.bone = Spine;
            s.Paint(Rubber, 0.3f).Push(V(-0.3f, 1.36f, -0.03f), V(0, 0, 26)).Torus(Vector3.zero, 0.2f, 0.075f, 14, 7).Paint(Hex(0x3A3B42), 0.2f);
            for (int i = 0; i < 12; i++) s.Push(Vector3.zero, V(0, i * 30, 0)).Box(0, 0, 0.27f, 0.03f, 0.11f, 0.02f, 0).Pop();
            s.Pop();
            s.bone = Hips;
            s.Paint(Steel, 0.7f, 0.7f);
            for (int i = 0; i < 11; i++) { float a = i * 0.571f; s.Push(V(Mathf.Cos(a) * 0.335f, 0.72f, 0.02f + Mathf.Sin(a) * 0.275f), V(i % 2 * 90, -a * 57.3f + 90, 0)).Torus(Vector3.zero, 0.05f, 0.016f, 8, 4).Pop(); }
            s.Mirror(k =>
            {
                b.Arm(k, 9, 0.135f, skin, dirty, 0.25f, 0.85f, 1.05f);
                int f = Body.Side(ForeL, k);
                Vector3 w = b.Wrist(k);
                s.Paint(Hex(0xC9A15A), 0.3f).Loft(9, 0.1f, R(w.x, w.y + 0.14f, 0, 0.15f, 0.15f, f), R(w.x, w.y + 0.02f, 0, 0.13f, 0.13f, f, f + 1, 0.3f));
                b.Hand(k, Hex(0xC9A15A), 2.5f, null, true);
                b.Leg(k, 9, 0.135f, pants, pants);
                b.Shoe(k, Hex(0x6A4426), Rubber, 0.11f, 0.36f, 0.16f);
                s.bone = Body.Side(FootL, k);
                s.Paint(Steel, 0.8f, 0.7f).Ball(V(k * 0.17f, 0.05f, 0.2f), V(0.105f, 0.075f, 0.09f), 9, 5, 0, 0.55f);
            });
            var c = V(0, 1.53f, 0.09f);
            s.bone = Head;
            s.Paint(skin, 0.25f).Tube(V(0, 1.34f, 0), V(0, 1.47f, 0.05f), 0.15f, 0.12f, 9).Ball(c, V(0.155f, 0.155f, 0.155f), 11, 8).Ball(c + V(0, -0.08f, 0.02f), V(0.165f, 0.09f, 0.15f), 11, 6).Mirror(k => s.Ball(c + V(k * 0.155f, 0, -0.01f), V(0.022f, 0.04f, 0.03f), 6, 5));
            b.Face(c, 0.155f, skin, Hex(0xFF5A4A), 0.12f, 0.17f);
            s.bone = Head;
            s.Paint(Hex(0xEFE6C8), 0.5f).Mirror(k => s.Tube(c + V(k * 0.075f, -0.12f, 0.14f), c + V(k * 0.085f, 0.0f, 0.18f), 0.02f, 0.002f, 5));
            s.Paint(Hex(0x3E2C4A), 0.3f).Ball(c + V(0, 0.03f, -0.015f), V(0.158f, 0.15f, 0.158f), 10, 4, 0, 0.4f);
            return b.Done();
        }

        /// <summary>An electrician who grabbed the wrong wire and still conducts.</summary>
        static Part Conductor()
        {
            var b = new Body("special", 0.64f, 1.08f, 0.2f, 1.02f, 0.095f, 0.24f, 0.22f);
            Sculpt s = b.s;
            Color skin = Hex(0x7FB8C9), suit = Hex(0x2E4F8F), high = Hex(0xE6E03A), glow = Hex(0x5CEBFF);
            s.Paint(suit, 0.2f).Loft(10, 0.35f, R(0, 0.56f, 0, 0.145f, 0.11f, Hips), R(0, 0.65f, 0, 0.168f, 0.125f, Hips), R(0, 0.72f, 0, 0.155f, 0.115f, Hips, Spine, 0.5f), R(0, 0.86f, 0, 0.17f, 0.125f, Spine), R(0, 0.99f, 0, 0.195f, 0.13f, Spine), R(0, 1.06f, 0, 0.14f, 0.105f, Spine), R(0, 1.09f, 0, 0.075f, 0.07f, Spine));
            s.Glow(high, 0.3f).Loft(10, 0.35f, R(0, 0.83f, 0, 0.176f, 0.131f, Spine), R(0, 0.88f, 0, 0.18f, 0.133f, Spine)).Loft(10, 0.35f, R(0, 0.7f, 0, 0.168f, 0.126f, Hips, Spine, 0.5f), R(0, 0.73f, 0, 0.165f, 0.124f, Hips, Spine, 0.5f));
            s.bone = Spine;
            s.Paint(high, 0.4f).Push(V(0.07f, 0.98f, 0.135f), V(-6, 0, 0)).Extrude(0.01f, 0, -0.035f, -0.03f, 0.035f, -0.03f, 0, 0.035f).Pop();
            // Chest is burnt through and shines.
            s.Paint(Hex(0x1A2436), 0.3f).Ball(V(-0.06f, 0.94f, 0.118f), V(0.06f, 0.07f, 0.022f), 8, 6).Glow(glow, 1.3f, 0.7f).Cable(0.012f, 2, V(-0.09f, 0.98f, 0.14f), V(-0.05f, 0.96f, 0.145f), V(-0.07f, 0.92f, 0.145f), V(-0.03f, 0.89f, 0.142f));
            // Transformer on the back.
            s.Paint(Hex(0x4A4F5C), 0.5f, 0.4f).Box(0, 0.92f, -0.2f, 0.26f, 0.3f, 0.15f, 0.025f).Paint(high, 0.4f).Box(0, 0.86f, -0.28f, 0.27f, 0.05f, 0.012f, 0);
            s.Mirror(k => { s.Paint(White, 0.6f).Lathe(V(k * 0.085f, 1.06f, -0.2f), 8, 0.035f, 0, 0.05f, 0.025f, 0.03f, 0.04f, 0.045f, 0.06f, 0.026f, 0.08f, 0.02f, 0.16f); s.Glow(glow, 1.3f, 0.5f).Ball(k * 0.085f, 1.25f, -0.2f, 0.042f, 8, 6); });
            CoilOn(s, V(-0.1f, 0.96f, -0.29f), V(0.1f, 0.96f, -0.29f), 0.05f, 6, Hex(0xD98544));
            s.Mirror(k =>
            {
                b.Arm(k, 8, 0.06f, suit, suit);
                s.bone = Body.Side(ForeL, k);
                Vector3 w = b.Wrist(k);
                s.Glow(high, 0.3f).Loft(8, 0.1f, R(w.x, w.y + 0.12f, 0, 0.064f, 0.064f, s.bone), R(w.x, w.y + 0.09f, 0, 0.062f, 0.062f, s.bone));
                s.Paint(Rubber, 0.5f).Loft(8, 0.1f, R(w.x, w.y + 0.07f, 0, 0.066f, 0.066f, s.bone), R(w.x, w.y + 0.01f, 0, 0.055f, 0.055f, s.bone));
                b.Hand(k, Hex(0xB5462E), 1.25f, glow);
                s.bone = Body.Side(HandL, k);
                s.Glow(glow, 1.2f, 0.6f).Push(w + V(0, -0.07f, 0.01f)).Torus(Vector3.zero, 0.065f, 0.01f, 9, 4).Pop();
                b.Leg(k, 8, 0.077f, suit, suit);
                b.Shoe(k, Hex(0x3A3230), Rubber, 0.065f, 0.24f, 0.11f);
            });
            var c = V(0, 1.24f, 0.025f);
            s.bone = Head;
            s.Paint(skin, 0.3f).Can(0, 1.05f, 0.005f, 0.055f, 0.1f, 8).Ball(c, V(0.15f, 0.165f, 0.15f), 12, 8);
            b.Face(c, 0.156f, skin, glow, 0.2f, 0.17f);
            s.bone = Head;
            // Goggles, wires into the skull, hair that stands up from the current.
            s.Paint(Dark, 0.4f).Loft(12, 0, R(0, c.y, c.z, 0.158f, 0.158f, Head), R(0, c.y + 0.035f, c.z, 0.158f, 0.158f, Head)).Mirror(k => s.Paint(Hex(0xD98544), 0.8f, 0.7f).Push(c + V(k * 0.062f, 0.016f, 0.135f), V(90, 0, 0)).Can(0, 0, 0, 0.056f, 0.045f, 11).Glow(glow, 1.2f, 0.25f).Can(0, 0.043f, 0, 0.043f, 0.007f, 11).Pop());
            for (int i = 0; i < 12; i++) { float a = i * 2.4f, r = 0.02f + i * 0.0095f; Vector3 p = c + V(Mathf.Cos(a) * r, 0.155f - r * r * 5, Mathf.Sin(a) * r - 0.015f); s.Paint(i % 3 == 0 ? White : Hex(0xDDE6F0), 0.3f).Tube(p, p + V(Mathf.Cos(a) * r * 1.0f, 0.13f, Mathf.Sin(a) * r * 1.0f), 0.026f, 0.003f, 4); }
            s.Paint(Red, 0.4f).Cable(0.014f, 4, c + V(-0.1f, 0.09f, -0.08f), c + V(-0.18f, 0.08f, -0.14f), c + V(-0.16f, -0.08f, -0.2f), c + V(-0.1f, -0.16f, -0.2f)).Paint(high, 0.4f).Cable(0.014f, 4, c + V(0.1f, 0.09f, -0.08f), c + V(0.19f, 0.06f, -0.14f), c + V(0.16f, -0.08f, -0.2f), c + V(0.1f, -0.16f, -0.2f));
            return b.Done();
        }

        /// <summary>The Director: a giant in a torn suit with a golden tie and one monstrous fist.</summary>
        static Part Boss()
        {
            var b = new Body("boss", 0.92f, 1.74f, 0.44f, 1.62f, 0.18f, 0.42f, 0.4f, 0.12f);
            Sculpt s = b.s;
            Color skin = Hex(0xC98A7A), suit = Hex(0x3A2338), lapel = Hex(0x57304F), shirt = Hex(0xF2E9D8), flesh = Hex(0xA83A3E);
            s.Paint(suit, 0.35f).Loft(12, 0.35f, R(0, 0.82f, 0, 0.25f, 0.19f, Hips), R(0, 0.95f, 0, 0.29f, 0.22f, Hips), R(0, 1.05f, 0, 0.28f, 0.21f, Hips, Spine, 0.5f), R(0, 1.25f, 0, 0.33f, 0.24f, Spine), R(0, 1.48f, 0, 0.42f, 0.26f, Spine), R(0, 1.66f, -0.02f, 0.38f, 0.22f, Spine), R(0, 1.75f, 0, 0.17f, 0.14f, Spine));
            b.Rags(V(0, 0.93f, 0), 0.28f, 0.215f, 12, 0.2f, Hips, suit);
            s.bone = Spine;
            s.Paint(shirt, 0.3f).Push(V(0, 1.42f, 0.245f), V(-3, 0, 0)).Extrude(0.02f, 0, -0.03f, -0.34f, 0.03f, -0.34f, 0.14f, 0.28f, -0.14f, 0.28f).Pop();
            s.Paint(lapel, 0.4f).Mirror(k => s.Push(V(k * 0.13f, 1.5f, 0.262f), V(-3, 0, k * -13)).Extrude(0.03f, 0.004f, -0.045f, -0.32f, 0.04f, 0.02f, 0.065f, 0.05f, 0.035f, 0.22f, -0.045f, 0.22f).Pop());
            s.Glow(Hex(0xFFC22E), 0.3f).Push(V(0, 1.64f, 0.262f), V(-5, 0, 0)).Extrude(0.05f, 0.01f, -0.045f, 0, 0.045f, 0, 0.03f, -0.075f, -0.03f, -0.075f).Pop().Push(V(0, 1.56f, 0.268f), V(-3, 0, 5)).Extrude(0.03f, 0.006f, -0.03f, 0, 0.03f, 0, 0.065f, -0.38f, 0, -0.46f, -0.065f, -0.38f).Pop();
            // Badge, pens and price stickers.
            s.Paint(Gold(), 0.9f, 0.8f).Push(V(0.27f, 1.5f, 0.24f), V(-8, 24, 0)).Box(0, 0, 0, 0.13f, 0.055f, 0.02f, 0.006f).Pop().Paint(White, 0.4f).Push(V(-0.29f, 1.36f, 0.2f), V(0, -34, 14)).Box(0, 0, 0, 0.13f, 0.09f, 0.012f, 0).Paint(Red).Push(V(0, 0, 0.008f), V(0, 180, 0)).Text("-50%", Vector3.zero, 0.045f, 0.01f).Pop().Pop();
            s.Paint(White, 0.4f).Push(V(0.08f, 1.42f, -0.262f), V(0, 0, -10)).Box(0, 0, 0, 0.34f, 0.2f, 0.012f, 0).Paint(Red).Text("SALE", V(0, 0, -0.01f), 0.11f, 0.024f).Pop();
            s.Mirror(k =>
            {
                if (k > 0)
                {
                    // The monstrous arm: no sleeve, bone spikes, a fist like an anvil.
                    b.Arm(k, 11, 0.165f, flesh, flesh, 0.5f, 1.05f, 1.1f);
                    b.Rags(V(0.46f, 1.6f, 0), 0.17f, 0.17f, 9, 0.16f, ArmL + SideStep, suit);
                    s.Paint(Hex(0xEFE6C8), 0.5f);
                    s.bone = ForeL + SideStep;
                    for (int i = 0; i < 5; i++) { Vector3 p = V(0.6f, 1.2f - i * 0.075f, -0.04f + i % 2 * 0.05f); s.Tube(p, p + V(0.16f - i * 0.015f, 0.05f, -0.03f), 0.036f, 0.002f, 6); }
                    s.Glow(Hex(0xFF5A3A), 0.8f, 0.3f).Cable(0.014f, 3, V(0.42f, 1.16f, 0.17f), V(0.48f, 1.05f, 0.185f), V(0.45f, 0.95f, 0.185f), V(0.51f, 0.85f, 0.18f));
                    b.Hand(k, flesh, 3.1f, null, true);
                    s.bone = HandL + SideStep;
                    s.Paint(Hex(0xEFE6C8), 0.5f);
                    for (int i = 0; i < 3; i++) s.Tube(b.Wrist(k) + V(0.06f, -0.34f, -0.09f + i * 0.13f), b.Wrist(k) + V(0.1f, -0.46f, -0.09f + i * 0.13f), 0.045f, 0.003f, 6);
                }
                else
                {
                    b.Arm(k, 10, 0.115f, suit, suit, 0.35f, 0.85f);
                    s.bone = ForeL;
                    Vector3 w = b.Wrist(k);
                    s.Paint(shirt, 0.3f).Loft(10, 0.1f, R(w.x, w.y + 0.06f, 0, 0.108f, 0.108f, ForeL), R(w.x, w.y, 0, 0.1f, 0.1f, ForeL)).Paint(Gold(), 0.9f, 0.8f).Loft(10, 0.1f, R(w.x, w.y + 0.105f, 0, 0.118f, 0.118f, ForeL), R(w.x, w.y + 0.07f, 0, 0.114f, 0.114f, ForeL));
                    b.Hand(k, skin, 1.9f, Hex(0x3A2020));
                }
                b.Leg(k, 10, 0.135f, suit, suit, 0.35f);
                b.Shoe(k, Hex(0x1C1418), Hex(0x7A2A22), 0.1f, 0.38f, 0.17f, 0.8f);
            });
            var c = V(0, 1.97f, 0.06f);
            s.bone = Head;
            s.Paint(skin, 0.4f).Can(0, 1.7f, 0.01f, 0.12f, 0.12f, 10).Ball(c, V(0.225f, 0.245f, 0.225f), 14, 10).Ball(c + V(0, -0.13f, 0.02f), V(0.215f, 0.12f, 0.2f), 12, 7).Mirror(k => s.Ball(c + V(k * 0.225f, 0, -0.01f), V(0.03f, 0.06f, 0.045f), 7, 5));
            b.Face(c, 0.228f, skin, Hex(0xFF3A2A), 0.16f, 0.17f);
            s.bone = Head;
            // A moustache, a combover, the crown of a "worker of the month" made of price tags.
            s.Paint(Hex(0x2A1A1C), 0.4f).Mirror(k => s.Cable(0.03f, 3, c + V(k * 0.01f, -0.045f, 0.235f), c + V(k * 0.09f, -0.06f, 0.225f), c + V(k * 0.17f, -0.03f, 0.19f)));
            for (int i = 0; i < 6; i++) s.Cable(0.014f, 3, c + V(-0.19f, 0.1f, 0.1f - i * 0.04f), c + V(-0.04f, 0.235f, 0.1f - i * 0.045f), c + V(0.17f, 0.15f, 0.08f - i * 0.04f));
            s.Paint(Gold(), 0.9f, 0.8f).Loft(12, 0, R(0, c.y + 0.155f, c.z - 0.01f, 0.196f, 0.196f, Head), R(0, c.y + 0.215f, c.z - 0.01f, 0.2f, 0.2f, Head));
            for (int i = 0; i < 7; i++) { float a = i * 0.8976f + 1.5708f; Vector3 p = V(Mathf.Cos(a) * 0.19f, c.y + 0.2f, c.z - 0.01f + Mathf.Sin(a) * 0.19f); s.Paint(Gold(), 0.9f, 0.8f).Tube(p, p + V(Mathf.Cos(a) * 0.03f, 0.13f, Mathf.Sin(a) * 0.03f), 0.052f, 0.006f, 4).Glow(Hex(0xFF3A4A), 0.9f).Ball(p + V(Mathf.Cos(a) * 0.03f, 0.14f, Mathf.Sin(a) * 0.03f), Vector3.one * 0.022f, 6, 5); }
            return b.Done();
        }

        static Color Gold() => Hex(0xF5B92E);

        /// <summary>Mutations by the id of their data. Each fits its own zombie. "Plate" parts disappear when a magnet tears them off.</summary>
        public static readonly Dictionary<string, Func<Part>> Mutations = new Dictionary<string, Func<Part>>
        {
            ["riot_walker"] = () => Wear("riot_walker", p => RiotShieldFront(p.Add("Spine", V(0, 0.02f, 0.42f)).s)),
            ["helmet_walker"] = () => Wear("helmet_walker", p => HardHat(p.Add("Head", V(0, 0.27f, 0.01f)).s, Vector3.zero, 0.185f)),
            ["toxic_walker"] = () => Wear("toxic_walker", p =>
            {
                Sculpt s = p.Add("Spine", V(0, 0.02f, -0.23f)).s;
                ToxicCan(s, V(0, -0.05f, 0), 0.8f);
                s.Paint(Rubber).Cable(0.022f, 4, V(0.1f, 0.4f, 0), V(0.22f, 0.46f, 0.06f), V(0.18f, 0.42f, 0.28f), V(0.05f, 0.4f, 0.34f));
                Sculpt h = p.Add("Head").s;
                h.Glow(Acid, 1, 0.3f).Ball(0.02f, 0.02f, 0.19f, 0.035f, 7, 5).Tube(V(0.02f, 0.02f, 0.2f), V(0.03f, -0.1f, 0.2f), 0.016f, 0.024f, 5).Tube(V(-0.05f, 0.03f, 0.18f), V(-0.05f, -0.05f, 0.19f), 0.012f, 0.018f, 5);
                Sculpt b = p.Add("Hips").s;
                b.Glow(Acid, 0.8f, 0.3f).Ball(0.13f, 0.12f, 0.08f, 0.035f, 7, 5).Ball(-0.14f, 0.16f, 0.02f, 0.045f, 7, 5).Ball(0.06f, 0.24f, -0.12f, 0.03f, 7, 5);
            }),
            ["rollerblade_runner"] = () => Wear("rollerblade_runner", p =>
            {
                foreach (string q in new[] { "FootL", "FootR" }) { Sculpt s = p.Add(q).s; s.Push(V(0, -0.07f, 0.045f), V(0, 180, 0), 1.0f); Skate(s, V(0, -0.075f, 0), false); s.Pop(); }
            }),
            ["claws_runner"] = () => Wear("claws_runner", p =>
            {
                foreach (string q in new[] { "HandL", "HandR" }) { Sculpt s = p.Add(q).s; s.Push(V(0, -0.04f, 0.01f), V(90, 0, 0), 1.15f); Claw(s); s.Pop(); }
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
                BarbedWire(p.Add("Spine", V(0, 0.22f, 0)).s, Vector3.zero, 0.47f, 5, 0.17f);
                foreach (string q in new[] { "ForeL", "ForeR" }) BarbedWire(p.Add(q, V(0, -0.14f, 0)).s, Vector3.zero, 0.18f, 3, 0.07f);
                Sculpt s = p.Add("Head").s;
                s.Paint(Steel, 0.8f, 0.8f);
                for (int i = 0; i < 5; i++) s.Tube(V(0, 0.26f - i * i * 0.01f, 0.13f - i * 0.05f), V(0, 0.42f - i * i * 0.014f, 0.12f - i * 0.07f), 0.026f, 0.001f, 6);
            }),
            ["siren_special"] = () => Wear("siren_special", p =>
            {
                Siren(p.Add("Head", V(0, 0.3f, 0)).s, Vector3.zero, 0.75f);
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
                ForkliftBattery(p.Add("Spine", V(0, 0.0f, -0.34f)).s, Vector3.zero, 0.72f);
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
