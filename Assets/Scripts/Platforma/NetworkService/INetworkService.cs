using FishNet.Component.Animating;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace NetworkService
{
    public interface INetworkService
    {
        event Action<ConnectionState> ConnectionStateChanged;
        event Action<IReadOnlyList<INetworkPlayerInfo>> PlayersChanged;

        event Action SceneLoadStarted;
        event Action<float> SceneLoadProgressChanged;
        event Action SceneLoadCompleted;

        event Action<GameObject, bool> NetworkObjectSpawned;
        event Action<GameObject> NetworkObjectDespawned;
        event Action NetworkObjectsCleared;

        event Action<int, int> BloodExtractionRequested;

        IReadOnlyList<INetworkPlayerInfo> Players { get; }
        bool IsHost { get; }
        bool IsConnected { get; }

        void StartHost(PlayerType playerType);
        void StartClient(PlayerType playerType);
        void StopConnection();
        void RegisterPlayer(GameObject player, INetworkPlayerInfo playerInfo);
        void LoadGameScene(string sceneName);
        bool IsLocalPlayer(GameObject player);
        int RegisterNpc(GameObject npc);
        void UnregisterNpc(GameObject npc);

        (Action<int> setTrigger, Action<int> resetTrigger) GetNetworkAnimatorTriggerActions(
            GameObject npc);
    }

    public enum ConnectionState
    {
        Disconnected,
        Connecting,
        Connected,
        Disconnecting
    }
}