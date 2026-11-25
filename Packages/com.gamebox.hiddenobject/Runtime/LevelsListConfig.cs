using System.Collections.Generic;
using Newtonsoft.Json;

namespace Gamebox.HiddenObject
{
    // Level file names; their order is the play order.
    public sealed class LevelsListConfig : IValidatedConfig
    {
        private const string LevelsField = "levels";

        [JsonProperty(LevelsField)] public List<string> Levels { get; set; }

        public void Validate()
        {
            if (Levels == null || Levels.Count == 0)
            {
                throw ConfigValidation.Fail(LevelsField, "must list at least one level file");
            }

            for (int i = 0; i < Levels.Count; i++)
            {
                ConfigValidation.RequireText(Levels[i], $"{LevelsField}[{i}]");
            }
        }
    }
}
