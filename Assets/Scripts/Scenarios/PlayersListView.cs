using NetworkService;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

namespace Scenarios
{
    public sealed class PlayersListView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _playersList;

        public void UpdatePlayers(IReadOnlyList<INetworkPlayerInfo> players)
        {
            if (players == null || players.Count == 0)
            {
                _playersList.text = "ќжидание игроков...";
                return;
            }

            StringBuilder builder = new StringBuilder();

            foreach (INetworkPlayerInfo player in players)
            {
                builder.AppendLine(
                    $"Player {player.ClientId} ({player.PlayerType})");
            }

            _playersList.text = builder.ToString();
        }
    }
}