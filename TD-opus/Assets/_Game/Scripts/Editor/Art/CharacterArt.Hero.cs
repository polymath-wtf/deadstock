using System;
using System.Collections.Generic;
using UnityEngine;
using static TD.Editor.ItemArt;
using static TD.Editor.StoreStyle;

namespace TD.Editor
{
    /// <summary>
    /// The engineer after trailer/refs/concept-art-hero.png: faceted cloth, big gloves and boots, a pack with a bedroll.
    /// Everything on the chest is placed by <see cref="Chest"/>, so the vest, the pocket and the straps lie on one surface.
    /// </summary>
    public static partial class CharacterArt
    {
        static readonly Color HeroSkin = Hex(0xE2A177), Hair = Hex(0x64402B), Beard = Hex(0x55341F), Denim = Hex(0x475E98), Cuff = Hex(0x8291B4), Vest = Hex(0xFF7A1F), VestSeam = Hex(0xD9620F), Silver = Hex(0xB9BDC0),
            Scarf = Hex(0xCB2A26), Cargo = Hex(0x6B603C), CargoDark = Hex(0x594F31), Glove = Hex(0x5C3F31), GloveDark = Hex(0x462F26), Boot = Hex(0x4C3831), BootDark = Hex(0x3A2B28), Sole = Hex(0x33292A), Welt = Hex(0x8F6238),
            ToeCap = Hex(0x7D6C64), Pad = Hex(0x484852), Canvas = Hex(0x5F5A37), CanvasDark = Hex(0x4F4A2C), Webbing = Hex(0x4B3A2A), Roll = Hex(0xC9A070), RollDark = Hex(0x9C7447), Passport = Hex(0x6E1A24);

        // Joints of the rest pose: the legs stand apart, so the wide boots do not touch.
        const float HeroHip = 0.8f, HeroWaist = 0.9f, HeroNeck = 1.34f;
        static Vector3 HipAt(float k) => V(k * 0.1f, HeroHip, 0);
        static Vector3 KneeAt(float k) => V(k * 0.148f, 0.47f, 0);
        static Vector3 AnkleAt(float k) => V(k * 0.192f, 0.13f, 0);
        static Vector3 ShoulderAt(float k) => V(k * 0.19f, 1.25f, 0);
        static Vector3 ElbowAt(float k) => V(k * 0.262f, 1.03f, 0);
        static Vector3 WristAt(float k) => V(k * 0.286f, 0.83f, 0);

        public static Part Hero()
        {
            var root = new Part("hero") { skin = new Sculpt() };
            Part hips = root.Add("Hips", V(0, HeroHip, 0));
            Part spine = hips.Add("Spine", V(0, HeroWaist - HeroHip, 0));
            spine.Add("Head", V(0, HeroNeck - HeroWaist, 0));
            foreach (int k in new[] { -1, 1 })
            {
                string q = k < 0 ? "L" : "R";
                spine.Add("Arm" + q, ShoulderAt(k) - V(0, HeroWaist, 0)).Add("Fore" + q, ElbowAt(k) - ShoulderAt(k)).Add("Hand" + q, WristAt(k) - ElbowAt(k));
            }
            foreach (int k in new[] { -1, 1 })
            {
                string q = k < 0 ? "L" : "R";
                hips.Add("Leg" + q, HipAt(k) - V(0, HeroHip, 0)).Add("Shin" + q, KneeAt(k) - HipAt(k)).Add("Foot" + q, AnkleAt(k) - KneeAt(k));
            }
            Sculpt s = root.skin;
            HeroHips(s);
            HeroTorso(s);
            HeroPack(s);
            foreach (int k in new[] { -1, 1 })
            {
                HeroLeg(s, k);
                HeroBoot(s, k);
                HeroArm(s, k);
                HeroHand(s, k);
            }
            HeroHead(s);
            s.Ground(0.45f, 0.18f);
            return root;
        }

        // ---- Tools of the tailor

        static float Rough(int i) => Mathf.Repeat(Mathf.Sin(i * 12.9898f + 4.1f) * 43758.55f, 1);

        /// <summary>Direction 0 is the front, 90 is the right side. Boxy 1 is almost a box.</summary>
        static Vector3 Around(float angle, float rx, float rz, float boxy)
        {
            float a = angle * Mathf.Deg2Rad, x = Mathf.Sin(a), z = Mathf.Cos(a);
            float k = Mathf.Lerp(1, 1 / Mathf.Max(Mathf.Abs(x), Mathf.Abs(z)), boxy * 0.8f);
            return V(x * k * rx, 0, z * k * rz);
        }

        /// <summary>A sleeve or a trouser leg. Fold breaks the surface into the diamonds that bunched cloth makes.</summary>
        static void Cloth(Sculpt s, int sides, float boxy, float fold, bool caps, params Sculpt.Ring[] r)
        {
            var p = new Vector3[r.Length, sides];
            for (int j = 0; j < r.Length; j++)
                for (int i = 0; i < sides; i++)
                {
                    float f = j == 0 || j == r.Length - 1 ? 0 : fold * (((i + j) % 2 == 0 ? 0.4f : -0.4f) + (Rough(i * 7 + j * 31) * 2 - 1) * 1.1f);
                    p[j, i] = r[j].center + Around((i + 0.5f) * 360 / sides, r[j].radii.x * (1 + f), r[j].radii.y * (1 + f), boxy) + V(0, j == 0 || j == r.Length - 1 ? 0 : Mathf.Sin(i * 6.2832f / sides + j * 2.3f) * fold * 0.2f, 0);
                }
            s.Net(p, r, true, caps);
        }

        /// <summary>Flat band through points that lies on a surface with these normals.</summary>
        static void Strap(Sculpt s, float width, float thick, bool closed, params (Vector3 at, Vector3 up)[] path)
        {
            int n = path.Length;
            var p = new Vector3[closed ? n + 1 : n, 4];
            var r = new Sculpt.Ring[closed ? n + 1 : n];
            for (int j = 0; j < r.Length; j++)
            {
                int i = j % n;
                Vector3 before = path[closed ? (i + n - 1) % n : Mathf.Max(0, i - 1)].at, after = path[closed ? (i + 1) % n : Mathf.Min(n - 1, i + 1)].at;
                Vector3 up = path[i].up.normalized, side = Vector3.Cross(after - before, up).normalized * (width * 0.5f), at = path[i].at;
                p[j, 0] = at - side;
                p[j, 1] = at + side;
                p[j, 2] = at + side * 0.94f + up * thick;
                p[j, 3] = at - side * 0.94f + up * thick;
                r[j] = new Sculpt.Ring(0, 0, 0, 0, 0, s.bone);
            }
            s.Net(p, r, true, !closed);
        }

        /// <summary>Convex plate through points, thick along the push.</summary>
        static void Plate(Sculpt s, Vector3 push, params Vector3[] p)
        {
            Vector3 middle = push * 0.5f;
            foreach (Vector3 v in p) middle += v / p.Length;
            var top = new Vector3[p.Length];
            for (int i = 0; i < p.Length; i++) top[i] = p[i] + push;
            s.Face(middle, p).Face(middle, top);
            for (int i = 0; i < p.Length; i++) { int j = (i + 1) % p.Length; s.Face(middle, p[i], p[j], top[j], top[i]); }
        }

        /// <summary>Frame of a buckle in the xy plane.</summary>
        static void Buckle(Sculpt s, float w, float h, float bar, float depth)
        {
            s.Mirror(k => s.Box(k * (w - bar) * 0.5f, 0, 0, bar, h, depth, bar * 0.25f));
            s.Box(0, (h - bar) * 0.5f, 0, w - bar * 2, bar, depth, bar * 0.25f).Box(0, -(h - bar) * 0.5f, 0, w - bar * 2, bar, depth, bar * 0.25f);
        }

        static void Rivet(Sculpt s, float x, float y, float z, float r = 0.006f) => s.Paint(Steel, 0.7f, 0.5f).Tube(V(x, y, z - 0.002f), V(x, y, z + 0.004f), r, r * 0.6f, 6);

        /// <summary>Spike of hair: wide in the middle, sharp at the end, with a crest along the top.</summary>
        static void Lock(Sculpt s, Vector3 from, Vector3 bend, Vector3 tip, Vector3 up, float width, float thick)
        {
            Vector3 side = Vector3.Cross(tip - from, up).normalized;
            up = Vector3.Cross(side, tip - from).normalized;
            Vector3[] at = { from, bend, tip };
            float[] w = { width * 0.8f, width, 0.001f };
            var p = new Vector3[3, 4];
            var r = new Sculpt.Ring[3];
            for (int j = 0; j < 3; j++)
            {
                float t = w[j] / width * thick;
                p[j, 0] = at[j] + side * w[j] * 0.5f;
                p[j, 1] = at[j] + up * t;
                p[j, 2] = at[j] - side * w[j] * 0.5f;
                p[j, 3] = at[j] - up * t * 0.6f;
                r[j] = new Sculpt.Ring(0, 0, 0, 0, 0, s.bone);
            }
            s.Net(p, r);
        }

