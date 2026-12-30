using System;
using System.Collections.Generic;
using TD.Entities;
using TD.Features;
using TD.Shared;
using UnityEngine;

namespace TD.Editor.Cinematic
{
    /// <summary>
    /// Staged fights for the live part of the trailer. Only the start is arranged: who stands where, with what health and stars.
    /// After that both sides send the same commands as players do, so everything on the screen follows the rules of the game.
    /// </summary>
    public static class GameplayStage
    {
        sealed class Script : ISideController
        {
            public Action<float> act;
            public float time;

            public void Tick(float dt)
            {
                act?.Invoke(time);
                time += dt;
            }
        }

        static MatchSim m;
        static CommandPort hero, horde;
        static Script heroScript, hordeScript;
        static float swungAt;
        static int swings;
        static bool soft;
        static Vector2 walk;

        /// <summary>Where the camera glides when the hero is not the main thing any more. Null: it follows the hero.</summary>
        public static Vector2? Eye { get; private set; }

        /// <summary>Nobody acts while the waves before the needed one are skipped.</summary>
        public static void Open(MatchSim sim)
        {
            m = sim;
            hero = new CommandPort(m, Side.Hero);
            horde = new CommandPort(m, Side.Zombie);
            m.heroController = heroScript = new Script();
            m.hordeController = hordeScript = new Script();
            swungAt = -10;
            swings = 0;
            soft = false;
            Eye = null;
        }

        /// <summary>Goes to the wave. Returns true when the picture can be arranged.</summary>
        public static bool Skip(int wave, float from)
        {
            Star(m.heroProgress, "whirl", 3);
            Star(m.heroProgress, "rocket_cart", 2);
            Star(m.hordeProgress, "slam", 2);
            Star(m.hordeProgress, "cart_throw", 2);
            Star(m.hordeProgress, "devour", 2);
            if (m.waves.WaveNumber < wave || m.waves.InBreak) { m.waves.SkipPhase(); return false; }
            return m.waves.WaveTime >= from;
        }

        static void Star(RunProgress p, string id, int level)
        {
            RunCard card = p.cards.Find(c => c.id == id && c.kind == CardKind.Star);
            if (card != null) card.level = level;
        }

        public static void Set(string scene)
        {
            ZombieState boss = m.waves.Boss;
            PackState bossPack = boss == null ? null : m.horde.Pack(boss.packId);
            float bossHp = boss?.hp ?? 0;
            m.horde.planned.Clear();
            m.horde.Vanish();
            if (boss != null) { boss.hp = bossHp; m.horde.packs.Add(bossPack); }
            // Somebody is always behind the door, so the wave does not end with the last zombie of the scene.
            PackState late = m.horde.NewPack(ZombieType.Walking, PackOrder.Hunt);
            late.toSpawn = 1;
            late.spawnCd = 1000;
            // The scenes are about the fight: boxes are empty already and the limit of sprouts is used up far away, so no work stops the hero.
            foreach (StashState stash in m.map.stashes) stash.parts = 0;
            for (int i = 0; i < 40; i++) m.clutches.list.Add(new ClutchState { id = m.NewId(), pos = new Vector2(-60, -60) });
            m.heroes.RefreshStats();
            m.hero.hp = m.hero.maxHp;
            for (int i = 0; i < m.hero.skillCd.Length; i++) m.hero.skillCd[i] = 0;
            heroScript.time = hordeScript.time = 0;
            switch (scene)
            {
                case "katana": Katana(); break;
                case "cart": Cart(); break;
                case "defence": Defence(); break;
                case "boss": Boss(boss); break;
                default: Debug.LogError("Нет такой сцены: " + scene); break;
            }
        }

        // ---- Scenes

        // A run at the crowd with a shot, two cuts, a dash through the middle, a cut from behind and the whirl through the rest.
        static void Katana()
        {
            Hero(33.6f, 23, Vector2.left);
            Crowd(ZombieType.Walking, PackOrder.Hunt, 5, 28.4f, 22.2f, 30, 24.8f, 26);
            Crowd(ZombieType.Walking, PackOrder.Hunt, 9, 25, 21.8f, 28, 25.4f, 80);
            // The late ones meet the end of the whirl.
            Crowd(ZombieType.Walking, PackOrder.Hunt, 6, 21, 22, 23.8f, 24, 170);
            foreach (ZombieState z in m.zombies) z.attackCd = 1.3f;
            bool dashed = false;
            heroScript.act = t =>
            {
                ZombieState z = Near();
                Vector2 to = Center(5) - m.hero.pos;
                if (m.hero.Whirling) { Go(to.magnitude > 0.5f ? to : Vector2.left); return; }
                if (swings == 0 && Shoot(3, 9)) return;
                if (swings >= 2 && !dashed && t > swungAt + 0.2f) { dashed = hero.Send(Command.HeroDash(to)) == CommandResult.Ok; return; }
                if (swings >= 3 && m.hero.skillCd[0] <= 0 && t > swungAt + 0.25f) { hero.Send(Command.HeroSkill(0, m.hero.pos + to)); return; }
                Dance(z, Vector2.left);
                Cut(z, 1.9f);
            };
        }

