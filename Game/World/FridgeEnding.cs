namespace GameProject {
    public enum FridgeEnding {
        SpecialDelivery, DropOff, TooFresh, MidnightSnack, IceCreamTruck, HotStuff,
        Meltdown, LightsOut, BreadSled, ScienceProject, FoodComa, PastItsDate,
    }

    public static class FridgeEndings {
        public const int Count = 12;

        public static string Name(FridgeEnding ending) => ending switch {
            FridgeEnding.SpecialDelivery => "Special Delivery",
            FridgeEnding.DropOff => "Drop-Off",
            FridgeEnding.TooFresh => "Too Fresh",
            FridgeEnding.MidnightSnack => "Midnight Snack",
            FridgeEnding.IceCreamTruck => "Ice Cream Truck",
            FridgeEnding.HotStuff => "Hot Stuff",
            FridgeEnding.Meltdown => "Meltdown",
            FridgeEnding.LightsOut => "Lights Out",
            FridgeEnding.BreadSled => "Bread Sled",
            FridgeEnding.ScienceProject => "Science Project",
            FridgeEnding.FoodComa => "Food Coma",
            _ => "Past Its Date",
        };

        /// <summary>A line about what went wrong. It hints at the fix without giving it away.</summary>
        public static string Line(FridgeEnding ending) => ending switch {
            FridgeEnding.SpecialDelivery => "Nobody will ever believe you.",
            FridgeEnding.DropOff => "That's a long way down without a road.",
            FridgeEnding.TooFresh => "Bread this soft can't hold a truck.",
            FridgeEnding.MidnightSnack => "Someone down there is always hungry.",
            FridgeEnding.IceCreamTruck => "One warm night was enough.",
            FridgeEnding.HotStuff => "Mice don't run on hot sauce.",
            FridgeEnding.Meltdown => "Penguins don't run on hot sauce.",
            FridgeEnding.LightsOut => "They only move in the dark.",
            FridgeEnding.BreadSled => "The freezer is taken.",
            FridgeEnding.ScienceProject => "Bread keeps better in the cold.",
            FridgeEnding.FoodComa => "Don't eat and drive.",
            _ => "Milk only waits for so long.",
        };
    }
}
