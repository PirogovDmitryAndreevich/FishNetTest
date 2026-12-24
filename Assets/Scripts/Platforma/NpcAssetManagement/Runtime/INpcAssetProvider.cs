using UnityEngine;

namespace Dreams.Platform.NpcAssetManagement
{
    public interface INpcAssetProvider
    {
        GameObject Instantiate(string path, Vector3 at);
    }
}