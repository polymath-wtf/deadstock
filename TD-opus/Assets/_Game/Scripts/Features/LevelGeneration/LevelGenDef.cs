using TD.Entities;
using UnityEngine;

namespace TD.Features
{
    [CreateAssetMenu(menuName = "TD/Level Generation")]
    public sealed class LevelGenDef : ScriptableObject
    {
        public int width = 32;
        public int height = 24;
        /// <summary>Street around the store, where the horde gathers.</summary>
        public int margin = 3;
        /// <summary>Share of closed inner walls of the maze that become doors. More doors mean more loops.</summary>
        public float extraDoors = 0.06f;
        public int nearPillars = 3, farPillars = 5;
        public float nearMin = 3.5f, nearRadius = 5, farDistance = 10, pillarSpacing = 4;
        public int pillarInset = 2;
        public int stashCount = 14;
        public float stashMinDistance = 5;
        public float refillShare = 0.6f;
        public int collapsedShelves = 2;
        public float shelfHp = 240;
        public float doorBoards = 90;
        public float windowBoards = 60;
        public float gateBoards = 150;
        public StashDef[] stashes = new StashDef[0];
    }
}
