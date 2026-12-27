using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UIElements;

namespace TD.Presentation
{
    /// <summary>Keyboard and mouse shortcuts shared by both sides.</summary>
    public static class Pc
    {
        static readonly Key[] digits = { Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4 };
        static readonly Key[] orders = { Key.Q, Key.E };
        static readonly Key[] skills = { Key.Q, Key.E, Key.R };

        public static bool Ready => Keyboard.current != null && Mouse.current != null;
        public static Vector2 Mouse2D => Mouse.current.position.ReadValue();
        public static ButtonControl Left => Mouse.current.leftButton;
        public static ButtonControl Right => Mouse.current.rightButton;

        public static bool Down(Key k) => Keyboard.current[k].wasPressedThisFrame;
        public static bool Held(Key k) => Keyboard.current[k].isPressed;

        public static int Digit() => Pressed(digits);
        public static int Order() => Pressed(orders);
        public static int Skill() => Pressed(skills);

        static int Pressed(Key[] keys)
        {
            for (int i = 0; i < keys.Length; i++) if (Down(keys[i])) return i;
            return -1;
        }

        public static Vector2 Move()
        {
            float x = Axis(Key.A, Key.LeftArrow, Key.D, Key.RightArrow), y = Axis(Key.S, Key.DownArrow, Key.W, Key.UpArrow);
            return Vector2.ClampMagnitude(new Vector2(x, y), 1);
        }

        static float Axis(Key a, Key a2, Key b, Key b2) => (Held(b) || Held(b2) ? 1 : 0) - (Held(a) || Held(a2) ? 1 : 0);

        public static bool OverUi(VisualElement root)
        {
            if (root.panel == null) return false;
            Vector2 p = Mouse2D;
            return root.panel.Pick(RuntimePanelUtils.ScreenToPanel(root.panel, new Vector2(p.x, Screen.height - p.y))) != null;
        }

        /// <summary>Free flight for the commander and the spectator.</summary>
        public static void Fly(CameraRig rig, float dt, bool overUi)
        {
            float scroll = overUi ? 0 : Mouse.current.scroll.ReadValue().y;
            rig.Fly(Move() * dt * 0.9f, Mathf.Clamp(scroll, -1, 1));
        }
    }
}
