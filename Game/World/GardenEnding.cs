namespace GameProject {
    public enum GardenEnding {
        SummerBreak, Meltdown, Slush, OffSeason, NosedOut, FallGuy, Nuts, ColdFeet,
        SquirreledAway, RainedOff, SnowedIn, PopCorn, RudeAwakening, ColdSnap, HappyNewYear,
    }

    public static class GardenEndings {
        public const int Count = 15;

        public static string Name(GardenEnding ending) => ending switch {
            GardenEnding.SummerBreak => "Summer Break",
            GardenEnding.Meltdown => "Meltdown",
            GardenEnding.Slush => "Slush",
            GardenEnding.OffSeason => "Off Season",
            GardenEnding.NosedOut => "Nosed Out",
            GardenEnding.FallGuy => "Fall Guy",
            GardenEnding.Nuts => "Nuts",
            GardenEnding.ColdFeet => "Cold Feet",
            GardenEnding.SquirreledAway => "Squirreled Away",
            GardenEnding.RainedOff => "Rained Off",
            GardenEnding.SnowedIn => "Snowed In",
            GardenEnding.PopCorn => "Pop Corn",
            GardenEnding.RudeAwakening => "Rude Awakening",
            GardenEnding.ColdSnap => "Cold Snap",
            _ => "Happy New Year",
        };

        /// <summary>A line about what went wrong. It hints at the fix without giving it away.</summary>
        public static string Line(GardenEnding ending) => ending switch {
            GardenEnding.SummerBreak => "He's never going back.",
            GardenEnding.Meltdown => "He saw it for three seconds.",
            GardenEnding.Slush => "Shade or ice. He needed both.",
            GardenEnding.OffSeason => "It's not summer without the sun.",
            GardenEnding.NosedOut => "The bunny found the carrot.",
            GardenEnding.FallGuy => "The crows think he's the scarecrow.",
            GardenEnding.Nuts => "The squirrel wants its acorn back.",
            GardenEnding.ColdFeet => "Someone took the sun for too long.",
            GardenEnding.SquirreledAway => "The bear likes acorns too.",
            GardenEnding.RainedOff => "So much for the beach.",
            GardenEnding.SnowedIn => "Rain is snow over there.",
            GardenEnding.PopCorn => "The corn wasn't ready for that.",
            GardenEnding.RudeAwakening => "The bear thought it was spring.",
            GardenEnding.ColdSnap => "The flowers weren't ready for that.",
            _ => "That year went by fast.",
        };
    }
}
