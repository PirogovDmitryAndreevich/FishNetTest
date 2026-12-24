using Bloodsuckers.Scenarios;
using System;
using System.Collections.Generic;

namespace Scenarios
{
    internal class NpcRegistry : INpcRegistry
    {
        private readonly Dictionary<int, NpcPresenter> _presenters = new();

        public void Register(int npcId, NpcPresenter presenter)
        {
            if (presenter == null)
                throw new ArgumentNullException(nameof(presenter));

            if (!_presenters.TryAdd(npcId, presenter))
                throw new InvalidOperationException(
                    $"NPC with id {npcId} is already registered.");
        }

        public bool TryGet(int npcId, out NpcPresenter presenter) =>
            _presenters.TryGetValue(npcId, out presenter);

        public void Unregister(int npcId) => 
            _presenters.Remove(npcId);
    }
}