        // Runners jump at the running hero and fall under the blade, the crowd behind them meets the cart. It stops in a row of fridges, and eight of them fall like dominoes.
        static void Cart()
        {
            Vector2 fridge = new Vector2(21, 5.6f);
            Hero(31, 7.8f, Vector2.left);
            for (int i = 0; i < 3; i++)
            {
                ZombieState r = Zombie(Pack(ZombieType.Runner, PackOrder.Hunt), ZombieType.Runner, 26.6f - 0.8f * i, i == 1 ? 7.5f : 8.1f, 24);
                r.abilityCd[0] = 0.15f + 0.45f * i;
            }
            Crowd(ZombieType.Walking, PackOrder.Hunt, 17, 20.8f, 5.6f, 24.2f, 8.7f, 60);
            float power = m.hero.skill[1].power;
            foreach (ZombieState z in m.zombies) if (z.Alive && z.Type == ZombieType.Walking) z.hp = z.maxHp = power * 1.25f;
            bool gone = false;
            heroScript.act = t =>
            {
                // Past the pillar along the aisle, then a turn into the fridges.
                if (m.hero.Riding) { Go(m.hero.pos.x > 25 ? new Vector2(-1, 7.9f - m.hero.pos.y) : fridge - m.hero.pos); return; }
                ZombieState runner = Near(ZombieType.Runner);
                float line = 8 - m.hero.pos.y;
                if (!gone && (runner == null || t > 2.4f) && t > swungAt + 0.2f)
                {
                    // Runs on to the line of the cart, never stands.
                    Go(new Vector2(-0.7f, line * 4));
                    if (Mathf.Abs(line) < 0.2f || t > 2.8f) gone = hero.Send(Command.HeroSkill(1, m.hero.pos + Vector2.left * 8)) == CommandResult.Ok;
                    return;
                }
                if (!gone)
                {
                    Go(new Vector2(runner != null && Gap(runner) < 1.2f ? 0.5f : -0.8f, line * 1.5f + 0.5f * Mathf.Sin(t * 7)));
                    Cut(runner, 1.9f);
                    return;
                }
                Eye = new Vector2(16.5f, 7);
                ZombieState z = Near();
                Dance(z, Vector2.left);
                if (!Cut(z, 1.9f)) Shoot(2.5f, 8);
            };
        }

        // Towers around the generator, crowds from three sides, the hero runs between them.
        static void Defence()
        {
            m.hero.parts = 5000;
            foreach (TowerState t in m.towers.ToArray()) m.building.Remove(t);
            Tower(0, 16, 17, 3);
            Tower(0, 21, 14, 3);
            Tower(1, 21, 17, 3);
            Tower(1, 16, 14, 2);
            Tower(3, 18, 18, 2);
            Tower(3, 20, 12, 2);
            Tower(2, 19, 20, 3);
            Tower(2, 14, 12, 3);
            Tower(2, 14, 13, 3);
            m.hero.parts = 45;
            Hero(17.4f, 13.4f, Vector2.right);
            m.generator.hp = m.generator.maxHp * 0.86f;
            Crowd(ZombieType.Walking, PackOrder.Siege, 16, 7, 12.2f, 13.4f, 13.8f, 90);
            Crowd(ZombieType.Walking, PackOrder.Siege, 12, 18.2f, 20.4f, 19.8f, 25.5f, 120);
            Crowd(ZombieType.Walking, PackOrder.Siege, 10, 22.6f, 15.1f, 26.6f, 17.4f, 120);
            Crowd(ZombieType.Runner, PackOrder.Hunt, 3, 20.6f, 12.6f, 22.6f, 13.6f, 28);
            Crowd(ZombieType.Tank, PackOrder.Siege, 1, 9.5f, 12.8f, 9.6f, 13, 420);
            soft = true;
            walk = Vector2.zero;
            bool back = false;
            heroScript.act = t =>
            {
                Vector2 west = new Vector2(15.4f, 13.2f), to = west - m.hero.pos;
                ZombieState z = Near();
                if (m.hero.Whirling) { Go(Center(4) - m.hero.pos); return; }
                if (!back)
                {
                    // First the runners on the right.
                    ZombieState runner = Near(ZombieType.Runner);
                    if (runner != null && t < 1.8f) { Dance(runner, Vector2.right); if (!Cut(runner, 1.9f) && swings == 0) Shoot(2, 7); return; }
                    if (t < swungAt + 0.2f) { Go(to); return; }
                    back = hero.Send(Command.HeroDash(to)) == CommandResult.Ok;
                    return;
                }
                // Then through the generator yard into the crowd on the left.
                if (z != null && Gap(z) < 2.2f && swings >= 3 && t > 2.6f && m.hero.skillCd[0] <= 0 && t > swungAt + 0.25f) { hero.Send(Command.HeroSkill(0, z.pos)); return; }
                if (to.magnitude > 1.6f && (z == null || Gap(z) > 1.9f)) { Go(to); Shoot(2.5f, 8); return; }
                Dance(z, to);
                if (!Cut(z, 1.9f)) Shoot(2.5f, 8);
            };
        }

