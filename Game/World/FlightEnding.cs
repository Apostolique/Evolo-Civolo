namespace GameProject {
    public enum FlightEnding {
        SmoothLanding, FreshAir, FreeFall, NoRefills, DoubleEspresso, UnaccompaniedMinor, SpaDay,
        FoodFight, FrequentFlyers, Convertible, AirSick, Submarine, SeventhHeaven, RoundTrip,
    }

    public static class FlightEndings {
        public const int Count = 14;

        public static string Name(FlightEnding ending) => ending switch {
            FlightEnding.SmoothLanding => "Smooth Landing",
            FlightEnding.FreshAir => "Fresh Air",
            FlightEnding.FreeFall => "Free Fall",
            FlightEnding.NoRefills => "No Refills",
            FlightEnding.DoubleEspresso => "Double Espresso",
            FlightEnding.UnaccompaniedMinor => "Unaccompanied Minor",
            FlightEnding.SpaDay => "Spa Day",
            FlightEnding.FoodFight => "Food Fight",
            FlightEnding.FrequentFlyers => "Frequent Flyers",
            FlightEnding.Convertible => "Convertible",
            FlightEnding.AirSick => "Air Sick",
            FlightEnding.Submarine => "Submarine",
            FlightEnding.SeventhHeaven => "Seventh Heaven",
            _ => "Round Trip",
        };

        /// <summary>A line about what went wrong. It hints at the fix without giving it away.</summary>
        public static string Line(FlightEnding ending) => ending switch {
            FlightEnding.SmoothLanding => "The giraffe clapped first.",
            FlightEnding.FreshAir => "Whoever's in the aisle gets the best view.",
            FlightEnding.FreeFall => "That door takes everyone who's loose.",
            FlightEnding.NoRefills => "Someone still needed that coffee.",
            FlightEnding.DoubleEspresso => "Nobody was watching the coffee.",
            FlightEnding.UnaccompaniedMinor => "Some people should stay in their seat.",
            FlightEnding.SpaDay => "The captain needed the opposite.",
            FlightEnding.FoodFight => "It's a vegetable. What did you expect?",
            FlightEnding.FrequentFlyers => "They go south every year. So do you now.",
            FlightEnding.Convertible => "Its head was already up.",
            FlightEnding.AirSick => "Let it digest. It has a long way to go.",
            FlightEnding.Submarine => "What goes up should do it more often.",
            FlightEnding.SeventhHeaven => "What goes up should also come down.",
            _ => "That was the airport. Nobody stopped.",
        };
    }
}
