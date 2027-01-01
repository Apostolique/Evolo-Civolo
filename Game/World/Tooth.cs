using System;

namespace GameProject {
    public enum Lull { Window, Blanket, Feather, Fan, Grab, Coin, Shell, Pizza, Foot, Quit }

    /// <summary>
    /// A tooth under a sleeping head. Whatever happens around the bed ends up in the dream, and someone who dreams about birds
    /// with wind in their hair and no blanket floats for a while.
    /// </summary>
    public readonly record struct Tooth : IPuzzle<Tooth, Lull> {
        /// <summary>How many moves there are before the morning.</summary>
        public const int Length = 8;
        /// <summary>How many moves a dream about birds lasts, and how many he floats.</summary>
        public const int Nap = 3, Flight = 3;
        /// <summary>How long it takes to get cold without a blanket, and with a fan on.</summary>
        public const int Chilly = 3, Windy = 2;

        public int Time { get; init; }
        public bool IsShut { get; init; }
        public bool IsBare { get; init; }
        public bool IsWindy { get; init; }
        /// <summary>How much longer there are birds in the dream.</summary>
        public int Birds { get; init; }
        public int Chill { get; init; }
        /// <summary>How much longer he's in the air.</summary>
        public int Air { get; init; }
        public bool HasTooth { get; init; }
        public ToothEnding? End { get; init; }

        public static Tooth New => default;
        public static Lull[] Moves { get; } = Enum.GetValues<Lull>();

        public bool Won => End == ToothEnding.FlyingColors;
        public bool IsFloating => Air > 0;

        public bool CanUse(Lull move) => move switch {
            Lull.Blanket => !IsFloating,
            Lull.Feather => Birds == 0 || IsFloating,
            Lull.Grab => !HasTooth,
            Lull.Shell or Lull.Pizza or Lull.Foot => !IsFloating,
            Lull.Quit => !IsShut,
            _ => true,
        };

        public bool TryDo(Lull move, out Tooth next) {
            next = this;
            if (End != null || !CanUse(move)) return false;

            next = (this with { Time = Time + 1, Birds = Math.Max(0, Birds - 1), Air = Math.Max(0, Air - 1) }).Apply(move, this);
            if (next.End != null) return true;
            if (IsFloating) {
                // The window lets him out, and without the wind he comes down.
                if (!next.IsShut) next = next with { End = ToothEnding.FlownTheCoop };
                else if (next.Air == 0 || !next.IsWindy) next = next with { End = next.HasTooth ? ToothEnding.OutOfPocket : ToothEnding.HardLanding };
                return true;
            }

            if (next.Birds > 0 && next.IsWindy && next.IsBare) return Float(ref next);
            next = next with { Chill = next.IsBare ? next.Chill + 1 : 0 };
            next = next with {
                End = next.Chill >= (next.IsWindy ? Windy : Chilly) ? ToothEnding.ColdFront : next.Time == Length ? ToothEnding.RiseAndShine : null,
            };
            return true;
        }
        private static bool Float(ref Tooth next) {
            next = next.IsShut ? next with { Air = Flight } : next with { End = ToothEnding.FlownTheCoop };
            return true;
        }

        private Tooth Apply(Lull move, Tooth was) => move switch {
            Lull.Window => this with { IsShut = !IsShut },
            Lull.Blanket => this with { IsBare = !IsBare },
            Lull.Feather => this with { Birds = Nap },
            Lull.Fan => this with { IsWindy = !IsWindy },
            Lull.Grab => was.IsFloating ? this with { HasTooth = true } : this with { End = ToothEnding.CaughtInTheAct },
            Lull.Coin => this with { End = HasTooth ? ToothEnding.FlyingColors : ToothEnding.DropOfADime },
            Lull.Shell => this with { End = ToothEnding.WaterBed },
            Lull.Pizza => this with { End = ToothEnding.MidnightSnack },
            Lull.Foot => this with { End = ToothEnding.KickStart },
            _ => this with { End = ToothEnding.OnStrike },
        };

        public ulong Key() {
            ulong k = (ulong)(Time * (ToothEndings.Count + 1) + (End is ToothEnding e ? (int)e + 1 : 0));
            foreach (int part in (ReadOnlySpan<int>)[Birds, Chill, Air]) k = k * 5 + (ulong)part;
            foreach (bool b in (ReadOnlySpan<bool>)[IsShut, IsBare, IsWindy, HasTooth]) k = k * 2 + (b ? 1u : 0u);
            return k;
        }
    }
}
