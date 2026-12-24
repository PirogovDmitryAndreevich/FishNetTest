using System.Collections.Generic;
using UnityEngine;

namespace Bloodsuckers.Scenarios
{
    internal sealed class ThreatTracker
    {
        private readonly Dictionary<Transform, HashSet<Collider>> _collidersByPlayer = new();

        internal IReadOnlyCollection<Transform> TrackedPlayers => _collidersByPlayer.Keys;

        internal bool AddCollider(Transform player, Collider collider)
        {
            if (player == null || collider == null)
                return false;

            if (!_collidersByPlayer.TryGetValue(player, out HashSet<Collider> colliders))
            {
                colliders = new HashSet<Collider>();
                _collidersByPlayer.Add(player, colliders);
            }

            return colliders.Add(collider);
        }

        internal void RemoveCollider(Transform player, Collider collider)
        {
            if (player == null || collider == null)
                return;

            if (!_collidersByPlayer.TryGetValue(player, out HashSet<Collider> colliders))
                return;

            colliders.Remove(collider);

            if (colliders.Count == 0)
                _collidersByPlayer.Remove(player);
        }
    }
}
