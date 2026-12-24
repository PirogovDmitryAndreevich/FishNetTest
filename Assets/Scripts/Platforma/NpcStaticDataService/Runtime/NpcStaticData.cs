using UnityEngine;

namespace Dreams.Platform.NpcStaticDataService
{
    public class NpcStaticData : INpcStaticData
    {
        private NpcGameConfig _npcConfig;

        public void Load()
        {
            _npcConfig =
                Resources
                .Load<NpcGameConfig>(ConfigPaths.NpcGameConfigPath);
        }

        public NpcGameConfig GetNpcGameConfig() =>
            _npcConfig;
    }
}