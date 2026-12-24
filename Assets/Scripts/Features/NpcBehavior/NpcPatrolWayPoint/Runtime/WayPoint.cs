using UnityEngine;

namespace Dreams.Features.NpcPatrolWayPoint
{
    public sealed class WayPoint : MonoBehaviour, IWayPoint
    {
        public Vector3 Position => transform.position;
    }
}