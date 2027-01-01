using System;

namespace GameProject {
    public enum Tinker { Rain, Zap, Fill, Jar, Lid, Bulb, Wire, Dip, Lamp, Feed, Swim }

    public enum JarWater { None, Rain, Sea }
    public enum WireEnd { Ground, Lamp, Sea }
    public enum CucumberSpot { Plant, Jar, Lamp }
    public enum Flavor { Raw, Soggy, Pickled }

    /// <summary>
    /// A lighthouse without a light, and a cucumber. A pickle glows when lightning goes through it. The ship gets closer
    /// with every move.
    /// </summary>
    public readonly record struct Pickle : IPuzzle<Pickle, Tinker> {
        /// <summary>How many moves are left before the ship is on the rocks.</summary>
        public const int Length = 11;
        /// <summary>How many moves it takes in a closed jar of sea water.</summary>
        public const int Ready = 2;

        public int Time { get; init; }
        public bool IsGrown { get; init; }
        public CucumberSpot Spot { get; init; }
        public JarWater Water { get; init; }
        public bool LidIsOn { get; init; }
        /// <summary>How long it has been in the closed jar.</summary>
        public int Soaked { get; init; }
        public bool BulbIsOut { get; init; }
        public WireEnd Wire { get; init; }
        public PickleEnding? End { get; init; }

        public static Pickle New => new();
        public static Tinker[] Moves { get; } = Enum.GetValues<Tinker>();

        public bool Won => End == PickleEnding.GreenLight;
        public Flavor Flavor => Water switch {
            JarWater.Sea when Soaked >= Ready => Flavor.Pickled,
            JarWater.Rain when Soaked > 0 => Flavor.Soggy,
            _ => Flavor.Raw,
        };
        /// <summary>The gull takes it if the next move isn't the lid.</summary>
        public bool IsTempting => Spot == CucumberSpot.Jar && !LidIsOn;

        public bool CanUse(Tinker move) => move switch {
            Tinker.Fill => Spot == CucumberSpot.Plant && Water != JarWater.Sea,
            Tinker.Jar => Spot == CucumberSpot.Plant,
            Tinker.Lid => IsTempting,
            Tinker.Bulb => !BulbIsOut,
            Tinker.Wire => Wire != WireEnd.Lamp,
            Tinker.Dip => Wire != WireEnd.Sea,
            Tinker.Lamp => BulbIsOut && Spot != CucumberSpot.Lamp,
            _ => true,
        };

        public bool TryDo(Tinker move, out Pickle next) {
            next = this;
            if (End != null || !CanUse(move)) return false;

            next = Apply(move) with { Time = Time + 1 };
            if (next.Spot == CucumberSpot.Jar && LidIsOn) next = next with { Soaked = Math.Min(Ready, Soaked + 1) };
            if (next.End != null) return true;
            if (IsTempting && next.IsTempting) next = next with { End = PickleEnding.Takeaway };
            else if (next.Time == Length) next = next with { End = PickleEnding.OnTheRocks };
            return true;
        }

        private Pickle Apply(Tinker move) => move switch {
            Tinker.Rain => Rained(),
            Tinker.Zap => this with { End = Struck() },
            Tinker.Fill => this with { Water = JarWater.Sea },
            Tinker.Jar => this with { Spot = CucumberSpot.Jar },
            Tinker.Lid => this with { LidIsOn = true },
            Tinker.Bulb => this with { BulbIsOut = true },
            Tinker.Wire => this with { Wire = WireEnd.Lamp },
            Tinker.Dip => this with { Wire = WireEnd.Sea },
            Tinker.Lamp => this with { Spot = CucumberSpot.Lamp },
            Tinker.Feed => this with { End = Flavor == Flavor.Pickled ? PickleEnding.SourPuss : PickleEnding.MidnightSnack },
            _ => this with { End = PickleEnding.SeaCucumber },
        };
        // An open jar fills up, and what was in it runs over.
        private Pickle Rained() {
            if (Spot != CucumberSpot.Plant) return this;
            return this with { Water = JarWater.Rain, IsGrown = true, End = IsGrown ? PickleEnding.TallOrder : null };
        }
        /// <summary>Lightning always hits the rod, and goes wherever the wire goes.</summary>
        private PickleEnding? Struck() {
            if (Wire == WireEnd.Ground) return null;
            if (Wire == WireEnd.Sea) return PickleEnding.FishFry;
            if (!BulbIsOut) return PickleEnding.BrightSpark;
            if (Spot != CucumberSpot.Lamp) return PickleEnding.HairRaiser;
            return Flavor switch {
                Flavor.Pickled => IsGrown ? PickleEnding.GreenLight : PickleEnding.NightLight,
                Flavor.Soggy => PickleEnding.SoupOfTheDay,
                _ => PickleEnding.TossedSalad,
            };
        }

        public ulong Key() {
            ulong k = (ulong)(Time * (PickleEndings.Count + 1) + (End is PickleEnding e ? (int)e + 1 : 0));
            foreach (int part in (ReadOnlySpan<int>)[(int)Spot, (int)Water, (int)Wire, Soaked]) k = k * 4 + (ulong)part;
            foreach (bool b in (ReadOnlySpan<bool>)[IsGrown, LidIsOn, BulbIsOut]) k = k * 2 + (b ? 1u : 0u);
            return k;
        }
    }
}
