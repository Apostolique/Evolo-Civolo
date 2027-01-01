namespace GameProject {
    public enum PrisonEnding {
        SmoothSailing, DownTheDrain, Anchored, RunDry, SmellARat, Flushed,
        ShoulderToCryOn, OpenDoorPolicy, ChainReaction, RiseAndShine,
    }

    public static class PrisonEndings {
        public const int Count = 10;

        public static string Name(PrisonEnding ending) => ending switch {
            PrisonEnding.SmoothSailing => "Smooth Sailing",
            PrisonEnding.DownTheDrain => "Down the Drain",
            PrisonEnding.Anchored => "Anchored",
            PrisonEnding.RunDry => "Run Dry",
            PrisonEnding.SmellARat => "Smell a Rat",
            PrisonEnding.Flushed => "Flushed",
            PrisonEnding.ShoulderToCryOn => "Shoulder to Cry On",
            PrisonEnding.OpenDoorPolicy => "Open Door Policy",
            PrisonEnding.ChainReaction => "Chain Reaction",
            _ => "Rise and Shine",
        };

        /// <summary>A line about what went wrong. It hints at the fix without giving it away.</summary>
        public static string Line(PrisonEnding ending) => ending switch {
            PrisonEnding.SmoothSailing => "He cried all the way home.",
            PrisonEnding.DownTheDrain => "There's a hole in the floor.",
            PrisonEnding.Anchored => "The ball stayed down, and so did he.",
            PrisonEnding.RunDry => "It was one tear short.",
            PrisonEnding.SmellARat => "The guard saw it take the key.",
            PrisonEnding.Flushed => "He pulled the plug while he was in there.",
            PrisonEnding.ShoulderToCryOn => "The guard misses his mom too.",
            PrisonEnding.OpenDoorPolicy => "The guard was right behind it.",
            PrisonEnding.ChainReaction => "He was still tied to it.",
            _ => "Breakfast came first.",
        };
    }
}
