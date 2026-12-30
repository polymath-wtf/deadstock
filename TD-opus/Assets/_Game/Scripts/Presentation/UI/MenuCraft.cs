using System;
using System.Collections.Generic;
using TD.Entities;
using TD.Features;
using TD.Shared;
using UnityEngine;
using UnityEngine.UIElements;

namespace TD.Presentation
{
    /// <summary>The Workbench and the Mutation Lab. One page for both, they differ in recipes and in the place behind the panels.</summary>
    public sealed partial class MainMenu
    {
        readonly RecipeDef[] chosen = new RecipeDef[2];

        void ToRecipe(Side s, string result)
        {
            chosen[(int)s] = Array.Find(db.recipes, r => r.ResultId == result);
            Open(s == Side.Hero ? Tab.Bench : Tab.Lab);
        }

        /// <summary>Something that can be made now, or the first thing that is not made yet.</summary>
        RecipeDef FirstRecipe(Side s) =>
            Array.Find(db.recipes, r => r.side == s && CraftingSystem.CanCraft(db, p, r) == CommandResult.Ok) ??
            Array.Find(db.recipes, r => r.side == s && !CraftingSystem.Done(p, r)) ??
            Array.Find(db.recipes, r => r.side == s);

        void CraftPage(Side s)
        {
            bool hero = s == Side.Hero;
            RecipeDef r = chosen[(int)s] != null ? chosen[(int)s] : chosen[(int)s] = FirstRecipe(s);
            stage.Look(hero ? MenuPlace.Bench : MenuPlace.Lab, -1, 0.01f);
            stage.Preview(r);

            VisualElement left = Ui.Plate(page, "pane pane-left");
            int done = 0, all = 0;
            foreach (RecipeDef o in db.recipes)
            {
                if (o.side != s) continue;
                all++;
                if (CraftingSystem.Done(p, o)) done++;
            }
            Head(left, hero ? "Верстак" : "Лаборатория", hero ? Lang.F($"Собрано чертежей: {done} из {all}") : Lang.F($"Выведено мутаций: {done} из {all}"));
            if (hero)
            {
                Recipes(left, "Ближний бой", s, o => o.weapon != null && !o.weapon.ranged);
                Recipes(left, "Дальний бой", s, o => o.weapon != null && o.weapon.ranged);
                Recipes(left, "Одежда", s, o => o.gear != null);
            }
            else
                for (int i = 0; i < HordeLoadout.TypeCount; i++)
                {
                    ZombieDef d = db.zombies[i];
                    Recipes(left, d.displayName, s, o => o.mutation != null && o.mutation.target == d.type);
                }

            Blueprint(Ui.Area(page, "blueprint"), r);
            Storage(Ui.Area(page, "low"), hero ? ItemKind.Rare : ItemKind.Trophy);
        }

        void Recipes(VisualElement parent, string name, Side s, Predicate<RecipeDef> match)
        {
            Ui.Text(parent, name, "shelf-name");
            VisualElement line = Ui.Area(parent, "row wrap");
            foreach (RecipeDef o in db.recipes)
            {
                if (o.side != s || !match(o)) continue;
                RecipeDef r = o;
                CommandResult can = CraftingSystem.CanCraft(db, p, r);
                VisualElement b = Ui.Box(line, "recipe").Click(() =>
                {
                    chosen[(int)s] = r;
                    Rebuild();
                }).Tip(() => (r.ResultName, r.ResultText));
                b.EnableInClassList("on", chosen[(int)s] == r);
                b.EnableInClassList("done", can == CommandResult.Invalid);
                b.EnableInClassList("can", can == CommandResult.Ok);
                b.EnableInClassList("lock", can == CommandResult.NotAllowed);
                Ui.Icon(b, Picture(r), "recipe-pic");
                Ui.Area(b, "recipe-line");
                if (can == CommandResult.Invalid) Ui.Icon(b, "ui/check", "recipe-mark");
                else if (can == CommandResult.NotAllowed) Ui.Text(b, Lang.F($"ур. {r.accountLevel}"), "recipe-state");
                else if (can == CommandResult.Ok) Ui.Text(b, s == Side.Hero ? "собрать" : "вывести", "recipe-state");
                else
                {
                    VisualElement progress = Ui.Area(Ui.Area(b, "recipe-bar"), "recipe-fill");
                    progress.style.width = Length.Percent(Progress(r) * 100);
                }
            }
        }

