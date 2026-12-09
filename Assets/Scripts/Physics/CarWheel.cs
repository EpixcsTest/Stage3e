using GameLogic;
using Misc;
using UnityEngine;

namespace Physics
{
    public class CarWheel : CachedTransformMonoBehaviour
    {
        [SerializeField] private AutoRotate m_wheel;
        [SerializeField] private float m_yOffset = .35f;
        [SerializeField] private float m_damping = 10f;
        [SerializeField] private float m_raycastOffset = .15f;
        [SerializeField] private bool m_isDirectional;
        [SerializeField] private float m_maxAngle = 30f;
        [SerializeField] private bool m_isDrive;

        private float m_targetY;

        public Vector3 unoffsetPosition => transform.localPosition - Vector3.up * m_yOffset;

        public float speedRatio => m_wheel?.speedRatio ?? 0f;

        public void SetSpeedRatio(float baseValue, float driveValue)
        {
            if (m_wheel == null)
                return;

            m_wheel.speedRatio = m_isDrive ? driveValue : baseValue;
        }

        private void LateUpdate()
        {
            UpdateDirection();
            UpdatePosition();
        }

        private void UpdateDirection()
        {
            if (!m_isDirectional)
                return;

            localEulerAngles += new Vector3(0f, CarCharacter.steerRatio * m_maxAngle, 0f);
        }

        private void UpdatePosition()
        {
            Vector3 currentPosition = transform.position;
            Vector3 currentForward = transform.forward;

            m_targetY = float.MinValue;
            bool didCast = Raycast(currentPosition, currentForward, 0f)
                           || Raycast(currentPosition, currentForward, m_raycastOffset)
                           || Raycast(currentPosition, currentForward, -m_raycastOffset);

            if (!didCast)
                return;

            currentPosition.y = Mathf.Lerp(currentPosition.y, m_targetY, m_damping * Time.deltaTime);
            transform.position = currentPosition;
        }

        private bool Raycast(Vector3 originPosition, Vector3 currentForward, float offsetZ)
        {
            const float maxDistance = 10f;
            const int defaultLayerMask = 1 << 0;
            originPosition.y = 1f;

            if (!UnityEngine.Physics.Raycast(originPosition + currentForward * offsetZ, Vector3.down, out RaycastHit hit, maxDistance, defaultLayerMask))
                return false;

            float targetY = hit.point.y + m_yOffset;
            if (targetY > m_targetY)
                m_targetY = targetY;

            return true;
        }
    }
}