using Dreams.Platform.NpcAssetManagement;
using Dreams.Platform.NpcStaticDataService;
using Dreams.Platform.TimeProvider;
using System;
using VContainer;
using VContainer.Unity;

namespace Bloodsuckers.Infrastructure
{
    internal sealed class NpcSceneScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<ITimeProvider, UnityTimeProvider>(Lifetime.Singleton);
            builder.Register<INpcAssetProvider, NpcAssetProvider>(Lifetime.Singleton);
            builder.Register<INpcStaticData, NpcStaticData>(Lifetime.Singleton);

            builder.Register<INpcConditionFactory, NpcConditionFactory>(Lifetime.Singleton);
            builder.Register<INpcStateFactory,  NpcStateFactory>(Lifetime.Singleton);
            builder.Register<INpcComponentFactory, NpcComponentFactory>(Lifetime.Singleton);
            builder.Register<INpcTransitionFactory, NpcTransitionFactory>(Lifetime.Singleton);
            builder.Register<INpcPrefabCreator,  NpcPrefabCreator>(Lifetime.Singleton);

            RegisterPeasantNpcCreator(builder);

            builder.Register<INpcFactory, NpcFactory>(Lifetime.Singleton);

            builder.RegisterEntryPoint<NpcSceneInitializer>(Lifetime.Singleton);
        }

        private void RegisterPeasantNpcCreator(IContainerBuilder builder)
        {
            builder.Register<IPeasantNpcComponentCreator, PeasantNpcComponentCreator>(Lifetime.Singleton);
            builder.Register<IPeasantNpcStatesCreator, PeasantNpcStatesCreator>(Lifetime.Singleton);
            builder.Register<IPeasantNpcTransitionsCreator, PeasantNpcTransitionsCreator>(Lifetime.Singleton);
            builder.Register<IPeasantNpcCreator,  PeasantNpcCreator>(Lifetime.Singleton);
        }
    }
}