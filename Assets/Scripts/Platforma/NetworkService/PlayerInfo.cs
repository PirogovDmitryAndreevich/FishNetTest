namespace NetworkService
{
    internal sealed class PlayerInfo : INetworkPlayerInfo
    {
        public int ClientId { get; }
        public PlayerType PlayerType { get; private set; }

        internal PlayerInfo(int clientId, PlayerType playerType)
        {
            ClientId = clientId;
            PlayerType = playerType;
        }

        internal void SetPlayerType(PlayerType playerType)
        {
            PlayerType = playerType;
        }
    }

    public interface INetworkPlayerInfo
    {
        int ClientId { get; }
        PlayerType PlayerType { get; }
    }
}