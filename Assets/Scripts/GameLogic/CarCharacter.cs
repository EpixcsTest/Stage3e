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
        [SerializeField] public float m_acceleration = 2f;
        [SerializeField] public float m_deceleration = 1f;

        [Header("Steering")] [SerializeField] public float m_steering = 5f;
        [SerializeField] public float m_maxSteerAngle = 160f;
        [SerializeField] public float m_minSteerAngle = 60f;

        [Header("Grip")] [SerializeField] public float m_grip = 30f;
        [SerializeField] public float m_handbrakeGrip = 2.5f;

        [Header("Handbrake")] [SerializeField] public float m_handbrakeSteerMultiplier = 1.6f;
        [SerializeField] public float m_handbrakeDeceleration = .6f;
        [SerializeField] public float m_maxDriftAngle = 55f;
        [SerializeField] public float m_wheelSpeedDamping = 10f;

        [Header("Wheels")] [SerializeField] public CarWheel[] m_wheels;

        private float m_speedRatio;
        private float m_handbrakeRatio;
        private float m_moveYaw;

        protected override void Awake()
        {
            base.Awake();
            m_moveYaw = m_rigidBody.rotation.eulerAngles.y;
        }

        public void FixedUpdate()
        {
            m_rigidBody.angularVelocity = Vector3.zero;

            float deltaTime = Time.fixedDeltaTime;
            Vector3 input = CarControls.currentVector;
            bool handbrake = CarControls.handbrake;

            // acceleration/deceleration
            float speedTarget = input.z;
            float speedRate = input.z <= 0f ? m_deceleration : m_acceleration;
            m_speedRatio = Mathf.Lerp(m_speedRatio, speedTarget, speedRate * deltaTime);

            // handbrake reduces speed
            m_handbrakeRatio = Mathf.Lerp(m_handbrakeRatio, handbrake ? 1f : 0f, m_handbrakeDeceleration * deltaTime);

            // compute speed
            float finalSpeedRatio = m_speedRatio * (1f - m_handbrakeRatio);
            currentSpeed = m_speed * finalSpeedRatio;

            float steerAngleRatio = Mathf.Abs(currentSpeed) / m_speed;
            float steerAngleTarget = Mathf.Lerp(m_maxSteerAngle, m_minSteerAngle, steerAngleRatio);

            // handbrake make the car rotate further
            if (handbrake)
                steerAngleTarget *= m_handbrakeSteerMultiplier;

            // steering
            steerRatio = Mathf.Lerp(steerRatio, input.x, m_steering * deltaTime);
            float steerAngle = steerRatio * m_speedRatio * steerAngleTarget * deltaTime;

            // car rotation
            Quaternion nextRotation = m_rigidBody.rotation * Quaternion.Euler(0f, steerAngle, 0f);
            m_rigidBody.MoveRotation(nextRotation);

            // compute drift
            float bodyYaw = nextRotation.eulerAngles.y;
            float grip = handbrake ? m_handbrakeGrip : m_grip;
            m_moveYaw = Mathf.LerpAngle(m_moveYaw, bodyYaw, grip * deltaTime);

            // clamp drift
            float driftAngle = Mathf.Clamp(Mathf.DeltaAngle(bodyYaw, m_moveYaw), -m_maxDriftAngle, m_maxDriftAngle);
            m_moveYaw = bodyYaw + driftAngle;

            // car velocity
            Vector3 moveDirection = Quaternion.Euler(0f, m_moveYaw, 0f) * Vector3.forward;
            m_rigidBody.linearVelocity = moveDirection * currentSpeed;

            // wheels rotation speed
            float targetWheelSpeedRatio = Mathf.Max(Mathf.Abs(finalSpeedRatio), Mathf.Abs(driftAngle) / m_maxDriftAngle) * Mathf.Sign(finalSpeedRatio);
            float wheelStep = m_wheelSpeedDamping * deltaTime;
            foreach (CarWheel wheel in m_wheels)
                wheel.SetSpeedRatio(finalSpeedRatio, Mathf.Lerp(wheel.speedRatio, targetWheelSpeedRatio, wheelStep));
        }
    }
}