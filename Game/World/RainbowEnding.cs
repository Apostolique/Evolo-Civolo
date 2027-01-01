namespace GameProject {
    public enum RainbowEnding {
        PotOfGold, WellDone, WashedUp, KnockKnock, TollRoad, FoolsGold,
        LockedOut, FeelingBlue, HideAndSeek, FiredUp, LightsOut,
    }

    public static class RainbowEndings {
        public const int Count = 11;

        public static string Name(RainbowEnding ending) => ending switch {
            RainbowEnding.PotOfGold => "Pot of Gold",
            RainbowEnding.WellDone => "Well Done",
            RainbowEnding.WashedUp => "Washed Up",
            RainbowEnding.KnockKnock => "Knock Knock",
            RainbowEnding.TollRoad => "Toll Road",
            RainbowEnding.FoolsGold => "Fool's Gold",
            RainbowEnding.LockedOut => "Locked Out",
            RainbowEnding.FeelingBlue => "Feeling Blue",
            RainbowEnding.HideAndSeek => "Hide and Seek",
            RainbowEnding.FiredUp => "Fired Up",
            _ => "Lights Out",
        };

        /// <summary>A line about what went wrong. It hints at the fix without giving it away.</summary>
        public static string Line(RainbowEnding ending) => ending switch {
            RainbowEnding.PotOfGold => "It really was at the end of it.",
            RainbowEnding.WellDone => "The dragon could see him.",
            RainbowEnding.WashedUp => "Rivers are blue.",
            RainbowEnding.KnockKnock => "Nobody's home.",
            RainbowEnding.TollRoad => "It costs one hat.",
            RainbowEnding.FoolsGold => "Gold is yellow too.",
            RainbowEnding.LockedOut => "The key is under the river.",
            RainbowEnding.FeelingBlue => "Leprechauns are supposed to be green.",
            RainbowEnding.HideAndSeek => "He's the same green as the light.",
            RainbowEnding.FiredUp => "Dragons like being red.",
            _ => "No sun, no rainbow.",
        };
    }
}
