using System;
using System.Collections.Generic;
using UnityEngine;
using Dreams.Features.NpcTriggerObserver;

namespace Bloodsuckers.Scenarios
{
    public sealed class PlayerThreatPositionProvider : IThreatPositionProvider
    {
        private readonly ThreatTracker _threatTracker;
        private readonly ITriggerObserver _triggerObserver;
        private readonly LayerMask _playerLayer;
        private readonly Transform _owner;

        private readonly List<Vector3> _threatPositions = new();

        public PlayerThreatPositionProvider(
            ITriggerObserver triggerObserver, LayerMask playerLayer, Transform owner = null)
        {
            _triggerObserver = triggerObserver ??
                throw new ArgumentNullException(nameof(triggerObserver));

            _owner = owner;
            _playerLayer = playerLayer;
            _threatTracker = new ThreatTracker();

            _triggerObserver.TriggerEnter += OnTriggerEnter;
            _triggerObserver.TriggerExit += OnTriggerExit;
        }

        public void Dispose()
        {
            _triggerObserver.TriggerEnter -= OnTriggerEnter;
            _triggerObserver.TriggerExit -= OnTriggerExit;
        }

        public IReadOnlyList<Vector3> GetThreatPositions()
        {
            _threatPositions.Clear();

            foreach (Transform player in _threatTracker.TrackedPlayers)
            {
                if (player == null)
                    continue;

                _threatPositions.Add(player.position);
            }

            return _threatPositions;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!IsPlayer(other))
                return;

            _threatTracker.AddCollider(other.transform, other);
        }

        private void OnTriggerExit(Collider other)
        {
            if (!IsPlayer(other))
                return;

            _threatTracker.RemoveCollider(other.transform, other);
        }

        private bool IsPlayer(Collider other)
        {
            return (_owner == null || !other.transform.IsChildOf(_owner)) &&
                (_playerLayer.value & (1 << other.gameObject.layer)) != 0;
        }
    }
}
