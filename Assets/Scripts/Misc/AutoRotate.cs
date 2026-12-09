using UnityEngine;

namespace Misc
{
    public class AutoRotate : CachedTransformMonoBehaviour
    {
        [SerializeField] private Vector3 m_speed = Vector3.right * 720f;
        [SerializeField] private Vector3 m_currentEulerAngles = Vector3.zero;

        public float speedRatio = 1f;

        void Update()
        {
            Vector3 speed = m_speed * speedRatio;
            float deltaTime = Time.deltaTime;
            m_currentEulerAngles.x += speed.x * deltaTime;
            while (m_currentEulerAngles.x >= 360f) m_currentEulerAngles.x -= 360f;
            while (m_currentEulerAngles.x < 0f) m_currentEulerAngles.x += 360f;
            m_currentEulerAngles.y += speed.y * deltaTime;
            while (m_currentEulerAngles.y >= 360f) m_currentEulerAngles.y -= 360f;
            while (m_currentEulerAngles.y < 0f) m_currentEulerAngles.y += 360f;
            m_currentEulerAngles.z += speed.z * deltaTime;
            while (m_currentEulerAngles.z >= 360f) m_currentEulerAngles.z -= 360f;
            while (m_currentEulerAngles.z < 0f) m_currentEulerAngles.z += 360f;
            localEulerAngles = m_currentEulerAngles;
        }
    }
}