using TD.Entities;
using TD.Features;
using TD.Shared;
using UnityEngine;

namespace TD.Presentation
{
    /// <summary>Turns events of a match into sounds and chooses the music. Like the effects, it only listens.</summary>
    public sealed class AudioView
    {
        const float StepLength = 1.35f;
        // Short waves would otherwise repeat just the opening of the 128-second score.
        static readonly float[] WaveEntrySeconds = { 0, 32, 56, 88 };
        const float BossEntrySeconds = 24;

        readonly MatchSim m;
        readonly MatchView view;
        readonly Side listener;
        Vector2 stepFrom;
        float groanIn = 2;
        int lastTick;

        public AudioView(MatchSim match, MatchView matchView)
        {
            m = match;
            view = matchView;
            listener = view.View == Viewpoint.Commander ? Side.Zombie : Side.Hero;
            stepFrom = m.hero.pos;
            m.OnEvent += OnEvent;
            Music();
        }

        public void Dispose() => m.OnEvent -= OnEvent;

        void Music()
        {
            WaveSystem w = m.waves;
            if (m.Ended) GameSound.PlayMusic(null);
            else if (w.InBreak) GameSound.PlayMusic("music/calm");
            else GameSound.PlayMusic("music/fight", w.Final ? BossEntrySeconds : WaveEntrySeconds[w.Index % WaveEntrySeconds.Length]);
        }

        public void Frame(float dt, Vector2 ear, bool paused)
        {
            GameSound.Ear = ear;
            GameSound.Frame(dt, paused || m.core.Out);
            if (paused || m.Ended) return;
            Steps();
            Groans(dt);
            // The last seconds of a break are counted aloud.
            int left = m.waves.InBreak ? Mathf.CeilToInt(m.waves.TimeLeft) : 0;
            if (left != lastTick && left > 0 && left <= 5) GameSound.Play("ui/tick", 0.5f, 0);
            lastTick = left;
        }

        void Steps()
        {
            HeroState h = m.hero;
            if (h.Dashing || h.Riding || !view.HeroVisible) stepFrom = h.pos;
            if ((h.pos - stepFrom).sqrMagnitude < StepLength * StepLength) return;
            stepFrom = h.pos;
            GameSound.PlayAt("hero/step", h.pos, 0.28f, 0.15f);
        }

        void Groans(float dt)
        {
            groanIn -= dt;
            if (groanIn > 0) return;
            groanIn = Random.Range(1.1f, 3.4f) / (1 + m.zombies.Count * 0.05f);
            if (m.zombies.Count == 0) return;
            ZombieState z = m.zombies[Random.Range(0, m.zombies.Count)];
            if (z.Alive) GameSound.PlayAt(Big(z.Type) ? "zombie/growl" : "zombie/groan", z.pos, 0.45f, 0.18f);
        }

        static bool Big(ZombieType t) => t == ZombieType.Tank || t == ZombieType.Boss;

