using Bloodsuckers.Scenarios;

namespace Scenarios
{
    public interface INpcRegistry
    {
        void Register(int npcId, NpcPresenter presenter);
        void Unregister(int npcId);

        bool TryGet(int npcId, out NpcPresenter presenter);
    }
}