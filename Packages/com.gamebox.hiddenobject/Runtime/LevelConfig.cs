using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using UnityEngine;

namespace Gamebox.HiddenObject
{
    public sealed class LevelConfig : IValidatedConfig
    {
        private const string LevelIdField = "levelId";
        private const string SceneArtKeyField = "sceneArtKey";
        private const string FindListStyleField = "findListStyle";
        private const string ItemsField = "items";

        [JsonProperty(LevelIdField)] public string LevelId { get; set; }
        [JsonProperty(SceneArtKeyField)] public string SceneArtKey { get; set; }
        [JsonProperty("sceneBounds")] public Rect SceneBounds { get; set; }

        // Nullable so a missing value fails validation instead of silently becoming the first style.
        [JsonProperty(FindListStyleField), JsonConverter(typeof(StringEnumConverter))]
        public FindListStyle? FindListStyle { get; set; }

        [JsonProperty(ItemsField)] public List<LevelItemConfig> Items { get; set; }

        public void Validate()
        {
            ConfigValidation.RequireText(LevelId, LevelIdField);
            ConfigValidation.RequireText(SceneArtKey, SceneArtKeyField);
            // A number parses into any enum, so check the value is a named style.
            if (!FindListStyle.HasValue || !Enum.IsDefined(typeof(FindListStyle), FindListStyle.Value))
            {
                throw ConfigValidation.Fail(FindListStyleField, "must be one of pictures, names, silhouettes");
            }

            ValidateItems();
        }

        private void ValidateItems()
        {
            // An empty list is valid: the level shows only its background.
            if (Items == null)
            {
                throw ConfigValidation.Fail(ItemsField, "is missing");
            }

            var ids = new HashSet<string>();
            for (int i = 0; i < Items.Count; i++)
            {
                string itemPath = $"{ItemsField}[{i}]";
                LevelItemConfig item = Items[i] ?? throw ConfigValidation.Fail(itemPath, "is empty");
                item.Validate(itemPath, SceneBounds);
                if (!ids.Add(item.Id))
                {
                    throw ConfigValidation.Fail(LevelItemConfig.IdPath(itemPath), $"'{item.Id}' is used by an earlier item");
                }
            }
        }
    }
}
