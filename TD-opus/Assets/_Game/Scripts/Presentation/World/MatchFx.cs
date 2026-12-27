using TD.Entities;
using TD.Features;
using TD.Shared;
using UnityEngine;

namespace TD.Presentation
{
    /// <summary>
    /// Turns events of a match into drawn strokes, bursts, light and shakes. Holds nothing the game depends on.
    /// Blows look like a comic page and have three powers: a usual one is a torn star with a few lines, a strong one adds dots, shards and long lines,
    /// a great one stops the picture for a drawn frame of two flat colors.
    /// </summary>
    public sealed class MatchFx
    {
        static readonly Color cyan = new Color(0.3f, 1.3f, 1.8f), gold = new Color(1.8f, 1.25f, 0.4f), slime = new Color(0.42f, 0.62f, 0.2f);
        /// <summary>The hero cannot take many blows like this one.</summary>
        const float GreatHurt = 24;
        const int LoudBlows = 4;
        const float LoudSeconds = 0.12f;
        static readonly Color blood = new Color(1.4f, 0.08f, 0.1f);
        static readonly Color electric = new Color(0.3f, 0.55f, 1.7f), ice = new Color(0.7f, 1.3f, 1.8f), dust = new Color(0.62f, 0.57f, 0.5f, 0.55f), toxic = new Color(0.45f, 1.1f, 0.15f);

        readonly MatchSim m;
        readonly MatchView view;
        readonly EffectsView fx;
        readonly StoreView store;
        readonly CameraRig rig;
        readonly LevelThemeDef theme;
        readonly ModelLibrary library;
        readonly Transform root;
        float loudAt = -1;
        int loud;

        public MatchFx(MatchSim match, MatchView matchView, EffectsView effects, StoreView storeView, CameraRig cameraRig, LevelThemeDef levelTheme, ModelLibrary modelLibrary, Transform parent)
        {
            m = match;
            view = matchView;
            fx = effects;
            store = storeView;
            rig = cameraRig;
            theme = levelTheme;
            library = modelLibrary;
            root = parent;
        }

        static Vector3 At(Vector2 p, float y) => BlockFactory.At(p, y);

        void Shake(float power, Vector2 at)
        {
            // Far blows are felt less.
            float k = view.View == Viewpoint.Hero ? Mathf.Clamp01(1.3f - Vector2.Distance(at, view.HeroPos) / 14) : 0.4f;
            if (k > 0) rig.Shake(power * k);
        }

        // The hero sees his own great blows, the commander only those on the screen.
        void Great(Vector2 at, float radius, Color c)
        {
            Vector3 v = rig.Camera.WorldToViewportPoint(At(at, 0.5f));
            if (v.x > 0.03f && v.x < 0.97f && v.y > 0.03f && v.y < 0.97f) fx.Impact(at, radius, c);
        }

        // ---- Things that last

        public void Render(float time, float dt)
        {
            if (view.HeroVisible)
                foreach (StashState s in m.map.stashes)
                {
                    // A full stash shows how close the hero has to stand.
                    if (!s.Filled) continue;
                    float near = Mathf.Clamp01(1.6f - Vector2.Distance(s.pos, m.hero.pos) / 5), size = m.balance.interactRange * 2;
                    fx.Floor(FxShape.Ring, At(s.pos, 0.04f), new Color(1.3f, 0.95f, 0.3f, 0.2f + near * 0.5f), size, size);
                }
            foreach (ToxicCloud c in m.abilities.clouds)
            {
                float fade = Mathf.Clamp01(c.left * 1.5f);
                fx.Floor(FxShape.Danger, At(c.pos, 0.05f), new Color(0.4f, 0.9f, 0.1f, 0.4f * fade), c.radius * 2, c.radius * 2);
                if (Random.value > dt * 16) continue;
                Vector2 p = c.pos + Random.insideUnitCircle * (c.radius * 0.8f);
                fx.Smoke(At(p, 0.3f), new Color(0.45f, 0.75f, 0.15f, 0.4f), 1, 0.3f, 1.1f, 1.1f, 0.7f);
            }
            foreach (FireSpot f in m.heroSkills.fires)
            {
                float fade = Mathf.Clamp01(f.left * 1.5f), size = HeroSkills.FireRadius * 2;
                fx.Floor(FxShape.Danger, At(f.pos, 0.05f), new Color(1.6f, 0.5f, 0.08f, 0.35f * fade), size, size);
                if (Random.value < dt * 14) fx.Fire(At(f.pos + Random.insideUnitCircle * 0.5f, 0.2f), 1, 0.15f, 0.55f * fade + 0.15f);
            }
            foreach (ZombieState z in m.zombies)
                if (z.Alive && z.hasteLeft > 0 && Random.value < dt * 8)
                {
                    ref Bit b = ref fx.Add(FxShape.Streak, At(z.pos, Random.Range(0.2f, 1)), new Color(1.8f, 0.9f, 0.2f, 0.6f), 0.06f, 0.3f);
                    b.vel = new Vector3(z.facing.x, 0, z.facing.y) * -5;
                    b.pose = FxPose.Stretch;
                }
            HeroState h = m.hero;
            if (h.Alive && view.HeroVisible)
            {
                if (h.poisonLeft > 0 && Random.value < dt * 9) fx.Smoke(At(view.HeroPos, 1.3f), new Color(0.45f, 0.85f, 0.15f, 0.5f), 1, 0.3f, 0.25f, 0.7f, 0.9f);
                if (h.slowLeft > 0) fx.Floor(FxShape.Ring, At(view.HeroPos, 0.05f), new Color(0.8f, 0.4f, 1.6f, 0.7f), 1.7f + Mathf.Sin(time * 8) * 0.2f, 1.7f + Mathf.Sin(time * 8) * 0.2f);
            }
        }

