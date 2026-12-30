using TD.Features;
using TD.Infrastructure;
using TD.Presentation;
using TD.Shared;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TD.App
{
    /// <summary>Lives through all scenes: data, profile, the next match. Every scene can also be started on its own.</summary>
    public sealed class GameApp : MonoBehaviour
    {
        const string MenuScene = "MainMenu", MatchScene = "Match";
        const float LessonPrep = 40;

        [SerializeField] GameDatabase database;
        [SerializeField] ModelLibrary library;
        [SerializeField] LevelThemeDef[] themes;

        static GameApp instance;

        public GameDatabase Db => database;
        public ModelLibrary Library => library;
        public LevelThemeDef[] Themes => themes;
        /// <summary>Style of the next match.</summary>
        public LevelThemeDef Theme { get; private set; }
        public PlayerProfile Profile { get; private set; }
        public MatchConfig Match { get; private set; }

        ProfileStore store;

        public static GameApp Get(GameApp prefab)
        {
            if (instance != null) return instance;
            instance = Instantiate(prefab);
            DontDestroyOnLoad(instance.gameObject);
            instance.Init();
            return instance;
        }

        void Init()
        {
            Application.targetFrameRate = 120;
            Lang.Load();
            DisplaySettings.Apply();
            Ui.Library = Library;
            GameSound.Init(Library);
            store = new ProfileStore(new LocalSaveStorage());
            Profile = store.Load();
            MetaRules.Validate(Db, Profile);
            // The Match scene opened directly in the Editor starts a hero match.
            Match = MakeConfig(ControllerKind.Human, ControllerKind.Bot, 0);
        }

        public void Save() => store.Save(Profile);

        public void ResetProfile()
        {
            store.Reset();
            Profile = store.Load();
            OpenMenu();
        }

        public void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        public void OpenMenu() => SceneManager.LoadScene(MenuScene);

        public void Play(ControllerKind hero, ControllerKind horde, int seed)
        {
            Match = MakeConfig(hero, horde, seed);
            SceneManager.LoadScene(MatchScene);
        }

        public void PlayAgain() => Play(Match.hero, Match.zombie, 0);

        /// <summary>The same store from the start.</summary>
        public void Restart() => Play(Match.hero, Match.zombie, Match.seed);

        static bool Lesson(ControllerKind kind, Side side) => kind == ControllerKind.Human && !Tutorial.Seen(side);

        /// <summary>The bot gets a loadout worth the points the player spent.</summary>
        MatchConfig MakeConfig(ControllerKind hero, ControllerKind horde, int seed)
        {
            if (seed == 0) seed = Random.Range(1, 1000000);
            // An empty choice means a surprise. The style never changes the rules, so it is not a part of the match config.
            Theme = System.Array.Find(themes, t => t.id == Profile.theme) ?? themes[seed % themes.Length];
            int points = hero == ControllerKind.Human ? Profile.hero.Power(Db) : horde == ControllerKind.Human ? Profile.horde.Power(Db) : Db.balance.powerBudget;
            return new MatchConfig
            {
                seed = seed,
                hero = hero,
                zombie = horde,
                powerBudget = Db.balance.powerBudget,
                heroLoadout = hero == ControllerKind.Human ? Profile.hero.Clone() : BotLoadouts.Hero(Db, points, seed * 7 + 1),
                hordeLoadout = horde == ControllerKind.Human ? Profile.horde.Clone() : BotLoadouts.Horde(Db, points, seed * 7 + 2),
                extraPrep = Lesson(hero, Side.Hero) || Lesson(horde, Side.Zombie) ? LessonPrep : 0,
                allowDebug = Debug.isDebugBuild
            };
        }
    }
}
