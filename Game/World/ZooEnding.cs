namespace GameProject {
    public enum ZooEnding {
        MakingASplash, Eek, SomethingInTheWater, Occupied, NiceTry, KeyIngredient, SleepingGiant,
        BigCrush, Takeaway, HangInThere, OutOnALimb, ForgetIt, GreatMinds, ClosingTime,
    }

    public static class ZooEndings {
        public const int Count = 14;

        public static string Name(ZooEnding ending) => ending switch {
            ZooEnding.MakingASplash => "Making a Splash",
            ZooEnding.Eek => "Eek!",
            ZooEnding.SomethingInTheWater => "Something in the Water",
            ZooEnding.Occupied => "Occupied",
            ZooEnding.NiceTry => "Nice Try",
            ZooEnding.KeyIngredient => "Key Ingredient",
            ZooEnding.SleepingGiant => "Sleeping Giant",
            ZooEnding.BigCrush => "Big Crush",
            ZooEnding.Takeaway => "Takeaway",
            ZooEnding.HangInThere => "Hang in There",
            ZooEnding.OutOnALimb => "Out on a Limb",
            ZooEnding.ForgetIt => "Forget It",
            ZooEnding.GreatMinds => "Great Minds",
            _ => "Closing Time",
        };

        /// <summary>A line about what went wrong. It hints at the fix without giving it away.</summary>
        public static string Line(ZooEnding ending) => ending switch {
            ZooEnding.MakingASplash => "It was her idea all along.",
            ZooEnding.Eek => "There's a mouse at the door.",
            ZooEnding.SomethingInTheWater => "The mouse had the same idea.",
            ZooEnding.Occupied => "Someone was in there already.",
            ZooEnding.NiceTry => "The keeper was wide awake.",
            ZooEnding.KeyIngredient => "She ate the nest and the key.",
            ZooEnding.SleepingGiant => "Don't wake her up.",
            ZooEnding.BigCrush => "She hugged him back.",
            ZooEnding.Takeaway => "He ran after his sandwich.",
            ZooEnding.HangInThere => "He'll let go of it next week.",
            ZooEnding.OutOnALimb => "That nest was made for a bird.",
            ZooEnding.ForgetIt => "Nobody remembers the bath.",
            ZooEnding.GreatMinds => "They all think alike.",
            _ => "They ran out of time to think.",
        };
    }
}
