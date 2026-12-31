namespace GameProject {
    public enum HouseEnding {
        Boo, Friends, NightLight, DeadBolt, FatCat, Snack, PowerCut, Blanket, HeavySleeper, GoodMorning,
    }

    public static class HouseEndings {
        public const int Count = 10;

        /// <param name="house">A house that's empty, that can't be anymore, or where the sun came up.</param>
        public static HouseEnding Of(House house) {
            if (house.Won) return HouseEnding.Boo;
            if (house.Ghost == Ghost.Friend) return HouseEnding.Friends;
            if (house.Ghost == Ghost.Faded) return HouseEnding.NightLight;
            if (house.Cook == Cook.KnockedOut) return HouseEnding.DeadBolt;
            if (house.Cook == Cook.In && house.Mouse == Mouse.Eaten) return HouseEnding.FatCat;
            if (house.Cook == Cook.In && house.Mouse == Mouse.Full) return HouseEnding.Snack;
            if (house.Cook == Cook.In && !house.Lights) return HouseEnding.PowerCut;
            if (house.Kid == Kid.Hiding) return HouseEnding.Blanket;
            if (house.Kid == Kid.Asleep && !house.Lights) return HouseEnding.HeavySleeper;
            if (house.KidIsUp && house.Ghost == Ghost.Awake) return HouseEnding.Friends;
            return HouseEnding.GoodMorning;
        }

        public static string Name(HouseEnding ending) => ending switch {
            HouseEnding.Boo => "Boo!",
            HouseEnding.Friends => "Best Friends",
            HouseEnding.NightLight => "Night Light",
            HouseEnding.DeadBolt => "Dead Bolt",
            HouseEnding.FatCat => "Fat Cat",
            HouseEnding.Snack => "Midnight Snack",
            HouseEnding.PowerCut => "Power Cut",
            HouseEnding.Blanket => "Under the Blanket",
            HouseEnding.HeavySleeper => "Heavy Sleeper",
            _ => "Good Morning",
        };

        /// <summary>A line about what went wrong. It hints at the fix without giving it away.</summary>
        public static string Line(HouseEnding ending) => ending switch {
            HouseEnding.Boo => "Finally, some peace and quiet.",
            HouseEnding.Friends => "The kid went to see what the noise was.",
            HouseEnding.NightLight => "Nobody's scared of a ghost they can't see.",
            HouseEnding.DeadBolt => "Running away works better with the door open.",
            HouseEnding.FatCat => "A mouse was never going to get past that cat.",
            HouseEnding.Snack => "A mouse isn't scary if nobody sees it.",
            HouseEnding.PowerCut => "The cook lit a candle and kept going.",
            HouseEnding.Blanket => "It would take a cat to get that kid out there.",
            HouseEnding.HeavySleeper => "The storm was loud. Not loud enough.",
            _ => "Everybody slept great.",
        };
    }
}
