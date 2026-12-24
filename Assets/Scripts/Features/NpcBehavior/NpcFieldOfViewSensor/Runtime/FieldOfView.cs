using System.Collections.Generic;
using UnityEngine;

namespace Dreams.Features.NpcFieldOfViewSensor
{
    internal sealed class FieldOfView
    {
        private const int MaxTargets = 4;

        private readonly FieldOfViewRules _rules;
        private readonly Transform _owner;
        private readonly float _radius;
        private readonly float _viewHeight;
        private readonly LayerMask _targetLayer;
        private readonly LayerMask _obstacleLayer;

        private readonly Collider[] _hits = new Collider[MaxTargets];
        private readonly List<Transform> _visibleTargets = new();

        internal IReadOnlyList<Transform> VisibleTargets =>
            _visibleTargets;

        private Vector3 Origin =>
            _owner.position + _owner.up * _viewHeight;

        internal FieldOfView(Transform owner, float radius, float angle,
            LayerMask targetLayer, LayerMask obstacleLayer, float viewHeight = 0f)
        {
            _owner = owner;
            _radius = radius;
            _viewHeight = viewHeight;
            _targetLayer = targetLayer;
            _obstacleLayer = obstacleLayer;

            _rules = new FieldOfViewRules(angle);
        }

        internal bool TrySeeTargets()
        {
            ClearVisibleTargets();

            int hitCount = Physics.OverlapSphereNonAlloc(Origin, _radius, _hits, _targetLayer);

            for (int i = 0; i < hitCount; i++)
            {
                Collider hit = _hits[i];

                if (hit == null || hit.transform.IsChildOf(_owner))
                    continue;

                if (IsVisible(Origin, hit.bounds.center))
                    AddVisibleTarget(hit.transform);
            }

            return _visibleTargets.Count > 0;
        }

        internal void ClearVisibleTargets() => 
            _visibleTargets.Clear();

        private bool IsVisible(Vector3 origin, Vector3 target) =>
            _rules.IsTargetInViewAngle(_owner.forward, target - origin) &&
            !Physics.Linecast(origin, target, _obstacleLayer, QueryTriggerInteraction.Ignore);

        private void AddVisibleTarget(Transform target)
        {
            if (!_visibleTargets.Contains(target))
                _visibleTargets.Add(target);
        }
    }
}
