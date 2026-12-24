using Bloodsuckers.Scenarios;
using Dreams.Features.NpcPatrolWayPoint;
using Dreams.Platform.NpcStaticDataService;
using UnityEngine;

namespace Bloodsuckers.Infrastructure
{
    public sealed class NpcSpawnPoint : MonoBehaviour
    {
        private INpcFactory _npcFactory;

        private NpcType _type;
        private IWayPoint[] _wayPoints;

        internal void Construct(
            INpcFactory npcFactory,
            NpcType type,
            IWayPoint[] wayPoints)
        {
            _npcFactory = npcFactory;
            _wayPoints = wayPoints;
            _type = type;
        }

        internal NpcPresenter Spawn() =>
            _npcFactory.CreateNpc(
                _type, transform.position, _wayPoints);
    }
}