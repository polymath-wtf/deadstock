using System.Collections.Generic;

namespace TD.Shared
{
    /// <summary>Seeded generator. The same seed gives the same map and the same match on every machine.</summary>
    public sealed class Rng
    {
        uint state;

        public Rng(int seed)
        {
            state = (uint)seed * 2654435769u + 0x9E3779B9u;
            if (state == 0) state = 1;
            for (int i = 0; i < 4; i++) NextUInt();
        }

        public uint NextUInt()
        {
            state ^= state << 13;
            state ^= state >> 17;
            state ^= state << 5;
            return state;
        }

        public float Value => (NextUInt() >> 8) / 16777216f;

        /// <summary>Max is exclusive.</summary>
        public int Range(int min, int max) => max <= min ? min : min + (int)(NextUInt() % (uint)(max - min));

        public float Range(float min, float max) => min + (max - min) * Value;

        public bool Chance(float probability) => Value < probability;

        public T Pick<T>(IReadOnlyList<T> list) => list[Range(0, list.Count)];

        public void Shuffle<T>(IList<T> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = Range(0, i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }
    }
}
