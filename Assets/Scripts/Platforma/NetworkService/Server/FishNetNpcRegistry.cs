using FishNet.Managing;
using FishNet.Object;
using System;

namespace NetworkService
{
    public sealed class FishNetNpcRegistry
    {
        private readonly NetworkManager _networkManager;

        public FishNetNpcRegistry(NetworkManager networkManager)
        {
            _networkManager = networkManager ??
                throw new ArgumentNullException(nameof(networkManager));
        }

        public int RegisterNpc(NetworkObject networkObject)
        {
            if (networkObject == null)
                throw new ArgumentNullException(nameof(networkObject));

            if (!_networkManager.ServerManager.Started)
                throw new InvalidOperationException(
                    "Only the server can register NPCs.");

            if (networkObject.IsSpawned)
                throw new InvalidOperationException(
                    "NetworkObject is already spawned.");

            _networkManager.ServerManager.Spawn(networkObject);

            return networkObject.ObjectId;
        }

        public void UnregisterNpc(NetworkObject networkObject)
        {
            if (networkObject == null)
                throw new ArgumentNullException(nameof(networkObject));

            if (!_networkManager.ServerManager.Started)
                throw new InvalidOperationException(
                    "Only the server can unregister NPCs.");

            if (!networkObject.IsSpawned)
                return;

            _networkManager.ServerManager.Despawn(networkObject);
        }
    }
}