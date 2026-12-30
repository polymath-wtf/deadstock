using TD.Features;
using TD.Presentation;
using TD.Shared;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace TD.App
{
    /// <summary>Joins the simulation, the view and the input, and gives the simulation its fixed ticks.</summary>
    public sealed class MatchRunner : MonoBehaviour
    {
        const float ResultDelay = 1.6f;

        [SerializeField] GameApp app;
        [SerializeField] UIDocument document;
        [SerializeField] CameraRig rig;
        [SerializeField] Light sun;

        GameApp game;
        MatchView view;
        MatchHud hud;
        AudioView sound;
        HeroInput hero;
        CommanderInput commander;
        float left, tickMs, endedFor;
        bool resultShown;

        public MatchSim Sim { get; private set; }
        public float Speed { get; set; } = 1;

        void Start()
        {
            game = GameApp.Get(app);
            Sim = MatchFactory.Create(game.Db, game.Match);
            var heroHuman = Sim.heroController as HumanController;
            var hordeHuman = Sim.hordeController as HumanController;
            Viewpoint point = heroHuman != null ? Viewpoint.Hero : hordeHuman != null ? Viewpoint.Commander : Viewpoint.Spectator;

            RectInt r = Sim.map.interior;
            rig.Init(point == Viewpoint.Hero ? Sim.hero.pos : r.center, r.min, r.max);
            view = new GameObject("Match View").AddComponent<MatchView>();
            view.Init(Sim, game.Theme, game.Library, point, rig, sun);
            if (heroHuman != null) hero = new HeroInput(Sim, heroHuman, view, rig);
            else if (hordeHuman != null) commander = new CommanderInput(Sim, hordeHuman, view, rig);

            Side side = hordeHuman != null ? Side.Zombie : Side.Hero;
            sound = new AudioView(Sim, view);
            hud = new MatchHud(document.rootVisualElement, Sim, view, rig, heroHuman ?? hordeHuman, hero, commander, new HudActions
            {
                again = game.PlayAgain,
                restart = game.Restart,
                canPause = Sim.config.hero != ControllerKind.Remote && Sim.config.zombie != ControllerKind.Remote,
                menu = game.OpenMenu,
                speed = () => Speed,
                setSpeed = s => Speed = s,
                stats = Stats,
                debug = c => { c.side = side; Sim.Submit(c); }
            });
        }

        void OnDestroy()
        {
            hud?.Dispose();
            sound?.Dispose();
        }

        bool Paused => hud.PauseOpen && Sim.config.hero != ControllerKind.Remote && Sim.config.zombie != ControllerKind.Remote;

        void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            Keys(dt);
            if (Paused) { }
            else if (!Sim.Ended) Advance(dt);
            else if (!resultShown && (endedFor += dt) > ResultDelay) Finish();
            view.Render(Sim.Ended ? 1 : left / MatchSim.TickSeconds, Paused ? 0 : dt * Speed);
            hud.Frame(dt);
            sound.Frame(dt, rig.FloorPoint(new Vector2(Screen.width / 2f, Screen.height / 2f)), hud.PauseOpen);
        }

        void Keys(float dt)
        {
            if (!Pc.Ready) return;
            if (Pc.Down(Key.F1)) hud.ToggleDebug();
            if (Pc.Down(Key.Escape) && !Sim.Ended) hud.TogglePause();
            if (Paused) return;
            if (Pc.Down(Key.G)) hud.ToggleCards();
            bool overUi = Pc.OverUi(document.rootVisualElement), cards = hud.CardsOpen;
            if (cards && Pc.Digit() >= 0) hud.PickCard(Pc.Digit());
            if (hero != null) hero.DigitsTaken = cards;
            if (commander != null) commander.DigitsTaken = cards;
            if (hero != null) hero.Frame(overUi);
            else if (commander != null) commander.Frame(dt, overUi);
            else Pc.Fly(rig, dt, overUi);
        }

        void Advance(float dt)
        {
            left += dt * Speed;
            float start = Time.realtimeSinceStartup;
            int ticks = 0;
            while (left >= MatchSim.TickSeconds && !Sim.Ended)
            {
                hero?.BeforeTick();
                commander?.BeforeTick();
                Sim.Tick();
                left -= MatchSim.TickSeconds;
                ticks++;
            }
            if (ticks > 0) tickMs = Mathf.Lerp(tickMs, (Time.realtimeSinceStartup - start) * 1000 / ticks, 0.1f);
        }

        void Finish()
        {
            resultShown = true;
            MatchReward reward = null;
            if (Sim.config.hero == ControllerKind.Human) reward = MetaRules.ApplyResult(game.Db, game.Profile, Side.Hero, Sim.result);
            else if (Sim.config.zombie == ControllerKind.Human) reward = MetaRules.ApplyResult(game.Db, game.Profile, Side.Zombie, Sim.result);
            if (reward != null) game.Save();
            hud.ShowResult(reward);
        }

        string Stats() =>
            Lang.F($"Магазин {Sim.config.seed}, скорость ×{Speed}\nТик {tickMs:0.00} мс, кадр {Time.smoothDeltaTime * 1000:0.0} мс\n") +
            Lang.F($"Зомби {Sim.zombies.Count}, башен {Sim.towers.Count}\nОчки силы: герой {Sim.config.heroLoadout.Power(game.Db)}, орда {Sim.config.hordeLoadout.Power(game.Db)}");
    }
}
