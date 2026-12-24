using System;
using UnityEngine;

namespace Dreams.Platform.NpcStaticDataService
{
    [Serializable]
    public sealed class NpcWayPointData
    {
        public Vector3 Position;

        public NpcWayPointData(Vector3 position)
        {
            Position = position;
        }
    }
}