        // ---- Events

        static Color BladeOf(string weapon)
        {
            switch (weapon)
            {
                case "hv_katana": return new Color(0.2f, 0.5f, 1.6f);
                case "chainsaw": return new Color(1.4f, 0.4f, 0.08f);
                case "guitar_axe": return new Color(1.4f, 0.16f, 0.9f);
                case "spiked_bat": return new Color(1.2f, 0.6f, 0.15f);
                default: return new Color(0.25f, 0.85f, 1.15f);
            }
        }

        public void OnEvent(MatchEvent e)
        {
            bool heroSeen = view.HeroVisible;
            switch (e.type)
            {
                case MatchEventType.HeroMelee: if (heroSeen) OnMelee(e); break;
                case MatchEventType.HeroShot: if (heroSeen) OnShot(e); break;
                case MatchEventType.HeroDash: if (heroSeen) OnDash(e.from, e.to); break;
                case MatchEventType.HeroHurt:
                    if (!heroSeen) break;
                    if (e.value > 1.5f)
                    {
                        float power = Mathf.Clamp01(e.value / 30);
                        Vector3 chest = At(e.from, 1.1f), push = Push(e.from, e.to);
                        fx.Burst(chest, blood, 1.2f + power * 1.1f, 0.18f);
                        fx.Spikes(chest, new Color(1.6f, 0.2f, 0.15f), 4 + Mathf.RoundToInt(power * 5), 0.5f, 1.5f + power, push, 55, 0.12f);
                        fx.Drops(chest, new Color(0.85f, 0.08f, 0.08f), 4, 3, Vector3.up * 1.5f, 0.13f);
                        if (power > 0.4f) fx.Dots(chest, blood, 2.2f + power);
                        if (e.value >= GreatHurt) Great(e.from, 4.5f, new Color(1.1f, 0.04f, 0.07f));
                    }
                    if (view.View == Viewpoint.Hero) rig.Shake(Mathf.Min(0.4f, e.value * 0.014f));
                    break;
                case MatchEventType.HeroHealed: if (heroSeen && e.value > 1) Rise(e.from, new Color(0.4f, 1.8f, 0.6f), 8); break;
                case MatchEventType.HeroPoisoned: if (heroSeen) fx.Smoke(At(e.from, 1), new Color(0.45f, 0.85f, 0.15f, 0.5f), 4, 0.4f, 0.4f); break;
                case MatchEventType.HeroSkill: if (heroSeen) OnHeroSkill(e); break;
                case MatchEventType.WhirlPulse: if (heroSeen) OnWhirl(e); break;
                case MatchEventType.WhirlFinish:
                    // The last turn throws everybody out: long lines go all around.
                    fx.Ring(e.from, e.value, new Color(1.8f, 1.3f, 0.3f, 1), 0.3f);
                    fx.Spikes(At(e.from, 0.9f), new Color(1.6f, 1.1f, 0.25f), 16, e.value * 0.45f, e.value * 1.5f, default, 180, 0.16f, 0.22f);
                    fx.Shards(At(e.from, 0.9f), BladeOf(m.hero.melee.id), 10, 8);
                    Great(e.from, e.value * 1.7f, new Color(1.4f, 0.75f, 0.08f));
                    Shake(0.26f, e.from);
                    break;
                case MatchEventType.Shock:
                    fx.Ring(e.from, e.value, electric, 0.4f);
                    fx.Dots(At(e.from, 0.6f), electric, e.value * 1.5f, true, 0.3f);
                    fx.Shards(At(e.from, 0.6f), cyan, 8, 6);
                    for (int i = 0; i < 6; i++) fx.Lightning(At(e.from, 0.4f), At(e.from + Random.insideUnitCircle.normalized * e.value, 0.2f), electric, 0.14f, 0.25f);
                    break;
                case MatchEventType.ZombieFell: Slime(e.from, 6); fx.Spikes(At(e.from, 0.2f), dust, 6, 0.3f, 1.2f, Vector3.up, 80, 0.09f); fx.Smoke(At(e.from, 0.2f), dust, 3, 0.6f, 0.6f, 0.5f); break;
                case MatchEventType.GearTorn:
                    fx.Chunks(At(e.from, 1), new Color(0.55f, 0.58f, 0.62f), 7, 0.22f, 3, new Vector3(e.to.x - e.from.x, 0.6f, e.to.y - e.from.y));
                    fx.Burst(At(e.from, 1), gold, 1.5f, 0.2f);
                    fx.Lightning(At(e.to, 0.8f), At(e.from, 1), electric, 0.12f, 0.2f);
                    break;
                case MatchEventType.CartCrashed:
                    Explode(e.from, e.value, 0.32f);
                    fx.Spikes(At(e.from, 0.7f), new Color(1.6f, 0.4f, 0.06f), 14, e.value * 0.5f, e.value * 1.7f, default, 180, 0.2f, 0.24f);
                    Great(e.from, e.value * 2, new Color(1.5f, 0.32f, 0.04f));
                    break;
                case MatchEventType.Blast: Explode(e.from, e.value, 0.26f); break;
                case MatchEventType.Lightning:
                    fx.Lightning(At(e.from, 1), At(e.to, 0.8f), electric, 0.16f, 0.18f);
                    fx.Flash(At(e.to, 1.2f), new Color(0.6f, 0.75f, 1), 5, 18);
                    fx.Burst(At(e.to, 0.9f), electric, 0.9f);
                    break;
                case MatchEventType.ZombieHurt: OnHurt(e); break;
                case MatchEventType.ZombieDied: OnDied(e); break;
                case MatchEventType.ZombieSkill: OnZombieSkill(e); break;
                case MatchEventType.SkillHit: OnSkillHit(e); break;
                case MatchEventType.ToxicCloud: fx.Smoke(At(e.from, 0.5f), new Color(0.45f, 0.8f, 0.15f, 0.6f), 9, e.value * 0.8f, 1.2f, 1); break;
                case MatchEventType.Possessed: Rise(e.from, new Color(1.6f, 0.3f, 2), 12); fx.Ring(e.from, 1.6f, new Color(1.5f, 0.3f, 1.9f, 0.9f)); break;
                case MatchEventType.TowerFired: OnTowerFired(e); break;
                case MatchEventType.TowerBuilt:
                    fx.Smoke(At(e.from, 0.2f), dust, 4, 0.9f, 0.7f, 0.5f);
                    fx.Sparks(At(e.from, 0.5f), gold, 6, 4);
                    fx.Ring(e.from, 1.1f, new Color(1.6f, 1.2f, 0.4f, 0.8f));
                    break;
                case MatchEventType.TowerUpgraded:
                    Rise(e.from, gold, 16);
                    fx.Ring(e.from, 1.7f, new Color(1.9f, 1.4f, 0.4f, 0.9f), 0.5f);
                    fx.Flash(At(e.from, 1.4f), new Color(1, 0.8f, 0.4f), 6, 20, 0.35f);
                    break;
                case MatchEventType.TowerDestroyed:
                    fx.Burst(At(e.from, 0.7f), new Color(1.4f, 0.2f, 0.1f), 2.6f, 0.24f);
                    fx.Spikes(At(e.from, 0.7f), new Color(1.6f, 0.5f, 0.1f), 10, 0.8f, 2.8f, default, 180, 0.15f, 0.22f);
                    fx.Dots(At(e.from, 0.7f), new Color(1.3f, 0.3f, 0.1f), 3.4f, true);
                    Great(e.from, 4, new Color(1.3f, 0.08f, 0.06f));
                    fx.Chunks(At(e.from, 0.6f), new Color(0.45f, 0.45f, 0.5f), 12, 0.26f, 3.5f);
                    fx.Smoke(At(e.from, 0.6f), new Color(0.13f, 0.12f, 0.17f, 0.9f), 4, 0.8f, 1, 0.8f, 1);
                    fx.Flash(At(e.from, 1), new Color(1, 0.55f, 0.25f), 7, 30, 0.3f);
                    Shake(0.2f, e.from);
                    break;
                case MatchEventType.TowerHijacked: fx.Lightning(At(e.from, 0.9f), At(e.to, 0.7f), new Color(2.6f, 0.4f, 0.3f), 0.14f, 0.25f); break;
                case MatchEventType.TowerFreed: Rise(e.from, new Color(0.4f, 1.6f, 1.8f), 8); break;
                case MatchEventType.TowerDisabled: fx.Burst(At(e.from, 0.9f), electric, 1.2f, 0.2f); break;
                case MatchEventType.GeneratorHurt:
                    fx.Burst(At(e.from, 1.1f), new Color(1.4f, 0.16f, 0.12f), 1.5f);
                    fx.Spikes(At(e.from, 1.1f), gold, 5, 0.5f, 1.6f, default, 180, 0.1f);
                    fx.Shards(At(e.from, 1.1f), cyan, 4, 4);
                    break;
                case MatchEventType.ShelfHurt: fx.Chunks(At(e.from, 1), theme.boards, 3, 0.16f, 2.5f); Shake(0.06f, e.from); break;
                case MatchEventType.ShelfToppled: store.OnShelfToppled(e.id, e.to); Shake(0.24f, e.from); break;
                case MatchEventType.RubbleCleared: store.OnRubbleCleared(e.id); break;
                case MatchEventType.BoardsHurt: fx.Chunks(At(e.from, 0.9f), theme.boards, 2, 0.14f, 2); break;
                case MatchEventType.BoardsBroken:
                    fx.Chunks(At(e.from, 0.9f), theme.boards, 16, 0.32f, 4);
                    fx.Burst(At(e.from, 1), new Color(1.3f, 0.75f, 0.25f), 2, 0.2f);
                    fx.Smoke(At(e.from, 0.6f), dust, 4, 1, 0.9f, 0.6f);
                    Shake(0.12f, e.from);
                    break;
                case MatchEventType.EntranceOpened: fx.Smoke(At(e.from, 0.7f), dust, 5, 1.4f, 1.1f, 0.8f); Shake(0.12f, e.from); break;
                case MatchEventType.StashLooted:
                    if (!heroSeen) break;
                    fx.Chunks(At(e.from, 0.7f), new Color(0.95f, 0.75f, 0.3f), 9, 0.13f, 3);
                    fx.Sparks(At(e.from, 0.7f), gold, 8, 3);
                    break;
                case MatchEventType.RareFound:
                    if (!heroSeen) break;
                    Rise(e.from, new Color(1.6f, 0.6f, 2.2f), 18);
                    fx.Ring(e.from, 1.8f, new Color(1.4f, 0.6f, 2, 0.9f), 0.6f);
                    fx.Flash(At(e.from, 1.4f), new Color(0.8f, 0.4f, 1), 6, 24, 0.5f);
                    break;
                case MatchEventType.TrophyWon: Rise(e.from, new Color(2, 0.4f, 1.5f), 16); fx.Ring(e.from, 1.6f, new Color(1.9f, 0.4f, 1.4f, 0.9f)); break;
                case MatchEventType.ClutchLaid: fx.Ring(e.from, 1.2f, new Color(0.6f, 1.6f, 0.3f, 0.7f)); break;
                case MatchEventType.ClutchBurned: fx.Fire(At(e.from, 0.3f), 14, 0.4f, 0.8f, 0.7f); fx.Flash(At(e.from, 1), new Color(1, 0.6f, 0.25f), 6, 22, 0.4f); break;
                case MatchEventType.ClutchHatched: Slime(e.from, 14); fx.Ring(e.from, 1.6f, new Color(0.7f, 1.8f, 0.3f, 0.9f)); break;
                case MatchEventType.Noise: if (view.View == Viewpoint.Commander || e.value >= 8) fx.Ring(e.from, e.value, new Color(1, 1, 1, 0.14f), 0.6f); break;
                case MatchEventType.CoreRipped:
                    for (int i = 0; i < 6; i++) fx.Lightning(At(e.from, 1.4f), At(e.from + Random.insideUnitCircle * 4, 0.3f), cyan, 0.2f, 0.4f);
                    fx.Ring(e.from, 14, new Color(0.35f, 1.4f, 1.8f, 0.9f), 0.8f);
                    fx.Flash(At(e.from, 2), new Color(0.4f, 0.95f, 1), 20, 80, 0.7f);
                    rig.Shake(0.55f);
                    break;
                case MatchEventType.CoreTaken: Rise(e.from, cyan, 12); break;
                case MatchEventType.CoreDropped: fx.Ring(e.from, 3, new Color(0.35f, 1.4f, 1.8f, 0.9f), 0.5f); break;
                case MatchEventType.CoreRestored:
                    fx.Ring(e.from, e.value, new Color(0.35f, 1.6f, 2, 1), 0.7f);
                    fx.Ring(e.from, e.value * 0.7f, new Color(1, 1.6f, 1.9f, 0.7f), 0.8f);
                    fx.Flash(At(e.from, 3), new Color(0.5f, 0.95f, 1), 26, 110, 0.9f);
                    rig.Shake(0.45f);
                    break;
                case MatchEventType.LevelUp:
                    if (e.value != (int)Side.Hero || !heroSeen) break;
                    Rise(view.HeroPos, gold, 20);
                    fx.Ring(view.HeroPos, 2, new Color(1.9f, 1.4f, 0.4f, 1), 0.6f);
                    fx.Flash(At(view.HeroPos, 2), new Color(1, 0.8f, 0.4f), 7, 24, 0.5f);
                    break;
            }
        }

