using System;
using UnityEngine;

namespace TD.Features
{
    [Serializable]
    public struct WaveEntry
    {
        public float seconds;
        /// <summary>How many parties the commander sends in.</summary>
        public int packs;
        public int openEntrances;
        public float packSizeMult;
        public float hpMult;

        public WaveEntry(float seconds, int packs, int openEntrances, float packSizeMult, float hpMult)
        {
            this.seconds = seconds;
            this.packs = packs;
            this.openEntrances = openEntrances;
            this.packSizeMult = packSizeMult;
            this.hpMult = hpMult;
        }
    }

    [CreateAssetMenu(menuName = "TD/Wave Set")]
    public sealed class WaveSetDef : ScriptableObject
    {
        public float prepSeconds = 25;
        public float breakSeconds = 30;
        public float bossDelay = 3;
        [Header("Parties of one door come out one by one")]
        /// <summary>All parties behind a single door take this part of the wave.</summary>
        public float lineShare = 0.6f;
        public float minPartyInterval = 3;
        public float maxPartyInterval = 8;
        public WaveEntry[] waves = new WaveEntry[5];
    }
}
