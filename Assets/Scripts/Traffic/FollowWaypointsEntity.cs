using System;
using Misc;
using UnityEngine;

namespace Traffic
{
    public class FollowWaypointsEntity : CachedTransformMonoBehaviour
    {
        [SerializeField, Range(1e-2f, 100f)] private float m_damping = 5f;
        [SerializeField] private AllWaypoints m_allWaypoints;
        [SerializeField] private float m_moveSpeed = 10f;
        [SerializeField] private Rigidbody m_rigidbody;

        private Waypoint m_currentWaypoint;
        
        public Rigidbody rigidbody => m_rigidbody;
        
        public float moveSpeed => m_moveSpeed;

        public void SetWaypoint(Waypoint waypoint) => m_currentWaypoint = waypoint;

        private void FixedUpdate()
        {
            if (m_currentWaypoint == null)
            {
                m_allWaypoints.CheckForNext(null, transform.position, forward, out Waypoint closest);
                m_currentWaypoint = closest;
            }

            m_rigidbody.angularVelocity = Vector3.zero;
            m_currentWaypoint?.ComputeMoveTowards(this, Time.fixedDeltaTime, m_damping, ref m_allWaypoints);
        }

        private void OnCollisionEnter(Collision _)
        {
            m_rigidbody.linearVelocity = Vector3.zero;
        }
    }
}