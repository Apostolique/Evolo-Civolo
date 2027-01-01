namespace GameProject {
    public enum JamEnding {
        LowRider, OpenTop, Butterfingers, RaisingTheRoof, Blowout, FoodComa, FlightRisk, Accordion, JackedUp, RearEnded, ParkingSpot,
    }

    public static class JamEndings {
        public const int Count = 11;

        public static string Name(JamEnding ending) => ending switch {
            JamEnding.LowRider => "Low Rider",
            JamEnding.OpenTop => "Open Top",
            JamEnding.Butterfingers => "Butterfingers",
            JamEnding.RaisingTheRoof => "Raising the Roof",
            JamEnding.Blowout => "Blowout",
            JamEnding.FoodComa => "Food Coma",
            JamEnding.FlightRisk => "Flight Risk",
            JamEnding.Accordion => "Accordion",
            JamEnding.JackedUp => "Jacked Up",
            JamEnding.RearEnded => "Rear-Ended",
            _ => "Parking Spot",
        };

        /// <summary>A line about what went wrong. It hints at the fix without giving it away.</summary>
        public static string Line(JamEnding ending) => ending switch {
            JamEnding.LowRider => "It only had to be heavier.",
            JamEnding.OpenTop => "The roof stayed where it was.",
            JamEnding.Butterfingers => "Slippery, and still too tall.",
            JamEnding.RaisingTheRoof => "So close. It was still a bit too tall.",
            JamEnding.Blowout => "Too much elephant for a soft tire.",
            JamEnding.FoodComa => "Nobody moves it now.",
            JamEnding.FlightRisk => "Those were strong balloons.",
            JamEnding.Accordion => "It's shorter, the wrong way.",
            JamEnding.JackedUp => "Up was the wrong way.",
            JamEnding.RearEnded => "There was an elephant behind them.",
            _ => "It took all day to find one.",
        };
    }
}