        void OnEvent(MatchEvent e)
        {
            bool heroHeard = view.HeroVisible;
            switch (e.type)
            {
                case MatchEventType.PhaseChanged:
                    Music();
                    GameSound.Play(m.waves.InBreak ? "wave_end" : m.waves.Final ? "boss_wave" : "wave_start", 0.8f, 0);
                    break;
                case MatchEventType.MatchEnded:
                    Music();
                    GameSound.Play(view.View == Viewpoint.Spectator || m.result.winner == listener ? "win" : "lose", 1, 0);
                    break;

                case MatchEventType.HeroMelee: if (heroHeard) GameSound.PlayAt(m.hero.melee.id == "chainsaw" ? "hero/saw" : "hero/swing", e.from, 0.55f); break;
                case MatchEventType.HeroShot: if (heroHeard) GameSound.PlayAt(ShotOf(m.hero.ranged.id), e.from, 0.6f); break;
                case MatchEventType.HeroDash: if (heroHeard) GameSound.PlayAt("hero/dash", e.from, 0.55f); break;
                case MatchEventType.HeroHurt: if (heroHeard && e.value > 1.5f) GameSound.PlayAt("hero/hurt", e.from, 0.7f); break;
                case MatchEventType.HeroHealed: if (heroHeard && e.value > 1) GameSound.PlayAt("hero/heal", e.from, 0.6f); break;
                case MatchEventType.HeroSkill: if (heroHeard) GameSound.PlayAt("skill/" + m.hero.def.skills[e.id].id, e.from, 0.9f); break;
                case MatchEventType.GearTorn: GameSound.PlayAt("hit/metal", e.from, 0.7f); break;

                case MatchEventType.ZombieHurt: if (e.value > 1.5f) GameSound.PlayAt("hit/flesh", e.from, Mathf.Clamp(0.25f + e.value * 0.008f, 0.25f, 0.7f), 0.14f); break;
                case MatchEventType.ZombieDied: GameSound.PlayAt(Big((ZombieType)(int)e.value) ? "zombie/die_big" : "zombie/die", e.from, 0.6f, 0.16f); break;
                case MatchEventType.ZombieAttack: GameSound.PlayAt("zombie/attack", e.from, 0.4f, 0.16f); break;
                case MatchEventType.ZombieSkill: OnZombieSkill(e); break;
                case MatchEventType.SkillHit: GameSound.PlayAt(m.FindZombie(e.id)?.Type == ZombieType.Special ? "emp" : "slam", e.from); break;
                case MatchEventType.WhirlFinish: GameSound.PlayAt("slam", e.from, 0.8f); break;
                case MatchEventType.Shock: GameSound.PlayAt("emp", e.from, 0.8f); break;
                case MatchEventType.ZombieFell: GameSound.PlayAt("hit/flesh", e.from, 0.7f); break;
                case MatchEventType.ToxicCloud: GameSound.PlayAt("gas", e.from, 0.6f); break;
                case MatchEventType.Possessed: if (listener == Side.Zombie) GameSound.Play("possess", 0.8f); break;
                case MatchEventType.Released: if (listener == Side.Zombie) GameSound.Play("release", 0.6f); break;

                case MatchEventType.TowerBuilt: GameSound.PlayAt("tower/build", e.from, 0.8f); break;
                case MatchEventType.TowerUpgraded: GameSound.PlayAt("tower/upgrade", e.from, 0.8f); break;
                case MatchEventType.TowerFired: OnTowerFired(e); break;
                case MatchEventType.TowerDestroyed: GameSound.PlayAt("boom", e.from, 0.7f); break;
                case MatchEventType.TowerHijacked: GameSound.PlayAt("tower/hijack", e.from, 0.9f); break;
                case MatchEventType.TowerFreed: GameSound.PlayAt("ui/good", e.from, 0.7f); break;
                case MatchEventType.TowerDisabled: GameSound.PlayAt("zap", e.from, 0.5f); break;
                case MatchEventType.Lightning: GameSound.PlayAt("zap", e.to, 0.55f); break;
                case MatchEventType.Blast: case MatchEventType.CartCrashed: GameSound.PlayAt("boom", e.from); break;

                case MatchEventType.GeneratorHurt: GameSound.PlayAt("generator/hit", e.from, 0.6f); break;
                case MatchEventType.ShelfHurt: GameSound.PlayAt("hit/metal", e.from, 0.8f, 0.14f); break;
                case MatchEventType.ShelfToppled: GameSound.PlayAt("crash", e.from); break;
                case MatchEventType.RubbleCleared: GameSound.PlayAt("wood_break", e.from, 0.5f); break;
                case MatchEventType.BoardsHurt: GameSound.PlayAt("hit/wood", e.from, 0.5f, 0.14f); break;
                case MatchEventType.BoardsBroken: GameSound.PlayAt("wood_break", e.from, 0.9f); break;
                case MatchEventType.BoardsRepaired: GameSound.PlayAt("tower/build", e.from, 0.6f); break;
                case MatchEventType.EntranceOpened: GameSound.PlayAt("crash", e.from, 0.7f); break;

                case MatchEventType.StashLooted: if (heroHeard) GameSound.PlayAt("loot", e.from, 0.7f); break;
                case MatchEventType.ClutchBurned: GameSound.PlayAt("fire", e.from, 0.8f); break;
                case MatchEventType.ClutchHatched: GameSound.PlayAt("zombie/die", e.from, 0.8f); break;

                case MatchEventType.CoreRipped: GameSound.Play("power_down", 1, 0); break;
                case MatchEventType.CoreTaken: GameSound.PlayAt("core", e.from, 0.9f, 0); break;
                case MatchEventType.CoreDropped: GameSound.PlayAt("hit/metal", e.from, 0.8f); break;
                case MatchEventType.CoreRestored: GameSound.Play("power_up", 1, 0); break;
                case MatchEventType.LevelUp: if (e.value == (int)listener) GameSound.Play("level_up", 0.75f, 0); break;
            }
        }

        static string ShotOf(string weapon)
        {
            switch (weapon)
            {
                case "tesla_gun": return "zap";
                case "vinyl_launcher": return "hero/vinyl";
                case "boomerang_axe": return "hero/throw";
                default: return "hero/bow";
            }
        }

        static void OnZombieSkill(MatchEvent e)
        {
            switch ((SkillKind)(int)e.value)
            {
                case SkillKind.Screech: GameSound.PlayAt("zombie/screech", e.from, 0.9f); break;
                case SkillKind.Pounce: GameSound.PlayAt("zombie/attack", e.from, 0.7f); break;
                case SkillKind.Evade: GameSound.PlayAt("hero/dash", e.from, 0.35f); break;
                case SkillKind.Zap: GameSound.PlayAt("zap", e.from, 0.8f); break;
                case SkillKind.ShieldWall: GameSound.PlayAt("hit/metal", e.from, 0.7f); break;
                case SkillKind.Throw: case SkillKind.CartThrow: GameSound.PlayAt("hero/throw", e.from, 0.9f); break;
                default: GameSound.PlayAt("zombie/roar", e.from, 0.9f); break;
            }
        }

        void OnTowerFired(MatchEvent e)
        {
            TowerState t = m.FindTower(e.id);
            if (t == null) return;
            switch (t.def.kind)
            {
                case TowerKind.Nailgun: GameSound.PlayAt("tower/nail", e.from, 0.35f, 0.1f); break;
                case TowerKind.Tesla: GameSound.PlayAt("zap", e.from, 0.45f, 0.12f); break;
                case TowerKind.Spikes: GameSound.PlayAt("tower/spikes", e.from, 0.5f); break;
                case TowerKind.Freezer: GameSound.PlayAt("tower/freeze", e.from, 0.4f); break;
            }
        }
    }
}
