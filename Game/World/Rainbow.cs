using System;

namespace GameProject {
    public enum Shine { Rain, Red, Yellow, Green, Blue, Clear, Dragon, Gate, Him, Key, Go }
    public enum Hue { None, Red, Yellow, Green, Blue }

    /// <summary>
    /// A leprechaun on his way to his gold, and a rainbow to take colors from. Whatever has the color of the light isn't
    /// there. Each color can be used once, and there's one pot of blue paint.
    /// </summary>
    public readonly record struct Rainbow : IPuzzle<Rainbow, Shine> {
        /// <summary>How many moves are left before the sun goes down.</summary>
        public const int Length = 12;
        public const int AtDragon = 1, AtRiver = 2, AtGate = 3, AtTroll = 4, AtGold = 5;

        public int Time { get; init; }
        /// <summary>Where he is.</summary>
        public int Place { get; init; }
        public bool IsGoing { get; init; }
        public bool IsOut { get; init; }
        /// <summary>The color in front of the sun.</summary>
        public Hue Light { get; init; }
        /// <summary>The colors that are used up, with one bit for each.</summary>
        public int Used { get; init; }
        public bool PaintIsGone { get; init; }
        public Hue Gate { get; init; }
        public bool HasKey { get; init; }
        public RainbowEnding? End { get; init; }

        public static Rainbow New => new() { Gate = Hue.Red };
        public static Shine[] Moves { get; } = Enum.GetValues<Shine>();

        public bool Won => End == RainbowEnding.PotOfGold;
        public static Hue HueOf(Shine move) => move switch {
            Shine.Red => Hue.Red,
            Shine.Yellow => Hue.Yellow,
            Shine.Green => Hue.Green,
            Shine.Blue => Hue.Blue,
            _ => Hue.None,
        };
        public bool Has(Hue hue) => IsOut && (Used & 1 << (int)hue) == 0;

        public bool CanUse(Shine move) => move switch {
            Shine.Red or Shine.Yellow or Shine.Green or Shine.Blue => Has(HueOf(move)),
            Shine.Clear => Light != Hue.None,
            Shine.Dragon => !PaintIsGone && Light != Hue.Red && Place < AtDragon,
            Shine.Gate => !PaintIsGone && Light != Gate && Place < AtGate,
            Shine.Him => !PaintIsGone && Light != Hue.Green,
            Shine.Key => Light == Hue.Blue && !HasKey,
            Shine.Go => !IsGoing,
            _ => true,
        };

        public bool TryDo(Shine move, out Rainbow next) {
            next = this;
            if (End != null || !CanUse(move)) return false;

            next = (this with { Time = Time + 1 }).Apply(move);
            if (next.End != null) return true;
            // Nobody walks while they aren't there.
            if (next.IsGoing && next.Light != Hue.Green) next = next with { Place = next.Place + 1 };
            next = next with { End = (next.Place != Place ? next.Met() : null) ?? (next.Time == Length ? RainbowEnding.LightsOut : null) };
            return true;
        }

        private Rainbow Apply(Shine move) => move switch {
            Shine.Rain => this with { IsOut = true },
            Shine.Red or Shine.Yellow or Shine.Green or Shine.Blue => this with { Light = HueOf(move), Used = Used | 1 << (int)HueOf(move) },
            Shine.Clear => this with { Light = Hue.None },
            Shine.Dragon => Ends(RainbowEnding.FiredUp),
            Shine.Gate => this with { PaintIsGone = true, Gate = Hue.Blue },
            Shine.Him => Ends(RainbowEnding.FeelingBlue),
            Shine.Key => this with { HasKey = true },
            _ => Light == Hue.Green ? Ends(RainbowEnding.HideAndSeek) : this with { IsGoing = true },
        };
        /// <summary>What's waiting for him where he is.</summary>
        private RainbowEnding? Met() => Place switch {
            AtDragon when Light != Hue.Red => RainbowEnding.WellDone,
            AtRiver when Light != Hue.Blue => RainbowEnding.WashedUp,
            AtGate when Light != Gate => RainbowEnding.KnockKnock,
            AtTroll when Light != Hue.Yellow => RainbowEnding.TollRoad,
            AtGold when Light == Hue.Yellow => RainbowEnding.FoolsGold,
            AtGold => HasKey ? RainbowEnding.PotOfGold : RainbowEnding.LockedOut,
            _ => null,
        };
        private Rainbow Ends(RainbowEnding ending) => this with { End = ending };

        public ulong Key() {
            ulong k = (ulong)(Time * (RainbowEndings.Count + 1) + (End is RainbowEnding e ? (int)e + 1 : 0));
            foreach (int part in (ReadOnlySpan<int>)[Place, (int)Light, Used, (int)Gate]) k = k * 32 + (ulong)part;
            foreach (bool b in (ReadOnlySpan<bool>)[IsGoing, IsOut, PaintIsGone, HasKey]) k = k * 2 + (b ? 1u : 0u);
            return k;
        }
    }
}
