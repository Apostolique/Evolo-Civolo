using System;

namespace GameProject {
    public enum HairEnding {
        BestInShow, WetDog, FlatTop, CottonCandy, Beehive, BirdsNest, OrderInCourt, BedHead,
        ShampooAd, SurfsUp, CombOver, HalfPrice, FallingOut, NotReady, WorkInProgress, PunksNotDry,
    }

    public static class HairEndings {
        public const int Count = 16;

        public static HairEnding Of(Shape shape, Texture texture) => (shape, texture) switch {
            (Shape.Poodle, Texture.Curls) => HairEnding.BestInShow,
            (Shape.Poodle, Texture.Waves) => HairEnding.WetDog,
            (Shape.FlatTop, _) => HairEnding.FlatTop,
            (Shape.Round, _) => HairEnding.CottonCandy,
            (Shape.Spiky, _) => HairEnding.PunksNotDry,
            (Shape.Neat, Texture.Tower) => HairEnding.Beehive,
            (Shape.Neat, Texture.Curls) => HairEnding.OrderInCourt,
            (Shape.Neat, Texture.Waves) => HairEnding.ShampooAd,
            (Shape.Neat, _) => HairEnding.NotReady,
            (Shape.Choppy, Texture.Tower) => HairEnding.BirdsNest,
            (Shape.Choppy, Texture.Curls) => HairEnding.BedHead,
            (Shape.Choppy, Texture.Waves) => HairEnding.SurfsUp,
            (Shape.Choppy, _) => HairEnding.WorkInProgress,
            (Shape.Patchy, Texture.Curls) => HairEnding.HalfPrice,
            (Shape.Patchy, Texture.Waves) => HairEnding.CombOver,
            (Shape.Patchy, _) => HairEnding.FallingOut,
            _ => throw new ArgumentOutOfRangeException(nameof(shape)),
        };

        /// <summary>What the three judges think, out of 10.</summary>
        public static (int, int, int) Scores(HairEnding ending) => ending switch {
            HairEnding.BestInShow => (10, 10, 10),
            HairEnding.WetDog => (7, 8, 6),
            HairEnding.FlatTop => (8, 5, 8),
            HairEnding.CottonCandy => (6, 10, 7),
            HairEnding.Beehive => (8, 7, 9),
            HairEnding.BirdsNest => (10, 3, 4),
            HairEnding.OrderInCourt => (9, 8, 8),
            HairEnding.BedHead => (5, 6, 4),
            HairEnding.ShampooAd => (7, 7, 8),
            HairEnding.SurfsUp => (5, 7, 7),
            HairEnding.CombOver => (3, 4, 2),
            HairEnding.HalfPrice => (4, 5, 4),
            HairEnding.FallingOut => (1, 2, 1),
            HairEnding.NotReady => (4, 4, 3),
            HairEnding.WorkInProgress => (2, 3, 2),
            _ => (6, 9, 2),
        };

        public static string Name(HairEnding ending) => ending switch {
            HairEnding.BestInShow => "Best in Show",
            HairEnding.WetDog => "Wet Dog",
            HairEnding.FlatTop => "Flat-Top",
            HairEnding.CottonCandy => "Cotton Candy",
            HairEnding.Beehive => "Beehive",
            HairEnding.BirdsNest => "Bird's Nest",
            HairEnding.OrderInCourt => "Order in the Court",
            HairEnding.BedHead => "Bed Head",
            HairEnding.ShampooAd => "Shampoo Ad",
            HairEnding.SurfsUp => "Surf's Up",
            HairEnding.CombOver => "Comb-Over",
            HairEnding.HalfPrice => "Half Price",
            HairEnding.FallingOut => "Falling Out",
            HairEnding.NotReady => "Not Ready Yet",
            HairEnding.WorkInProgress => "Work in Progress",
            _ => "Punk's Not Dry",
        };

        public static string Line(HairEnding ending) => ending switch {
            HairEnding.BestInShow => "Big curls, clean cut. A perfect 30.",
            HairEnding.WetDog => "So close. Then it rained.",
            HairEnding.FlatTop => "You can land a helicopter on it.",
            HairEnding.CottonCandy => "The guinea pig tried to eat it.",
            HairEnding.Beehive => "Something in there is buzzing.",
            HairEnding.BirdsNest => "The condor is moving in.",
            HairEnding.OrderInCourt => "Guilty of great hair.",
            HairEnding.BedHead => "Someone cut first and thought later.",
            HairEnding.ShampooAd => "Shiny. The judges like it drier, though.",
            HairEnding.SurfsUp => "The closest beach is days away.",
            HairEnding.CombOver => "Nobody is fooled.",
            HairEnding.HalfPrice => "You cut the curlers too.",
            HairEnding.FallingOut => "Scissors and curlers don't mix.",
            HairEnding.NotReady => "The curlers usually come out first.",
            HairEnding.WorkInProgress => "It had potential.",
            _ => "Spikes don't like the rain.",
        };
    }
}
