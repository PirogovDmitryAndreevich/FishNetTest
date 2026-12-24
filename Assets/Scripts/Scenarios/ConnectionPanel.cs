using NetworkService;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Scenarios
{
    public sealed class ConnectionPanel : MonoBehaviour
    {
        [SerializeField] private TMP_Text _connectionStatus;
        [SerializeField] private Button _host;
        [SerializeField] private Button _client;
        [SerializeField] private Button _disconnect;
        [SerializeField] private Button _play;

        public event Action HostClicked;
        public event Action ClientClicked;
        public event Action DisconnectClicked;
        public event Action PlayClicked;

        private void OnEnable()
        {
            _host.onClick.AddListener(OnHost);
            _client.onClick.AddListener(OnClient);
            _disconnect.onClick.AddListener(OnDisconnect);
            _play.onClick.AddListener(OnPlay);
        }

        private void OnDisable()
        {
            _host.onClick.RemoveListener(OnHost);
            _client.onClick.RemoveListener(OnClient);
            _disconnect.onClick.RemoveListener(OnDisconnect);
            _play.onClick.RemoveListener(OnPlay);
        }

        public void UpdateState(ConnectionState state, bool isHost)
        {
            bool connected = state == ConnectionState.Connected;

            _connectionStatus.text = state.ToString();

            _host.gameObject.SetActive(!connected);
            _client.gameObject.SetActive(!connected);
            _disconnect.gameObject.SetActive(
                state != ConnectionState.Disconnected);

            _play.gameObject.SetActive(connected && isHost);
        }

        private void OnHost() => HostClicked?.Invoke();
        private void OnClient() => ClientClicked?.Invoke();
        private void OnDisconnect() => DisconnectClicked?.Invoke();
        private void OnPlay() => PlayClicked?.Invoke();
    }
}