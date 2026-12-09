using Misc;
using UnityEngine;

namespace GameLogic
{
    [DefaultExecutionOrder((int)ExecutionOrder.Camera)]
    public class CarCamera : CachedTransformMonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Camera m_camera;
        [SerializeField] private Transform m_target;
        
        [Header("Follow")]
        [SerializeField] private float m_moveDamping = 8f;
        [SerializeField] private float m_rotationDamping = 5f;
        [SerializeField] private float m_maxAngleFromBehind = 30f;
        
        [Header("Orbit")]
        [SerializeField] private float m_orbitSpeed = 180f;
        [SerializeField] private float m_orbitRecoveryDamping = 5f;
        [SerializeField] private float m_orbitPositionDamping = 10f;
        [SerializeField] private float m_orbitRecoverCooldown = 2f;

        private Vector3 m_position;
        private Quaternion m_rotation;
        private float m_orbitYawOffset;
        private float m_baseYaw;
        private float m_orbitPositionRatio;
        private float m_orbitRecoverRemainingCooldown;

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

            // compute position
            Vector3 targetPosition = m_target.position;
            m_position = Vector3.Lerp(transform.position, targetPosition, deltaTime * m_moveDamping);

            // compute rotation (continuous value)
            float targetYaw = m_target.eulerAngles.y;
            float newYaw = m_baseYaw + Mathf.DeltaAngle(m_baseYaw, targetYaw) * deltaTime * m_rotationDamping;

            // camera orbit
            if (CarCameraControls.orbitAxisValue == 0f)
            {
                // compute orbit yaw offset (shortest arc)
                m_orbitYawOffset = Mathf.DeltaAngle(0f, m_orbitYawOffset);

                if (Mathf.Abs(m_orbitYawOffset) < 1e-5f)
                {
                    // orbit position modifier (recover)
                    SetOrbitPositionRatio(0f, deltaTime);
                    
                    m_orbitYawOffset = 0f;

                    // no orbit, apply clamp
                    float remaining = Mathf.DeltaAngle(newYaw, targetYaw);
                    float clampedRemaining = Mathf.Clamp(remaining, -m_maxAngleFromBehind, m_maxAngleFromBehind);
                    newYaw = targetYaw - clampedRemaining;
                }
                else
                {
                    bool canRecoverFromOrbit = false;
                    if (m_orbitRecoverRemainingCooldown > 0f)
                    {
                        m_orbitRecoverRemainingCooldown -= deltaTime;
                        if (m_orbitRecoverRemainingCooldown <= 0f)
                        {
                            m_orbitRecoverRemainingCooldown = 0f;
                            canRecoverFromOrbit = true;
                        }
                    }
                    else
                        canRecoverFromOrbit = true;
                    
                    // recover from camera orbit
                    if (canRecoverFromOrbit)
                    {
                        m_orbitYawOffset = Mathf.Lerp(m_orbitYawOffset, 0f, deltaTime * m_orbitRecoveryDamping);
                        
                        // orbit position modifier (recover)
                        SetOrbitPositionRatio(0f, deltaTime);
                    }
                    else
                    {
                        // orbit position modifier (lock)
                        SetOrbitPositionRatio(1f, deltaTime);
                    }
                }
            }
            else
            {
                m_orbitRecoverRemainingCooldown = m_orbitRecoverCooldown;
                
                // orbit position modifier (lock)
                m_orbitPositionRatio = Mathf.Lerp(m_orbitPositionRatio, 1f, deltaTime * m_orbitPositionDamping);

                // apply camera orbit
                m_orbitYawOffset += CarCameraControls.orbitAxisValue * m_orbitSpeed * deltaTime;
            }

            // apply orbit position modifier
            m_position = Vector3.Lerp(m_position, targetPosition, m_orbitPositionRatio);

            // set rotation
            m_baseYaw = newYaw;
            m_rotation = Quaternion.Euler(0f, newYaw + m_orbitYawOffset, 0f);
        }

        private void LateUpdate()
        {
            transform.position = m_position;
            transform.rotation = m_rotation;
        }

        private void SetOrbitPositionRatio(float targetValue, float deltaTime)
            => m_orbitPositionRatio = Mathf.Lerp(m_orbitPositionRatio, targetValue, deltaTime * m_orbitPositionDamping);
    }
}