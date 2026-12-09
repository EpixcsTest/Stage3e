using UnityEngine;
using UnityEngine.InputSystem;

namespace Misc
{
    public class AppLifeCycle : MonoBehaviour
    {
        void Start()
        {
            QualitySettings.vSyncCount = 1;
        }

        private void FixedUpdate()
        {
            if (ControlsUtils.TryGetKeyboard(out Keyboard keyboard) && ControlsUtils.IsKeyPressed(keyboard.escapeKey))
            {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
            }
        }
    }
}