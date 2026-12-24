using NetworkService;
using Scenarios;
using System;
using UnityEngine;

namespace Infrastructure
{
    internal sealed class PlayerFactory
    {
        public PlayerCharacterController Create(
            PlayerType playerType,
            Vector3 position,
            Quaternion rotation)
        {
            PlayerCharacterController prefab = LoadPrefab(playerType);

            return UnityEngine.Object.Instantiate(
                prefab,
                position,
                rotation);
        }

        private PlayerCharacterController LoadPrefab(PlayerType playerType)
        {
            string prefabPath = playerType switch
            {
                PlayerType.Red => "RedPlayer",
                PlayerType.Yellow => "YellowPlayer",
                PlayerType.None => "RedPlayer",
                _ => throw new ArgumentOutOfRangeException(
                                    nameof(playerType),
                                    playerType,
                                    "Unknown player type.")
            };

            PlayerCharacterController prefab =
                Resources.Load<PlayerCharacterController>(prefabPath);

            if (prefab == null)
            {
                throw new InvalidOperationException(
                    $"Player prefab not found: {prefabPath}");
            }

            return prefab;
        }
    }
}
