namespace GameProject {
    public enum VanityEnding {
        BelleOfTheBall, DoubleDate, HopToIt, Footloose, LookingGlass, FairTrade,
        BlessYou, FootDown, FashionablyLate, SelfLove, HotDate,
    }

    public static class VanityEndings {
        public const int Count = 11;

        public static string Name(VanityEnding ending) => ending switch {
            VanityEnding.BelleOfTheBall => "Belle of the Ball",
            VanityEnding.DoubleDate => "Double Date",
            VanityEnding.HopToIt => "Hop to It",
            VanityEnding.Footloose => "Footloose",
            VanityEnding.LookingGlass => "Looking Glass",
            VanityEnding.FairTrade => "Fair Trade",
            VanityEnding.BlessYou => "Bless You",
            VanityEnding.FootDown => "Foot Down",
            VanityEnding.FashionablyLate => "Fashionably Late",
            VanityEnding.SelfLove => "Self-Love",
            _ => "Hot Date",
        };

        /// <summary>A line about what went wrong. It hints at the fix without giving it away.</summary>
        public static string Line(VanityEnding ending) => ending switch {
            VanityEnding.BelleOfTheBall => "A left one and a right one.",
            VanityEnding.DoubleDate => "Someone followed her there.",
            VanityEnding.HopToIt => "One shoe, one foot.",
            VanityEnding.Footloose => "She left them both at home.",
            VanityEnding.LookingGlass => "Her reflection saw the hand.",
            VanityEnding.FairTrade => "She did it too, one move later.",
            VanityEnding.BlessYou => "They sneezed at the same time.",
            VanityEnding.FootDown => "She came out to get it back.",
            VanityEnding.FashionablyLate => "The coach left without her.",
            VanityEnding.SelfLove => "They're very happy together.",
            _ => "That sheet was old and dry.",
        };
    }
}