        // ---- Chest

        const float ChestBoxy = 0.35f;
        // Height, half width, half depth, shift: the outer side of the vest.
        static readonly float[,] chest =
        {
            { 0.935f, 0.176f, 0.128f, 0 }, { 0.965f, 0.196f, 0.145f, 0.002f }, { 1.06f, 0.192f, 0.144f, 0.004f }, { 1.155f, 0.2f, 0.156f, 0.008f }, { 1.235f, 0.19f, 0.146f, 0.004f }, { 1.29f, 0.155f, 0.12f, -0.004f }, { 1.33f, 0.1f, 0.085f, -0.006f }
        };

        static Vector3 Chest(float y, float angle, float over = 0)
        {
            int j = 0;
            while (j < chest.GetLength(0) - 2 && y > chest[j + 1, 0]) j++;
            float t = Mathf.Clamp01((y - chest[j, 0]) / (chest[j + 1, 0] - chest[j, 0]));
            float C(int c) => Mathf.Lerp(chest[j, c], chest[j + 1, c], t);
            return V(0, y, C(3)) + Around(angle, C(1) + over, C(2) + over, ChestBoxy);
        }

        static Vector3 ChestUp(float y, float angle) => Vector3.Cross(Chest(y, angle + 2) - Chest(y, angle - 2), Chest(y - 0.012f, angle) - Chest(y + 0.012f, angle)).normalized * -1;

        /// <summary>Frame on the chest: z looks out of the body, y is up.</summary>
        static Sculpt OnChest(Sculpt s, float y, float angle, float over = 0, float roll = 0) => s.Push(Matrix4x4.TRS(Chest(y, angle, over), Quaternion.LookRotation(ChestUp(y, angle)) * Quaternion.Euler(0, 0, roll), Vector3.one));

        /// <summary>Band of the vest between two heights and two angles.</summary>
        static void ChestBand(Sculpt s, float over, int cells, Func<float, float> from, Func<float, float> to, params float[] y)
        {
            int n = y.Length;
            var p = new Vector3[n + 2, cells + 3];
            var r = new Sculpt.Ring[n + 2];
            for (int j = 0; j < n + 2; j++)
            {
                float h = y[Mathf.Clamp(j - 1, 0, n - 1)], a = from(h), b = to(h);
                bool rim = j == 0 || j == n + 1;
                // The first and the last row and column turn inside, so the edge looks thick.
                for (int i = 0; i < cells + 3; i++) p[j, i] = Chest(h, Mathf.Lerp(a, b, (i - 1) / (float)cells), rim || i == 0 || i == cells + 2 ? over - 0.02f : over);
                r[j] = new Sculpt.Ring(0, 0, 0, 0, 0, Spine);
            }
            s.Net(p, r, false, false, V(0, (y[0] + y[n - 1]) * 0.5f, 0));
        }

        /// <summary>Half of the opening of the vest in degrees: narrow at the belt, wide at the collar.</summary>
        static float Open(float y) => Mathf.Lerp(12, 21, Mathf.InverseLerp(0.95f, 1.24f, y)) + Mathf.Max(0, y - 1.24f) * 330;

        static (Vector3, Vector3) OnStrap(float y, float angle) => (Chest(y, angle, 0.001f), ChestUp(y, angle));

        /// <summary>Path of a shoulder strap: over the shoulder, down the chest and under the arm to the pack.</summary>
        static (Vector3, Vector3)[] ShoulderStrap(float k, float over = 0)
        {
            (Vector3, Vector3) P(float y, float a, float more = 0) { (Vector3 at, Vector3 up) = OnStrap(y, k * a); return (at + up * (over + more), up); }
            return new[]
            {
                (V(k * 0.105f, 1.27f, -0.135f), V(0, 0.5f, -1)), (V(k * 0.115f, 1.325f + over, -0.075f), V(0, 1, -0.5f)), (V(k * 0.122f, 1.338f + over, -0.01f), V(k * 0.2f, 1, 0.1f)), (V(k * 0.128f, 1.315f + over * 0.7f, 0.06f + over * 0.5f), V(k * 0.2f, 1, 0.8f)),
                P(1.26f, 44, 0.008f), P(1.2f, 47, 0.002f), P(1.12f, 54), P(1.05f, 62), P(1.01f, 85), P(1, 115), (V(k * 0.14f, 1, -0.15f), V(k, 0, -0.6f))
            };
        }

        static void HeroTorso(Sculpt s)
        {
            s.bone = Spine;
            // Shirt under the vest.
            var shirt = new List<Sculpt.Ring>();
            for (int j = 0; j < chest.GetLength(0); j++) shirt.Add(R(0, chest[j, 0], chest[j, 3], chest[j, 1] - 0.013f, chest[j, 2] - 0.013f, j == 0 ? Hips : Spine, Spine, j == 0 ? 0.5f : 0));
            s.Paint(Denim, 0.12f);
            Cloth(s, 16, ChestBoxy, 0.012f, true, shirt.ToArray());
            // Placket with buttons.
            var front = new List<(Vector3, Vector3)>();
            foreach (float y in new[] { 0.94f, 0.965f, 1.06f, 1.155f, 1.235f, 1.285f }) front.Add((Chest(y, 0, -0.016f), ChestUp(y, 0)));
            s.Paint(Hex(0x3F548A), 0.12f);
            Strap(s, 0.036f, 0.008f, false, front.ToArray());
            for (int i = 0; i < 5; i++) { OnChest(s, 0.985f + i * 0.055f, 0, -0.006f).Paint(Brass, 0.6f, 0.5f).Tube(Vector3.zero, V(0, 0, 0.004f), 0.0065f, 0.005f, 6).Pop(); }

            // Open vest: one band from the right edge around the back to the left one.
            s.Paint(Vest, 0.15f);
            ChestBand(s, 0, 15, Open, y => 360 - Open(y), 0.938f, 0.965f, 1.06f, 1.155f, 1.235f, 1.29f, 1.318f);
            s.Paint(VestSeam, 0.15f);
            ChestBand(s, 0.003f, 15, Open, y => 360 - Open(y), 0.938f, 0.953f);
            s.Mirror(k => { float side = k; ChestBand(s, 0.004f, 1, y => side * Open(y), y => side * (Open(y) + 4.5f), 0.94f, 0.965f, 1.06f, 1.155f, 1.235f, 1.29f, 1.31f); });
            s.Glow(Silver, 0.1f);
            ChestBand(s, 0.0055f, 15, y => Open(y) + 0.5f, y => 359.5f - Open(y), 1.03f, 1.06f, 1.085f);

            // Pocket with the passport on the left.
            OnChest(s, 1.1f, -31, 0.004f).Paint(Vest, 0.15f).Box(0, 0, 0.007f, 0.098f, 0.1f, 0.018f, 0.007f).Paint(VestSeam, 0.15f).Box(0, 0.042f, 0.014f, 0.102f, 0.02f, 0.012f, 0.003f).Box(0, -0.045f, 0.012f, 0.09f, 0.004f, 0.01f, 0).Pop();
            OnChest(s, 1.166f, -31, 0.004f, 2).Paint(Passport, 0.3f).Box(0, 0, 0.004f, 0.082f, 0.08f, 0.014f, 0.004f).Paint(Hex(0xE6B24C), 0.6f, 0.5f).Push(V(0, 0.012f, 0.0125f), V(90, 0, 0)).Torus(Vector3.zero, 0.0135f, 0.003f, 10, 4);
            for (int i = 0; i < 6; i++) { float a = i * 60 * Mathf.Deg2Rad; s.Box(Mathf.Cos(a) * 0.018f, 0, Mathf.Sin(a) * 0.018f, 0.006f, 0.005f, 0.006f, 0); }
            s.Box(0, 0, 0, 0.006f, 0.005f, 0.012f, 0).Pop().Pop();

            // Shoulder straps with buckles.
            s.Mirror(k =>
            {
                s.Paint(Webbing, 0.15f);
                Strap(s, 0.044f, 0.013f, false, ShoulderStrap(k));
                s.Paint(CanvasDark, 0.15f);
                (Vector3, Vector3)[] whole = ShoulderStrap(k, 0.007f);
                Strap(s, 0.052f, 0.012f, false, whole[0], whole[1], whole[2], whole[3], whole[4]);
                OnChest(s, 1.225f, k * 45, 0.019f, k * 4).Paint(Steel, 0.7f, 0.5f);
                Buckle(s, 0.064f, 0.05f, 0.011f, 0.012f);
                s.Box(0, 0, 0.002f, 0.008f, 0.04f, 0.008f, 0.002f).Pop();
            });

            // Collar: two flaps that lie on the vest.
            s.Paint(Denim, 0.12f).Mirror(k =>
            {
                Plate(s, V(k * 0.004f, 0.01f, 0.01f), V(k * 0.074f, 1.375f, -0.02f), V(k * 0.082f, 1.362f, 0.05f), V(k * 0.05f, 1.315f, 0.122f), V(k * 0.088f, 1.245f, 0.148f), V(k * 0.128f, 1.3f, 0.085f), V(k * 0.12f, 1.335f, -0.01f));
            });
            Plate(s, V(0, 0.008f, -0.01f), V(-0.074f, 1.375f, -0.02f), V(0.074f, 1.375f, -0.02f), V(0.12f, 1.335f, -0.01f), V(0.08f, 1.3f, -0.115f), V(-0.08f, 1.3f, -0.115f), V(-0.12f, 1.335f, -0.01f));

            // Neckerchief: a crumpled roll and a corner on the chest.
            s.Paint(Scarf, 0.12f);
            Cloth(s, 12, 0, 0.09f, true, R(0, 1.3f, 0.008f, 0.07f, 0.085f, Spine), R(0, 1.325f, 0.012f, 0.08f, 0.1f, Spine), R(0, 1.36f, 0.01f, 0.078f, 0.096f, Spine), R(0, 1.385f, 0.004f, 0.075f, 0.08f, Spine, Head, 0.3f), R(0, 1.392f, 0, 0.066f, 0.066f, Spine, Head, 0.3f));
            Vector3 tip = V(0.004f, 1.215f, 0.168f), l = V(-0.062f, 1.345f, 0.084f), r = V(0.062f, 1.345f, 0.084f), top = V(0, 1.362f, 0.11f), mid = V(-0.006f, 1.3f, 0.158f), back = V(0, 1.28f, 0.02f);
            s.Face(back, l, top, mid).Face(back, top, r, mid).Face(back, l, mid, tip).Face(back, mid, r, tip).Face(V(0, 1.4f, 0.1f), l, tip, r);
            s.Box(V(0, 1.352f, -0.098f), V(0.04f, 0.034f, 0.03f), 0.01f);
            s.Mirror(k => Lock(s, V(k * 0.006f, 1.352f, -0.1f), V(k * 0.036f, 1.345f, -0.125f), V(k * 0.07f, 1.31f + k * 0.012f, -0.15f), Vector3.back, 0.036f, 0.01f));
            s.bone = 0;
        }

