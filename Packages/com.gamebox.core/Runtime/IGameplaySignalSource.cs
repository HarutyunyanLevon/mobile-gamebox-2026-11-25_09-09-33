using System;

namespace Gamebox.Core
{
    // Systems depend on this; they unsubscribe with -= when their lifetime ends.
    public interface IGameplaySignalSource
    {
        event Action<GameplaySignal> Raised;
    }
}
