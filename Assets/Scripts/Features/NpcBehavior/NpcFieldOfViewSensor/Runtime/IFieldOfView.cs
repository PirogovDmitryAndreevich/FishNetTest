using System.Collections.Generic;
using UnityEngine;

namespace Dreams.Features.NpcFieldOfViewSensor
{
    public interface IFieldOfView
    {
        bool IsPlayerDetected { get; }

        IReadOnlyList<Transform> VisibleTargets { get; }

        bool TrySeeTargets();

        void ClearVisibleTargets();
    }
}