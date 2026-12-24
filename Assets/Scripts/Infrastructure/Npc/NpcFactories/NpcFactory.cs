using Bloodsuckers.Scenarios;
using Dreams.Features.NpcPatrolWayPoint;
using Dreams.Platform.NpcAssetManagement;
using Dreams.Platform.NpcStaticDataService;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using VContainer;

namespace Bloodsuckers.Infrastructure
{
    internal sealed class NpcFactory : INpcFactory
    {
        private readonly INpcAssetProvider _npcAssetProvider;
        private readonly INpcStaticData _staticData;
        private readonly IPeasantNpcCreator _peasantCreator;

        [Inject]
        internal NpcFactory(
            INpcAssetProvider npcAssetProvider,
            INpcStaticData npcStaticData,
            IPeasantNpcCreator peasantNpcCreator)
        {
            _npcAssetProvider = npcAssetProvider;
            _staticData = npcStaticData;
            _peasantCreator = peasantNpcCreator;
        }

        public NpcPresenter CreateNpc(NpcType type, Vector3 at, IWayPoint[] patrolPoints)
        {
            NpcGameConfig config =
                _staticData.GetNpcGameConfig();

            switch (type)
            {
                case NpcType.Peasant:
                    return _peasantCreator
                        .CreatePeasant(config, at: at, patrolPoints);
                default:
                    return null;
            }
        }

        public NpcSpawnPoint CreateNpcSpawnPoint(
            NpcType type,
            Vector3 position,
            List<NpcWayPointData> wayPoints)
        {
            NpcSpawnPoint spawnPoint =
                _npcAssetProvider
                .Instantiate(AssetPaths.NpcSpawnPointPrefabPath, position)
                .GetComponent<NpcSpawnPoint>();

            IWayPoint[] points = wayPoints
                .Select(x =>
                {
                    WayPoint wayPoint = CreateNpcPatrolWayPoint(x.Position);
                    wayPoint.transform.SetParent(spawnPoint.transform);

                    return wayPoint;
                })
                .ToArray();

            spawnPoint.Construct(this, type, points);

            return spawnPoint;
        }

        private WayPoint CreateNpcPatrolWayPoint(Vector3 at) =>
            _npcAssetProvider
                .Instantiate(AssetPaths.NpcPatrolWayPointPrefabPath, at)
                .GetComponent<WayPoint>();
    }
}