namespace GameProject {
    public enum PickleEnding {
        GreenLight, TossedSalad, SoupOfTheDay, NightLight, BrightSpark, HairRaiser, FishFry,
        MidnightSnack, SourPuss, Takeaway, SeaCucumber, TallOrder, OnTheRocks,
    }

    public static class PickleEndings {
        public const int Count = 13;

        public static string Name(PickleEnding ending) => ending switch {
            PickleEnding.GreenLight => "Green Light",
            PickleEnding.TossedSalad => "Tossed Salad",
            PickleEnding.SoupOfTheDay => "Soup of the Day",
            PickleEnding.NightLight => "Night Light",
            PickleEnding.BrightSpark => "Bright Spark",
            PickleEnding.HairRaiser => "Hair Raiser",
            PickleEnding.FishFry => "Fish Fry",
            PickleEnding.MidnightSnack => "Midnight Snack",
            PickleEnding.SourPuss => "Sourpuss",
            PickleEnding.Takeaway => "Takeaway",
            PickleEnding.SeaCucumber => "Sea Cucumber",
            PickleEnding.TallOrder => "Tall Order",
            _ => "On the Rocks",
        };

        /// <summary>A line about what went wrong. It hints at the fix without giving it away.</summary>
        public static string Line(PickleEnding ending) => ending switch {
            PickleEnding.GreenLight => "Nobody has to know it's a pickle.",
            PickleEnding.TossedSalad => "It wasn't salty enough yet.",
            PickleEnding.SoupOfTheDay => "There's no salt in rain.",
            PickleEnding.NightLight => "So cute. The ship never saw it.",
            PickleEnding.BrightSpark => "That bulb was already dead.",
            PickleEnding.HairRaiser => "It had to go somewhere.",
            PickleEnding.FishFry => "Dinner's ready. The light isn't.",
            PickleEnding.MidnightSnack => "Keepers get hungry too.",
            PickleEnding.SourPuss => "It was supposed to glow, not him.",
            PickleEnding.Takeaway => "Someone was watching that jar.",
            PickleEnding.SeaCucumber => "It's happier there.",
            PickleEnding.TallOrder => "It had too much to drink.",
            _ => "The ship found the rocks by itself.",
        };
    }
}
