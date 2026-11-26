using VContainer;
using VContainer.Unity;

namespace Gamebox.HiddenObject
{
    public sealed class HiddenObjectLifetimeScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            // shortcut: the package folder exists only in the Editor; load configs through Addressables when the core loop runs on device.
            builder.Register<LevelConfigLoader>(Lifetime.Singleton).WithParameter(LevelConfigLoader.PackageConfigsDirectory);
            // Both are disposable and owned by this scope, so leaving the scene releases every handle and instance of the level.
            builder.Register<AssetHandles>(Lifetime.Singleton);
            builder.Register<LevelSceneBuilder>(Lifetime.Singleton).AsSelf().As<ISceneBounds>();
            builder.RegisterEntryPoint<LevelLoadingEntryPoint>();
        }
    }
}
