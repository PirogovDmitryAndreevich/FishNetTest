using Scenarios;

namespace Infrastructure
{
    public class PlayerUpdaterBehaviour
    {
        private PlayerPresenter _playerPresenter;

        public void SetPresenter(PlayerPresenter playerPresenter) => 
            _playerPresenter = playerPresenter;

        public void Tick() =>
            _playerPresenter?.Update();
    }
}