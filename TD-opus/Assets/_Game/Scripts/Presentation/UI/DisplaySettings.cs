using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TD.Presentation
{
    /// <summary>Local display preferences, independent of the campaign and the match.</summary>
    public static class DisplaySettings
    {
        const string ModeKey = "td.screen.windowed", HeightKey = "td.screen.height";
        static readonly int[] Heights = { 0, 720, 1080, 1280, 1440 };
        /// <summary>The first start: a window. A smaller monitor gets the largest window that fits.</summary>
        public const bool DefaultWindowed = true;
        public const int DefaultHeight = 1280;
        static bool Windowed => PlayerPrefs.GetInt(ModeKey, DefaultWindowed ? 1 : 0) == 1;
        static int Height => PlayerPrefs.GetInt(HeightKey, DefaultHeight);

        static Vector2Int Desktop()
        {
#if UNITY_STANDALONE && !UNITY_EDITOR
            var display = Screen.mainWindowDisplayInfo;
            if (display.width > 0 && display.height > 0)
                return new Vector2Int(display.width, display.height);
#endif
            var current = Screen.currentResolution;
            return new Vector2Int(current.width, current.height);
        }

        public static Vector2Int Size(Vector2Int desktop, bool windowed, int requested)
        {
            // Allow for the title bar and taskbar when opening a decorated window.
            int limit = windowed ? Mathf.FloorToInt(desktop.y * 0.9f) : desktop.y;
            int height = requested > 0 && requested <= limit && Array.IndexOf(Heights, requested) >= 0
                ? requested : limit;
            return new Vector2Int(Mathf.RoundToInt((float)desktop.x * height / desktop.y), height);
        }

        public static void Apply()
        {
#if UNITY_STANDALONE && !UNITY_EDITOR
            var size = Size(Desktop(), Windowed, Height);
            Screen.SetResolution(size.x, size.y, Windowed ? FullScreenMode.Windowed : FullScreenMode.FullScreenWindow);
#endif
        }

        public static void Controls(VisualElement parent)
        {
            var mode = Ui.Box(parent, "row screen-options");
            Button borderless = null, window = null;
            Label size = null;
            var buttons = new Button[Heights.Length];
            borderless = Ui.Button(mode, "Без рамки", () => Select(false, Height), "grow");
            window = Ui.Button(mode, "В окне", () => Select(true, Height), "grow");
            var line = Ui.Area(parent, "row screen-size");
            Ui.Text(line, "Разрешение", "grow");
            size = Ui.Text(line, "", "accent");
            var choices = Ui.Box(parent, "row screen-options");
            for (int i = 0; i < Heights.Length; i++)
            {
                int h = Heights[i];
                buttons[i] = Ui.Button(choices, h == 0 ? "Авто" : $"{h}p", () => Select(Windowed, h), "small grow");
            }
            Refresh();

            void Select(bool inWindow, int height)
            {
                PlayerPrefs.SetInt(ModeKey, inWindow ? 1 : 0);
                PlayerPrefs.SetInt(HeightKey, height);
                PlayerPrefs.Save();
                Apply();
                Refresh();
            }

            void Refresh()
            {
                var desktop = Desktop();
                bool inWindow = Windowed;
                borderless.EnableInClassList("on", !inWindow);
                window.EnableInClassList("on", inWindow);
                var actual = Size(desktop, inWindow, Height);
                size.Set($"{actual.x} × {actual.y}");
                int selected = actual.y == Height ? Math.Max(0, Array.IndexOf(Heights, Height)) : 0;
                for (int i = 0; i < buttons.Length; i++)
                {
                    buttons[i].SetEnabled(i == 0 || Size(desktop, inWindow, Heights[i]).y == Heights[i]);
                    buttons[i].EnableInClassList("on", i == selected);
                }
            }
        }
    }
}
