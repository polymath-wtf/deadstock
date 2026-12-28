using System;
using System.Collections.Generic;
using TD.Entities;
using TD.Shared;
using UnityEngine;

namespace TD.Features
{
    public enum CardKind : byte { Star, Learn, Tune, Passive }

    /// <summary>One thing that can grow during a run. A level of the run deals three of them.</summary>
    public sealed class RunCard
    {
        public string id;
        public CardKind kind;
        /// <summary>Skill of a Star, Learn or Tune card. Null for a star of a zombie type.</summary>
        public SkillDef skill;
        /// <summary>Owner of the skill in the horde.</summary>
        public ZombieDef zombie;
        public PassiveDef passive;
        public SkillTune tune;
        /// <summary>Stars start at 1, everything else at 0.</summary>
        public int level;
        public int max;
        /// <summary>A skill can be tuned only after it is learned.</summary>
        public RunCard needs;

        public bool Open => level < max && (needs == null || needs.level > 0);
        /// <summary>Two cards of one offer never share a subject.</summary>
        public string Subject => skill != null ? skill.id : zombie != null ? zombie.id : passive.id;
    }

    /// <summary>
    /// Levels of one side in a run. Both sides level up together after a wave, so nobody runs away with the match.
    /// Every pick deals two skill cards and one passive. Dies with the match.
    /// </summary>
    public sealed class RunProgress
    {
        public const int OfferSize = 3;

        public readonly Side side;
        public readonly List<RunCard> cards = new List<RunCard>();
        /// <summary>Cards of the current pick, empty when nothing waits.</summary>
        public readonly List<RunCard> offer = new List<RunCard>();
        /// <summary>Cards that came by chance when the last wave started.</summary>
        public readonly List<RunCard> given = new List<RunCard>();
        /// <summary>Picks not spent yet, the current offer included.</summary>
        public int Pending { get; private set; }
        public int PicksThisBreak { get; private set; }
        public int Offers { get; private set; }
        public int StarEligible { get; private set; }
        public int StarOffers { get; private set; }
        public int StarsTaken { get; private set; }
        public int Level { get; private set; } = 1;
        public event Action LevelGained;

        readonly Rng rng;
        readonly List<RunCard> pool = new List<RunCard>();

        readonly float starWeight;

        RunProgress(Side side, int seed, float starWeight)
        {
            this.side = side;
            this.starWeight = Mathf.Max(0.01f, starWeight);
            rng = new Rng(seed * 7919 + (int)side + 1);
        }

        public static RunProgress ForHero(GameDatabase db, HeroLoadout loadout, int seed)
        {
            var p = new RunProgress(Side.Hero, seed, db.balance.starWeight);
            for (int i = 0; i < db.hero.skills.Length; i++)
            {
                SkillDef s = db.hero.skills[i];
                p.AddStar(s.id, s, null, loadout.skillCaps[i]);
                p.AddTunes(s, null, null);
            }
            p.AddPassives(db);
            return p;
        }

        public static RunProgress ForHorde(GameDatabase db, HordeLoadout loadout, int seed)
        {
            var p = new RunProgress(Side.Zombie, seed, db.balance.starWeight);
            for (int i = 0; i < HordeLoadout.TypeCount; i++)
            {
                ZombieDef z = db.zombies[i];
                if (Array.IndexOf(loadout.deck, z.type) < 0) continue;
                p.AddStar(z.id, null, z, loadout.typeCaps[i]);
                p.AddTunes(z.abilities[0], z, null);
                for (int k = 1; k < z.abilities.Length; k++)
                {
                    SkillDef s = z.abilities[k];
                    var learn = new RunCard { id = s.id, kind = CardKind.Learn, skill = s, zombie = z, max = 1 };
                    p.cards.Add(learn);
                    p.AddTunes(s, z, learn);
                }
            }
            ZombieDef boss = db.Zombie(ZombieType.Boss);
            for (int i = 0; i < boss.abilities.Length; i++)
            {
                p.AddStar(boss.abilities[i].id, boss.abilities[i], boss, loadout.bossCaps[i]);
                p.AddTunes(boss.abilities[i], boss, null);
            }
            p.AddPassives(db);
            return p;
        }

        void AddStar(string id, SkillDef skill, ZombieDef zombie, int cap) =>
            cards.Add(new RunCard { id = id, kind = CardKind.Star, skill = skill, zombie = zombie, level = 1, max = Mathf.Clamp(cap, 1, StarTrack.MaxStars) });

