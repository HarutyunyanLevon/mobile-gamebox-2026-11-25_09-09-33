namespace Gamebox.Core
{
    // A struct so raising a signal in a gameplay loop allocates nothing.
    public readonly struct GameplaySignal
    {
        public GameplaySignal(GameplaySignalKind kind, string moduleId, string levelId)
        {
            Kind = kind;
            ModuleId = moduleId;
            LevelId = levelId;
        }

        public GameplaySignalKind Kind { get; }
        public string ModuleId { get; }
        public string LevelId { get; }
    }
}