        // Lines of speed stay where the hero was.
        void OnDash(Vector2 from, Vector2 to)
        {
            Vector2 d = (to - from).normalized, side = new Vector2(-d.y, d.x);
            for (int i = -2; i <= 2; i++)
                fx.Segment(At(from + side * (i * 0.16f), 0.5f + (i & 1) * 0.5f), At(from + side * (i * 0.16f) + d * (1.7f - Mathf.Abs(i) * 0.4f), 0.5f + (i & 1) * 0.5f), new Color(0.7f, 1, 1.2f, 0.9f), 0.045f, 0.16f);
            fx.Smoke(At(from, 0.2f), dust, 2, 0.4f, 0.55f, 0.4f, 0.2f);
        }

        // Two blades on the opposite sides of one turn.
        void OnWhirl(MatchEvent e)
        {
            float turn = m.Time * 14;
            var d = new Vector2(Mathf.Cos(turn), Mathf.Sin(turn));
            Color c = BladeOf(m.hero.melee.id);
            fx.Slash(e.from, d, e.value, c, 1, 0.21f, 0.5f);
            fx.Slash(e.from, -d, e.value, c, 1, 0.21f, 0.5f);
            fx.Shards(At(e.from + d * e.value, 0.9f), c, 2, 3, new Vector3(-d.y, 0, d.x) * 5);
        }

