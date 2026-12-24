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
    public class ServerLevelInitializer : IDisposable
    {
        private readonly INetworkService _networkService;
        private readonly INpcFactory _npcFactory;
        private readonly INpcStaticData _npcStaticData;
        private readonly LevelGameLoop _levelGameLoop;
        private readonly INpcRegistry _npcRegistry;
        private readonly PlayerFactory _playerFactory;

        private readonly NpcUpdater _npcUpdater = new();
        private readonly List<NpcPresenter> _npcPresenters = new();

        public ServerLevelInitializer(
            INetworkService networkService,
            INpcFactory npcFactory,
            INpcStaticData npcStaticData,
            LevelGameLoop levelGameLoop,
            PlayerFactory playerFactory)
        {
            _networkService = networkService;
            _npcFactory = npcFactory;
            _npcStaticData = npcStaticData;
            _levelGameLoop = levelGameLoop;
            _playerFactory = playerFactory;

            _npcRegistry = NpcRegistryComposition.Create();
        }

        public void Dispose()
        {
            foreach (NpcPresenter presenter in _npcPresenters)
            {
                _npcUpdater.Remove(presenter);
                presenter.Dispose();

                if (_networkService.IsHost && presenter.NpcView != null)
                    _networkService.UnregisterNpc(presenter.NpcView.gameObject);
            }

            _npcPresenters.Clear();
        }

        public void Initialize()
        {
            if (!_networkService.IsHost)
                return;

            InitializePlayers();
            InitializeNpcs();
        }

        private void InitializePlayers()
        {
            foreach (INetworkPlayerInfo player in _networkService.Players)
            {
                PlayerView view = _playerFactory.Create(
                    player.PlayerType,
                    Vector3.zero,
                    Quaternion.identity);

                _networkService.RegisterPlayer(
                    view.gameObject,
                    player);
            }
        }

        private void InitializeNpcs()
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

            _levelGameLoop.Start(_npcUpdater);
        }
    }
}