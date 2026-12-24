using System.Collections.Generic;

namespace Bloodsuckers.Scenarios
{
    public sealed class NpcUpdater 
    {
        private readonly List<NpcPresenter> _presenters = new();

        public void Add(NpcPresenter presenter) => 
            _presenters.Add(presenter);

        public void Remove(NpcPresenter presenter) => 
            _presenters.Remove(presenter);

        public void Tick()
        {
            foreach (NpcPresenter presenter in _presenters)
                presenter.Update();
        }
    }
}
