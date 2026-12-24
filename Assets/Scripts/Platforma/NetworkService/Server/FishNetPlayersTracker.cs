using FishNet.Managing;
using FishNet.Transporting;
using System;
using System.Collections.Generic;

namespace NetworkService
{
    internal sealed class FishNetPlayersTracker : IDisposable
    {
        private readonly NetworkManager _networkManager;
        private readonly List<PlayerInfo> _players = new();

        internal event Action<IReadOnlyList<INetworkPlayerInfo>> PlayersChanged;

        internal IReadOnlyList<INetworkPlayerInfo> Players =>
            _players.ToArray();

        internal FishNetPlayersTracker(NetworkManager networkManager)
        {
            _networkManager = networkManager;

            _networkManager.ClientManager.OnConnectedClients +=
                OnConnectedClients;

            _networkManager.ClientManager.OnRemoteConnectionState +=
                OnRemoteConnectionState;

            _networkManager.ClientManager.OnClientConnectionState +=
                OnClientConnectionState;
        }

        public void Dispose()
        {
            _networkManager.ClientManager.OnConnectedClients -=
                OnConnectedClients;

            _networkManager.ClientManager.OnRemoteConnectionState -=
                OnRemoteConnectionState;

            _networkManager.ClientManager.OnClientConnectionState -=
                OnClientConnectionState;
        }

        private void OnConnectedClients(ConnectedClientsArgs args)
        {
            _players.Clear();

            foreach (int clientId in args.ClientIds)
                AddPlayer(clientId);

            NotifyPlayersChanged();
        }

        private void OnRemoteConnectionState(RemoteConnectionStateArgs args)
        {
            if (args.ConnectionState == RemoteConnectionState.Started)
            {
                AddPlayer(args.ConnectionId);
            }
            else if (args.ConnectionState == RemoteConnectionState.Stopped)
            {
                RemovePlayer(args.ConnectionId);
            }

            NotifyPlayersChanged();
        }

        private void OnClientConnectionState(ClientConnectionStateArgs args)
        {
            if (args.ConnectionState != LocalConnectionState.Stopped)
                return;

            _players.Clear();
            NotifyPlayersChanged();
        }

        private void AddPlayer(int clientId)
        {
            if (_players.Exists(player => player.ClientId == clientId))
                return;

            _players.Add(new PlayerInfo(clientId, PlayerType.None));
        }

        internal void UpdatePlayerType(int clientId, PlayerType playerType)
        {
            PlayerInfo player = _players.Find(
                player => player.ClientId == clientId);

            if (player == null)
                return;

            player.SetPlayerType(playerType);

            NotifyPlayersChanged();
        }

        private void RemovePlayer(int clientId) => 
            _players.RemoveAll(player => player.ClientId == clientId);

        private void NotifyPlayersChanged() => 
            PlayersChanged?.Invoke(_players.ToArray());
    }
}