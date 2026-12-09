using Misc;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace GameLogic
{
    public class CarCameraControls : MonoBehaviour
    {
        public static float orbitAxisValue;
        
        void Update()
        {
            orbitAxisValue = 0f;
            
            if (!HandleKeyboard())
                HandleGamepad();
        }

        private bool HandleKeyboard()
        {
            if (!ControlsUtils.TryGetKeyboard(out Keyboard keyboard))
                return false;

            // turn left
            if (ControlsUtils.IsKeyPressed(keyboard.qKey))
                orbitAxisValue -= 1f;
            
            // turn right
            if (ControlsUtils.IsKeyPressed(keyboard.eKey))
                orbitAxisValue += 1f;

            return orbitAxisValue != 0f;
        }

        private void HandleGamepad()
        {
            if (!ControlsUtils.TryGetGamepad(out Gamepad gamepad))
                return;
            
            // turn left/right
            AxisControl axisControlX = gamepad.rightStick?.x;
            if (axisControlX != null && axisControlX.value != 0f)
                orbitAxisValue = axisControlX.value;
        }
    }
}
