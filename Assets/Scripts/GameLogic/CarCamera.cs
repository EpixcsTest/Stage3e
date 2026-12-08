using Misc;
using UnityEngine;

namespace GameLogic
{
    [DefaultExecutionOrder((int)ExecutionOrder.Camera)]
    public class CarCamera : CachedTransformMonoBehaviour
    {
        [SerializeField] private Camera m_camera;
        [SerializeField] private Transform m_target;
        [SerializeField] private float m_moveDamping = 8f;
        [SerializeField] private float m_rotationDamping = 5f;
        [SerializeField] private float m_maxAngleFromBehind = 30f;
        [SerializeField] private float m_circleSpeed = 10f;
        [SerializeField] private float m_circleRecoveryDamping = 5f;

        private Vector3 m_position;
        private Quaternion m_rotation;
        private float m_currentYawOffset;
        private float m_baseYaw;

        protected override void Awake()
        {
            base.Awake();
            m_position = transform.position;
            m_rotation = transform.rotation;
            m_baseYaw = transform.eulerAngles.y;
        }

        private void FixedUpdate()
        {
            float deltaTime = Time.fixedDeltaTime;

            // set position
            m_position = Vector3.Lerp(transform.position, m_target.position, Mathf.Clamp01(deltaTime * m_moveDamping));

            // rotation (continuous value)
            float targetYaw = m_target.eulerAngles.y;
            float newYaw = m_baseYaw + Mathf.DeltaAngle(m_baseYaw, targetYaw) * Mathf.Clamp01(deltaTime * m_rotationDamping);

            // camera circle
            if (CarCameraControls.axisValue == 0f)
            {
                // shortest arc (no car camera controls axis value)
                m_currentYawOffset = Mathf.DeltaAngle(0f, m_currentYawOffset);

                // rotation clamp
                if (Mathf.Abs(m_currentYawOffset) < 1e-5f)
                {
                    m_currentYawOffset = 0f;

                    float remaining = Mathf.DeltaAngle(newYaw, targetYaw);
                    float clampedRemaining = Mathf.Clamp(remaining, -m_maxAngleFromBehind, m_maxAngleFromBehind);
                    newYaw = targetYaw - clampedRemaining;
                }
                else
                    m_currentYawOffset = Mathf.Lerp(m_currentYawOffset, 0f, Mathf.Clamp01(deltaTime * m_circleRecoveryDamping));
            }
            else
                m_currentYawOffset += CarCameraControls.axisValue * m_circleSpeed * deltaTime;

            m_baseYaw = newYaw;

            // set rotation
            m_rotation = Quaternion.Euler(0f, newYaw + m_currentYawOffset, 0f);
        }

        private void LateUpdate()
        {
            transform.position = m_position;
            transform.rotation = m_rotation;
        }
    }
}