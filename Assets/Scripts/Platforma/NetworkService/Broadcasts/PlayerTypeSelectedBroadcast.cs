using FishNet.Broadcast;

namespace NetworkService
{
    internal struct PlayerTypeSelectedBroadcast : IBroadcast
    {
        public PlayerType PlayerType;

        public PlayerTypeSelectedBroadcast(PlayerType playerType)
        {
            PlayerType = playerType;
        }
    }
}