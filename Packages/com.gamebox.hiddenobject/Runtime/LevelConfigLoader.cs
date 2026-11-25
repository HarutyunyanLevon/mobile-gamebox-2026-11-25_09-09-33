using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace Gamebox.HiddenObject
{
    // The only place that touches level files, so tests and the game load through the same path.
    public sealed class LevelConfigLoader
    {
        public const string PackageConfigsDirectory = "Packages/com.gamebox.hiddenobject/Content/Configs";
        public const string LevelsListFileName = "LevelsList.json";
        public const string LevelsFolderName = "Levels";

        private readonly string _configsDirectory;

        public LevelConfigLoader(string configsDirectory)
        {
            _configsDirectory = configsDirectory;
        }

        public IReadOnlyList<LevelConfig> LoadLevels()
        {
            LevelsListConfig list = Load<LevelsListConfig>(Path.Combine(_configsDirectory, LevelsListFileName));
            var levels = new List<LevelConfig>(list.Levels.Count);
            foreach (string fileName in list.Levels)
            {
                levels.Add(LoadLevel(fileName));
            }

            return levels;
        }

        public LevelConfig LoadLevel(string fileName) =>
            Load<LevelConfig>(Path.Combine(_configsDirectory, LevelsFolderName, fileName));

        private static T Load<T>(string path) where T : class, IValidatedConfig
        {
            try
            {
                T config = JsonConvert.DeserializeObject<T>(File.ReadAllText(path))
                    ?? throw new InvalidDataException("file is empty.");
                config.Validate();
                return config;
            }
            catch (Exception e) when (e is JsonException || e is InvalidDataException || e is IOException)
            {
                throw new InvalidDataException($"{Path.GetFileName(path)}: {e.Message}", e);
            }
        }
    }
}