        // ---- Pack

        static void HeroPack(Sculpt s)
        {
            s.bone = Spine;
            const float w = 0.27f, back = -0.32f;
            s.Paint(Canvas, 0.12f).Box(0, 1.105f, -0.228f, w, 0.275f, 0.184f, 0.024f);
            // Lid that hangs over the back, lower pocket with a clasp.
            s.Paint(CanvasDark, 0.12f).Box(0, 1.238f, -0.23f, w + 0.012f, 0.03f, 0.196f, 0.01f).Box(0, 1.205f, back - 0.004f, w + 0.008f, 0.05f, 0.014f, 0.005f);
            s.Paint(Canvas, 0.12f).Box(0, 1.065f, back - 0.014f, 0.218f, 0.155f, 0.04f, 0.012f);
            s.Paint(CanvasDark, 0.12f).Wedge(V(0, 1.095f, back - 0.034f), new Vector2(0.226f, 0.018f), new Vector2(0.226f, 0.03f), 0.055f, new Vector2(0, 0.012f));
            s.Paint(Leather, 0.25f).Mirror(k =>
            {
                s.Box(k * 0.118f, 0.984f, -0.228f, 0.044f, 0.044f, 0.192f, 0.008f).Box(k * 0.099f, 1.002f, back - 0.017f, 0.03f, 0.034f, 0.042f, 0.006f);
                s.Push(V(k * 0.118f, 0.988f, -0.325f), V(0, 180, 0));
                Rivet(s, 0, 0, 0);
                s.Pop().Push(V(k * 0.1f, 1.133f, back - 0.044f), V(0, 180, 0));
                Rivet(s, 0, 0, 0);
                s.Pop().Paint(Leather, 0.25f);
            });
            s.Push(V(0, 1.085f, back - 0.044f), V(0, 180, 0)).Paint(Steel, 0.65f, 0.45f).Box(0, 0.028f, 0, 0.05f, 0.026f, 0.014f, 0.004f);
            Buckle(s, 0.044f, 0.056f, 0.01f, 0.014f);
            s.Pop();
            // Side pocket on the left with a brass loop.
            s.Paint(CanvasDark, 0.12f).Box(-0.148f, 1.05f, -0.232f, 0.036f, 0.13f, 0.12f, 0.012f).Paint(Canvas, 0.12f).Box(-0.152f, 1.103f, -0.232f, 0.038f, 0.036f, 0.126f, 0.008f).Paint(Brass, 0.6f, 0.5f).Box(-0.173f, 1.09f, -0.232f, 0.008f, 0.036f, 0.022f, 0.002f);

            // Bedroll: the ends show the turns.
            Vector3 roll = V(0, 1.328f, -0.236f);
            const float rr = 0.076f, half = 0.205f;
            s.Paint(Roll, 0.08f);
            s.Push(roll, V(0, 0, -90));
            Cloth(s, 12, 0, 0.025f, false, R(0, -half, 0, rr * 0.9f, rr * 0.9f, Spine), R(0, -half + 0.012f, 0, rr, rr, Spine), R(0, -0.095f, 0, rr, rr, Spine), R(0, -0.07f, 0, rr * 0.95f, rr * 0.95f, Spine), R(0, 0, 0, rr * 1.03f, rr * 1.03f, Spine), R(0, 0.07f, 0, rr * 0.95f, rr * 0.95f, Spine), R(0, 0.095f, 0, rr, rr, Spine), R(0, half - 0.012f, 0, rr, rr, Spine), R(0, half, 0, rr * 0.9f, rr * 0.9f, Spine));
            s.Pop();
            s.Mirror(k =>
            {
                s.Paint(Roll, 0.08f).Tube(roll + V(k * (half - 0.02f), 0, 0), roll + V(k * (half - 0.003f), 0, 0), rr * 0.88f, -1, 12);
                s.Paint(RollDark, 0.08f);
                Vector3 last = Vector3.zero;
                for (int i = 0; i <= 20; i++)
                {
                    float a = i * 0.62f, d = rr * (0.1f + 0.72f * i / 20);
                    Vector3 at = roll + V(k * (half - 0.001f), Mathf.Sin(a) * d, Mathf.Cos(a) * d);
                    if (i > 0) s.Tube(last, at, 0.0048f, -1, 4, false);
                    last = at;
                }
                // Straps around the roll go down to the lid.
                s.Paint(Webbing, 0.2f);
                var ring = new (Vector3, Vector3)[12];
                for (int i = 0; i < 12; i++) { float a = i * 30 * Mathf.Deg2Rad; Vector3 d = V(0, Mathf.Sin(a), Mathf.Cos(a)); ring[i] = (roll + V(k * 0.078f, 0, 0) + d * (rr * 0.98f), d); }
                Strap(s, 0.032f, 0.009f, true, ring);
                Strap(s, 0.032f, 0.01f, false, (V(k * 0.078f, 1.33f, -0.314f), Vector3.back), (V(k * 0.078f, 1.25f, -0.331f), Vector3.back), (V(k * 0.078f, 1.165f, -0.334f), Vector3.back));
                s.Push(V(k * 0.078f, 1.212f, -0.344f), V(0, 180, 0)).Paint(Steel, 0.7f, 0.5f);
                Buckle(s, 0.046f, 0.034f, 0.008f, 0.01f);
                s.Pop();
            });

            // Wrench in a loop, turned a little to the back so it is seen from there too.
            s.Push(V(0.163f, 1.115f, -0.245f), V(0, 118, 0)).Paint(Steel, 0.6f, 0.5f);
            s.Extrude(0.02f, 0.004f, -0.013f, -0.12f, 0.013f, -0.12f, 0.018f, -0.105f, 0.013f, -0.085f, 0.012f, 0.07f, 0.036f, 0.092f, 0.041f, 0.125f, 0.024f, 0.15f, 0.014f, 0.146f, 0.016f, 0.112f, 0, 0.1f, -0.016f, 0.112f, -0.014f, 0.146f, -0.024f, 0.15f, -0.041f, 0.125f, -0.036f, 0.092f, -0.012f, 0.07f, -0.013f, -0.085f, -0.018f, -0.105f);
            s.Paint(Leather, 0.25f).Box(0, -0.035f, 0, 0.048f, 0.034f, 0.034f, 0.006f);
            Rivet(s, 0, -0.035f, 0.017f);
            s.Pop();
            s.bone = 0;
        }

        // ---- Hips and belt

