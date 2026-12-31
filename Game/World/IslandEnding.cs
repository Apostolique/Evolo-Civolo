namespace GameProject {
    public enum IslandEnding {
        BonVoyage, Siesta, PenPal, Barbecue, SpeedBump, LooseEnds, ToughNut, NewFriend, NiceShorts, JustADoor, FastFood, Atlantis,
    }

    public static class IslandEndings {
        public const int Count = 12;

        public static string Name(IslandEnding ending) => ending switch {
            IslandEnding.BonVoyage => "Bon Voyage",
            IslandEnding.Siesta => "Siesta",
            IslandEnding.PenPal => "Pen Pal",
            IslandEnding.Barbecue => "Barbecue",
            IslandEnding.SpeedBump => "Speed Bump",
            IslandEnding.LooseEnds => "Loose Ends",
            IslandEnding.ToughNut => "Tough Nut",
            IslandEnding.NewFriend => "New Friend",
            IslandEnding.NiceShorts => "Nice Shorts",
            IslandEnding.JustADoor => "Just a Door",
            IslandEnding.FastFood => "Fast Food",
            _ => "Atlantis",
        };

        /// <summary>A line about what went wrong. It hints at the fix without giving it away.</summary>
        public static string Line(IslandEnding ending) => ending switch {
            IslandEnding.BonVoyage => "Off to find a bigger island.",
            IslandEnding.Siesta => "Too full to go anywhere.",
            IslandEnding.PenPal => "Whoever wrote back is stuck on an island too.",
            IslandEnding.Barbecue => "A ship saw the smoke. Everyone waved.",
            IslandEnding.SpeedBump => "Someone was sleeping there.",
            IslandEnding.LooseEnds => "That crab needs something better to do.",
            IslandEnding.ToughNut => "The crab is the one who opens those.",
            IslandEnding.NewFriend => "Never leave a coconut lying around.",
            IslandEnding.NiceShorts => "They would've looked better on the raft.",
            IslandEnding.JustADoor => "It takes more than that to float.",
            IslandEnding.FastFood => "The shark hadn't eaten all day.",
            _ => "It was a nice island.",
        };
    }
}
