namespace GameProject {
    public enum PartyEnding {
        Surprise, DejaVu, EmptyBox, WrapParty, BoxingMatch, NobodyDidIt, FlewOff,
        DadJar, InYourFace, SlipperySlope, WhippedCream, UpsideDownCake, BabySteps,
    }

    public static class PartyEndings {
        public const int Count = 13;

        public static string Name(PartyEnding ending) => ending switch {
            PartyEnding.Surprise => "Surprise Party",
            PartyEnding.DejaVu => "Déjà Vu",
            PartyEnding.EmptyBox => "Empty Box",
            PartyEnding.WrapParty => "Wrap Party",
            PartyEnding.BoxingMatch => "Boxing Match",
            PartyEnding.NobodyDidIt => "Nobody Did It",
            PartyEnding.FlewOff => "Flew Off",
            PartyEnding.DadJar => "Dad Jar",
            PartyEnding.InYourFace => "In Your Face",
            PartyEnding.SlipperySlope => "Slippery Slope",
            PartyEnding.WhippedCream => "Whipped Cream",
            PartyEnding.UpsideDownCake => "Upside-Down Cake",
            _ => "Baby Steps",
        };

        /// <summary>A line about what went wrong. It hints at the fix without giving it away.</summary>
        public static string Line(PartyEnding ending) => ending switch {
            PartyEnding.Surprise => "Nobody will ever know.",
            PartyEnding.DejaVu => "Nothing changed, so nothing changed.",
            PartyEnding.EmptyBox => "She was hoping for a pet.",
            PartyEnding.WrapParty => "That was the first thing to happen.",
            PartyEnding.BoxingMatch => "There's only room for one in there.",
            PartyEnding.NobodyDidIt => "Then who knocked it over?",
            PartyEnding.FlewOff => "It went back to whoever popped it.",
            PartyEnding.DadJar => "He was still lying in the water.",
            PartyEnding.InYourFace => "He wasn't there to catch it.",
            PartyEnding.SlipperySlope => "The foam came last.",
            PartyEnding.WhippedCream => "Grandma added the topping.",
            PartyEnding.UpsideDownCake => "He never slipped, so it never fell.",
            _ => "That's a bit too far back.",
        };
    }
}
