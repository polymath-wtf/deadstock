using System;
using System.Collections.Generic;
using TD.Entities;
using TD.Features;
using TD.Shared;
using UnityEngine;
using UnityEngine.UIElements;

namespace TD.Presentation
{
    /// <summary>What the buttons of the HUD can do outside the match rules.</summary>
    public sealed class HudActions
    {
        public Action again, restart, menu;
        /// <summary>Against a bot the match really stops, against a person it goes on.</summary>
        public bool canPause;
        public Func<float> speed;
        public Action<float> setSpeed;
        public Func<string> stats;
        /// <summary>Sends a debug command as any side.</summary>
        public Action<Command> debug;
    }

    /// <summary>Everything on the screen during a match. The bottom part depends on the side.</summary>
    public sealed class MatchHud
    {
        const float RefreshSeconds = 0.1f, ToastSeconds = 3.4f, BannerSeconds = 2, GivenSeconds = 6;

        readonly MatchSim m;
        readonly MatchView view;
        readonly VisualElement root;
        readonly HumanController control;
        readonly HudActions actions;
        readonly ISideHud side;
        readonly UpgradePanel cards;
        readonly WorldMarks marks;
        readonly TopHud top;
        readonly RunPlate run;
        readonly Tutorial tutorial;
        readonly Label banner, bannerSub, stats;
        readonly VisualElement bannerBox, toasts, debug, pause, hurt, given;
        readonly List<(Label label, float until)> feed = new List<(Label, float)>();
        float refreshIn, bannerUntil, hurtPower, givenUntil;
        int rejected;

        /// <summary>Keys 1-3 belong to the cards now.</summary>
        public bool CardsOpen => cards != null && cards.Open;
        public bool PauseOpen { get; private set; }
        readonly VisualElement pauseMenu;
        VisualElement settings;

        public MatchHud(VisualElement parent, MatchSim match, MatchView matchView, CameraRig rig, HumanController controller,
            HeroInput hero, CommanderInput commander, HudActions hudActions)
        {
            m = match;
            view = matchView;
            control = controller;
            actions = hudActions;
            Side viewer = commander != null ? Side.Zombie : Side.Hero;
            root = Ui.Area(parent, "root fill " + (viewer == Side.Zombie ? "horde" : ""));
            hurt = Ui.Area(root, "fill hurt");
            marks = new WorldMarks(root, m, view, rig, hero, commander);
            top = new TopHud(root, m, viewer, control);
            toasts = Ui.Area(root, "toasts");

            if (hero != null) side = new HeroHud(root, m, hero);
            if (commander != null) side = new CommanderHud(root, m, commander, view);
            if (control != null)
            {
                cards = new UpgradePanel(root, m, viewer, control);
                run = new RunPlate(root, m, viewer, cards);
                tutorial = new Tutorial(root, m, viewer, hero, commander);
            }

            bannerBox = Ui.Area(root, "banner");
            Ui.Area(bannerBox, "stripes");
            banner = Ui.Text(bannerBox, "", "banner-text");
            Ui.Area(bannerBox, "stripes");
            bannerSub = Ui.Text(bannerBox, "", "banner-sub");

            given = Ui.Plate(root, "given");
            given.Show(false);

            debug = Ui.Plate(root, "debug");
            stats = Ui.Text(debug, "", "small dim pre-wrap");
            if (m.config.allowDebug)
            {
                Ui.Button(debug, "Пропустить фазу", () => actions.debug(Command.DebugSkipPhase()), "small");
                Ui.Button(debug, "Дать ресурсы", () => actions.debug(Command.DebugResources()), "small");
                Ui.Button(debug, "Убить Директора", () => actions.debug(Command.DebugKillBoss()), "small");
            }
            VisualElement speeds = Ui.Area(debug, "row");
            foreach (float s in new[] { 0.25f, 1f, 3f, 8f })
            {
                float speed = s;
                Ui.Button(speeds, "×" + s, () => actions.setSpeed(speed), "small");
            }
            debug.Show(false);

            pause = Ui.Box(root, "fill overlay");
            VisualElement box = pauseMenu = Ui.Plate(pause, "menu-box");
            Ui.Text(box, actions.canPause ? "ПАУЗА" : "МЕНЮ", "big center accent");
            Ui.Text(box, actions.canPause ? "Время остановлено" : "Матч не останавливается", "center dim");
            Ui.Button(box, "Вернуться в бой", TogglePause, "main");
            Ui.Button(box, "Настройки", OpenSettings);
            Ui.Button(box, "Начать заново", () => actions.restart());
            Ui.Button(box, "Сдаться и выйти в меню", () => actions.menu());
            pause.Show(false);

            m.OnEvent += OnEvent;
            OnPhase();
        }

        void OpenSettings()
        {
            settings = Ui.Plate(pause, "menu-box lit");
            pauseMenu.Show(false);
            Ui.Text(settings, "Настройки", "big center");
            Settings(settings);
            Ui.Button(settings, "Назад", CloseSettings, "main");
        }

