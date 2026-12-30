using System;
using System.Collections.Generic;
using System.Linq;
using TD.Entities;
using TD.Features;
using UnityEngine;
using UnityEngine.UIElements;

namespace TD.Presentation
{
    /// <summary>One number of the rules with its sign and a word that fits both "20 урона" and "+6 урона".</summary>
    public readonly struct StatNumber
    {
        public readonly string icon, unit, word;
        public readonly float value;
        public readonly bool lessIsGood;

        public StatNumber(string icon, float value, string unit, string word, bool lessIsGood = false)
        {
            this.icon = "stat/" + icon;
            this.value = value;
            this.unit = unit;
            this.word = word;
            this.lessIsGood = lessIsGood;
        }

        public StatNumber With(float next) => new StatNumber(icon.Substring(5), next, unit, word, lessIsGood);
        public bool Good => value > 0 != lessIsGood;
        public string Amount => Round(value) + unit.T();
        public string Signed => (value > 0 ? "+" : "−") + Round(Mathf.Abs(value)) + unit.T();

        public string Text => Amount + " " + word.T();

        static string Round(float v) => v.ToString(Mathf.Abs(v) >= 1 ? "0.#" : "0.##", Lang.Numbers);
    }

    /// <summary>The meaning of the numbers. Menu pages and run cards show upgrades with the same signs.</summary>
    public static class StatSigns
    {
        /// <summary>Numbers of a skill that mean something, always in the same order.</summary>
        public static List<StatNumber> Of(SkillKind kind, SkillStar s)
        {
            var list = new List<StatNumber>();
            void Add(string icon, float value, string unit, string word, bool lessIsGood = false)
            {
                if (value > 0) list.Add(new StatNumber(icon, value, unit, word, lessIsGood));
            }
            switch (kind)
            {
                case SkillKind.Repair: Add("repair", s.power, "%", "прочности"); break;
                case SkillKind.ShieldWall:
                case SkillKind.StoneSkin: Add("shield", s.power * 100, "%", "защиты"); break;
                case SkillKind.Screech: Add("speed", s.power * 100, "%", "скорости"); break;
                case SkillKind.Hijack: Add("damage", TowerSystem.HijackedDamage(100, s.power), "%", "урона башни"); break;
                case SkillKind.Devour: Add("hp", s.power, "", "здоровья"); break;
                case SkillKind.Evade: Add("speed", s.power, " м/с", "отскок"); break;
                case SkillKind.ToxicDeath: Add("damage", s.power, "/с", "урона"); break;
                default: Add("damage", s.power, "", "урона"); break;
            }
            switch (kind)
            {
                case SkillKind.Ram: Add("range", s.radius, " м", "разбег"); break;
                case SkillKind.RocketCart: Add("radius", s.radius, " м", "взрыв"); break;
                case SkillKind.Whirl: Add("radius", s.radius, " м", "к радиусу"); break;
                case SkillKind.Grab:
                case SkillKind.Pounce:
                case SkillKind.Throw:
                case SkillKind.Hijack:
                case SkillKind.Zap:
                case SkillKind.CartThrow: Add("range", s.radius, " м", "дальность"); break;
                default: Add("radius", s.radius, " м", "радиус"); break;
            }
            switch (kind)
            {
                case SkillKind.Repair: Add("rate", s.duration, " с", "разгон"); break;
                case SkillKind.RocketCart: break;
                case SkillKind.Grab:
                case SkillKind.Pounce:
                case SkillKind.Zap: Add("duration", s.duration, " с", "замедление"); break;
                case SkillKind.Ram: Add("duration", s.duration, " с", "замах", true); break;
                case SkillKind.Devour: Add("rate", s.duration, " с", "ярость"); break;
                default: Add("duration", s.duration, " с", "время"); break;
            }
            Add("speed", s.slow * 100, "%", "потеря скорости");
            Add("cooldown", s.cooldown, " с", "откат", true);
            return list;
        }

        public static List<StatNumber> Of(ZombieDef d, int star)
        {
            ZombieStar s = d.At(star);
            return new List<StatNumber>
            {
                new StatNumber("hp", s.hp * d.maxHp, "", "здоровья"),
                new StatNumber("damage", s.damage * d.damage, "", "урона"),
                new StatNumber("speed", s.speed * d.speed, " м/с", "скорость")
            };
        }

        /// <summary>Differences of the second list from the first one. A number that was not there before counts from zero.</summary>
        public static IEnumerable<(StatNumber delta, StatNumber total)> Changes(List<StatNumber> a, List<StatNumber> b)
        {
            foreach (StatNumber n in b)
            {
                float old = a.Where(o => o.word == n.word).Select(o => o.value).FirstOrDefault();
                if (Mathf.Abs(n.value - old) > 0.005f) yield return (n.With(n.value - old), n);
            }
        }

        public static string Words(IEnumerable<StatNumber> numbers) => string.Join("\n", numbers.Select(n => n.Text));

        // ---- Rows

        /// <summary>A sign with a plain number.</summary>
        public static void Row(VisualElement parent, StatNumber n, bool words) => Row(parent, n.icon, words ? n.Text : n.Amount, "");

        /// <summary>A sign with a green or red difference.</summary>
        public static VisualElement Gain(VisualElement parent, StatNumber delta, bool words) =>
            Row(parent, delta.icon, words ? delta.Signed + " " + delta.word.T() : delta.Signed, delta.Good ? "good" : "bad");

        static VisualElement Row(VisualElement parent, string icon, string text, string color)
        {
            VisualElement line = Ui.Area(parent, "gain");
            Ui.Icon(line, icon, "gain-pic");
            Ui.Text(line, text, "gain-text " + color);
            return line;
        }

        /// <summary>A small plate for a bonus of clothes or a mutation.</summary>
        public static void Chip(VisualElement parent, StatNumber delta)
        {
            if (Mathf.Abs(delta.value) > 0.005f) Gain(Ui.Area(parent, "chip"), delta, true);
        }
    }
}
