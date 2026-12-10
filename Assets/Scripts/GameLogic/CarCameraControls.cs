using Misc;
using UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace GameLogic
{
    public class CarCameraControls : MonoBehaviour
    {
        public static float orbitAxisValue;

	    [SerializeField] public ControlsPressDisplay m_orbitRight;
        [SerializeField] public ControlsPressDisplay m_orbitLeft;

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
            {
                orbitAxisValue -= 1f;
                m_orbitLeft.pressed = true;
            }
            else
                m_orbitLeft.pressed = false;

            // turn right
            if (ControlsUtils.IsKeyPressed(keyboard.eKey))
            {
                orbitAxisValue += 1f;
                m_orbitRight.pressed = true;
            }
            else
                m_orbitRight.pressed = false;

            return orbitAxisValue != 0f;
        }

        private void HandleGamepad()
        {
            if (!ControlsUtils.TryGetGamepad(out Gamepad gamepad))
                return;

            // turn left/right
            AxisControl axisControlX = gamepad.rightStick?.x;
            if (axisControlX != null && axisControlX.value != 0f)
            {
                orbitAxisValue = axisControlX.value;
                if (orbitAxisValue > 0f)
                {
                    m_orbitLeft.pressed = false;
                    m_orbitRight.pressed = true;
                }
                else
                {
                    m_orbitLeft.pressed = true;
                    m_orbitRight.pressed = false;
                }
            }
            else
            {
                m_orbitLeft.pressed = false;
                m_orbitRight.pressed = false;
            }
        }
    }
}