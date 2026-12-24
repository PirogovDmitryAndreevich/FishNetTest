using Bloodsuckers.Infrastructure;
using Bloodsuckers.Scenarios;
using Dreams.Platform.NpcStaticDataService;
using NetworkService;
using Scenarios;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Infrastructure
{
    public class LevelSceneInitializer : IDisposable
    {
        private readonly INetworkService _networkService;
        private readonly INpcFactory _npcFactory;
        private readonly INpcStaticData _npcStaticData;
        private readonly INpcRegistry _npcRegistry;
        private readonly LevelGameLoop _gameLoop;

        private readonly PlayerFactory _playerFactory;
        private readonly NpcUpdater _npcUpdater = new();

        private readonly HashSet<PlayerCharacterController> _characters = new();
        private readonly List<NpcPresenter> _npcPresenters = new();

        public LevelSceneInitializer(
            INetworkService networkService,
            INpcFactory npcFactory,
            INpcStaticData npcStaticData,
            LevelGameLoop gameLoop)
        {
            _networkService = networkService;
            _npcFactory = npcFactory;
            _npcStaticData = npcStaticData;
            _gameLoop = gameLoop;

            _playerFactory = new PlayerFactory();
            _npcRegistry = NpcRegistryComposition.Create();

            _networkService.NetworkObjectSpawned += OnNetworkObjectSpawned;
            _networkService.NetworkObjectDespawned += OnNetworkObjectDespawned;
            _networkService.NetworkObjectsCleared += OnNetworkObjectsCleared;
        }

        public void Dispose()
        {
            _networkService.NetworkObjectSpawned -= OnNetworkObjectSpawned;
            _networkService.NetworkObjectDespawned -= OnNetworkObjectDespawned;
            _networkService.NetworkObjectsCleared -= OnNetworkObjectsCleared;

            _gameLoop.Stop();

            OnNetworkObjectsCleared();

            foreach (NpcPresenter presenter in _npcPresenters)
            {
                _npcUpdater.Remove(presenter);
                presenter.Dispose();

                if (_networkService.IsHost && presenter.NpcView != null)
                    _networkService.UnregisterNpc(presenter.NpcView.gameObject);
            }

            _npcPresenters.Clear();
        }

        public void InitScene()
        {
            if (!_networkService.IsHost)
                return;

            ServerInitScene();
            ServerInitNpcs();

            _gameLoop.Start(_npcUpdater);
        }

        private void ServerInitScene()
        {
            foreach (INetworkPlayerInfo player in _networkService.Players)
            {
                PlayerCharacterController character =
                    _playerFactory.Create(
                        player.PlayerType,
                        Vector3.zero,
                        Quaternion.identity);

                _networkService.RegisterPlayer(
                    character.gameObject,
                    player);
            }
        }

        private void OnNetworkObjectSpawned(GameObject gameObject, bool isOwner)
        {
            if (!gameObject.TryGetComponent(
                    out PlayerCharacterController character))
                return;

            _characters.Add(character);
            character.SetLocalControl(isOwner);
        }

        private void ServerInitNpcs()
        {
            _npcStaticData.Load();

            NpcGameConfig config = _npcStaticData.GetNpcGameConfig();
            string sceneKey = SceneManager.GetActiveScene().name;

            foreach (NpcLevelData level in config.Levels)
            {
                if (level.LevelKey != sceneKey)
                    continue;

                foreach (NpcSpawnPointData spawnPointData in level.NpcSpawnPointsData)
                {
                    NpcSpawnPoint spawnPoint =
                        _npcFactory.CreateNpcSpawnPoint(
                            spawnPointData.Type,
                            spawnPointData.Position,
                            spawnPointData.WayPoints);

                    NpcPresenter presenter = spawnPoint.Spawn();

                    var actions = _networkService.GetNetworkAnimatorTriggerActions(
                        presenter.NpcView.gameObject);

                    presenter.NpcView.Animator.BindNetworkTriggers(
                        actions.setTrigger,
                        actions.resetTrigger);

                    _npcPresenters.Add(presenter);
                    _npcUpdater.Add(presenter);

                    int npcId = _networkService.RegisterNpc(
                        presenter.NpcView.gameObject);

                    _npcRegistry.Register(npcId, presenter);
                }

                break;
            }
        }

        private void OnNetworkObjectDespawned(GameObject gameObject)
        {
            if (gameObject == null)
                return;

            if (!gameObject.TryGetComponent(
                    out PlayerCharacterController character))
                return;

            character.SetLocalControl(false);
            _characters.Remove(character);
        }

        private void OnNetworkObjectsCleared()
        {
            foreach (PlayerCharacterController character in _characters)
            {
                if (character != null)
                    character.SetLocalControl(false);
            }

            _characters.Clear();
        }
    }
}