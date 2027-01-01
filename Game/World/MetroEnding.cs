namespace GameProject {
    public enum MetroEnding {
        GreenerPastures, CitySlicker, AllYouCanEat, Mooseum, TeachersPet, EndOfTheLine,
        DressDown, FareDodger, HolyCow, MilkRun, PileUp,
    }

    public static class MetroEndings {
        public const int Count = 11;

        public static string Name(MetroEnding ending) => ending switch {
            MetroEnding.GreenerPastures => "Greener Pastures",
            MetroEnding.CitySlicker => "City Slicker",
            MetroEnding.AllYouCanEat => "All You Can Eat",
            MetroEnding.Mooseum => "The Moo-seum",
            MetroEnding.TeachersPet => "Teacher's Pet",
            MetroEnding.EndOfTheLine => "End of the Line",
            MetroEnding.DressDown => "Dress-Down Day",
            MetroEnding.FareDodger => "Fare Dodger",
            MetroEnding.HolyCow => "Holy Cow",
            MetroEnding.MilkRun => "Milk Run",
            _ => "Pile-Up",
        };

        /// <summary>A line about what went wrong. It hints at the fix without giving it away.</summary>
        public static string Line(MetroEnding ending) => ending switch {
            MetroEnding.GreenerPastures => "Mind the gap. And the cow.",
            MetroEnding.CitySlicker => "She got the job. It wasn't her stop, though.",
            MetroEnding.AllYouCanEat => "Nobody sells flowers here anymore.",
            MetroEnding.Mooseum => "Please don't pet the art.",
            MetroEnding.TeachersPet => "Good grades, wrong stop.",
            MetroEnding.EndOfTheLine => "That was her stop back there.",
            MetroEnding.DressDown => "She eats something on every ride.",
            MetroEnding.FareDodger => "No ticket, no ride.",
            MetroEnding.HolyCow => "The ticket was fine. The passenger wasn't.",
            MetroEnding.MilkRun => "It has to go somewhere.",
            _ => "It said emergencies only.",
        };
    }
}
