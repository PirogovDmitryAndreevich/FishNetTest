using Bloodsuckers.Scenarios;
using Dreams.Features.NpcPatrolWayPoint;
using Dreams.Platform.NpcStaticDataService;
using UnityEngine;

namespace Bloodsuckers.Infrastructure
{
    internal interface IPeasantNpcCreator
    {
        NpcPresenter CreatePeasant(
            NpcGameConfig npcGameConfig,
            Vector3 at,
            IWayPoint[] patrolPoints);
    }
}