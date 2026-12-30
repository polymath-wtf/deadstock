using System;
using System.Collections.Generic;
using TD.Entities;
using TD.Features;
using TD.Shared;
using UnityEngine;
using UnityEngine.UIElements;
using Random = UnityEngine.Random;

namespace TD.Presentation
{
    /// <summary>
    /// Main menu over a living store. This part holds the frame: tabs, money, levels, messages and the shared widgets.
    /// Pages are in the other parts. A page is built again after every change, the store behind it changes at once.
    /// </summary>
    public sealed partial class MainMenu
    {
        enum Tab { Play, Hero, Bench, Horde, Lab }

        const int PowerPips = 25;

        static readonly (string icon, string name)[] tabs =
        {
            ("ui/play", "Смена"), ("hero", "Герой"), ("ui/hammer", "Верстак"), ("ui/skull", "Орда"), ("ui/flask", "Лаборатория")
        };

        public Action<ControllerKind, ControllerKind, int> onPlay;
        public Action onChanged, onReset;
        /// <summary>Leaves the game. Empty where there is nothing to close, like a browser page.</summary>
        public Action onQuit;

        readonly GameDatabase db;
        readonly PlayerProfile p;
        readonly LevelThemeDef[] themes;
        readonly MenuStage stage;
        readonly VisualElement root, bar, page, curtain, note;
        readonly Label noteText;
        VisualElement options;

        Tab tab = Tab.Play;
        Side side = Side.Hero;
        int noteId;
        bool dragging;
        float dragX;

        public MainMenu(VisualElement parent, GameDatabase database, PlayerProfile profile, LevelThemeDef[] allThemes, MenuStage menuStage)
        {
            db = database;
            p = profile;
            themes = allThemes;
            stage = menuStage;
            parent.Clear();
            root = Ui.Box(parent, "root fill menu");
            Ui.Area(root, "menu-top-shade");
            Ui.Area(root, "menu-low-shade");
            page = Ui.Area(root, "page");
            bar = Ui.Area(root, "topbar");
            note = Ui.Plate(root, "note lit");
            note.pickingMode = PickingMode.Ignore;
            noteText = Ui.Text(note, "", "f");
            curtain = Ui.Area(root, "fill curtain on");
            root.RegisterCallback<PointerDownEvent>(OnDown);
            root.RegisterCallback<PointerMoveEvent>(OnDrag);
            root.RegisterCallback<PointerUpEvent>(e => dragging = false);
            root.RegisterCallback<PointerLeaveEvent>(e => dragging = false);

            stage.SetTheme(Array.Find(themes, t => t.id == p.theme) ?? themes[Random.Range(0, themes.Length)]);
            Open(Tab.Play);
            curtain.schedule.Execute(() => curtain.RemoveFromClassList("on")).StartingIn(60);
        }

        void OnDown(PointerDownEvent e)
        {
            if (e.target != root) return;
            dragging = true;
            dragX = e.position.x;
        }

        void OnDrag(PointerMoveEvent e)
        {
            if (!dragging) return;
            stage.Drag(e.position.x - dragX);
            dragX = e.position.x;
        }

        // ---- Pages

        void Open(Tab next)
        {
            tab = next;
            Rebuild();
            page.Play("in", 30);
        }

        void Rebuild()
        {
            CancelDeckDrag();
            root.EnableInClassList("horde", tab == Tab.Horde || tab == Tab.Lab || tab == Tab.Play && side == Side.Zombie);
            page.Clear();
            switch (tab)
            {
                case Tab.Play: PlayPage(); break;
                case Tab.Hero: HeroPage(); break;
                case Tab.Horde: HordePage(); break;
                case Tab.Bench: CraftPage(Side.Hero); break;
                case Tab.Lab: CraftPage(Side.Zombie); break;
            }
            Bar();
        }

        /// <summary>After every change of the profile.</summary>
        void Changed()
        {
            onChanged?.Invoke();
            stage.Dress();
            Rebuild();
        }

        void Bar()
        {
            bar.Clear();
            VisualElement line = Ui.Area(bar, "row");
            for (int i = 0; i < tabs.Length; i++)
            {
                var t = (Tab)i;
                VisualElement b = Ui.Box(line, "tab").Click(() => Open(t));
                b.EnableInClassList("on", t == tab);
                Ui.Icon(b, tabs[i].icon, "tab-pic");
                Ui.Text(b, tabs[i].name, "tab-name");
                int news = News(t);
                if (news > 0) Ui.Text(b, news.ToString(), "tab-news");
            }
            Ui.Area(bar, "grow");
            Account(Side.Hero);
            Account(Side.Zombie);
            Ui.Icon(Ui.Box(bar, "gear").Click(ToggleOptions).Tip(() => ("Настройки", "Язык, экран, звук и выход из игры. Клавиша Esc.")), "ui/gear", "i44");
        }

