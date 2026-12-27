using UnityEngine;

namespace TD.Features
{
    /// <summary>Match numbers that do not belong to one entity.</summary>
    [CreateAssetMenu(menuName = "TD/Balance")]
    public sealed class BalanceDef : ScriptableObject
    {
        [Header("Loadout")]
        public int powerBudget = 100;

        [Header("Generator")]
        public float generatorHp = 1000;
        /// <summary>Part of the repair skill that reaches the generator.</summary>
        public float generatorRepairShare = 0.25f;

        [Header("Hero")]
        public float startParts = 70;
        public float breakHealShare = 0.35f;
        public float buildRange = 4.5f;
        public float interactRange = 1.4f;
        public int maxTowers = 14;
        public float boardsRepairSeconds = 3f;
        /// <summary>Attack speed of all towers after a good repair.</summary>
        public float overclockSpeed = 1.35f;
        /// <summary>A freezer learns from zombies that die in its cold.</summary>
        public float freezerXpShare = 0.5f;

        [Header("Run levels")]
        /// <summary>Both sides grow together: one level after every wave, and that many cards for it.</summary>
        public int cardsPerLevel = 2;

        [Header("Horde senses")]
        public float scentInterval = 0.4f;
        public float scentLife = 25;
        public float scentSense = 4.5f;
        [Tooltip("How long the reserve waits in a wave without any action")]
        public float reserveSeconds = 15;
        /// <summary>Speed of the boss after a meal.</summary>
        public float rageSpeed = 1.45f;

        [Header("Possession")]
        public float possessionCooldown = 3;
        public float possessedDamage = 1.3f;
        public float possessedSpeed = 1.12f;

        [Header("Clutches: the dead rise where they fell")]
        public float clutchChance = 0.3f;
        public int clutchCapBase = 3;
        public int clutchCapPerWave = 1;
        public float clutchHpShare = 0.6f;
        public float clutchBurnSeconds = 0.9f;
        public int clutchBurnParts = 3;

        [Header("Blackout: second part of the final wave")]
        public float blackoutBossHpShare = 0.6f;
        public float blackoutLatestSecond = 45;
        public float corePowerRadius = 7;
        public float coreDrainPerSecond = 0.011f;
        public float overtimeDrainPerSecond = 0.025f;
        public float coreInsertSeconds = 1.8f;
        public float coreGrabDelay = 2f;
        public float coreHeroSpeed = 0.88f;
        public float coreZombieSpeed = 0.55f;
        public float pulseRadius = 8;
        public float pulseStun = 3;
        public float coreRipCooldown = 25;

        [Header("Shelves")]
        public float shelfFallDamage = 45;
        public float shelfFallHeroDamage = 18;
        public float shelfFallStun = 1.2f;
        public float rubbleHp = 90;
        public float dominoDelay = 0.16f;

        [Header("Rare items")]
        /// <summary>Chance that a zombie killed by the hero side drops a rare item.</summary>
        public float rareChance = 0.012f;
        public int rareDropsPerMatch = 2;
        /// <summary>Chance that a tower broken by the horde leaves a trophy.</summary>
        public float trophyChance = 0.25f;
        public int trophyDropsPerMatch = 3;

        [Header("After the match")]
        /// <summary>Part of the spent parts that becomes scrap after a victory.</summary>
        public float scrapShare = 0.25f;
        public int brainsWin = 60;
        /// <summary>Part of the money that the loser keeps.</summary>
        public float currencyShareLose = 0.25f;
        public int accountXpWin = 100;
        /// <summary>A defeat pays for passed waves only, so quick losses are worth nothing.</summary>
        public int accountXpPerWave = 5;
        public int accountXpPerLevel = 90;
    }
}
