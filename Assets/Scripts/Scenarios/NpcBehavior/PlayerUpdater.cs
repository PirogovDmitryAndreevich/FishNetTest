using Scenarios;
using System.Collections.Generic;
using UnityEngine;

namespace Bloodsuckers.Scenarios
{
    public sealed class PlayerUpdater
    {
        private readonly List<PlayerPresenter> _presenters = new();

        public void Add(PlayerPresenter presenter) => 
            _presenters.Add(presenter);

        public void Remove(PlayerPresenter presenter) => 
            _presenters.Remove(presenter);

        public void Tick()
        {
            Debug.Log($"[PlayerUpdater] Tick. Presenters: {_presenters.Count}");

            foreach (PlayerPresenter presenter in _presenters)
                presenter.Update();
        }
    }
}