        /// <summary>How torn the trace is: a blade leaves few long teeth, a saw many small ones.</summary>
        static float TeethOf(string weapon) => weapon == "chainsaw" ? 1 : weapon == "spiked_bat" ? 0.7f : weapon == "guitar_axe" ? 0.4f : 0.05f;

        void OnMelee(MatchEvent e)
        {
            HeroView hero = view.Hero;
            hero.Swing(m.Time);
            WeaponDef w = m.hero.melee;
            if (w.id == "knife_glove") fx.Spikes(At(e.from, 1), BladeOf(w.id), 3, 0.5f, e.value * 1.15f, new Vector3(e.to.x, 0, e.to.y), 16, 0.09f, 0.13f);
            else fx.Slash(e.from, e.to, e.value, BladeOf(w.id), hero.SwingSide, 0.25f, TeethOf(w.id));
            if (w.id == "chainsaw") fx.Sparks(At(e.from + e.to * 0.9f, 0.95f), gold, 5, 4, 0.07f, 0.25f, new Vector3(e.to.x, 0, e.to.y) * 3);
        }

        void OnShot(MatchEvent e)
        {
            view.Hero.Shoot(m.Time);
            Vector3 muzzle = At(e.from + e.to * 0.75f, 1.05f);
            fx.Spikes(muzzle, new Color(1.5f, 1.2f, 0.5f), 3, 0.2f, 1, new Vector3(e.to.x, 0, e.to.y), 28, 0.08f, 0.13f);
            switch (m.hero.ranged.id)
            {
                case "tesla_gun": fx.Burst(muzzle, electric, 0.9f, 0.13f); break;
                case "vinyl_launcher": fx.Burst(muzzle, new Color(1.3f, 0.2f, 1.2f), 0.8f, 0.13f); break;
                case "tnt_crossbow": fx.Burst(muzzle, gold, 0.8f, 0.13f); break;
                default: fx.Burst(muzzle, new Color(0.9f, 0.8f, 0.5f), 0.5f, 0.13f); break;
            }
        }

