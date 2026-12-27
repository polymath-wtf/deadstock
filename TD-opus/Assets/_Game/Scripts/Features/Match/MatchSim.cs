using System;
using System.Collections.Generic;
using TD.Entities;
using TD.Shared;
using UnityEngine;

namespace TD.Features
{
    /// <summary>
    /// One match between two sides. Plain C# with a fixed tick: no scene, no physics, no graphics.
    /// Accepts commands, applies the rules and reports what happened.
    /// </summary>
    public sealed class MatchSim
    {
        public const float TickSeconds = 1f / 30f;

        public readonly GameDatabase db;
        public readonly BalanceDef balance;
        public readonly MatchConfig config;
        public readonly Rng rng;
        public readonly StoreMap map;
        public StoreGrid Grid => map.grid;

        public readonly HeroState hero = new HeroState();
        public readonly GeneratorState generator = new GeneratorState();
        public readonly CoreState core = new CoreState();
        public readonly List<ZombieState> zombies = new List<ZombieState>();
        public readonly List<TowerState> towers = new List<TowerState>();
        public readonly List<ProjectileState> projectiles = new List<ProjectileState>();

        public readonly CombatSystem combat;
        public readonly ProjectileSystem shots;
        public readonly HeroSystem heroes;
        public readonly HeroSkills heroSkills;
        public readonly InteractionSystem interaction;
        public readonly BuildingSystem building;
        public readonly TowerSystem towerSystem;
        public readonly ShelfSystem shelves;
        public readonly HordeSystem horde;
        public readonly ZombieSystem zombieSystem;
        public readonly ZombieAbilities abilities;
        public readonly PossessionSystem possession;
        public readonly WaveSystem waves;
        public readonly ClutchSystem clutches;
        public readonly BlackoutSystem blackout;
        public readonly RunProgress heroProgress;
        public readonly RunProgress hordeProgress;

        public readonly MatchResult result = new MatchResult();
        public readonly WaveLog log;
        public ISideController heroController, hordeController;

        public float Time { get; private set; }
        public int TickIndex { get; private set; }
        public bool Ended { get; private set; }
        public event Action<MatchEvent> OnEvent;

        int nextId = 1;

        public MatchSim(GameDatabase db, MatchConfig config)
        {
            this.db = db;
            this.config = config;
            balance = db.balance;
            // The map has its own stream, so changes in combat never change the store of a seed.
            map = StoreGenerator.Generate(db, config.seed);
            rng = new Rng(config.seed ^ 0x5EED);

            combat = new CombatSystem(this);
            shots = new ProjectileSystem(this);
            heroes = new HeroSystem(this);
            heroSkills = new HeroSkills(this);
            interaction = new InteractionSystem(this);
            building = new BuildingSystem(this);
            towerSystem = new TowerSystem(this);
            shelves = new ShelfSystem(this);
            horde = new HordeSystem(this);
            zombieSystem = new ZombieSystem(this);
            abilities = new ZombieAbilities(this);
            possession = new PossessionSystem(this);
            waves = new WaveSystem(this);
            log = new WaveLog(this);
            clutches = new ClutchSystem(this);
            blackout = new BlackoutSystem(this);
            heroProgress = RunProgress.ForHero(db, config.heroLoadout, config.seed);
            hordeProgress = RunProgress.ForHorde(db, config.hordeLoadout, config.seed);
            heroProgress.LevelGained += () => Emit(MatchEventType.LevelUp, heroProgress.Level, value: (int)Side.Hero);
            hordeProgress.LevelGained += () => Emit(MatchEventType.LevelUp, hordeProgress.Level, value: (int)Side.Zombie);

            generator.pos = map.generatorPos;
            generator.hp = generator.maxHp = balance.generatorHp;
            core.pos = generator.pos;
            heroes.Spawn();
            result.seed = config.seed;
        }

        public RunProgress Progress(Side side) => side == Side.Hero ? heroProgress : hordeProgress;
        public int NewId() => nextId++;

        public void Emit(MatchEventType type, int id = 0, Vector2 from = default, Vector2 to = default, float value = 0, DamageSource source = default) =>
            OnEvent?.Invoke(new MatchEvent(type, id, from, to, value, source));

        public void Tick()
        {
            if (Ended) return;
            const float dt = TickSeconds;
            if (TickIndex == 0) waves.Begin();
            TickIndex++;
            Time += dt;
            hero.prevPos = hero.pos;
            foreach (ZombieState z in zombies) z.prevPos = z.pos;
            foreach (ProjectileState p in projectiles) p.prevPos = p.pos;

            heroController?.Tick(dt);
            hordeController?.Tick(dt);

            waves.Tick(dt);
            horde.Tick(dt);
            heroes.Tick(dt);
            heroSkills.Tick(dt);
            interaction.Tick(dt);
            zombieSystem.Tick(dt);
            possession.Tick(dt);
            towerSystem.Tick(dt);
            shots.Tick(dt);
            shelves.Tick(dt);
            blackout.Tick(dt);

            zombies.RemoveAll(z => !z.Alive);
            towers.RemoveAll(t => t.hp <= 0);
            CheckEnd();
        }

        void CheckEnd()
        {
            if (Ended) return;
            if (!hero.Alive) Finish(Side.Zombie, EndReason.HeroDied);
            else if (!generator.Alive) Finish(Side.Zombie, EndReason.GeneratorDestroyed);
            else if (waves.FinalWaveSurvived) Finish(Side.Hero, EndReason.BossKilled);
        }

