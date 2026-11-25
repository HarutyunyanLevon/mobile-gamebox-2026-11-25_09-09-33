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
        }
    }
}
