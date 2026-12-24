using FishNet.Broadcast;

namespace NetworkService
{
    internal struct PlayerTypeChangedBroadcast : IBroadcast
    {
        public int ClientId;
        public PlayerType PlayerType;

        public PlayerTypeChangedBroadcast(
            int clientId,
            PlayerType playerType)
        {
            ClientId = clientId;
            PlayerType = playerType;
        }
    }

    internal struct StartBloodExtractionBroadcast : IBroadcast
    {
        public int NpcId;

        public StartBloodExtractionBroadcast(int npcId)
        {
            NpcId = npcId;
        }
    }
}