        /// <summary>How many things the player can take on a page right now.</summary>
        int News(Tab t)
        {
            int n = 0;
            if (t == Tab.Hero) foreach (SkillDef s in db.hero.skills) n += CanGrow(Side.Hero, s.id, s.track);
            if (t == Tab.Horde)
            {
                for (int i = 0; i < HordeLoadout.TypeCount; i++) n += CanGrow(Side.Zombie, db.zombies[i].id, db.zombies[i].track);
                foreach (SkillDef s in Boss.abilities) n += CanGrow(Side.Zombie, s.id, s.track);
            }
            if (t == Tab.Bench || t == Tab.Lab)
                foreach (RecipeDef r in db.recipes) if (r.side == (t == Tab.Bench ? Side.Hero : Side.Zombie) && CraftingSystem.CanCraft(db, p, r) == CommandResult.Ok) n++;
            return n;
        }

        int CanGrow(Side s, string id, StarTrack track) => MetaRules.CanUnlockStar(db, p, s, id, track) == CommandResult.Ok ? 1 : 0;
        ZombieDef Boss => db.Zombie(ZombieType.Boss);

        void Account(Side s)
        {
            bool hero = s == Side.Hero;
            int full = db.balance.accountXpPerLevel, xp = hero ? p.heroXp : p.hordeXp;
            VisualElement box = Ui.Plate(bar, "account" + (hero ? " hero" : " horde")).Tip(() =>
                (hero ? "Герой" : "Орда", Lang.F($"Уровень аккаунта {MetaRules.Level(db, p, s)}. Новый уровень открывает звёзды и рецепты.\nОпыт {xp % full} / {full}\n{Texts.Money(s)} и опыт дают матчи за эту сторону.")));
            Ui.Text(box, MetaRules.Level(db, p, s).ToString(), "level-num account-num");
            VisualElement body = Ui.Area(box, "account-body");
            VisualElement money = Ui.Area(body, "row");
            Ui.Icon(money, Coin(s), "i24");
            Ui.Text(money, p.Currency(s).ToString(), "account-money");
            new UiBar(body, hero ? new Color(1, 0.79f, 0.19f) : new Color(0.94f, 0.36f, 0.7f), "thin").Set((float)(xp % full) / full);
        }

        static string Coin(Side s) => s == Side.Hero ? "ui/scrap" : "ui/brains";

        // ---- Messages

        void Say(string text, bool good = false)
        {
            noteText.Set(text);
            note.EnableInClassList("good-note", good);
            note.Play("in", 10);
            int id = ++noteId;
            note.schedule.Execute(() => { if (id == noteId) note.RemoveFromClassList("in"); }).StartingIn(2200);
        }

        void No(string text)
        {
            Ui.Sound?.Invoke("ui/no");
            Say(text);
        }

        // ---- Loadouts

        bool TryHero(Action<HeroLoadout> change)
        {
            HeroLoadout next = p.hero.Clone();
            change(next);
            if (!MetaRules.Fits(db, next)) return NoPower(next.Power(db));
            p.hero = next;
            Changed();
            return true;
        }

        bool TryHorde(Action<HordeLoadout> change)
        {
            HordeLoadout next = p.horde.Clone();
            change(next);
            if (!MetaRules.Fits(db, next)) return NoPower(next.Power(db));
            p.horde = next;
            Changed();
            return true;
        }

        bool NoPower(int needed)
        {
            VisualElement meter = page.Q(className: "power");
            meter?.AddToClassList("over");
            meter?.schedule.Execute(() => meter.RemoveFromClassList("over")).StartingIn(700);
            No(Lang.F($"Набор стоит {needed} силы из {db.balance.powerBudget}. Сними что-нибудь другое."));
            return false;
        }

        // ---- Shared widgets

