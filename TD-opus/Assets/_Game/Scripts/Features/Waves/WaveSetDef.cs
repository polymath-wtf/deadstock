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
        [Header("Release intervals in seconds")]
        public float zombieInterval = 0.5f;
        public float partyInterval = 5;
        public float doorStagger = 0.13f;
        public WaveEntry[] waves = new WaveEntry[5];
    }
}
