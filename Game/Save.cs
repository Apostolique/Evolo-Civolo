using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GameProject {
    public enum Place { Planet, House, Island, Egg, Flight, Bottle, Fridge, Snore, Metro, Hair, Pickle, Supper, Honeymoon, Party, Vanity, Rainbow, Zoo, Prison, Parcel, Garden, Jam, Maze, Portrait, Shadow, Tooth, Map }

    /// <summary>For one level, the run in progress, the one before it, and the endings found so far.</summary>
    public class Progress<TMove, TEnding> where TEnding : struct, Enum {
        public List<TMove> Moves { get; set; } = [];
        public List<TMove> LastMoves { get; set; } = [];
        public int LastFatal { get; set; } = -1;
        public List<TEnding> Endings { get; set; } = [];
        /// <summary>The shortest run that led to each ending.</summary>
        public Dictionary<TEnding, List<TMove>> Runs { get; set; } = [];

        public bool Has(TEnding ending) => Endings.Contains(ending);
        public void Add(TEnding ending, IReadOnlyList<TMove> moves) {
            if (!Has(ending)) Endings.Add(ending);
            if (!Runs.TryGetValue(ending, out List<TMove> best) || moves.Count < best.Count) Runs[ending] = [.. moves];
        }
    }

    /// <summary>What the game remembers. The planet's progress is right in it, and the other levels each get their own part.</summary>
    public class Save : Progress<Move, Ending> {
        public Progress<Prank, HouseEnding> House { get; set; } = new();
        public Progress<Nudge, IslandEnding> Island { get; set; } = new();
        public Progress<Care, EggEnding> Egg { get; set; } = new();
        public Progress<Stunt, FlightEnding> Flight { get; set; } = new();
        public Progress<Fiddle, BottleEnding> Bottle { get; set; } = new();
        public Progress<Chore, FridgeEnding> Fridge { get; set; } = new();
        public Progress<Hush, SnoreEnding> Snore { get; set; } = new();
        public Progress<Commute, MetroEnding> Metro { get; set; } = new();
        public Progress<Styling, HairEnding> Hair { get; set; } = new();
        public Progress<Tinker, PickleEnding> Pickle { get; set; } = new();
        public Progress<Hosting, SupperEnding> Supper { get; set; } = new();
        public Progress<Romance, HoneymoonEnding> Honeymoon { get; set; } = new();
        public Progress<Undo, PartyEnding> Party { get; set; } = new();
        public Progress<Primp, VanityEnding> Vanity { get; set; } = new();
        public Progress<Shine, RainbowEnding> Rainbow { get; set; } = new();
        public Progress<Notion, ZooEnding> Zoo { get; set; } = new();
        public Progress<Sob, PrisonEnding> Prison { get; set; } = new();
        public Progress<Letter, ParcelEnding> Parcel { get; set; } = new();
        public Progress<Carry, GardenEnding> Garden { get; set; } = new();
        public Progress<Squeeze, JamEnding> Jam { get; set; } = new();
        public Progress<Turn, MazeEnding> Maze { get; set; } = new();
        public Progress<Pose, PortraitEnding> Portrait { get; set; } = new();
        public Progress<Prop, ShadowEnding> Shadow { get; set; } = new();
        public Progress<Lull, ToothEnding> Tooth { get; set; } = new();
        /// <summary>Where the player was the last time.</summary>
        public Place Place { get; set; }
        public bool Muted { get; set; }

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
