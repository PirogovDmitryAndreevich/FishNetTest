using UnityEngine;

namespace Dreams.Features.NpcFieldOfViewSensor
{
    internal sealed class FieldOfViewRules
    {
        private const float HalfAngleFactor = 0.5f;

        private readonly float _angle;

        internal FieldOfViewRules(float angle) => 
            _angle = angle;

        internal bool IsTargetInViewAngle(Vector3 forward, Vector3 direction) =>
            Vector3.Angle(forward, direction) <= _angle * HalfAngleFactor;
    }
}