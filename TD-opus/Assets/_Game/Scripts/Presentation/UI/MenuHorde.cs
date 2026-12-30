using TD.Entities;
using TD.Features;
using TD.Shared;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace TD.Presentation
{
    public sealed partial class MainMenu
    {
        const int BossIndex = HordeLoadout.TypeCount;
        const string DeckHelp = "Клик — выбор · Тащи для обмена";
        readonly VisualElement[] slots = new VisualElement[HordeLoadout.DeckSize];
        int typeShown, moving = -1, pointer;
        Vector2 pressedAt;
        bool swapping;
        Label deckHint;

        void HordePage()
        {
            stage.Look(MenuPlace.Horde, typeShown, -0.15f);
            var list = Ui.Area(page, "types");
            var head = Ui.Area(list, "types-head");
            Ui.Text(head, "СОСТАВ ОРДЫ", "f accent");
            deckHint = Ui.Text(head, DeckHelp, "small");
            for (int i = 0; i < slots.Length; i++) DeckPlace(list, i);
            var boss = Ui.Box(list, "type director").Click(() => SelectType(BossIndex));
            boss.EnableInClassList("on", typeShown == BossIndex);
            Ui.Icon(Ui.Area(boss, "face type-face"), "zombie/" + Boss.id);
            var caption = Ui.Area(boss, "grow");
            Ui.Text(caption, Boss.displayName, "f type-name");
            Ui.Text(caption, "Финальная волна", "small");

            var panel = Ui.Plate(page, "pane pane-right dossier");
            var right = new ScrollView(ScrollViewMode.Vertical).With(panel, "dossier-scroll");
            right.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            if (typeShown == BossIndex) BossPane(right);
            else TypePane(right, typeShown);
            PowerMeter(Ui.Area(page, "low low-horde"), p.horde.Power(db));
        }

        void SelectType(int type)
        {
            typeShown = type;
            Rebuild();
        }

        void DeckPlace(VisualElement parent, int place)
        {
            int type = (int)p.horde.deck[place];
            ZombieDef d = db.zombies[type];
            var b = slots[place] = Ui.Box(parent, "type");
            b.EnableInClassList("on", type == typeShown);
            Ui.Icon(Ui.Area(b, "face type-face"), "zombie/" + d.id);
            var body = Ui.Area(b, "grow");
            Ui.Text(body, d.displayName, "f type-name");
            Ui.Text(body, Lang.F($"База: ×{d.packSize} · Сила: {d.cardPower}"), "small");
            var line = Ui.Area(body, "row");
            Ui.Stars(line, p.horde.typeCaps[type], StarTrack.MaxStars);
            if (p.horde.mutations[type] != "") Ui.Icon(line, "mutation/" + p.horde.mutations[type], "i24 type-mut");
            Ui.Text(b, (place + 1).ToString(), "key type-key");

            // Resolve a click or swap once, on release. No separate Clickable on deck slots.
            b.focusable = true;
            b.RegisterCallback<PointerDownEvent>(e =>
            {
                if (e.button != 0 || moving >= 0) return;
                moving = place;
                pressedAt = e.position;
                pointer = e.pointerId;
                b.Focus();
                b.CapturePointer(pointer);
            });
            b.RegisterCallback<PointerMoveEvent>(e =>
            {
                if (moving == place && e.pointerId == pointer) PreviewSlot(e.position);
            });
            b.RegisterCallback<PointerUpEvent>(e =>
            {
                if (moving != place || e.pointerId != pointer || e.button != 0) return;
                int to = PreviewSlot(e.position);
                bool drag = swapping;
                CancelDeckDrag();
                if (!drag && to == place)
                {
                    Ui.Sound?.Invoke("ui/click");
                    SelectType(type);
                }
                else if (drag && to >= 0 && to != place)
                {
                    Ui.Sound?.Invoke("ui/card");
                    TryHorde(l => (l.deck[place], l.deck[to]) = (l.deck[to], l.deck[place]));
                }
            });
            b.RegisterCallback<PointerCaptureOutEvent>(e => { if (moving == place && e.pointerId == pointer) CancelDeckDrag(); });
            b.RegisterCallback<PointerCancelEvent>(e => { if (moving == place && e.pointerId == pointer) CancelDeckDrag(); });
        }

        int PreviewSlot(Vector2 position)
        {
            int target = System.Array.FindIndex(slots, s => s.worldBound.Contains(position));
            if (!swapping && (position - pressedAt).sqrMagnitude < 64) return target;
            swapping = true;
            slots[moving].AddToClassList("held");
            bool valid = target >= 0 && target != moving;
            for (int n = 0; n < slots.Length; n++)
                slots[n].EnableInClassList("target", valid && n == target);
            deckHint.Set(valid ? Lang.F($"Обмен: {moving + 1} и {target + 1}   ·   Esc отмена") : "Тащи на слот 1–4 · Esc отмена");
            return target;
        }

        void CancelDeckDrag()
        {
            if (moving < 0) return;
            var source = slots[moving];
            moving = -1;
            swapping = false;
            if (source.HasPointerCapture(pointer)) source.ReleasePointer(pointer);
            source.RemoveFromClassList("held");
            foreach (var slot in slots) slot.RemoveFromClassList("target");
            deckHint.Set(DeckHelp);
        }

        public void Frame()
        {
            bool escape = Pc.Ready && Pc.Down(Key.Escape);
            // One press does one thing: it drops a held card, and only without it opens the settings.
            if (moving >= 0)
            {
                if (escape || !Application.isFocused || Pc.Ready && Pc.Right.wasPressedThisFrame) CancelDeckDrag();
            }
            else if (escape) ToggleOptions();
        }

        void TypePane(VisualElement right, int i)
        {
            ZombieDef d = db.zombies[i];
            int star = p.horde.typeCaps[i];
            MutationDef worn = db.Mutation(p.horde.mutations[i]);
            ProfileHead(right, d, star, worn);
            Ui.Text(right, "Предел звёзд · старт с 1★", "shelf-name");
            StarPath(right, Side.Zombie, d.id, d.track, star, n => StatSigns.Of(d, n), false, n => TryHorde(l => l.typeCaps[i] = n), d.StarText);

            Ui.Text(right, Lang.F($"Мутация · {(worn != null ? worn.displayName : "нет")}"), "shelf-name");
            var line = Ui.Area(right, "row wrap");
            Tile(line, "ui/cross", p.horde.mutations[i] == "", true, 0, () => TryHorde(l => l.mutations[i] = ""))
                .Tip(() => ("Без мутации", "Базовый зомби, сила не нужна."));
            foreach (MutationDef mutation in db.mutations)
            {
                if (mutation.target != d.type) continue;
                Tile(line, "mutation/" + mutation.id, p.horde.mutations[i] == mutation.id, p.Owns(mutation), mutation.powerCost, () =>
                {
                    if (p.Owns(mutation)) TryHorde(l => l.mutations[i] = mutation.id);
                    else ToRecipe(Side.Zombie, mutation.id);
                }).Tip(() => (mutation.displayName, mutation.description.T() + Locked(p.Owns(mutation))));
            }
            Ui.Text(right, "Навыки · автоматически", "shelf-name");
            for (int k = 0; k < d.abilities.Length; k++)
                Ability(right, d.abilities[k], star, k == 0 ? "Со старта" : "За карту");
        }

        void BossPane(VisualElement right)
        {
            ProfileHead(right, Boss, 1, null);
            Ui.Text(right, "Навыки · автоматически", "shelf-name");
            for (int i = 0; i < Boss.abilities.Length; i++)
            {
                int k = i;
                SkillDef d = Boss.abilities[i];
                int cap = p.horde.bossCaps[i];
                var box = Ui.Area(right, "skillpath");
                Ability(box, d, cap, Lang.F($"{"QER"[k]} в теле"));
                StarPath(box, Side.Zombie, d.id, d.track, cap, n => StatSigns.Of(d.kind, d.At(n)), true,
                    n => TryHorde(l => l.bossCaps[k] = n), d.StarText);
            }
        }

        static void ProfileHead(VisualElement parent, ZombieDef d, int star, MutationDef worn)
        {
            var head = Ui.Box(parent, "row profile-head").Tip(() => (d.displayName, d.description));
            Ui.Icon(Ui.Area(head, "face portrait"), "zombie/" + d.id);
            var text = Ui.Area(head, "grow");
            Ui.Text(text, d.displayName, "pane-title");
            Ui.Text(text, Texts.Role(d.type), "f");
            Ui.Text(parent, Lang.F($"Ответ: {Texts.Counter(d.type)}"), "counter");
            var row = Ui.Area(parent, "row");
            var at = d.At(star);
            Metric(row, "HP", d.maxHp * at.hp, worn != null ? worn.hpMult : 1);
            Metric(row, "Урон", d.damage * at.damage, worn != null ? worn.damageMult : 1);
            Metric(row, "Скорость, м/с", d.speed * at.speed, worn != null ? worn.speedMult : 1);
        }

        static void Metric(VisualElement row, string label, float value, float mult)
        {
            var box = Ui.Box(row, "metric").Tip(() => (label, Lang.F($"На выбранном пределе без мутации: {value:0.##}")));
            Ui.Text(box, label, "small");
            Ui.Text(box, Lang.F($"{value * mult:0.##}"), "metric-value " + (mult > 1 ? "good" : mult < 1 ? "bad" : ""));
        }

        static void Ability(VisualElement parent, SkillDef d, int star, string label)
        {
            var line = Ui.Box(parent, "row ability").Tip(() => (d.displayName, d.description));
            Ui.Icon(line, "skill/" + d.id, "i44");
            var text = Ui.Area(line, "grow itemcard-text");
            var title = Ui.Area(text, "row between");
            Ui.Text(title, d.displayName, "f");
            Ui.Text(title, label, "small accent");
            Ui.Text(text, Texts.SkillEffect(d, d.At(star)), "small");
        }
    }
}