        // The Director: a cart at the hero, claws, the double blow at the floor, a meal and claws again.
        static void Boss(ZombieState boss)
        {
            if (boss == null) { Debug.LogError("Директор ещё не пришёл"); return; }
            Hero(32.2f, 20.6f, Vector2.left);
            Put(boss, 28.4f, 22.4f);
            m.hero.hp = m.hero.maxHp = 340;
            boss.facing = (m.hero.pos - boss.pos).normalized;
            for (int i = 0; i < 3; i++) boss.abilityCd[i] = 0;
            Crowd(ZombieType.Walking, PackOrder.Hunt, 5, 26.6f, 23.2f, 29.4f, 25.2f, 70);
            horde.Send(Command.Possess(boss.id));
            float slamAt = -1, ateAt = -1;
            hordeScript.act = t =>
            {
                Vector2 to = m.hero.pos - boss.pos;
                horde.Send(Command.BodyAim(to.normalized));
                bool busy = boss.action != ZombieAction.None || boss.windupLeft > 0;
                horde.Send(Command.BodyMove(t < 0.9f || to.magnitude < 1.3f || busy ? Vector2.zero : to.normalized));
                if (t < 0.5f || busy) return;
                if (boss.abilityCd[1] <= 0 && ateAt < 0) { horde.Send(Command.BodySkill(1, m.hero.pos)); return; }
                if (slamAt < 0)
                {
                    if (to.magnitude < 2.4f && t > 1.8f && horde.Send(Command.BodySkill(0, m.hero.pos)) == CommandResult.Ok) slamAt = t;
                    return;
                }
                if (ateAt < 0)
                {
                    if (t > slamAt + 1.5f && horde.Send(Command.BodySkill(2, boss.pos)) == CommandResult.Ok) ateAt = t;
                    return;
                }
                if (t > ateAt + 0.5f && to.magnitude < 2) horde.Send(Command.BodyAttack());
            };
            heroScript.act = t =>
            {
                Vector2 from = m.hero.pos - boss.pos;
                float d = from.magnitude;
                hero.Send(Command.HeroAim(-from.normalized));
                // The fight stays in the middle of the hall, away from the walls.
                Vector2 side = new Vector2(-from.y, from.x).normalized, home = new Vector2(30.4f, 20.8f) - m.hero.pos;
                if (Vector2.Dot(side, home) < 0) side = -side;
                bool danger = boss.action == ZombieAction.SlamWindup || boss.action == ZombieAction.SlamEcho;
                if (danger && boss.actionLeft < 0.22f && d < 4) hero.Send(Command.HeroDash((from.normalized + side * 0.5f).normalized));
                hero.Send(Command.HeroMove(danger ? from.normalized : d > 6 ? -from.normalized * 0.5f : d < 1.5f ? side * 0.7f : side * 0.45f - from.normalized * (d > 2 && t > 1.6f ? 0.5f : 0) + Vector2.ClampMagnitude(home * 0.4f, 0.7f)));
                if (t < 0.25f) return;
                if (d < 2.5f) { if (hero.Send(Command.HeroAttack(false)) == CommandResult.Ok) swungAt = t; }
                else if (t > swungAt + 0.4f) hero.Send(Command.HeroAttack(true));
            };
        }

        // ---- Tools

        static void Hero(float x, float y, Vector2 aim)
        {
            HeroState h = m.hero;
            h.pos = h.prevPos = new Vector2(x, y);
            h.moveInput = h.knock = Vector2.zero;
            h.aim = aim;
        }

        static void Put(ZombieState z, float x, float y) => z.pos = z.prevPos = new Vector2(x, y);

        static PackState Pack(ZombieType type, PackOrder order) => m.horde.NewPack(type, order);