        static void HeroHips(Sculpt s)
        {
            s.Paint(Cargo, 0.1f);
            Cloth(s, 14, 0.35f, 0.02f, true, R(0, 0.735f, 0, 0.09f, 0.085f, Hips), R(0, 0.765f, 0, 0.165f, 0.118f, Hips), R(0, 0.82f, -0.004f, 0.186f, 0.134f, Hips), R(0, 0.87f, 0, 0.176f, 0.126f, Hips), R(0, 0.905f, 0, 0.168f, 0.12f, Hips));
            s.Paint(Leather, 0.35f);
            Cloth(s, 16, 0.35f, 0, true, R(0, 0.888f, 0, 0.178f, 0.13f, Hips), R(0, 0.936f, 0, 0.176f, 0.128f, Hips));
            s.bone = Hips;
            Vector3 B(float a, float over) => V(0, 0.912f, 0) + Around(a, 0.178f + over, 0.13f + over, 0.35f);
            Sculpt On(float a, float over, float y = 0) => s.Push(B(a, over) + V(0, y, 0), V(0, Mathf.Atan2(B(a, 0).x / 0.0317f, B(a, 0).z / 0.0169f) * Mathf.Rad2Deg, 0));
            // Buckle.
            s.Push(V(0, 0.912f, 0.134f)).Paint(GloveDark, 0.3f).Box(0, 0, 0, 0.06f, 0.046f, 0.014f, 0.003f).Paint(Steel, 0.7f, 0.5f);
            Buckle(s, 0.076f, 0.068f, 0.013f, 0.022f);
            s.Box(0.008f, 0, 0.01f, 0.04f, 0.008f, 0.008f, 0.002f).Pop();
            // Loops of the trousers.
            foreach (float a in new[] { 34f, -34f, 105f, -105f, 150f, -150f, 180f }) On(a, 0.004f).Paint(CargoDark, 0.1f).Box(0, -0.002f, 0, 0.02f, 0.062f, 0.012f, 0.003f).Pop();
            // Pouch and ring on the right, a tab on the left.
            On(72, 0.02f, -0.06f).Paint(Glove, 0.25f).Box(0, 0, 0.004f, 0.082f, 0.115f, 0.05f, 0.012f).Paint(GloveDark, 0.25f).Box(0, 0.034f, 0.008f, 0.088f, 0.052f, 0.054f, 0.01f);
            Rivet(s, 0, 0.02f, 0.036f, 0.008f);
            s.Pop();
            On(40, 0.012f, -0.046f).Paint(Steel, 0.7f, 0.6f).Push(Vector3.zero, V(90, 0, 0)).Torus(Vector3.zero, 0.019f, 0.0042f, 10, 5).Pop().Pop();
            On(-58, 0.008f, -0.052f).Paint(CargoDark, 0.1f).Box(0, 0, 0, 0.052f, 0.085f, 0.016f, 0.005f);
            Rivet(s, 0, -0.024f, 0.008f, 0.005f);
            s.Pop();
            // Fly and back pockets.
            s.Paint(CargoDark, 0.1f).Push(V(-0.006f, 0.842f, 0.1335f), V(-3, 0, 0)).Box(0, 0, 0, 0.006f, 0.09f, 0.006f, 0).Box(0.024f, 0.006f, -0.001f, 0.005f, 0.078f, 0.006f, 0).Pop();
            s.Mirror(k => s.Push(V(k * 0.085f, 0.835f, -0.133f), V(0, k * 8, k * -4)).Box(0, 0, 0, 0.09f, 0.014f, 0.012f, 0.003f).Pop());
            s.bone = 0;
        }

        // ---- Legs

        static void HeroLeg(Sculpt s, int k)
        {
            int l = Bone(LegL, k), n = Bone(ShinL, k), f = Bone(FootL, k);
            Vector3 knee = KneeAt(k);
            s.Paint(Cargo, 0.1f);
            Cloth(s, 12, 0.3f, 0.035f, true,
                R(k * 0.086f, 0.862f, -0.002f, 0.082f, 0.112f, Hips), R(k * 0.094f, 0.8f, -0.004f, 0.1f, 0.124f, Hips, l, 0.5f), R(k * 0.107f, 0.72f, 0, 0.103f, 0.119f, l), R(k * 0.12f, 0.64f, 0.002f, 0.097f, 0.11f, l),
                R(k * 0.132f, 0.565f, 0.004f, 0.087f, 0.098f, l, n, 0.12f), R(k * 0.139f, 0.51f, 0.006f, 0.08f, 0.09f, l, n, 0.35f), R(k * 0.144f, 0.455f, 0.004f, 0.079f, 0.088f, n, l, 0.35f));
            // Below the knee the cloth bunches over the boot.
            Cloth(s, 12, 0.2f, 0.075f, true,
                R(k * 0.143f, 0.47f, 0.004f, 0.079f, 0.088f, n, l, 0.4f), R(k * 0.153f, 0.425f, -0.002f, 0.086f, 0.094f, n), R(k * 0.161f, 0.375f, -0.006f, 0.1f, 0.105f, n), R(k * 0.168f, 0.33f, -0.002f, 0.092f, 0.098f, n),
                R(k * 0.174f, 0.292f, 0.002f, 0.104f, 0.11f, n), R(k * 0.178f, 0.25f, 0.002f, 0.1f, 0.108f, n, f, 0.1f), R(k * 0.18f, 0.226f, 0, 0.082f, 0.09f, n, f, 0.2f));

            // Cargo pocket with a flap.
            s.bone = l;
            s.Push(V(k * 0.117f, 0.655f, 0.004f), V(0, k * 68, 0)).Push(V(0, 0, 0.1f), V(4, 0, k * -8));
            s.Paint(Cargo, 0.1f).Box(0, -0.012f, 0.008f, 0.15f, 0.17f, 0.044f, 0.012f);
            s.Paint(CargoDark, 0.1f).Wedge(V(0, 0.028f, 0.012f), new Vector2(0.162f, 0.054f), new Vector2(0.158f, 0.04f), 0.055f, new Vector2(0, -0.004f));
            s.Box(-0.066f, -0.05f, 0.03f, 0.005f, 0.085f, 0.004f, 0).Box(0.066f, -0.05f, 0.03f, 0.005f, 0.085f, 0.004f, 0);
            Rivet(s, -0.055f, 0.045f, 0.0385f);
            Rivet(s, 0.055f, 0.045f, 0.0385f);
            s.Pop().Pop();

            // Knee pad: a bent plate held by a strap.
            s.bone = n;
            s.Paint(Webbing, 0.2f);
            var ring = new (Vector3, Vector3)[12];
            for (int i = 0; i < 12; i++) { Vector3 d = Around(i * 30, 0.083f, 0.092f, 0.3f); ring[i] = (V(knee.x, 0.492f, 0.005f) + d, d); }
            Strap(s, 0.034f, 0.009f, true, ring);
            s.Push(V(knee.x, 0.487f, 0.092f), V(0, k * 8, 0));
            var pad = new Vector3[6, 7];
            float[] py = { -0.088f, -0.074f, -0.03f, 0.03f, 0.068f, 0.082f }, pw = { 0.044f, 0.058f, 0.064f, 0.066f, 0.06f, 0.046f }, pz = { 0.002f, 0.022f, 0.036f, 0.036f, 0.024f, 0.004f };
            float[] px = { -1.05f, -1, -0.62f, 0, 0.62f, 1, 1.05f }, bend = { -0.045f, -0.02f, -0.002f, 0.002f, -0.002f, -0.02f, -0.045f };
            var pr = new Sculpt.Ring[6];
            for (int j = 0; j < 6; j++) { pr[j] = R(0, 0, 0, 0, 0, n); for (int i = 0; i < 7; i++) pad[j, i] = V(px[i] * pw[j], py[j], pz[j] + bend[i]); }
            s.Paint(Pad, 0.45f, 0.25f).Net(pad, pr, false, false, V(0, 0, -0.06f));
            foreach (int q in new[] { -1, 1 }) { Rivet(s, q * 0.044f, 0.05f, 0.026f, 0.0075f); Rivet(s, q * 0.043f, -0.05f, 0.026f, 0.0075f); }
            s.Pop();
            s.bone = 0;
        }

        /// <summary>Row of a boot by its heel, toe and half width.</summary>
        static Sculpt.Ring Row(float y, float heel, float toe, float w, int bone, int other = 0, float blend = 0) => R(0, y, (toe + heel) * 0.5f, w, (toe - heel) * 0.5f, bone, other, blend);

