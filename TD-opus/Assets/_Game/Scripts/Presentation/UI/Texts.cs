using TD.Entities;
using TD.Features;
using TD.Shared;

namespace TD.Presentation
{
    /// <summary>Russian names of the rules. Names of content live in the data assets.</summary>
    public static class Texts
    {
        public static string Order(PackOrder order) => order == PackOrder.Hunt ? "Охота" : "Разрушение";

        public static string Role(ZombieType type) => type switch
        {
            ZombieType.Walking => "Передняя линия · прикрывает орду",
            ZombieType.Runner => "Фланг · перескакивает стеллажи",
            ZombieType.Tank => "Прорыв · сносит полки и башни",
            ZombieType.Special => "Саботаж · захватывает башни",
            _ => "Финал · вырывает предохранитель"
        };

        public static string Counter(ZombieType type) => type switch
        {
            ZombieType.Walking => "Обрушь стеллаж на щит.",
            ZombieType.Runner => "Уйди от прыжка и бей вблизи.",
            ZombieType.Tank => "Уйди вбок перед тараном у стены.",
            ZombieType.Special => "Перережь кабель ударом вблизи.",
            _ => "Выйди из круга удара. Убей его свиту."
        };

        public static string SkillEffect(SkillDef d, SkillStar s)
        {
            string effect = d.kind switch
            {
                SkillKind.ShieldWall => $"Защита {s.power:0%} на {s.duration:0.#} с",
                SkillKind.Grab => $"Замедление на {s.duration:0.#} с",
                SkillKind.ToxicDeath => $"Яд: {s.power:0.#} урона/с · {s.duration:0.#} с",
                SkillKind.Pounce => $"До {s.radius:0.#} м · урон {s.power:0.#}",
                SkillKind.Evade => "Уклонение от выстрела",
                SkillKind.Screech => $"Скорость орды +{s.power:0%}",
                SkillKind.Ram => $"Сносит полки · {s.radius:0.#} м · урон {s.power:0.#}",
                SkillKind.Throw => $"Урон обломком: {s.power:0.#}",
                SkillKind.StoneSkin => $"Защита на {s.duration:0.#} с",
                SkillKind.Hijack => $"Захват на {s.duration:0.#} с · {TowerSystem.HijackedDamage(100, s.power):0.#}% урона башни",
                SkillKind.Zap => $"Урон {s.power:0.#} · замедление на {s.duration:0.#} с",
                SkillKind.Emp => $"Гасит башни на {s.duration:0.#} с",
                SkillKind.Slam => $"Урон {s.power:0.#} в радиусе {s.radius:0.#} м",
                SkillKind.CartThrow => "Сбивает стеллаж на пути",
                SkillKind.Devour => $"Съедает союзника · +{s.power:0} HP",
                _ => d.description
            };
            return s.cooldown > 0 ? $"{effect} · откат {s.cooldown:0.#} с" : effect;
        }

        /// <summary>1 орда, 3 орды, 5 орд.</summary>
        public static string Hordes(int n) => n + " " + HordeWord(n);

        public static string HordeWord(int n)
        {
            int last = n % 10;
            bool teen = n % 100 >= 11 && n % 100 <= 14;
            return last == 1 && !teen ? "орда" : last >= 2 && last <= 4 && !teen ? "орды" : "орд";
        }

        public static string Phase(MatchPhase phase) =>
            phase == MatchPhase.Prep ? "Подготовка" : phase == MatchPhase.Break ? "Перерыв" : "Волна";

        public static string Entrance(EntranceKind kind)
        {
            switch (kind)
            {
                case EntranceKind.Door: return "Дверь";
                case EntranceKind.Window: return "Окно";
                case EntranceKind.StorageGate: return "Ворота склада";
                case EntranceKind.Breach: return "Пролом";
                case EntranceKind.Vent: return "Вентиляция";
                default: return "Дыра в крыше";
            }
        }

        public static string Reason(EndReason reason)
        {
            switch (reason)
            {
                case EndReason.HeroDied: return "Герой погиб";
                case EndReason.GeneratorDestroyed: return "Генератор разрушен";
                case EndReason.CoreStolen: return "Орда унесла предохранитель";
                default: return "Директор убит, магазин выстоял";
            }
        }

        public static string Interact(MatchSim m)
        {
            HeroState h = m.hero;
            switch (h.interactKind)
            {
                case InteractKind.Core: return "Поднять предохранитель";
                case InteractKind.InsertCore: return "Вернуть предохранитель";
                case InteractKind.Loot: return m.map.stashes[h.interactId].def.displayName;
                case InteractKind.Clutch: return "Сжечь всходы";
                case InteractKind.Unplug: return "Выдернуть кабель";
                case InteractKind.Boards: return "Забить вход";
                default: return "";
            }
        }

        public static string Rejected(CommandType type, CommandResult r)
        {
            if (r == CommandResult.NotEnough)
                return type == CommandType.Deploy ? "Эта карта на волну закончилась" : "Не хватает запчастей";
            switch (type)
            {
                case CommandType.HeroBuild: return r == CommandResult.NotAllowed ? "Слишком далеко или башен уже максимум" : "Здесь не построить";
                case CommandType.HeroSkill: return "Навык пока не сработает";
                case CommandType.Deploy: return "Этот вход ещё закрыт";
                case CommandType.Possess: return "Вселение ещё не готово";
                case CommandType.PickCard: return "Карты выбирают только в перерыве";
                case CommandType.BodySkill: return "Навык пока недоступен";
                default: return null;
            }
        }

        /// <summary>Feed line for the viewer, or null when the event is not worth words.</summary>
        public static string Event(MatchSim m, in MatchEvent e, Viewpoint view)
        {
            bool hero = view != Viewpoint.Commander, horde = view != Viewpoint.Hero;
            switch (e.type)
            {
                case MatchEventType.StashLooted: return hero ? $"+{e.value:0} запчастей" : null;
                case MatchEventType.TowerHijacked: return hero ? "Башню перехватили! Выдерни кабель" : "Башня захвачена";
                case MatchEventType.TowerDestroyed: return "Башня разрушена";
                case MatchEventType.BoardsBroken: return "Проломлены доски";
                case MatchEventType.CoreTaken: return m.core.place == CorePlace.Hero ? "Герой несёт предохранитель" : "Орда уносит предохранитель!";
                case MatchEventType.CoreDropped: return "Предохранитель на полу";
                case MatchEventType.Released: return horde ? "Тело потеряно" : null;
                default: return null;
            }
        }

        public static string Currency(Side side) => side == Side.Hero ? "лом" : "мозги";
    }
}
