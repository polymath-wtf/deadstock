using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TD.Presentation
{
    /// <summary>Short helpers to build UI Toolkit trees from code. Looks are in Game.uss. Texts are translated here, see Lang.</summary>
    public static class Ui
    {
        /// <summary>Where icons come from. Set by the entry point of a scene.</summary>
        public static ModelLibrary Library;
        /// <summary>Called for every button: "click", "hover". Set by the sound system.</summary>
        public static Action<string> Sound;

        public static T With<T>(this T e, VisualElement parent, string classes) where T : VisualElement
        {
            foreach (string c in classes.Split(' ')) if (c.Length > 0) e.AddToClassList(c);
            parent.Add(e);
            return e;
        }

        /// <summary>A container that lets clicks through to the store.</summary>
        public static VisualElement Area(VisualElement parent, string classes) =>
            new VisualElement { pickingMode = PickingMode.Ignore }.With(parent, classes);

        public static VisualElement Box(VisualElement parent, string classes) => new VisualElement().With(parent, classes);

        /// <summary>A dark plate with cut corners and a thin edge.</summary>
        public static VisualElement Plate(VisualElement parent, string classes = "")
        {
            VisualElement e = Box(parent, "plate " + classes);
            Area(e, "plate-line");
            return e;
        }

        public static Label Text(VisualElement parent, string text, string classes = "") =>
            new Label(text.T()) { pickingMode = PickingMode.Ignore }.With(parent, classes);

        public static Button Button(VisualElement parent, string text, Action click, string classes = "")
        {
            // Not focusable: Space and Enter belong to the game, not to the last clicked button.
            var b = new Button(() => { Sound?.Invoke("ui/click"); click(); }) { text = text.T(), focusable = false };
            b.RemoveFromClassList(UnityEngine.UIElements.Button.ussClassName);
            b.RegisterCallback<PointerEnterEvent>(e => { if (b.enabledSelf) Sound?.Invoke("ui/hover"); });
            return b.With(parent, "btn " + classes);
        }

        /// <summary>Makes any element a button.</summary>
        public static T Click<T>(this T e, Action click) where T : VisualElement
        {
            e.AddManipulator(new Clickable(() => { Sound?.Invoke("ui/click"); click(); }));
            e.RegisterCallback<PointerEnterEvent>(_ => Sound?.Invoke("ui/hover"));
            return e;
        }

        public static VisualElement Icon(VisualElement parent, string id, string classes = "") => Area(parent, "icon " + classes).Pic(id);

        public static VisualElement Pic(this VisualElement e, string id)
        {
            if (e.userData as string == id) return e;
            e.userData = id;
            Texture2D t = id != null && Library != null ? Library.IconOf(id) : null;
            e.style.backgroundImage = t != null ? new StyleBackground(t) : new StyleBackground(StyleKeyword.None);
            return e;
        }

        public static void Show(this VisualElement e, bool on) => e.style.display = on ? DisplayStyle.Flex : DisplayStyle.None;
        public static void Set(this TextElement e, string text)
        {
            text = text.T();
            if (e.text != text) e.text = text;
        }

        public static string Clock(float seconds)
        {
            int s = Mathf.Max(0, Mathf.CeilToInt(seconds));
            return $"{s / 60}:{s % 60:00}";
        }

        /// <summary>A row of stars: lit ones, and dark ones up to the limit.</summary>
        public static VisualElement Stars(VisualElement parent, int lit, int all)
        {
            VisualElement line = Area(parent, "stars");
            for (int i = 0; i < all; i++) Icon(line, i < lit ? "ui/star" : "ui/star_off", "star");
            return line;
        }

        /// <summary>Removes and adds a class in the next frame, so its transition plays from the start.</summary>
        public static void Play(this VisualElement e, string name, long after = 20)
        {
            e.RemoveFromClassList(name);
            e.schedule.Execute(() => e.AddToClassList(name)).StartingIn(after);
        }

        // ---- Tips

        /// <summary>A small window with an explanation while the pointer is over the element.</summary>
        public static T Tip<T>(this T e, Func<(string title, string text)> read) where T : VisualElement
        {
            VisualElement tip = null;
            VisualElement bottom = null;
            EventCallback<GeometryChangedEvent> reposition = null;
            void Close(EventBase _)
            {
                if (bottom != null) bottom.UnregisterCallback(reposition);
                tip?.RemoveFromHierarchy();
                tip = null;
                bottom = null;
            }
            e.RegisterCallback<PointerEnterEvent>(_ =>
            {
                Close(null);
                VisualElement root = e;
                while (root.parent != null && !root.ClassListContains("root"))
                {
                    if (root.ClassListContains("bottom")) bottom = root;
                    root = root.parent;
                }
                (string title, string text) = read();
                tip = Plate(root, "tip");
                tip.pickingMode = PickingMode.Ignore;
                tip.style.visibility = Visibility.Hidden;
                Text(tip, title, "tip-title");
                if (!string.IsNullOrEmpty(text)) Text(tip, text, "tip-text");
                VisualElement window = tip;
                reposition = g =>
                {
                    Rect at = root.WorldToLocal(e.worldBound), area = root.layout;
                    float w = window.layout.width, h = window.layout.height;
                    float above = bottom != null ? bottom.layout.yMin : at.yMin;
                    window.style.left = Mathf.Clamp(at.center.x - w / 2, 8, area.width - w - 8);
                    window.style.top = above - h - 10 > 8 ? above - h - 10 : Mathf.Min(at.yMax + 10, area.height - h - 8);
                    window.style.visibility = Visibility.Visible;
                };
                tip.RegisterCallback(reposition);
                bottom?.RegisterCallback(reposition);
            });
            e.RegisterCallback<PointerLeaveEvent>(Close);
            e.RegisterCallback<DetachFromPanelEvent>(Close);
            return e;
        }
    }

    public sealed class UiBar
    {
        public readonly VisualElement root;
        readonly VisualElement fill, lag;
        readonly Label label;

        public UiBar(VisualElement parent, Color color, string classes = "")
        {
            root = Ui.Area(parent, "bar " + classes);
            lag = Ui.Area(root, "bar-fill bar-lag");
            fill = Ui.Area(root, "bar-fill");
            fill.style.backgroundColor = color;
            Ui.Area(root, "bar-sheen");
            label = Ui.Text(root, "", "bar-text");
        }

        public void Color(Color c) => fill.style.backgroundColor = c;

        public void Set(float share, string text = "")
        {
            fill.style.width = lag.style.width = Length.Percent(Mathf.Clamp01(share) * 100);
            label.Set(text);
        }
    }

    /// <summary>A picture with a hotkey: skill, tower, horde card, order.</summary>
    public sealed class UiSlot
    {
        public readonly VisualElement root;
        readonly VisualElement face, pic, shade, stars, padlock;
        readonly Label key, number, badge, title;
        int shownStars = -1;
        bool cooling;

        public UiSlot(VisualElement parent, string hotkey = null, Action click = null)
        {
            root = Ui.Box(parent, "slot");
            if (click != null) root.With(parent, "click").Click(click);
            face = Ui.Area(root, "slot-face");
            pic = Ui.Icon(face, null, "slot-pic");
            shade = Ui.Area(face, "slot-shade");
            Ui.Area(shade, "slot-shade-in");
            Ui.Area(face, "slot-line");
            padlock = Ui.Icon(face, "ui/lock", "slot-lock");
            padlock.Show(false);
            number = Ui.Text(face, "", "slot-num");
            stars = Ui.Area(face, "stars");
            badge = Ui.Text(face, "", "badge");
            key = Ui.Text(face, hotkey ?? "", "key");
            key.Show(!string.IsNullOrEmpty(hotkey));
            title = Ui.Text(root, "", "slot-name");
        }

        public UiSlot Set(string icon, string name, string info = "", bool on = false, bool usable = true)
        {
            pic.Pic(icon);
            title.Set(name);
            badge.Set(info);
            badge.Show(!string.IsNullOrEmpty(info));
            root.EnableInClassList("on", on);
            root.EnableInClassList("off", !usable);
            return this;
        }

        public void Hotkey(string text) => key.Set(text);

        public UiSlot Locked(bool on)
        {
            padlock.Show(on);
            root.EnableInClassList("locked", on);
            return this;
        }

        public UiSlot Stars(int lit, int all = 0)
        {
            if (shownStars == lit * 10 + all) return this;
            shownStars = lit * 10 + all;
            stars.Clear();
            for (int i = 0; i < Mathf.Max(lit, all); i++) Ui.Icon(stars, i < lit ? "ui/star" : "ui/star_off", "star");
            return this;
        }

        /// <summary>The dark part goes down while the thing recharges, and the frame flashes at the end.</summary>
        public UiSlot Cooldown(float seconds, float full, bool numbers = true)
        {
            shade.style.height = Length.Percent(full > 0 ? Mathf.Clamp01(seconds / full) * 100 : 0);
            number.Set(numbers && seconds > 0 ? seconds < 1 ? "." + Mathf.FloorToInt(seconds * 10) : Mathf.CeilToInt(seconds).ToString() : "");
            if (cooling && seconds <= 0)
            {
                root.AddToClassList("flash");
                root.schedule.Execute(() => root.RemoveFromClassList("flash")).StartingIn(420);
            }
            cooling = seconds > 0;
            return this;
        }
    }
}
