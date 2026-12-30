using System.Collections.Generic;
using NUnit.Framework;
using TD.Editor;
using TD.Entities;
using TD.Features;
using TD.Shared;
using UnityEditor;

namespace TD.Tests.EditMode
{
    public sealed class MetaTests
    {
        sealed class MemoryStorage : ISaveStorage
        {
            public readonly Dictionary<string, string> data = new Dictionary<string, string>();
            public bool TryLoad(string key, out string json) => data.TryGetValue(key, out json);
            public void Save(string key, string json) => data[key] = json;
            public void Delete(string key) => data.Remove(key);
        }

        GameDatabase db;

        [OneTimeSetUp]
        public void Load() => db = AssetDatabase.LoadAssetAtPath<GameDatabase>(DefaultContentBuilder.DatabasePath);

        [Test]
        public void Profile_SurvivesSaveAndLoad()
        {
            var store = new ProfileStore(new MemoryStorage());
            var p = new PlayerProfile { scrap = 7 };
            p.Add("bat", 2);
            p.SetStarCap("whirl", 2);
            p.hero.skillCaps[0] = 2;
            store.Save(p);
            PlayerProfile q = store.Load();
            Assert.AreEqual(7, q.scrap);
            Assert.AreEqual(2, q.Count("bat"));
            Assert.AreEqual(2, q.StarCap("whirl"));
            Assert.AreEqual(2, q.hero.skillCaps[0]);
            Assert.AreEqual(PlayerProfile.CurrentVersion, q.version);
        }

        [Test]
        public void OldSave_MovesStarsToTheNewSkills()
        {
            var memory = new MemoryStorage();
            var old = new PlayerProfile { version = 1 };
            old.SetStarCap("overclock", 3);
            old.SetStarCap("decoy", 2);
            memory.Save("profile", UnityEngine.JsonUtility.ToJson(old));
            PlayerProfile p = new ProfileStore(memory).Load();
            Assert.AreEqual(3, p.StarCap("repair"));
            Assert.AreEqual(2, p.StarCap("rocket_cart"));
            Assert.AreEqual(PlayerProfile.CurrentVersion, p.version);
        }

        [Test]
        public void SecondSave_MovesTheJackAndTheMagnet()
        {
            var memory = new MemoryStorage();
            var old = new PlayerProfile { version = 2 };
            old.SetStarCap("jack", 2);
            old.SetStarCap("magnet", 3);
            old.hero.skillCaps = new[] { 2, 3, 1 };
            memory.Save("profile", UnityEngine.JsonUtility.ToJson(old));
            PlayerProfile p = new ProfileStore(memory).Load();
            Assert.AreEqual(2, p.StarCap("whirl"));
            Assert.AreEqual(3, p.StarCap("repair"));
            Assert.AreEqual(new[] { 2, 1, 3 }, p.hero.skillCaps);
        }

        [TestCase("", "retro")]
        [TestCase("eco", "eco")]
        public void ThirdSave_ReplacesOnlyTheDefaultStyle(string before, string after)
        {
            var memory = new MemoryStorage();
            memory.Save("profile", UnityEngine.JsonUtility.ToJson(new PlayerProfile { version = 3, theme = before }));
            Assert.AreEqual(after, new ProfileStore(memory).Load().theme);
            Assert.AreEqual("retro", new PlayerProfile().theme);
        }

        [Test]
        public void ChosenRandomStyle_SurvivesSaveAndLoad()
        {
            var store = new ProfileStore(new MemoryStorage());
            store.Save(new PlayerProfile { theme = "" });
            Assert.AreEqual("", store.Load().theme);
        }

        [Test]
        public void BrokenSave_IsKeptAside()
        {
            var memory = new MemoryStorage();
            memory.Save("profile", "{not json");
            Assert.AreEqual(0, new ProfileStore(memory).Load().scrap);
            Assert.IsTrue(memory.data.ContainsKey("profile.broken"));
        }

