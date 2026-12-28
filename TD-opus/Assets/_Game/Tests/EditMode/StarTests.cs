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
    /// <summary>New rules that come with stars and with the last level of passives.</summary>
    public sealed class StarTests
    {
        GameDatabase db;
        MatchSim m;
        readonly List<MatchEventType> seen = new List<MatchEventType>();

        [OneTimeSetUp]
        public void Load() => db = AssetDatabase.LoadAssetAtPath<GameDatabase>(DefaultContentBuilder.DatabasePath);

        [SetUp]
        public void Begin()
        {
            m = new MatchSim(db, new MatchConfig { seed = 1, allowDebug = true });
            seen.Clear();
            m.OnEvent += e => seen.Add(e.type);
            m.Tick();
        }

        void Level(Side side, string id, int level)
        {
            RunCard c = m.Progress(side).cards.Find(o => o.id == id);
            Assert.IsNotNull(c, id);
            c.level = level;
            m.heroes.RefreshStats();
        }

        ZombieState Put(ZombieType type, Vector2 pos, float hp = 1000)
        {
            ZombieState z = m.horde.SpawnZombie(m.horde.NewPack(type, PackOrder.Hunt), type, pos);
            z.hp = z.maxHp = hp;
            z.pos = z.prevPos = pos;
            for (int i = 0; i < z.abilityCd.Length; i++) z.abilityCd[i] = 0;
            return z;
        }

        TowerState PutTower(Vector2 pos)
        {
            m.hero.parts = 1000;
            Vector2 stand = m.hero.pos;
            for (int i = 0; i < 400; i++)
            {
                var cell = StoreGrid.CellOf(pos) + new Vector2Int(i % 7 - 3, i / 7 % 7 - 3);
                m.hero.pos = m.Grid.NearestFree(StoreGrid.Center(cell) + 1.4f * new Vector2(Mathf.Cos(i), Mathf.Sin(i)), PassMask.Free);
                if (m.building.Build(0, cell) != CommandResult.Ok) continue;
                m.hero.pos = stand;
                return m.towers[m.towers.Count - 1];
            }
            Assert.Fail("no place for a tower");
            return null;
        }

        [TestCase(ZombieType.Walking, 0, 0.4f, 0.55f, 0.65f)]
        [TestCase(ZombieType.Runner, 0, 12, 17, 22)]
        [TestCase(ZombieType.Tank, 0, 22, 32, 42)]
        [TestCase(ZombieType.Special, 0, 0.5f, 0.75f, 1f)]
        [TestCase(ZombieType.Walking, 2, 6, 9, 12)]
        [TestCase(ZombieType.Tank, 1, 17, 24, 31)]
        [TestCase(ZombieType.Special, 1, 10, 14, 18)]
        public void HordeSkill_GrowsWithCardChoices(ZombieType type, int slot, float first, float second, float third)
        {
            var config = new MatchConfig();
            config.hordeLoadout.typeCaps[(int)type] = 3;
            m = new MatchSim(db, config);
            m.Tick();
            var def = db.Zombie(type);
            if (slot != 0)
            {
                Assert.IsFalse(Put(type, m.hero.pos).learned[slot]);
                Level(Side.Zombie, def.abilities[slot].id, 1);
            }
            int star = 1;
            foreach (float power in new[] { first, second, third })
            {
                Level(Side.Zombie, def.id, star++);
                var z = Put(type, m.hero.pos);
                Assert.IsTrue(z.learned[slot]);
                Assert.AreEqual(power, z.ability[slot].power);
            }
        }

        void Act(ZombieState z, float seconds)
        {
            for (float t = 0; t < seconds; t += MatchSim.TickSeconds)
                if (z.action != ZombieAction.None) m.abilities.TickAction(z, MatchSim.TickSeconds);
        }

        void Skills(float seconds)
        {
            for (float t = 0; t < seconds; t += MatchSim.TickSeconds) m.heroSkills.Tick(MatchSim.TickSeconds);
        }

        [Test]
        public void EveryStar_SaysWhatItAdds()
        {
            foreach (SkillDef s in db.hero.skills) for (int i = 2; i <= 3; i++) Assert.IsNotEmpty(s.StarText(i), s.id);
            foreach (ZombieDef z in db.zombies)
            {
                foreach (SkillDef s in z.abilities) Assert.GreaterOrEqual(s.tunes.Length, 2, s.id);
                if (z.type == ZombieType.Boss) foreach (SkillDef s in z.abilities) for (int i = 2; i <= 3; i++) Assert.IsNotEmpty(s.StarText(i), s.id);
                else
                {
                    for (int i = 2; i <= 3; i++) Assert.IsNotEmpty(z.StarText(i), z.id);
                    for (int i = 1; i < 3; i++) Assert.IsNotEmpty(z.abilities[i].learnText, z.abilities[i].id);
                }
            }
        }

        [Test]
        public void EveryTuning_ChangesItsNumber()
        {
            var all = new List<SkillDef>(db.hero.skills);
            foreach (ZombieDef z in db.zombies) all.AddRange(z.abilities);
            foreach (SkillDef s in all)
                foreach (SkillTune t in s.tunes)
                {
                    SkillStar a = s.At(2), b = t.On(a, 1);
                    float change = Mathf.Abs(a.power - b.power) + Mathf.Abs(a.radius - b.radius) + Mathf.Abs(a.duration - b.duration) + Mathf.Abs(a.cooldown - b.cooldown) + Mathf.Abs(a.slow - b.slow);
                    Assert.Greater(change, 0.01f, s.id + " " + t.stat);
                }
        }

        [Test]
        public void Whirl_CannotBeHurt()
        {
            m.heroSkills.Use(0, m.hero.pos);
            Assert.IsFalse(m.combat.HurtHero(50, m.hero.pos, Harm.Walking));
            m.combat.PoisonHero(5, 5);
            Assert.LessOrEqual(m.hero.poisonLeft, 0);
            Skills(2.2f);
            Assert.IsTrue(m.combat.HurtHero(5, m.hero.pos, Harm.Walking));
        }

        [Test]
        public void Whirl_ThreeTuningsOfTimeAreNotEndless()
        {
            Level(Side.Hero, "whirl.Duration", 3);
            Level(Side.Hero, "whirl.Cooldown", 3);
            Assert.AreEqual(5, m.hero.skill[0].duration, 0.01f);
            m.heroSkills.Use(0, m.hero.pos);
            float cd = m.hero.skillCd[0];
            Skills(4.5f);
            Assert.AreEqual(cd, m.hero.skillCd[0], 0.2f, "it charges only after the spin");
        }

        [Test]
        public void Whirl_PullsAndThenThrowsAway()
        {
            Vector2 near = m.hero.pos + Vector2.right * (m.hero.melee.range + 1.2f);
            ZombieState z = Put(ZombieType.Walking, near);
            m.heroSkills.Use(0, m.hero.pos);
            Skills(0.1f);
            Assert.AreEqual(0, z.knock.magnitude, 0.01f, "one star does not pull");
            Skills(3);

            Level(Side.Hero, "whirl", 3);
            m.hero.skillCd[0] = 0;
            m.heroSkills.Use(0, m.hero.pos);
            Skills(0.1f);
            Assert.Less(z.knock.x, 0, "to the hero");
            z.pos = m.hero.pos + Vector2.right;
            z.knock = Vector2.zero;
            Skills(2.2f);
            Assert.IsTrue(seen.Contains(MatchEventType.WhirlFinish));
            Assert.Greater(z.knock.x, 0, "from the hero");
            Assert.IsTrue(z.Stunned);
        }

        Vector2 CartLane()
        {
            for (int x = 4; x <= 18; x++)
                for (int y = 9; y <= 11; y++)
                    m.Grid.Set(new Vector2Int(x, y), y == 10 && x < 16 ? CellType.Floor : CellType.Wall);
            return m.hero.pos = new Vector2(5.5f, 10.5f);
        }

        [Test]
        public void Cart_CollectsUntilWallAndExplodesOnce()
        {
            Vector2 p = CartLane();
            var a = Put(ZombieType.Walking, p + Vector2.right);
            var b = Put(ZombieType.Tank, p + Vector2.right * 5);
            var boss = Put(ZombieType.Boss, p + Vector2.right * 2);
            Assert.AreEqual(CommandResult.Ok, m.heroSkills.Use(1, p + Vector2.right));
            Skills(0.55f);
            Assert.Greater(a.pos.x, m.hero.pos.x);
            Assert.Greater(b.pos.x, m.hero.pos.x);
            Assert.Less(boss.pos.x, m.hero.pos.x);
            Assert.AreEqual(965, a.hp);
            Skills(1);
            m.heroSkills.Crash();
            Assert.AreEqual(1, seen.FindAll(e => e == MatchEventType.CartCrashed).Count);
            Assert.AreEqual(944, a.hp);
            Assert.AreEqual(944, b.hp);
            Assert.GreaterOrEqual(Vector2.Distance(a.pos,b.pos), a.def.radius + b.def.radius);
            Assert.AreEqual(CellType.Floor, m.Grid.At(StoreGrid.CellOf(a.pos)));
        }

        [Test]
        public void Cart_DashReleasesPossessedRunnerAndDeathClearsPassenger()
        {
            Vector2 p = CartLane();
            var a = Put(ZombieType.Runner, p + Vector2.right);
            var b = Put(ZombieType.Special, p + Vector2.right * 2);
            Assert.AreEqual(CommandResult.Ok, m.possession.Possess(a.id));
            a.action = ZombieAction.Leap;
            m.heroSkills.Use(1, p + Vector2.right);
            Skills(0.2f);
            Assert.IsTrue(a.onCart && b.onCart);
            Assert.AreEqual(ZombieAction.None, a.action);
            Assert.AreEqual(CommandResult.NotAllowed, m.possession.Drive(Command.BodyMove(Vector2.left)));
            m.combat.HurtZombie(b, 5000, DamageSource.Skill, p);
            Assert.IsFalse(b.onCart);
            Assert.AreEqual(CommandResult.Ok, m.heroes.Dash(Vector2.left));
            Assert.IsFalse(a.onCart);
            Assert.AreSame(a, m.possession.Body);
            Assert.IsTrue(a.climbing);
            Assert.AreEqual(1, seen.FindAll(e => e == MatchEventType.CartCrashed).Count);
        }

        [Test]
        public void Cart_Cleanup([Values(true,false)] bool finish)
        {
            m.waves.SkipPhase();
            m.waves.Tick(MatchSim.TickSeconds);
            Vector2 p = CartLane();
            var z = Put(ZombieType.Special, p + Vector2.right);
            m.heroSkills.Use(1, p + Vector2.right);
            Skills(0.1f);
            Assert.IsTrue(z.onCart);
            if (finish) m.Finish(Side.Zombie, EndReason.HeroDied);
            else { m.waves.SkipPhase(); m.waves.Tick(MatchSim.TickSeconds); }
            Assert.IsFalse(z.onCart || m.hero.Riding);
            Assert.IsFalse(seen.Contains(MatchEventType.CartCrashed));
        }

        [Test]
        public void Cart_SecondRideStartsEmpty()
        {
            Level(Side.Hero, "rocket_cart", 3);
            Vector2 p = CartLane();
            var a = Put(ZombieType.Walking, p + Vector2.right);
            m.heroSkills.Use(1, p + Vector2.right);
            Skills(0.2f);
            Assert.IsTrue(a.onCart);
            m.heroSkills.Crash();
            a.pos = p;
            var b = Put(ZombieType.Special, m.hero.pos + Vector2.right);
            m.heroSkills.Use(1, m.hero.pos + Vector2.right);
            Skills(0.2f);
            Assert.IsTrue(b.onCart && !a.onCart);
            Skills(1);
            Assert.IsFalse(b.onCart);
            Assert.AreEqual(2, seen.FindAll(e => e == MatchEventType.CartCrashed).Count);
        }

        [Test]
        public void Cart_LeavesFireAndRidesAgain()
        {
            Level(Side.Hero, "rocket_cart", 3);
            Assert.AreEqual(CommandResult.Ok, m.heroSkills.Use(1, m.hero.pos + Vector2.right * 5));
            Skills(1.5f);
            Assert.IsNotEmpty(m.heroSkills.fires);
            Assert.IsTrue(m.hero.SkillReady(1));
            ZombieState z = Put(ZombieType.Tank, m.heroSkills.fires[0].pos);
            Skills(1);
            Assert.Less(z.hp, z.maxHp);
            Assert.AreEqual(CommandResult.Ok, m.heroSkills.Use(1, m.hero.pos + Vector2.left * 5));
            Skills(1.5f);
            Assert.IsFalse(m.hero.SkillReady(1), "only one more ride");
        }

        [Test]
        public void Repair_HealsWithTheSecondStarAndSpeedsUpWithTheThird()
        {
            m.hero.hp = 10;
            Assert.AreEqual(CommandResult.NotAllowed, m.heroSkills.Use(2, m.hero.pos), "one star is for machines");
            Level(Side.Hero, "repair", 2);
            Assert.AreEqual(CommandResult.Ok, m.heroSkills.Use(2, m.hero.pos));
            Assert.Greater(m.hero.hp, 30);
            Assert.LessOrEqual(m.hero.overclockLeft, 0);
            Level(Side.Hero, "repair", 3);
            m.hero.skillCd[2] = 0;
            m.hero.hp = 10;
            Assert.AreEqual(CommandResult.Ok, m.heroSkills.Use(2, m.hero.pos));
            Assert.Greater(m.hero.overclockLeft, 0);
        }

        [Test]
        public void Walker_FallsOnceAndCrawls()
        {
            ZombieState plain = Put(ZombieType.Walking, m.hero.pos + Vector2.right, 10);
            m.combat.HurtZombie(plain, 100, DamageSource.Hero, m.hero.pos);
            Assert.IsFalse(plain.Alive);

            Level(Side.Zombie, "walking", 2);
            ZombieState z = Put(ZombieType.Walking, m.hero.pos + Vector2.right, 10);
            m.combat.HurtZombie(z, 100, DamageSource.Hero, m.hero.pos);
            Assert.IsTrue(z.Alive && z.crawling);
            m.combat.HurtZombie(z, 100, DamageSource.Hero, m.hero.pos);
            Assert.IsFalse(z.Alive);
            z = Put(ZombieType.Walking, m.hero.pos + Vector2.right, 10);
            m.combat.HurtZombie(z, 100, DamageSource.Shelf, m.hero.pos);
            Assert.IsFalse(z.Alive, "a shelf kills at once");
        }

        [Test]
        public void Walkers_CoverEachOtherInACrowd()
        {
            Level(Side.Zombie, "walking", 3);
            ZombieState z = Put(ZombieType.Walking, m.hero.pos);
            m.combat.HurtZombie(z, 100, DamageSource.Hero, m.hero.pos);
            Assert.AreEqual(900, z.hp, 0.1f, "alone");
            for (int i = 0; i < 3; i++) Put(ZombieType.Walking, m.hero.pos + Vector2.right * 0.3f * i);
            m.combat.HurtZombie(z, 100, DamageSource.Hero, m.hero.pos);
            Assert.AreEqual(830, z.hp, 0.1f, "in a crowd");
        }

        [Test]
        public void Runner_SlowsAndJumpsTwice()
        {
            foreach (int star in new[] { 1, 2 })
            {
                Level(Side.Zombie, "runner", star);
                m.hero.slowLeft = 0;
                ZombieState z = Put(ZombieType.Runner, m.hero.pos + Vector2.right * 2);
                Assert.AreEqual(CommandResult.Ok, m.abilities.Use(z, 0, m.hero.pos));
                Act(z, 1.5f);
                Assert.AreEqual(star >= 2, m.hero.slowLeft > 0, "star " + star);
            }
            Level(Side.Zombie, "runner", 3);
            ZombieState r = Put(ZombieType.Runner, m.hero.pos + Vector2.right * 4);
            m.abilities.Use(r, 0, r.pos + Vector2.right);
            float hp = m.hero.hp;
            for (int i = 0; i < 40 && !r.repeated; i++) m.abilities.TickAction(r, MatchSim.TickSeconds);
            Assert.AreEqual(ZombieAction.Leap, r.action, "again at once");
            Act(r, 1.5f);
            Assert.Less(m.hero.hp, hp);
            Assert.AreEqual(ZombieAction.None, r.action, "no third jump");
        }

        [Test]
        public void Tank_GoesThroughAShelfAndDarkensTowers()
        {
            foreach (int star in new[] { 1, 3 })
            {
                Begin();
                Level(Side.Zombie, "tank", star);
                bool ran = false;
                foreach (ShelfState shelf in m.map.shelves)
                {
                    if (!shelf.CanTopple) continue;
                    Vector2 side = shelf.horizontal ? Vector2.up : Vector2.right, at = StoreGrid.Center(shelf.cells[shelf.cells.Count / 2]);
                    if (m.Grid.At(StoreGrid.CellOf(at + side)) != CellType.Floor || m.Grid.At(StoreGrid.CellOf(at - side)) != CellType.Floor || m.Grid.At(StoreGrid.CellOf(at - side * 2)) != CellType.Floor) continue;
                    ZombieState z = Put(ZombieType.Tank, at + side);
                    if (m.abilities.Use(z, 0, at - side * 5) != CommandResult.Ok) continue;
                    m.hero.pos = m.map.generatorPos;
                    Act(z, 6);
                    Assert.IsTrue(shelf.toppled);
                    if (star == 1) Assert.Greater(Vector2.Dot(z.pos - at, side), 0, "one star stops at the shelf");
                    else Assert.Less(Vector2.Dot(z.pos - at, side), 0, "goes through");
                    Assert.AreEqual(star == 3 && !z.Stunned, seen.Contains(MatchEventType.Shock));
                    ran = true;
                    break;
                }
                Assert.IsTrue(ran, "no shelf to ram");
            }
        }

        [Test]
        public void Hijack_HopsAndLeavesTheTowerDark()
        {
            Level(Side.Zombie, "special", 3);
            TowerState a = PutTower(m.hero.pos), b = PutTower(m.hero.pos);
            ZombieState z = Put(ZombieType.Special, m.hero.pos);
            Assert.AreEqual(CommandResult.Ok, m.abilities.Use(z, 0, m.hero.pos));
            TowerState first = a.Hijacked ? a : b, second = a.Hijacked ? b : a;
            Act(z, z.ability[0].duration + 0.1f);
            Assert.IsFalse(first.Hijacked);
            Assert.Greater(first.offLeft, 0);
            Assert.IsTrue(second.Hijacked);
            Act(z, z.ability[0].duration);
            Assert.IsFalse(first.Hijacked || second.Hijacked, "only one hop");
        }

        [Test]
        public void Hijack_CutCableChangesNothing()
        {
            Level(Side.Zombie, "special", 3);
            TowerState a = PutTower(m.hero.pos), b = PutTower(m.hero.pos);
            ZombieState z = Put(ZombieType.Special, m.hero.pos);
            m.abilities.Use(z, 0, m.hero.pos);
            m.abilities.FreeTower(a.Hijacked ? a : b);
            Act(z, 12);
            Assert.IsFalse(a.Hijacked || b.Hijacked);
            Assert.LessOrEqual(Mathf.Max(a.offLeft, b.offLeft), 0);
        }

        [Test]
        public void Pillar_StillNeedsPowerAndCanBeHijacked()
        {
            Level(Side.Zombie, "special", 3);
            Level(Side.Zombie, "slam", 3);
            var c = m.map.pillars[0];
            m.hero.pos = m.Grid.NearestFree(StoreGrid.Center(c), PassMask.Free);
            m.hero.parts = 1000;
            Assert.AreEqual(CommandResult.Ok, m.building.Build(0, c));
            var t = m.towers[0];
            var z = Put(ZombieType.Special, m.hero.pos);
            Assert.AreEqual(CommandResult.Ok, m.abilities.Use(z, 0, t.pos));
            Assert.IsTrue(t.Hijacked);
            m.abilities.FreeTower(t);
            var emp = Put(ZombieType.Special, m.hero.pos);
            emp.learned[2] = true;
            Assert.AreEqual(CommandResult.Ok, m.abilities.Use(emp, 2, t.pos));
            Act(emp, 2);
            Assert.Greater(t.offLeft, 0);
            t.offLeft = 0;
            var boss = Put(ZombieType.Boss, m.hero.pos);
            Assert.AreEqual(CommandResult.Ok, m.abilities.Use(boss, 0, t.pos));
            Act(boss, 3);
            Assert.Greater(t.offLeft, 0);
            Assert.AreEqual(t.maxHp, t.hp);
            t.offLeft = 0;
            m.core.place = CorePlace.Ground;
            m.core.pos = Vector2.zero;
            m.towerSystem.Tick(0.1f);
            Assert.IsFalse(t.powered);
            m.core.pos = t.pos;
            m.towerSystem.Tick(0.1f);
            Assert.IsTrue(t.powered);
        }

        [Test]
        public void Slam_HasASecondWaveThatDarkens()
        {
            Level(Side.Zombie, "slam", 3);
            TowerState t = PutTower(m.hero.pos);
            ZombieState z = Put(ZombieType.Boss, m.hero.pos);
            m.abilities.Use(z, 0, m.hero.pos);
            Act(z, 3);
            Assert.AreEqual(2, seen.FindAll(e => e == MatchEventType.SkillHit).Count);
            Assert.IsTrue(t.hp <= 0 || t.offLeft > 0);
            Assert.AreEqual(ZombieAction.None, z.action);
        }

        [Test]
        public void BossCart_CarriesWalkersAndComesInAFan([Values(1, 2, 3)] int star)
        {
            Level(Side.Zombie, "cart_throw", star);
            ZombieState z = Put(ZombieType.Boss, m.hero.pos);
            Assert.AreEqual(CommandResult.Ok, m.abilities.Use(z, 1, m.hero.pos + Vector2.right * 6));
            Assert.AreEqual(star == 3 ? 3 : 1, m.projectiles.Count);
            m.hero.pos = m.map.generatorPos;
            for (int i = 0; i < 90; i++) m.shots.Tick(MatchSim.TickSeconds);
            Assert.IsEmpty(m.projectiles);
            Assert.AreEqual(star >= 2 ? 2 : 0, m.zombies.FindAll(o => o.Type == ZombieType.Walking).Count);
        }

        [Test]
        public void Devour_MakesSteadyAndRaisesTheDead()
        {
            Level(Side.Zombie, "devour", 3);
            ZombieState z = Put(ZombieType.Boss, m.hero.pos);
            Put(ZombieType.Walking, m.hero.pos + Vector2.right * 0.5f);
            m.clutches.list.Add(new ClutchState { id = m.NewId(), type = ZombieType.Runner, pos = m.hero.pos });
            z.hp = 300;
            Assert.AreEqual(CommandResult.Ok, m.abilities.Use(z, 2, m.hero.pos));
            Assert.IsTrue(z.Steady);
            Assert.IsEmpty(m.clutches.list);
            Assert.IsTrue(m.zombies.Exists(o => o.Alive && o.Type == ZombieType.Runner));
            m.combat.HurtZombie(z, 10, DamageSource.Hero, m.hero.pos + Vector2.left, 20);
            Assert.AreEqual(0, z.knock.magnitude, 0.01f);
        }

        [Test]
        public void Nerves_AndFirstAidGivePlainHealth()
        {
            float[] want = { 100, 150, 200, 300 };
            for (int i = 0; i <= 3; i++)
            {
                Level(Side.Hero, "hero_hp", i);
                Assert.AreEqual(want[i], m.hero.maxHp, 0.01f);
                Assert.AreEqual(want[i], m.hero.hp, 0.01f, "bought health is ready at once");
            }
            Level(Side.Hero, "hero_regen", 3);
            Assert.AreEqual(3, m.hero.regen, 0.01f);
        }

        [Test]
        public void HeroPerks_ComeWithTheLastLevel()
        {
            Level(Side.Hero, "hero_speed", 2);
            Assert.AreEqual(1, m.hero.dashCharges);
            Level(Side.Hero, "hero_speed", 3);
            Assert.AreEqual(CommandResult.Ok, m.heroes.Dash(Vector2.right));
            for (int i = 0; i < 12; i++) m.heroes.Tick(MatchSim.TickSeconds);
            Assert.AreEqual(CommandResult.Ok, m.heroes.Dash(Vector2.left), "the second charge");
            for (int i = 0; i < 12; i++) m.heroes.Tick(MatchSim.TickSeconds);
            Assert.AreNotEqual(CommandResult.Ok, m.heroes.Dash(Vector2.left), "both are spent");

            Level(Side.Hero, "hero_towers", 3);
            Assert.AreEqual(2, PutTower(m.hero.pos).level);

            Level(Side.Hero, "hero_cooldown", 3);
            m.hero.skillCd[1] = 10;
            m.combat.HurtZombie(Put(ZombieType.Runner, m.hero.pos, 5), 50, DamageSource.Hero, m.hero.pos);
            Assert.Less(m.hero.skillCd[1], 10);
        }

        [Test]
        public void HordePerks_ComeWithTheLastLevel()
        {
            Level(Side.Zombie, "horde_hp", 3);
            ZombieState z = Put(ZombieType.Tank, m.hero.pos);
            m.combat.HurtZombie(z, 100, DamageSource.Hero, m.hero.pos);
            Assert.AreEqual(950, z.hp, 0.1f);
            m.combat.HurtZombie(z, 100, DamageSource.Hero, m.hero.pos);
            Assert.AreEqual(850, z.hp, 0.1f);

            Level(Side.Zombie, "horde_structure", 3);
            TowerState a = PutTower(m.hero.pos), b = PutTower(m.hero.pos);
            b.pos = a.pos + Vector2.right;
            m.combat.HurtTower(a, 9999);
            Assert.AreEqual(b.maxHp * 0.75f, b.hp, 0.5f);

            m.hero.regen = 3;
            m.hero.hp = 50;
            m.hero.woundLeft = 1;
            m.heroes.Tick(0.5f);
            Assert.AreEqual(50, m.hero.hp, 0.01f, "a wound does not heal");
        }
    }
}
