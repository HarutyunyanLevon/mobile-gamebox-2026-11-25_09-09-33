using Newtonsoft.Json;

namespace Gamebox.HiddenObject
{
    // Axis-aligned rectangle centred on the item position.
    public sealed class HitAreaConfig
    {
        [JsonProperty("width")] public float Width { get; set; }
        [JsonProperty("height")] public float Height { get; set; }
    }
}
