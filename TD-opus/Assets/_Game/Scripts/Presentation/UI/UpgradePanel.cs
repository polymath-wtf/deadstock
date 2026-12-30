using System.Collections.Generic;
using TD.Entities;
using TD.Features;
using TD.Shared;
using UnityEngine;
using UnityEngine.UIElements;

namespace TD.Presentation
{
    /// <summary>
    /// Three cards for every level of the run, shown in breaks. Opens by itself, can be folded to build first.
    /// Both sides use the same panel.
    /// </summary>
    public sealed class UpgradePanel
    {
        const float SwapSeconds = 0.3f;

        readonly MatchSim m;
        readonly RunProgress run;
        readonly HumanController control;
        readonly VisualElement root, hand;
        readonly Label title, sub;
        readonly List<RunCard> shown = new List<RunCard>();
        readonly List<VisualElement> faces = new List<VisualElement>();
        bool folded, wasBreak;
        float swapAt = -1;

        /// <summary>Keys 1-3 take cards while the panel is open.</summary>
        public bool Open { get; private set; }
        public bool Waiting => !m.Ended && m.waves.InBreak && run.offer.Count > 0;

        public UpgradePanel(VisualElement parent, MatchSim match, Side viewer, HumanController controller)
        {
            m = match;
            run = m.Progress(viewer);
            control = controller;
            root = Ui.Area(parent, "deal");
            Ui.Box(root, "deal-shade");
            title = Ui.Text(root, "", "deal-title accent");
            sub = Ui.Text(root, "", "deal-sub");
            hand = Ui.Area(root, "row");
            VisualElement line = Ui.Area(root, "row");
            line.style.marginTop = 16;
            Ui.Button(line, viewer == Side.Hero ? "Свернуть и строить  [G]" : "Свернуть  [G]", Toggle, "");
            root.Show(false);
        }

        public void Toggle() => folded = !folded;

        public void Pick(int index)
        {
            if (!Open || swapAt >= 0 || index >= faces.Count) return;
            control.Enqueue(Command.PickCard(index));
            Ui.Sound?.Invoke("ui/card");
            for (int i = 0; i < faces.Count; i++) faces[i].AddToClassList(i == index ? "picked" : "dropped");
            swapAt = Time.unscaledTime + SwapSeconds;
        }

        /// <summary>Every frame. The next hand is dealt after the old one has flown away.</summary>
        public void Refresh()
        {
            if (m.waves.InBreak != wasBreak)
            {
                wasBreak = !wasBreak;
                folded = false;
            }
            if (Waiting && swapAt >= 0 && Time.unscaledTime < swapAt) return;
            bool swapped = swapAt >= 0;
            swapAt = -1;
            Open = Waiting && !folded;
            root.Show(Open);
            if (!Open)
            {
                shown.Clear();
                return;
            }
            sub.Set(Lang.F($"До волны {Ui.Clock(m.waves.TimeLeft)}. Оставшиеся карты выберет случай"));
            title.Set(Lang.F($"УРОВЕНЬ {run.Level}. ВЫБЕРИ КАРТУ {run.PicksThisBreak - run.Pending + 1}/{run.PicksThisBreak}"));
            if (!swapped && Same()) return;
            Deal();
        }

        bool Same()
        {
            if (shown.Count != run.offer.Count) return false;
            for (int i = 0; i < shown.Count; i++) if (shown[i] != run.offer[i]) return false;
            return true;
        }

        void Deal()
        {
            hand.Clear();
            faces.Clear();
            shown.Clear();
            Ui.Sound?.Invoke("ui/deal");
            for (int i = 0; i < run.offer.Count; i++)
            {
                RunCard c = run.offer[i];
                shown.Add(c);
                VisualElement face = Face(c, i);
                faces.Add(face);
                face.Play("in", 40 + 90 * i);
            }
        }

        VisualElement Face(RunCard c, int index)
        {
            VisualElement card = Ui.Box(hand, "run-card kind-" + c.kind.ToString().ToLowerInvariant()).Click(() => Pick(index));
            Ui.Area(card, "run-rays");
            Ui.Area(card, "run-line");
            Ui.Text(card, CardTexts.Kind(c), "run-kind");
            Ui.Icon(card, CardTexts.Icon(c), "run-pic");
            Ui.Text(card, CardTexts.Name(c), "run-name");
            string owner = CardTexts.Owner(c);
            if (owner != null) Ui.Text(card, owner, "run-owner");
            Ui.Text(card, CardTexts.About(run, c), "run-text");
            if (CardTexts.Numbers(run, c, out List<StatNumber> now, out List<StatNumber> next))
            {
                VisualElement gains = Ui.Area(card, "run-gains");
                foreach ((StatNumber delta, StatNumber total) in StatSigns.Changes(now, next)) Ui.Text(StatSigns.Gain(gains, delta, true), "= " + total.Amount, "gain-total");
            }
            else Ui.Text(card, CardTexts.Change(run, c), "run-change");
            VisualElement pips = Ui.Area(card, "run-pips");
            if (c.kind == CardKind.Star) Ui.Stars(pips, c.level + 1, c.max);
            else if (c.max > 1)
                for (int i = 0; i < c.max; i++) Ui.Area(pips, "run-pip " + (i < c.level ? "full" : i == c.level ? "next" : ""));
            Ui.Text(card, (index + 1).ToString(), "key run-key");
            return card;
        }
    }

