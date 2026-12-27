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
        readonly Label wave, clock, enemyInfo;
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
            clock = Ui.Text(plate, "", "wave-clock");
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

            VisualElement enemy = Ui.Plate(root, "enemy");
            VisualElement row = Ui.Area(enemy, "row");
            VisualElement text = Ui.Area(row, "grow");
            enemyInfo = Ui.Text(text, "", "small right");
            enemyHp = new UiBar(text, new Color(0.3f, 0.7f, 0.36f));
            enemyHp.root.Show(viewer == Side.Zombie);
            VisualElement face = Ui.Area(row, "face");
            face.style.marginLeft = 10;
            Ui.Icon(face, viewer == Side.Hero ? "zombie/walking" : "hero");
        }

        /// <summary>The clock stays while the cards are open, the rest makes room for them.</summary>
        public void Refresh(bool cardsOpen)
        {
            gen.Show(!cardsOpen);
            WaveSystem w = m.waves;
            wave.Set(w.Phase == MatchPhase.Wave && w.Final ? "ПОСЛЕДНЯЯ ВОЛНА" : w.Phase == MatchPhase.Wave ? $"ВОЛНА {w.WaveNumber}" : w.Phase == MatchPhase.Prep ? "ПОДГОТОВКА" : $"ПЕРЕРЫВ ПЕРЕД ВОЛНОЙ {w.WaveNumber}");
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
            generator.Set(g.hp / g.maxHp, m.core.Out ? $"Генератор без сердца   {g.hp:0}" : w.Overtime ? $"Генератор умирает   {g.hp:0}" : $"{g.hp:0} / {g.maxHp:0}");
            ZombieState b = w.Boss;
            bossLine.Show(b != null);
            if (b != null) boss.Set(b.hp / b.maxHp, $"{b.def.displayName}   {b.hp:0} / {b.maxHp:0}");

            if (ready != null)
            {
                ready.Show(w.InBreak && !cardsOpen);
                bool done = w.IsReady(viewer);
                ready.text = done ? "Ждём соперника" : w.Phase == MatchPhase.Prep ? "Начать первую волну  [Enter]" : "Начать волну  [Enter]";
                ready.SetEnabled(!done);
            }

            if (viewer == Side.Hero) enemyInfo.Set($"Орда, уровень {m.hordeProgress.Level}\nЗомби в магазине: {m.zombies.Count}\nОрд на волну: {m.horde.Parties}");
            else
            {
                enemyInfo.Set($"Герой, уровень {m.heroProgress.Level}\nБашен: {m.towers.Count}");
                enemyHp.Set(m.hero.hp / m.hero.maxHp, Mathf.CeilToInt(m.hero.hp).ToString());
            }
        }
    }

    /// <summary>Level of the run, the way to the next one and everything already taken.</summary>
    public sealed class RunPlate
    {
        readonly RunProgress run;
        readonly MatchSim m;
        readonly UpgradePanel cards;
        readonly Side side;
        readonly Label level, wait;
        readonly UiBar points;
        readonly VisualElement build;
        readonly Button open;
        int shown = -1, lastLevel = 1;

        public RunPlate(VisualElement root, MatchSim match, Side viewer, UpgradePanel panel)
        {
            m = match;
            side = viewer;
            run = m.Progress(viewer);
            cards = panel;
            VisualElement corner = Ui.Area(root, "level");
            VisualElement plate = Ui.Plate(corner);
            VisualElement line = Ui.Area(plate, "row");
            level = Ui.Text(line, "", "level-num pulse");
            VisualElement text = Ui.Area(line, "grow");
            wait = Ui.Text(text, "", "small");
            points = new UiBar(text, side == Side.Hero ? new Color(0.95f, 0.72f, 0.1f) : new Color(0.86f, 0.28f, 0.62f));
            points.root.style.marginTop = 4;
            open = Ui.Button(corner, "", () => cards.Toggle(), "main");
            build = Ui.Area(corner, "build");
        }

        public void Refresh()
        {
            level.Set(run.Level.ToString());
            if (run.Level != lastLevel)
            {
                lastLevel = run.Level;
                level.AddToClassList("up");
                level.schedule.Execute(() => level.RemoveFromClassList("up")).StartingIn(380);
            }
            WaveSystem w = m.waves;
            wait.Set(run.Pending > 0 ? w.InBreak ? "Карты ждут выбора" : $"Карт в перерыве: {run.Pending}" : w.Final ? "Последняя волна" : $"После волны карт: {m.balance.cardsPerLevel}");
            wait.EnableInClassList("accent", run.Pending > 0);
            points.Set(w.InBreak ? 0 : 1 - w.TimeLeft / w.Current.seconds);
            open.Show(cards.Waiting && !cards.Open);
            open.text = $"Карты: {run.Pending}  [G]";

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
                case CardKind.Tune: return $"{c.tune.displayName}: {c.level} из {c.max}";
                case CardKind.Passive:
                    return $"{c.passive.description} {CardTexts.Passive(c.passive, c.level)}" + (c.level >= c.max && c.passive.perk != "" ? "\n" + c.passive.perk : "");
                default: return c.skill.learnText;
            }
        }

        static string StarsOf(RunCard c)
        {
            string text = $"Звёзд: {c.level} из {c.max}";
            for (int i = 2; i <= c.level; i++) text += "\n" + (c.skill != null ? c.skill.StarText(i) : c.zombie.StarText(i));
            return text;
        }
    }
}
