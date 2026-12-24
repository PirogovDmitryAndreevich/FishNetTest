using NetworkService;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Scenarios
{
    public sealed class PlayerSelectionPanel : MonoBehaviour
    {
        [SerializeField] private TMP_Dropdown _playerTypeDropdown;

        public PlayerType SelectedPlayerType { get; private set; }

        private void OnEnable()
        {
            Initialize();
            _playerTypeDropdown.onValueChanged.AddListener(OnPlayerTypeChanged);
        }

        private void OnDisable()
        {
            _playerTypeDropdown.onValueChanged.RemoveListener(OnPlayerTypeChanged);
        }

        public void SetInteractable(bool interactable)
        {
            _playerTypeDropdown.interactable = interactable;
        }

        private void Initialize()
        {
            _playerTypeDropdown.ClearOptions();

            List<string> options = new List<string>(
                Enum.GetNames(typeof(PlayerType)));

            _playerTypeDropdown.AddOptions(options);

            _playerTypeDropdown.value = 0;
            _playerTypeDropdown.RefreshShownValue();

            SelectedPlayerType = (PlayerType)0;
        }

        private void OnPlayerTypeChanged(int index)
        {
            SelectedPlayerType = (PlayerType)index;
        }
    }
}