        static ZombieState Zombie(PackState pack, ZombieType type, float x, float y, float hp)
        {
            ZombieState z = m.horde.SpawnZombie(pack, type, m.Grid.NearestFree(new Vector2(x, y), PassMask.Zombie));
            z.star = 1;
            z.hp = z.maxHp = hp;
            z.facing = (m.hero.pos - z.pos).normalized;
            for (int i = 0; i < z.learned.Length; i++) z.learned[i] = i == 0;
            // Shields and grabs would only stop the fight that is shown here.
            z.abilityCd[0] = type == ZombieType.Walking ? 60 : 1;
            return z;
        }

        /// <summary>A loose crowd in a rectangle, nobody stands inside another.</summary>
        static void Crowd(ZombieType type, PackOrder order, int count, float x0, float y0, float x1, float y1, float hp)
        {
            PackState pack = Pack(type, order);
            var rng = new Rng(count * 31 + (int)(x0 * 10));
            var taken = new List<Vector2>();
            for (int i = 0; i < count; i++)
            {
                Vector2 best = default;
                float room = -1;
                for (int k = 0; k < 24; k++)
                {
                    var p = new Vector2(rng.Range(x0, x1), rng.Range(y0, y1));
                    float near = 10;
                    foreach (Vector2 q in taken) near = Mathf.Min(near, Vector2.Distance(p, q));
                    if (near > room) { room = near; best = p; }
                }
                taken.Add(best);
                Zombie(pack, type, best.x, best.y, hp);
            }
        }

        static void Tower(int index, int x, int y, int level)
        {
            Hero(x + 0.5f + (x < 19 ? 1.6f : -1.6f), y + 0.5f, Vector2.left);
            var cell = new Vector2Int(x, y);
            CommandResult r = hero.Send(Command.HeroBuild(index, cell));
            if (r != CommandResult.Ok) { Debug.LogError($"Башня {index} на {cell}: {r}"); return; }
            TowerState t = m.towers[m.towers.Count - 1];
            t.level = Mathf.Min(level, t.def.levels.Length);
            t.hp = t.maxHp = t.Stats.hp;
        }

        /// <summary>Soft: a turn back takes a few ticks, so the hero does not twitch between two targets.</summary>
        static void Go(Vector2 dir)
        {
            dir.Normalize();
            if (soft) dir = walk = Vector2.MoveTowards(walk, dir, 0.34f);
            hero.Send(Command.HeroMove(dir));
        }

        /// <summary>Feet never stop: a run up to the target, a step to the side after every swing, a step back from the claws.</summary>
        static void Dance(ZombieState z, Vector2 idle)
        {
            if (z == null) { Go(idle); return; }
            Vector2 to = (z.pos - m.hero.pos).normalized, side = new Vector2(-to.y, to.x) * (swings % 2 == 0 ? 1 : -1);
            hero.Send(Command.HeroAim(to));
            float gap = Gap(z);
            Go(gap > 1.8f ? to + side * 0.3f : gap < 1.15f ? side - to * 0.7f : side + to * 0.3f);
        }

        static bool Shoot(float from, float to)
        {
            if (m.hero.rangedCd > 0 || heroScript.time < swungAt + 0.25f) return false;
            ZombieState far = Far(from, to);
            if (far == null) return false;
            hero.Send(Command.HeroAim((far.pos - m.hero.pos).normalized));
            return hero.Send(Command.HeroAttack(true)) == CommandResult.Ok;
        }

        static float Gap(ZombieState z) => Vector2.Distance(z.pos, m.hero.pos);

        static ZombieState Near(ZombieType? type = null)
        {
            ZombieState best = null;
            foreach (ZombieState z in m.zombies)
                if (z.Alive && (type == null || z.Type == type) && (best == null || Gap(z) < Gap(best))) best = z;
            return best;
        }

        static ZombieState Far(float from, float to)
        {
            ZombieState best = null;
            foreach (ZombieState z in m.zombies)
                if (z.Alive && Gap(z) > from && Gap(z) < to && m.Grid.HasSight(m.hero.pos, z.pos) && (best == null || Gap(z) < Gap(best))) best = z;
            return best;
        }

        /// <summary>The middle of those who are close.</summary>
        static Vector2 Center(float range)
        {
            Vector2 sum = Vector2.zero;
            int count = 0;
            foreach (ZombieState z in m.zombies) if (z.Alive && Gap(z) < range) { sum += z.pos; count++; }
            return count > 0 ? sum / count : m.hero.pos;
        }

        static bool Cut(ZombieState z, float reach)
        {
            if (z == null || Gap(z) > reach || m.hero.meleeCd > 0) return false;
            hero.Send(Command.HeroAim((z.pos - m.hero.pos).normalized));
            if (hero.Send(Command.HeroAttack(false)) != CommandResult.Ok) return false;
            swungAt = heroScript.time;
            swings++;
            return true;
        }
    }
}
