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
            for (int shift = 1; shift <= 3; shift++)
            {
                // The same steps as at the end of a match: the reward goes to the profile and to the disk, only then the buttons appear.
                var r = new MatchResult { winner = shift == 2 ? Side.Zombie : Side.Hero, partsSpent = 100 };
                r.rareItems.Add("bat");
                MetaRules.ApplyResult(db, p, Side.Hero, r);
                store.Save(p);
                p = store.Load();
                Assert.AreEqual(shift, p.Count("bat"));
            }
        }

        [Test]
        public void Defeat_KeepsRareItems()
        {
            var p = new PlayerProfile();
            var r = new MatchResult { winner = Side.Zombie, partsSpent = 200 };
            r.rareItems.Add("bat");
            MetaRules.ApplyResult(db, p, Side.Hero, r);
            int lost = p.scrap;
            Assert.AreEqual(1, p.Count("bat"));
            r.winner = Side.Hero;
            MetaRules.ApplyResult(db, p, Side.Hero, r);
            Assert.AreEqual((p.scrap - lost) * db.balance.currencyShareLose, lost, 1);
        }

        [Test]
        public void Defeat_PaysForPassedWavesOnly()
        {
            var r = new MatchResult { winner = Side.Zombie };
            MatchReward none = MetaRules.ApplyResult(db, new PlayerProfile(), Side.Hero, r);
            Assert.AreEqual(0, none.accountXp + none.currency + none.items.Count);
            r.wavesPassed = 3;
            Assert.AreEqual(15, MetaRules.ApplyResult(db, new PlayerProfile(), Side.Hero, r).accountXp);
            r.winner = Side.Hero;
            MatchReward horde = MetaRules.ApplyResult(db, new PlayerProfile(), Side.Zombie, r);
            Assert.AreEqual(db.balance.brainsWin * db.balance.currencyShareLose, horde.currency, 0.6f);
        }
    }
}
