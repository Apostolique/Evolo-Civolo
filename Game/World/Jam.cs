using System;

namespace GameProject {
    public enum Squeeze { Drive, Reverse, FrontTire, BackTire, LetGo, ButterDriver, ButterBus, ButterRoof, ButterElephant, Push, Lift, Jack }

    /// <summary>
    /// A bus that's too tall for a bridge. It fits once it's low enough, so it takes flat tires, no balloons and an elephant on
    /// board. The driver pumps the tires back up until his hands are stuck to the wheel.
    /// </summary>
    public readonly record struct Jam : IPuzzle<Jam, Squeeze> {
        /// <summary>How many moves there are before the night.</summary>
        public const int Length = 8;
        /// <summary>How many spoons of peanut butter are in the jar.</summary>
        public const int Spoons = 2;
        /// <summary>How long the elephant stays on the bus, counting the move that gets it in.</summary>
        public const int Meal = 3;

        public int Time { get; init; }
        public int Used { get; init; }
        public bool IsGreased { get; init; }
        /// <summary>The driver can't leave the wheel anymore.</summary>
        public bool IsSticky { get; init; }
        public bool FrontIsFlat { get; init; }
        public bool BackIsFlat { get; init; }
        public bool HasLetGo { get; init; }
        /// <summary>How much longer the elephant stays on board. 0 when it's out.</summary>
        public int Stay { get; init; }
        public JamEnding? End { get; init; }

        public static Jam New => default;
        public static Squeeze[] Moves { get; } = Enum.GetValues<Squeeze>();

        public bool Won => End == JamEnding.LowRider;
        public bool IsAboard => Stay > 0;
        /// <summary>From 0 to 5. It fits at 5.</summary>
        public int Sag => (FrontIsFlat ? 1 : 0) + (BackIsFlat ? 1 : 0) + (HasLetGo ? 1 : 0) + (IsAboard ? 2 : 0);

        public bool CanUse(Squeeze move) => move switch {
            Squeeze.Reverse or Squeeze.Push => !IsAboard,
            Squeeze.FrontTire => !FrontIsFlat,
            Squeeze.BackTire => !BackIsFlat,
            Squeeze.LetGo => !HasLetGo,
            Squeeze.Lift => !HasLetGo && !IsAboard,
            Squeeze.ButterDriver => Used < Spoons && !IsSticky,
            Squeeze.ButterRoof => Used < Spoons && !IsGreased,
            Squeeze.ButterBus or Squeeze.ButterElephant => Used < Spoons && !IsAboard,
            _ => true,
        };

        public bool TryDo(Squeeze move, out Jam next) {
            next = this;
            if (End != null || !CanUse(move)) return false;

            next = (this with { Time = Time + 1, Stay = Math.Max(0, Stay - 1) }).Apply(move, this);
            if (next.End != null) return true;
            if (!next.IsSticky) next = next with { FrontIsFlat = false, BackIsFlat = false };
            if (next.Time == Length) next = next with { End = JamEnding.ParkingSpot };
            return true;
        }

        private Jam Apply(Squeeze move, Jam was) => move switch {
            Squeeze.FrontTire or Squeeze.BackTire when was.IsAboard => this with { End = JamEnding.Blowout },
            Squeeze.FrontTire => this with { FrontIsFlat = true },
            Squeeze.BackTire => this with { BackIsFlat = true },
            Squeeze.LetGo => this with { HasLetGo = true },
            Squeeze.ButterDriver => this with { Used = Used + 1, IsSticky = true },
            Squeeze.ButterBus => this with { Used = Used + 1, Stay = Meal - 1 },
            Squeeze.ButterRoof => this with { Used = Used + 1, IsGreased = true },
            Squeeze.ButterElephant => this with { End = JamEnding.FoodComa },
            Squeeze.Drive => this with {
                End = was.Sag == 5 ? JamEnding.LowRider
                    : IsGreased ? JamEnding.Butterfingers
                    : was.IsAboard ? JamEnding.RaisingTheRoof : JamEnding.OpenTop,
            },
            Squeeze.Reverse => this with { End = JamEnding.RearEnded },
            Squeeze.Push => this with { End = JamEnding.Accordion },
            Squeeze.Lift => this with { End = JamEnding.FlightRisk },
            _ => this with { End = JamEnding.JackedUp },
        };

        public ulong Key() {
            ulong k = (ulong)(Time * (JamEndings.Count + 1) + (End is JamEnding e ? (int)e + 1 : 0));
            foreach (int part in (ReadOnlySpan<int>)[Used, Stay]) k = k * 4 + (ulong)part;
            foreach (bool b in (ReadOnlySpan<bool>)[IsGreased, IsSticky, FrontIsFlat, BackIsFlat, HasLetGo]) k = k * 2 + (b ? 1u : 0u);
            return k;
        }
    }
}
