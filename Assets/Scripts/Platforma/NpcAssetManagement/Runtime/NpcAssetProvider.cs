using UnityEngine;

namespace Dreams.Platform.NpcAssetManagement
{
    public sealed class NpcAssetProvider : INpcAssetProvider
    {
        public GameObject Instantiate(string path, Vector3 at)
        {
            GameObject prefab = Resources.Load<GameObject>(path);
            return Object.Instantiate(prefab, at, Quaternion.identity);
        }
    }
}