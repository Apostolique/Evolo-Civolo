namespace GameProject {
    public enum SnoreEnding {
        Lullaby, FootInMouth, Jukebox, FlyingSolo, TickTock, WakeUpCall,
        HotAir, HowlAlong, BlessYou, PillowFight, BearHug, RiseAndShine,
    }

    public static class SnoreEndings {
        public const int Count = 12;

        public static string Name(SnoreEnding ending) => ending switch {
            SnoreEnding.Lullaby => "Lullaby",
            SnoreEnding.FootInMouth => "Foot in Mouth",
            SnoreEnding.Jukebox => "Jukebox",
            SnoreEnding.FlyingSolo => "Flying Solo",
            SnoreEnding.TickTock => "Tick Tock",
            SnoreEnding.WakeUpCall => "Wake-Up Call",
            SnoreEnding.HotAir => "Hot Air",
            SnoreEnding.HowlAlong => "Howl Along",
            SnoreEnding.BlessYou => "Bless You",
            SnoreEnding.PillowFight => "Pillow Fight",
            SnoreEnding.BearHug => "Bear Hug",
            _ => "Rise and Shine",
        };

        /// <summary>A line about what went wrong. It hints at the fix without giving it away.</summary>
        public static string Line(SnoreEnding ending) => ending switch {
            SnoreEnding.Lullaby => "Still loud, but what a tune.",
            SnoreEnding.FootInMouth => "He was breathing in.",
            SnoreEnding.Jukebox => "A mouth that wide can't play. It swallows.",
            SnoreEnding.FlyingSolo => "A mouth that wide can't hold a note.",
            SnoreEnding.TickTock => "Now he snores on time.",
            SnoreEnding.WakeUpCall => "He wants to know if he was snoring.",
            SnoreEnding.HotAir => "The air has to come out of something.",
            SnoreEnding.HowlAlong => "The neighbors can hear you.",
            SnoreEnding.BlessYou => "Feathers are for sleeping on.",
            SnoreEnding.PillowFight => "You started it.",
            SnoreEnding.BearHug => "He sleeps even better now.",
            _ => "He slept like a baby. You didn't.",
        };
    }
}
