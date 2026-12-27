using System;

namespace TD.Entities
{
    /// <summary>Costs of something that has 1-3 stars. Index 0 is the first star.</summary>
    [Serializable]
    public sealed class StarTrack
    {
        public const int MaxStars = 3;

        /// <summary>Loadout points added when the star cap is raised to this star.</summary>
        public int[] powerCost = { 0, 8, 12 };
        /// <summary>Scrap or brains paid once in the main menu.</summary>
        public int[] unlockCost = { 0, 60, 160 };
        /// <summary>Account level of the side needed for the unlock.</summary>
        public int[] unlockLevel = { 1, 2, 4 };

        /// <summary>The first star has no text: it is the skill itself.</summary>
        public static string TextOf(string[] texts, int star) => star >= 2 && star - 2 < texts.Length ? texts[star - 2] : "";

        public int PowerFor(int stars)
        {
            int sum = 0;
            for (int i = 0; i < stars && i < powerCost.Length; i++) sum += powerCost[i];
            return sum;
        }
    }
}
