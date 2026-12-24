using FishNet.Managing;
using FishNet.Object;
using FishNet.Transporting;
using System;
using UnityEngine;

namespace NetworkService
{
    internal sealed class FishNetClientController : IDisposable
    {
        private readonly NetworkManager _networkManager;
        private readonly FishNetPlayersTracker _playersTracker;

        private PlayerType _localPlayerType;

        private ConnectionState _connectionState =
            ConnectionState.Disconnected;

        internal event Action<GameObject, bool> NetworkObjectSpawned;
        internal event Action<GameObject> NetworkObjectDespawned;
        internal event Action NetworkObjectsCleared;

        internal event Action<ConnectionState> ConnectionStateChanged;

        internal bool IsConnected =>
            _networkManager.ClientManager.Started;

        internal FishNetClientController(
            NetworkManager networkManager, FishNetPlayersTracker playersTracker)
        {
            _networkManager = networkManager;
            _playersTracker = playersTracker;

            _networkManager.ClientManager.OnClientConnectionState +=
                OnClientConnectionState;

            _networkManager.ClientManager
                .RegisterBroadcast<PlayerTypeChangedBroadcast>(
                    OnPlayerTypeChanged);

            _networkManager.ClientManager.Objects.OnSpawnedAdd += OnSpawned;
            _networkManager.ClientManager.Objects.OnSpawnedRemove += OnDespawned;
            _networkManager.ClientManager.Objects.OnSpawnedClear += OnSpawnedClear;
        }

        public void Dispose()
        {
            _networkManager.ClientManager.OnClientConnectionState -=
                OnClientConnectionState;

            _networkManager.ClientManager
                .UnregisterBroadcast<PlayerTypeChangedBroadcast>(
                    OnPlayerTypeChanged);

            _networkManager.ClientManager.Objects.OnSpawnedAdd -= OnSpawned;
            _networkManager.ClientManager.Objects.OnSpawnedRemove -= OnDespawned;
            _networkManager.ClientManager.Objects.OnSpawnedClear -= OnSpawnedClear;
        }

        internal void StartClient(PlayerType playerType)
        {
            _localPlayerType = playerType;
            _networkManager.ClientManager.StartConnection();
        }

        internal void StopClient() => 
            _networkManager.ClientManager.StopConnection();

        internal bool IsOwner(GameObject gameObject)
        {
            if (gameObject == null)
                throw new ArgumentNullException(nameof(gameObject));

            if (!gameObject.TryGetComponent(
                    out NetworkObject networkObject))
            {
                throw new InvalidOperationException(
                    "GameObject has no NetworkObject.");
            }

            return networkObject.IsOwner;
        }

        private void OnClientConnectionState(ClientConnectionStateArgs args)
        {
            ConnectionState newState = args.ConnectionState switch
            {
                LocalConnectionState.Starting =>
                    ConnectionState.Connecting,

                LocalConnectionState.Started =>
                    ConnectionState.Connected,

                LocalConnectionState.Stopping =>
                    ConnectionState.Disconnecting,

                LocalConnectionState.Stopped =>
                    ConnectionState.Disconnected,

                _ => throw new ArgumentOutOfRangeException(
                    nameof(args.ConnectionState),
                    args.ConnectionState,
                    null)
            };

            if (_connectionState == newState)
                return;

            _connectionState = newState;
            ConnectionStateChanged?.Invoke(newState);

            if (args.ConnectionState == LocalConnectionState.Started)
            {
                _networkManager.ClientManager.Broadcast(
                    new PlayerTypeSelectedBroadcast(_localPlayerType));
            }
        }

        private void OnPlayerTypeChanged(
            PlayerTypeChangedBroadcast message,
            Channel channel)
        {
            _playersTracker.UpdatePlayerType(
                message.ClientId,
                message.PlayerType);
        }

        private void OnSpawned(int objectId, NetworkObject networkObject)
        {
            if (networkObject == null)
                return;

            NetworkObjectSpawned?.Invoke(
                networkObject.gameObject,
                networkObject.Owner.IsLocalClient);
        }

        private void OnDespawned(int objectId, NetworkObject networkObject)
        {
            if (networkObject == null)
                return;

            NetworkObjectDespawned?.Invoke(networkObject.gameObject);
        }

        private void OnSpawnedClear()
        {
            NetworkObjectsCleared?.Invoke();
        }
    }
}