        static void HeroBoot(Sculpt s, int k)
        {
            int n = Bone(ShinL, k), f = Bone(FootL, k);
            Vector3 a = AnkleAt(k);
            s.Push(V(a.x, 0, 0), V(0, k * 11, 0));
            s.bone = f;
            s.Paint(Sole, 0.2f);
            Cloth(s, 14, 0.62f, 0, true, Row(0.02f, -0.108f, 0.246f, 0.1f, f), Row(0.052f, -0.108f, 0.25f, 0.102f, f));
            // Lugs under the edge.
            for (int i = 0; i < 6; i++)
            {
                float z = -0.085f + i * 0.058f, w = i == 0 || i == 5 ? 0.082f : 0.097f;
                if (i == 2) continue;
                s.Mirror(q => s.Box(q * (w - 0.026f), 0.018f, z, 0.056f, 0.036f, 0.04f, 0.005f));
            }
            s.Box(0, 0.018f, 0.232f, 0.09f, 0.036f, 0.03f, 0.005f).Box(0, 0.018f, -0.098f, 0.08f, 0.036f, 0.02f, 0.005f);
            s.Paint(Welt, 0.25f);
            Cloth(s, 14, 0.62f, 0, true, Row(0.05f, -0.104f, 0.246f, 0.098f, f), Row(0.062f, -0.104f, 0.246f, 0.098f, f));
            s.Paint(Boot, 0.25f);
            Cloth(s, 14, 0.5f, 0.012f, true, Row(0.058f, -0.1f, 0.235f, 0.094f, f), Row(0.1f, -0.103f, 0.236f, 0.096f, f), Row(0.135f, -0.1f, 0.18f, 0.088f, f), Row(0.17f, -0.095f, 0.115f, 0.08f, f, n, 0.2f), Row(0.205f, -0.092f, 0.092f, 0.078f, f, n, 0.5f), Row(0.25f, -0.082f, 0.08f, 0.07f, n), Row(0.262f, -0.07f, 0.068f, 0.058f, n));
            // Worn toe cap and heel.
            s.Paint(ToeCap, 0.45f, 0.3f);
            Cloth(s, 12, 0.35f, 0.01f, true, Row(0.06f, 0.085f, 0.25f, 0.1f, f), Row(0.1f, 0.085f, 0.253f, 0.1f, f), Row(0.13f, 0.09f, 0.222f, 0.084f, f), Row(0.147f, 0.1f, 0.17f, 0.05f, f));
            s.Paint(BootDark, 0.25f);
            Cloth(s, 10, 0.5f, 0, true, Row(0.06f, -0.109f, -0.03f, 0.088f, f), Row(0.12f, -0.108f, -0.04f, 0.086f, f), Row(0.15f, -0.103f, -0.06f, 0.06f, f));
            // Tongue and laces on the slope.
            Vector3 low = V(0, 0.142f, 0.166f), high = V(0, 0.212f, 0.088f), up = V(0, 0.745f, 0.667f);
            Strap(s, 0.07f, 0.008f, false, (low, up), (high, up), (V(0, 0.24f, 0.082f), V(0, 0.2f, 1)));
            for (int i = 0; i < 4; i++)
            {
                Vector3 at = Vector3.Lerp(low, high, 0.12f + i * 0.25f) + up * 0.01f;
                s.Paint(Hex(0x6B4A36), 0.2f).Tube(at - V(0.036f, 0, 0), at + V(0.036f, 0.004f, 0), 0.0065f, -1, 5, true, true);
                s.Paint(Brass, 0.6f, 0.5f).Mirror(q => s.Tube(at + V(q * 0.036f, 0, 0) - up * 0.006f, at + V(q * 0.036f, 0, 0) + up * 0.004f, 0.009f, 0.006f, 6));
            }
            // Ankle strap, its end looks outside.
            s.Paint(BootDark, 0.3f);
            Cloth(s, 14, 0.5f, 0, true, Row(0.186f, -0.103f, 0.108f, 0.088f, f, n, 0.5f), Row(0.224f, -0.104f, 0.106f, 0.089f, f, n, 0.6f));
            s.bone = n;
            s.Paint(Boot, 0.3f).Box(k * 0.09f, 0.205f, 0.03f, 0.014f, 0.046f, 0.06f, 0.005f);
            s.Push(V(k * 0.096f, 0.205f, 0.03f), V(0, 90 * k, 0));
            Rivet(s, 0, 0, 0.001f, 0.008f);
            s.Pop().Pop();
            s.bone = 0;
        }

        // ---- Arms

        static void HeroArm(Sculpt s, int k)
        {
            int a = Bone(ArmL, k), f = Bone(ForeL, k), h = Bone(HandL, k);
            s.Paint(HeroSkin, 0.2f);
            Cloth(s, 10, 0.1f, 0.012f, true, R(k * 0.258f, 1.06f, 0, 0.052f, 0.055f, a), R(k * 0.264f, 1.015f, 0, 0.055f, 0.058f, f, a, 0.4f), R(k * 0.271f, 0.965f, 0.002f, 0.056f, 0.06f, f), R(k * 0.278f, 0.905f, 0, 0.047f, 0.05f, f), R(k * 0.284f, 0.85f, 0, 0.04f, 0.044f, f, h, 0.2f));
            s.Paint(Denim, 0.12f);
            Cloth(s, 12, 0.12f, 0.04f, true,
                R(k * 0.13f, 1.318f, -0.004f, 0.03f, 0.045f, Spine, a, 0.3f), R(k * 0.16f, 1.305f, -0.004f, 0.052f, 0.066f, Spine, a, 0.5f), R(k * 0.183f, 1.268f, 0, 0.069f, 0.082f, a, Spine, 0.35f), R(k * 0.203f, 1.22f, 0, 0.076f, 0.086f, a, Spine, 0.1f),
                R(k * 0.222f, 1.17f, 0, 0.079f, 0.086f, a), R(k * 0.236f, 1.13f, 0, 0.074f, 0.081f, a), R(k * 0.247f, 1.098f, 0, 0.081f, 0.084f, a));
            // The rolled sleeve is thick and shows the pale inside.
            s.Paint(Cuff, 0.12f);
            Cloth(s, 12, 0.12f, 0.03f, true, R(k * 0.249f, 1.112f, 0, 0.076f, 0.08f, a), R(k * 0.252f, 1.1f, 0, 0.09f, 0.094f, a), R(k * 0.256f, 1.072f, 0, 0.093f, 0.097f, a), R(k * 0.258f, 1.062f, 0, 0.088f, 0.092f, a), R(k * 0.262f, 1.04f, 0, 0.09f, 0.094f, a, f, 0.15f), R(k * 0.266f, 1.012f, 0, 0.084f, 0.088f, a, f, 0.25f), R(k * 0.267f, 1.006f, 0, 0.066f, 0.07f, a, f, 0.25f));
        }

        static void HeroHand(Sculpt s, int k)
        {
            int f = Bone(ForeL, k), h = Bone(HandL, k);
            Vector3 w = WristAt(k);
            s.Paint(Glove, 0.22f);
            Cloth(s, 12, 0.2f, 0.02f, true, R(k * 0.277f, 0.912f, 0, 0.061f, 0.067f, f), R(k * 0.28f, 0.88f, 0, 0.06f, 0.066f, f), R(k * 0.284f, 0.845f, 0, 0.049f, 0.058f, f, h, 0.4f), R(k * 0.287f, 0.815f, 0, 0.044f, 0.057f, h));
            s.Paint(GloveDark, 0.25f);
            Cloth(s, 12, 0.2f, 0, true, R(k * 0.278f, 0.897f, 0, 0.066f, 0.072f, f), R(k * 0.281f, 0.866f, 0, 0.063f, 0.069f, f));
            s.bone = f;
            s.Paint(Glove, 0.3f).Box(k * 0.344f, 0.882f, 0.012f, 0.012f, 0.038f, 0.05f, 0.004f);
            s.bone = h;
            s.Push(w + V(0, 0.006f, 0), default, 1.08f);
            // Palm: narrow at the wrist, wide at the knuckles. The grip of a weapon goes through it along z.
            s.Paint(Glove, 0.22f);
            Cloth(s, 10, 0.55f, 0.015f, true, R(k * 0.002f, 0.004f, 0, 0.038f, 0.05f, h), R(k * 0.008f, -0.035f, 0.002f, 0.043f, 0.062f, h), R(k * 0.008f, -0.08f, 0.004f, 0.043f, 0.068f, h), R(k * 0.004f, -0.105f, 0.004f, 0.036f, 0.064f, h));
            s.Paint(GloveDark, 0.25f).Push(V(k * 0.052f, -0.044f, 0.002f), V(0, 0, k * 3)).Box(0, 0, 0, 0.012f, 0.052f, 0.066f, 0.005f).Pop();
            s.Box(k * 0.045f, -0.09f, 0.004f, 0.016f, 0.02f, 0.118f, 0.006f);
            s.Paint(Glove, 0.22f);
            for (int i = 0; i < 4; i++)
            {
                float z = 0.052f - i * 0.0325f, len = i == 1 ? 1.08f : i == 3 ? 0.86f : 1;
                Vector3 a = V(k * 0.022f, -0.092f, z), b = V(k * 0.014f, -0.132f * len, z * 1.02f), c = V(-k * 0.022f, -0.152f * len, z), d = V(-k * 0.052f, -0.128f * len, z * 0.95f);
                s.Tube(a, b, 0.0205f, 0.0195f, 6, true, true).Tube(b + (a - b) * 0.12f, c, 0.0195f, 0.0175f, 6, true, true).Tube(c + (b - c) * 0.12f, d, 0.0178f, 0.0135f, 6, true, true);
            }
            Vector3 t0 = V(-k * 0.004f, -0.03f, 0.05f), t1 = V(-k * 0.028f, -0.066f, 0.078f), t2 = V(-k * 0.052f, -0.104f, 0.066f);
            s.Tube(t0, t1, 0.026f, 0.021f, 6, true, true).Tube(t1 + (t0 - t1) * 0.12f, t2, 0.021f, 0.0145f, 6, true, true);
            s.Pop();
            s.bone = 0;
        }

        // ---- Head

