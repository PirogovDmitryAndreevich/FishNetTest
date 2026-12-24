using Bloodsuckers.Infrastructure;
using Dreams.Platform.NpcStaticDataService;
using NetworkService;
using VContainer;
using VContainer.Unity;

namespace Infrastructure
{
    public class InitialSceneInitializer : IInitializable, ITickable
    {
        private readonly SceneLoader _sceneLoader;
        private readonly INetworkService _networkService;
        private readonly INpcFactory _npcFactory;
        private readonly INpcStaticData _npcStaticData;
        private readonly LevelGameLoop _gameLoop;
        private readonly PlayerUpdaterBehaviour _playerUpdaterBehaviour;
        private MainMenuInitializer _mainMenu;

        [Inject]
        public InitialSceneInitializer(
            SceneLoader sceneLoader,
            INetworkService networkService,
            INpcFactory npcFactory,
            INpcStaticData npcStaticData,
            LevelGameLoop gameLoop,
            PlayerUpdaterBehaviour playerUpdaterBehaviour)
        {
            _sceneLoader = sceneLoader;
            _networkService = networkService;
            _npcFactory = npcFactory;
            _npcStaticData = npcStaticData;
            _gameLoop = gameLoop;
            _playerUpdaterBehaviour = playerUpdaterBehaviour;
        }

        public void Initialize()
        {
            _sceneLoader.Load("MainMenu", InitMainMenu);
        }

        public void Tick()
        {
            _gameLoop.Tick();
            _playerUpdaterBehaviour.Tick();
        }

        private void InitMainMenu()
        {
            _mainMenu = new MainMenuInitializer();

            _mainMenu.Init(
                _networkService,
                _npcFactory,
                _npcStaticData,
                _gameLoop,
                _playerUpdaterBehaviour);
        }
    }
}