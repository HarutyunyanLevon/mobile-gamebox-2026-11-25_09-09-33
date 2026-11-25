using System;

namespace Gamebox.Core
{
    // Register once per container as both interfaces, so publishers and listeners share one instance.
    public sealed class GameplaySignalBus : IGameplaySignalPublisher, IGameplaySignalSource
    {
        public event Action<GameplaySignal> Raised;

        public void Publish(GameplaySignal signal) => Raised?.Invoke(signal);
    }
}