        [Test]
        public void OneCraftingCode_ServesBothSides()
        {
            foreach (RecipeDef r in db.recipes)
            {
                var p = new PlayerProfile { heroXp = 10000, hordeXp = 10000 };
                Assert.AreEqual(CommandResult.NotEnough, CraftingSystem.Craft(db, p, r));
                p.AddCurrency(r.side, r.currency);
                foreach (ItemCount i in r.items) p.Add(i.item.id, i.count);
                Assert.AreEqual(CommandResult.Ok, CraftingSystem.Craft(db, p, r));
                Assert.AreEqual(0, p.Currency(r.side));
                Assert.IsTrue(CraftingSystem.Done(p, r));
            }
        }

        [Test]
        public void StarUnlock_NeedsLevelAndCurrency()
        {
            var p = new PlayerProfile { scrap = 1000 };
            var skill = db.hero.skills[0];
            Assert.AreEqual(CommandResult.NotAllowed, MetaRules.UnlockStar(db, p, Side.Hero, skill.id, skill.track));
            p.heroXp = 10000;
            Assert.AreEqual(CommandResult.Ok, MetaRules.UnlockStar(db, p, Side.Hero, skill.id, skill.track));
            Assert.AreEqual(2, p.StarCap(skill.id));
        }

        [Test]
        public void StarterLoadouts_AndBots_FitTheBudget()
        {
            Assert.IsTrue(MetaRules.Fits(db, new HeroLoadout()));
            Assert.IsTrue(MetaRules.Fits(db, new HordeLoadout()));
            Assert.AreEqual(new HeroLoadout().Power(db), new HordeLoadout().Power(db), "starter loadouts must be equal");
            for (int seed = 1; seed < 40; seed++)
            {
                Assert.LessOrEqual(BotLoadouts.Hero(db, 100, seed).Power(db), 100);
                Assert.LessOrEqual(BotLoadouts.Horde(db, 100, seed).Power(db), 100);
            }
        }

        [Test]
        public void Deck_HasEveryTypeOnce()
        {
            var p = new PlayerProfile();
            p.horde.deck = new[] { ZombieType.Runner, ZombieType.Runner, ZombieType.Tank, ZombieType.Runner };
            MetaRules.Validate(db, p);
            CollectionAssert.AllItemsAreUnique(p.horde.deck);
            Assert.AreEqual(ZombieType.Runner, p.horde.deck[0]);
            Assert.AreEqual(ZombieType.Tank, p.horde.deck[2]);
        }

        [Test]
        public void Loot_StaysAfterTheNextShift()
        {
            var store = new ProfileStore(new MemoryStorage());
            var p = store.Load();
            p.Add("bat", 3);
            var expected = new Dictionary<string, int> { ["bat"] = 3 };
            for (int shift = 1; shift <= 3; shift++)
            {
                // The same steps as at the end of a match: the reward goes to the profile and to the disk, only then the buttons appear.
                var m = new MatchSim(db, new MatchConfig());
                m.Finish(shift == 2 ? Side.Zombie : Side.Hero, shift == 2 ? EndReason.GeneratorDestroyed : EndReason.BossKilled);
                var reward = MetaRules.ApplyResult(db, p, Side.Hero, m.result);
                Assert.AreEqual(shift == 2 ? 0 : 1, reward.items.Count);
                foreach (string id in reward.items)
                    expected[id] = expected.TryGetValue(id, out int old) ? old + 1 : 1;
                store.Save(p);
                p = store.Load();
                Assert.AreEqual(expected.Count, p.items.Count);
                foreach (var pair in expected) Assert.AreEqual(pair.Value, p.Count(pair.Key));
            }
        }

