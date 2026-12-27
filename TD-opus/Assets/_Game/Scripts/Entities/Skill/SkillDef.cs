using System;
using UnityEngine;

namespace TD.Entities
{
    public enum SkillKind
    {
        // Hero
        Whirl, RocketCart, Repair,
        // Walking
        ShieldWall, Grab, ToxicDeath,
        // Runner
        Pounce, Evade, Screech,
        // Tank
        Ram, Throw, StoneSkin,
        // Special
        Hijack, Zap, Emp,
        // Boss
        Slam, CartThrow, Devour
    }

    public enum SkillStat : byte { Power, Radius, Duration, Cooldown, Slow }

    [Serializable]
    public struct SkillStar
    {
        public float power;
        public float radius;
        public float duration;
        public float cooldown;
        /// <summary>Share of the speed that the hero loses.</summary>
        public float slow;

        public SkillStar(float power, float radius, float duration, float cooldown, float slow = 0)
        {
            this.power = power;
            this.radius = radius;
            this.duration = duration;
            this.cooldown = cooldown;
            this.slow = slow;
        }
    }

    /// <summary>A small upgrade of one number of a skill. Needs no unlock, so every account always has skill cards.</summary>
    [Serializable]
    public struct SkillTune
    {
        public const int MaxLevel = 3;

        public SkillStat stat;
        public string displayName;
        public float perLevel;
        /// <summary>Adds the number itself instead of a share.</summary>
        public bool flat;

        public SkillTune(SkillStat stat, string displayName, float perLevel, bool flat = false)
        {
            this.stat = stat;
            this.displayName = displayName;
            this.perLevel = perLevel;
            this.flat = flat;
        }

        /// <summary>Every tuning of a skill changes its own number, so their order does not matter.</summary>
        public SkillStar On(SkillStar s, int level)
        {
            float add = level * perLevel;
            switch (stat)
            {
                case SkillStat.Power: s.power = Grow(s.power, add); break;
                case SkillStat.Radius: s.radius = Grow(s.radius, add); break;
                case SkillStat.Duration: s.duration = Grow(s.duration, add); break;
                case SkillStat.Slow: s.slow = Math.Min(0.9f, Grow(s.slow, add)); break;
                case SkillStat.Cooldown: s.cooldown /= 1 + add; break;
            }
            return s;
        }

        float Grow(float value, float add) => flat ? value + add : value * (1 + add);
    }

    [CreateAssetMenu(menuName = "TD/Skill")]
    public sealed class SkillDef : ScriptableObject
    {
        public string id;
        public string displayName;
        [TextArea] public string description;
        public SkillKind kind;
        public SkillStar[] stars = new SkillStar[StarTrack.MaxStars];
        /// <summary>New rule of the second and the third star. Rules of lower stars stay.</summary>
        public string[] starTexts = new string[0];
        /// <summary>What the horde starts to do when it learns this.</summary>
        public string learnText;
        public SkillTune[] tunes = new SkillTune[0];
        public StarTrack track = new StarTrack();

        /// <summary>Works on its own and has no button.</summary>
        public bool Passive => kind == SkillKind.ToxicDeath || kind == SkillKind.Evade;
        public string StarText(int star) => StarTrack.TextOf(starTexts, star);
        public SkillStar At(int star) => stars[Mathf.Clamp(star, 1, stars.Length) - 1];
    }
}
