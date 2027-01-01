using System;

namespace GameProject {
    public enum Prop { Boot, Gloves, Duster, Near, Light, Go, Mouse }

    /// <summary>
    /// A mouse wants the cheese behind a cat. What's on the stool makes a shadow once the lamp is on, and it takes a big dog to
    /// scare her off. Two noises in a row wake her up, and feathers make the mouse sneeze. The mouse has a shadow too, so the
    /// lamp has to be off before going for the cheese.
    /// </summary>
    public readonly record struct Shadow : IPuzzle<Shadow, Prop> {
        /// <summary>How long it takes to sneeze.</summary>
        public const int Itch = 2;

        public bool HasBoot { get; init; }
        public bool HasGloves { get; init; }
        public bool HasDuster { get; init; }
        /// <summary>The lamp is close, so shadows are big.</summary>
        public bool IsNear { get; init; }
        /// <summary>The last move was a noisy one.</summary>
        public bool IsStirring { get; init; }
        /// <summary>How many moves are left before the sneeze. 0 when there's nothing to sneeze about.</summary>
        public int Tickle { get; init; }
        /// <summary>The cat ran away.</summary>
        public bool IsClear { get; init; }
        /// <summary>The lamp was turned off after that.</summary>
        public bool IsDark { get; init; }
        public ShadowEnding? End { get; init; }

        public static Shadow New => default;
        public static Prop[] Moves { get; } = Enum.GetValues<Prop>();

        public bool Won => End == ShadowEnding.BigCheese;

        public bool CanUse(Prop move) => IsClear ? move == Prop.Go || move == Prop.Light && !IsDark : move switch {
            Prop.Boot => !HasBoot,
            Prop.Gloves => !HasGloves,
            Prop.Duster => !HasDuster,
            Prop.Near => !IsNear,
            _ => true,
        };

        public bool TryDo(Prop move, out Shadow next) {
            next = this;
            if (End != null || !CanUse(move)) return false;

            if (IsClear) {
                next = move == Prop.Light ? this with { IsDark = true } : this with { End = IsDark ? ShadowEnding.BigCheese : ShadowEnding.CatCameBack };
                return true;
            }

            bool noisy = move is Prop.Boot or Prop.Near;
            next = (this with { IsStirring = noisy, Tickle = Math.Max(0, Tickle - 1) }).Apply(move);
            if (next.End != null || next.IsClear) return true;
            next = next with {
                End = noisy && IsStirring ? ShadowEnding.LightSleeper
                    : Tickle == 1 ? ShadowEnding.BlessYou : null,
            };
            return true;
        }

        private Shadow Apply(Prop move) => move switch {
            Prop.Boot => this with { HasBoot = true },
            Prop.Gloves => this with { HasGloves = true },
            Prop.Duster => this with { HasDuster = true, Tickle = Itch },
            Prop.Near => this with { IsNear = true },
            Prop.Go => this with { End = ShadowEnding.FastFood },
            Prop.Mouse => this with { End = ShadowEnding.LargerThanLife },
            _ => (HasBoot, HasGloves, HasDuster) switch {
                (true, true, true) => IsNear ? this with { IsClear = true, Tickle = 0 } : this with { End = ShadowEnding.ToyBreed },
                (true, true, false) => this with { End = ShadowEnding.SomeBunny },
                (true, false, true) => this with { End = ShadowEnding.WakeUpCall },
                (true, false, false) => this with { End = ShadowEnding.PussInBoot },
                (false, true, true) => this with { End = ShadowEnding.TurkeyDinner },
                (false, true, false) => this with { End = ShadowEnding.BirdWatching },
                (false, false, true) => this with { End = ShadowEnding.PeaCocky },
                _ => this with { End = ShadowEnding.Limelight },
            },
        };

        public ulong Key() {
            ulong k = End is ShadowEnding e ? (ulong)e + 1 : 0;
            k = k * 4 + (ulong)Tickle;
            foreach (bool b in (ReadOnlySpan<bool>)[HasBoot, HasGloves, HasDuster, IsNear, IsStirring, IsClear, IsDark]) k = k * 2 + (b ? 1u : 0u);
            return k;
        }
    }
}
