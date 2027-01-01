using System;

namespace GameProject {
    public enum Carry {
        AcornSpring, AcornWinter, RainSpring, RainSummer, RainWinter, SunSpring, SunSummer, SunAutumn, SunWinter,
        IceSpring, IceSummer, ManSpring, ManSummer, ManAutumn,
    }

    /// <summary>
    /// A garden in four pictures, one for each season. Things can be carried from one to another, and what happens in the
    /// spring shows in the summer.
    /// </summary>
    public readonly record struct Garden : IPuzzle<Garden, Carry> {
        /// <summary>How many moves there are in a year.</summary>
        public const int Length = 10;
        /// <summary>How long the squirrel waits for its acorn, and the swimmer for the sun.</summary>
        public const int Patience = 3, Shivers = 3;

        public int Time { get; init; }
        /// <summary>The acorn is in the ground. It needs rain to come up, then sun to get big.</summary>
        public bool IsPlanted { get; init; }
        public bool IsRaining { get; init; }
        public bool SunIsAway { get; init; }
        /// <summary>0 when there's none, 1 when it just came up, and 2 when it's big enough for some shade.</summary>
        public int Tree { get; init; }
        public int Hunger { get; init; }
        public int Cold { get; init; }
        public bool IceIsUsed { get; init; }
        /// <summary>There's still ice in the pool.</summary>
        public bool IsCool { get; init; }
        public GardenEnding? End { get; init; }

        public static Garden New => default;
        public static Carry[] Moves { get; } = Enum.GetValues<Carry>();

        public bool Won => End == GardenEnding.SummerBreak;
        public bool HasShade => Tree == 2;

        public bool CanUse(Carry move) => move switch {
            Carry.AcornSpring or Carry.AcornWinter => !IsPlanted,
            Carry.RainSpring or Carry.RainSummer or Carry.RainWinter => !IsRaining,
            Carry.SunSpring => !SunIsAway,
            Carry.SunSummer => SunIsAway,
            Carry.IceSpring or Carry.IceSummer => !IceIsUsed,
            _ => true,
        };

        public bool TryDo(Carry move, out Garden next) {
            next = this;
            if (End != null || !CanUse(move)) return false;

            next = (this with { Time = Time + 1 }).Apply(move);
            if (next.End != null) return true;

            if (next.Tree == 0 && next.IsPlanted && next.IsRaining) next = next with { Tree = 1 };
            if (next.Tree == 1 && next.SunIsAway) next = next with { Tree = 2 };
            next = next with {
                Hunger = next.IsPlanted && !next.HasShade ? next.Hunger + 1 : 0,
                Cold = next.SunIsAway ? next.Cold + 1 : 0,
                // It melts while the sun is on it.
                IsCool = next.IsCool && (move == Carry.IceSummer || SunIsAway),
            };
            next = next with {
                End = next.Hunger == Patience ? GardenEnding.Nuts
                    : next.Cold == Shivers ? GardenEnding.ColdFeet
                    : next.Time == Length ? GardenEnding.HappyNewYear : null,
            };
            return true;
        }

        private Garden Apply(Carry move) => move switch {
            Carry.AcornSpring => this with { IsPlanted = true },
            Carry.RainSpring => this with { IsRaining = true },
            Carry.SunSpring => this with { SunIsAway = true },
            Carry.SunSummer => this with { SunIsAway = false },
            Carry.IceSummer => this with { IceIsUsed = true, IsCool = true },
            Carry.ManSummer => this with {
                End = SunIsAway ? GardenEnding.OffSeason
                    : HasShade && IsCool ? GardenEnding.SummerBreak
                    : HasShade || IsCool ? GardenEnding.Slush : GardenEnding.Meltdown,
            },
            Carry.AcornWinter => this with { End = GardenEnding.SquirreledAway },
            Carry.RainSummer => this with { End = GardenEnding.RainedOff },
            Carry.RainWinter => this with { End = GardenEnding.SnowedIn },
            Carry.SunAutumn => this with { End = GardenEnding.PopCorn },
            Carry.SunWinter => this with { End = GardenEnding.RudeAwakening },
            Carry.IceSpring => this with { End = GardenEnding.ColdSnap },
            Carry.ManSpring => this with { End = GardenEnding.NosedOut },
            _ => this with { End = GardenEnding.FallGuy },
        };

        public ulong Key() {
            ulong k = (ulong)(Time * (GardenEndings.Count + 1) + (End is GardenEnding e ? (int)e + 1 : 0));
            foreach (int part in (ReadOnlySpan<int>)[Tree, Hunger, Cold]) k = k * 5 + (ulong)part;
            foreach (bool b in (ReadOnlySpan<bool>)[IsPlanted, IsRaining, SunIsAway, IceIsUsed, IsCool]) k = k * 2 + (b ? 1u : 0u);
            return k;
        }
    }
}
