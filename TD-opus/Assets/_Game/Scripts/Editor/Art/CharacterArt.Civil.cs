using UnityEngine;
using static TD.Editor.ItemArt;
using static TD.Editor.StoreStyle;

namespace TD.Editor
{
    /// <summary>Shoppers of the trailer. They stand on the skeleton of the hero, so every pose fits them.</summary>
    public static partial class CharacterArt
    {
        public static Part Civil(bool woman)
        {
            string name = woman ? "civil_woman" : "civil_man";
            var root = new Part(name) { skin = new Sculpt() };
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
            Color top = woman ? Hex(0xA98AD0) : Hex(0xEADFC4), low = woman ? Hex(0x3D4E78) : Hex(0x7A5B42), skin = woman ? Hex(0xC98A62) : Hex(0xEDB48C), hair = woman ? Hex(0x5A2A1C) : Hex(0xB98A48), shoe = woman ? Hex(0xE9E2D4) : Hex(0x4A3328);

            s.Paint(low, 0.1f);
            Cloth(s, 12, 0.35f, 0.02f, true, R(0, 0.735f, 0, 0.08f, 0.08f, Hips), R(0, 0.77f, 0, 0.155f, 0.115f, Hips), R(0, 0.85f, 0, 0.172f, 0.128f, Hips), R(0, 0.92f, 0, 0.155f, 0.115f, Hips));
            s.Paint(top, 0.1f);
            float w = woman ? 0.155f : 0.178f;
            Cloth(s, 14, 0.35f, 0.018f, true, R(0, 0.86f, 0, w + 0.018f, 0.13f, Hips), R(0, 0.93f, 0, w, 0.12f, Hips, Spine, 0.5f), R(0, 1.05f, 0, w, 0.125f, Spine), R(0, 1.16f, 0.004f, w + 0.012f, 0.138f, Spine), R(0, 1.25f, 0, w, 0.122f, Spine), R(0, 1.31f, -0.005f, 0.115f, 0.085f, Spine), R(0, 1.335f, -0.005f, 0.07f, 0.062f, Spine));
            s.bone = Spine;
            if (woman)
            {
                // A yellow scarf keeps the figure readable from afar.
                s.Paint(Hex(0xF2C24A), 0.1f).Torus(V(0, 1.325f, 0), 0.085f, 0.032f, 12, 6);
                s.Box(0.05f, 1.23f, 0.135f, 0.06f, 0.2f, 0.02f, 0.006f);
            }
            else
            {
                s.Paint(Hex(0xC9503A), 0.1f).Mirror(k => s.Box(k * 0.085f, 1.1f, 0.134f, 0.03f, 0.38f, 0.02f, 0.004f).Box(k * 0.085f, 1.1f, -0.128f, 0.03f, 0.38f, 0.02f, 0.004f));
                s.Paint(Hex(0xD8CBA8), 0.1f).Mirror(k => s.Push(V(k * 0.045f, 1.31f, 0.075f), V(30, 0, k * 28)).Box(0, 0, 0, 0.08f, 0.05f, 0.016f, 0.003f).Pop());
            }

            foreach (int k in new[] { -1, 1 })
            {
                int arm = Bone(ArmL, k), fore = Bone(ForeL, k), hand = Bone(HandL, k), leg = Bone(LegL, k), shin = Bone(ShinL, k), foot = Bone(FootL, k);
                Vector3 sh = ShoulderAt(k), el = ElbowAt(k), wr = WristAt(k), hp = HipAt(k), kn = KneeAt(k), an = AnkleAt(k);
                s.Paint(top, 0.1f);
                Cloth(s, 9, 0.2f, 0.03f, true, R(sh.x - k * 0.025f, sh.y + 0.045f, 0, 0.045f, 0.055f, arm, Spine, 0.4f), R(sh.x + k * 0.004f, sh.y, 0, 0.066f, 0.07f, arm, Spine, 0.2f), R((sh.x + el.x) * 0.5f, 1.14f, 0, 0.058f, 0.06f, arm), R(el.x, el.y, 0, 0.055f, 0.057f, arm, fore, 0.5f), R((el.x + wr.x) * 0.5f, 0.94f, 0, 0.05f, 0.052f, fore), R(wr.x, 0.87f, 0, 0.046f, 0.048f, fore));
                s.Paint(skin, 0.15f);
                Cloth(s, 8, 0.4f, 0, true, R(wr.x, 0.885f, 0, 0.03f, 0.033f, fore), R(wr.x, wr.y, 0, 0.032f, 0.036f, fore, hand, 0.5f), R(wr.x, 0.79f, 0.004f, 0.034f, 0.05f, hand), R(wr.x, 0.74f, 0.01f, 0.03f, 0.046f, hand), R(wr.x - k * 0.006f, 0.695f, 0.018f, 0.018f, 0.034f, hand));
                s.bone = hand;
                s.Tube(V(wr.x - k * 0.01f, 0.8f, 0.04f), V(wr.x - k * 0.02f, 0.745f, 0.072f), 0.017f, 0.012f, 6);

                s.Paint(low, 0.1f);
                Cloth(s, 10, 0.3f, 0.025f, true, R(hp.x - k * 0.01f, 0.86f, 0, 0.075f, 0.1f, Hips, leg, 0.5f), R(hp.x + k * 0.008f, 0.75f, 0, 0.09f, 0.1f, leg), R((hp.x + kn.x) * 0.5f, 0.6f, 0, 0.08f, 0.086f, leg), R(kn.x, kn.y, 0, 0.069f, 0.075f, leg, shin, 0.5f), R((kn.x + an.x) * 0.5f, 0.3f, 0, 0.066f, 0.072f, shin), R(an.x, 0.12f, 0, 0.07f, 0.076f, shin));
                s.Paint(shoe, 0.3f);
                Cloth(s, 10, 0.5f, 0, true, R(an.x, 0.028f, 0.05f, 0.062f, 0.135f, foot), R(an.x, 0.07f, 0.045f, 0.06f, 0.125f, foot), R(an.x, 0.105f, 0.012f, 0.052f, 0.08f, foot), R(an.x, 0.14f, 0, 0.045f, 0.055f, foot));
                s.Paint(woman ? Hex(0xD0573C) : Hex(0x2C211C), 0.2f);
                Cloth(s, 10, 0.5f, 0, true, R(an.x, 0, 0.05f, 0.064f, 0.14f, foot), R(an.x, 0.03f, 0.05f, 0.066f, 0.142f, foot));
            }

            s.bone = Head;
            s.Paint(skin, 0.15f);
            Cloth(s, 9, 0.1f, 0, true, R(0, 1.31f, 0, 0.055f, 0.055f, Spine, Head, 0.5f), R(0, 1.4f, 0.005f, 0.052f, 0.055f, Head));
            Cloth(s, 12, 0.35f, 0, true, R(0, 1.375f, 0.03f, 0.05f, 0.055f, Head), R(0, 1.405f, 0.02f, 0.086f, 0.09f, Head), R(0, 1.47f, 0.012f, 0.108f, 0.11f, Head), R(0, 1.55f, 0.006f, 0.112f, 0.115f, Head), R(0, 1.62f, 0, 0.1f, 0.105f, Head), R(0, 1.66f, -0.005f, 0.06f, 0.065f, Head));
            // Eyes wide open: they have seen it before the hero has.
            s.Mirror(k => s.Paint(White, 0.5f).Ball(V(k * 0.046f, 1.525f, 0.108f), V(0.03f, 0.032f, 0.014f), 10, 6).Paint(Hex(0x2A1B14), 0.6f).Ball(V(k * 0.044f, 1.524f, 0.119f), V(0.012f, 0.014f, 0.007f), 8, 5).Paint(hair, 0.1f).Push(V(k * 0.048f, 1.576f, 0.118f), V(0, 0, k * -12)).Box(0, 0, 0, 0.05f, 0.012f, 0.012f, 0.003f).Pop());
            s.Paint(Color.Lerp(skin, Color.black, 0.14f), 0.15f).Wedge(V(0, 1.465f, 0.123f), new Vector2(0.034f, 0.034f), new Vector2(0.016f, 0.008f), 0.055f, new Vector2(0, -0.008f));
            s.Paint(Hex(0x5A1E1A), 0.3f).Ball(V(0, 1.43f, 0.106f), V(0.026f, 0.017f, 0.01f), 10, 5);
            s.Paint(Color.Lerp(skin, Color.black, 0.08f), 0.15f).Mirror(k => s.Ball(V(k * 0.112f, 1.51f, 0), V(0.014f, 0.03f, 0.022f), 7, 5));
            s.Paint(hair, 0.15f);
            Cloth(s, 12, 0.3f, 0.05f, true, R(0, 1.585f, -0.03f, 0.122f, 0.108f, Head), R(0, 1.63f, -0.014f, 0.124f, 0.124f, Head), R(0, 1.69f, -0.014f, 0.092f, 0.098f, Head), R(0, 1.715f, -0.018f, 0.04f, 0.045f, Head));
            if (woman)
            {
                Cloth(s, 10, 0.4f, 0.05f, true, R(0, 1.36f, -0.085f, 0.09f, 0.035f, Head), R(0, 1.46f, -0.085f, 0.118f, 0.05f, Head), R(0, 1.6f, -0.07f, 0.12f, 0.07f, Head));
                s.Mirror(k => s.Box(k * 0.112f, 1.5f, -0.012f, 0.024f, 0.2f, 0.08f, 0.01f));
            }
            else s.Box(0, 1.53f, -0.095f, 0.19f, 0.14f, 0.05f, 0.02f).Mirror(k => s.Box(k * 0.113f, 1.565f, -0.02f, 0.014f, 0.09f, 0.08f, 0.004f));
            s.Ground(0.45f, 0.18f);
            return root;
        }
    }
}
