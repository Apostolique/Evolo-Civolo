namespace GameProject {
    public enum BottleEnding {
        OneSmallSlime, Butterfingers, FindersKeepers, CatPerson, SkinnyDip, BubbleBath, PartyPopper,
        Pop, Beanstalk, JetWash, ShortTrip, SelfPropelled, Heartburn, GoodMorning,
    }

    public static class BottleEndings {
        public const int Count = 14;

        public static string Name(BottleEnding ending) => ending switch {
            BottleEnding.OneSmallSlime => "One Small Slime",
            BottleEnding.Butterfingers => "Butterfingers",
            BottleEnding.FindersKeepers => "Finders Keepers",
            BottleEnding.CatPerson => "Not a Cat Person",
            BottleEnding.SkinnyDip => "Skinny Dip",
            BottleEnding.BubbleBath => "Bubble Bath",
            BottleEnding.PartyPopper => "Party Popper",
            BottleEnding.Pop => "Pop",
            BottleEnding.Beanstalk => "Beanstalk",
            BottleEnding.JetWash => "Jet Wash",
            BottleEnding.ShortTrip => "Short Trip",
            BottleEnding.SelfPropelled => "Self-Propelled",
            BottleEnding.Heartburn => "Heartburn",
            _ => "Good Morning",
        };

        /// <summary>A line about what went wrong. It hints at the fix without giving it away.</summary>
        public static string Line(BottleEnding ending) => ending switch {
            BottleEnding.OneSmallSlime => "It left a trail all the way up.",
            BottleEnding.Butterfingers => "Nobody was strong enough to catch it.",
            BottleEnding.FindersKeepers => "Cats don't share.",
            BottleEnding.CatPerson => "Some water has to go, just not there.",
            BottleEnding.SkinnyDip => "The bottle was open for too long.",
            BottleEnding.BubbleBath => "Bubbles don't wait for the cap.",
            BottleEnding.PartyPopper => "So much power, and all of it went up.",
            BottleEnding.Pop => "It was under a bit too much pressure.",
            BottleEnding.Beanstalk => "Someone got there, just not the snail.",
            BottleEnding.JetWash => "The other end has a better view.",
            BottleEnding.ShortTrip => "It was missing some oomph.",
            BottleEnding.SelfPropelled => "Right idea, wrong rocket.",
            BottleEnding.Heartburn => "Flowers just want water.",
            _ => "The moon went home.",
        };
    }
}
