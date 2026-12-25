using Health;
using NetworkService;
using PlayerMovementer;
using Scenarios;
using System;
using UnityEngine;

namespace Infrastructure
{
    public sealed class PlayerFactory
    {
        public PlayerView Create(
            PlayerType playerType,
            Vector3 position,
            Quaternion rotation)
        {
            PlayerView prefab = LoadPrefab(playerType);

            return UnityEngine.Object.Instantiate(
                prefab,
                position,
                rotation);      
        }

        public PlayerPresenter CreatePresenter(PlayerView view)
        {
            PlayerModel model = new PlayerModel(
                view.HealthPool.Health,
                0f,
                !view.HealthPool.IsDeath);

            IPlayerMovement movement = PlayerMovementComposition.Create(
                view.transform,
                view.CharacterController,
                speed: 5f,
                rotationSpeed: 10f,
                gravity: -20f);

            return new PlayerPresenter(view,model, movement, view.HealthPool);
        }

        private PlayerView LoadPrefab(PlayerType playerType)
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

            PlayerView prefab =
                Resources.Load<PlayerView>(prefabPath);

            if (prefab == null)
            {
                throw new InvalidOperationException(
                    $"Player prefab not found: {prefabPath}");
            }

            return prefab;
        }
    }
}
