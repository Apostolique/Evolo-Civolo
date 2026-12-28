using System.Text.Json.Serialization;

namespace GameProject {
    public class Settings {
        public int X { get; set; } = 200;
        public int Y { get; set; } = 60;
        public int Width { get; set; } = 480;
        public int Height { get; set; } = 960;
        public bool IsVSync { get; set; } = true;
        public bool IsFullscreen { get; set; } = false;
        public bool IsBorderless { get; set; } = false;
    }

    [JsonSourceGenerationOptions(
        PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
        WriteIndented = true)]
    [JsonSerializable(typeof(Settings))]
    internal partial class SettingsContext : JsonSerializerContext { }
}
