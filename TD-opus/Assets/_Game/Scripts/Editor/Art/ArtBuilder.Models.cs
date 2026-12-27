using System;
using System.Collections.Generic;
using TD.Entities;
using TD.Presentation;
using UnityEditor;
using UnityEngine;

namespace TD.Editor
{
    public static partial class ArtBuilder
    {
        [MenuItem("TD/Rebuild Art/Things and characters")]
        public static void BuildModels()
        {
            ModelLibrary lib = Library();
            var book = new ModelBook(lib.world, lib.glass);
            var list = new List<ModelLibrary.Model>();

            void Add(string id, string folder, Part p) => list.Add(new ModelLibrary.Model { id = id, prefab = book.Save(folder, id.Replace('/', '_'), p) });
            void Set(string group, string folder, Dictionary<string, Action<Sculpt>> set)
            {
                foreach (KeyValuePair<string, Action<Sculpt>> k in set)
                {
                    var p = new Part($"{group}_{k.Key}");
                    k.Value(p.s);
                    Add($"{group}/{k.Key}", folder, p);
                }
            }

            Set("weapon", "Weapons", ItemArt.Weapons);
            Set("shot", "Weapons", ItemArt.Shots);
            Set("item", "Loot", ItemArt.Items);
            Set("trophy", "Loot", ItemArt.Trophies);
            Set("gear", "Weapons", ItemArt.Gear);
            foreach (StashKind k in (StashKind[])Enum.GetValues(typeof(StashKind))) Add("stash/" + k, "Loot", PropArt.Stash(k));
            foreach (TowerKind k in (TowerKind[])Enum.GetValues(typeof(TowerKind)))
                for (int level = 1; level <= 3; level++) Add($"tower/{k}/{level}", "Defenses", PropArt.Tower(k, level));
            Add("generator", "Defenses", PropArt.Generator());
            Add("core", "Defenses", PropArt.Core("core"));
            Add("clutch", "Loot", PropArt.Clutch());
            Add("wrench", "Defenses", PropArt.Wrench());
            Add("rocket_cart", "Defenses", PropArt.RocketCart());

            Add("menu/bench", "Environment/Menu", MenuArt.Bench());
            Add("menu/tube", "Environment/Menu", MenuArt.Tube());
            Add("menu/podium", "Environment/Menu", MenuArt.Podium());
            Add("hero", "Characters/Hero", CharacterArt.Hero());
            foreach (KeyValuePair<string, Func<Part>> k in CharacterArt.HeroWear) Add("wear/" + k.Key, "Characters/Hero", k.Value());
            foreach (ZombieType z in (ZombieType[])Enum.GetValues(typeof(ZombieType))) Add("zombie/" + z, "Characters/Zombies", CharacterArt.Zombie(z));
            foreach (KeyValuePair<string, Func<Part>> k in CharacterArt.Mutations) Add("mutation/" + k.Key, "Characters/Zombies", k.Value());

            lib.models = list.ToArray();
            EditorUtility.SetDirty(lib);
            book.Finish();
            Debug.Log($"{list.Count} models, {book.Vertices} vertices");
        }
    }
}
