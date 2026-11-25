namespace Gamebox.Core
{
    // Games depend on this, so they can raise signals without knowing who listens.
    public interface IGameplaySignalPublisher
    {
        void Publish(GameplaySignal signal);
    }
}
