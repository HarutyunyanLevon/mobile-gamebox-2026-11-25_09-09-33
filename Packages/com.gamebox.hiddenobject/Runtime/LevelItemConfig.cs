using Newtonsoft.Json;
using UnityEngine;

namespace Gamebox.HiddenObject
{
    public sealed class LevelItemConfig
    {
        private const string IdField = "id";
        private const string SpriteKeyField = "spriteKey";
        private const string PositionField = "position";
        private const string SortingOrderField = "sortingOrder";

        [JsonProperty(IdField)] public string Id { get; set; }
        [JsonProperty("displayNameKey")] public string DisplayNameKey { get; set; }
        [JsonProperty(SpriteKeyField)] public string SpriteKey { get; set; }

        // Scene space (the same units as sceneBounds), so the item stays put on the background at any screen size.
        // Nullable so a missing value fails validation instead of silently becoming zero.
        [JsonProperty(PositionField)] public Vector2? Position { get; set; }
        [JsonProperty(SortingOrderField)] public int? SortingOrder { get; set; }

        [JsonProperty("hitArea")] public HitAreaConfig HitArea { get; set; }

        public static string IdPath(string itemPath) => $"{itemPath}.{IdField}";

        public void Validate(string itemPath, Rect sceneBounds)
        {
            ConfigValidation.RequireText(Id, IdPath(itemPath));
            // From here on the id is known, so errors name the item as well as its index.
            string namedPath = $"{itemPath} '{Id}'";
            ConfigValidation.RequireText(SpriteKey, $"{namedPath}.{SpriteKeyField}");
            if (!SortingOrder.HasValue)
            {
                throw ConfigValidation.Fail($"{namedPath}.{SortingOrderField}", "is missing");
            }

            if (!Position.HasValue)
            {
                throw ConfigValidation.Fail($"{namedPath}.{PositionField}", "is missing");
            }

            if (!sceneBounds.Contains(Position.Value))
            {
                throw ConfigValidation.Fail($"{namedPath}.{PositionField}", $"{Position.Value} is outside sceneBounds {sceneBounds}");
            }
        }
    }
}
