using System.Collections.Generic;
using TD.Entities;
using TD.Features;
using TD.Shared;
using UnityEngine;
using UnityEngine.UIElements;

namespace TD.Presentation
{
    /// <summary>The wave clock, the generator, the boss and the other side.</summary>
    public sealed class TopHud
    {
        readonly MatchSim m;
        readonly Side viewer;
        readonly Label wave, clock, remaining;
        readonly List<VisualElement> pips = new List<VisualElement>();
        readonly VisualElement final, bossLine, gen;
        readonly UiBar generator, boss, enemyHp;
        readonly Button ready;

        public TopHud(VisualElement root, MatchSim match, Side side, HumanController control)
        {
            m = match;
            viewer = side;
            VisualElement top = Ui.Area(root, "top");
            VisualElement plate = Ui.Plate(top, "wave");
            wave = Ui.Text(plate, "", "wave-name");
            var status = Ui.Area(plate, "row wave-status");
            clock = Ui.Text(status, "", "wave-clock");
            var opponent = Ui.Area(status, "row wave-opponent");
            Ui.Icon(opponent, viewer == Side.Hero ? "zombie/walking" : "hero", "i32");
            if (viewer == Side.Hero) remaining = Ui.Text(opponent, "", "wave-count");
            else enemyHp = new UiBar(opponent, new Color(0.3f, 0.7f, 0.36f));
            VisualElement line = Ui.Area(plate, "pips");
            for (int i = 1; i < m.waves.WaveCount; i++) pips.Add(Ui.Area(line, "pip"));
            final = Ui.Icon(line, "ui/skull", "pip-boss");

            gen = Ui.Area(top, "row gen");
            Ui.Icon(gen, "ui/generator", "i32");
            generator = new UiBar(gen, new Color(0.92f, 0.62f, 0.12f), "tall");
            bossLine = Ui.Area(top, "row boss");
            Ui.Icon(bossLine, "zombie/boss", "i44");
            boss = new UiBar(bossLine, new Color(0.82f, 0.17f, 0.14f));

            if (control != null) ready = Ui.Button(top, "", () => control.Enqueue(Command.Ready()), "main ready");

        }

        /// <summary>The clock stays while the cards are open, the rest makes room for them.</summary>
        public void Refresh(bool cardsOpen)
        {
            gen.Show(!cardsOpen);
            WaveSystem w = m.waves;
            wave.Set(w.Phase == MatchPhase.Wave && w.Final ? "ПОСЛЕДНЯЯ ВОЛНА" : w.Phase == MatchPhase.Wave ? Lang.F($"ВОЛНА {w.WaveNumber}") : w.Phase == MatchPhase.Prep ? "ПОДГОТОВКА" : Lang.F($"ПЕРЕРЫВ ПЕРЕД ВОЛНОЙ {w.WaveNumber}"));
            clock.Set(w.Overtime ? "!!!" : Ui.Clock(w.TimeLeft));
            clock.EnableInClassList("hurry", w.Overtime || (w.InBreak && w.TimeLeft < 6));
            for (int i = 0; i < pips.Count; i++)
            {
                bool now = w.Phase == MatchPhase.Wave && w.WaveNumber == i + 1;
                pips[i].EnableInClassList("now", now);
                pips[i].EnableInClassList("done", w.WaveNumber > i + 1);
            }
            final.EnableInClassList("now", w.Phase == MatchPhase.Wave && w.Final);

            GeneratorState g = m.generator;
            generator.Set(g.hp / g.maxHp, m.core.Out ? Lang.F($"Без предохранителя   {g.hp:0}") : w.Overtime ? Lang.F($"Генератор умирает   {g.hp:0}") : $"{g.hp:0} / {g.maxHp:0}");
            ZombieState b = w.Boss;
            bossLine.Show(b != null);
            if (b != null) boss.Set(b.hp / b.maxHp, Lang.F($"{b.def.displayName}   {b.hp:0} / {b.maxHp:0}"));

            if (ready != null)
            {
                ready.Show(w.InBreak && !cardsOpen);
                bool done = w.IsReady(viewer);
                ready.Set(done ? "Ждём соперника" : w.Phase == MatchPhase.Prep ? "Начать первую волну  [Enter]" : "Начать волну  [Enter]");
                ready.SetEnabled(!done);
            }

            if (viewer == Side.Hero) remaining.Set(m.horde.WavePacksRemaining.ToString());
            else enemyHp.Set(m.hero.hp / m.hero.maxHp, Mathf.Max(0, Mathf.CeilToInt(m.hero.hp)).ToString());
        }
    }

    /// <summary>Chosen upgrades and a way back to an unfinished offer.</summary>
    public sealed class RunPlate
    {
        readonly RunProgress run;
        readonly UpgradePanel cards;
        readonly VisualElement build;
        readonly Button open;
        int shown = -1;

        public RunPlate(VisualElement root, MatchSim match, Side viewer, UpgradePanel panel)
        {
            run = match.Progress(viewer);
            cards = panel;
            VisualElement corner = Ui.Area(root, "level");
            corner.EnableInClassList("below-vitals", viewer == Side.Hero);
            open = Ui.Button(corner, "", () => cards.Toggle(), "main");
            build = Ui.Area(corner, "build");
        }

        public void Refresh()
        {
            open.Show(cards.Waiting && !cards.Open);
            open.Set(Lang.F($"Карты: {run.Pending}  [G]"));

            int sum = 0;
            foreach (RunCard c in run.cards) sum += c.level;
            if (sum == shown) return;
            shown = sum;
            build.Clear();
            foreach (RunCard c in run.cards)
            {
                int taken = c.kind == CardKind.Star ? c.level - 1 : c.level;
                if (taken == 0) continue;
                RunCard card = c;
                VisualElement item = Ui.Box(build, "build-item").Tip(() => (CardTexts.Name(card), Tip(card)));
                Ui.Icon(item, CardTexts.Icon(c), "i32");
                Ui.Text(item, c.kind == CardKind.Star ? "★" + c.level : c.kind == CardKind.Learn ? "" : "+" + c.level, "build-num " + (c.kind == CardKind.Star ? "gold" : ""));
            }
        }

        static string Tip(RunCard c)
        {
            switch (c.kind)
            {
                case CardKind.Star: return StarsOf(c);
                case CardKind.Tune: return Lang.F($"{c.tune.displayName}: {c.level} из {c.max}");
                case CardKind.Passive:
                    return c.passive.description.T() + " " + CardTexts.Passive(c.passive, c.level) + (c.level >= c.max && c.passive.perk != "" ? "\n" + c.passive.perk.T() : "");
                default: return c.skill.learnText;
            }
        }

        static string StarsOf(RunCard c)
        {
            string text = Lang.F($"Звёзд: {c.level} из {c.max}");
            for (int i = 2; i <= c.level; i++) text += "\n" + (c.skill != null ? c.skill.StarText(i) : c.zombie.StarText(i)).T();
            return text;
        }
    }
}
