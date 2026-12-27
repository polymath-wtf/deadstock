using UnityEngine;

namespace TD.Entities
{
    public enum ItemKind { Rare, Trophy }

    [CreateAssetMenu(menuName = "TD/Item")]
    public sealed class ItemDef : ScriptableObject
    {
        public string id;
        public string displayName;
        public ItemKind kind;
    }
}
