using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Dreams.Platform.NpcStaticDataService.Editor
{
    [CustomEditor(typeof(NpcGameConfig))]
    internal sealed class GameConfigEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            NpcGameConfig config = (NpcGameConfig)target;

            if (GUILayout.Button("Add Npc Spawn Points"))
            {
                if (config.Levels == null)
                    config.Levels = new();

                string levelKey = SceneManager.GetActiveScene().name;

                NpcLevelData levelConfig = config.Levels
                    .FirstOrDefault(x => x.LevelKey == levelKey);

                if (levelConfig == null)
                {
                    levelConfig = new(levelKey);
                    config.Levels.Add(levelConfig);
                }

                levelConfig.NpcSpawnPointsData =
                    FindObjectsByType<NpcSpawnPointMark>(FindObjectsSortMode.None)
                    .Select(x =>
                    new NpcSpawnPointData(
                        x.Type,
                        x.transform.position,
                        x.WayPoints?
                        .Select(mark => new NpcWayPointData(mark.transform.position))
                        .ToList() ?? new List<NpcWayPointData>()))
                    .ToList();
            }
        }
    }
}