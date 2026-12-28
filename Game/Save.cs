using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GameProject {
    /// <summary>The run in progress, the one before it, and the endings found so far.</summary>
    public class Save {
        public List<Move> Moves { get; set; } = [];
        public List<Move> LastMoves { get; set; } = [];
        public int LastFatal { get; set; } = -1;
        public List<Ending> Endings { get; set; } = [];
        public bool Muted { get; set; }

        public bool Has(Ending ending) => Endings.Contains(ending);
        public void Add(Ending ending) {
            if (!Has(ending)) Endings.Add(ending);
        }

        public static Save Read() {
            try {
                return GameRoot.LoadJson("Save.json", SaveContext.Default.Save) ?? new Save();
            } catch (Exception e) when (e is JsonException or IOException) {
                return new Save();
            }
        }
        public void Write() {
            try {
                GameRoot.SaveJson("Save.json", this, SaveContext.Default.Save);
            } catch (IOException) {
                // A full disk shouldn't end the game.
            }
        }
    }

    [JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, UseStringEnumConverter = true)]
    [JsonSerializable(typeof(Save))]
    internal partial class SaveContext : JsonSerializerContext { }
}
