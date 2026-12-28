using System.Collections.Generic;
using TD.Entities;
using TD.Shared;
using UnityEngine;

namespace TD.Features
{
    public sealed class MatchReward
    {
        public Side side;
        public bool won;
        public int currency, accountXp;
        public int levelBefore, levelAfter;
        public List<string> items = new List<string>();
    }

    /// <summary>Account levels, star unlocks, loadout points and match rewards.</summary>
    public static class MetaRules
    {
        public static int Level(GameDatabase db, PlayerProfile p, Side side) =>
            1 + (side == Side.Hero ? p.heroXp : p.hordeXp) / db.balance.accountXpPerLevel;

        public static CommandResult CanUnlockStar(GameDatabase db, PlayerProfile p, Side side, string id, StarTrack track)
        {
            int cap = p.StarCap(id);
            if (cap >= StarTrack.MaxStars) return CommandResult.Invalid;
            if (Level(db, p, side) < track.unlockLevel[cap]) return CommandResult.NotAllowed;
            return p.Currency(side) >= track.unlockCost[cap] ? CommandResult.Ok : CommandResult.NotEnough;
        }

        public static CommandResult UnlockStar(GameDatabase db, PlayerProfile p, Side side, string id, StarTrack track)
        {
            CommandResult r = CanUnlockStar(db, p, side, id, track);
            if (r != CommandResult.Ok) return r;
            int cap = p.StarCap(id);
            p.AddCurrency(side, -track.unlockCost[cap]);
            p.SetStarCap(id, cap + 1);
            return r;
        }

        public static bool Fits(GameDatabase db, HeroLoadout l) => l.Power(db) <= db.balance.powerBudget;
        public static bool Fits(GameDatabase db, HordeLoadout l) => l.Power(db) <= db.balance.powerBudget;

        /// <summary>Fixes a loadout that the profile does not own or that costs too much, for example after a balance patch.</summary>
        public static void Validate(GameDatabase db, PlayerProfile p)
        {
            HeroLoadout h = p.hero;
            if (!p.Owns(db.Weapon(h.melee)) || db.Weapon(h.melee).ranged) h.melee = FirstOwned(db, p, false);
            if (!p.Owns(db.Weapon(h.ranged)) || !db.Weapon(h.ranged).ranged) h.ranged = FirstOwned(db, p, true);
            if (!p.Owns(db.Gear(h.gear))) h.gear = "";
            for (int i = 0; i < h.skillCaps.Length; i++) h.skillCaps[i] = Mathf.Clamp(h.skillCaps[i], 1, p.StarCap(db.hero.skills[i].id));
            while (!Fits(db, h) && Lower(h.skillCaps)) { }

            HordeLoadout z = p.horde;
            UniqueDeck(db, z.deck);
            SkillDef[] boss = db.Zombie(ZombieType.Boss).abilities;
            for (int i = 0; i < HordeLoadout.TypeCount; i++)
            {
                z.typeCaps[i] = Mathf.Clamp(z.typeCaps[i], 1, p.StarCap(db.zombies[i].id));
                if (!p.Owns(db.Mutation(z.mutations[i]))) z.mutations[i] = "";
            }
            for (int i = 0; i < z.bossCaps.Length; i++) z.bossCaps[i] = Mathf.Clamp(z.bossCaps[i], 1, p.StarCap(boss[i].id));
            while (!Fits(db, z) && (Lower(z.typeCaps) || Lower(z.bossCaps))) { }
        }

        /// <summary>One slot for each type: a second card of the same zombie is replaced with a missing one.</summary>
        static void UniqueDeck(GameDatabase db, ZombieType[] deck)
        {
            for (int i = 0; i < deck.Length; i++)
            {
                if (deck[i] != ZombieType.Boss && System.Array.IndexOf(deck, deck[i]) == i) continue;
                foreach (ZombieDef d in db.zombies)
                {
                    if (d.type == ZombieType.Boss || System.Array.IndexOf(deck, d.type) >= 0) continue;
                    deck[i] = d.type;
                    break;
                }
            }
        }

