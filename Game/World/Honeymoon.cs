using System;

namespace GameProject {
    public enum Romance { Light, Can, Toast, Fill, Douse, Splash, Short, Frog, Treat, Sock }

    /// <summary>
    /// Two mosquitoes on their honeymoon. They go one place further toward the light with every move while it's on, past a
    /// frog, a campfire and someone's toes.
    /// </summary>
    public readonly record struct Honeymoon : IPuzzle<Honeymoon, Romance> {
        /// <summary>How many moves are left before the sun comes up.</summary>
        public const int Length = 12;
        public const int Pond = 1, Fire = 2, Camper = 3, Lantern = 4;
        /// <summary>How many moves it takes before the camper is cold without a fire.</summary>
        public const int Cold = 4;

        public int Time { get; init; }
        /// <summary>Where the two of them are.</summary>
        public int Place { get; init; }
        public bool LightIsOn { get; init; }
        /// <summary>The bug spray is out of reach.</summary>
        public bool CanIsGone { get; init; }
        public bool BucketIsFull { get; init; }
        /// <summary>How long the fire has been out, or 0 while it burns.</summary>
        public int FireOut { get; init; }
        /// <summary>How much marshmallow the frog still has in its mouth.</summary>
        public int Chewing { get; init; }
        /// <summary>How long until the sock is back on.</summary>
        public int Barefoot { get; init; }
        public HoneymoonEnding? End { get; init; }

        public static Honeymoon New => new() { LightIsOn = true };
        public static Romance[] Moves { get; } = Enum.GetValues<Romance>();

        public bool Won => End == HoneymoonEnding.LoveAtFirstBite;
        public bool IsWrapped => FireOut >= Cold;

        public bool CanUse(Romance move) => move switch {
            Romance.Can => !CanIsGone,
            Romance.Toast => !CanIsGone && FireOut == 0,
            Romance.Fill => !BucketIsFull,
            Romance.Douse => BucketIsFull && FireOut == 0,
            Romance.Splash or Romance.Short => BucketIsFull,
            Romance.Sock => Barefoot == 0 && !IsWrapped,
            _ => true,
        };

        public bool TryDo(Romance move, out Honeymoon next) {
            next = this;
            if (End != null || !CanUse(move)) return false;

            Honeymoon later = this with {
                Time = Time + 1,
                FireOut = FireOut > 0 ? Math.Min(Cold, FireOut + 1) : 0,
                Chewing = Math.Max(0, Chewing - 1),
                Barefoot = Math.Max(0, Barefoot - 1),
            };
            next = later.Apply(move);
            if (next.End != null) return true;
            if (next.LightIsOn) next = next with { Place = Place + 1 };
            next = next with { End = next.Met() ?? (next.Time == Length ? HoneymoonEnding.HoneymoonsOver : null) };
            return true;
        }

        private Honeymoon Apply(Romance move) => move switch {
            Romance.Light => this with { LightIsOn = !LightIsOn },
            Romance.Can => this with { CanIsGone = true },
            Romance.Toast => this with { End = HoneymoonEnding.UnderPressure },
            Romance.Fill => this with { BucketIsFull = true },
            Romance.Douse => this with { BucketIsFull = false, FireOut = 1 },
            Romance.Splash => this with { End = HoneymoonEnding.ColdShower },
            Romance.Short => this with { End = HoneymoonEnding.MoodLighting },
            Romance.Frog => this with { Chewing = 2 },
            Romance.Treat => this with { End = HoneymoonEnding.SlapHappy },
            _ => this with { Barefoot = 2 },
        };
        /// <summary>What's waiting for them where they are.</summary>
        private HoneymoonEnding? Met() => Place switch {
            Pond when Chewing == 0 => HoneymoonEnding.ThreesACrowd,
            Fire when FireOut == 0 => HoneymoonEnding.OldFlames,
            Camper when !CanIsGone => HoneymoonEnding.BugOff,
            // With the light on they don't stop.
            Camper when LightIsOn => null,
            Camper when IsWrapped => HoneymoonEnding.UnderWraps,
            Camper => Barefoot > 0 ? HoneymoonEnding.LoveAtFirstBite : HoneymoonEnding.ColdFeet,
            Lantern => HoneymoonEnding.BrightLights,
            _ => null,
        };

        public ulong Key() {
            ulong k = (ulong)(Time * (HoneymoonEndings.Count + 1) + (End is HoneymoonEnding e ? (int)e + 1 : 0));
            foreach (int part in (ReadOnlySpan<int>)[Place, FireOut, Chewing, Barefoot]) k = k * 5 + (ulong)part;
            foreach (bool b in (ReadOnlySpan<bool>)[LightIsOn, CanIsGone, BucketIsFull]) k = k * 2 + (b ? 1u : 0u);
            return k;
        }
    }
}
