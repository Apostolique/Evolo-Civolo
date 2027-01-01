using System;

namespace GameProject {
    public enum Sob { Toe, Plug, Bowl, Unplug, Feather, Hair, Photo, Mom, Onion, Sting, Rat, Unlock, Door }

    /// <summary>
    /// A cell with a window that's too high. Every cry brings the water up, and there's a hole in the floor, a chain on his
    /// foot and a guard at the door.
    /// </summary>
    public readonly record struct Prison : IPuzzle<Prison, Sob> {
        /// <summary>How many moves are left before breakfast.</summary>
        public const int Length = 10;
        /// <summary>The rat can reach the key from the first one, his chain ends at the second one, and the window is at the last one.</summary>
        public const int Hatch = 2, ChainEnd = 3, Window = 4;
        /// <summary>How long the guard can't see after the onion.</summary>
        public const int Sore = 3;

        public int Time { get; init; }
        /// <summary>How high the water is.</summary>
        public int Level { get; init; }
        /// <summary>The iron ball is on the drain.</summary>
        public bool IsPlugged { get; init; }
        /// <summary>How many times he cried for nothing.</summary>
        public int Wasted { get; init; }
        public bool FeatherIsUsed { get; init; }
        public bool HairIsUsed { get; init; }
        public bool PhotoIsUsed { get; init; }
        public bool OnionIsUsed { get; init; }
        public int Blind { get; init; }
        public bool HasKey { get; init; }
        public bool IsFree { get; init; }
        public PrisonEnding? End { get; init; }

        public static Prison New => default;
        public static Sob[] Moves { get; } = Enum.GetValues<Sob>();

        public bool Won => End == PrisonEnding.SmoothSailing;
        /// <summary>It only tickles while it's dry.</summary>
        public bool FeatherIsWet => Level >= 2;
        public bool PhotoIsWet => Level >= 3;

        public bool CanUse(Sob move) => move switch {
            Sob.Toe or Sob.Plug or Sob.Bowl => !IsPlugged && !IsFree,
            Sob.Unplug => IsPlugged,
            Sob.Feather => !FeatherIsUsed && !FeatherIsWet,
            Sob.Hair => !HairIsUsed,
            Sob.Photo or Sob.Mom => !PhotoIsUsed && !PhotoIsWet,
            Sob.Onion or Sob.Sting => !OnionIsUsed,
            Sob.Rat => Level >= Hatch && !HasKey && !IsFree,
            _ => HasKey && !IsFree,
        };

        public bool TryDo(Sob move, out Prison next) {
            next = this;
            if (End != null || !CanUse(move)) return false;

            next = (this with { Time = Time + 1, Blind = Math.Max(0, Blind - 1) }).Apply(move);
            if (next.End != null) return true;
            next = next with {
                End = next.Level == Window ? PrisonEnding.SmoothSailing
                    : next.Level >= ChainEnd && !next.IsFree ? PrisonEnding.Anchored
                    : next.Wasted == 2 ? PrisonEnding.DownTheDrain
                    : next.IsDry ? PrisonEnding.RunDry
                    : next.Time == Length ? PrisonEnding.RiseAndShine : null,
            };
            return true;
        }

        private Prison Apply(Sob move) => move switch {
            // It rolls onto the drain after that.
            Sob.Toe => (this with { IsPlugged = true }).Cries(),
            Sob.Plug => this with { IsPlugged = true },
            Sob.Bowl => this with { End = PrisonEnding.ChainReaction },
            Sob.Unplug when Level > 0 => this with { End = PrisonEnding.Flushed },
            Sob.Unplug => this with { IsPlugged = false },
            Sob.Feather => (this with { FeatherIsUsed = true }).Cries(),
            Sob.Hair => (this with { HairIsUsed = true }).Cries(),
            Sob.Photo => (this with { PhotoIsUsed = true }).Cries(),
            Sob.Mom => this with { PhotoIsUsed = true, End = PrisonEnding.ShoulderToCryOn },
            Sob.Onion => (this with { OnionIsUsed = true }).Cries(),
            Sob.Sting => this with { OnionIsUsed = true, Blind = Sore },
            Sob.Rat => Blind > 0 ? this with { HasKey = true } : this with { End = PrisonEnding.SmellARat },
            Sob.Unlock => this with { IsFree = true },
            _ => this with { End = PrisonEnding.OpenDoorPolicy },
        };
        private Prison Cries() => IsPlugged ? this with { Level = Level + 1 } : this with { Wasted = Wasted + 1 };
        /// <summary>There's nothing left to cry about.</summary>
        private bool IsDry => IsPlugged && Level > 0 && HairIsUsed && OnionIsUsed && (FeatherIsUsed || FeatherIsWet) && (PhotoIsUsed || PhotoIsWet);

        public ulong Key() {
            ulong k = (ulong)(Time * (PrisonEndings.Count + 1) + (End is PrisonEnding e ? (int)e + 1 : 0));
            foreach (int part in (ReadOnlySpan<int>)[Level, Wasted, Blind]) k = k * 5 + (ulong)part;
            foreach (bool b in (ReadOnlySpan<bool>)[IsPlugged, FeatherIsUsed, HairIsUsed, PhotoIsUsed, OnionIsUsed, HasKey, IsFree]) k = k * 2 + (b ? 1u : 0u);
            return k;
        }
    }
}