        [TestCase(Side.Hero)]
        [TestCase(Side.Zombie)]
        public void Defeat_PreservesInventoryAndPaysQuarter(Side loser)
        {
            var p = new PlayerProfile();
            var m = new MatchSim(db, new MatchConfig());
            m.hero.partsSpent = 240;
            var winner = loser == Side.Hero ? Side.Zombie : Side.Hero;
            m.Finish(winner, winner == Side.Hero ? EndReason.BossKilled : EndReason.GeneratorDestroyed);
            p.Add(m.result.Loot.Guaranteed, 7);
            var lost = MetaRules.ApplyResult(db, p, loser, m.result);
            Assert.IsEmpty(lost.items);
            Assert.AreEqual(7, p.Count(m.result.Loot.Guaranteed));
            Assert.AreEqual(15, p.Currency(loser));
            var won = MetaRules.ApplyResult(db, new PlayerProfile(), winner, m.result);
            Assert.AreEqual(60, won.currency);
            Assert.AreEqual(100, won.accountXp);
            Assert.AreEqual(1, won.items.Count);
        }

        [Test]
        public void UnfinishedMatch_PaysNothing()
        {
            var m = new MatchSim(db, new MatchConfig());
            m.Tick();
            Assert.IsNull(MetaRules.ApplyResult(db, new PlayerProfile(), Side.Hero, m.result));
        }

        [Test]
        public void RepeatedResult_PaysOnlyOnce()
        {
            var m = new MatchSim(db, new MatchConfig());
            var p = new PlayerProfile();
            MatchReward first = null;
            m.OnEvent += e =>
            {
                if (e.type == MatchEventType.MatchEnded)
                    first = MetaRules.ApplyResult(db, p, Side.Zombie, m.result);
            };
            m.generator.hp = 0;
            m.Tick();
            Assert.IsNotNull(first);
            var second = MetaRules.ApplyResult(db, p, Side.Zombie, m.result);
            Assert.AreEqual(first.currency, p.brains);
            Assert.AreEqual(first.accountXp, p.hordeXp);
            Assert.AreEqual(1, p.Count(first.items[0]));
            Assert.AreSame(first, second);
        }

        [Test]
        public void Defeat_PaysForPassedWavesOnly()
        {
            var m = new MatchSim(db, new MatchConfig());
            m.Finish(Side.Zombie, EndReason.GeneratorDestroyed);
            MatchReward none = MetaRules.ApplyResult(db, new PlayerProfile(), Side.Hero, m.result);
            Assert.AreEqual(0, none.accountXp + none.currency + none.items.Count);
            m = new MatchSim(db, new MatchConfig());
            m.Tick();
            for (int i = 0; i < 6; i++) { m.waves.SkipPhase(); m.Tick(); }
            m.hero.hp = 0;
            m.Tick();
            Assert.AreEqual(15, MetaRules.ApplyResult(db, new PlayerProfile(), Side.Hero, m.result).accountXp);
        }

        [TestCase(Side.Hero, true)]
        [TestCase(Side.Hero, false)]
        [TestCase(Side.Zombie, true)]
        [TestCase(Side.Zombie, false)]
        public void Bonus_OneRollThenOnePickPerItem(Side winner, bool bonus)
        {
            int seed = 0;
            while (new Rng(seed).Chance(0.25f) != bonus) seed++;
            var rng = new Rng(seed);
            var loot = new VictoryLoot(db, winner, true, rng);
            var kind = winner == Side.Hero ? ItemKind.Rare : ItemKind.Trophy;
            Assert.AreEqual(kind, db.Item(loot.Guaranteed).kind);
            Assert.AreEqual(bonus, loot.Bonus != null);
            if (bonus)
            {
                Assert.AreNotEqual(loot.Guaranteed, loot.Bonus);
                Assert.AreEqual(kind, db.Item(loot.Bonus).kind);
            }
            var reference = new Rng(seed);
            for (int i = 0; i < (bonus ? 3 : 2); i++) reference.NextUInt();
            Assert.AreEqual(reference.NextUInt(), rng.NextUInt());
        }

        [Test]
        public void Bonus_QuarterOfEligibleVictories()
        {
            Assert.AreEqual(0.25f, db.balance.victoryBonusChance);
            var rng = new Rng(9000);
            int count = 0;
            for (int i = 0; i < 100000; i++)
                if (new VictoryLoot(db, Side.Hero, true, rng).Bonus != null) count++;
            Assert.That(count, Is.InRange(24500, 25500));
        }
    }
}
