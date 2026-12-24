namespace Scenarios
{
    public static class NpcRegistryComposition
    {
        public static INpcRegistry Create() =>
            new NpcRegistry();
    }
}