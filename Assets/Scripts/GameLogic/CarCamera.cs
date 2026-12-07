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

        private Vector3 m_position;
        private Quaternion m_rotation;

        protected override void Awake()
        {
            base.Awake();
            m_position = transform.position;
            m_rotation = transform.rotation;
        }

        private void FixedUpdate()
        {
            float deltaTime = Time.fixedDeltaTime;

            // set position
            m_position = Vector3.Lerp(transform.position, m_target.position, Mathf.Clamp01(deltaTime * m_moveDamping));
            
            // rotation 
            float currentYaw = transform.eulerAngles.y;
            float targetYaw = m_target.eulerAngles.y;
            float newYaw = Mathf.LerpAngle(currentYaw, targetYaw, Mathf.Clamp01(deltaTime * m_rotationDamping));

            // rotation clamp
            float remaining = Mathf.DeltaAngle(newYaw, targetYaw);
            float clampedRemaining = Mathf.Clamp(remaining, -m_maxAngleFromBehind, m_maxAngleFromBehind);
            newYaw = targetYaw - clampedRemaining;

            // set rotation
            m_rotation = Quaternion.Euler(0f, newYaw, 0f);
        }

        private void LateUpdate()
        {
            transform.position = m_position;
            transform.rotation = m_rotation;
        }
    }
}