using Bloodsuckers.Scenarios;
using UnityEngine;

namespace Bloodsuckers.Infrastructure
{
    internal interface INpcPrefabCreator
    {
        NpcView Create(string prefabPath, Vector3 at);
    }
}