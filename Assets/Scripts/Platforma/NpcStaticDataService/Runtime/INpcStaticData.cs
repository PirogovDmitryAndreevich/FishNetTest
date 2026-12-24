namespace Dreams.Platform.NpcStaticDataService
{
    public interface INpcStaticData
    {
        void Load();
        NpcGameConfig GetNpcGameConfig();
    }
}