        void OnHeroSkill(MatchEvent e)
        {
            SkillDef def = m.hero.def.skills[e.id];
            view.Hero.Cast(def.kind, m.Time);
            switch (def.kind)
            {
                case SkillKind.Repair:
                    foreach (TowerState t in m.towers) Fixed(t.pos, view.TowerOf(t.id)?.Ground ?? 0);
                    Fixed(m.generator.pos, 0.6f);
                    break;
                case SkillKind.RocketCart:
                    fx.Burst(At(e.from, 0.6f), new Color(1.5f, 0.55f, 0.1f), 2.4f, 0.22f);
                    fx.Dots(At(e.from, 0.5f), new Color(1.5f, 0.45f, 0.08f), 3.2f);
                    fx.Smoke(At(e.from, 0.3f), new Color(0.6f, 0.58f, 0.55f, 0.8f), 5, 1.2f, 1, 0.7f);
                    fx.Flash(At(e.from, 1), new Color(1, 0.6f, 0.25f), 7, 26, 0.35f);
                    Shake(0.18f, e.from);
                    break;
            }
        }

        void OnHurt(MatchEvent e)
        {
            ZombieView z = view.ZombieOf(e.id);
            if (z == null) return;
            z.hurtAt = m.Time;
            z.hurtFrom = e.to;
            if (e.value < 1.5f) return;
            Vector3 push = Push(e.from, e.to), p = z.Chest;
            // The size of the star tells the size of the blow.
            float power = Mathf.Clamp01(e.value / 45);
            if (z.z.shieldLeft > 0)
            {
                // A blow that did not get through bounces back.
                fx.Burst(p, new Color(0.7f, 0.8f, 0.95f), 0.8f, 0.13f);
                fx.Spikes(p, new Color(0.8f, 0.9f, 1.1f), 3, 0.3f, 1, -push, 40, 0.07f);
                return;
            }
            Color c = Color.Lerp(new Color(1.4f, 0.95f, 0.15f), new Color(1.5f, 0.4f, 0.06f), power);
            Vector3 across = new Vector3(-push.z, 1.4f, push.x);
            // One blow through a crowd is loud for the first few, or the whole crowd would drown in dots.
            if (m.Time - loudAt > LoudSeconds) { loudAt = m.Time; loud = 0; }
            bool busy = fx.Busy || ++loud > LoudBlows, strong = power > 0.45f && !busy;
            switch (e.source)
            {
                case DamageSource.Hero: c = OnBlade(p, push, across, power, busy); break;
                case DamageSource.HeroShot:
                    // Goes through and out of the back.
                    fx.Spikes(p, c, busy ? 1 : 3 + Mathf.RoundToInt(power * 4), 0.1f, 1.3f + power * 1.2f, push, 20, 0.1f);
                    fx.Burst(p, c, 0.6f + power, 0.15f);
                    break;
                case DamageSource.Tower:
                case DamageSource.Skill:
                    if (!OnTowerHit(e, p, push, busy)) { fx.Burst(p, c, 0.55f + power * 1.5f, 0.15f); if (!busy) fx.Spikes(p, c, 2 + Mathf.RoundToInt(power * 5), 0.3f, 0.9f + power * 1.4f, push, 70, 0.1f); }
                    break;
                case DamageSource.Shelf:
                    fx.Burst(p, new Color(1.2f, 1.1f, 0.9f), 2, 0.2f);
                    fx.Spikes(p, new Color(1.3f, 1, 0.6f), 8, 0.6f, 2, default, 180, 0.13f);
                    Great(e.from, 3.6f, new Color(1.1f, 0.6f, 0.12f));
                    break;
                default: fx.Burst(p, blood, 1.4f, 0.18f); break;
            }
            if (busy) return;
            fx.Drops(p, slime, 1 + Mathf.RoundToInt(power * 4), 2.4f, push);
            if (!strong) return;
            fx.Dots(p, c, 1.6f + power * 1.4f);
            fx.Shards(p, c, 3 + Mathf.RoundToInt(power * 4), 4, push);
        }

