using NetworkService;
using Scenarios;
using UnityEngine;

namespace Infrastructure
{
    public sealed class ClientLevelInitializer
    {
        private readonly INetworkService _networkService;
        private readonly PlayerFactory _playerFactory;
        private readonly PlayerUpdaterBehaviour _playerUpdaterBehaviour;

        private PlayerView _localPlayerView;
        private PlayerPresenter _localPlayerPresenter;

        public ClientLevelInitializer(
            INetworkService networkService,
            PlayerUpdaterBehaviour playerUpdaterBehaviour,
            PlayerFactory playerFactory)
        {
            _networkService = networkService;
            _playerUpdaterBehaviour = playerUpdaterBehaviour;
            _playerFactory = playerFactory;

            _networkService.NetworkObjectSpawned += OnNetworkObjectSpawned;
            _networkService.NetworkObjectDespawned += OnNetworkObjectDespawned;
            _networkService.NetworkObjectsCleared += OnNetworkObjectsCleared;
        }

        public void Dispose()
        {
            _networkService.NetworkObjectSpawned -= OnNetworkObjectSpawned;
            _networkService.NetworkObjectDespawned -= OnNetworkObjectDespawned;
            _networkService.NetworkObjectsCleared -= OnNetworkObjectsCleared;

            ClearLocalPlayer();
        }

        private void OnNetworkObjectSpawned(GameObject gameObject, bool isOwner)
        {
            if (!isOwner || gameObject == null)
                return;

            if (!gameObject.TryGetComponent(out PlayerView view))
                return;

            if (_localPlayerView == view)
                return;

            ClearLocalPlayer();

            PlayerPresenter presenter = _playerFactory.CreatePresenter(view);

            _playerUpdaterBehaviour.SetPresenter(presenter);
            presenter.SetLocalControl(true);
        }

        private void OnNetworkObjectDespawned(GameObject gameObject)
        {
            if (gameObject == null || _localPlayerView == null)
                return;

            if (gameObject == _localPlayerView.gameObject)
                ClearLocalPlayer();
        }

        private void OnNetworkObjectsCleared() => 
            ClearLocalPlayer();

        private void ClearLocalPlayer()
        {
            _playerUpdaterBehaviour.SetPresenter(null);

            if (_localPlayerPresenter != null)
                _localPlayerPresenter.SetLocalControl(false);

            _localPlayerPresenter = null;
            _localPlayerView = null;
        }
    }
}