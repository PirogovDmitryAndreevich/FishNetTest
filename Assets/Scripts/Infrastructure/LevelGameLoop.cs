using Bloodsuckers.Scenarios;
using NetworkService;

namespace Infrastructure
{
    public sealed class LevelGameLoop
    {
        private readonly INetworkService _networkService;

        private NpcUpdater _npcUpdater;
        private bool _isRunning;

        public LevelGameLoop(INetworkService networkService)
        {
            _networkService = networkService;
        }

        public void Start(NpcUpdater npcUpdater)
        {
            _npcUpdater = npcUpdater;
            _isRunning = true;
        }

        public void Stop()
        {
            _isRunning = false;
            _npcUpdater = null;
        }

        public void Tick()
        {
            if (!_isRunning)
                return;

            if (_networkService.IsHost)
                _npcUpdater.Tick();
        }
    }
}