        static string FirstOwned(GameDatabase db, PlayerProfile p, bool ranged)
        {
            foreach (WeaponDef w in db.weapons) if (w.ranged == ranged && p.Owns(w)) return w.id;
            return "";
        }

        static bool Lower(int[] caps)
        {
            int top = 0;
            for (int i = 1; i < caps.Length; i++) if (caps[i] > caps[top]) top = i;
            if (caps[top] <= 1) return false;
            caps[top]--;
            return true;
        }

        public static MatchReward ApplyResult(GameDatabase db, PlayerProfile p, Side side, MatchResult r)
        {
            if (r.Loot == null) return null;
            MatchReward previous = side == Side.Hero ? r.heroReward : r.hordeReward;
            if (previous != null) return previous;
            BalanceDef b = db.balance;
            var reward = new MatchReward { side = side, won = r.winner == side, levelBefore = Level(db, p, side) };
            // Spent parts become scrap, unspent parts burn.
            float earned = side == Side.Hero ? r.partsSpent * b.scrapShare : b.brainsWin;
            reward.currency = Mathf.RoundToInt(earned * (reward.won ? 1 : b.currencyShareLose));
            if (reward.won)
            {
                reward.items.Add(r.Loot.Guaranteed);
                if (r.Loot.Bonus != null) reward.items.Add(r.Loot.Bonus);
            }
            reward.accountXp = reward.won ? b.accountXpWin : b.accountXpPerWave * r.wavesPassed;
            p.AddCurrency(side, reward.currency);
            if (side == Side.Hero) p.heroXp += reward.accountXp;
            else p.hordeXp += reward.accountXp;
            foreach (string id in reward.items) p.Add(id, 1);
            reward.levelAfter = Level(db, p, side);
            if (side == Side.Hero) r.heroReward = reward;
            else r.hordeReward = reward;
            return reward;
        }
    }

    /// <summary>The PVE opponent gets as many points as the player spent, laid out at random.</summary>
    public static class BotLoadouts
    {
        public static HeroLoadout Hero(GameDatabase db, int points, int seed)
        {
            var rng = new Rng(seed);
            var l = new HeroLoadout();
            foreach (WeaponDef w in Shuffled(db.weapons, rng))
            {
                string old = w.ranged ? l.ranged : l.melee;
                if (w.ranged) l.ranged = w.id; else l.melee = w.id;
                if (l.Power(db) <= points) continue;
                if (w.ranged) l.ranged = old; else l.melee = old;
            }
            foreach (GearDef g in Shuffled(db.gear, rng))
            {
                l.gear = g.id;
                if (l.Power(db) <= points && rng.Chance(0.6f)) break;
                l.gear = "";
            }
            Raise(l.skillCaps, rng, () => l.Power(db) <= points);
            return l;
        }

        public static HordeLoadout Horde(GameDatabase db, int points, int seed)
        {
            var rng = new Rng(seed);
            var l = new HordeLoadout();
            foreach (MutationDef m in Shuffled(db.mutations, rng))
            {
                l.mutations[(int)m.target] = m.id;
                if (l.Power(db) > points || rng.Chance(0.4f)) l.mutations[(int)m.target] = "";
            }
            var all = new int[l.typeCaps.Length + l.bossCaps.Length];
            for (int i = 0; i < all.Length; i++) all[i] = 1;
            Raise(all, rng, () =>
            {
                System.Array.Copy(all, 0, l.typeCaps, 0, l.typeCaps.Length);
                System.Array.Copy(all, l.typeCaps.Length, l.bossCaps, 0, l.bossCaps.Length);
                return l.Power(db) <= points;
            });
            return l;
        }

        static void Raise(int[] caps, Rng rng, System.Func<bool> fits)
        {
            for (int i = 0; i < 60; i++)
            {
                int k = rng.Range(0, caps.Length);
                if (caps[k] >= StarTrack.MaxStars) continue;
                caps[k]++;
                if (!fits()) { caps[k]--; fits(); }
            }
        }

        static List<T> Shuffled<T>(T[] source, Rng rng)
        {
            var list = new List<T>(source);
            rng.Shuffle(list);
            return list;
        }
    }
}
