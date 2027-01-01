using System;

namespace GameProject {
    public enum Letter { Arch, Cup, Pillar, Pick, Ladder, Climb, Go, Snip, Tape, Close, Wake, Yarn, Hole, Flag, Comb }

    /// <summary>
    /// A man in a parcel with nothing in it, and a cat on the lid. The letters of the title are all there is to use. A cat
    /// that's out always brings him back, and a cat that sees an open box always jumps in.
    /// </summary>
    public readonly record struct Parcel : IPuzzle<Parcel, Letter> {
        /// <summary>How many moves are left before it's picked up.</summary>
        public const int Length = 8;
        /// <summary>How many O there are in the title.</summary>
        public const int Rings = 3;

        public int Time { get; init; }
        /// <summary>The U is upside down on the wall. It's only a line until it's cut.</summary>
        public bool HasArch { get; init; }
        public bool IsCut { get; init; }
        /// <summary>A T holds the lid up, with the cat on it.</summary>
        public bool HasPillar { get; init; }
        public bool HasLadder { get; init; }
        /// <summary>She has to be awake to see something roll by.</summary>
        public bool IsAwake { get; init; }
        /// <summary>She's after an O. She'll be back after the next move.</summary>
        public bool IsAway { get; init; }
        public int Rolled { get; init; }
        public ParcelEnding? End { get; init; }

        public static Parcel New => default;
        public static Letter[] Moves { get; } = Enum.GetValues<Letter>();

        public bool Won => End == ParcelEnding.TradingPlaces;

        public bool CanUse(Letter move) => move switch {
            Letter.Arch => !HasArch,
            Letter.Cup => !HasArch && !IsAway,
            Letter.Pillar => !HasPillar,
            Letter.Ladder => !HasLadder,
            Letter.Climb => HasLadder,
            Letter.Go => IsCut,
            Letter.Snip => HasArch && !IsCut,
            // She sits on the tape.
            Letter.Tape => IsAway,
            Letter.Wake => !IsAwake,
            Letter.Yarn or Letter.Hole => Rolled < Rings,
            Letter.Comb => !IsAway,
            _ => true,
        };

        public bool TryDo(Letter move, out Parcel next) {
            next = this;
            if (End != null || !CanUse(move)) return false;

            next = (this with { Time = Time + 1, IsAway = false }).Apply(move);
            if (next.End != null) return true;
            next = next with {
                End = next.IsCut && !next.HasPillar && !next.IsAway ? ParcelEnding.Folded
                    : next.Time == Length ? ParcelEnding.Shipped : null,
            };
            return true;
        }

        private Parcel Apply(Letter move) => move switch {
            Letter.Arch => this with { HasArch = true },
            Letter.Pillar => this with { HasPillar = true },
            Letter.Ladder => this with { HasLadder = true },
            Letter.Snip => this with { IsCut = true },
            Letter.Wake => this with { IsAwake = true },
            Letter.Yarn => this with { Rolled = Rolled + 1, IsAway = IsAwake },
            Letter.Tape => this with { End = IsCut ? ParcelEnding.TradingPlaces : ParcelEnding.IfItFits },
            Letter.Cup => this with { End = ParcelEnding.Catpuccino },
            Letter.Pick => this with { End = ParcelEnding.BottomedOut },
            Letter.Climb => this with { End = ParcelEnding.LowCeiling },
            Letter.Go => this with { End = ParcelEnding.PickOfTheLitter },
            Letter.Close => this with { End = ParcelEnding.Closed },
            Letter.Hole => this with { End = ParcelEnding.TightFit },
            Letter.Flag => this with { End = ParcelEnding.HomeSweetHome },
            _ => this with { End = ParcelEnding.FurReal },
        };

        public ulong Key() {
            ulong k = (ulong)(Time * (ParcelEndings.Count + 1) + (End is ParcelEnding e ? (int)e + 1 : 0));
            k = k * 4 + (ulong)Rolled;
            foreach (bool b in (ReadOnlySpan<bool>)[HasArch, IsCut, HasPillar, HasLadder, IsAwake, IsAway]) k = k * 2 + (b ? 1u : 0u);
            return k;
        }
    }
}
