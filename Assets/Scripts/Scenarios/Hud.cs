using NetworkService;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Scenarios
{
    public class Hud : MonoBehaviour
    {
        private const string Level = "Level";

        [SerializeField] private ConnectionPanel _connectionPanel;
        [SerializeField] private PlayerSelectionPanel _playerSelectionPanel;
        [SerializeField] private PlayersListView _playersListView;

        private INetworkService _networkService;

        public event Action<string> PlaySelectedLevel;

        private void OnDestroy()
        {
            UnsubscribeFromUi();
            UnsubscribeFromNetwork();
        }

        public void Initialize(INetworkService networkService)
        {
            _networkService = networkService;

            SubscribeToUi();
            SubscribeToNetwork();

            UpdateConnectionState(
                _networkService.IsConnected
                    ? ConnectionState.Connected
                    : ConnectionState.Disconnected);

            _playersListView.UpdatePlayers(null);
        }

        private void SubscribeToUi()
        {
            _connectionPanel.HostClicked += OnHost;
            _connectionPanel.ClientClicked += OnClient;
            _connectionPanel.DisconnectClicked += OnDisconnect;
            _connectionPanel.PlayClicked += OnPlay;
        }

        private void UnsubscribeFromUi()
        {
            _connectionPanel.HostClicked -= OnHost;
            _connectionPanel.ClientClicked -= OnClient;
            _connectionPanel.DisconnectClicked -= OnDisconnect;
            _connectionPanel.PlayClicked -= OnPlay;
        }

        private void SubscribeToNetwork()
        {
            _networkService.ConnectionStateChanged += OnConnectionStateChanged;
            _networkService.PlayersChanged += OnPlayersChanged;
        }

        private void UnsubscribeFromNetwork()
        {
            if (_networkService == null)
                return;

            _networkService.ConnectionStateChanged -= OnConnectionStateChanged;
            _networkService.PlayersChanged -= OnPlayersChanged;
        }

        private void OnHost() =>
            _networkService.StartHost(
                _playerSelectionPanel.SelectedPlayerType);

        private void OnClient() =>
            _networkService.StartClient(
                _playerSelectionPanel.SelectedPlayerType);

        private void OnDisconnect() => _networkService.StopConnection();

        private void OnPlay() => PlaySelectedLevel?.Invoke(Level);

        private void OnConnectionStateChanged(ConnectionState state)
        {
            UpdateConnectionState(state);
        }

        private void UpdateConnectionState(ConnectionState state)
        {
            _connectionPanel.UpdateState(state, _networkService.IsHost);

            _playerSelectionPanel.SetInteractable(
                state != ConnectionState.Connected);
        }

        private void OnPlayersChanged(IReadOnlyList<INetworkPlayerInfo> players)
        {
            _playersListView.UpdatePlayers(players);
        }
    }
}