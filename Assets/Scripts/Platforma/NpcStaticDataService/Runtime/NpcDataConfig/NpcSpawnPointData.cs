using System;
using System.Collections.Generic;
using UnityEngine;

namespace Dreams.Platform.NpcStaticDataService
{
    [Serializable]
    public sealed class NpcSpawnPointData
    {
        public NpcType Type;
        public Vector3 Position;
        public List<NpcWayPointData> WayPoints;

        internal NpcSpawnPointData(
            NpcType type, 
            Vector3 position, 
            List<NpcWayPointData> wayPoints)
        {
            Type = type;
            Position = position;
            WayPoints = wayPoints;
        }
    }
}