        void CloseSettings()
        {
            settings.RemoveFromHierarchy();
            settings = null;
            pauseMenu.Show(true);
        }

        /// <summary>Display and audio controls shared with the main menu.</summary>
        public static void Settings(VisualElement parent)
        {
            DisplaySettings.Controls(parent);
            Row("Звуки", GameSound.Master, v => GameSound.Master = v);
            Row("Музыка", GameSound.Music, v => GameSound.Music = v);

            void Row(string name, float value, Action<float> set)
            {
                VisualElement line = Ui.Box(parent, "slider-row");
                Ui.Text(line, name);
                var s = new Slider(0, 1) { value = value, focusable = false };
                s.RegisterValueChangedCallback(e => set(e.newValue));
                s.With(line, "grow");
            }
        }

        public void Dispose() => m.OnEvent -= OnEvent;
        public void ToggleDebug() => debug.Show(debug.resolvedStyle.display == DisplayStyle.None);

        public void TogglePause()
        {
            if (settings != null)
            {
                CloseSettings();
                if (!m.Ended) return;
            }
            PauseOpen = !PauseOpen;
            pause.Show(PauseOpen);
        }

        public void PickCard(int index) => cards?.Pick(index);
        public void ToggleCards() => cards?.Toggle();

        public void Frame(float dt)
        {
            marks.Frame();
            cards?.Refresh();
            root.EnableInClassList("choosing", CardsOpen);
            float now = Time.unscaledTime;
            if (feed.Count > 0 && now > feed[0].until)
            {
                feed[0].label.RemoveFromHierarchy();
                feed.RemoveAt(0);
            }
            if (givenUntil > 0 && now > givenUntil)
            {
                givenUntil = 0;
                given.Show(false);
            }
            float left = bannerUntil - now;
            bannerBox.style.opacity = Mathf.Clamp01(left * 3);
            float pop = Mathf.Clamp01((BannerSeconds - left) * 6);
            bannerBox.style.scale = new Scale(Vector3.one * Mathf.Lerp(1.5f, 1, 1 - (1 - pop) * (1 - pop)));
            Hurt(dt);
            if (control != null && control.RejectedCount != rejected)
            {
                rejected = control.RejectedCount;
                string text = Texts.Rejected(control.LastRejected, control.LastResult);
                if (text != null)
                {
                    Toast(text, "bad");
                    GameSound.Play("ui/no", 0.5f);
                }
            }
            refreshIn -= dt;
            if (refreshIn > 0) return;
            refreshIn = RefreshSeconds;
            top.Refresh(CardsOpen);
            run?.Refresh();
            side?.Refresh();
            tutorial?.Refresh();
            if (debug.resolvedStyle.display != DisplayStyle.None) stats.text = actions.stats();
        }

        /// <summary>Red edges: a flash for every hit and a pulse when little health is left.</summary>
        void Hurt(float dt)
        {
            hurtPower = Mathf.MoveTowards(hurtPower, 0, dt * 1.8f);
            float low = view.View == Viewpoint.Hero && m.hero.Alive ? Mathf.Clamp01(1 - m.hero.hp / m.hero.maxHp / 0.35f) * (0.45f + 0.2f * Mathf.Sin(Time.unscaledTime * 6)) : 0;
            hurt.style.opacity = Mathf.Max(hurtPower, low);
        }

        // ---- Messages

        void OnEvent(MatchEvent e)
        {
            marks.OnEvent(e);
            if (e.type == MatchEventType.PhaseChanged) OnPhase();
            else if (e.type == MatchEventType.CoreRipped) Banner("СВЕТ ПОГАС", view.View == Viewpoint.Commander ? "Унеси предохранитель к открытому входу" : "Верни предохранитель в генератор");
            else if (e.type == MatchEventType.CoreRestored) Banner("СВЕТ ВЕРНУЛСЯ", "");
            else if (e.type == MatchEventType.HeroHurt && view.View == Viewpoint.Hero) hurtPower = Mathf.Min(0.9f, hurtPower + 0.25f + e.value * 0.012f);
            string text = Texts.Event(m, e, view.View);
            if (text != null) Toast(text, "");
        }

        void OnPhase()
        {
            WaveSystem w = m.waves;
            bool commander = view.View == Viewpoint.Commander;
            if (w.Phase == MatchPhase.Wave && w.Final) Banner("ДИРЕКТОР ИДЁТ", commander ? "Директор вырвет предохранитель" : "Убей Директора и защити предохранитель");
            else if (w.Phase == MatchPhase.Wave) Banner(Lang.F($"ВОЛНА {w.WaveNumber}"), "");
            else if (w.Phase == MatchPhase.Prep) Banner("ГОТОВЬСЯ", commander ? "Расставь орды по входам" : "Обыщи магазин и построй башни");
            else Banner("ПЕРЕРЫВ", "Выбери карты и готовься");
            if (w.Phase == MatchPhase.Wave && control != null) Given(m.Progress(view.View == Viewpoint.Commander ? Side.Zombie : Side.Hero).given);
        }

