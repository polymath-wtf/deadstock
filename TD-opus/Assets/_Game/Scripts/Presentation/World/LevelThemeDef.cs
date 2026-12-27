using System;
using UnityEngine;

namespace TD.Presentation
{
    public enum BlockKind : byte
    {
        Shelf, Fridge, Produce, Checkout, Crate, Rubble, Wall, Corner, Pillar, Door, Window, StorageGate, Breach, Vent, RoofHole, Plank,
        Floor, Decal, Ground, Street, Building, Facade, Sign
    }

    /// <summary>
    /// How a store looks. The generator places blocks, the theme says what stands on their place.
    /// An empty slot is a grey block of the same size, so a style can be filled prop by prop.
    /// </summary>
    [CreateAssetMenu(menuName = "TD/Level Theme")]
    public sealed class LevelThemeDef : ScriptableObject
    {
        [Serializable]
        public struct Slot
        {
            public BlockKind block;
            /// <summary>Meters along x. Zero fits everything.</summary>
            public int length;
            /// <summary>Props of the exact size with the pivot at the bottom center. Any of them may be taken.</summary>
            public GameObject[] variants;
        }

        public string id = "blockout";
        public string displayName = "Блокаут";
        [TextArea] public string description;
        public Slot[] slots = new Slot[0];

        [Header("Colors for the code")]
        public Color accent = new Color(0.95f, 0.72f, 0.2f);
        public Color street = new Color(0.16f, 0.17f, 0.2f);
        public Color rubble = new Color(0.42f, 0.4f, 0.38f);
        public Color boards = new Color(0.62f, 0.44f, 0.26f);
        public Color core = new Color(0.35f, 0.95f, 1f);

        [Header("Light")]
        public Color sunColor = new Color(1, 0.96f, 0.9f);
        public Vector3 sunAngles = new Vector3(56, -32, 0);
        public float sunIntensity = 1.1f;
        public Color ambient = new Color(0.42f, 0.45f, 0.52f);
        public Color fog = new Color(0.05f, 0.055f, 0.075f);
        public Color lampColor = new Color(1, 0.8f, 0.5f);
        public float lampIntensity = 6;
        /// <summary>Extra light on characters only.</summary>
        public Color figureLight = new Color(0.12f, 0.12f, 0.12f);

        [Header("The core is out")]
        public float darkSunIntensity = 0.1f;
        public Color darkAmbient = new Color(0.07f, 0.08f, 0.13f);
        public Color darkFog = new Color(0.02f, 0.02f, 0.035f);

        [Header("Picture")]
        public float exposure;
        public float contrast = 8;
        public float saturation = 8;
        public Color filter = Color.white;
        public float bloom = 0.5f;
        public float vignette = 0.25f;

        /// <summary>Prop for a block, null when the theme has none. The pick chooses a variant.</summary>
        public GameObject PropOf(BlockKind kind, int length, int pick)
        {
            foreach (Slot s in slots)
                if (s.block == kind && (s.length == 0 || s.length == length) && s.variants != null && s.variants.Length > 0)
                    return s.variants[(pick & 0xFFFF) % s.variants.Length];
            return null;
        }
    }
}
