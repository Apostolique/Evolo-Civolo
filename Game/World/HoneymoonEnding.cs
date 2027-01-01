namespace GameProject {
    public enum HoneymoonEnding {
        LoveAtFirstBite, BrightLights, ThreesACrowd, OldFlames, BugOff, ColdFeet,
        UnderWraps, UnderPressure, SlapHappy, ColdShower, MoodLighting, HoneymoonsOver,
    }

    public static class HoneymoonEndings {
        public const int Count = 12;

        public static string Name(HoneymoonEnding ending) => ending switch {
            HoneymoonEnding.LoveAtFirstBite => "Love at First Bite",
            HoneymoonEnding.BrightLights => "Bright Lights",
            HoneymoonEnding.ThreesACrowd => "Three's a Crowd",
            HoneymoonEnding.OldFlames => "Old Flames",
            HoneymoonEnding.BugOff => "Bug Off",
            HoneymoonEnding.ColdFeet => "Cold Feet",
            HoneymoonEnding.UnderWraps => "Under Wraps",
            HoneymoonEnding.UnderPressure => "Under Pressure",
            HoneymoonEnding.SlapHappy => "Slap Happy",
            HoneymoonEnding.ColdShower => "Cold Shower",
            HoneymoonEnding.MoodLighting => "Mood Lighting",
            _ => "Honeymoon's Over",
        };

        /// <summary>A line about what went wrong. It hints at the fix without giving it away.</summary>
        public static string Line(HoneymoonEnding ending) => ending switch {
            HoneymoonEnding.LoveAtFirstBite => "One toe, two straws.",
            HoneymoonEnding.BrightLights => "It looked so romantic from far away.",
            HoneymoonEnding.ThreesACrowd => "The frog had room for two.",
            HoneymoonEnding.OldFlames => "It got too hot between them.",
            HoneymoonEnding.BugOff => "He keeps that can close.",
            HoneymoonEnding.ColdFeet => "Nobody bites through wool.",
            HoneymoonEnding.UnderWraps => "He got cold without his fire.",
            HoneymoonEnding.UnderPressure => "The can did say not to.",
            HoneymoonEnding.SlapHappy => "Now he's up and his hands are sticky.",
            HoneymoonEnding.ColdShower => "He was having such a nice dream.",
            HoneymoonEnding.MoodLighting => "So dark that they can't find dinner.",
            _ => "Mosquitoes only get one night.",
        };
    }
}
