using Misc;
using UnityEngine;

namespace GameLogic
{
    [DefaultExecutionOrder((int)ExecutionOrder.Character)]
    public class CarCharacter : CachedTransformMonoBehaviour
    {
        [SerializeField] public Rigidbody m_rigidBody;
        [SerializeField] public float m_speed = 20f;
        [SerializeField] public float m_acceleration = 2f;
        [SerializeField] public float m_deceleration = 1f;
        [SerializeField] public float m_steering = 5f;
        [SerializeField] public float m_maxSteerAngle = 160f;
        [SerializeField] public float m_minSteerAngle = 60f;

        private float m_speedRatio;
        private float m_steerRatio;

        public void FixedUpdate()
        {
            m_rigidBody.angularVelocity = Vector3.zero;

            float deltaTime = Time.fixedDeltaTime;
            Vector3 input = CarControls.currentVector;

            // acceleration/deceleration
            float speedTarget = input.z;
            float speedRate = input.z <= 0f ? m_deceleration : m_acceleration;
            m_speedRatio = Mathf.Lerp(m_speedRatio, speedTarget, speedRate * deltaTime);
            float speed = m_speed * m_speedRatio;

            float steerAngleRatio = Mathf.Abs(speed) / m_speed;
            float steerAngleTarget = Mathf.Lerp(m_maxSteerAngle, m_minSteerAngle, steerAngleRatio); 

            // steering
            m_steerRatio = Mathf.Lerp(m_steerRatio, input.x, m_steering * deltaTime);
            float steerAngle = m_steerRatio * m_speedRatio * steerAngleTarget * deltaTime;

            // car rotation
            Quaternion nextRotation = m_rigidBody.rotation * Quaternion.Euler(0f, steerAngle, 0f);
            m_rigidBody.MoveRotation(nextRotation);

            // car velocity
            m_rigidBody.linearVelocity =  nextRotation * Vector3.forward * speed;
        }
    }
}