        static Vector3 Push(Vector2 at, Vector2 source)
        {
            Vector2 d = (at - source).normalized;
            return new Vector3(d.x, 0.3f, d.y) * 3;
        }

        // Every weapon writes in its own hand: blades cut across, a bat and an axe smash, a saw spits.
        Color OnBlade(Vector3 p, Vector3 push, Vector3 across, float power, bool busy)
        {
            string id = m.hero.melee.id;
            Color c = BladeOf(id);
            switch (id)
            {
                case "chainsaw":
                    fx.Burst(p, c, 0.65f, 0.13f);
                    fx.Shards(p, gold, busy ? 1 : 3, 4, push, 0.1f);
                    return c;
                case "spiked_bat":
                case "guitar_axe":
                    fx.Burst(p, c, 1 + power * 1.1f, 0.19f);
                    fx.Spikes(p, c, busy ? 2 : 7, 0.5f, 1.4f + power, push, 65, 0.15f, 0.2f);
                    return c;
                default:
                    if (Random.value < 0.5f) across.y = -across.y;
                    fx.Cut(p, Color.Lerp(c, Color.white, 0.35f), across, 1 + power * 1.1f, 0.12f + power * 0.06f);
                    fx.Burst(p, c, 0.65f + power * 0.8f, 0.15f);
                    if (!busy) fx.Spikes(p, c, 2, 0.3f, 1.2f, push, 35, 0.08f);
                    return c;
            }
        }

        // The place a blow came from tells which tower it was.
        bool OnTowerHit(MatchEvent e, Vector3 p, Vector3 push, bool busy)
        {
            foreach (TowerState t in m.towers)
            {
                if ((t.pos - e.to).sqrMagnitude > 0.01f) continue;
                switch (t.def.kind)
                {
                    case TowerKind.Nailgun:
                        fx.Burst(p, gold, 0.55f, 0.13f);
                        fx.Spikes(p, gold, busy ? 1 : 2, 0.2f, 1, push, 14, 0.07f, 0.13f);
                        return true;
                    case TowerKind.Tesla:
                        fx.Burst(p, electric, 0.95f, 0.17f);
                        if (!busy) fx.Dots(p, electric, 1.5f, true, 0.2f);
                        fx.Shards(p, cyan, busy ? 1 : 3, 3.5f);
                        return true;
                    case TowerKind.Spikes:
                        fx.Spikes(p - Vector3.up * 0.6f, new Color(1.2f, 1.1f, 0.95f), busy ? 2 : 4, 0, 1.3f, Vector3.up, 30, 0.1f, 0.17f);
                        return true;
                    default:
                        fx.Burst(p, ice, 0.7f, 0.17f);
                        return true;
                }
            }
            return false;
        }

        void Slime(Vector2 p, int count)
        {
            fx.Drops(At(p, 0.6f), slime, count / 2, 3.4f, Vector3.up * 2.5f, 0.22f);
            fx.Burst(At(p, 0.7f), new Color(0.5f, 0.95f, 0.15f), 0.9f + count * 0.06f, 0.2f);
            // A puddle stays for a while.
            ref Bit stain = ref fx.Add(FxShape.Smoke, At(p, 0.025f), new Color(0.2f, 0.32f, 0.07f, 0.75f), 0.5f, 6, false);
            stain.grow = 1.5f;
            stain.pose = FxPose.Floor;
            stain.angle = Random.value * 360;
            stain.fadeIn = -2;
        }

