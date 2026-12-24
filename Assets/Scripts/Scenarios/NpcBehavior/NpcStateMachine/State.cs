using System;
using System.Collections.Generic;

namespace Bloodsuckers.Scenarios
{
    public abstract class State
    {
        protected readonly List<Transition> Transitions = new();

        internal virtual void Enter() { }

        internal virtual void Exit() { }

        internal virtual void Update() { }

        public void AddTransition(Transition transition)
        {
            if (transition == null)
                throw new ArgumentNullException(nameof(transition));

            int index = Transitions.FindIndex(
                current => current.Priority > transition.Priority);

            if (index == -1)
                Transitions.Add(transition);
            else
                Transitions.Insert(index, transition);
        }

        public void TryTransit()
        {
            foreach (Transition transition in Transitions)
            {
                if (!transition.IsNeedTransit())
                    continue;

                transition.Transit();
                return;
            }
        }
    }
}