        /// <summary>Share of everything the recipe needs that is already in the storage.</summary>
        float Progress(RecipeDef r)
        {
            float have = Mathf.Min(1, (float)p.Currency(r.side) / Mathf.Max(1, r.currency));
            foreach (ItemCount i in r.items) have += Mathf.Min(1, (float)p.Count(i.item.id) / i.count);
            return have / (r.items.Length + 1);
        }

        static string Picture(RecipeDef r) => (r.weapon != null ? "weapon/" : r.gear != null ? "gear/" : "mutation/") + r.ResultId;
        static string Picture(ItemDef d) => (d.kind == ItemKind.Trophy ? "trophy/" : "item/") + d.id;

        static string Source(ItemDef d) => d.kind == ItemKind.Rare
            ? "За победу героя — одна редкая находка. За убийство Директора — 25% шанса на вторую при победе."
            : "За победу орды — один трофей. Если герой погиб, шанс на второй — 25%.";

        // ---- Blueprint

        void Blueprint(VisualElement sheet, RecipeDef r)
        {
            bool hero = r.side == Side.Hero;
            Ui.Area(sheet, "blueprint-grid");
            Ui.Area(sheet, "blueprint-line");
            VisualElement top = Ui.Area(sheet, "row between");
            Ui.Text(top, Kind(r), "blueprint-kind");
            Ui.Text(top, $"№ {Array.IndexOf(db.recipes, r) + 1:00}", "blueprint-kind");
            Ui.Text(sheet, r.ResultName, "blueprint-name");
            Ui.Text(sheet, r.ResultText, "blueprint-text");
            if (r.weapon != null)
            {
                WeaponDef worn = db.Weapon(r.weapon.ranged ? p.hero.ranged : p.hero.melee);
                WeaponStats(sheet, r.weapon, worn != r.weapon ? worn : null);
                if (worn != r.weapon) Ui.Text(sheet, Lang.F($"Сравнение с тем, что надето: {worn.displayName}"), "small blueprint-dim");
            }
            else if (r.gear != null) Effects(sheet, r.gear);
            else Effects(sheet, r.mutation);
            Ui.Text(sheet, Lang.F($"В наборе стоит {r.ResultPower} силы"), "small blueprint-dim");
            Ui.Icon(Ui.Area(sheet, "grow blueprint-room"), Picture(r), "blueprint-pic");

            bool done = CraftingSystem.Done(p, r);
            if (!done)
            {
                Ui.Text(sheet, "Нужно", "shelf-name");
                VisualElement line = Ui.Area(sheet, "row wrap needs");
                Need(line, Coin(r.side), p.Currency(r.side), r.currency).Tip(() => (Texts.Money(r.side), hero ? "Дают матчи за героя." : "Дают матчи за орду."));
                foreach (ItemCount i in r.items)
                {
                    ItemDef item = i.item;
                    Need(line, Picture(item), p.Count(item.id), i.count).Tip(() => (item.displayName, Source(item)));
                }
            }
            Ui.Text(sheet, Missing(r), "small pre-wrap blueprint-missing");
            CommandResult can = CraftingSystem.CanCraft(db, p, r);
            bool worns = Worn(r);
            string text = !done ? hero ? "Собрать" : "Вывести" : worns ? "Уже в наборе" : hero ? "Надеть" : "Привить";
            VisualElement make = Ui.Box(sheet, "make").Click(() => { if (done) PutOn(r); else Make(r); });
            make.EnableInClassList("off", done ? worns : can != CommandResult.Ok);
            if (!done && can == CommandResult.Ok) Ui.Area(make, "go-shine");
            Ui.Icon(make, done ? "ui/check" : hero ? "ui/hammer" : "ui/flask", "i32");
            Ui.Text(make, text, "make-text");
        }