        void OnDied(MatchEvent e)
        {
            var type = (ZombieType)(int)e.value;
            bool big = type == ZombieType.Tank || type == ZombieType.Boss;
            Slime(e.from, big ? 22 : 10);
            fx.Chunks(At(e.from, 0.7f), ZombieView.ColorOf(type), big ? 9 : 4, big ? 0.24f : 0.15f, 3);
            if (type == ZombieType.Special) { fx.Burst(At(e.from, 0.9f), electric, 1.8f, 0.22f); fx.Flash(At(e.from, 1), new Color(0.6f, 0.75f, 1), 5, 16); }
            fx.Spikes(At(e.from, 0.7f), new Color(0.6f, 1.2f, 0.12f), big ? 12 : fx.Busy ? 2 : 5, 0.4f, big ? 2.8f : 1.4f, default, 180, big ? 0.17f : 0.11f, 0.2f);
            if (big) { Great(e.from, type == ZombieType.Boss ? 9 : 4.5f, type == ZombieType.Boss ? new Color(1.4f, 0.1f, 0.35f) : new Color(0.5f, 1.1f, 0.05f)); Shake(0.2f, e.from); fx.Smoke(At(e.from, 0.2f), dust, 4, 1.2f, 1.1f, 0.7f); fx.Ring(e.from, 2, new Color(0.7f, 1.2f, 0.25f), 0.3f); }
            if (type != ZombieType.Boss) return;
            fx.Ring(e.from, 6, new Color(2, 0.4f, 0.2f, 0.9f), 0.8f);
            fx.Flash(At(e.from, 2), new Color(1, 0.4f, 0.2f), 14, 50, 0.8f);
        }

        void OnZombieSkill(MatchEvent e)
        {
            var kind = (SkillKind)(int)e.value;
            view.ZombieOf(e.id)?.Act(kind, m.Time);
            switch (kind)
            {
                case SkillKind.ShieldWall: fx.Ring(e.from, 3, new Color(0.7f, 1.5f, 0.5f, 0.7f), 0.5f); break;
                case SkillKind.Pounce: fx.Spikes(At(e.from, 0.3f), new Color(1.4f, 0.7f, 0.2f), 6, 0.4f, 1.6f, Vector3.up, 80, 0.1f); fx.Smoke(At(e.from, 0.2f), dust, 3, 0.6f, 0.6f, 0.5f); break;
                case SkillKind.Screech:
                    for (int i = 0; i < 3; i++)
                    {
                        fx.Ring(e.from, 5, new Color(1.7f, 0.9f, 0.2f, 0.7f), 0.5f + i * 0.14f);
                    }
                    break;
                case SkillKind.StoneSkin: fx.Dots(At(e.from, 0.9f), new Color(0.6f, 0.6f, 0.66f), 2.6f, true, 0.35f); fx.Chunks(At(e.from, 0.9f), new Color(0.45f, 0.45f, 0.48f), 10, 0.2f, 2.5f); fx.Smoke(At(e.from, 0.5f), dust, 5, 0.8f, 0.9f); break;
                case SkillKind.Zap: fx.Lightning(At(e.from, 1), At(e.to, 0.9f), electric, 0.18f, 0.22f); fx.Flash(At(e.to, 1), new Color(0.6f, 0.75f, 1), 5, 18); break;
                case SkillKind.Devour: fx.Ring(e.from, 3, new Color(1.9f, 0.15f, 0.2f, 0.9f), 0.5f); Rise(e.from, new Color(1.8f, 0.2f, 0.2f), 12); break;
                case SkillKind.CartThrow: fx.Smoke(At(e.from, 0.4f), dust, 5, 0.8f, 0.8f); break;
            }
        }

        void OnSkillHit(MatchEvent e)
        {
            ZombieView v = view.ZombieOf(e.id);
            v?.Act(v.z.Type == ZombieType.Special ? SkillKind.Emp : SkillKind.Slam, m.Time);
            if (v != null && v.z.Type == ZombieType.Special)
            {
                fx.Ring(e.from, e.value, electric, 0.4f);
                fx.Dots(At(e.from, 0.9f), electric, e.value * 1.4f, true, 0.35f);
                fx.Shards(At(e.from, 0.9f), cyan, 9, 6);
                for (int i = 0; i < 7; i++) fx.Lightning(At(e.from, 1), At(e.from + Random.insideUnitCircle.normalized * e.value, 0.2f), electric, 0.14f, 0.25f);
                fx.Flash(At(e.from, 1.5f), new Color(0.6f, 0.75f, 1), e.value * 2, 36, 0.35f);
                Shake(0.2f, e.from);
                return;
            }
            fx.Ring(e.from, e.value, new Color(1.9f, 0.8f, 0.3f, 0.9f), 0.35f);
            fx.Ring(e.from, e.value * 0.6f, new Color(1.3f, 0.95f, 0.5f), 0.25f);
            fx.Spikes(At(e.from, 0.3f), new Color(1.5f, 0.6f, 0.1f), 14, e.value * 0.4f, e.value * 1.5f, default, 180, 0.2f, 0.24f);
            fx.Burst(At(e.from, 0.3f), new Color(1.4f, 0.5f, 0.1f), e.value * 1.1f, 0.22f);
            if (v != null && v.z.Type == ZombieType.Boss) Great(e.from, e.value * 1.8f, new Color(1.4f, 0.12f, 0.06f));
            fx.Smoke(At(e.from, 0.2f), dust, 5, e.value, 1.1f, 0.6f);
            fx.Chunks(At(e.from, 0.1f), theme.rubble, 10, 0.22f, 4);
            Shake(0.4f, e.from);
        }

