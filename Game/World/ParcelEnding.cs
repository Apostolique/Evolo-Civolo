namespace GameProject {
    public enum ParcelEnding {
        TradingPlaces, IfItFits, Folded, PickOfTheLitter, LowCeiling, TightFit, BottomedOut,
        Closed, HomeSweetHome, Catpuccino, FurReal, Shipped,
    }

    public static class ParcelEndings {
        public const int Count = 12;

        public static string Name(ParcelEnding ending) => ending switch {
            ParcelEnding.TradingPlaces => "Trading Places",
            ParcelEnding.IfItFits => "If It Fits, It Sits",
            ParcelEnding.Folded => "Folded",
            ParcelEnding.PickOfTheLitter => "Pick of the Litter",
            ParcelEnding.LowCeiling => "Low Ceiling",
            ParcelEnding.TightFit => "Tight Fit",
            ParcelEnding.BottomedOut => "Bottomed Out",
            ParcelEnding.Closed => "Closed",
            ParcelEnding.HomeSweetHome => "Home Sweet Home",
            ParcelEnding.Catpuccino => "Catpuccino",
            ParcelEnding.FurReal => "Fur Real",
            _ => "Shipped",
        };

        /// <summary>A line about what went wrong. It hints at the fix without giving it away.</summary>
        public static string Line(ParcelEnding ending) => ending switch {
            ParcelEnding.TradingPlaces => "She wanted in. He wanted out.",
            ParcelEnding.IfItFits => "Cats love an open box. He was still in it.",
            ParcelEnding.Folded => "With a hole in it, it can't hold a cat.",
            ParcelEnding.PickOfTheLitter => "As long as she's out, he goes back in.",
            ParcelEnding.LowCeiling => "It's taped shut, and there's a cat on it.",
            ParcelEnding.TightFit => "He should have skipped lunch.",
            ParcelEnding.BottomedOut => "Out of the box, and into the menu.",
            ParcelEnding.Closed => "That's what an X does.",
            ParcelEnding.HomeSweetHome => "He put up a flag, and now he lives there.",
            ParcelEnding.Catpuccino => "Cats take the shape of their cup.",
            ParcelEnding.FurReal => "There was a whole other cat in there.",
            _ => "Delivered by Tuesday.",
        };
    }
}
