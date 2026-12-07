using UnityEngine;

namespace Misc
{
    public class AutoRotate : CachedTransformMonoBehaviour
    {
        [SerializeField] private Vector3 m_speed = Vector3.right * 720f;
        [SerializeField] private Vector3 m_currentEulerAngles = Vector3.zero;
    
        void Update()
        {
            float deltaTime = Time.deltaTime;
            m_currentEulerAngles.x += m_speed.x * deltaTime;
            while (m_currentEulerAngles.x > 360f) m_currentEulerAngles.x -= 360f;
            while (m_currentEulerAngles.x < 0f) m_currentEulerAngles.x += 360f;
            m_currentEulerAngles.y += m_speed.y * deltaTime;
            while (m_currentEulerAngles.y > 360f) m_currentEulerAngles.y -= 360f;
            while (m_currentEulerAngles.y < 0f) m_currentEulerAngles.y += 360f;
            m_currentEulerAngles.z += m_speed.z * deltaTime;
            while (m_currentEulerAngles.z > 360f) m_currentEulerAngles.z -= 360f;
            while (m_currentEulerAngles.z < 0f) m_currentEulerAngles.z += 360f;
            localEulerAngles = m_currentEulerAngles;
        }
    }
}
