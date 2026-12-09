using System;
using Misc;
using UnityEngine;

namespace Physics
{
    public class CarBody : CachedTransformMonoBehaviour
    {
        [SerializeField] private CarWheel[] m_wheels;
        [SerializeField, Range(1e-5f, 30f)] private float m_damping = 20f;

        private Vector3[] m_restPositions;
        private Vector3 m_pivot;
        private Vector3 m_restLocalPosition;
        private Quaternion m_restLocalRotation;
        private int m_count;

        protected override void Awake()
        {
            base.Awake();
            m_count = m_wheels.Length;
            m_restPositions = new Vector3[m_count];
        }

        private void Start()
        {
            m_pivot = Vector3.zero;
            for (int i = 0; i < m_count; i++)
            {
                m_restPositions[i] = m_wheels[i].unoffsetPosition;
                m_pivot += m_restPositions[i];
            }

            m_pivot /= m_count;

            m_restLocalPosition = transform.localPosition;
            m_restLocalRotation = transform.localRotation;
        }

        private void Update()
        {
            ComputePose(out Quaternion tilt, out float lift);

            Vector3 targetPosition = m_pivot + tilt * (m_restLocalPosition - m_pivot) + Vector3.up * lift;

            Vector3 localPosition = transform.localPosition;
            localPosition = Vector3.Lerp(localPosition, targetPosition, Time.deltaTime * m_damping);
            transform.localPosition = localPosition;

            Quaternion localRotation = transform.localRotation;
            localRotation = Quaternion.Slerp(localRotation, tilt * m_restLocalRotation, Time.deltaTime * m_damping);
            transform.localRotation = localRotation;
        }

        private void ComputePose(out Quaternion tilt, out float lift)
        {
            float cx = 0f, cz = 0f, cd = 0f;
            for (int i = 0; i < m_count; i++)
            {
                Vector3 p = m_wheels[i].unoffsetPosition;
                cx += p.x;
                cz += p.z;
                cd += p.y - m_restPositions[i].y;
            }

            cx /= m_count;
            cz /= m_count;
            lift = cd / m_count;

            double sxx = 0, sxz = 0, szz = 0, sxd = 0, szd = 0;
            for (int i = 0; i < m_count; i++)
            {
                Vector3 p = m_wheels[i].unoffsetPosition;
                double dx = p.x - cx;
                double dz = p.z - cz;
                double dd = (p.y - m_restPositions[i].y) - lift;
                sxx += dx * dx;
                sxz += dx * dz;
                szz += dz * dz;
                sxd += dx * dd;
                szd += dz * dd;
            }

            double det = sxx * szz - sxz * sxz;
            if (Math.Abs(det) < 1e-9)
            {
                tilt = Quaternion.identity;
                return;
            }

            float a = (float)((sxd * szz - szd * sxz) / det);
            float b = (float)((szd * sxx - sxd * sxz) / det);

            tilt = Quaternion.FromToRotation(Vector3.up, new Vector3(-a, 1f, -b));
        }
    }
}