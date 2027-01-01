using System;

namespace GameProject {
    public enum Styling { Cut, Wash, Dry, Curl }

    public enum Shape { Long, Neat, Choppy, Round, Patchy, Poodle, Spiky, FlatTop }
    public enum Texture { Flat, Wet, Puffy, Static, Curlers, WetCurlers, Curls, Waves, Tower }

    /// <summary>
    /// A llama at a hair contest. There's time to do each thing once. What it does depends on the hair it's done to, so the
    /// order makes the hairdo.
    /// </summary>
    public readonly record struct Hairdo : IPuzzle<Hairdo, Styling> {
        public const int Length = 4;

        public Shape Shape { get; init; }
        public Texture Texture { get; init; }
        /// <summary>One bit for each thing that was done.</summary>
        public int Used { get; init; }

        public static Hairdo New => new();
        public static Styling[] Moves { get; } = Enum.GetValues<Styling>();

        public bool IsDone => Used == (1 << Length) - 1;
        public HairEnding? End => IsDone ? HairEndings.Of(Shape, Texture) : null;
        public bool Won => End == HairEnding.BestInShow;

        public bool CanUse(Styling move) => (Used & 1 << (int)move) == 0;
        public bool TryDo(Styling move, out Hairdo next) {
            next = this;
            if (!CanUse(move)) return false;

            next = move switch {
                Styling.Cut => this with {
                    Shape = Texture switch {
                        Texture.Flat => Shape.Choppy,
                        Texture.Wet or Texture.Waves => Shape.Neat,
                        Texture.Puffy => Shape.Round,
                        Texture.Static => Shape.Spiky,
                        Texture.Curls => Shape.Poodle,
                        Texture.Tower => Shape.FlatTop,
                        _ => Shape.Patchy,
                    },
                },
                Styling.Wash => this with {
                    Texture = Texture switch {
                        Texture.Curlers => Texture.WetCurlers,
                        Texture.Curls => Texture.Waves,
                        _ => Texture.Wet,
                    },
                },
                Styling.Dry => this with {
                    Texture = Texture switch {
                        Texture.Wet => Texture.Puffy,
                        Texture.Curlers or Texture.WetCurlers => Texture.Curls,
                        _ => Texture.Static,
                    },
                },
                _ => this with {
                    Texture = Texture switch {
                        Texture.Wet => Texture.WetCurlers,
                        Texture.Puffy => Texture.Tower,
                        _ => Texture.Curlers,
                    },
                },
            };
            next = next with { Used = Used | 1 << (int)move };
            return true;
        }

        public ulong Key() => (ulong)(((int)Shape * 16 + (int)Texture) * 16 + Used);
    }
}
