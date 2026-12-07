using Misc;
using UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace GameLogic
{
    [DefaultExecutionOrder((int)ExecutionOrder.Controls)]
    public class CarControls : MonoBehaviour
    {
        public static Vector3 currentVector = Vector3.zero;

        [SerializeField] public ControlsPressDisplay m_left;
        [SerializeField] public ControlsPressDisplay m_right;
        [SerializeField] public ControlsPressDisplay m_up;
        [SerializeField] public ControlsPressDisplay m_down;
        
        void Update()
        {
            // direction vector need to be reset before handling the controls
            currentVector = Vector3.zero;
            
           if (!HandleKeyboard())
               HandleGamepad();
        }

        private bool HandleKeyboard()
        {
            Keyboard keyboard = Keyboard.current;
            
            // if no keyboard is detected, do nothing
            if (keyboard == null)
                return false;

            bool anyKeyPressed = false;
            
            // left
            if (IsKeyPressed(keyboard.aKey, keyboard.leftArrowKey))
            {
                currentVector.x -= 1f;
                m_left.pressed = true;
                anyKeyPressed = true;
            }
            else
                m_left.pressed = false;

            // right
            if (IsKeyPressed(keyboard.dKey, keyboard.rightArrowKey))
            {
                currentVector.x += 1f;
                m_right.pressed = true;
                anyKeyPressed = true;
            }
            else
                m_right.pressed = false;

            // up
            if (IsKeyPressed(keyboard.wKey, keyboard.upArrowKey))
            {
                currentVector.z += 1f;
                m_up.pressed = true;
                anyKeyPressed = true;
            }
            else
                m_up.pressed = false;

            // down
            if (IsKeyPressed(keyboard.sKey, keyboard.downArrowKey))
            {
                currentVector.z -= 1f;
                m_down.pressed = true;
                anyKeyPressed = true;
            }
            else
                m_down.pressed = false;

            return anyKeyPressed;
        }
        
        private void HandleGamepad()
        {
            Gamepad gamepad = Gamepad.current;

            // if no gamepad is detected, do nothing
            if (gamepad == null)
                return;

            // left/right steering with left stick
            AxisControl axisControlX = gamepad.leftStick?.x;
            if (axisControlX != null && axisControlX.value != 0f)
            {
                currentVector.x = axisControlX.value;
                m_left.pressed = currentVector.x < 0f;
                m_right.pressed = currentVector.x > 0f;
            }
            else
            {
                m_left.pressed = false;
                m_right.pressed = false;
            }

            // acceleration with right trigger
            AxisControl axisControlRT = gamepad.rightTrigger;
            if (axisControlRT is { value: > 0f })
            {
                currentVector.z = axisControlRT.value;
                m_up.pressed = true;
            }
            else
                m_up.pressed = false;

            // deceleration/backwards with left trigger
            AxisControl axisControlLT = gamepad.leftTrigger;
            if (axisControlLT is { value: > 0f })
            {
                currentVector.z = -axisControlLT.value;
                m_down.pressed = true;
            }
            else
                m_down.pressed = false;
        }

        private bool IsKeyPressed(params KeyControl[] keys)
        {
            foreach (KeyControl key in keys)
            {
                if (key is { isPressed: true })
                    return true;
            }

            return false;
        }
    }
}