        void AddTunes(SkillDef s, ZombieDef zombie, RunCard needs)
        {
            foreach (SkillTune t in s.tunes)
                cards.Add(new RunCard { id = s.id + "." + t.stat, kind = CardKind.Tune, skill = s, zombie = zombie, tune = t, max = SkillTune.MaxLevel, needs = needs });
        }

        void AddPassives(GameDatabase db)
        {
            foreach (PassiveDef d in db.Passives(side))
                cards.Add(new RunCard { id = d.id, kind = CardKind.Passive, passive = d, max = d.MaxLevel });
        }

        public void LevelUpBy(int picks)
        {
            Level++;
            PicksThisBreak = Pending == 0 ? picks : PicksThisBreak + picks;
            Pending += picks;
            LevelGained?.Invoke();
        }

        /// <summary>Deals the next three cards. Called in breaks only, so nobody chooses in combat.</summary>
        public void Deal()
        {
            if (Pending <= 0 || offer.Count > 0) return;
            Draw(false);
            Draw(false);
            Draw(true);
            while (offer.Count < OfferSize && (Draw(true) || Draw(false))) { }
            if (offer.Count == 0) { Pending = 0; return; }
            Offers++;
            if (cards.Exists(c => c.kind == CardKind.Star && c.Open)) StarEligible++;
            if (offer.Exists(c => c.kind == CardKind.Star)) StarOffers++;
        }

        bool Draw(bool passive)
        {
            pool.Clear();
            float sum = 0;
            foreach (RunCard c in cards)
            {
                if (!c.Open || (c.kind == CardKind.Passive) != passive || Offered(c)) continue;
                pool.Add(c);
                sum += Weight(c);
            }
            if (pool.Count == 0) return false;
            float roll = rng.Value * sum;
            RunCard drawn = pool[pool.Count - 1];
            foreach (RunCard c in pool)
            {
                roll -= Weight(c);
                if (roll > 0) continue;
                drawn = c;
                break;
            }
            offer.Add(drawn);
            return true;
        }

        bool Offered(RunCard card)
        {
            foreach (RunCard c in offer) if (c == card || c.Subject == card.Subject) return true;
            return false;
        }

        // New stars and new skills are the exciting cards, so they come more often than small tuning.
        float Weight(RunCard c) => c.kind == CardKind.Star ? starWeight : c.kind == CardKind.Learn ? 2.2f : 1;

        public CommandResult Pick(int index)
        {
            if (index < 0 || index >= offer.Count) return CommandResult.Invalid;
            if (offer[index].kind == CardKind.Star) StarsTaken++;
            offer[index].level++;
            offer.Clear();
            Pending--;
            Deal();
            return CommandResult.Ok;
        }

        /// <summary>Picks that nobody spent in the break take a random card of their offer.</summary>
        public void TakeRest()
        {
            given.Clear();
            for (Deal(); offer.Count > 0;)
            {
                int i = rng.Range(0, offer.Count);
                given.Add(offer[i]);
                Pick(i);
            }
        }

        internal void DiscardPending()
        {
            Pending = 0;
            offer.Clear();
            given.Clear();
        }

        RunCard Find(string id)
        {
            foreach (RunCard c in cards) if (c.id == id) return c;
            return null;
        }

        public int Stars(string id)
        {
            RunCard c = Find(id);
            return c != null && c.kind == CardKind.Star ? c.level : 1;
        }

        public bool Learned(SkillDef s)
        {
            RunCard c = Find(s.id);
            return c == null || c.level > 0;
        }

        /// <summary>Numbers of a skill at a star with all its tuning.</summary>
        public SkillStar Skill(SkillDef s, int star)
        {
            SkillStar r = s.At(star);
            foreach (RunCard c in cards)
                if (c.kind == CardKind.Tune && c.skill == s && c.level > 0) r = c.tune.On(r, c.level);
            return r;
        }

        /// <summary>The last level of a passive also gives a new rule.</summary>
        public bool Perk(StatKind stat)
        {
            foreach (RunCard c in cards)
                if (c.kind == CardKind.Passive && c.passive.stat == stat) return c.level >= c.max;
            return false;
        }

        /// <summary>Sum of the passives of this stat, 0.2 means +20%.</summary>
        public float Stat(StatKind stat)
        {
            float sum = 0;
            foreach (RunCard c in cards)
                if (c.kind == CardKind.Passive && c.passive.stat == stat) sum += c.passive.At(c.level);
            return sum;
        }

        public float StatMult(StatKind stat) => 1 + Stat(stat);
    }
}
