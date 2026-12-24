using System.Collections.Generic;
using UnityEngine;

namespace Dreams.Platform.NpcStaticDataService
{
    [CreateAssetMenu(fileName = "NpcGameConfig", menuName = "NpcGameConfig")]
    public sealed class NpcGameConfig : ScriptableObject
    {
        public NpcType Type;
        public int Health;
        public LayerMask PlayerLayerMask;
        public LayerMask Obstacle;
        public float IdleDuration;
        public float FleeDistance;
        public float AlertDuration;
        public float ShockDuration;

        [Header("Panic Settings")]
        public float MinPanicLevel;
        public float MaxPanicLevel;
        public float PanicIncreaseRate;
        public float PanicDecreaseRate;
        public float PanicRecoveryLevel;

        [Space]
        public List<NpcLevelData> Levels;
    }
}