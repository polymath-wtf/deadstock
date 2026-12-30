using System;
using System.Collections.Generic;
using TD.Entities;
using TD.Shared;
using UnityEngine;

namespace TD.Features
{
    [Serializable]
    public sealed class ItemStack
    {
        public string id;
        public int count;
    }

    /// <summary>Permanent progress of one player. Saved with a version, never mixed with run upgrades.</summary>
    [Serializable]
    public sealed class PlayerProfile
    {
        public const int CurrentVersion = 4;

        public int version = CurrentVersion;
        public int scrap;
        public int brains;
        public int heroXp;
        public int hordeXp;
        public List<ItemStack> items = new List<ItemStack>();
        /// <summary>Crafted weapons and mutations.</summary>
        public List<string> unlocked = new List<string>();
        /// <summary>Highest unlocked star by skill or zombie type id. Missing means 1.</summary>
        public List<ItemStack> stars = new List<ItemStack>();
        public HeroLoadout hero = new HeroLoadout();
        public HordeLoadout horde = new HordeLoadout();
        /// <summary>Favourite store style. Empty means that the player wants a random one.</summary>
        public string theme = "retro";

        public int Count(string itemId) => items.Find(i => i.id == itemId)?.count ?? 0;

        public void Add(string itemId, int count)
        {
            ItemStack stack = items.Find(i => i.id == itemId);
            if (stack == null) items.Add(stack = new ItemStack { id = itemId });
            stack.count = Mathf.Max(0, stack.count + count);
        }

        public int Currency(Side side) => side == Side.Hero ? scrap : brains;

        public void AddCurrency(Side side, int amount)
        {
            if (side == Side.Hero) scrap += amount;
            else brains += amount;
        }

        public int StarCap(string id) => Mathf.Max(1, stars.Find(s => s.id == id)?.count ?? 1);

        public void SetStarCap(string id, int cap)
        {
            ItemStack s = stars.Find(o => o.id == id);
            if (s == null) stars.Add(s = new ItemStack { id = id });
            s.count = cap;
        }

        public bool Owns(WeaponDef w) => w != null && (w.ownedFromStart || unlocked.Contains(w.id));
        public bool Owns(GearDef g) => g != null && unlocked.Contains(g.id);
        public bool Owns(MutationDef m) => m != null && unlocked.Contains(m.id);
    }

    public sealed class ProfileStore
    {
        const string Key = "profile";
        readonly ISaveStorage storage;
        public ProfileStore(ISaveStorage storage) { this.storage = storage; }

        public PlayerProfile Load()
        {
            if (!storage.TryLoad(Key, out string json)) return new PlayerProfile();
            try
            {
                PlayerProfile p = JsonUtility.FromJson<PlayerProfile>(json);
                return p == null ? new PlayerProfile() : Migrate(p, json);
            }
            catch (ArgumentException)
            {
                // Keep the broken save, so it can be repaired instead of silently lost.
                storage.Save(Key + ".broken", json);
                return new PlayerProfile();
            }
        }

        public void Save(PlayerProfile p) => storage.Save(Key, JsonUtility.ToJson(p));
        public void Reset() => storage.Delete(Key);

        PlayerProfile Migrate(PlayerProfile p, string json)
        {
            if (p.version > PlayerProfile.CurrentVersion) storage.Save(Key + ".v" + p.version, json);
            if (p.version < 2)
            {
                // Two hero skills were replaced. Stars already paid for move to the new ones.
                foreach (ItemStack s in p.stars) s.id = s.id == "overclock" ? "magnet" : s.id == "decoy" ? "rocket_cart" : s.id;
            }
            if (p.version < 3)
            {
                // Again: the jack became the whirl, the magnet became the repair, and the cart moved to the second slot.
                foreach (ItemStack s in p.stars) s.id = s.id == "jack" ? "whirl" : s.id == "magnet" ? "repair" : s.id;
                int[] caps = p.hero.skillCaps;
                if (caps.Length == 3) (caps[1], caps[2]) = (caps[2], caps[1]);
            }
            // Before version 4 nobody chose the random style on purpose: it was the default. The default is Retro now.
            if (p.version < 4 && string.IsNullOrEmpty(p.theme)) p.theme = "retro";
            p.version = PlayerProfile.CurrentVersion;
            return p;
        }
    }
}
