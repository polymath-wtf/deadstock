using System;
using TD.Entities;
using TD.Features;
using TD.Shared;
using UnityEngine.UIElements;

namespace TD.Presentation
{
    /// <summary>Equipment and skills of the hero.</summary>
    public sealed partial class MainMenu
    {
        /// <summary>The last touched weapon or clothes, shown in the card under the shelves.</summary>
        WeaponDef weaponShown;
        GearDef gearShown;

        void HeroPage()
        {
            stage.Look(MenuPlace.Hero, -1, -0.06f);
            if (weaponShown == null && gearShown == null) weaponShown = db.Weapon(p.hero.melee);

            VisualElement left = Ui.Plate(page, "pane pane-left");
            Head(left, "Снаряжение", Array.TrueForAll(db.weapons, p.Owns) && Array.TrueForAll(db.gear, p.Owns) ? null : "Новое собирают на верстаке.");
            WeaponShelf(left, "Ближний бой", false);
            WeaponShelf(left, "Дальний бой", true);
            Ui.Text(left, "Одежда", "shelf-name");
            VisualElement line = Ui.Area(left, "row wrap");
            Tile(line, "ui/cross", string.IsNullOrEmpty(p.hero.gear), true, 0, () =>
            {
                gearShown = null;
                weaponShown = db.Weapon(p.hero.melee);
                TryHero(l => l.gear = "");
            }).Tip(() => ("Рабочая форма", "Без бонусов и без цены."));
            foreach (GearDef g in db.gear)
            {
                if (!p.Owns(g)) continue;
                GearDef gear = g;
                Tile(line, "gear/" + g.id, p.hero.gear == g.id, true, g.powerCost, () =>
                {
                    gearShown = gear;
                    weaponShown = null;
                    if (!TryHero(l => l.gear = gear.id)) Rebuild();
                }).Tip(() => (gear.displayName, gear.description));
            }

            VisualElement card = Ui.Area(left, "itemcard");
            if (weaponShown != null)
            {
                CardHead(card, "weapon/" + weaponShown.id, weaponShown.displayName, weaponShown.description);
                WeaponDef worn = db.Weapon(weaponShown.ranged ? p.hero.ranged : p.hero.melee);
                WeaponStats(card, weaponShown, worn != weaponShown ? worn : null);
            }
            else
            {
                CardHead(card, "gear/" + gearShown.id, gearShown.displayName, gearShown.description);
                Effects(card, gearShown);
            }

            VisualElement right = Ui.Plate(page, "pane pane-right");
            Head(right, "Навыки", "Это предел навыка. В матче он растёт с одной звезды.");
            for (int i = 0; i < db.hero.skills.Length; i++)
            {
                int k = i;
                SkillPath(right, Side.Hero, db.hero.skills[i], p.hero.skillCaps[i], star => TryHero(l => l.skillCaps[k] = star));
            }

            PowerMeter(Ui.Area(page, "low"), p.hero.Power(db));
        }

        void WeaponShelf(VisualElement parent, string name, bool ranged)
        {
            Ui.Text(parent, name, "shelf-name");
            VisualElement line = Ui.Area(parent, "row wrap");
            foreach (WeaponDef w in db.weapons)
            {
                if (w.ranged != ranged || !p.Owns(w)) continue;
                WeaponDef weapon = w;
                Tile(line, "weapon/" + w.id, (ranged ? p.hero.ranged : p.hero.melee) == w.id, true, w.powerCost, () =>
                {
                    weaponShown = weapon;
                    gearShown = null;
                    if (!TryHero(l => { if (ranged) l.ranged = weapon.id; else l.melee = weapon.id; })) Rebuild();
                }).Tip(() => (weapon.displayName, weapon.description));
            }
        }

        static string Locked(bool owned) => owned ? "" : "\n" + "Нажми, чтобы открыть чертёж.".T();

        /// <summary>A thing that can be put on. A locked one leads to its recipe.</summary>
        VisualElement Tile(VisualElement parent, string icon, bool on, bool owned, int power, Action click)
        {
            VisualElement b = Ui.Box(parent, "tile").Click(click);
            b.EnableInClassList("on", on);
            b.EnableInClassList("lock", !owned);
            Ui.Icon(b, icon, "tile-pic");
            Ui.Area(b, "tile-line");
            if (!owned) Ui.Icon(b, "ui/lock", "tile-lock");
            else if (power > 0) Ui.Text(b, power.ToString(), "tile-power");
            return b;
        }

        static void CardHead(VisualElement parent, string icon, string name, string text)
        {
            VisualElement line = Ui.Area(parent, "row start");
            Ui.Icon(line, icon, "i72");
            VisualElement about = Ui.Area(line, "grow itemcard-text");
            Ui.Text(about, name, "f itemcard-name");
            Ui.Text(about, text, "small dim pre-wrap");
        }

        /// <summary>A skill with its description and three steps.</summary>
        void SkillPath(VisualElement parent, Side s, SkillDef d, int equipped, Func<int, bool> equip)
        {
            VisualElement box = Ui.Area(parent, "skillpath");
            VisualElement line = Ui.Area(box, "row start");
            Ui.Icon(line, "skill/" + d.id, "i44");
            VisualElement about = Ui.Area(line, "grow itemcard-text");
            Ui.Text(about, d.displayName, "f itemcard-name");
            Ui.Text(about, d.description, "small dim pre-wrap");
            StarPath(box, s, d.id, d.track, equipped, star => StatSigns.Of(d.kind, d.At(star)), true, equip, d.StarText);
        }
    }
}
