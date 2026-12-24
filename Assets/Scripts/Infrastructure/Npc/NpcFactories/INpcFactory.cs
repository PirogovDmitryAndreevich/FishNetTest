using Bloodsuckers.Scenarios;
using Dreams.Features.NpcPatrolWayPoint;
using Dreams.Platform.NpcStaticDataService;
using System.Collections.Generic;
using UnityEngine;

namespace Bloodsuckers.Infrastructure
{
    public interface INpcFactory
    {
        NpcPresenter CreateNpc(
            NpcType type, Vector3 at,
            IWayPoint[] patrolPoints);

        NpcSpawnPoint CreateNpcSpawnPoint(
            NpcType type, Vector3 position,
            List<NpcWayPointData> wayPoints);
    }
}