        /// <summary>Cards that came by chance, because the break ended before the choice.</summary>
        void Given(List<RunCard> list)
        {
            if (list.Count == 0) return;
            given.Clear();
            Ui.Text(given, "ВЫБРАЛ СЛУЧАЙ", "f center accent");
            VisualElement line = Ui.Area(given, "row center-row");
            foreach (RunCard c in list)
            {
                VisualElement card = Ui.Area(line, "given-card");
                Ui.Icon(card, CardTexts.Icon(c), "i56");
                Ui.Text(card, CardTexts.Name(c), "f center");
                Ui.Text(card, CardTexts.Kind(c), "small dim center");
            }
            given.Show(true);
            given.Play("in", 10);
            givenUntil = Time.unscaledTime + GivenSeconds;
        }

        void Banner(string text, string sub)
        {
            banner.Set(text);
            bannerSub.Set(sub);
            bannerUntil = Time.unscaledTime + BannerSeconds;
        }

        void Toast(string text, string classes)
        {
            text = text.T();
            if (feed.Count > 0 && feed[feed.Count - 1].label.text == text) return;
            while (feed.Count > 4)
            {
                feed[0].label.RemoveFromHierarchy();
                feed.RemoveAt(0);
            }
            Label label = Ui.Text(toasts, text, "toast " + classes);
            label.Play("in");
            feed.Add((label, Time.unscaledTime + ToastSeconds));
        }

        // ---- The end

        public void ShowResult(MatchReward reward)
        {
            if (PauseOpen) TogglePause();
            MatchResult r = m.result;
            VisualElement overlay = Ui.Box(root, "fill overlay");
            VisualElement box = Ui.Plate(overlay, "result lit");
            string title = reward != null ? reward.won ? "ПОБЕДА" : "ПОРАЖЕНИЕ" : r.winner == Side.Hero ? "ПОБЕДИЛ ГЕРОЙ" : "ПОБЕДИЛА ОРДА";
            Ui.Text(box, title, "title center " + (reward == null ? "gold" : reward.won ? "good" : "bad"));
            Ui.Area(box, "stripes").style.width = 380;
            Ui.Text(box, Texts.Reason(r.reason), "center").style.marginTop = 10;

            VisualElement numbers = Ui.Box(box, "row middle");
            Stat(numbers, $"{r.wave} / {m.waves.WaveCount}", "волна");
            Stat(numbers, Ui.Clock(r.seconds), "время матча");
            Stat(numbers, r.kills.ToString(), "убито зомби");
            Stat(numbers, r.partsSpent.ToString("0"), "запчастей в деле");

            if (reward != null)
            {
                Ui.Text(box, "НАГРАДА", "f dim");
                VisualElement loot = Ui.Box(box, "row wrap middle start");
                if (reward.currency > 0) Loot(loot, reward.side == Side.Hero ? "ui/scrap" : "ui/brains", $"+{reward.currency}", Texts.Currency(reward.side));
                if (reward.accountXp > 0) Loot(loot, "ui/level", $"+{reward.accountXp}", reward.won ? "опыт" : Lang.F($"опыт, пройдено волн: {r.wavesPassed}"));
                for (int i = 0; i < reward.items.Count; i++)
                {
                    string id = reward.items[i];
                    string label = i == 0 ? "За победу" : "Бонус";
                    Loot(loot, (reward.side == Side.Hero ? "item/" : "trophy/") + id, label, m.db.Item(id)?.displayName ?? id);
                }
                bool empty = reward.currency == 0 && reward.accountXp == 0 && reward.items.Count == 0;
                Ui.Text(box, empty ? "Пока пусто. Опыт дают за каждую пройденную волну." : "Всё уже на складе", "small center " + (empty ? "dim" : "good"));
                if (reward.levelAfter > reward.levelBefore) Ui.Text(box, Lang.F($"НОВЫЙ УРОВЕНЬ АККАУНТА: {reward.levelAfter}"), "big gold center");
            }
            VisualElement line = Ui.Box(box, "row middle");
            line.style.marginTop = 18;
            Ui.Button(line, "Ещё смена", () => actions.again(), "main");
            Ui.Button(line, "В меню", () => actions.menu());
        }

        static void Stat(VisualElement parent, string number, string name)
        {
            VisualElement s = Ui.Box(parent, "stat");
            Ui.Text(s, number, "stat-num");
            Ui.Text(s, name, "small dim");
        }

        static void Loot(VisualElement parent, string icon, string number, string name)
        {
            VisualElement s = Ui.Box(parent, "loot");
            Ui.Icon(s, icon, "i72");
            if (number.Length > 0) Ui.Text(s, number, "f gold");
            Ui.Text(s, name, "small center pre-wrap");
        }
    }
}