    /// <summary>Words and numbers of a run card.</summary>
    public static class CardTexts
    {
        public static string Kind(RunCard c)
        {
            switch (c.kind)
            {
                case CardKind.Star: return "НОВАЯ ЗВЕЗДА";
                case CardKind.Learn: return "НОВЫЙ НАВЫК";
                case CardKind.Tune: return "ДОРАБОТКА";
                default: return "ПАССИВКА";
            }
        }

        public static string Icon(RunCard c) => c.skill != null ? "skill/" + c.skill.id : c.zombie != null ? "zombie/" + c.zombie.id : "passive/" + c.passive.id;

        public static string Name(RunCard c) => c.skill != null ? c.skill.displayName : c.zombie != null ? c.zombie.displayName : c.passive.displayName;

        public static string Owner(RunCard c) => c.kind == CardKind.Tune ? c.tune.displayName : c.skill != null && c.zombie != null ? c.zombie.displayName : null;

        public static string About(RunProgress run, RunCard c)
        {
            if (c.kind == CardKind.Tune) return c.zombie != null ? Lang.F($"{c.zombie.displayName}. {c.skill.description}") : c.skill.description;
            if (c.kind == CardKind.Star)
            {
                if (c.skill != null) return c.skill.StarText(c.level + 1);
                string text = c.zombie.StarText(c.level + 1).T();
                foreach (var skill in c.zombie.abilities)
                {
                    if (!run.Learned(skill)) continue;
                    string before = Strength(skill, run.Skill(skill, c.level));
                    string after = Strength(skill, run.Skill(skill, c.level + 1));
                    if (before != after) text += Lang.F($"\n{skill.displayName}: {before} → {after}");
                }
                return text;
            }
            if (c.kind == CardKind.Learn) return c.skill.learnText;
            // The last level is about the new rule, the number is written below.
            return c.level + 1 == c.max && c.passive.perk != "" ? c.passive.perk : c.passive.description;
        }

        /// <summary>What the card changes in numbers. False for cards without numbers of a skill or a type.</summary>
        public static bool Numbers(RunProgress run, RunCard c, out List<StatNumber> now, out List<StatNumber> next)
        {
            now = next = null;
            if (c.kind == CardKind.Star && c.skill == null)
            {
                now = StatSigns.Of(c.zombie, c.level);
                next = StatSigns.Of(c.zombie, c.level + 1);
            }
            else if (c.kind == CardKind.Star)
            {
                now = StatSigns.Of(c.skill.kind, run.Skill(c.skill, c.level));
                next = StatSigns.Of(c.skill.kind, run.Skill(c.skill, c.level + 1));
            }
            else if (c.kind == CardKind.Tune)
            {
                int star = run.Stars(c.zombie != null && c.zombie.type != ZombieType.Boss ? c.zombie.id : c.skill.id);
                SkillStar s = run.Skill(c.skill, star);
                now = StatSigns.Of(c.skill.kind, s);
                next = StatSigns.Of(c.skill.kind, Tuned(star, s, c));
            }
            return now != null;
        }

        public static string Change(RunProgress run, RunCard c) => c.kind == CardKind.Learn ? Often(run, c) :
            (c.level > 0 ? Passive(c.passive, c.level) + " → " : "") + Passive(c.passive, c.level + 1);

        static string Strength(SkillDef skill, SkillStar s) => skill.kind switch
        {
            SkillKind.ShieldWall => $"{s.power:0%}",
            SkillKind.Hijack => Lang.F($"{TowerSystem.HijackedDamage(100, s.power):0.#}%"),
            SkillKind.ToxicDeath => Lang.F($"{s.power:0.#}/с"),
            SkillKind.Throw or SkillKind.Zap or SkillKind.Ram or SkillKind.Pounce => Lang.F($"{s.power:0.#}"),
            _ => ""
        };

        static string Often(RunProgress run, RunCard c)
        {
            SkillStar s = run.Skill(c.skill, run.Stars(c.zombie.id));
            string power = Strength(c.skill, s);
            string rate = s.cooldown > 0 ? Lang.F($"Раз в {s.cooldown:0.#} с") : "При гибели".T();
            return power == "" ? rate : Lang.F($"Урон {power} · {rate}");
        }

        // The tuning adds up, so the next value is counted from the clean number, the others stay as they are.
        static SkillStar Tuned(int star, SkillStar now, RunCard c)
        {
            SkillStar next = c.tune.On(c.skill.At(star), c.level + 1);
            switch (c.tune.stat)
            {
                case SkillStat.Power: now.power = next.power; break;
                case SkillStat.Radius: now.radius = next.radius; break;
                case SkillStat.Duration: now.duration = next.duration; break;
                case SkillStat.Slow: now.slow = next.slow; break;
                case SkillStat.Cooldown: now.cooldown = next.cooldown; break;
            }
            return now;
        }

        public static string Passive(PassiveDef d, int level)
        {
            float v = d.At(level);
            switch (d.stat)
            {
                case StatKind.Parties: return "+" + Texts.Hordes(Mathf.RoundToInt(v));
                case StatKind.Regen: return Lang.F($"+{v:0.#} в секунду");
                case StatKind.SkillCooldown: return "−" + Percent(1 - 1 / (1 + v));
                default: return d.Plain ? Lang.F($"+{v:0} здоровья") : "+" + Percent(v);
            }
        }

        static string Percent(float share) => Mathf.RoundToInt(share * 100) + "%";
    }
}
