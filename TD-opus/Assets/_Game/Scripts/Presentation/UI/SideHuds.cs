using System.Collections.Generic;
using TD.Entities;
using TD.Features;
using UnityEngine;
using UnityEngine.UIElements;

namespace TD.Presentation
{
    public interface ISideHud
    {
        void Refresh();
    }

    public sealed class HeroHud : ISideHud
    {
        static readonly string[] skillKeys = { "Q", "E", "R" };
        static readonly Color healthy = new Color(0.27f, 0.72f, 0.36f), dying = new Color(0.9f, 0.27f, 0.18f);

        readonly MatchSim m;
        readonly HeroInput input;
        readonly UiBar hp, dash;
        readonly Label parts, hint;
        readonly UiSlot melee, ranged;
        readonly List<UiSlot> skills = new List<UiSlot>(), towers = new List<UiSlot>();

        public HeroHud(VisualElement root, MatchSim match, HeroInput heroInput)
        {
            m = match;
            input = heroInput;
            HeroState h = m.hero;
            VisualElement body = Ui.Plate(root, "vitals");
            hp = new UiBar(body, healthy, "tall");
            dash = new UiBar(body, new Color(0.22f, 0.55f, 0.86f));
            dash.root.style.marginTop = 4;
            VisualElement money = Ui.Box(body, "row").Tip(() => ("Запчасти", "На них строятся башни. Лежат в тайниках: просто постой рядом."));
            Ui.Icon(money, "ui/parts", "i32");
            Ui.Text(money, "Запчасти", "f grow");
            parts = Ui.Text(money, "", "parts");

            VisualElement plate = Ui.Plate(Ui.Area(root, "bottom"), "hud");
            VisualElement line = Ui.Area(plate, "row");
            melee = new UiSlot(line, "ЛКМ").Set("weapon/" + h.melee.id, h.melee.displayName);
            melee.root.Tip(() => (h.melee.displayName, h.melee.description));
            ranged = new UiSlot(line, "ПКМ").Set("weapon/" + h.ranged.id, h.ranged.displayName);
            ranged.root.Tip(() => (h.ranged.displayName, h.ranged.description));
            Ui.Area(line, "hud-split");
            for (int i = 0; i < skillKeys.Length; i++)
            {
                int k = i;
                var slot = new UiSlot(line, skillKeys[i]);
                slot.root.Tip(() => (h.def.skills[k].displayName, Lang.F($"{h.def.skills[k].description}\nОткат {h.skill[k].cooldown * h.cooldownMult:0.#} с")));
                skills.Add(slot);
            }
            Ui.Area(line, "hud-split");
            for (int i = 0; i < h.def.towers.Length; i++)
            {
                int k = i;
                var slot = new UiSlot(line, (i + 1).ToString(), () => input.SelectTower(k));
                slot.root.Tip(() => (h.def.towers[k].displayName, h.def.towers[k].description));
                towers.Add(slot);
            }
            hint = Ui.Text(plate, "ЛКМ поставить · Shift серия · ПКМ отмена · На столбе башня защищена от когтей", "hud-hint");
        }

        public void Refresh()
        {
            HeroState h = m.hero;
            hp.Set(h.hp / h.maxHp, $"HP   {Mathf.CeilToInt(h.hp)} / {h.maxHp:0}");
            hp.Color(h.hp < h.maxHp * 0.3f ? dying : healthy);
            dash.Set(1 - h.DashWait / h.dashFull, h.DashWait > 0 ? Lang.F($"Рывок через {h.DashWait:0.0} с") : "Рывок готов");
            parts.Set(h.parts.ToString("0"));
            melee.Cooldown(h.meleeCd, h.melee.cooldown, false);
            ranged.Cooldown(h.rangedCd, h.ranged.cooldown, false);
            for (int i = 0; i < skills.Count; i++)
            {
                SkillDef d = h.def.skills[i];
                skills[i].Set("skill/" + d.id, d.displayName).Stars(h.skillStars[i]).Cooldown(h.SkillReady(i) ? 0 : h.skillCd[i], h.skill[i].cooldown * h.cooldownMult);
            }
            for (int i = 0; i < towers.Count; i++)
            {
                TowerDef d = h.def.towers[i];
                towers[i].Set($"tower/{d.kind}/1", d.displayName, d.cost.ToString(), input.BuildSlot == i, h.parts >= d.cost);
            }
            hint.Show(input.BuildSlot >= 0);
        }
    }

