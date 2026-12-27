using UnityEngine;

namespace TD.Entities
{
    public sealed class GeneratorState
    {
        public Vector2 pos;
        public float hp, maxHp;
        public bool Alive => hp > 0;
        public float hurtAt = -100;
    }

    public enum CorePlace : byte { InGenerator, Ground, Hero, Zombie }

    /// <summary>The heart of the generator. In the blackout it becomes an object both sides fight for.</summary>
    public sealed class CoreState
    {
        public CorePlace place;
        public Vector2 pos;
        public int carrierId = -1;
        public float onGroundFor;
        public bool Out => place != CorePlace.InGenerator;
    }
}
