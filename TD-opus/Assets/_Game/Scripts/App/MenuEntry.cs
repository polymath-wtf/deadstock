using TD.Presentation;
using UnityEngine;
using UnityEngine.UIElements;

namespace TD.App
{
    public sealed class MenuEntry : MonoBehaviour
    {
        [SerializeField] GameApp app;
        [SerializeField] UIDocument document;
        [SerializeField] Light sun;

        MenuStage stage;
        MainMenu menu;

        void Start()
        {
            GameApp game = GameApp.Get(app);
            stage = new MenuStage(transform, game.Library, game.Db, game.Profile, Camera.main, sun);
            menu = new MainMenu(document.rootVisualElement, game.Db, game.Profile, game.Themes, stage)
            {
                onPlay = game.Play,
                onChanged = game.Save,
                onReset = game.ResetProfile
            };
#if !UNITY_WEBGL
            menu.onQuit = game.Quit;
#endif
            GameSound.PlayMusic("music/calm");
        }

        void Update()
        {
            menu?.Frame();
            stage.Frame(Time.unscaledDeltaTime);
            GameSound.Frame(Time.unscaledDeltaTime);
        }

        void OnDestroy() => stage?.Dispose();
    }
}