    public sealed class CommanderHud : ISideHud
    {
        const int MaxLine = 18;
        static readonly string[] cardKeys = { "1", "2", "3", "4" }, orderKeys = { "Q", "E" }, skillKeys = { "Q", "E", "R" };

        readonly MatchSim m;
        readonly CommanderInput input;
        readonly MatchView view;
        readonly VisualElement commander, body, plan, face;
        readonly List<UiSlot> cards = new List<UiSlot>(), orders = new List<UiSlot>(), skills = new List<UiSlot>();
        readonly List<UiSlot> planned = new List<UiSlot>();
        readonly List<VisualElement> planOrders = new List<VisualElement>();
        readonly Label packs, packsWord, bodyName;
        readonly VisualElement bodyStars, bodyPic;
        readonly UiBar bodyHp;
        readonly Label bodyHint;
        readonly Button reset;
        int shownStar = -1;

        public CommanderHud(VisualElement root, MatchSim match, CommanderInput commanderInput, MatchView matchView)
        {
            m = match;
            input = commanderInput;
            view = matchView;
            VisualElement bottom = Ui.Area(root, "bottom");

            plan = Ui.Area(bottom, "row plan");
            for (int i = 0; i < MaxLine; i++)
            {
                int index = i;
                var slot = new UiSlot(plan, null, () => input.CancelPlan(index));
                slot.root.AddToClassList("mini");
                slot.root.Tip(() => ("Орда ждёт у входа", "Орды одного входа выходят по очереди. Нажми, чтобы вернуть её в запас."));
                planned.Add(slot);
                planOrders.Add(Ui.Icon(slot.root, null, "plan-order"));
            }

            commander = Ui.Plate(bottom, "hud");
            VisualElement line = Ui.Area(commander, "row");
            VisualElement left = Ui.Box(line, "packs").Tip(() => ("Орды в запасе", "Каждая карта выставляет одну орду. Расстановка прошлой волны остаётся, её можно менять. Кончится перерыв, и запас сам разойдётся по входам. Начнёшь волну сам, запас подождёт: им можно ударить позже."));
            packs = Ui.Text(left, "", "packs-num");
            packsWord = Ui.Text(left, "", "small dim center");
            Ui.Area(line, "hud-split");
            for (int i = 0; i < HordeLoadout.DeckSize; i++)
            {
                int card = i;
                var slot = new UiSlot(line, cardKeys[i], () => input.SelectCard(card));
                slot.root.Tip(() => CardInfo(Card(card)));
                cards.Add(slot);
            }
            Ui.Area(line, "hud-split");
            for (int i = 0; i <= (int)PackOrder.Siege; i++)
            {
                int order = i;
                var slot = new UiSlot(line, orderKeys[i], () => input.SetOrder((PackOrder)order));
                slot.root.Tip(() => (Texts.Order((PackOrder)order), OrderText((PackOrder)order)));
                orders.Add(slot);
            }
            Ui.Area(line, "hud-split");
            reset = Ui.Button(line, "Сбросить расстановку", input.ResetLayout, "reset-layout")
                .Tip(() => ("Вернуть в запас", "Снять все орды с очередей у входов. Начавшие выход останутся в бою."));

            body = Ui.Plate(bottom, "hud lit");
            line = Ui.Area(body, "row");
            face = Ui.Area(line, "face hud-face");
            bodyPic = Ui.Icon(face, null);
            VisualElement text = Ui.Area(line, "hud-body");
            VisualElement name = Ui.Area(text, "row between");
            bodyName = Ui.Text(name, "", "f");
            bodyStars = Ui.Area(name, "stars");
            bodyHp = new UiBar(text, new Color(0.8f, 0.27f, 0.62f), "tall");
            bodyHp.root.style.marginTop = 5;
            Ui.Area(line, "hud-split");
            for (int i = 0; i < skillKeys.Length; i++)
            {
                int k = i;
                var slot = new UiSlot(line, skillKeys[i]);
                slot.root.Tip(() =>
                {
                    ZombieState z = m.possession.Body;
                    if (z == null || k >= z.def.abilities.Length) return ("", "");
                    SkillDef d = z.def.abilities[k];
                    string mode = d.Passive ? "Автоматически" : skillKeys[k];
                    return (Lang.F($"{d.displayName} · {mode}"), d.description.T() + "\n" + (z.learned[k] ? Texts.SkillEffect(d, z.ability[k]) : "Навык открывается картой в перерыве.".T()));
                });
                skills.Add(slot);
            }
            bodyHint = Ui.Text(body, "", "hud-hint");
        }

