using System;
using Misc;
using UnityEngine;

namespace Traffic
{
    public class AllWaypoints : CachedTransformMonoBehaviour
    {
        private Waypoint[] m_allWaypoints;

        protected override void Awake()
        {
            base.Awake();
            m_allWaypoints = GetComponentsInChildren<Waypoint>();
        }

        public bool CheckForNext(Waypoint current, Vector3 originPosition, Vector3 forwardVector, out Waypoint next)
        {
            if (current != null)
            {
                int index = Array.IndexOf(m_allWaypoints, current);
                int count = m_allWaypoints.Length;
                Waypoint prev = m_allWaypoints[(index - 1 + count) % count];
                next = m_allWaypoints[(index + 1) % count];

                Vector3 incoming = current.position - prev.position;
                Vector3 outgoing = next.position - current.position;
                incoming.y = 0f;
                outgoing.y = 0f;
                
                Vector3 planeNormal = incoming.normalized + outgoing.normalized;
                if (planeNormal.sqrMagnitude < 1e-4f)
                    planeNormal = outgoing;

                Vector3 toCar = originPosition - current.position;
                toCar.y = 0f;

                return Vector3.Dot(toCar, planeNormal) > 0f;
            }

            next = null;
            if (m_allWaypoints == null || m_allWaypoints.Length == 0)
                return false;

            float minSqrDistance = float.MaxValue;
            foreach (Waypoint waypoint in m_allWaypoints)
            {
                if (waypoint == current)
                    continue;
                
                Vector3 vector = waypoint.position - originPosition;
                float sqrDistance = Vector3.SqrMagnitude(vector);
                if (sqrDistance > minSqrDistance)
                    continue;
                
                if (Vector3.Dot(forwardVector, vector.normalized) <= 0)
                    continue;
                
                minSqrDistance = sqrDistance;
                next = waypoint;
            }
            
            return next != null;
        }
    }
}
