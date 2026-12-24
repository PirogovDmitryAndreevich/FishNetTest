using Dreams.Platform.NpcStaticDataService;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using VContainer;
using VContainer.Unity;

namespace Bloodsuckers.Infrastructure
{
    internal sealed class NpcSceneInitializer : IInitializable
    {
        private readonly INpcStaticData _npcStaticData;
        private readonly INpcFactory _npcFactory;

        [Inject]
        public NpcSceneInitializer(
            INpcStaticData npcStaticData, INpcFactory npcFactory)
        {
            _npcStaticData = npcStaticData;
            _npcFactory = npcFactory;
        }

        public void Initialize()
        {
            _npcStaticData.Load();

            NpcGameConfig config = _npcStaticData.GetNpcGameConfig();
            string sceneKey = SceneManager.GetActiveScene().name;

            InitScene(config, sceneKey);
        }

        private void InitScene(NpcGameConfig config, string sceneKey)
        {
            List<NpcSpawnPoint> npcSpawnPoints = new();

            foreach (NpcLevelData level in config.Levels)
            {
                if (level.LevelKey == sceneKey)
                {
                    foreach (NpcSpawnPointData spawnPointData in level.NpcSpawnPointsData)
                        npcSpawnPoints.Add(
                            _npcFactory
                            .CreateNpcSpawnPoint(
                                spawnPointData.Type,
                                spawnPointData.Position,
                                spawnPointData.WayPoints));

                    break;
                }
            }

            foreach (NpcSpawnPoint spawnPoint in npcSpawnPoints)
                spawnPoint.Spawn();
        }
    }
}