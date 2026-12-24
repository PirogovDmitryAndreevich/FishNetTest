using UnityEngine;

namespace Dreams.Platform.NpcStaticDataService
{
    public class NpcSpawnPointMark : MonoBehaviour
    {
        [Header("Debug")]
        public Color Color = Color.red;

        [Space]
        public NpcType Type;
        public NpcPatrolWayPointMark[] WayPoints;
    }
}