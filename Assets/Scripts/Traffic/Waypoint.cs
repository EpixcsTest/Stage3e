using Misc;
using UnityEngine;

namespace Traffic
{
    public class Waypoint : CachedTransformMonoBehaviour
    {
        [SerializeField] private float m_lookAhead = 3f;

        public void ComputeMoveTowards(in FollowWaypointsEntity entity, float deltaTime, float damping, ref AllWaypoints allWaypoints)
        {
            Rigidbody body = entity.rigidbody;
            Vector3 carPosition = body.position;

            bool passed = allWaypoints.CheckForNext(this, carPosition, entity.forward, out Waypoint next);

            Vector3 toNext = next.position - position;
            toNext.y = 0f;
            Vector3 aimPoint = position + toNext.normalized * m_lookAhead;

            Vector3 toAim = aimPoint - carPosition;
            toAim.y = 0f;

            Quaternion nextRotation = body.rotation;
            if (toAim.sqrMagnitude > 1e-4f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(toAim, Vector3.up);
                nextRotation = Quaternion.Slerp(body.rotation, targetRotation, Mathf.Clamp01(deltaTime * damping));
            }

            body.MoveRotation(nextRotation);
            body.linearVelocity = nextRotation * Vector3.forward * entity.moveSpeed;

            entity.SetWaypoint(passed ? next : this);
        }
    }
}