        // Half of the face from the middle of the front to the middle of the back: height over the eyes, then x and z.
        static readonly float[] skullY = { -0.13f, -0.108f, -0.072f, -0.042f, -0.008f, 0.02f, 0.044f, 0.09f, 0.128f, 0.146f };
        static readonly float[,] skull =
        {
            { 0, 0.074f, 0.022f, 0.07f, 0.036f, 0.056f, 0.046f, 0.026f, 0.048f, -0.012f, 0.044f, -0.045f, 0.026f, -0.062f, 0, -0.066f },
            { 0, 0.1f, 0.028f, 0.095f, 0.046f, 0.076f, 0.064f, 0.034f, 0.069f, -0.012f, 0.06f, -0.055f, 0.035f, -0.078f, 0, -0.084f },
            { 0, 0.1f, 0.03f, 0.094f, 0.056f, 0.072f, 0.077f, 0.03f, 0.08f, -0.02f, 0.071f, -0.068f, 0.04f, -0.093f, 0, -0.1f },
            { 0, 0.104f, 0.029f, 0.097f, 0.061f, 0.075f, 0.083f, 0.031f, 0.085f, -0.02f, 0.078f, -0.075f, 0.045f, -0.104f, 0, -0.111f },
            { 0, 0.102f, 0.027f, 0.095f, 0.066f, 0.08f, 0.088f, 0.033f, 0.088f, -0.02f, 0.083f, -0.08f, 0.048f, -0.112f, 0, -0.12f },
            { 0, 0.098f, 0.022f, 0.088f, 0.067f, 0.073f, 0.087f, 0.034f, 0.088f, -0.02f, 0.084f, -0.082f, 0.05f, -0.115f, 0, -0.123f },
            { 0, 0.107f, 0.026f, 0.103f, 0.066f, 0.084f, 0.087f, 0.035f, 0.088f, -0.02f, 0.084f, -0.082f, 0.05f, -0.115f, 0, -0.123f },
            { 0, 0.101f, 0.028f, 0.096f, 0.061f, 0.077f, 0.081f, 0.032f, 0.084f, -0.02f, 0.079f, -0.077f, 0.047f, -0.107f, 0, -0.114f },
            { 0, 0.07f, 0.02f, 0.066f, 0.045f, 0.052f, 0.06f, 0.022f, 0.063f, -0.02f, 0.058f, -0.06f, 0.034f, -0.082f, 0, -0.088f },
            { 0, 0.03f, 0.01f, 0.028f, 0.022f, 0.02f, 0.03f, 0.004f, 0.032f, -0.018f, 0.028f, -0.036f, 0.017f, -0.046f, 0, -0.05f }
        };

        /// <summary>The jaw climbs to the ear.</summary>
        static float Jaw(float y, float u) => y + Mathf.Clamp01((u - 1.6f) / 2.4f) * Mathf.Clamp01((8 - u) / 3) * Mathf.Clamp01((-0.03f - y) / 0.1f) * 0.05f;

        /// <summary>Point of the head: u is 0 in front, 4 at the ear, 7 at the back.</summary>
        static Vector3 Skull(float y, float u, float k = 1, float over = 0)
        {
            int j = 0, i = Mathf.Clamp((int)u, 0, 6);
            while (j < skullY.Length - 2 && y > skullY[j + 1]) j++;
            float t = Mathf.Clamp01((y - skullY[j]) / (skullY[j + 1] - skullY[j])), v = u - i;
            Vector2 P(int q) => Vector2.Lerp(new Vector2(skull[j, q * 2], skull[j, q * 2 + 1]), new Vector2(skull[j + 1, q * 2], skull[j + 1, q * 2 + 1]), t);
            Vector2 p = Vector2.Lerp(P(i), P(i + 1), v), side = P(i + 1) - P(i);
            p = p + new Vector2(-side.y, side.x).normalized * over;
            return V(k * p.x, Jaw(y, u), p.y);
        }

        static void HeroHead(Sculpt s)
        {
            s.Paint(Color.Lerp(HeroSkin, Color.black, 0.1f), 0.2f);
            Cloth(s, 10, 0, 0, false, R(0, 1.29f, -0.004f, 0.062f, 0.062f, Spine), R(0, 1.36f, -0.004f, 0.056f, 0.06f, Head, Spine, 0.4f), R(0, 1.45f, -0.01f, 0.054f, 0.066f, Head));
            s.bone = Head;
            // The face is modelled around the eyes, then made a bit bigger: it is read from far above.
            s.Push(V(0, 1.53f, 0.006f), default, 1.06f);
            const int half = 8;
            int n = skullY.Length;
            var p = new Vector3[n, half * 2 - 2];
            var rows = new Sculpt.Ring[n];
            for (int j = 0; j < n; j++)
            {
                rows[j] = R(0, 0, 0, 0, 0, Head);
                for (int i = 0; i < half * 2 - 2; i++) { int u = i < half ? i : half * 2 - 2 - i; p[j, i] = V((i < half ? 1 : -1) * skull[j, u * 2], Jaw(skullY[j], u), skull[j, u * 2 + 1]); }
            }
            s.Paint(HeroSkin, 0.2f).Net(p, rows, true, true);

            // Nose.
            Vector3 bridge = V(0, 0.034f, 0.104f), tip = V(0, -0.022f, 0.127f), under = V(0, -0.036f, 0.106f), deep = V(0, 0, 0.06f);
            s.Mirror(k =>
            {
                Vector3 top = V(k * 0.011f, 0.03f, 0.094f), wing = V(k * 0.02f, -0.027f, 0.1f), edge = V(k * 0.008f, -0.021f, 0.123f);
                s.Face(deep, bridge, top, edge, tip).Face(deep, top, wing, edge).Face(V(0, 0, 0.11f), wing, under, tip, edge);
            });

            // Eyes under heavy brows.
            s.Mirror(k =>
            {
                s.Push(V(k * 0.043f, 0.015f, 0.0865f), V(0, k * 17, 0));
                s.Paint(Hex(0x3A2016), 0.2f).Face(Vector3.back, V(k * -0.021f, -0.004f, 0), V(k * -0.016f, 0.0085f, 0), V(k * 0.004f, 0.0135f, 0), V(k * 0.021f, 0.0095f, 0), V(k * 0.024f, 0.001f, 0), V(k * 0.012f, -0.0115f, 0), V(k * -0.009f, -0.0125f, 0));
                s.Paint(White, 0.5f).Face(Vector3.back, V(k * -0.018f, -0.0035f, 0.0012f), V(k * -0.013f, 0.0035f, 0.0012f), V(k * 0.004f, 0.0072f, 0.0012f), V(k * 0.0185f, 0.005f, 0.0012f), V(k * 0.02f, 0, 0.0012f), V(k * 0.011f, -0.0095f, 0.0012f), V(k * -0.008f, -0.0105f, 0.0012f));
                void Dot(Color c, float r, float x, float y, float z, int sides)
                {
                    var d = new Vector3[sides];
                    for (int i = 0; i < sides; i++) d[i] = V(x + Mathf.Cos(i * 6.2832f / sides) * r, y + Mathf.Sin(i * 6.2832f / sides) * r, z);
                    s.Paint(c, 0.6f).Face(Vector3.back, d);
                }
                Dot(Hex(0x7A4520), 0.0088f, 0, -0.0016f, 0.0024f, 10);
                Dot(Hex(0x1C1210), 0.0048f, 0, -0.0014f, 0.0034f, 8);
                Dot(Color.white, 0.0021f, 0.003f, 0.0018f, 0.0044f, 5);
                s.Pop();
                s.Paint(Beard, 0.15f);
                Plate(s, V(k * 0.002f, 0, 0.012f), V(k * 0.013f, 0.028f, 0.098f), V(k * 0.015f, 0.043f, 0.099f), V(k * 0.05f, 0.056f, 0.088f), V(k * 0.077f, 0.043f, 0.06f), V(k * 0.052f, 0.041f, 0.087f));
                // Ear.
                s.Paint(HeroSkin, 0.2f).Push(V(k * 0.092f, -0.004f, -0.014f), V(0, k * 22, k * -8)).Ball(Vector3.zero, V(0.013f, 0.033f, 0.022f), 7, 5, 0, 1, true);
                s.Paint(Color.Lerp(HeroSkin, Hex(0x8A3A20), 0.4f), 0.2f).Ball(V(k * 0.008f, 0.003f, 0.003f), V(0.008f, 0.019f, 0.012f), 6, 4, 0, 1, true).Pop();
            });
            // Mouth.
            s.Paint(Hex(0x7A3B2C), 0.2f);
            Plate(s, V(0, 0, 0.004f), V(-0.026f, -0.062f, 0.0945f), V(-0.012f, -0.0585f, 0.1f), V(0.014f, -0.0585f, 0.1f), V(0.028f, -0.0605f, 0.0935f), V(0.012f, -0.0645f, 0.1f), V(-0.012f, -0.0645f, 0.1f));
            s.Paint(Color.Lerp(HeroSkin, Hex(0x9A4A34), 0.3f), 0.2f);
            Plate(s, V(0, 0, 0.005f), V(-0.016f, -0.066f, 0.098f), V(0.016f, -0.066f, 0.098f), V(0.01f, -0.074f, 0.0985f), V(-0.01f, -0.074f, 0.0985f));

            HeroBeard(s);
            HeroHair(s);
            HeroGoggles(s);
            s.Pop();
            s.bone = 0;
        }

