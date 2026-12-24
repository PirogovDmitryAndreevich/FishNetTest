using System.Collections.Generic;
using UnityEngine;

namespace Dreams.Features.NpcFieldOfViewSensor
{
    public sealed class FieldOfViewGizmos : MonoBehaviour, IFieldOfView
    {
        [SerializeField] private bool _isEnable = true;

        [Space]
        [SerializeField] private float _eyesHeight = 1f;
        [SerializeField] private float _viewRadius = 10f;
        [SerializeField, Range(0f, 360f)] private float _viewAngle = 90f;

        private LayerMask _targetLayer;
        private LayerMask _obstacleLayer;

        private FieldOfView _fieldOfView;

        public IReadOnlyList<Transform> VisibleTargets =>
            _fieldOfView.VisibleTargets;

        public bool IsPlayerDetected => VisibleTargets.Count > 0;

        private Vector3 EyesPosition =>
            transform.position + Vector3.up * _eyesHeight;

        private void OnDrawGizmos()
        {
            if (!_isEnable)
                return;

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(EyesPosition, _viewRadius);

            Vector3 leftBoundary = DirectionFromAngle(-_viewAngle * 0.5f);
            Vector3 rightBoundary = DirectionFromAngle(_viewAngle * 0.5f);

            Gizmos.color = Color.green;

            Gizmos.DrawLine(
                EyesPosition,
                EyesPosition + leftBoundary * _viewRadius);

            Gizmos.DrawLine(
                EyesPosition,
                EyesPosition + rightBoundary * _viewRadius);
        }

        public void Bind(LayerMask targetLayer, LayerMask obstacleLayer)
        {
            _targetLayer = targetLayer;
            _obstacleLayer = obstacleLayer;

            _fieldOfView = new FieldOfView(
                transform, _viewRadius, _viewAngle,
                _targetLayer, _obstacleLayer, _eyesHeight);
        }

        public bool TrySeeTargets() =>
            _fieldOfView.TrySeeTargets();

        public void ClearVisibleTargets() =>
            _fieldOfView.ClearVisibleTargets();

        private Vector3 DirectionFromAngle(float angle)
        {
            float rotation = transform.eulerAngles.y + angle;

            return new Vector3(
                Mathf.Sin(rotation * Mathf.Deg2Rad),
                0f,
                Mathf.Cos(rotation * Mathf.Deg2Rad));
        }
    }
}