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

            _playerUpdaterBehaviour.Start(null);
        }

        private void OnNetworkObjectSpawned(GameObject gameObject, bool isOwner)
        {
            if (!isOwner || gameObject == null)
                return;

            if (!gameObject.TryGetComponent(out PlayerView view))
                return;

            PlayerPresenter presenter = _playerFactory.CreatePresenter(view);

            _playerUpdaterBehaviour.Start(presenter);
            presenter.SetLocalControl(true);
        }

        private void OnNetworkObjectDespawned(GameObject gameObject)
        {
            if (gameObject == null)
                return;

            if (!gameObject.TryGetComponent(out PlayerView view))
                return;

            _playerUpdaterBehaviour.Start(null);
        }

        private void OnNetworkObjectsCleared()
        {
            _playerUpdaterBehaviour.Start(null);
        }
    }
}