        static void HeroBeard(Sculpt s)
        {
            // The upper edge is torn into teeth: along the jaw from the chin to the ear.
            float[] at = { 0, 0.45f, 0.9f, 1.3f, 1.7f, 2.05f, 2.4f, 2.7f, 2.95f, 3.2f, 3.42f, 3.62f, 3.9f, 4.2f };
            float[] edge = { -0.081f, -0.085f, -0.096f, -0.078f, -0.094f, -0.064f, -0.08f, -0.044f, -0.061f, -0.02f, -0.03f, 0.018f, 0.05f, 0.05f };
            int c = at.Length;
            var p = new Vector3[5, c * 2 - 1];
            var rows = new Sculpt.Ring[5];
            for (int j = 0; j < 5; j++) rows[j] = R(0, 0, 0, 0, 0, Head);
            for (int i = 0; i < c * 2 - 1; i++)
            {
                int q = Mathf.Abs(i - c + 1);
                float k = i < c - 1 ? -1 : 1, u = at[q], e = edge[q];
                p[0, i] = Skull(-0.13f, u, k, -0.012f) + V(0, -0.002f, 0);
                p[1, i] = Skull(-0.13f, u, k, 0.004f) + V(0, -0.006f, 0);
                p[2, i] = Skull(Mathf.Min(-0.108f, e - 0.012f), u, k, 0.009f);
                p[3, i] = Skull(e, u, k, 0.006f);
                p[4, i] = Skull(e, u, k, -0.004f);
            }
            s.Paint(Beard, 0.12f).Net(p, rows, false, false, V(0, -0.05f, 0));
        }

        static void HeroHair(Sculpt s)
        {
            // Cap: high over the forehead, low on the neck.
            float[] front = { 0.082f, 0.082f, 0.078f, 0.055f, 0.03f, -0.07f, -0.1f, -0.105f };
            float[] up = { 0, 0.35f, 0.68f, 0.9f, 1 };
            var p = new Vector3[5, 14];
            var rows = new Sculpt.Ring[5];
            for (int j = 0; j < 5; j++)
            {
                rows[j] = R(0, 0, 0, 0, 0, Head);
                for (int i = 0; i < 14; i++)
                {
                    int u = i < 8 ? i : 14 - i;
                    float y = Mathf.Lerp(front[u], 0.15f, up[j]);
                    p[j, i] = Skull(Mathf.Min(y, 0.146f), u, i < 8 ? 1 : -1, j == 0 ? 0.008f : 0.02f) + V(0, j * 0.0045f, 0);
                }
            }
            s.Paint(Hair, 0.15f).Net(p, rows, true, true);

            // Locks grow out of the cap: direction from the front, height, then how far the tip goes out, down and forward.
            void Grow(float u, float y, float k, float outside, float down, float ahead, float width, int seed)
            {
                Vector3 b = Skull(y, u, k, 0.006f), o = Skull(y, u, k, 0.04f) - b;
                o = V(o.x, 0, o.z).normalized;
                float r = 0.88f + Rough(seed) * 0.3f;
                Vector3 tip = b + (o * outside + V(0, -down, ahead)) * r;
                Vector3 bend = b + (o * (outside * 0.62f + 0.012f) + V(0, -down * 0.38f, ahead * 0.4f)) * r;
                s.Paint(Color.Lerp(Hair, Rough(seed + 50) > 0.5f ? Hex(0x7A5136) : Beard, 0.3f * Rough(seed + 90)), 0.15f);
                Lock(s, b, bend, tip, (o + Vector3.up * 0.4f).normalized, width, 0.017f);
            }
            int n = 0;
            s.Mirror(k =>
            {
                // Nape and sides.
                Grow(6.6f, -0.045f, k, 0.004f, 0.08f, 0.004f, 0.06f, ++n);
                Grow(5.7f, -0.035f, k, 0.01f, 0.085f, 0.008f, 0.06f, ++n);
                Grow(4.9f, -0.01f, k, 0.016f, 0.085f, 0.004f, 0.056f, ++n);
                Grow(4.35f, 0.05f, k, 0.022f, 0.05f, -0.016f, 0.056f, ++n);
                // In front of the ears.
                Grow(3.4f, 0.08f, k, 0.014f, 0.1f, 0.004f, 0.044f, ++n);
                Grow(2.75f, 0.09f, k, 0.014f, 0.07f, 0.01f, 0.036f, ++n);
                // Second row.
                Grow(6.75f, 0.035f, k, 0.024f, 0.1f, 0, 0.078f, ++n);
                Grow(5.8f, 0.045f, k, 0.03f, 0.1f, -0.004f, 0.078f, ++n);
                Grow(5, 0.06f, k, 0.036f, 0.085f, -0.014f, 0.074f, ++n);
                Grow(4.25f, 0.085f, k, 0.034f, 0.058f, -0.018f, 0.064f, ++n);
                Grow(3.6f, 0.105f, k, 0.032f, 0.05f, -0.004f, 0.054f, ++n);
                // Third row lies over them.
                Grow(6.5f, 0.1f, k, 0.044f, 0.075f, -0.004f, 0.084f, ++n);
                Grow(5.5f, 0.112f, k, 0.05f, 0.055f, -0.016f, 0.08f, ++n);
                Grow(4.6f, 0.12f, k, 0.05f, 0.03f, -0.02f, 0.072f, ++n);
                Grow(3.6f, 0.126f, k, 0.042f, 0.014f, -0.004f, 0.06f, ++n);
            });
            // Crown: tufts thrown back and to the side.
            float[,] tuft =
            {
                { 0.012f, 0.055f, 0.02f, 0.05f, 0.03f }, { -0.034f, 0.05f, -0.035f, 0.044f, 0.028f }, { 0.05f, 0.036f, 0.05f, 0.036f, 0.012f }, { -0.058f, 0.026f, -0.058f, 0.03f, 0 }, { 0.006f, 0.012f, 0.03f, 0.056f, -0.012f }, { -0.03f, 0, -0.03f, 0.056f, -0.026f },
                { 0.04f, -0.012f, 0.052f, 0.044f, -0.026f }, { -0.056f, -0.034f, -0.052f, 0.034f, -0.03f }, { 0.01f, -0.045f, 0.014f, 0.046f, -0.052f }, { 0.046f, -0.062f, 0.04f, 0.024f, -0.05f }, { -0.026f, -0.078f, -0.02f, 0.024f, -0.06f }
            };
            for (int i = 0; i < tuft.GetLength(0); i++)
            {
                float x = tuft[i, 0], z = tuft[i, 1];
                Vector3 b = V(x, 0.152f - (x * x + (z + 0.015f) * (z + 0.015f)) * 5.5f, z), d = V(tuft[i, 2], tuft[i, 3], tuft[i, 4]);
                s.Paint(Color.Lerp(Hair, Hex(0x7A5136), 0.35f * Rough(i + 200)), 0.15f);
                Lock(s, b - d * 0.2f, b + d * 0.45f + V(0, 0.01f, 0), b + d, Vector3.Cross(d, V(1, 0, 0.3f)), 0.058f, 0.022f);
            }
            // Bangs that fall from under the goggles.
            s.Paint(Hair, 0.15f);
            Lock(s, V(0.018f, 0.09f, 0.108f), V(0.02f, 0.075f, 0.121f), V(0.006f, 0.052f, 0.118f), Vector3.forward, 0.026f, 0.008f);
            Lock(s, V(-0.012f, 0.09f, 0.108f), V(-0.016f, 0.076f, 0.12f), V(-0.026f, 0.058f, 0.115f), Vector3.forward, 0.024f, 0.008f);
        }