        (string, string) CardInfo(ZombieDef d)
        {
            var run = m.hordeProgress;
            int star = run.Stars(d.id);
            string info = Texts.Role(d.type).T() + "\n" + "Навыки · автоматически".T();
            for (int i = 0; i < d.abilities.Length; i++)
            {
                SkillDef skill = d.abilities[i];
                info += "\n" + skill.displayName.T() + ": " + (i == 0 || run.Learned(skill)
                    ? Texts.SkillEffect(skill, run.Skill(skill, star)) : "нужна карта".T());
            }
            return (Lang.F($"{d.displayName} · {star}★"), info + "\n" + Lang.F($"Ответ: {Texts.Counter(d.type)}"));
        }

        ZombieDef Card(int i) => m.db.Zombie(m.horde.Deck[i]);

        static string OrderText(PackOrder order) => order == PackOrder.Hunt
            ? "Искать инженера по звуку и следам и нападать на него. Навыки срабатывают автоматически."
            : "Ломать башни и генератор. Навыки срабатывают автоматически.";

        public void Refresh()
        {
            ZombieState z = m.possession.Body;
            commander.Show(z == null);
            body.Show(z != null);
            plan.Show(z == null);
            if (z != null) RefreshBody(z);
            else RefreshCommander();
        }

        void RefreshBody(ZombieState z)
        {
            bodyPic.Pic("zombie/" + z.def.id);
            bodyName.Set(z.def.displayName);
            bodyHint.Set(z.Type == ZombieType.Boss
                ? "WASD идти · ЛКМ удар · Предохранитель уносят другие зомби · Tab выйти"
                : "WASD идти · ЛКМ удар · Предохранитель подбирается автоматически · Tab выйти");
            if (shownStar != z.star)
            {
                shownStar = z.star;
                bodyStars.Clear();
                Ui.Stars(bodyStars, z.star, z.star);
            }
            bodyHp.Set(z.hp / z.maxHp, $"{Mathf.CeilToInt(z.hp)} / {z.maxHp:0}");
            for (int i = 0; i < skills.Count; i++)
            {
                skills[i].root.Show(i < z.def.abilities.Length);
                if (i >= z.def.abilities.Length) continue;
                SkillDef d = z.def.abilities[i];
                skills[i].Hotkey(d.Passive ? "Авто" : skillKeys[i]);
                skills[i].Set("skill/" + d.id, d.displayName).Locked(!z.learned[i]).Cooldown(z.learned[i] ? z.abilityCd[i] : 0, Mathf.Max(0.1f, z.ability[i].cooldown));
            }
        }

        void RefreshCommander()
        {
            HordeSystem horde = m.horde;
            packs.Set(horde.PacksLeft.ToString());
            bool counting = !m.waves.InBreak && horde.PacksLeft > 0;
            packsWord.EnableInClassList("alert", counting && horde.ReserveLeft < 6);
            packsWord.Set(counting ? Lang.F($"Выход\nчерез {Mathf.CeilToInt(horde.ReserveLeft)} с") : Lang.F($"{Texts.HordeWord(horde.PacksLeft)}\nв запасе"));
            for (int i = 0; i < planned.Count; i++)
            {
                planned[i].root.Show(i < horde.planned.Count);
                if (i >= horde.planned.Count) continue;
                PlannedPack p = horde.planned[i];
                ZombieDef d = Card(p.card);
                planned[i].Set("zombie/" + d.id, "", "×");
                planOrders[i].Pic("order/" + p.order);
            }
            for (int i = 0; i < cards.Count; i++)
            {
                ZombieDef d = Card(i);
                int left = Mathf.Max(0, Mathf.Min(horde.CardLimit - horde.cardUses[i], horde.PacksLeft));
                cards[i].Set("zombie/" + d.id, d.displayName, "×" + left, input.Card == i, left > 0).Stars(m.hordeProgress.Stars(d.id));
            }
            PackState pack = horde.Pack(view.SelectedPack);
            reset.SetEnabled(horde.planned.Count > 0 || input.Card >= 0 || pack != null);
            PackOrder current = input.Card < 0 && pack != null ? pack.order : input.Order;
            for (int i = 0; i < orders.Count; i++)
            {
                var order = (PackOrder)i;
                orders[i].Set("order/" + order, Texts.Order(order), "", (int)current == i, input.Card >= 0 || pack != null);
            }
        }
    }
}
