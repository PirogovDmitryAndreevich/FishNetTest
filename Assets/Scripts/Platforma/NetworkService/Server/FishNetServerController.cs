using FishNet.Connection;
using FishNet.Managing;
using FishNet.Transporting;
using System;
using UnityEngine;

namespace NetworkService
{
    internal sealed class FishNetServerController : IDisposable
    {
        private readonly NetworkManager _networkManager;
        private readonly FishNetPlayersTracker _playersTracker;

        internal event Action<int, int> BloodExtractionRequested;

        internal bool IsStarted =>
            _networkManager.ServerManager.Started;

        internal FishNetServerController(
            NetworkManager networkManager, FishNetPlayersTracker playersTracker)
        {
            _networkManager = networkManager;
            _playersTracker = playersTracker;

            _networkManager.ServerManager
                .RegisterBroadcast<PlayerTypeSelectedBroadcast>(
                    OnPlayerTypeSelected);

            _networkManager.ServerManager
                .RegisterBroadcast<StartBloodExtractionBroadcast>(
                    OnStartBloodExtraction);
        }

        public void Dispose()
        {
            _networkManager.ServerManager
                .UnregisterBroadcast<PlayerTypeSelectedBroadcast>(
                    OnPlayerTypeSelected);

            _networkManager.ServerManager
                .UnregisterBroadcast<StartBloodExtractionBroadcast>(
                    OnStartBloodExtraction);
        }

        internal void StartServer() => 
            _networkManager.ServerManager.StartConnection();

        internal void StopServer() => 
            _networkManager.ServerManager.StopConnection(true);

        private void OnPlayerTypeSelected(
            NetworkConnection connection,
            PlayerTypeSelectedBroadcast message,
            Channel channel)
        {
            int clientId = connection.ClientId;

            _playersTracker.UpdatePlayerType(
                clientId,
                message.PlayerType);

            _networkManager.ServerManager.Broadcast(
                new PlayerTypeChangedBroadcast(
                    clientId,
                    message.PlayerType));
        }

        private void OnStartBloodExtraction(
            NetworkConnection connection,
            StartBloodExtractionBroadcast message,
            Channel channel)
        {
            BloodExtractionRequested?.Invoke(
                connection.ClientId,
                message.NpcId);
        }
    }
}