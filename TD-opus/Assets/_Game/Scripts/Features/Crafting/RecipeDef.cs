using System;
using TD.Entities;
using TD.Shared;
using UnityEngine;

namespace TD.Features
{
    [Serializable]
    public struct ItemCount
    {
        public ItemDef item;
        public int count;
    }

    /// <summary>Items + currency = result. The Workbench and the Mutation Lab differ only in recipes.</summary>
    [CreateAssetMenu(menuName = "TD/Recipe")]
    public sealed class RecipeDef : ScriptableObject
    {
        public string id;
        public Side side;
        public ItemCount[] items = new ItemCount[0];
        /// <summary>Scrap for the hero, brains for the horde.</summary>
        public int currency = 40;
        public int accountLevel = 1;
        [Header("Result: one of")]
        public WeaponDef weapon;
        public GearDef gear;
        public MutationDef mutation;

        public string ResultId => weapon != null ? weapon.id : gear != null ? gear.id : mutation != null ? mutation.id : null;
        public string ResultName => weapon != null ? weapon.displayName : gear != null ? gear.displayName : mutation != null ? mutation.displayName : "?";
        public string ResultText => weapon != null ? weapon.description : gear != null ? gear.description : mutation != null ? mutation.description : "";
        public int ResultPower => weapon != null ? weapon.powerCost : gear != null ? gear.powerCost : mutation != null ? mutation.powerCost : 0;
    }
}