        /// <summary>The power of a loadout: one pip is four points.</summary>
        void PowerMeter(VisualElement parent, int power)
        {
            int budget = db.balance.powerBudget;
            VisualElement box = Ui.Plate(parent, "power").Tip(() => ("Очки силы", Lang.F($"Оружие, одежда, карты, мутации и звёзды стоят силу. У обеих сторон не больше {budget}.\nПротивник собирает набор на столько же очков, сколько у тебя.")));
            VisualElement line = Ui.Area(box, "row between");
            Ui.Text(line, "Сила набора", "small dim");
            Ui.Text(line, $"{power} / {budget}", "power-num");
            VisualElement pips = Ui.Area(box, "row");
            for (int i = 0; i < PowerPips; i++) Ui.Area(pips, "power-pip").EnableInClassList("full", (i + 0.5f) * budget / PowerPips < power);
        }

        void Head(VisualElement parent, string title, string text)
        {
            Ui.Text(parent, title, "pane-title");
            Ui.Area(parent, "stripes pane-stripes");
            if (text != null) Ui.Text(parent, text, "pane-text");
        }

        /// <summary>
        /// Three steps of a skill or a zombie type in one row. The first step shows its numbers, the others show what they add.
        /// One click buys a step or puts it into the loadout.
        /// </summary>
        void StarPath(VisualElement parent, Side s, string id, StarTrack track, int equipped, Func<int, List<StatNumber>> numbers, bool words, Func<int, bool> equip, Func<int, string> rule)
        {
            int cap = p.StarCap(id);
            VisualElement line = Ui.Area(parent, "path");
            // The new rule of a star matters more than its numbers, so it is always in sight.
            for (int i = 2; i <= StarTrack.MaxStars; i++)
            {
                VisualElement row = Ui.Area(parent, "star-rule");
                Ui.Text(row, i + "★", "star-rule-num");
                Ui.Text(row, rule(i), "small pre-wrap grow " + (i <= equipped ? "" : "dim"));
            }
            for (int i = 1; i <= StarTrack.MaxStars; i++)
            {
                int star = i;
                bool owned = star <= cap, next = star == cap + 1;
                CommandResult can = next ? MetaRules.CanUnlockStar(db, p, s, id, track) : CommandResult.Invalid;
                if (i > 1) Ui.Area(line, "path-link").EnableInClassList("lit", star <= equipped);
                VisualElement node = Ui.Box(line, "node").Click(() => Step(s, id, track, star, equip)).Tip(() => ("Всего на этой звезде", StatSigns.Words(numbers(star))));
                node.EnableInClassList("lit", star <= equipped);
                node.EnableInClassList("now", star == equipped);
                node.EnableInClassList("own", owned && star > equipped);
                node.EnableInClassList("next", can == CommandResult.Ok);
                node.EnableInClassList("lock", !owned && can != CommandResult.Ok);
                Ui.Area(node, "node-line");
                Ui.Stars(node, owned ? star : 0, star);
                VisualElement gains = Ui.Area(node, words ? "node-gains" : "node-gains big-gains");
                if (star == 1) foreach (StatNumber n in numbers(1)) StatSigns.Row(gains, n, words);
                else foreach ((StatNumber delta, StatNumber _) in StatSigns.Changes(numbers(star - 1), numbers(star))) StatSigns.Gain(gains, delta, words);
                VisualElement foot = Ui.Area(node, "node-foot");
                int power = track.PowerFor(star) - track.PowerFor(equipped);
                if (star == equipped) Ui.Text(foot, "в наборе", "node-state");
                else if (owned) Ui.Text(foot, Lang.F($"{(power > 0 ? "+" : "−")}{Mathf.Abs(power)} силы"), "node-state");
                else if (MetaRules.Level(db, p, s) < track.unlockLevel[star - 1])
                {
                    Ui.Icon(foot, "ui/lock", "i16");
                    Ui.Text(foot, Lang.F($"ур. {track.unlockLevel[star - 1]}"), "node-state");
                }
                else
                {
                    Ui.Icon(foot, Coin(s), "i20");
                    Ui.Text(foot, track.unlockCost[star - 1].ToString(), "node-state " + (p.Currency(s) < track.unlockCost[star - 1] ? "bad" : ""));
                }
            }
        }

        void Step(Side s, string id, StarTrack track, int star, Func<int, bool> equip)
        {
            int cap = p.StarCap(id);
            if (star <= cap)
            {
                equip(star);
                return;
            }
            if (star > cap + 1) { No(Lang.F($"Сначала открой {cap + 1}-ю звезду.")); return; }
            switch (MetaRules.UnlockStar(db, p, s, id, track))
            {
                case CommandResult.NotAllowed: No(Lang.F($"Нужен {track.unlockLevel[cap]}-й уровень. Опыт дают матчи за эту сторону.")); return;
                case CommandResult.NotEnough: No(Lang.F($"Нужно {track.unlockCost[cap]} ({Texts.Currency(s)}), есть {p.Currency(s)}.")); return;
            }
            Ui.Sound?.Invoke("ui/good");
            // A new star goes to work at once when the power allows it.
            if (equip(star)) Say("Звезда открыта и уже в наборе", true);
            else
            {
                Changed();
                Say("Звезда открыта. Освободи силу, чтобы взять её в набор", true);
            }
            stage.Grown();
        }

