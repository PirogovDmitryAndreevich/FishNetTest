using FishNet.Connection;
using FishNet.Managing;
using FishNet.Object;
using System;

namespace NetworkService
{
    public class FishNetPlayerRegistry
    {
        private readonly NetworkManager _networkManager;

        public FishNetPlayerRegistry(NetworkManager networkManager)
        {
            _networkManager = networkManager ??
                throw new ArgumentNullException(nameof(networkManager));
        }

        public void RegisterNetworkObject(
            NetworkObject networkObject,
            NetworkConnection owner)
        {
            if (networkObject == null)
                throw new ArgumentNullException(nameof(networkObject));

            if (owner == null)
                throw new ArgumentNullException(nameof(owner));

            if (!_networkManager.ServerManager.Started)
                throw new InvalidOperationException(
                    "Only the server can register network objects.");

            if (networkObject.IsSpawned)
                throw new InvalidOperationException(
                    "NetworkObject is already spawned.");

            _networkManager.ServerManager.Spawn(networkObject, owner);
        }

        public void UnregisterNetworkObject(
            NetworkObject networkObject)
        {
            if (networkObject == null)
                throw new ArgumentNullException(nameof(networkObject));

            if (!_networkManager.ServerManager.Started)
                throw new InvalidOperationException(
                    "Only the server can unregister network objects.");

            if (!networkObject.IsSpawned)
                return;

            _networkManager.ServerManager.Despawn(networkObject);
        }

        public NetworkConnection GetConnection(int clientId)
        {
            if (!_networkManager.ServerManager.Started)
                throw new InvalidOperationException(
                    "Only the server can get client connections.");

            if (!_networkManager.ServerManager.Clients.TryGetValue(
                    clientId,
                    out NetworkConnection connection))
            {
                throw new InvalidOperationException(
                    $"Connection not found for client: {clientId}");
            }

            return connection;
        }
    }
}