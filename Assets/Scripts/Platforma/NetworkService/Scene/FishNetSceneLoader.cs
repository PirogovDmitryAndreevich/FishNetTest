using FishNet.Managing;
using FishNet.Managing.Scened;
using System;
using UnityEngine;

namespace NetworkService
{
    internal sealed class FishNetSceneLoader : IDisposable
    {
        private readonly NetworkManager _networkManager;

        internal event Action SceneLoadStarted;
        internal event Action<float> SceneLoadProgressChanged;
        internal event Action SceneLoadCompleted;

        internal FishNetSceneLoader(NetworkManager networkManager)
        {
            _networkManager = networkManager;

            _networkManager.SceneManager.OnLoadStart += OnLoadStart;
            _networkManager.SceneManager.OnLoadPercentChange += OnLoadPercentChange;
            _networkManager.SceneManager.OnLoadEnd += OnLoadEnd;
        }

        public void Dispose()
        {
            _networkManager.SceneManager.OnLoadStart -= OnLoadStart;
            _networkManager.SceneManager.OnLoadPercentChange -= OnLoadPercentChange;
            _networkManager.SceneManager.OnLoadEnd -= OnLoadEnd;
        }

        internal void Load(string sceneName)
        {
            if (!_networkManager.ServerManager.Started)
            {
                Debug.LogWarning(
                    "[Network] Only Host can load the game scene.");

                return;
            }

            Debug.Log($"[Network] Loading game scene: {sceneName}");

            SceneLoadData sceneLoadData = new SceneLoadData(sceneName)
            {
                ReplaceScenes = ReplaceOption.All
            };

            _networkManager.SceneManager.LoadGlobalScenes(sceneLoadData);
        }

        private void OnLoadStart(SceneLoadStartEventArgs args)
        {
            if (args.QueueData.AsServer)
                return;

            SceneLoadStarted?.Invoke();
        }

        private void OnLoadPercentChange(SceneLoadPercentEventArgs args)
        {
            if (args.QueueData.AsServer)
                return;

            SceneLoadProgressChanged?.Invoke(args.Percent);
        }

        private void OnLoadEnd(SceneLoadEndEventArgs args)
        {
            if (args.QueueData.AsServer)
                return;

            SceneLoadCompleted?.Invoke();
        }
    }
}