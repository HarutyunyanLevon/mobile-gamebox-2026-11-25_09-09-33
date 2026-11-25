namespace Gamebox.Core
{
    // One kind field instead of four signal types, so dialogs and tutorials can map or wait on any of them uniformly.
    public enum GameplaySignalKind
    {
        LevelStarted,
        LevelWon,
        ItemFound,
        HintUsed,
    }
}
