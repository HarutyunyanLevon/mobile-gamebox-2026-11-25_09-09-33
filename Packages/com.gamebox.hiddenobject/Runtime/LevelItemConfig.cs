using Newtonsoft.Json;
using UnityEngine;

namespace Gamebox.HiddenObject
{
    public sealed class LevelItemConfig
    {
        private const string IdField = "id";
        private const string SpriteKeyField = "spriteKey";
        private const string PositionField = "position";

        [JsonProperty(IdField)] public string Id { get; set; }
        [JsonProperty("displayNameKey")] public string DisplayNameKey { get; set; }
        [JsonProperty(SpriteKeyField)] public string SpriteKey { get; set; }
        [JsonProperty(PositionField)] public Vector2 Position { get; set; }
        [JsonProperty("hitArea")] public HitAreaConfig HitArea { get; set; }

        public static string IdPath(string itemPath) => $"{itemPath}.{IdField}";

        public void Validate(string itemPath, Rect sceneBounds)
        {
            ConfigValidation.RequireText(Id, IdPath(itemPath));
            ConfigValidation.RequireText(SpriteKey, $"{itemPath}.{SpriteKeyField}");
            if (!sceneBounds.Contains(Position))
            {
                throw ConfigValidation.Fail($"{itemPath}.{PositionField}", $"{Position} is outside sceneBounds {sceneBounds}");
            }
        }
    }
}
