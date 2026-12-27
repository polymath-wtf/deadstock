using System;
using TD.Entities;

namespace TD.Features
{
    /// <summary>What the hero brings to a match. Star caps say how far a skill can grow during the run.</summary>
    [Serializable]
    public sealed class HeroLoadout
    {
        public string melee = "katana";
        public string ranged = "bow";
        /// <summary>Clothes. Empty means the work uniform.</summary>
        public string gear = "";
        public int[] skillCaps = { 1, 1, 1 };

        public int Power(GameDatabase db)
        {
            int sum = (db.Weapon(melee)?.powerCost ?? 0) + (db.Weapon(ranged)?.powerCost ?? 0) + (db.Gear(gear)?.powerCost ?? 0);
            for (int i = 0; i < skillCaps.Length; i++) sum += db.hero.skills[i].track.PowerFor(skillCaps[i]);
            return sum;
        }

        public HeroLoadout Clone() => new HeroLoadout { melee = melee, ranged = ranged, gear = gear, skillCaps = (int[])skillCaps.Clone() };
    }

    /// <summary>Deck of four cards, star caps and one mutation slot per horde type.</summary>
    [Serializable]
    public sealed class HordeLoadout
    {
        public const int DeckSize = 4;
        public const int TypeCount = 4;

        public ZombieType[] deck = { ZombieType.Walking, ZombieType.Runner, ZombieType.Tank, ZombieType.Special };
        public int[] typeCaps = { 1, 1, 1, 1 };
        public int[] bossCaps = { 1, 1, 1 };
        public string[] mutations = { "", "", "", "" };

        public int Power(GameDatabase db)
        {
            int sum = 0;
            foreach (ZombieType t in deck) sum += db.Zombie(t).cardPower;
            for (int i = 0; i < TypeCount; i++)
            {
                sum += db.zombies[i].track.PowerFor(typeCaps[i]);
                sum += db.Mutation(mutations[i])?.powerCost ?? 0;
            }
            SkillDef[] boss = db.Zombie(ZombieType.Boss).abilities;
            for (int i = 0; i < bossCaps.Length; i++) sum += boss[i].track.PowerFor(bossCaps[i]);
            return sum;
        }

        public HordeLoadout Clone() => new HordeLoadout
        {
            deck = (ZombieType[])deck.Clone(),
            typeCaps = (int[])typeCaps.Clone(),
            bossCaps = (int[])bossCaps.Clone(),
            mutations = (string[])mutations.Clone()
        };
    }
}
