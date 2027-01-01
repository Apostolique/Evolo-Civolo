using System;

namespace GameProject {
    public enum Hush { Window, Lamp, Sock, Pillow, Smother, Harmonica, Pin, Clock, Shove }

    /// <summary>
    /// A bedroom with someone who snores. They breathe once per move, in then out. Whatever is over an open mouth goes down
    /// with a breath in, and up with a breath out.
    /// </summary>
    public readonly record struct Snore : IPuzzle<Snore, Hush> {
        /// <summary>How many moves are left before the alarm.</summary>
        public const int Length = 11;

        public int Time { get; init; }
        public bool WindowIsOpen { get; init; }
        public bool LampIsOn { get; init; }
        /// <summary>It hangs outside, so the window has to be open.</summary>
        public bool HasSock { get; init; }
        /// <summary>It's on a shelf until something knocks it down.</summary>
        public bool HarmonicaIsDown { get; init; }
        public bool IsPlaying { get; init; }
        /// <summary>With the head that high, the mouth is almost closed.</summary>
        public bool PillowIsUnder { get; init; }
        public bool NoseIsPinned { get; init; }
        public SnoreEnding? End { get; init; }

        public static Snore New => new() { LampIsOn = true, HasSock = true };
        public static Hush[] Moves { get; } = Enum.GetValues<Hush>();

        public bool Won => End == SnoreEnding.Lullaby;
        /// <summary>The breath that comes with the next move.</summary>
        public bool BreathesOut => Time % 2 == 0;
        /// <summary>It takes both. Without the pin the air goes through the nose.</summary>
        public bool IsMusic => IsPlaying && NoseIsPinned;

        public bool CanUse(Hush move) => move switch {
            Hush.Sock => HasSock && WindowIsOpen && !PillowIsUnder,
            Hush.Clock => !PillowIsUnder,
            Hush.Pillow => !IsPlaying,
            Hush.Smother => !PillowIsUnder,
            Hush.Harmonica => HarmonicaIsDown && !IsPlaying,
            Hush.Pin => !NoseIsPinned,
            _ => true,
        };

        public bool TryDo(Hush move, out Snore next) {
            next = this;
            if (End != null || !CanUse(move)) return false;

            next = Apply(move) with { Time = Time + 1 };
            if (next.End != null) return true;
            if (next.NoseIsPinned && next.PillowIsUnder && !next.IsPlaying) next = next with { End = SnoreEnding.HotAir };
            else if (next.IsMusic && next.WindowIsOpen) next = next with { End = SnoreEnding.HowlAlong };
            else if (next.IsMusic && !next.LampIsOn) next = next with { End = SnoreEnding.Lullaby };
            else if (next.Time == Length) next = next with { End = SnoreEnding.RiseAndShine };
            return true;
        }

        private Snore Apply(Hush move) => move switch {
            Hush.Window => this with { WindowIsOpen = !WindowIsOpen },
            Hush.Lamp => this with { LampIsOn = !LampIsOn },
            Hush.Sock => this with { HasSock = false, HarmonicaIsDown = BreathesOut, End = BreathesOut ? null : SnoreEnding.FootInMouth },
            Hush.Pillow => this with { PillowIsUnder = !PillowIsUnder },
            Hush.Smother => this with { End = BreathesOut ? SnoreEnding.PillowFight : SnoreEnding.BlessYou },
            Hush.Harmonica => PillowIsUnder ? this with { IsPlaying = true } : this with { End = BreathesOut ? SnoreEnding.FlyingSolo : SnoreEnding.Jukebox },
            Hush.Pin => this with { NoseIsPinned = true },
            Hush.Clock => this with { End = BreathesOut ? SnoreEnding.WakeUpCall : SnoreEnding.TickTock },
            _ => this with { End = SnoreEnding.BearHug },
        };

        public ulong Key() {
            ulong k = (ulong)(Time * (SnoreEndings.Count + 1) + (End is SnoreEnding e ? (int)e + 1 : 0));
            foreach (bool b in (ReadOnlySpan<bool>)[WindowIsOpen, LampIsOn, HasSock, HarmonicaIsDown, IsPlaying, PillowIsUnder, NoseIsPinned]) k = k * 2 + (b ? 1u : 0u);
            return k;
        }
    }
}
