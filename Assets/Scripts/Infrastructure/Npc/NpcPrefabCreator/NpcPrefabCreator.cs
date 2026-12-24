using Bloodsuckers.Scenarios;
using Dreams.Platform.NpcAssetManagement;
using System;
using UnityEngine;
using VContainer;

namespace Bloodsuckers.Infrastructure
{
    internal sealed class NpcPrefabCreator : INpcPrefabCreator
    {
        private readonly INpcAssetProvider _npcAssetProvider;

        [Inject]
        internal NpcPrefabCreator(INpcAssetProvider npcAssetProvider) =>
            _npcAssetProvider = npcAssetProvider;

        public NpcView Create(string prefabPath, Vector3 at)
        {
            GameObject instance = _npcAssetProvider.Instantiate(
                prefabPath,
                at);

            if (instance == null)
                throw new InvalidOperationException(
                    $"Failed to instantiate NPC prefab at path: {prefabPath}.");

            if (!instance.TryGetComponent(out NpcView view))
            {
                UnityEngine.Object.Destroy(instance);

                throw new InvalidOperationException(
                    $"NPC prefab at path '{prefabPath}' does not contain Npc component.");
            }

            return view;
        }
    }
}