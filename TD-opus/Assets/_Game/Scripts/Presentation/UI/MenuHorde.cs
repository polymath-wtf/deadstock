using TD.Entities;
using TD.Features;
using TD.Shared;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace TD.Presentation
{
    /// <summary>Types of the horde with their stars and mutations. The cards in the middle only show, the list on the left only moves.</summary>
    public sealed partial class MainMenu
    {
        const int BossIndex = HordeLoadout.TypeCount;
        int typeShown;
        /// <summary>Place in the deck whose card is in hand, -1 for none.</summary>
        int moving = -1;

        void HordePage()
        {
            stage.Look(MenuPlace.Horde, typeShown, -0.15f);
            VisualElement list = Ui.Area(page, "types");
            list.EnableInClassList("moving", moving >= 0);
            VisualElement head = Ui.Area(list, "types-head");
            Ui.Text(head, "ПОРЯДОК КАРТ", "f accent");
            Ui.Text(head, moving >= 0 ? "Выбери место. Esc отмена" : "Нажми, чтобы переставить", "small " + (moving >= 0 ? "" : "dim"));
            for (int i = 0; i < HordeLoadout.DeckSize; i++) DeckPlace(list, i);

            VisualElement right = Ui.Plate(page, "pane pane-right pane-wide");
            if (typeShown == BossIndex) BossPane(right);
            else TypePane(right, typeShown);

            VisualElement low = Ui.Area(page, "low low-horde");
            TypeCards(low);
            PowerMeter(low, p.horde.Power(db));
        }

        ZombieDef TypeOf(int i) => i == BossIndex ? Boss : db.zombies[i];

        void DeckPlace(VisualElement parent, int place)
        {
            int i = (int)p.horde.deck[place];
            ZombieDef d = db.zombies[i];
            VisualElement b = Ui.Box(parent, "type").Click(() => Take(place));
            b.EnableInClassList("on", place == moving);
            b.EnableInClassList("target", moving >= 0 && place != moving);
            VisualElement face = Ui.Area(b, "face type-face");
            Ui.Icon(face, "zombie/" + d.id);
            VisualElement body = Ui.Area(b, "grow");
            Ui.Text(body, d.displayName, "f type-name");
            VisualElement line = Ui.Area(body, "row");
            Ui.Stars(line, p.horde.typeCaps[i], StarTrack.MaxStars);
            if (p.horde.mutations[i] != "") Ui.Icon(line, "mutation/" + p.horde.mutations[i], "i24 type-mut");
            Ui.Text(b, (place + 1).ToString(), "key type-key");
        }

        /// <summary>The first click takes a card, the second one puts it on a place. One swap, and the hand is empty again.</summary>
        void Take(int place)
        {
            int from = moving;
            moving = from < 0 ? place : -1;
            if (from < 0 || from == place)
            {
                Rebuild();
                return;
            }
            Ui.Sound?.Invoke("ui/card");
            TryHorde(l => (l.deck[from], l.deck[place]) = (l.deck[place], l.deck[from]));
        }

        /// <summary>Every frame: Escape and the right button empty the hand.</summary>
        public void Frame()
        {
            if (moving < 0 || !Pc.Ready || !Pc.Down(Key.Escape) && !Pc.Right.wasPressedThisFrame) return;
            moving = -1;
            Rebuild();
        }

        void TypePane(VisualElement right, int i)
        {
            ZombieDef d = db.zombies[i];
            Head(right, d.displayName, d.description);
            int star = p.horde.typeCaps[i];
            MutationDef worn = db.Mutation(p.horde.mutations[i]);
            float hp = 0, speed = 0, damage = 0;
            for (int k = 0; k < HordeLoadout.TypeCount; k++)
            {
                hp = Mathf.Max(hp, db.zombies[k].At(StarTrack.MaxStars).hp * db.zombies[k].maxHp * 1.2f);
                speed = Mathf.Max(speed, db.zombies[k].At(StarTrack.MaxStars).speed * db.zombies[k].speed * 1.2f);
                damage = Mathf.Max(damage, db.zombies[k].At(StarTrack.MaxStars).damage * db.zombies[k].damage * 1.2f);
            }
            var at = d.At(star);
            float hpMult = worn != null ? worn.hpMult : 1, speedMult = worn != null ? worn.speedMult : 1, damageMult = worn != null ? worn.damageMult : 1;
            Stat(right, "Здоровье", new StatNumber("hp", at.hp * d.maxHp * hpMult, "", "здоровья"), hp, at.hp * d.maxHp);
            Stat(right, "Урон", new StatNumber("damage", at.damage * d.damage * damageMult, "", "урона"), damage, at.damage * d.damage);
            Stat(right, "Скорость", new StatNumber("speed", at.speed * d.speed * speedMult, " м/с", "скорость"), speed, at.speed * d.speed);

            Ui.Text(right, "Предел звёзд", "shelf-name");
            StarPath(right, Side.Zombie, d.id, d.track, star, n => StatSigns.Of(d, n), false, n => TryHorde(l => l.typeCaps[i] = n), d.StarText);

            Ui.Text(right, "Мутация", "shelf-name");
            VisualElement line = Ui.Area(right, "row wrap");
            Tile(line, "ui/cross", p.horde.mutations[i] == "", true, 0, () => TryHorde(l => l.mutations[i] = "")).Tip(() => ("Без мутации", "Обычный зомби, силу не тратит."));
            foreach (MutationDef m in db.mutations)
            {
                if (m.target != d.type) continue;
                MutationDef mutation = m;
                Tile(line, "mutation/" + m.id, p.horde.mutations[i] == m.id, p.Owns(m), m.powerCost, () =>
                {
                    if (p.Owns(mutation)) TryHorde(l => l.mutations[i] = mutation.id);
                    else ToRecipe(Side.Zombie, mutation.id);
                }).Tip(() => (mutation.displayName, mutation.description + Locked(p.Owns(mutation))));
            }
            if (worn != null) Ui.Text(right, worn.displayName + ": " + worn.description, "small dim pre-wrap");

            Ui.Text(right, "Приёмы", "shelf-name");
            foreach (SkillDef s in d.abilities)
            {
                line = Ui.Area(right, "row ability");
                Ui.Icon(line, "skill/" + s.id, "i44");
                VisualElement about = Ui.Area(line, "grow itemcard-text");
                Ui.Text(about, s.displayName + (s.Passive ? " · сам" : ""), "f");
                Ui.Text(about, s.description, "small dim pre-wrap");
            }
        }

        void BossPane(VisualElement right)
        {
            Head(right, Boss.displayName, Boss.description);
            for (int i = 0; i < Boss.abilities.Length; i++)
            {
                int k = i;
                SkillPath(right, Side.Zombie, Boss.abilities[i], p.horde.bossCaps[i], star => TryHorde(l => l.bossCaps[k] = star));
            }
        }

        void TypeCards(VisualElement parent)
        {
            VisualElement box = Ui.Plate(parent, "deck");
            Ui.Text(box, moving >= 0 ? $"Куда поставить: {db.Zombie(p.horde.deck[moving]).displayName}" : "Кого показать", "small center " + (moving >= 0 ? "accent" : "dim"));
            VisualElement line = Ui.Area(box, "row middle");
            for (int i = 0; i < HordeLoadout.DeckSize; i++) TypeCard(line, (int)p.horde.deck[i], i);
            Ui.Area(line, "hud-split");
            TypeCard(line, BossIndex, -1);
        }

        void TypeCard(VisualElement parent, int type, int place)
        {
            ZombieDef d = TypeOf(type);
            bool boss = type == BossIndex;
            VisualElement b = Ui.Box(parent, "deckcard").Click(() =>
            {
                if (moving >= 0)
                {
                    if (boss) No("Директор приходит сам в последней волне. Его не переставить.");
                    else Take(place);
                    return;
                }
                typeShown = type;
                Rebuild();
            }).Tip(() => (d.displayName, boss ? "Приходит сам в последней волне и карту не занимает." : $"Орда из {d.packSize}. Карта стоит {d.cardPower} силы."));
            b.EnableInClassList("on", type == typeShown);
            b.EnableInClassList("target", moving >= 0 && !boss && place != moving);
            Ui.Icon(b, "zombie/" + d.id, "deckcard-pic");
            Ui.Area(b, "deckcard-line");
            if (!boss) Ui.Text(b, "×" + d.packSize, "tile-power");
        }
    }
}
