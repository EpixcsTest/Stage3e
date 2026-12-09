using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace Misc
{
    public static class ControlsUtils
    {
        public static bool IsKeyPressed(params KeyControl[] keys)
        {
            foreach (KeyControl key in keys)
            {
                if (key is { isPressed: true })
                    return true;
            }

            return false;
        }

        public static bool IsButtonPressed(params ButtonControl[] buttons)
        {
            foreach (ButtonControl button in buttons)
            {
                if (button is { isPressed: true })
                    return true;
            }

            return false;
        }

        public static bool TryGetKeyboard(out Keyboard keyboard)
        {
            keyboard = Keyboard.current;
            return keyboard != null;
        }

        public static bool TryGetGamepad(out Gamepad gamepad)
        {
            gamepad = Gamepad.current;
            return gamepad != null;
        }
    }
}