        public void Finish(Side winner, EndReason reason)
        {
            if (Ended) return;
            Ended = true;
            result.winner = winner;
            result.reason = reason;
            result.seconds = Time;
            result.wave = waves.WaveNumber;
            result.partsSpent = hero.partsSpent;
            result.generatorHpLeft = Mathf.Max(0, generator.hp);
            result.wavesPassed = waves.Passed;
            // Only the winner has a sure prize. The loser keeps what has really dropped.
            if (winner == Side.Hero) Drop(ItemKind.Rare, result.rareItems);
            else Drop(ItemKind.Trophy, result.trophies);
            Emit(MatchEventType.MatchEnded, (int)winner, hero.pos);
        }

        /// <summary>A random item for the workbench or the lab. The same one does not drop twice while there are others.</summary>
        void Drop(ItemKind kind, List<string> to)
        {
            List<ItemDef> items = db.Items(kind);
            List<ItemDef> fresh = items.FindAll(i => !to.Contains(i.id));
            if (items.Count > 0) to.Add(rng.Pick(fresh.Count > 0 ? fresh : items).id);
        }

        public void DropRare(Vector2 at)
        {
            if (result.rareItems.Count >= balance.rareDropsPerMatch || !rng.Chance(balance.rareChance)) return;
            Drop(ItemKind.Rare, result.rareItems);
            Emit(MatchEventType.RareFound, result.rareItems.Count - 1, at);
        }

        /// <summary>What is left of a tower that the horde has broken.</summary>
        public void DropTrophy(Vector2 at)
        {
            if (result.trophies.Count >= balance.trophyDropsPerMatch || !rng.Chance(balance.trophyChance)) return;
            Drop(ItemKind.Trophy, result.trophies);
            Emit(MatchEventType.TrophyWon, result.trophies.Count - 1, at);
        }

        public ZombieState FindZombie(int id)
        {
            foreach (ZombieState z in zombies) if (z.id == id && z.Alive) return z;
            return null;
        }

        public TowerState FindTower(int id)
        {
            foreach (TowerState t in towers) if (t.id == id && t.hp > 0) return t;
            return null;
        }

        /// <summary>Checks a command against the rules and applies it.</summary>
        public CommandResult Submit(in Command c)
        {
            if (Ended) return CommandResult.WrongPhase;
            switch (c.type)
            {
                case CommandType.PickCard: return PickCard(c.side, c.a);
                case CommandType.Ready: return waves.SetReady(c.side);
                case CommandType.DebugSkipPhase:
                case CommandType.DebugResources:
                case CommandType.DebugKillBoss: return SubmitDebug(c);
            }
            bool heroCommand = c.type <= CommandType.HeroBuild;
            if (heroCommand != (c.side == Side.Hero)) return CommandResult.WrongSide;
            switch (c.type)
            {
                case CommandType.HeroMove: hero.moveInput = Vector2.ClampMagnitude(c.Point, 1); return CommandResult.Ok;
                case CommandType.HeroAim: hero.aim = Geometry.SafeNormalize(c.Point, hero.aim); return CommandResult.Ok;
                case CommandType.HeroAttack: return heroes.Attack(c.a == 1);
                case CommandType.HeroDash: return heroes.Dash(c.Point);
                case CommandType.HeroSkill: return heroSkills.Use(c.a, c.Point);
                case CommandType.HeroBuild: return building.Build(c.a, new Vector2Int(c.b, c.c));

                case CommandType.Deploy: return horde.Deploy(c.a, c.b, (PackOrder)c.c);
                case CommandType.CancelDeploy: return horde.CancelDeploy(c.a);
                case CommandType.Order: return horde.SetOrder(c.a, (PackOrder)c.b, c.c == 1, c.Point);
                case CommandType.Possess: return possession.Possess(c.a);
                case CommandType.Release: return possession.Release();
                case CommandType.BodyMove:
                case CommandType.BodyAim:
                case CommandType.BodyAttack:
                case CommandType.BodySkill: return possession.Drive(c);
            }
            return CommandResult.Invalid;
        }

        CommandResult PickCard(Side side, int index)
        {
            if (!waves.InBreak) return CommandResult.WrongPhase;
            CommandResult r = Progress(side).Pick(index);
            if (r != CommandResult.Ok) return r;
            if (side == Side.Hero) heroes.RefreshStats();
            Emit(MatchEventType.CardPicked, index, value: (int)side);
            return r;
        }

        CommandResult SubmitDebug(in Command c)
        {
            if (!config.allowDebug) return CommandResult.NotAllowed;
            switch (c.type)
            {
                case CommandType.DebugSkipPhase: waves.SkipPhase(); break;
                case CommandType.DebugResources:
                    hero.parts += 200;
                    heroProgress.LevelUpBy(balance.cardsPerLevel);
                    hordeProgress.LevelUpBy(balance.cardsPerLevel);
                    break;
                case CommandType.DebugKillBoss:
                    ZombieState boss = waves.Boss;
                    if (boss == null) return CommandResult.Invalid;
                    combat.HurtZombie(boss, boss.hp + 1, DamageSource.Hero, boss.pos);
                    break;
            }
            return CommandResult.Ok;
        }
    }
}
