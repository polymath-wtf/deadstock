using System.Collections.Generic;
using TD.Entities;
using TD.Shared;
using UnityEngine;

namespace TD.Features
{
    /// <summary>Root of all game data. Everything else is found through it.</summary>
    [CreateAssetMenu(menuName = "TD/Game Database")]
    public sealed class GameDatabase : ScriptableObject
    {
        public BalanceDef balance;
        public WaveSetDef waves;
        public LevelGenDef level;
        public HeroDef hero;
        /// <summary>In the order of ZombieType: four horde types, then the boss.</summary>
        public ZombieDef[] zombies = new ZombieDef[5];
        public WeaponDef[] weapons = new WeaponDef[0];
        public GearDef[] gear = new GearDef[0];
        public MutationDef[] mutations = new MutationDef[0];
        public PassiveDef[] passives = new PassiveDef[0];
        public ItemDef[] items = new ItemDef[0];
        public RecipeDef[] recipes = new RecipeDef[0];

        public ZombieDef Zombie(ZombieType type) => zombies[(int)type];
        public WeaponDef Weapon(string id) => Find(weapons, w => w.id == id);
        public GearDef Gear(string id) => Find(gear, g => g.id == id);
        public MutationDef Mutation(string id) => Find(mutations, m => m.id == id);
        public ItemDef Item(string id) => Find(items, i => i.id == id);

        public List<ItemDef> Items(ItemKind kind)
        {
            var list = new List<ItemDef>();
            foreach (ItemDef i in items) if (i.kind == kind) list.Add(i);
            return list;
        }

        public List<PassiveDef> Passives(Side side)
        {
            var list = new List<PassiveDef>();
            foreach (PassiveDef p in passives) if (p.side == side) list.Add(p);
            return list;
        }

        static T Find<T>(T[] list, System.Predicate<T> match) where T : class
        {
            foreach (T t in list) if (t != null && match(t)) return t;
            return null;
        }
    }
}
