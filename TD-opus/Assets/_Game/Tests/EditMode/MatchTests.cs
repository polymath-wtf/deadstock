using System.Collections.Generic;
using NUnit.Framework;
using TD.Editor;
using TD.Entities;
using TD.Features;
using TD.Shared;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace TD.Tests.EditMode
{
    public sealed class MatchTests
    {
        GameDatabase db;

        [OneTimeSetUp]
        public void Load() => db = AssetDatabase.LoadAssetAtPath<GameDatabase>(DefaultContentBuilder.DatabasePath);

        MatchSim Idle(int seed = 1, bool debug = true) => new MatchSim(db, new MatchConfig { seed = seed, allowDebug = debug });

        static void Run(MatchSim m, float seconds)
        {
            for (float t = 0; t < seconds && !m.Ended; t += MatchSim.TickSeconds) m.Tick();
        }

        /// <summary>Time goes on, but nobody except the boss lives through it.</summary>
        static void RunWithoutCrowd(MatchSim m, float seconds)
        {
            for (float t = 0; t < seconds && !m.Ended; t += MatchSim.TickSeconds)
            {
                foreach (ZombieState z in m.zombies) if (z.Type != ZombieType.Boss) z.hp = 0;
                m.Tick();
            }
        }

        static CommandResult Send(MatchSim m, Side side, Command c) => new CommandPort(m, side).Send(c);

        [Test]
        public void Pillar_BotUsesSupport()
        {
            for (int seed = 9000; seed < 9006; seed++)
                if (BalanceRunner.Play(db, seed, 100).towers.Exists(t => t.onPillar)) return;
            Assert.Fail("Bot never used a pillar");
        }

        [Test]
        public void Pillars_AccessibleAndStable()
        {
            for (int seed = 1; seed <= 100; seed++)
            {
                var map = StoreGenerator.Generate(db, seed);
                CollectionAssert.AreEqual(map.pillars, StoreGenerator.Generate(db, seed).pillars);
                float Radius(Vector2Int c) => Vector2.Distance(StoreGrid.Center(c), map.generatorPos);
                Assert.AreEqual(3, map.pillars.FindAll(c => Radius(c) >= 3.5f && Radius(c) <= 5).Count, $"seed {seed}");
                Assert.AreEqual(5, map.pillars.FindAll(c => Radius(c) >= 10).Count);
                Vector2 directions = Vector2.zero;
                foreach (var c in map.pillars)
                    if (Radius(c) <= 5) directions += (StoreGrid.Center(c) - map.generatorPos).normalized;
                Assert.Less(directions.magnitude, 1, $"Columns on one side, seed {seed}");
                var walk = new FlowField(map.grid);
                walk.Build(PathProfile.Hero, StoreGrid.CellOf(map.heroSpawn));
                Assert.AreEqual(8, map.pillars.Count, "seed " + seed);
                foreach (var c in map.pillars)
                {
                    var r = map.interior;
                    Assert.That(c.x, Is.InRange(r.xMin+2, r.xMax-3));
                    Assert.That(c.y, Is.InRange(r.yMin+2, r.yMax-3));
                    Assert.IsFalse(map.pillars.Exists(p => p != c && Vector2Int.Distance(c,p) < 4));
                    Assert.AreEqual(CellType.Wall, map.grid.At(c));
                    Assert.IsTrue(System.Array.Exists(new[] {Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right},
                        d => map.grid.At(c+d)==CellType.Floor && !float.IsInfinity(walk.Distance(c+d))), $"seed {seed} {c}");
                }
            }
        }

        [Test]
        public void Pillar_RetainsWallAndRejectsSiege()
        {
            var m = Idle();
            m.Tick();
            var c = m.map.pillars[0];
            m.hero.pos = Vector2.zero;
            Assert.AreEqual(CommandResult.NotAllowed,m.building.CanBuild(0,c));
            m.hero.pos = m.Grid.NearestFree(StoreGrid.Center(c), PassMask.Free);
            m.hero.parts = 0;
            Assert.AreEqual(CommandResult.NotEnough,m.building.CanBuild(0,c));
            m.hero.parts = 1000;
            Assert.AreEqual(CommandResult.Invalid, m.building.CanBuild(2,c));
            foreach (int i in new[]{0,1,3}) Assert.AreEqual(CommandResult.Ok, m.building.CanBuild(i,c));
            Assert.AreEqual(CommandResult.Ok, Send(m,Side.Hero,Command.HeroBuild(0,c)));
            var t = m.towers[0];
            Assert.AreEqual(1000 - t.def.cost,m.hero.parts);
            Assert.IsTrue(t.onPillar);
            Assert.IsFalse(t.OnShelf || t.InReach);
            Assert.AreEqual(CommandResult.Invalid,m.building.CanBuild(1,c));
            foreach (var type in new[]{ZombieType.Walking,ZombieType.Tank,ZombieType.Special,ZombieType.Runner,ZombieType.Boss})
            {
                var pack = m.horde.NewPack(type,PackOrder.Siege);
                m.horde.SpawnZombie(pack,type,m.map.entrances[0].spawnPos);
                m.horde.SetOrder(pack.id,PackOrder.Siege,true,t.pos);
                m.horde.Tick(1);
                Assert.AreEqual(m.generator.pos,pack.goal,type.ToString());
                Assert.IsFalse(pack.hasTarget);
                Assert.IsFalse(float.IsInfinity(pack.field.Distance(pack.members[0].pos)));
            }
            Assert.AreSame(t,m.horde.TowerNear(t.pos,2));
            foreach (var shelf in m.map.shelves)
                m.shelves.Topple(shelf,t.pos-shelf.Center);
            Assert.AreEqual(t.maxHp,t.hp);
            m.building.Remove(t);
            Assert.AreEqual(CellType.Wall,m.Grid.At(c));
            Assert.AreEqual(CommandResult.Ok,m.building.CanBuild(1,c));
        }

        [Test]
        public void Store_IsPlayableForManySeeds([NUnit.Framework.Range(1, 201, 10)] int first)
        {
            for (int seed = first; seed < first + 10; seed++)
            {
                StoreMap map = StoreGenerator.Generate(db, seed);
                Assert.AreEqual(8, map.entrances.Count, "entrances, seed " + seed);
                Assert.GreaterOrEqual(map.stashes.Count, 12, "stashes, seed " + seed);
                for (int i = 0; i < map.shelves.Count; i++)
                {
                    Assert.AreEqual(i, map.shelves[i].id, "shelf id, seed " + seed);
                    Assert.GreaterOrEqual(map.shelves[i].cells.Count, 2, "shelf cells, seed " + seed);
                    foreach (Vector2Int c in map.shelves[i].cells) Assert.AreEqual(i, map.grid.OccupantAt(c), "shelf occupant, seed " + seed);
                }

                foreach (EntranceState e in map.entrances)
                    foreach (Vector2Int c in e.cells) map.grid.Set(c, CellType.Boards, e.id);
                var toGenerator = new FlowField(map.grid);
                toGenerator.Build(PathProfile.Zombie, map.generatorCells);
                foreach (EntranceState e in map.entrances)
                    Assert.IsFalse(float.IsInfinity(toGenerator.Distance(e.spawnPos)), $"entrance {e.id} is cut off, seed {seed}");

                var toHero = new FlowField(map.grid);
                toHero.Build(PathProfile.Hero, StoreGrid.CellOf(map.heroSpawn));
                foreach (StashState s in map.stashes)
                    Assert.IsFalse(float.IsInfinity(toHero.Distance(s.pos)), $"stash {s.id} is locked away, seed {seed}");
            }
        }

        /// <summary>A narrow maze: many shelves, no dead ends, several ways to the generator, no free way around along the walls.</summary>
        [Test]
        public void Store_IsADenseMaze([NUnit.Framework.Range(1, 41, 10)] int first)
        {
            Vector2Int[] dirs = { Vector2Int.right, Vector2Int.up, Vector2Int.left, Vector2Int.down };
            for (int seed = first; seed < first + 10; seed++)
            {
                StoreMap map = StoreGenerator.Generate(db, seed);
                RectInt r = map.interior;
                bool Free(Vector2Int c) => r.Contains(c) && (map.grid.At(c) == CellType.Floor || map.grid.At(c) == CellType.Rubble);
                Assert.GreaterOrEqual(map.shelves.Count, 40, "shelves, seed " + seed);
                int dead = 0, along = 0;
                foreach (Vector2Int c in r.allPositionsWithin)
                {
                    if (!Free(c)) continue;
                    int n = 0;
                    foreach (Vector2Int d in dirs) if (Free(c + d)) n++;
                    if (n < 2) dead++;
                }
                Assert.LessOrEqual(dead, 1, "dead ends, seed " + seed);
                foreach (int y in new[] { r.y, r.yMax - 1 })
                    for (int x = r.x, run = 0; x < r.xMax; x++)
                    {
                        run = Free(new Vector2Int(x, y)) ? run + 1 : 0;
                        along = Mathf.Max(along, run);
                    }
                Assert.Less(along, 24, "a free way along the wall, seed " + seed);
                Assert.GreaterOrEqual(Routes(map, Free, dirs), 3, "ways to the generator, seed " + seed);
            }
        }

        /// <summary>Ways from the generator to the outer walls that share no cell.</summary>
        static int Routes(StoreMap map, System.Func<Vector2Int, bool> free, Vector2Int[] dirs)
        {
            RectInt r = map.interior;
            Vector2Int g = map.generatorCells[0];
            var yard = new RectInt(g.x - 2, g.y - 2, 6, 6);
            var used = new HashSet<Vector2Int>();
            for (int routes = 0; ; routes++)
            {
                var from = new Dictionary<Vector2Int, Vector2Int>();
                var queue = new Queue<Vector2Int>();
                foreach (Vector2Int c in yard.allPositionsWithin) if (free(c)) { from[c] = c; queue.Enqueue(c); }
                bool found = false;
                while (queue.Count > 0 && !found)
                {
                    Vector2Int c = queue.Dequeue();
                    if (c.x == r.x || c.y == r.y || c.x == r.xMax - 1 || c.y == r.yMax - 1)
                    {
                        found = true;
                        for (; from[c] != c; c = from[c]) used.Add(c);
                        break;
                    }
                    foreach (Vector2Int d in dirs)
                        if (free(c + d) && !used.Contains(c + d) && !from.ContainsKey(c + d)) { from[c + d] = c; queue.Enqueue(c + d); }
                }
                if (!found) return routes;
            }
        }

        [Test]
        public void SameSeed_GivesSameMatch()
        {
            MatchSim a = BalanceRunner.Play(db, 5, 60), b = BalanceRunner.Play(db, 5, 60);
            Assert.AreEqual(a.TickIndex, b.TickIndex);
            Assert.AreEqual(a.hero.pos, b.hero.pos);
            Assert.AreEqual(a.result.winner, b.result.winner);
            Assert.AreEqual(a.result.kills, b.result.kills);
        }

        [Test]
        public void WaveLog_AddsUp_AndParallelRunsAreTheSame()
        {
            var runs = new MatchSim[4];
            System.Threading.Tasks.Parallel.For(0, runs.Length, i => runs[i] = BalanceRunner.Play(db, 5 + i, 60));
            MatchSim alone = BalanceRunner.Play(db, 6, 60);
            Assert.AreEqual(alone.TickIndex, runs[1].TickIndex);
            Assert.AreEqual(alone.result.kills, runs[1].result.kills);
            foreach (MatchSim m in runs)
            {
                int kills = 0;
                foreach (WaveStats w in m.log.waves)
                {
                    kills += w.kills;
                    Assert.AreEqual(w.heroLost, Sum(w.heroBy), 0.001f);
                    Assert.AreEqual(w.generatorLost, Sum(w.generatorBy), 0.001f);
                }
                Assert.AreEqual(m.result.kills, kills);
            }
        }

        static float Sum(float[] parts)
        {
            float sum = 0;
            foreach (float p in parts) sum += p;
            return sum;
        }

        [Test]
        public void BotMatches_AlwaysFinish()
        {
            for (int seed = 100; seed < 106; seed++)
            {
                MatchSim m = BalanceRunner.Play(db, seed, 100);
                Assert.IsTrue(m.Ended, "seed " + seed);
            }
        }

        [Test]
        public void Side_CannotCommandTheOther()
        {
            MatchSim m = Idle();
            m.Tick();
            Assert.AreEqual(CommandResult.WrongSide, Send(m, Side.Zombie, Command.HeroMove(Vector2.up)));
            Assert.AreEqual(CommandResult.WrongSide, Send(m, Side.Hero, Command.Deploy(0, 0, PackOrder.Hunt)));
        }

        [Test]
        public void Upgrades_OnlyInBreaks()
        {
            MatchSim m = Idle();
            m.Tick();
            Send(m, Side.Hero, Command.DebugResources());
            // Cards are dealt by the clock of the break.
            m.Tick();
            Assert.AreEqual(RunProgress.OfferSize, m.heroProgress.offer.Count);
            Assert.AreEqual(CommandResult.Ok, Send(m, Side.Hero, Command.PickCard(0)));
            Send(m, Side.Hero, Command.DebugSkipPhase());
            Run(m, 0.2f);
            Assert.AreEqual(MatchPhase.Wave, m.waves.Phase);
            Assert.AreEqual(CommandResult.WrongPhase, Send(m, Side.Hero, Command.PickCard(0)));
        }

        static int Kinds(RunProgress p, bool passive)
        {
            int n = 0;
            foreach (RunCard c in p.offer) if (c.kind == CardKind.Passive == passive) n++;
            return n;
        }

        [Test]
        public void EveryLevel_DealsTwoSkillsAndOnePassive([Values] Side side)
        {
            for (int seed = 1; seed < 30; seed++)
            {
                RunProgress p = side == Side.Hero ? RunProgress.ForHero(db, new HeroLoadout(), seed) : RunProgress.ForHorde(db, new HordeLoadout(), seed);
                for (int i = 0; i < 3; i++) p.LevelUpBy(1);
                Assert.AreEqual(4, p.Level);
                Assert.AreEqual(3, p.Pending);
                p.Deal();
                for (int left = 3; left > 0; left--)
                {
                    Assert.AreEqual(left, p.Pending);
                    Assert.AreEqual(2, Kinds(p, false), "seed " + seed);
                    Assert.AreEqual(1, Kinds(p, true), "seed " + seed);
                    Assert.AreNotEqual(p.offer[0].Subject, p.offer[1].Subject);
                    Assert.AreEqual(CommandResult.Ok, p.Pick(seed % 3));
                }
                Assert.AreEqual(0, p.offer.Count);
            }
        }

        [Test]
        public void Bots_WaitForPendingOffersBeforeReadyOrPlanning()
        {
            var m = Idle();
            m.Tick();
            StartWave(m);
            m.waves.SkipPhase();
            m.Tick();
            Send(m, Side.Zombie, Command.ResetLayout()); // Clear the previous wave's layout.
            var hero = new HeroBot(new HeroSenses(m), new CommandPort(m, Side.Hero), 1);
            var horde = new HordeBot(new HordeSenses(m), new CommandPort(m, Side.Zombie), 2);
            hero.Tick(MatchSim.TickSeconds);
            horde.Tick(MatchSim.TickSeconds);
            Assert.IsFalse(m.waves.IsReady(Side.Hero));
            Assert.IsEmpty(m.horde.planned);
            m.heroController = hero;
            m.hordeController = horde;
            Run(m, 2.5f);
            foreach (var p in new[] { m.heroProgress, m.hordeProgress })
            {
                Assert.AreEqual(3, p.Offers);
                Assert.AreEqual(0, p.Pending);
                Assert.IsEmpty(p.given);
            }
        }

        [Test]
        public void IncreasedWeight_OffersMoreStarsAcrossSeeds([Values] Side side)
        {
            int Count(float weight)
            {
                db.balance.starWeight = weight;
                int offered = 0;
                for (int seed = 1; seed <= 4096; seed++)
                {
                    var p = side == Side.Hero
                        ? RunProgress.ForHero(db, new HeroLoadout { skillCaps = new[] { 3, 3, 3 } }, seed)
                        : RunProgress.ForHorde(db, new HordeLoadout { typeCaps = new[] { 3, 3, 3, 3 }, bossCaps = new[] { 3, 3, 3 } }, seed);
                    p.LevelUpBy(3);
                    p.Deal();
                    if (p.offer.Exists(c => c.kind == CardKind.Star)) offered++;
                }
                return offered;
            }
            float current = db.balance.starWeight;
            try { Assert.Greater(Count(current), Count(3f)); }
            finally { db.balance.starWeight = current; }
        }

        [Test]
        public void ThreePicks_PerBreakForBothSides()
        {
            MatchSim m = Idle();
            m.Tick();
            Assert.AreEqual(0, m.heroProgress.Pending + m.hordeProgress.Pending);
            for (int level = 2; level <= 5; level++)
            {
                StartWave(m);
                m.waves.SkipPhase();
                m.Tick();
                m.Tick();
                foreach (var p in new[] { m.heroProgress, m.hordeProgress })
                {
                    Assert.AreEqual(level, p.Level);
                    for (int i = 0; i < 3; i++)
                    {
                        Assert.AreEqual(3 - i, p.Pending);
                        Assert.AreEqual(3, p.offer.Count);
                        Assert.AreEqual(CommandResult.Ok, Send(m, p.side, Command.PickCard(i)));
                    }
                    Assert.AreEqual(0, p.offer.Count);
                    Assert.AreEqual(CommandResult.Invalid, Send(m, p.side, Command.PickCard(0)));
                }
            }
            StartWave(m);
            Assert.IsTrue(m.waves.Final);
            Assert.AreEqual(0, m.heroProgress.given.Count + m.hordeProgress.given.Count);
        }

        [Test]
        public void EndingDuringBreak_DiscardsRemainingCards()
        {
            MatchSim m = Idle();
            m.Tick();
            StartWave(m);
            m.waves.SkipPhase();
            m.Tick();
            m.Tick();
            Assert.IsNotEmpty(m.heroProgress.offer);
            m.Finish(Side.Zombie, EndReason.HeroDied);
            foreach (var p in new[] { m.heroProgress, m.hordeProgress })
            {
                Assert.AreEqual(0, p.Pending);
                Assert.IsEmpty(p.offer);
                Assert.IsEmpty(p.given);
            }
        }

        [Test]
        public void ExhaustedPool_RespectsCapsAndPrerequisites([Values] Side side)
        {
            var p = side == Side.Hero
                ? RunProgress.ForHero(db, new HeroLoadout { skillCaps = new[] { 1, 2, 3 } }, 17)
                : RunProgress.ForHorde(db, new HordeLoadout { typeCaps = new[] { 1, 2, 3, 1 }, bossCaps = new[] { 3, 2, 1 } }, 17);
            p.LevelUpBy(500);
            p.Deal();
            while (p.offer.Count > 0)
            {
                var subjects = new HashSet<string>();
                foreach (var c in p.offer)
                {
                    Assert.IsTrue(subjects.Add(c.Subject));
                    Assert.Less(c.level, c.max);
                    if (c.needs != null) Assert.Greater(c.needs.level, 0);
                }
                Assert.AreEqual(CommandResult.Ok, p.Pick(0));
            }
            Assert.AreEqual(0, p.Pending);
            foreach (var c in p.cards) Assert.AreEqual(c.max, c.level);
            Assert.AreEqual(1, p.Stars(side == Side.Hero ? db.hero.skills[0].id : db.zombies[0].id));
        }

        [Test]
        public void BothSides_LevelUpTogetherAfterAWave()
        {
            MatchSim m = Idle();
            m.Tick();
            for (int i = 0; i < 10 && m.waves.InBreak; i++) { Send(m, Side.Hero, Command.DebugSkipPhase()); Run(m, 0.1f); }
            int hero = m.heroProgress.Level, before = m.heroProgress.Pending;
            Assert.AreEqual(hero, m.hordeProgress.Level);
            for (int i = 0; i < 10 && !m.waves.InBreak; i++) { Send(m, Side.Hero, Command.DebugSkipPhase()); Run(m, 0.1f); }
            Assert.AreEqual(hero + 1, m.heroProgress.Level);
            Assert.AreEqual(hero + 1, m.hordeProgress.Level);
            Assert.AreEqual(before + db.balance.cardsPerLevel, m.heroProgress.Pending);
            Assert.AreEqual(m.heroProgress.Pending, m.hordeProgress.Pending);
        }

        [Test]
        public void SameSeed_DealsTheSameCards()
        {
            RunProgress a = RunProgress.ForHorde(db, new HordeLoadout(), 7), b = RunProgress.ForHorde(db, new HordeLoadout(), 7);
            foreach (RunProgress p in new[] { a, b }) { p.LevelUpBy(2); p.Deal(); }
            for (int i = 0; i < RunProgress.OfferSize; i++) Assert.AreEqual(a.offer[i].id, b.offer[i].id);
        }

        [Test]
        public void Stars_StopAtTheAccountCap()
        {
            RunProgress p = RunProgress.ForHero(db, new HeroLoadout { skillCaps = new[] { 2, 1, 1 } }, 3);
            p.LevelUpBy(200);
            p.Deal();
            while (p.offer.Count > 0) p.Pick(0);
            Assert.AreEqual(2, p.Stars("whirl"));
            Assert.AreEqual(1, p.Stars("repair"));
        }

        [Test]
        public void EveryUnit_HasThreeSkills()
        {
            Assert.AreEqual(3, db.hero.skills.Length);
            foreach (ZombieDef z in db.zombies) Assert.AreEqual(3, z.abilities.Length, z.id);
        }

        ZombieState Put(MatchSim m, ZombieType type, Vector2 pos, MutationDef mutation = null)
        {
            ZombieDef def = db.Zombie(type);
            var z = new ZombieState { id = m.NewId(), def = def, mutation = mutation, pos = pos, prevPos = pos, hp = 1000, maxHp = 1000, speed = 0, facing = Vector2.down };
            m.zombies.Add(z);
            return z;
        }

        [Test]
        public void Whirl_CutsAroundAndTearsMetal()
        {
            MatchSim m = Idle();
            m.Tick();
            ZombieState close = Put(m, ZombieType.Walking, m.hero.pos + Vector2.right * 0.8f, db.Mutation("riot_walker"));
            ZombieState far = Put(m, ZombieType.Walking, m.hero.pos + Vector2.right * (m.hero.melee.range + 3));
            Assert.AreEqual(CommandResult.Ok, m.heroSkills.Use(0, m.hero.pos));
            Assert.AreEqual(CommandResult.NotAllowed, m.heroes.Attack(false), "no swings inside a whirl");
            for (int i = 0; i < 70; i++) m.heroSkills.Tick(MatchSim.TickSeconds);
            Assert.IsFalse(m.hero.Whirling, "two seconds");
            Assert.IsTrue(close.gearLost);
            Assert.Less(close.hp, close.maxHp - 80);
            Assert.AreEqual(far.maxHp, far.hp);
        }

        TowerState PutTower(MatchSim m, int index, bool shelf)
        {
            Vector2Int cell = shelf ? m.map.shelves.Find(o => o.CanTopple).cells[0] : StoreGrid.CellOf(m.Grid.NearestFree(m.generator.pos + Vector2.right * 3, PassMask.Free));
            m.hero.parts = 1000;
            Vector2 at = StoreGrid.Center(cell);
            for (int i = 0; i < 16; i++)
            {
                float a = i / 16f * Mathf.PI * 2;
                m.hero.pos = m.Grid.NearestFree(at + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 2, PassMask.Free);
                if (m.building.CanBuild(index, cell) == CommandResult.Ok) break;
            }
            Assert.AreEqual(CommandResult.Ok, Send(m, Side.Hero, Command.HeroBuild(index, cell)));
            return m.towers[m.towers.Count - 1];
        }

        [Test]
        public void Repair_FixesTowersAndTheGenerator()
        {
            MatchSim m = Idle();
            m.Tick();
            Assert.AreEqual(CommandResult.NotAllowed, m.heroSkills.Use(2, m.hero.pos), "nothing is broken");
            TowerState t = PutTower(m, 0, false);
            t.hp = 1;
            t.offLeft = 5;
            m.generator.hp *= 0.5f;
            float before = m.generator.hp;
            Assert.AreEqual(CommandResult.Ok, m.heroSkills.Use(2, m.hero.pos));
            Assert.Greater(t.hp, t.maxHp * 0.39f);
            Assert.LessOrEqual(t.offLeft, 0);
            Assert.Greater(m.generator.hp, before);
        }

        [Test]
        public void Spikes_LieUnderFeetHurtAndWearOut()
        {
            MatchSim m = Idle();
            m.Tick();
            TowerState t = PutTower(m, 2, false);
            Assert.AreEqual(CellType.Floor, m.Grid.At(t.cell));
            Assert.IsNull(m.horde.TowerNear(t.pos, 3), "nobody can grab it");
            ZombieState z = Put(m, ZombieType.Walking, t.pos);
            m.Tick();
            Assert.Less(z.hp, z.maxHp);
            Assert.Less(t.hp, t.maxHp);
            t.hp = 0.1f;
            t.cd = 0;
            z.pos = t.pos;
            Run(m, 0.2f);
            Assert.AreEqual(0, m.towers.Count);
        }

        [Test]
        public void Tower_LearnsFromItsKills()
        {
            MatchSim m = Idle();
            m.Tick();
            TowerState t = PutTower(m, 0, false);
            for (int i = 0; i < 100 && t.level < 2; i++) m.combat.HurtZombie(Put(m, ZombieType.Walking, t.pos), 9999, DamageSource.Tower, t.pos, 0, 0, t);
            Assert.AreEqual(2, t.level);
            Assert.AreEqual(t.def.levels[1].hp, t.maxHp);
        }

        [Test]
        public void ShelfTower_IsSafeUntilTheShelfFalls()
        {
            MatchSim m = Idle(3);
            m.Tick();
            TowerState t = PutTower(m, 1, true);
            ShelfState s = m.map.shelves[t.shelfId];
            Assert.IsFalse(t.InReach);
            m.combat.HurtShelf(s, s.maxHp * 0.5f, m.hero.pos);
            Assert.IsFalse(s.toppled);
            Assert.AreEqual(t.maxHp, t.hp);
            m.combat.HurtShelf(s, s.maxHp, m.hero.pos);
            m.Tick();
            Assert.IsTrue(s.toppled);
            Assert.AreEqual(0, m.towers.Count);
        }

        [Test]
        public void Stash_OpensByItselfAndAHitTakesProgress()
        {
            MatchSim m = Idle();
            m.Tick();
            StashState s = m.map.stashes[0];
            m.hero.pos = m.Grid.NearestFree(s.pos, PassMask.Free);
            float parts = m.hero.parts;
            Run(m, s.def.holdSeconds * 0.7f);
            float progress = m.hero.interactProgress;
            Assert.Greater(progress, 0);
            m.combat.HurtHero(1, m.hero.pos + Vector2.up, Harm.Walking);
            Assert.Less(m.hero.interactProgress, progress);
            Assert.Greater(m.hero.interactProgress, 0);
            Run(m, s.def.holdSeconds + 0.5f);
            Assert.IsFalse(s.Filled);
            Assert.Greater(m.hero.parts, parts);
        }

        [Test]
        public void RocketCart_CannotBeHurtAndEndsWithABlast()
        {
            MatchSim m = Idle();
            m.Tick();
            float hp = m.hero.hp;
            Vector2 from = m.hero.pos;
            Assert.AreEqual(CommandResult.Ok, m.heroSkills.Use(1, from + Vector2.right * 5));
            Assert.IsTrue(m.hero.Riding);
            Assert.IsFalse(m.combat.HurtHero(50, from, Harm.Walking));
            bool crashed = false;
            m.OnEvent += e => crashed |= e.type == MatchEventType.CartCrashed;
            Run(m, 2);
            Assert.IsFalse(m.hero.Riding);
            Assert.IsTrue(crashed);
            Assert.AreEqual(hp, m.hero.hp);
        }

        [Test]
        public void Helmet_StopsShotsButNotBlades()
        {
            MatchSim m = Idle();
            m.Tick();
            ZombieState z = Put(m, ZombieType.Walking, m.hero.pos + Vector2.up, db.Mutation("helmet_walker"));
            m.combat.HurtZombie(z, 100, DamageSource.HeroShot, m.hero.pos);
            Assert.AreEqual(950, z.hp, 0.1f);
            m.combat.HurtZombie(z, 100, DamageSource.Hero, m.hero.pos);
            Assert.AreEqual(850, z.hp, 0.1f);
        }

        [Test]
        public void Deploy_RespectsWaveSizeAndClosedEntrances()
        {
            MatchSim m = Idle();
            m.Tick();
            Assert.AreEqual(CommandResult.NotAllowed, Send(m, Side.Zombie, Command.Deploy(0, 7, PackOrder.Hunt)));
            int ok = 0;
            for (int i = 0; i < 40; i++)
                if (Send(m, Side.Zombie, Command.Deploy(i % 4, 0, PackOrder.Siege)) == CommandResult.Ok) ok++;
            Assert.AreEqual(db.waves.waves[0].packs, ok);
        }

        [Test]
        public void Shelves_HaveOnlyLengthsWithModels()
        {
            for (int seed = 1; seed <= 40; seed++)
                foreach (ShelfState s in StoreGenerator.Generate(db, seed).shelves)
                {
                    if (s.toppled) continue;
                    int n = s.cells.Count;
                    Assert.IsTrue(s.kind == ShelfKind.Crate ? n == 2 : s.kind == ShelfKind.Counter ? n <= 3 : n <= 4, $"seed {seed}: {s.kind} of {n}");
                }
        }

        static List<EntranceState> OpenDoors(MatchSim m) => m.map.entrances.FindAll(e => e.open);

        [Test]
        public void ResetLayout_OnlyRefundsWaitingPacks()
        {
            MatchSim m = Idle();
            m.Tick();
            var h = m.horde;
            int door = OpenDoors(m)[0].id;
            var reset = Command.ResetLayout();
            Assert.AreEqual(CommandResult.WrongSide, Send(m, Side.Hero, reset));
            for (int i = 0; i < 3; i++)
                Send(m, Side.Zombie, Command.Deploy(i, door, PackOrder.Hunt));
            Send(m, Side.Zombie, Command.Ready());
            Send(m, Side.Hero, Command.Ready());
            Run(m, 0.2f);
            var first = h.packs[0];
            int remaining = first.toSpawn;
            float cd = h.DoorCooldown(door);
            Assert.AreEqual(CommandResult.Ok, Send(m, Side.Zombie, reset));
            Assert.IsEmpty(h.planned);
            Assert.AreEqual(h.Parties - 1, h.PacksLeft);
            CollectionAssert.AreEqual(new[] { 1, 0, 0, 0 }, h.cardUses);
            Assert.AreSame(first, h.packs[0]);
            Assert.IsTrue(first.members[0].Alive);
            Assert.AreEqual(remaining, first.toSpawn);
            Assert.AreEqual(cd, h.DoorCooldown(door));
            Assert.AreEqual(m.balance.reserveSeconds, h.ReserveLeft);
            Run(m, 1);
            float left = h.ReserveLeft;
            Assert.AreEqual(CommandResult.Ok, Send(m, Side.Zombie, reset));
            Assert.AreEqual(left, h.ReserveLeft);
            Send(m, Side.Hero, Command.DebugSkipPhase());
            Run(m, 0.2f);
            Assert.AreEqual(3, h.planned.Count);
            Assert.AreEqual(CommandResult.Ok, Send(m, Side.Zombie, reset));
            Assert.IsEmpty(h.planned);
            Assert.AreEqual(h.Parties, h.PacksLeft);
            StartWave(m);
            Assert.AreEqual(0, h.PacksLeft);
        }

        static void StartWave(MatchSim m)
        {
            Send(m, Side.Hero, Command.DebugSkipPhase());
            for (int i = 0; i < 10 && m.waves.InBreak; i++) m.Tick();
            Assert.IsFalse(m.waves.InBreak);
        }

        [Test]
        public void HeroHud_CountsUnclearedWavePacks()
        {
            var m = Idle();
            m.Tick();
            var root = new VisualElement();
            var hud = new TD.Presentation.TopHud(root, m, Side.Hero, null);
            var count = root.Q<Label>(className: "wave-count");
            void Check(int expected)
            {
                hud.Refresh(false);
                Assert.AreEqual(expected.ToString(), count.text);
            }
            Check(8);
            int door = OpenDoors(m)[0].id;
            int walking = System.Array.IndexOf(m.horde.Deck, ZombieType.Walking);
            for (int i = 0; i < 2; i++)
                Assert.AreEqual(CommandResult.Ok, Send(m, Side.Zombie, Command.Deploy(walking, door, PackOrder.Hunt)));
            Check(8);
            Send(m, Side.Zombie, Command.Ready());
            Send(m, Side.Hero, Command.Ready());
            Run(m, 0.2f);
            var first = m.horde.packs[0];
            Assert.Greater(first.toSpawn, 0);
            first.members[0].hp = 0;
            Check(8);
            Send(m, Side.Zombie, Command.ResetLayout());
            Check(8);
            Run(m, 3);
            Assert.AreEqual(0, first.toSpawn);
            Check(8);
            foreach (var z in first.members) z.hp = 0;
            Check(7);
            m.Tick();
            Check(7);
            m.waves.SkipPhase();
            m.Tick();
            Check(12);
        }

        [Test]
        public void Tempo_Settings()
        {
            Assert.AreEqual(1500, db.Zombie(ZombieType.Boss).maxHp);
            Assert.AreEqual(5, db.waves.partyInterval);
            Assert.AreEqual(3, db.level.nearPillars);
            CollectionAssert.AreEqual(new[]{8,12,16,20,24}, System.Array.ConvertAll(db.waves.waves, w => w.packs));
            foreach (var w in db.waves.waves)
            {
                float last = (w.packs - 1) * db.waves.partyInterval + (w.openEntrances - 1) * db.waves.doorStagger;
                int size = Mathf.RoundToInt(db.Zombie(ZombieType.Walking).packSize * w.packSizeMult);
                Assert.Less(last + size * db.waves.zombieInterval + 15, w.seconds);
            }
        }

        [Test]
        public void Tempo_SingleDoor()
        {
            var m = Idle();
            m.Tick();
            int door = OpenDoors(m)[0].id;
            for (int i = 0; i < 8; i++)
                Assert.AreEqual(CommandResult.Ok, Send(m, Side.Zombie, Command.Deploy(i%2, door, PackOrder.Hunt)));
            StartWave(m);
            for (int tick = 1; tick < 150; tick++) m.horde.Tick(MatchSim.TickSeconds);
            Assert.AreEqual(7, m.horde.planned.Count);
            m.horde.Tick(MatchSim.TickSeconds);
            Assert.AreEqual(6, m.horde.planned.Count);
            RunWithoutCrowd(m, 35);
            Assert.IsFalse(m.Ended);
            Assert.AreEqual(8, m.log.waves[0].started);
            Assert.AreEqual(m.log.waves[0].scheduled, m.log.waves[0].released);
            Assert.AreEqual(MatchPhase.Break, m.waves.Phase);
            Assert.AreEqual(8, m.horde.planned.Count, "Next wave copies the original layout");
        }

        [Test]
        public void Doors_LetTheirLinesInTogetherAndOneByOne()
        {
            MatchSim m = Idle();
            m.Tick();
            List<EntranceState> open = OpenDoors(m);
            Assert.GreaterOrEqual(open.Count, 2);
            for (int i = 0; i < 2; i++)
                for (int door = 0; door < 2; door++)
                    Assert.AreEqual(CommandResult.Ok, Send(m, Side.Zombie, Command.Deploy(i, open[door].id, PackOrder.Siege)));
            StartWave(m);
            Run(m, 0.2f);
            int waiting = m.horde.planned.Count;
            Assert.Greater(waiting, 0);
            Assert.AreEqual(2, m.horde.packs.Count);
            Assert.AreNotEqual(m.horde.packs[0].entranceId, m.horde.packs[1].entranceId);
            Run(m, m.horde.DoorInterval);
            Assert.AreEqual(waiting - 2, m.horde.planned.Count, "each door lets one more party in");
        }

        [Test]
        public void Reserve_SharesTheDoorsWhenTheBreakIsOver()
        {
            MatchSim m = Idle();
            m.Tick();
            int parties = m.horde.Parties, doors = OpenDoors(m).Count;
            Send(m, Side.Zombie, Command.Deploy(0, OpenDoors(m)[0].id, PackOrder.Hunt));
            StartWave(m);
            Assert.AreEqual(0, m.horde.PacksLeft);
            var lines = new int[m.map.entrances.Count];
            foreach (PlannedPack p in m.horde.planned) lines[p.entranceId]++;
            foreach (PackState p in m.horde.packs) lines[p.entranceId]++;
            int sum = 0;
            foreach (EntranceState e in OpenDoors(m))
            {
                sum += lines[e.id];
                Assert.LessOrEqual(Mathf.Abs(lines[e.id] - parties / (float)doors), 1, "door " + e.id);
            }
            Assert.AreEqual(parties, sum);
        }

        [Test]
        public void Reserve_WaitsForTheCommanderWhoStartedTheWave()
        {
            MatchSim m = Idle();
            m.Tick();
            int left = m.horde.PacksLeft;
            Send(m, Side.Zombie, Command.Ready());
            Send(m, Side.Hero, Command.Ready());
            Run(m, 10);
            Assert.AreEqual(left, m.horde.PacksLeft);
            Send(m, Side.Zombie, Command.Deploy(0, OpenDoors(m)[0].id, PackOrder.Hunt));
            Run(m, 10);
            Assert.AreEqual(left - 1, m.horde.PacksLeft, "an action winds the clock up again");
            Run(m, 6);
            Assert.AreEqual(0, m.horde.PacksLeft);
        }

        [Test]
        public void Layout_CarriesOverToTheNextWave()
        {
            MatchSim m = Idle();
            m.Tick();
            int door = OpenDoors(m)[1].id;
            Send(m, Side.Zombie, Command.Deploy(2, door, PackOrder.Hunt));
            Send(m, Side.Zombie, Command.Deploy(1, door, PackOrder.Siege));
            Send(m, Side.Zombie, Command.Ready());
            Send(m, Side.Hero, Command.Ready());
            Run(m, 1);
            Send(m, Side.Hero, Command.DebugSkipPhase());
            Run(m, 0.2f);
            Assert.IsTrue(m.waves.InBreak);
            Assert.AreEqual(2, m.horde.planned.Count);
            Assert.AreEqual((2, door, PackOrder.Hunt), (m.horde.planned[0].card, m.horde.planned[0].entranceId, m.horde.planned[0].order));
            Assert.AreEqual((1, door, PackOrder.Siege), (m.horde.planned[1].card, m.horde.planned[1].entranceId, m.horde.planned[1].order));
            Assert.AreEqual(m.horde.Parties - 2, m.horde.PacksLeft);
        }

        [Test]
        public void UnspentPicks_TakeTheSameRandomCardsForTheSameSeed([Values] bool ready)
        {
            string Given()
            {
                MatchSim m = Idle(7);
                m.Tick();
                StartWave(m);
                m.waves.SkipPhase();
                m.Tick();
                m.Tick();
                Assert.AreEqual(CommandResult.Ok, Send(m, Side.Hero, Command.PickCard(1)));
                if (ready)
                {
                    Send(m, Side.Hero, Command.Ready());
                    Send(m, Side.Zombie, Command.Ready());
                }
                else m.waves.SkipPhase();
                m.Tick();
                Assert.IsFalse(m.waves.InBreak);
                Assert.AreEqual(0, m.heroProgress.Pending + m.hordeProgress.Pending);
                Assert.AreEqual(2, m.heroProgress.given.Count);
                Assert.AreEqual(3, m.hordeProgress.given.Count);
                return string.Join(",", m.heroProgress.given.ConvertAll(c => c.id)) + "|" + string.Join(",", m.hordeProgress.given.ConvertAll(c => c.id));
            }
            Assert.AreEqual(Given(), Given());
        }

        [Test]
        public void Party_CanBeCalledBackDuringTheWave()
        {
            MatchSim m = Idle();
            m.Tick();
            int door = OpenDoors(m)[0].id, left = m.horde.PacksLeft;
            Send(m, Side.Zombie, Command.Deploy(0, door, PackOrder.Siege));
            Send(m, Side.Zombie, Command.Deploy(1, door, PackOrder.Siege));
            Send(m, Side.Zombie, Command.Ready());
            StartWave(m);
            Run(m, 0.2f);
            Assert.AreEqual(1, m.horde.planned.Count);
            Assert.AreEqual(left - 2, m.horde.PacksLeft);
            Assert.AreEqual(CommandResult.Ok, m.horde.CancelDeploy(0));
            Assert.AreEqual(left - 1, m.horde.PacksLeft);
            Assert.AreEqual(CommandResult.Invalid, m.horde.CancelDeploy(0));
        }

        [Test]
        public void Reinforcement_AddsAPartyToTheWave()
        {
            MatchSim m = Idle();
            m.Tick();
            int parties = m.horde.Parties;
            RunProgress p = m.hordeProgress;
            p.LevelUpBy(300);
            p.Deal();
            for (int guard = 0; guard < 300 && p.offer.Count > 0 && m.horde.Parties == parties; guard++)
            {
                int i = p.offer.FindIndex(c => c.kind == CardKind.Passive && c.passive.stat == StatKind.Parties);
                p.Pick(Mathf.Max(0, i));
            }
            Assert.AreEqual(parties + 1, m.horde.Parties);
            Assert.AreEqual(parties + 1, m.horde.WavePacksRemaining);
        }

        [TestCase(false, true)]
        [TestCase(true, false)]
        [TestCase(true, true)]
        public void HordeBonus_DependsOnHeroAtEndOfTick(bool heroDead, bool generatorDead)
        {
            MatchSim m = Idle();
            m.Tick();
            if (generatorDead) m.combat.HurtGenerator(99999, Harm.Walking);
            if (heroDead) m.hero.hp = 0;
            m.Tick();
            Assert.AreEqual(Side.Zombie, m.result.winner);
            var loot = m.result.Loot;
            Assert.AreEqual(heroDead, loot.BonusEligible);
            if (!heroDead) Assert.IsNull(loot.Bonus);
            var reward = MetaRules.ApplyResult(db, new PlayerProfile(), Side.Zombie, m.result);
            Assert.AreEqual(loot.Bonus == null ? 1 : 2, reward.items.Count);
            Assert.AreEqual(ItemKind.Trophy, db.Item(loot.Guaranteed).kind);
            Assert.AreEqual(0, m.result.wavesPassed);
            m.Finish(Side.Hero, EndReason.BossKilled);
            Assert.AreSame(loot, m.result.Loot);
        }

        [Test]
        public void Combat_CountsKillsAndTowerLossWithoutItems()
        {
            var m = Idle();
            m.Tick();
            m.hero.parts = 1000;
            for (int i = -2; i <= 2 && m.towers.Count == 0; i++)
                for (int j = -2; j <= 2 && m.towers.Count == 0; j++)
                    m.building.Build(0, StoreGrid.CellOf(m.hero.pos) + new Vector2Int(i, j));
            var tower = m.towers[0];
            var z = m.horde.SpawnZombie(m.horde.NewPack(ZombieType.Walking, PackOrder.Hunt), ZombieType.Walking, m.hero.pos);
            m.combat.HurtZombie(z, 99999, DamageSource.Tower, tower.pos, tower: tower);
            Assert.AreEqual(1, m.result.kills);
            Assert.Greater(tower.xp, 0);
            m.combat.HurtTower(tower, 99999);
            Assert.AreEqual(1, m.log.Now.towersLost);
            Assert.IsNull(m.result.Loot);
        }

        [TestCase(0.2f, 0.55f)]
        [TestCase(0.9f, 1f)]
        public void Break_HealsOnlyHeroOnce(float before, float after)
        {
            var m = Idle();
            m.Tick();
            StartWave(m);
            m.hero.hp = before * m.hero.maxHp;
            float generator = m.generator.hp = m.generator.maxHp / 2;
            m.waves.SkipPhase();
            m.Tick();
            m.Tick();
            Assert.AreEqual(after * m.hero.maxHp, m.hero.hp, 0.001f);
            Assert.AreEqual(generator, m.generator.hp);
        }

        [Test]
        public void Zombies_UseTheirSkillsByThemselves()
        {
            MatchSim m = Idle();
            m.Tick();
            StartWave(m);
            // A free place in sight of the hero, far enough for a jump, with a tower to steal.
            Vector2 place = m.hero.pos;
            for (int i = 0; i < 64; i++)
            {
                Vector2 p = m.hero.pos + 3.5f * new Vector2(Mathf.Cos(i * 0.1f), Mathf.Sin(i * 0.1f));
                if (m.Grid.At(StoreGrid.CellOf(p)) == CellType.Floor && m.Grid.HasSight(p, m.hero.pos)) { place = p; break; }
            }
            Assert.AreNotEqual(m.hero.pos, place);
            m.hero.parts = 1000;
            for (int i = -2; i <= 2 && m.towers.Count == 0; i++)
                for (int j = -2; j <= 2 && m.towers.Count == 0; j++)
                    Send(m, Side.Hero, Command.HeroBuild(0, StoreGrid.CellOf(m.hero.pos) + new Vector2Int(i, j)));
            Assert.AreEqual(1, m.towers.Count);
            foreach (ZombieType type in m.config.hordeLoadout.deck)
            {
                PackState p = m.horde.NewPack(type, PackOrder.Hunt);
                ZombieState z = m.horde.SpawnZombie(p, type, place);
                z.abilityCd[0] = 0;
                bool used = false;
                for (int i = 0; i < 30 * 20 && !used; i++)
                {
                    m.hero.hp = m.hero.maxHp;
                    float cd = z.abilityCd[0];
                    m.Tick();
                    used = z.abilityCd[0] > cd;
                }
                Assert.IsTrue(used, type + " never used the first skill");
            }
        }

        [Test]
        public void IdleHero_LosesToASiege()
        {
            MatchSim m = Idle();
            m.hordeController = new HordeBot(new HordeSenses(m), new CommandPort(m, Side.Zombie), 1);
            Run(m, 1200);
            Assert.IsTrue(m.Ended);
            Assert.AreEqual(Side.Zombie, m.result.winner);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void DeadBoss_RequiresSurvivalForHeroLoot(bool die)
        {
            MatchSim m = Idle();
            m.Tick();
            for (int i = 0; i < 20 && !(m.waves.Final && !m.waves.InBreak); i++)
            {
                Send(m, Side.Hero, Command.DebugSkipPhase());
                Run(m, 0.1f);
            }
            RunWithoutCrowd(m, 5);
            Assert.IsNotNull(m.waves.Boss, "boss did not come");
            Send(m, Side.Hero, Command.DebugKillBoss());
            Assert.IsTrue(m.waves.BossDead);
            Assert.IsNull(m.result.Loot);
            if (die) m.hero.hp = 0;
            RunWithoutCrowd(m, db.waves.waves[4].seconds + 1);
            var reward = MetaRules.ApplyResult(db, new PlayerProfile(), Side.Hero, m.result);
            if (die)
            {
                Assert.IsEmpty(reward.items);
                Assert.AreEqual(25, reward.accountXp);
                return;
            }
            Assert.IsTrue(m.result.Loot.BonusEligible);
            Assert.AreEqual(m.result.Loot.Bonus == null ? 1 : 2, reward.items.Count);
            Assert.AreEqual(ItemKind.Rare, db.Item(reward.items[0]).kind);
            Assert.AreEqual(Side.Hero, m.result.winner);
            Assert.AreEqual(EndReason.BossKilled, m.result.reason);
        }

        [Test]
        public void Blackout_CoreGoesHomeAndLightsReturn()
        {
            MatchSim m = Idle();
            m.Tick();
            for (int i = 0; i < 20 && !(m.waves.Final && !m.waves.InBreak); i++)
            {
                Send(m, Side.Hero, Command.DebugSkipPhase());
                Run(m, 0.1f);
            }
            RunWithoutCrowd(m, 4);
            m.waves.Boss.hp = m.waves.Boss.maxHp * 0.5f;
            RunWithoutCrowd(m, 0.1f);
            Assert.AreEqual(CorePlace.Ground, m.core.place);
            m.hero.pos = m.core.pos;
            RunWithoutCrowd(m, 0.5f);
            Assert.IsTrue(m.hero.carriesCore);
            m.hero.pos = m.Grid.NearestFree(m.generator.pos, PassMask.Free);
            RunWithoutCrowd(m, db.balance.coreInsertSeconds + 0.3f);
            Assert.IsFalse(m.core.Out);
        }

        [Test]
        public void ToppledShelf_CrushesAndLeavesAPile()
        {
            MatchSim m = Idle(3);
            m.Tick();
            ShelfState s = m.map.shelves.Find(o => o.CanTopple);
            m.shelves.Topple(s, s.horizontal ? Vector2.up : Vector2.right);
            Assert.IsTrue(s.toppled);
            foreach (Vector2Int c in s.cells) Assert.AreEqual(CellType.Rubble, m.Grid.At(c));
        }

        [Test]
        public void EveryTowerButSpikes_StandsOnAShelf()
        {
            MatchSim m = Idle(3);
            m.Tick();
            ShelfState s = m.map.shelves.Find(o => o.CanTopple);
            m.hero.pos = m.Grid.NearestFree(s.Center, PassMask.Free);
            Assert.AreEqual(CommandResult.Ok, Send(m, Side.Hero, Command.HeroBuild(0, s.cells[0])));
            Assert.IsTrue(m.towers[0].OnShelf);
            Assert.AreEqual(CommandResult.Invalid, m.building.CanBuild(2, s.cells[1]), "spikes are floor only");
            m.hero.parts = 1000;
            Assert.AreEqual(CommandResult.Ok, m.building.CanBuild(1, s.cells[1]));
            Assert.AreEqual(CommandResult.Ok, m.building.CanBuild(3, s.cells[1]));
            m.shelves.Topple(s, Vector2.one);
            m.Tick();
            Assert.AreEqual(0, m.towers.Count, "the tower falls with its shelf");
        }

        [Test]
        public void PossessedDeath_ReturnsWithCooldown()
        {
            MatchSim m = Idle();
            m.Tick();
            PackState p = m.horde.NewPack(ZombieType.Walking, PackOrder.Siege);
            ZombieState z = m.horde.SpawnZombie(p, ZombieType.Walking, m.map.entrances[0].spawnPos);
            Assert.AreEqual(CommandResult.Ok, Send(m, Side.Zombie, Command.Possess(z.id)));
            m.combat.HurtZombie(z, 9999, DamageSource.Hero, z.pos);
            m.Tick();
            Assert.IsNull(m.possession.Body);
            Assert.Greater(m.possession.Cooldown, 0);
        }
    }
}
