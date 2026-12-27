using TD.Entities;
using TD.Features;
using TD.Shared;

namespace TD.Presentation
{
    /// <summary>Russian names of the rules. Names of content live in the data assets.</summary>
    public static class Texts
    {
        public static string Order(PackOrder order) => order == PackOrder.Hunt ? "Охота" : "Разрушение";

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
                case EndReason.CoreStolen: return "Орда унесла сердце генератора";
                default: return "Директор убит, магазин выстоял";
            }
        }

        public static string Interact(MatchSim m)
        {
            HeroState h = m.hero;
            switch (h.interactKind)
            {
                case InteractKind.Core: return "Поднять сердце генератора";
                case InteractKind.InsertCore: return "Вернуть сердце";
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
                case CommandType.BodySkill: return "Приём ещё не готов";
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
                case MatchEventType.RareFound: return hero && m.result.rareItems.Count > 0 ? "Находка: " + ItemName(m, m.result.rareItems[m.result.rareItems.Count - 1]) : null;
                case MatchEventType.TowerHijacked: return hero ? "Башню перехватили! Выдерни кабель" : "Башня захвачена";
                case MatchEventType.TowerDestroyed: return "Башня разрушена";
                case MatchEventType.BoardsBroken: return "Проломлены доски";
                case MatchEventType.TrophyWon: return horde ? "Трофей: " + ItemName(m, m.result.trophies[e.id]) : null;
                case MatchEventType.CoreTaken: return m.core.place == CorePlace.Hero ? "Герой несёт сердце" : "Орда уносит сердце!";
                case MatchEventType.CoreDropped: return "Сердце на полу";
                case MatchEventType.Released: return horde ? "Тело потеряно" : null;
                default: return null;
            }
        }

        static string ItemName(MatchSim m, string id) => m.db.Item(id)?.displayName ?? id;

        public static string Currency(Side side) => side == Side.Hero ? "лом" : "мозги";
    }
}
