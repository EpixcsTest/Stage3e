using Misc;
using Physics;
using UnityEngine;

namespace GameLogic
{
    [DefaultExecutionOrder((int)ExecutionOrder.Character)]
    public class CarCharacter : CachedTransformMonoBehaviour
    {
        public static float currentSpeed;
        public static float steerRatio;

        [SerializeField] public Rigidbody m_rigidBody;

        [Header("Velocity")] [SerializeField] public float m_speed = 20f;
        [SerializeField] private float m_acceleration = 2f;
        [SerializeField] private float m_deceleration = 1f;

        [Header("Steering")] [SerializeField] public float m_steering = 5f;
        [SerializeField] private float m_maxSteerAngle = 160f;
        [SerializeField] private float m_minSteerAngle = 60f;

        [Header("Grip")] [SerializeField] public float m_grip = 30f;
        [SerializeField] private float m_driftGrip = 2.5f;

        [Header("Drift")] [SerializeField] public float m_driftSteerMultiplier = 1.6f;
        [SerializeField] private float m_driftDeceleration = .6f;
        [SerializeField] private float m_maxDriftAngle = 55f;
        [SerializeField] private float m_wheelSpeedDamping = 10f;
        [SerializeField] private float m_driftRecovery = .1f;

        [Header("Wheels")] [SerializeField] public CarWheel[] m_wheels;

        [Header("Collision")] [SerializeField] private float m_restitutionStrength = .8f;
        [SerializeField] private float m_restitutionDamping = 2f;

        private float m_speedRatio;
        private float m_driftRatio;
        private float m_moveYaw;
        private float m_currentGrip;
        private float m_currentDriftSteerMultiplier = 1f;
        private Vector3 m_restitution;

        protected override void Awake()
        {
            base.Awake();
            m_moveYaw = m_rigidBody.rotation.eulerAngles.y;
            m_currentGrip = m_grip;
        }

        public void FixedUpdate()
        {
            m_rigidBody.angularVelocity = Vector3.zero;

            float deltaTime = Time.fixedDeltaTime;
            Vector3 input = CarControls.currentVector;
            bool drift = CarControls.drift;

            // acceleration/deceleration
            float speedTarget = input.z;
            float speedRate = input.z <= 0f ? m_deceleration : m_acceleration;
            m_speedRatio = Mathf.Lerp(m_speedRatio, speedTarget, speedRate * deltaTime);

            // drift reduces speed
            m_driftRatio = Mathf.Lerp(m_driftRatio, drift ? 1f : 0f, m_driftDeceleration * deltaTime);

            // compute speed
            float finalSpeedRatio = m_speedRatio * (1f - m_driftRatio);
            currentSpeed = m_speed * finalSpeedRatio;

            float steerAngleRatio = Mathf.Abs(currentSpeed) / m_speed;
            float steerAngleTarget = Mathf.Lerp(m_maxSteerAngle, m_minSteerAngle, steerAngleRatio);

            // drift make the car rotate further
            m_currentDriftSteerMultiplier = drift ? m_driftSteerMultiplier : Mathf.Lerp(m_currentDriftSteerMultiplier, 1f, m_driftRecovery * deltaTime);
            steerAngleTarget *= m_currentDriftSteerMultiplier;

            // steering
            steerRatio = Mathf.Lerp(steerRatio, input.x, m_steering * deltaTime);
            float steerAngle = steerRatio * m_speedRatio * steerAngleTarget * deltaTime;

            // car rotation
            Quaternion nextRotation = m_rigidBody.rotation * Quaternion.Euler(0f, steerAngle, 0f);
            m_rigidBody.MoveRotation(nextRotation);

            // compute drift
            float bodyYaw = nextRotation.eulerAngles.y;
            m_currentGrip = drift ? m_driftGrip : Mathf.Lerp(m_currentGrip, m_grip, m_driftRecovery * deltaTime);
            m_moveYaw = Mathf.LerpAngle(m_moveYaw, bodyYaw, m_currentGrip * deltaTime);

            // clamp drift
            float driftAngle = Mathf.Clamp(Mathf.DeltaAngle(bodyYaw, m_moveYaw), -m_maxDriftAngle, m_maxDriftAngle);
            m_moveYaw = bodyYaw + driftAngle;

            // car velocity
            Vector3 moveDirection = Quaternion.Euler(0f, m_moveYaw, 0f) * Vector3.forward;
            m_rigidBody.linearVelocity = moveDirection * currentSpeed + m_restitution;

            // collision restitution decay
            m_restitution = Vector3.Lerp(m_restitution, Vector3.zero, m_restitutionDamping * deltaTime);

            // wheels rotation speed
            float targetWheelSpeedRatio = Mathf.Max(Mathf.Abs(finalSpeedRatio), Mathf.Abs(driftAngle) / m_maxDriftAngle) * Mathf.Sign(finalSpeedRatio);
            float wheelStep = m_wheelSpeedDamping * deltaTime;
            foreach (CarWheel wheel in m_wheels)
                wheel.SetSpeedRatio(finalSpeedRatio, Mathf.Lerp(wheel.speedRatio, targetWheelSpeedRatio, wheelStep));
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.rigidbody != null)
                return;

            Vector3 normal = Vector3.zero;
            foreach (ContactPoint contact in collision.contacts)
                normal += contact.normal;

            normal.y = 0f;
            normal.Normalize();

            float dot = -Vector3.Dot(normal, transform.forward);
            if (dot <= 0f)
                return;

            m_restitution += normal * currentSpeed * dot * m_restitutionStrength;
            m_speedRatio -= m_speedRatio * dot;
        }
    }
}