        static void HeroGoggles(Sculpt s)
        {
            // The strap runs over the hair in front and sinks into it at the back.
            var band = new List<(Vector3, Vector3)>();
            foreach (int k in new[] { 1, -1 })
                for (int i = 0; i < 6; i++)
                {
                    float u = k > 0 ? 0.6f + i * 0.85f : 0.6f + (5 - i) * 0.85f, y = 0.098f - Mathf.Max(0, u - 1.6f) * 0.018f;
                    Vector3 a = Skull(y, u, k, 0.024f), b = Skull(y, u, k, 0.05f);
                    band.Add((a, b - a));
                }
            s.Paint(Webbing, 0.25f);
            Strap(s, 0.03f, 0.008f, true, band.ToArray());
            s.Mirror(k =>
            {
                Vector3 a = Skull(0.09f, 2.6f, k, 0.034f), o = Skull(0.09f, 2.6f, k, 0.06f) - a;
                s.Push(Matrix4x4.TRS(a, Quaternion.LookRotation(o) * Quaternion.Euler(0, 0, k * 10), Vector3.one)).Paint(Brass, 0.6f, 0.45f);
                Buckle(s, 0.036f, 0.042f, 0.008f, 0.009f);
                s.Pop();
                s.Push(V(k * 0.044f, 0.1f, 0.106f), V(70, k * 16, 0), 0.9f);
                Color brass = Hex(0xAE8434);
                // Cup, thick rim, lens with a glare.
                s.Paint(Webbing, 0.25f).Tube(V(0, -0.012f, 0), V(0, 0.012f, 0), 0.043f, 0.042f, 12, true, true);
                s.Paint(brass, 0.6f, 0.45f).Tube(V(0, 0.008f, 0), V(0, 0.036f, 0), 0.04f, 0.038f, 12, true, true);
                s.Paint(Hex(0xC79C42), 0.65f, 0.45f).Tube(V(0, 0.034f, 0), V(0, 0.044f, 0), 0.0435f, 0.042f, 12, false, true).Tube(V(0, 0.044f, 0), V(0, 0.05f, 0), 0.042f, 0.035f, 12, false, true);
                s.Paint(Hex(0x8A6420), 0.4f, 0.3f).Tube(V(0, 0.049f, 0), V(0, 0.0495f, 0), 0.036f, 0.036f, 12);
                s.Glow(Hex(0x2A8F92), 0.1f).Tube(V(0, 0.049f, 0), V(0, 0.0515f, 0), 0.032f, 0.03f, 12, true, true);
                s.Glow(Hex(0x6CC9C4), 0.15f).Face(Vector3.zero, V(-0.02f, 0.0522f, 0.008f), V(0.004f, 0.0522f, 0.025f), V(0.013f, 0.0522f, 0.021f), V(-0.018f, 0.0522f, -0.002f));
                s.Paint(brass, 0.6f, 0.45f).Box(k * 0.043f, 0.02f, -0.004f, 0.014f, 0.018f, 0.024f, 0.003f);
                s.Pop();
            });
            s.Paint(Hex(0xB88A34), 0.6f, 0.45f).Tube(V(-0.014f, 0.109f, 0.129f), V(0.014f, 0.109f, 0.129f), 0.0095f, -1, 6, true, true);
        }

        // ---- Clothes

        /// <summary>What the hero puts on. Children are named after bones.</summary>
        public static readonly Dictionary<string, Func<Part>> HeroWear = new Dictionary<string, Func<Part>>
        {
            ["moto_jacket"] = MotoJacket,
            ["hero_skates"] = HeroSkates,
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

        /// <summary>The boot of the hero in plastic: the same shape, a little bigger.</summary>
        static Part HeroSkates()
        {
            var p = new Part("wear_hero_skates");
            foreach (int k in new[] { -1, 1 })
            {
                Sculpt s = p.Add(k < 0 ? "FootL" : "FootR").s;
                s.Push(V(0, -AnkleAt(k).y, 0), V(0, k * 11, 0));
                s.Paint(Teal, 0.5f);
                Cloth(s, 14, 0.62f, 0, true, Row(0.02f, -0.13f, 0.272f, 0.118f, 0), Row(0.11f, -0.13f, 0.27f, 0.118f, 0), Row(0.16f, -0.125f, 0.2f, 0.108f, 0), Row(0.2f, -0.12f, 0.142f, 0.106f, 0), Row(0.27f, -0.13f, 0.132f, 0.114f, 0));
                s.Paint(Yellow, 0.4f);
                Cloth(s, 14, 0.62f, 0, true, Row(0.245f, -0.138f, 0.142f, 0.122f, 0), Row(0.285f, -0.138f, 0.142f, 0.122f, 0));
                Cloth(s, 14, 0.62f, 0, true, Row(-0.006f, -0.14f, 0.284f, 0.124f, 0), Row(0.036f, -0.14f, 0.284f, 0.124f, 0));
                for (int i = 0; i < 3; i++) s.Paint(White, 0.3f).Push(V(0, 0.166f + i * 0.028f, 0.2f - i * 0.026f), V(-42, 0, 0)).Box(0, 0, 0, 0.1f, 0.012f, 0.03f, 0.003f).Pop();
                s.Mirror(q =>
                {
                    foreach (float z in new[] { -0.075f, 0.2f })
                    {
                        s.Glow(Hex(0xFF5CA8), 0.7f).Tube(V(q * 0.112f, 0.018f, z), V(q * 0.168f, 0.018f, z), 0.056f, -1, 10);
                        s.Paint(Steel, 0.8f, 0.8f).Tube(V(q * 0.168f, 0.018f, z), V(q * 0.175f, 0.018f, z), 0.022f, -1, 6);
                    }
                });
                s.Pop();
            }
            return p;
        }

        static Part MotoJacket()
        {
            var p = new Part("wear_moto_jacket");
            Sculpt s = p.Add("Spine").s;
            Color c = Hex(0x2B2C36), light = Hex(0x3D3F4C);
            float Zip(float y) => 2.5f + Mathf.Max(0, y - 1.12f) * 150;
            s.Push(V(0, -HeroWaist, 0)).Paint(c, 0.5f);
            ChestBand(s, 0.026f, 16, Zip, y => 360 - Zip(y), 0.925f, 0.965f, 1.06f, 1.155f, 1.235f, 1.285f, 1.318f);
            s.Paint(Red, 0.4f);
            ChestBand(s, 0.03f, 16, y => Zip(y) + 1, y => 359 - Zip(y), 1.02f, 1.06f);
            s.Mirror(k =>
            {
                float side = k;
                s.Paint(Steel, 0.7f, 0.6f);
                ChestBand(s, 0.03f, 1, y => side * (Zip(y) - 0.5f), y => side * (Zip(y) + 2), 0.93f, 0.965f, 1.06f, 1.155f, 1.235f, 1.28f);
                s.Paint(Red, 0.4f);
                Plate(s, V(k * 0.004f, 0.006f, 0.016f), Chest(1.13f, k * 6, 0.024f), Chest(1.2f, k * 32, 0.024f), Chest(1.27f, k * 38, 0.024f), Chest(1.27f, k * 28, 0.024f));
                s.Paint(light, 0.4f);
                Strap(s, 0.044f, 0.012f, false, ShoulderStrap(k, 0.026f));
                OnChest(s, 1.225f, k * 45, 0.045f, k * 4).Paint(Steel, 0.7f, 0.5f);
                Buckle(s, 0.06f, 0.05f, 0.011f, 0.012f);
                s.Pop();
            });
            OnChest(s, 1.13f, -31, 0.032f).Paint(light, 0.4f).Box(0, 0, 0, 0.116f, 0.176f, 0.026f, 0.008f).Paint(Steel, 0.7f, 0.6f).Box(0, 0.05f, 0.014f, 0.086f, 0.008f, 0.006f, 0.002f).Pop();
            s.Pop();
            foreach (int k in new[] { -1, 1 })
            {
                string q = k < 0 ? "L" : "R";
                Sculpt a = p.Add("Arm" + q).s, f = p.Add("Fore" + q).s;
                Vector3 at = ShoulderAt(k), e = ElbowAt(k);
                a.Push(-at).Paint(c, 0.5f);
                Cloth(a, 12, 0.12f, 0.035f, true, R(k * 0.165f, 1.31f, 0, 0.062f, 0.076f, 0), R(k * 0.187f, 1.268f, 0, 0.083f, 0.095f, 0), R(k * 0.206f, 1.22f, 0, 0.091f, 0.1f, 0), R(k * 0.231f, 1.15f, 0, 0.095f, 0.1f, 0), R(k * 0.254f, 1.08f, 0, 0.102f, 0.106f, 0), R(k * 0.265f, 1.005f, 0, 0.096f, 0.1f, 0));
                a.Pop();
                // Iron on the shoulders with spikes.
                a.Push(V(k * 0.006f, 0.028f, 0), V(0, 0, k * -14)).Paint(Iron, 0.5f, 0.5f).Ball(Vector3.zero, V(0.122f, 0.09f, 0.128f), 10, 4, 0, 0.55f, true).Paint(Steel, 0.8f, 0.7f);
                for (int i = 0; i < 5; i++) { float t = i * 0.5f - 1; Vector3 d = V(k * Mathf.Cos(t) * 0.075f, 0.07f, Mathf.Sin(t) * 0.085f); a.Tube(d, d * 1.8f, 0.018f, 0.001f, 5, true, true); }
                a.Pop();
                f.Push(-e).Paint(c, 0.5f);
                Cloth(f, 12, 0.12f, 0.03f, true, R(k * 0.264f, 1.03f, 0, 0.088f, 0.092f, 0), R(k * 0.27f, 0.97f, 0, 0.079f, 0.084f, 0), R(k * 0.276f, 0.915f, 0, 0.076f, 0.082f, 0));
                f.Paint(Red, 0.4f);
                Cloth(f, 12, 0.12f, 0, true, R(k * 0.273f, 0.94f, 0, 0.083f, 0.089f, 0), R(k * 0.277f, 0.905f, 0, 0.08f, 0.086f, 0));
                f.Pop();
            }
            return p;
        }
    }
}
