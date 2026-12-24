using FishNet.Component.Animating;
using FishNet.Connection;
using FishNet.Managing;
using FishNet.Object;
using System;
using System.Collections.Generic;
using UnityEngine;
using VContainer;

namespace NetworkService
{
    public sealed class FishNetNetworkService : INetworkService, IDisposable
    {
        private readonly FishNetClientController _clientController;
        private readonly FishNetServerController _serverController;
        private readonly FishNetPlayerRegistry _playerRegistry;
        private readonly FishNetPlayersTracker _playersTracker;
        private readonly FishNetSceneLoader _sceneLoader;
        private readonly FishNetNpcRegistry _npcRegistry;

        public event Action<ConnectionState> ConnectionStateChanged;
        public event Action<IReadOnlyList<INetworkPlayerInfo>> PlayersChanged;

        public event Action SceneLoadStarted;
        public event Action<float> SceneLoadProgressChanged;
        public event Action SceneLoadCompleted;

        public event Action<GameObject, bool> NetworkObjectSpawned;
        public event Action<GameObject> NetworkObjectDespawned;
        public event Action NetworkObjectsCleared;

        public event Action<int, int> BloodExtractionRequested;

        public IReadOnlyList<INetworkPlayerInfo> Players =>
            _playersTracker.Players;

        public bool IsHost => _serverController.IsStarted;

        public bool IsConnected => _clientController.IsConnected;

        [Inject]
        public FishNetNetworkService(NetworkManager networkManager)
        {
            _playersTracker =
                new FishNetPlayersTracker(networkManager);

            _clientController =
                new FishNetClientController(networkManager, _playersTracker);

            _serverController =
                new FishNetServerController(networkManager, _playersTracker);

            _sceneLoader =
                new FishNetSceneLoader(networkManager);

            _playerRegistry = new FishNetPlayerRegistry(networkManager);

            _npcRegistry = new FishNetNpcRegistry(networkManager);

            _clientController.ConnectionStateChanged +=
                OnConnectionStateChanged;

            _playersTracker.PlayersChanged +=
                OnPlayersChanged;

            _sceneLoader.SceneLoadStarted +=
                OnSceneLoadStarted;

            _sceneLoader.SceneLoadProgressChanged +=
                OnSceneLoadProgressChanged;

            _sceneLoader.SceneLoadCompleted +=
                OnSceneLoadCompleted;

            _serverController.BloodExtractionRequested +=
                OnBloodExtractionRequested;

            _clientController.NetworkObjectSpawned += OnNetworkObjectSpawned;
            _clientController.NetworkObjectDespawned += OnNetworkObjectDespawned;
            _clientController.NetworkObjectsCleared += OnNetworkObjectsCleared;
        }

        public void Dispose()
        {
            _clientController.ConnectionStateChanged -=
                OnConnectionStateChanged;

            _playersTracker.PlayersChanged -= OnPlayersChanged;

            _sceneLoader.SceneLoadStarted -=
                OnSceneLoadStarted;

            _sceneLoader.SceneLoadProgressChanged -=
                OnSceneLoadProgressChanged;

            _sceneLoader.SceneLoadCompleted -=
                OnSceneLoadCompleted;

            _serverController.BloodExtractionRequested -=
                OnBloodExtractionRequested;

            _clientController.NetworkObjectSpawned -= OnNetworkObjectSpawned;
            _clientController.NetworkObjectDespawned -= OnNetworkObjectDespawned;
            _clientController.NetworkObjectsCleared -= OnNetworkObjectsCleared;

            _clientController.Dispose();
            _serverController.Dispose();
            _playersTracker.Dispose();
            _sceneLoader.Dispose();
        }

        public void StartHost(PlayerType playerType)
        {
            _serverController.StartServer();
            _clientController.StartClient(playerType);
        }

        public void StartClient(PlayerType playerType) => 
            _clientController.StartClient(playerType);

        public void StopConnection()
        {
            _clientController.StopClient();
            _serverController.StopServer();
        }

        public void LoadGameScene(string sceneName) => 
            _sceneLoader.Load(sceneName);

        public void RegisterPlayer(GameObject player, INetworkPlayerInfo playerInfo)
        {
            if (player == null)
                throw new ArgumentNullException(nameof(player));

            if (playerInfo == null)
                throw new ArgumentNullException(nameof(playerInfo));

            NetworkConnection owner =
                _playerRegistry.GetConnection(playerInfo.ClientId);

            NetworkObject networkObject =
                player.GetComponent<NetworkObject>();

            if (networkObject == null)
                throw new InvalidOperationException(
                    $"Player prefab for {playerInfo.PlayerType} has no NetworkObject.");

            _playerRegistry.RegisterNetworkObject(networkObject, owner);
        }

        public int RegisterNpc(GameObject npc)
        {
            if (npc == null)
                throw new ArgumentNullException(nameof(npc));

            NetworkObject networkObject =
                npc.GetComponent<NetworkObject>();

            if (networkObject == null)
                throw new InvalidOperationException(
                    "NPC prefab has no NetworkObject.");

            return _npcRegistry.RegisterNpc(networkObject);
        }

        public void UnregisterNpc(GameObject npc)
        {
            if (npc == null)
                throw new ArgumentNullException(nameof(npc));

            NetworkObject networkObject =
                npc.GetComponent<NetworkObject>();

            if (networkObject == null)
                throw new InvalidOperationException(
                    "NPC has no NetworkObject.");

            _npcRegistry.UnregisterNpc(networkObject);
        }

        public (Action<int> setTrigger, Action<int> resetTrigger) GetNetworkAnimatorTriggerActions(
            GameObject npc)
        {
            if (npc == null)
                throw new ArgumentNullException(nameof(npc));

            NetworkAnimator networkAnimator =
                npc.GetComponent<NetworkAnimator>();

            if (networkAnimator == null)
                throw new InvalidOperationException(
                    "NPC has no NetworkAnimator.");

            return (networkAnimator.SetTrigger, networkAnimator.ResetTrigger);
        }

        public bool IsLocalPlayer(GameObject player) =>
            _clientController.IsOwner(player);

        private void OnConnectionStateChanged(ConnectionState state) => 
            ConnectionStateChanged?.Invoke(state);

        private void OnPlayersChanged(IReadOnlyList<INetworkPlayerInfo> players) => 
            PlayersChanged?.Invoke(players);

        private void OnSceneLoadStarted() => 
            SceneLoadStarted?.Invoke();

        private void OnSceneLoadProgressChanged(float progress) => 
            SceneLoadProgressChanged?.Invoke(progress);

        private void OnSceneLoadCompleted() => 
            SceneLoadCompleted?.Invoke();

        private void OnNetworkObjectSpawned(GameObject gameObject, bool isOwner) =>
            NetworkObjectSpawned?.Invoke(gameObject, isOwner);

        private void OnNetworkObjectDespawned(GameObject gameObject) =>
            NetworkObjectDespawned?.Invoke(gameObject);

        private void OnNetworkObjectsCleared() =>
            NetworkObjectsCleared?.Invoke();

        private void OnBloodExtractionRequested(int clientId, int npcId) =>
            BloodExtractionRequested?.Invoke(clientId, npcId);
    }
}