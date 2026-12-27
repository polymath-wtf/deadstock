using System.Collections.Generic;
using NUnit.Framework;
using TD.Editor;
using TD.Entities;
using TD.Features;
using TD.Shared;
using UnityEditor;
using UnityEngine;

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

        static void StartWave(MatchSim m)
        {
            Send(m, Side.Hero, Command.DebugSkipPhase());
            for (int i = 0; i < 10 && m.waves.InBreak; i++) m.Tick();
            Assert.IsFalse(m.waves.InBreak);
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
        public void UnspentPicks_TakeTheSameRandomCardsForTheSameSeed()
        {
            string Given()
            {
                MatchSim m = Idle(7);
                m.Tick();
                m.heroProgress.LevelUpBy(2);
                m.hordeProgress.LevelUpBy(2);
                StartWave(m);
                Assert.AreEqual(0, m.heroProgress.Pending + m.hordeProgress.Pending);
                Assert.AreEqual(2, m.heroProgress.given.Count);
                Assert.AreEqual(2, m.hordeProgress.given.Count);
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
        }

        [Test]
        public void Winner_AlwaysTakesAPrize()
        {
            MatchSim m = Idle();
            m.Tick();
            m.combat.HurtGenerator(99999, Harm.Walking);
            m.Tick();
            Assert.AreEqual(Side.Zombie, m.result.winner);
            Assert.GreaterOrEqual(m.result.trophies.Count, 1);
            Assert.IsEmpty(m.result.rareItems, "a quick defeat gives nothing");
            Assert.AreEqual(0, m.result.wavesPassed);

            m = Idle();
            m.Tick();
            m.Finish(Side.Hero, EndReason.BossKilled);
            Assert.AreEqual(1, m.result.rareItems.Count);
            Assert.IsEmpty(m.result.trophies);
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

        [Test]
        public void DeadBossAndClearedHorde_IsAHeroWin()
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
            RunWithoutCrowd(m, db.waves.waves[4].seconds + 1);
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
