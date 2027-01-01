namespace GameProject {
    public enum SupperEnding {
        FiveStars, LastSupper, WetBlanket, WrongAddress, Flambe, TakeASeat,
        FingerFood, WateredDown, ClearSoup, StoneCold, BoilingOver, TaDa,
    }

    public static class SupperEndings {
        public const int Count = 12;

        public static string Name(SupperEnding ending) => ending switch {
            SupperEnding.FiveStars => "Five Stars",
            SupperEnding.LastSupper => "The Last Supper",
            SupperEnding.WetBlanket => "Wet Blanket",
            SupperEnding.WrongAddress => "Wrong Address",
            SupperEnding.Flambe => "Flambé",
            SupperEnding.TakeASeat => "Take a Seat",
            SupperEnding.FingerFood => "Finger Food",
            SupperEnding.WateredDown => "Watered Down",
            SupperEnding.ClearSoup => "Clear Soup",
            SupperEnding.StoneCold => "Stone Cold",
            SupperEnding.BoilingOver => "Boiling Over",
            _ => "Ta-Da",
        };

        /// <summary>A line about what went wrong. It hints at the fix without giving it away.</summary>
        public static string Line(SupperEnding ending) => ending switch {
            SupperEnding.FiveStars => "It's staying for dessert.",
            SupperEnding.LastSupper => "It came in a bit fast.",
            SupperEnding.WetBlanket => "A soaked one doesn't catch the wind.",
            SupperEnding.WrongAddress => "It couldn't see you in the dark.",
            SupperEnding.Flambe => "It was still hot from the trip.",
            SupperEnding.TakeASeat => "So it took the only one left.",
            SupperEnding.FingerFood => "It was told there'd be dinner.",
            SupperEnding.WateredDown => "It rained in the soup.",
            SupperEnding.ClearSoup => "There's nothing in it.",
            SupperEnding.StoneCold => "Rocks take a while to cook.",
            SupperEnding.BoilingOver => "Nobody was watching the pot.",
            _ => "That only works in shows.",
        };
    }
}
