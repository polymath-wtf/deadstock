using TD.Shared;

namespace TD.Features
{
    /// <summary>Workbench and Mutation Lab: items + currency = a new weapon or mutation. One code for both sides.</summary>
    public static class CraftingSystem
    {
        public static bool Done(PlayerProfile p, RecipeDef r) => p.unlocked.Contains(r.ResultId);

        public static CommandResult CanCraft(GameDatabase db, PlayerProfile p, RecipeDef r)
        {
            if (Done(p, r)) return CommandResult.Invalid;
            if (MetaRules.Level(db, p, r.side) < r.accountLevel) return CommandResult.NotAllowed;
            if (p.Currency(r.side) < r.currency) return CommandResult.NotEnough;
            foreach (ItemCount i in r.items) if (p.Count(i.item.id) < i.count) return CommandResult.NotEnough;
            return CommandResult.Ok;
        }

        public static CommandResult Craft(GameDatabase db, PlayerProfile p, RecipeDef r)
        {
            CommandResult result = CanCraft(db, p, r);
            if (result != CommandResult.Ok) return result;
            p.AddCurrency(r.side, -r.currency);
            foreach (ItemCount i in r.items) p.Add(i.item.id, -i.count);
            p.unlocked.Add(r.ResultId);
            return result;
        }
    }
}
