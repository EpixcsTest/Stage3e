using Misc;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace GameLogic
{
    public class CarCameraControls : MonoBehaviour
    {
        public static float axisValue;
        
        void Update()
        {
            axisValue = 0f;
            
            if (!HandleKeyboard())
                HandleGamepad();
        }

        private bool HandleKeyboard()
        {
            if (!ControlsUtils.TryGetKeyboard(out Keyboard keyboard))
                return false;

            // turn left
            if (ControlsUtils.IsKeyPressed(keyboard.qKey))
                axisValue += 1f;
            
            // turn right
            if (ControlsUtils.IsKeyPressed(keyboard.eKey))
                axisValue -= 1f;

            return axisValue != 0f;
        }

        private void HandleGamepad()
        {
            if (!ControlsUtils.TryGetGamepad(out Gamepad gamepad))
                return;
            
            // turn left/right
            AxisControl axisControlX = gamepad.rightStick?.x;
            if (axisControlX != null && axisControlX.value != 0f)
                axisValue = -axisControlX.value;
        }
    }
}
