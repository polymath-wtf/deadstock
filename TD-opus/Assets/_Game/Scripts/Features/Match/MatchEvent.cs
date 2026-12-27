using UnityEngine;

namespace TD.Features
{
    public enum MatchEventType : byte
    {
        PhaseChanged, MatchEnded,
        HeroMelee, HeroShot, HeroDash, HeroHurt, HeroSkill, HeroHealed, HeroPoisoned, HeroSlowed,
        ZombieSpawned, ZombieHurt, ZombieDied, ZombieAttack, ZombieSkill, Possessed, Released,
        GearTorn, SkillHit, Lightning, Blast, CartCrashed, WhirlPulse, WhirlFinish, ToxicCloud, ZombieFell, Shock,
        TowerBuilt, TowerUpgraded, TowerFired, TowerDestroyed, TowerHijacked, TowerFreed, TowerDisabled,
        GeneratorHurt, ShelfHurt, ShelfToppled, RubbleCleared, BoardsHurt, BoardsBroken, BoardsRepaired, EntranceOpened,
        StashLooted, RareFound, TrophyWon, ClutchLaid, ClutchBurned, ClutchHatched,
        ProjectileSpawned, Noise,
        BlackoutStarted, CoreRipped, CoreTaken, CoreDropped, CoreRestored,
        LevelUp, CardPicked
    }

    /// <summary>What happened. Graphics, sound and UI only listen to these.</summary>
    public readonly struct MatchEvent
    {
        public readonly MatchEventType type;
        public readonly int id;
        public readonly Vector2 from, to;
        public readonly float value;
        /// <summary>What has hurt a zombie.</summary>
        public readonly DamageSource source;

        public MatchEvent(MatchEventType type, int id, Vector2 from, Vector2 to, float value, DamageSource source = default)
        {
            this.source = source;
            this.type = type;
            this.id = id;
            this.from = from;
            this.to = to;
            this.value = value;
        }
    }
}
