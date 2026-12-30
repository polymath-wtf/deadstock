using TD.Features;
using TD.Shared;
using UnityEngine;
using UnityEngine.UIElements;
using Random = UnityEngine.Random;

namespace TD.Presentation
{
    /// <summary>First page: the side, the style of the store and the start.</summary>
    public sealed partial class MainMenu
    {
        void PlayPage()
        {
            stage.Look(side == Side.Hero ? MenuPlace.Hero : MenuPlace.Horde, -1, 0.325f);
            Ui.Area(page, "menu-left-shade");
            VisualElement box = Ui.Area(page, "home");
            Ui.Text(box, "Последняя", "logo-top");
            Ui.Text(box, "смена", "logo");
            Ui.Area(box, "stripes logo-stripes");
            Ui.Text(box, "Магазин закрыт. Генератор ещё гудит. Они уже у дверей.", "logo-sub");

            VisualElement line = Ui.Area(box, "row");
            SideTile(line, Side.Hero, "hero", "Герой", "Обыщи полки, поставь башни\nи удержи генератор");
            SideTile(line, Side.Zombie, "zombie/boss", "Орда", "Веди орду, вселяйся в зомби\nи погаси свет");

            Ui.Text(box, "Стиль магазина", "small dim home-label");
            line = Ui.Area(box, "row");
            foreach (LevelThemeDef t in themes) StyleTile(line, t);
            StyleTile(line, null);

            bool hero = side == Side.Hero;
            line = Ui.Area(box, "row start-line");
            Ui.Icon(Ui.Box(line, "bots").Click(() => onPlay(ControllerKind.Bot, ControllerKind.Bot, 0))
                .Tip(() => ("Баланс: бот против бота", Lang.F($"Обе стороны ведут боты с наборами на {db.balance.powerBudget} очков силы, а ты смотришь, кто сильнее. Наград нет.\nF1 показывает цифры боя и меняет скорость."))), "ui/bots", "bots-pic");
            VisualElement start = Ui.Box(line, "go").Click(() => onPlay(hero ? ControllerKind.Human : ControllerKind.Bot, hero ? ControllerKind.Bot : ControllerKind.Human, 0));
            Ui.Area(start, "go-shine");
            Ui.Text(start, hero ? "Начать смену" : "Начать штурм", "go-text");
            Ui.Text(start, "5 волн против бота с набором на столько же очков силы", "go-sub");
        }

        void SideTile(VisualElement parent, Side s, string icon, string name, string text)
        {
            VisualElement b = Ui.Box(parent, "side" + (s == Side.Zombie ? " horde" : "")).Click(() =>
            {
                side = s;
                Rebuild();
            });
            b.EnableInClassList("on", side == s);
            Ui.Area(b, "side-rays");
            Ui.Icon(b, icon, "side-pic");
            Ui.Area(b, "side-shade");
            Ui.Area(b, "side-line");
            VisualElement foot = Ui.Area(b, "side-foot");
            Ui.Text(foot, name, "side-name");
            Ui.Text(foot, text, "side-text");
        }

        void StyleTile(VisualElement parent, LevelThemeDef t)
        {
            string id = t != null ? t.id : "";
            VisualElement b = Ui.Box(parent, "style").Click(() => ChooseStyle(t)).Tip(() => t != null ? (t.displayName, t.description) : ("Случайный", "Каждый матч проходит в новом магазине. Стиль не меняет правила."));
            b.EnableInClassList("on", p.theme == id);
            Ui.Icon(b, t != null ? "theme/" + t.id : "ui/theme_random", t != null ? "style-pic" : "style-dice");
            Ui.Area(b, "style-line");
            Ui.Text(b, t != null ? t.displayName : "Случайный", "style-name");
        }

        void ChooseStyle(LevelThemeDef t)
        {
            p.theme = t != null ? t.id : "";
            onChanged?.Invoke();
            Rebuild();
            curtain.AddToClassList("on");
            curtain.schedule.Execute(() =>
            {
                stage.SetTheme(t != null ? t : themes[Random.Range(0, themes.Length)]);
                curtain.RemoveFromClassList("on");
            }).StartingIn(200);
        }

        void ToggleOptions()
        {
            if (options == null) Options();
            else CloseOptions();
        }

        void CloseOptions()
        {
            options?.RemoveFromHierarchy();
            options = null;
        }

        void Options()
        {
            CloseOptions();
            options = Ui.Box(root, "fill overlay");
            VisualElement box = Ui.Plate(options, "menu-box lit");
            Ui.Text(box, "Настройки", "big center");
            LanguageRow(box);
            MatchHud.Settings(box);
            VisualElement line = Ui.Box(box, "row seed");
            Ui.Text(line, "Номер магазина", "grow");
            var seed = new IntegerField { value = 0, maxLength = 7 };
            seed.With(line, "seed-field");
            Ui.Button(line, "Играть", () => onPlay(side == Side.Hero ? ControllerKind.Human : ControllerKind.Bot, side == Side.Hero ? ControllerKind.Bot : ControllerKind.Human, Mathf.Max(0, seed.value)), "small");
            Ui.Text(box, "Одинаковый номер даёт одинаковую карту. 0 значит случайная.", "small dim pre-wrap");
            Ui.Button(box, "Повторить обучение", () =>
            {
                Tutorial.Forget();
                Say("Подсказки появятся в следующем матче", true);
            });
            Button reset = null;
            bool sure = false;
            reset = Ui.Button(box, "Стереть прогресс", () =>
            {
                if (sure) { onReset(); return; }
                sure = true;
                reset.Set("Точно стереть всё? Нажми ещё раз");
                reset.AddToClassList("danger");
            });
            line = Ui.Box(box, "row leave");
            if (onQuit != null) Ui.Button(line, "Выйти из игры", onQuit, "grow");
            Ui.Button(line, "Готово", CloseOptions, "main grow");
        }

        /// <summary>The flag of the current language. A click changes it at once.</summary>
        void LanguageRow(VisualElement parent)
        {
            VisualElement line = Ui.Box(parent, "row language");
            Ui.Text(line, "Язык", "grow");
            VisualElement flag = Ui.Box(line, "flag").Click(() =>
            {
                Lang.Set(!Lang.English);
                Rebuild();
                Options();
            });
            // The name of the language is translated too, so it always names the current one.
            Ui.Text(flag, "Русский", "f");
            Ui.Icon(flag, Lang.English ? "ui/flag_en" : "ui/flag_ru", "flag-pic");
        }
    }
}