        /// <summary>A bar with a mark where the compared thing ends and the difference in numbers.</summary>
        static void Stat(VisualElement parent, string name, StatNumber n, float max, float compared = -1)
        {
            float value = n.value;
            VisualElement line = Ui.Box(parent, "statline").Tip(() => (name, n.Amount));
            Ui.Icon(line, n.icon, "statline-pic");
            VisualElement track = Ui.Area(line, "statline-bar");
            float share = Mathf.Clamp01(value / max), old = Mathf.Clamp01(compared / max);
            VisualElement fill = Ui.Area(track, "statline-fill");
            fill.style.width = Length.Percent(share * 100);
            StatNumber change = n.With(compared >= 0 ? value - compared : 0);
            bool changed = Mathf.Abs(change.value) > 0.005f;
            if (changed)
            {
                VisualElement delta = Ui.Area(track, "statline-delta " + (change.Good ? "more" : "less"));
                delta.style.left = Length.Percent(Mathf.Min(share, old) * 100);
                delta.style.width = Length.Percent(Mathf.Abs(share - old) * 100);
            }
            Ui.Text(line, n.Amount, "statline-num");
            Ui.Text(line, changed ? change.Signed : "", "statline-gain " + (change.Good ? "good" : "bad"));
        }

        void WeaponStats(VisualElement parent, WeaponDef w, WeaponDef compared)
        {
            float damage = 0, rate = 0, range = 0, noise = 0;
            foreach (WeaponDef o in db.weapons)
            {
                if (o.ranged != w.ranged) continue;
                damage = Mathf.Max(damage, o.damage);
                rate = Mathf.Max(rate, 1 / o.cooldown);
                range = Mathf.Max(range, o.range);
                noise = Mathf.Max(noise, o.noise);
            }
            Stat(parent, "Урон", new StatNumber("damage", w.damage, "", "урона"), damage, compared != null ? compared.damage : -1);
            Stat(parent, "Скорость атаки", new StatNumber("rate", 1 / w.cooldown, "/с", "атак"), rate, compared != null ? 1 / compared.cooldown : -1);
            Stat(parent, "Дальность", new StatNumber("range", w.range, " м", "дальность"), range, compared != null ? compared.range : -1);
            Stat(parent, "Шум: так далеко удар слышит орда", new StatNumber("noise", w.noise, " м", "шум", true), noise, compared != null ? compared.noise : -1);
        }

        void Effects(VisualElement parent, GearDef g)
        {
            VisualElement line = Ui.Area(parent, "row wrap effects");
            HeroDef h = db.hero;
            StatSigns.Chip(line, new StatNumber("hp", h.maxHp * (g.hpMult - 1), "", "здоровья"));
            StatSigns.Chip(line, new StatNumber("speed", h.speed * (g.speedMult - 1), " м/с", "скорость"));
            StatSigns.Chip(line, new StatNumber("range", h.dashDistance * (g.dashDistanceMult - 1), " м", "рывок"));
            StatSigns.Chip(line, new StatNumber("cooldown", h.dashCooldown * (g.dashCooldownMult - 1), " с", "пауза рывка", true));
            StatSigns.Chip(line, new StatNumber("loot", (g.lootMult - 1) * 100, "%", "добычи"));
            StatSigns.Chip(line, new StatNumber("loot", g.startParts, "", "запчастей на старте"));
            StatSigns.Chip(line, new StatNumber("shield", -g.frontArmor * 100, "%", "урона спереди", true));
        }

        void Effects(VisualElement parent, MutationDef m)
        {
            VisualElement line = Ui.Area(parent, "row wrap effects");
            ZombieDef z = db.Zombie(m.target);
            StatSigns.Chip(line, new StatNumber("hp", z.maxHp * (m.hpMult - 1), "", "здоровья"));
            StatSigns.Chip(line, new StatNumber("damage", z.damage * (m.damageMult - 1), "", "урона"));
            StatSigns.Chip(line, new StatNumber("speed", z.speed * (m.speedMult - 1), " м/с", "скорость"));
        }
    }
}