        void OnTowerFired(MatchEvent e)
        {
            TowerView v = view.TowerOf(e.id);
            if (v == null) return;
            v.Fire(m.Time);
            switch (v.t.def.kind)
            {
                case TowerKind.Nailgun:
                    Vector3 to = At(e.to, 0.8f), from = v.Muzzle;
                    fx.Segment(from, to, new Color(1.5f, 0.9f, 0.25f, 0.9f), 0.05f, 0.08f);
                    fx.Burst(from, gold, 0.55f, 0.13f);
                    break;
                case TowerKind.Tesla:
                    bool first = (e.from - v.t.pos).sqrMagnitude < 0.01f;
                    Vector3 start = first ? v.Top : At(e.from, 0.9f);
                    fx.Lightning(start, At(e.to, 0.8f), electric, 0.17f, 0.2f);
                    if (first) fx.Flash(v.Top, new Color(0.6f, 0.75f, 1), 6, 22);
                    break;
                case TowerKind.Spikes: break;
                case TowerKind.Freezer:
                    fx.Ring(e.from, e.value, new Color(0.6f, 1.3f, 1.8f, 0.45f), 0.55f);
                    for (int i = 0; i < 7; i++)
                    {
                        Vector2 d = Random.insideUnitCircle.normalized;
                        ref Bit b = ref fx.Add(FxShape.Star, At(e.from + d * 0.4f, 0.4f), new Color(0.75f, 1.1f, 1.3f), 0.42f, 0.5f, false);
                        b.vel = new Vector3(d.x, 0.05f, d.y) * (e.value * 2.6f);
                        b.drag = 2;
                        b.grow = 0.1f;
                    }
                    break;
            }
        }

        // ---- Shared looks

        /// <summary>Lights that go up around a unit.</summary>
        // A wrench flies up from everything that was repaired.
        void Fixed(Vector2 p, float ground)
        {
            Transform wrench = library.Make("wrench", root);
            wrench.localPosition = At(p, ground + 1.2f);
            Vector3 from = wrench.localPosition;
            fx.Run(wrench, 0.8f, (t, k) =>
            {
                t.localPosition = from + Vector3.up * (k * 0.7f);
                t.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(k * 18) * 35);
                t.localScale = Vector3.one * (Mathf.Clamp01(k * 8) * Mathf.Clamp01((1 - k) * 5) * 0.9f);
            });
            Rise(p, new Color(0.4f, 1.7f, 0.6f), 5);
        }

        void Rise(Vector2 p, Color c, int count)
        {
            for (int i = 0; i < count; i++)
            {
                Vector2 d = Random.insideUnitCircle * 0.6f;
                ref Bit b = ref fx.Add(i % 3 == 0 ? FxShape.Star : FxShape.Dot, At(p + d, Random.Range(0.1f, 0.9f)), c, Random.Range(0.1f, 0.26f), Random.Range(0.5f, 1));
                b.vel = new Vector3(0, Random.Range(1f, 2.6f), 0);
                b.grow = 0.04f;
                b.fadeIn = 0.15f;
            }
        }

        void Explode(Vector2 p, float radius, float shake)
        {
            fx.Smoke(At(p, 0.6f), new Color(0.13f, 0.12f, 0.17f, 0.9f), 5, radius * 0.7f, 1.3f, 0.7f, 1);
            fx.Fire(At(p, 0.5f), 7, radius * 0.4f, 1.2f, 0.35f);
            fx.Dots(At(p, 0.7f), new Color(1.6f, 0.35f, 0.06f), radius * 2.4f, false, 0.33f);
            fx.Shards(At(p, 0.7f), new Color(1.5f, 0.8f, 0.15f), 8, 7);
            fx.Burst(At(p, 0.8f), new Color(1.5f, 0.55f, 0.1f), radius * 1.9f, 0.25f);
            fx.Ring(p, radius, new Color(1.5f, 0.6f, 0.15f, 1), 0.33f);
            fx.Sparks(At(p, 0.5f), gold, 9, 8, 0.13f, 0.4f);
            fx.Chunks(At(p, 0.2f), theme.rubble, 8, 0.2f, 5);
            fx.Flash(At(p, 1.2f), new Color(1, 0.6f, 0.28f), radius * 4, 55, 0.3f);
            Shake(shake, p);
        }
    }
}
