using System.Threading;
using Cysharp.Threading.Tasks;
using VContainer.Unity;

namespace Gamebox.HiddenObject
{
    // shortcut: stands in for the Loading state (none exists yet) and always opens the first listed level; move into the game state machine when it lands.
    // DESIGN-Q: no Loading/Playing state or level selection exists yet.
    public sealed class LevelLoadingEntryPoint : IAsyncStartable
    {
        private readonly LevelConfigLoader _levels;
        private readonly LevelSceneBuilder _builder;

        public LevelLoadingEntryPoint(LevelConfigLoader levels, LevelSceneBuilder builder)
        {
            _levels = levels;
            _builder = builder;
        }

        // VContainer cancels this token when the scene's scope is destroyed, so leaving mid-build stops the build.
        // That is a normal exit, so it must not reach VContainer's handler, which logs it as an error.
        public async UniTask StartAsync(CancellationToken cancellation) =>
            await _builder.BuildAsync(_levels.LoadLevels()[0], cancellation).SuppressCancellationThrow();
    }
}
