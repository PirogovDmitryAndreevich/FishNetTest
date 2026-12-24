using System;

namespace Bloodsuckers.Scenarios
{
    public class StateMachine
    {
        protected State CurrentState;

        public StateMachine(State initialState)
        {
            CurrentState = initialState ??
                throw new ArgumentNullException(nameof(initialState));

            CurrentState.Enter();
        }

        public void Update()
        {
            CurrentState.Update();
            CurrentState.TryTransit();
        }

        internal void ChangeState(State newState)
        {
            if (newState == null)
                throw new ArgumentNullException(nameof(newState));

            if (CurrentState == newState)
                return;

            CurrentState?.Exit();

            CurrentState = newState;
            CurrentState.Enter();
        }
    }
}
