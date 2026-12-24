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
        private ServerLevelInitializer _serverLevelInitializer;
        private ClientLevelInitializer _clientLevelInitializer;

        public void Dispose()
        {
            _networkService.SceneLoadCompleted -= OnLevelLoaded;
            _hud.PlaySelectedLevel -= OnPlay;            
            _serverLevelInitializer?.Dispose();
        }

        internal void Init(
            INetworkService networkService,
            INpcFactory npcFactory,
            INpcStaticData npcStaticData,
            LevelGameLoop gameLoop,
            PlayerUpdaterBehaviour playerUpdaterBehaviour)
        {
            _networkService = networkService;

            _networkService.SceneLoadCompleted += OnLevelLoaded;

            PlayerFactory playerFactory = new PlayerFactory();

            _serverLevelInitializer =
                new ServerLevelInitializer(
                    _networkService,
                    npcFactory,
                    npcStaticData,   
                    gameLoop,
                    playerFactory);

            _clientLevelInitializer =
                new ClientLevelInitializer(
                    _networkService,
                    playerUpdaterBehaviour,
                    playerFactory);

            var prefabHud = Resources.Load<GameObject>("MainMenu");
            _hud = UnityEngine.Object.Instantiate(prefabHud).GetComponent<Hud>();

            _hud.Initialize(networkService);

            _hud.PlaySelectedLevel += OnPlay;
        }

        internal void OnPlay(string sceneName) 
        {            
            _networkService.LoadGameScene(sceneName);
        }

        internal void OnLevelLoaded()
        {
            _serverLevelInitializer.Initialize();
        }
    }
}