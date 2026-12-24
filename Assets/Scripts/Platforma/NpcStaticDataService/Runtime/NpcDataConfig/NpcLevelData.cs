using System;
using System.Collections.Generic;

namespace Dreams.Platform.NpcStaticDataService
{
    [Serializable]
    public sealed class NpcLevelData
    {
        public string LevelKey;
        public List<NpcSpawnPointData> NpcSpawnPointsData;

        internal NpcLevelData(string levelKey) => 
            LevelKey = levelKey;
    }
}