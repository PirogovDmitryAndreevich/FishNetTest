using Bloodsuckers.Infrastructure;
using Dreams.Platform.NpcStaticDataService;
using NetworkService;
using Scenarios;
using System;
using UnityEngine;

namespace Infrastructure
{
    public class MainMenuInitializer : IDisposable
    {
        private Hud _hud;
        private INetworkService _networkService;
        private LevelSceneInitializer _levelInitializer;

        public void Dispose()
        {
            _hud.PlaySelectedLevel -= OnPlay;
            _levelInitializer?.Dispose();
        }

        internal void Init(
            INetworkService networkService,
            INpcFactory npcFactory,
            INpcStaticData npcStaticData,
            LevelGameLoop gameLoop)
        {
            _networkService = networkService;

            _levelInitializer =
                new LevelSceneInitializer(
                    _networkService,
                    npcFactory,
                    npcStaticData,
                    gameLoop);

            var prefabHud = Resources.Load<GameObject>("MainMenu");
            _hud = UnityEngine.Object.Instantiate(prefabHud).GetComponent<Hud>();

            _hud.Initialize(networkService);

            _hud.PlaySelectedLevel += OnPlay;
        }

        internal void OnPlay(string sceneName)
        {
            _networkService.SceneLoadCompleted += OnLevelLoaded;
            _networkService.LoadGameScene(sceneName);
        }

        internal void OnLevelLoaded()
        {
            _networkService.SceneLoadCompleted -= OnLevelLoaded;

            _levelInitializer.InitScene();
        }
    }
}