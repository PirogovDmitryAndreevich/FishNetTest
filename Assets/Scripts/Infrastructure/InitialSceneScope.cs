using Bloodsuckers.Infrastructure;
using Bloodsuckers.Scenarios;
using Dreams.Platform.NpcAssetManagement;
using Dreams.Platform.NpcStaticDataService;
using Dreams.Platform.TimeProvider;
using FishNet.Managing;
using NetworkService;
using UnityCoroutineRunner;
using VContainer;
using VContainer.Unity;

namespace Infrastructure
{
    public class InitialSceneScope : LifetimeScope, ICoroutineRunner
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterComponentInHierarchy<NetworkManager>();

            builder.RegisterComponentInHierarchy<CoroutineRunner>()
                .As<ICoroutineRunner>();

            builder.Register<SceneLoader>(Lifetime.Singleton);

            builder.Register<INetworkService, FishNetNetworkService>(Lifetime.Singleton);

            RegisterNpcDependencies(builder);

            builder.Register<PlayerUpdaterBehaviour>(Lifetime.Singleton);
            builder.Register<NpcUpdater>(Lifetime.Singleton);
            builder.Register<LevelGameLoop>(Lifetime.Singleton);

            builder.RegisterEntryPoint<InitialSceneInitializer>(Lifetime.Singleton);
        }

        private void RegisterNpcDependencies(IContainerBuilder builder)
        {
            builder.Register<ITimeProvider, UnityTimeProvider>(Lifetime.Singleton);
            builder.Register<INpcAssetProvider, NpcAssetProvider>(Lifetime.Singleton);
            builder.Register<INpcStaticData, NpcStaticData>(Lifetime.Singleton);

            builder.Register<INpcConditionFactory, NpcConditionFactory>(Lifetime.Singleton);
            builder.Register<INpcStateFactory, NpcStateFactory>(Lifetime.Singleton);
            builder.Register<INpcComponentFactory, NpcComponentFactory>(Lifetime.Singleton);
            builder.Register<INpcTransitionFactory, NpcTransitionFactory>(Lifetime.Singleton);
            builder.Register<INpcPrefabCreator, NpcPrefabCreator>(Lifetime.Singleton);

            builder.Register<IPeasantNpcComponentCreator, PeasantNpcComponentCreator>(Lifetime.Singleton);
            builder.Register<IPeasantNpcStatesCreator, PeasantNpcStatesCreator>(Lifetime.Singleton);
            builder.Register<IPeasantNpcTransitionsCreator, PeasantNpcTransitionsCreator>(Lifetime.Singleton);
            builder.Register<IPeasantNpcCreator, PeasantNpcCreator>(Lifetime.Singleton);

            builder.Register<INpcFactory, NpcFactory>(Lifetime.Singleton);
        }
    }
}