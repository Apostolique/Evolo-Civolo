namespace GameProject {
    public enum ToothEnding {
        FlyingColors, FlownTheCoop, OutOfPocket, HardLanding, ColdFront, CaughtInTheAct, DropOfADime, WaterBed, MidnightSnack, KickStart, OnStrike, RiseAndShine,
    }

    public static class ToothEndings {
        public const int Count = 12;

        public static string Name(ToothEnding ending) => ending switch {
            ToothEnding.FlyingColors => "Flying Colors",
            ToothEnding.FlownTheCoop => "Flown the Coop",
            ToothEnding.OutOfPocket => "Out of Pocket",
            ToothEnding.HardLanding => "Hard Landing",
            ToothEnding.ColdFront => "Cold Front",
            ToothEnding.CaughtInTheAct => "Caught in the Act",
            ToothEnding.DropOfADime => "Drop of a Dime",
            ToothEnding.WaterBed => "Water Bed",
            ToothEnding.MidnightSnack => "Midnight Snack",
            ToothEnding.KickStart => "Kick Start",
            ToothEnding.OnStrike => "On Strike",
            _ => "Rise and Shine",
        };

        /// <summary>A line about what went wrong. It hints at the fix without giving it away.</summary>
        public static string Line(ToothEnding ending) => ending switch {
            ToothEnding.FlyingColors => "He'll say he was flying. He was.",
            ToothEnding.FlownTheCoop => "The window was still open.",
            ToothEnding.OutOfPocket => "No tooth, and no coin either.",
            ToothEnding.HardLanding => "He was up there, and she watched.",
            ToothEnding.ColdFront => "He woke up cold.",
            ToothEnding.CaughtInTheAct => "His head is heavier than it looks.",
            ToothEnding.DropOfADime => "He heard that. Tooth first.",
            ToothEnding.WaterBed => "He dreamed about the sea.",
            ToothEnding.MidnightSnack => "He ate the pillow. And the tooth.",
            ToothEnding.KickStart => "His feet are ticklish.",
            ToothEnding.OnStrike => "She wants a dental plan.",
            _ => "The sun works nights too.",
        };
    }
}
