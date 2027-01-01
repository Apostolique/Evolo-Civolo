namespace GameProject {
    public enum ShadowEnding {
        BigCheese, ToyBreed, SomeBunny, WakeUpCall, PussInBoot, TurkeyDinner, BirdWatching, PeaCocky, Limelight, LargerThanLife, FastFood, LightSleeper, BlessYou, CatCameBack,
    }

    public static class ShadowEndings {
        public const int Count = 14;

        public static string Name(ShadowEnding ending) => ending switch {
            ShadowEnding.BigCheese => "The Big Cheese",
            ShadowEnding.ToyBreed => "Toy Breed",
            ShadowEnding.SomeBunny => "Some Bunny",
            ShadowEnding.WakeUpCall => "Wake-Up Call",
            ShadowEnding.PussInBoot => "Puss in Boot",
            ShadowEnding.TurkeyDinner => "Turkey Dinner",
            ShadowEnding.BirdWatching => "Bird Watching",
            ShadowEnding.PeaCocky => "Peacocky",
            ShadowEnding.Limelight => "Limelight",
            ShadowEnding.LargerThanLife => "Larger Than Life",
            ShadowEnding.FastFood => "Fast Food",
            ShadowEnding.LightSleeper => "Light Sleeper",
            ShadowEnding.BlessYou => "Bless You",
            _ => "The Cat Came Back",
        };

        /// <summary>A line about what went wrong. It hints at the fix without giving it away.</summary>
        public static string Line(ShadowEnding ending) => ending switch {
            ShadowEnding.BigCheese => "All bark, no dog.",
            ShadowEnding.ToyBreed => "Right dog, wrong size.",
            ShadowEnding.SomeBunny => "She's in love. It has no tail.",
            ShadowEnding.WakeUpCall => "A rooster. Now everyone's up.",
            ShadowEnding.PussInBoot => "She thinks someone's home with dinner.",
            ShadowEnding.TurkeyDinner => "That only made her hungry.",
            ShadowEnding.BirdWatching => "Cats like birds. Not in a nice way.",
            ShadowEnding.PeaCocky => "She clapped. Then she looked down.",
            ShadowEnding.Limelight => "A stool isn't scary.",
            ShadowEnding.LargerThanLife => "She always wanted a bigger mouse.",
            ShadowEnding.FastFood => "The floor creaks.",
            ShadowEnding.LightSleeper => "Two noises in a row were too many.",
            ShadowEnding.BlessYou => "Feathers go up the nose.",
            _ => "The mouse has a shadow too.",
        };
    }
}
