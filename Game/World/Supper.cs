using System;

namespace GameProject {
    public enum Hosting { Cloth, Dig, Rocks, Boil, Serve, Rain, Torch, Bell }

    public enum PotSpot { Ground, Volcano, Table }

    /// <summary>
    /// Two dinosaurs are having an asteroid over for dinner. It gets closer with every move. What matters is how
    /// everything is when it lands.
    /// </summary>
    public readonly record struct Supper : IPuzzle<Supper, Hosting> {
        /// <summary>How many moves it takes to get there.</summary>
        public const int Top = 11;
        /// <summary>It's in the rain cloud between these two.</summary>
        public const int CloudTop = 6, CloudBottom = 4;
        /// <summary>How many moves the soup takes, and how many it takes to boil over.</summary>
        public const int Ready = 2, Over = 4;

        public int Height { get; init; }
        public bool ClothIsUp { get; init; }
        public bool ClothIsWet { get; init; }
        public bool IsDug { get; init; }
        public bool HasRocks { get; init; }
        public PotSpot Pot { get; init; }
        public int Cooked { get; init; }
        public bool IsWatery { get; init; }
        public bool TorchIsLit { get; init; }
        public bool IsCool { get; init; }
        public SupperEnding? End { get; init; }

        public static Supper New => new() { Height = Top };
        public static Hosting[] Moves { get; } = Enum.GetValues<Hosting>();

        public bool Won => End == SupperEnding.FiveStars;
        public bool IsInCloud => Height is <= CloudTop and >= CloudBottom;

        public bool CanUse(Hosting move) => move switch {
            Hosting.Cloth => !ClothIsUp,
            Hosting.Dig => !IsDug,
            Hosting.Rocks => IsDug && !HasRocks && Pot == PotSpot.Ground,
            Hosting.Boil => Pot == PotSpot.Ground,
            Hosting.Serve => Pot != PotSpot.Table,
            Hosting.Torch => !TorchIsLit,
            _ => true,
        };

        public bool TryDo(Hosting move, out Supper next) {
            next = this;
            if (End != null || !CanUse(move)) return false;

            next = Apply(move);
            if (next.End != null) return true;
            if (Pot == PotSpot.Volcano && next.Pot == PotSpot.Volcano) next = next with { Cooked = Cooked + 1 };
            if (next.Cooked == Over) {
                next = next with { End = SupperEnding.BoilingOver };
                return true;
            }
            next = next with { Height = move == Hosting.Bell ? 0 : Height - 1 };
            if (next.Height == 0) next = next with { End = next.Landed() };
            return true;
        }

        private Supper Apply(Hosting move) => move switch {
            // The pot goes with it.
            Hosting.Cloth => this with { ClothIsUp = true, End = Pot == PotSpot.Table ? SupperEnding.TaDa : null },
            Hosting.Dig => this with { IsDug = true },
            Hosting.Rocks => this with { HasRocks = true },
            Hosting.Boil => this with { Pot = PotSpot.Volcano },
            Hosting.Serve => this with { Pot = PotSpot.Table },
            Hosting.Torch => this with { TorchIsLit = true },
            // It all turns to steam on the way down when there's something that hot in the cloud.
            Hosting.Rain when IsInCloud => this with { IsCool = true },
            Hosting.Rain => this with { TorchIsLit = false, ClothIsWet = ClothIsWet || !ClothIsUp, IsWatery = IsWatery || Pot == PotSpot.Table },
            _ => this,
        };
        private SupperEnding Landed() {
            if (!ClothIsUp) return SupperEnding.LastSupper;
            if (ClothIsWet) return SupperEnding.WetBlanket;
            if (!TorchIsLit) return SupperEnding.WrongAddress;
            if (!IsCool) return SupperEnding.Flambe;
            if (!IsDug) return SupperEnding.TakeASeat;
            if (Pot != PotSpot.Table) return SupperEnding.FingerFood;
            if (IsWatery) return SupperEnding.WateredDown;
            if (!HasRocks) return SupperEnding.ClearSoup;
            return Cooked < Ready ? SupperEnding.StoneCold : SupperEnding.FiveStars;
        }

        public ulong Key() {
            ulong k = (ulong)(Height * (SupperEndings.Count + 1) + (End is SupperEnding e ? (int)e + 1 : 0));
            k = (k * 3 + (ulong)Pot) * (Over + 1) + (ulong)Cooked;
            foreach (bool b in (ReadOnlySpan<bool>)[ClothIsUp, ClothIsWet, IsDug, HasRocks, IsWatery, TorchIsLit, IsCool]) k = k * 2 + (b ? 1u : 0u);
            return k;
        }
    }
}