        string Kind(RecipeDef r) => r.weapon != null ? r.weapon.ranged ? "чертёж · дальний бой" : "чертёж · ближний бой"
            : r.gear != null ? "чертёж · одежда" : Lang.F($"образец · {db.Zombie(r.mutation.target).displayName}");

        static VisualElement Need(VisualElement parent, string icon, int have, int need)
        {
            VisualElement b = Ui.Box(parent, "need");
            b.EnableInClassList("full", have >= need);
            Ui.Icon(b, icon, "need-pic");
            Ui.Text(b, $"{Mathf.Min(have, 999)} / {need}", "need-num");
            if (have >= need) Ui.Icon(b, "ui/check", "need-mark");
            return b;
        }

        string Missing(RecipeDef r)
        {
            if (CraftingSystem.Done(p, r)) return "";
            if (MetaRules.Level(db, p, r.side) < r.accountLevel) return Lang.F($"Откроется на {r.accountLevel}-м уровне аккаунта");
            var list = new List<string>();
            if (p.Currency(r.side) < r.currency) list.Add(Lang.F($"{Texts.Currency(r.side)} ×{r.currency - p.Currency(r.side)}"));
            foreach (ItemCount i in r.items) if (p.Count(i.item.id) < i.count) list.Add(Lang.F($"{i.item.displayName} ×{i.count - p.Count(i.item.id)}"));
            return list.Count > 0 ? Lang.F($"Не хватает: {string.Join(", ", list)}") : "Всё есть, можно собирать";
        }

        void Make(RecipeDef r)
        {
            if (CraftingSystem.Craft(db, p, r) != CommandResult.Ok)
            {
                No(Missing(r));
                return;
            }
            Ui.Sound?.Invoke(r.side == Side.Hero ? "tower/upgrade" : "rare");
            Changed();
            stage.Made();
            Say(r.side == Side.Hero ? Lang.F($"Собрано: {r.ResultName}") : Lang.F($"Выведено: {r.ResultName}"), true);
        }

        bool Worn(RecipeDef r) => r.weapon != null ? (r.weapon.ranged ? p.hero.ranged : p.hero.melee) == r.weapon.id
            : r.gear != null ? p.hero.gear == r.gear.id : p.horde.mutations[(int)r.mutation.target] == r.mutation.id;

        void PutOn(RecipeDef r)
        {
            if (Worn(r)) return;
            bool ok = r.mutation != null
                ? TryHorde(l => l.mutations[(int)r.mutation.target] = r.mutation.id)
                : TryHero(l =>
                {
                    if (r.gear != null) l.gear = r.gear.id;
                    else if (r.weapon.ranged) l.ranged = r.weapon.id;
                    else l.melee = r.weapon.id;
                });
            if (ok) Say(Lang.F($"В наборе: {r.ResultName}"), true);
        }

        void Storage(VisualElement parent, ItemKind kind)
        {
            VisualElement box = Ui.Plate(parent, "storage");
            Ui.Text(box, kind == ItemKind.Rare ? "Склад деталей" : "Склад трофеев", "small dim center");
            VisualElement line = Ui.Area(box, "row wrap middle");
            RecipeDef r = chosen[kind == ItemKind.Rare ? 0 : 1];
            foreach (ItemDef o in db.Items(kind))
            {
                ItemDef d = o;
                int n = p.Count(d.id);
                VisualElement b = Ui.Box(line, "stock").Tip(() => (d.displayName, Source(d)));
                b.EnableInClassList("none", n == 0);
                b.EnableInClassList("asked", Array.Exists(r.items, i => i.item == d) && !CraftingSystem.Done(p, r));
                Ui.Icon(b, Picture(d), "stock-pic");
                if (n > 0) Ui.Text(b, n.ToString(), "tile-power");
            }
        }
    }
}
