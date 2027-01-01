using System;

namespace GameProject {
    public enum Primp { Candle, Shoe, Back, Perfume, Take, Wear, Cover, Leave, Kiss, Burn }
    public enum ShoeSpot { Foot, Sill, Gone }

    /// <summary>
    /// A lady with one shoe, and a mirror that's one move behind her. Whatever she does, her reflection does it on the next
    /// move, and what's on the sill can be reached from both sides.
    /// </summary>
    public readonly record struct Vanity : IPuzzle<Vanity, Primp> {
        /// <summary>How many moves the coach waits.</summary>
        public const int Length = 12;
        /// <summary>How long it takes before her reflection comes to get the shoe.</summary>
        public const int Patience = 4;

        public int Time { get; init; }
        public bool IsLit { get; init; }
        public bool IsCovered { get; init; }
        /// <summary>The shoe that she came with.</summary>
        public ShoeSpot Shoe { get; init; }
        /// <summary>The same one in the mirror.</summary>
        public ShoeSpot Mirrored { get; init; }
        /// <summary>How long ago she took it, or 0.</summary>
        public int Since { get; init; }
        public bool IsWorn { get; init; }
        /// <summary>What her reflection is about to do.</summary>
        public Primp? Late { get; init; }
        public VanityEnding? End { get; init; }

        public static Vanity New => default;
        public static Primp[] Moves { get; } = Enum.GetValues<Primp>();

        public bool Won => End == VanityEnding.BelleOfTheBall;
        /// <summary>There's someone in the mirror.</summary>
        public bool IsWatched => IsLit && !IsCovered;
        public bool HasOther => Mirrored == ShoeSpot.Gone;

        public bool CanUse(Primp move) => move switch {
            Primp.Candle => !IsLit,
            Primp.Shoe => Shoe == ShoeSpot.Foot,
            Primp.Back => Shoe == ShoeSpot.Sill,
            Primp.Take => IsWatched && Mirrored == ShoeSpot.Sill,
            Primp.Wear => HasOther && !IsWorn,
            Primp.Cover => !IsCovered,
            Primp.Kiss => IsWatched,
            Primp.Burn => IsLit,
            _ => true,
        };

        public bool TryDo(Primp move, out Vanity next) {
            next = this;
            if (End != null || !CanUse(move)) return false;

            Vanity later = this with { Time = Time + 1, Since = Since > 0 ? Since + 1 : 0 };
            next = later.Apply(move);
            if (next.End != null) return true;
            // It was dark, so there was nobody to copy it.
            if (IsWatched && next.IsWatched && Late is Primp late) next = next.Copy(late);
            next = next with { Late = next.IsWatched && move != Primp.Candle ? move : null };
            if (next.End == null && next.IsWatched && next.Since >= Patience) next = next.Ends(VanityEnding.FootDown);
            if (next.End == null && next.Time == Length) next = next.Ends(VanityEnding.FashionablyLate);
            return true;
        }

        private Vanity Apply(Primp move) => move switch {
            Primp.Candle => this with { IsLit = true, Mirrored = Shoe },
            Primp.Shoe => this with { Shoe = ShoeSpot.Sill },
            Primp.Back => this with { Shoe = ShoeSpot.Foot },
            Primp.Perfume => Late == Primp.Perfume ? Ends(VanityEnding.BlessYou) : this,
            Primp.Take => Late == Primp.Perfume ? this with { Mirrored = ShoeSpot.Gone, Since = 1 } : Ends(VanityEnding.LookingGlass),
            Primp.Wear => this with { IsWorn = true },
            Primp.Cover => this with { IsCovered = true },
            Primp.Kiss => Ends(VanityEnding.SelfLove),
            Primp.Burn => Ends(VanityEnding.HotDate),
            _ => Ends(Left()),
        };
        private VanityEnding Left() {
            int shoes = (Shoe == ShoeSpot.Foot ? 1 : 0) + (IsWorn ? 1 : 0);
            return shoes switch {
                0 => VanityEnding.Footloose,
                1 => VanityEnding.HopToIt,
                _ => IsCovered ? VanityEnding.BelleOfTheBall : VanityEnding.DoubleDate,
            };
        }
        /// <summary>Her reflection does what she did before.</summary>
        private Vanity Copy(Primp late) => late switch {
            Primp.Shoe when Mirrored == ShoeSpot.Foot => this with { Mirrored = ShoeSpot.Sill },
            Primp.Back when Mirrored == ShoeSpot.Sill => this with { Mirrored = ShoeSpot.Foot },
            Primp.Take when Shoe == ShoeSpot.Sill => Ends(VanityEnding.FairTrade),
            _ => this,
        };
        private Vanity Ends(VanityEnding ending) => this with { End = ending };

        public ulong Key() {
            ulong k = (ulong)(Time * (VanityEndings.Count + 1) + (End is VanityEnding e ? (int)e + 1 : 0));
            foreach (int part in (ReadOnlySpan<int>)[(int)Shoe, (int)Mirrored, Since, Late is Primp late ? (int)late + 1 : 0]) k = k * 12 + (ulong)part;
            foreach (bool b in (ReadOnlySpan<bool>)[IsLit, IsCovered, IsWorn]) k = k * 2 + (b ? 1u : 0u);
            return k;
        }
    }
}
