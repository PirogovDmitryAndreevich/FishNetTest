using System;
using System.Collections.Generic;
using UnityEngine;

namespace Bloodsuckers.Scenarios
{
    public interface IThreatPositionProvider : IDisposable
    {
        IReadOnlyList<Vector3> GetThreatPositions();
    }
}