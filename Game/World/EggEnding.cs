using System.Collections.Generic;

namespace GameProject {
    /// <summary>In the order of their steps: warm water zap rock, warm water rock zap, and so on.</summary>
    public enum EggEnding {
        AllAboard, Sauna, Lighthouse, FoamParty, BlurryPhoto, FrontRow,
        RockStar, Charge, DoNotShake, SmallHop, WarmUp, HighScore,
        Barista, LaundryDay, ModernArt, CaptainRust, FireTruck, GreenThumb,
        Thunderbird, SuperChicken, Lifeguard, GoodHairDay, DryCleanOnly, PartlyCloudy,
    }

    public static class EggEndings {
        public const int Count = 24;

        /// <summary>The one those steps lead to. There's only one step left after three, so that's enough to know.</summary>
        public static EggEnding After(IReadOnlyList<Care> steps) {
            int first = (int)steps[0], second = (int)steps[1], third = (int)steps[2];
            int row = second - (second > first ? 1 : 0);
            int column = third - (third > first ? 1 : 0) - (third > second ? 1 : 0);
            return (EggEnding)(first * 6 + row * 2 + column);
        }
        public static Care[] Steps(EggEnding ending) {
            var left = new List<Care> { Care.Warm, Care.Water, Care.Zap, Care.Rock };
            int i = (int)ending;
            return [Take(i / 6), Take(i / 2 % 3), Take(i % 2), Take(0)];

            Care Take(int at) {
                Care care = left[at];
                left.RemoveAt(at);
                return care;
            }
        }

        public static string Name(EggEnding ending) => ending switch {
            EggEnding.AllAboard => "All Aboard",
            EggEnding.Sauna => "Sauna",
            EggEnding.Lighthouse => "Lighthouse",
            EggEnding.FoamParty => "Foam Party",
            EggEnding.BlurryPhoto => "Blurry Photo",
            EggEnding.FrontRow => "Front Row",
            EggEnding.RockStar => "Rock Star",
            EggEnding.Charge => "Charge!",
            EggEnding.DoNotShake => "Do Not Shake",
            EggEnding.SmallHop => "One Small Hop",
            EggEnding.WarmUp => "Warm-Up",
            EggEnding.HighScore => "High Score",
            EggEnding.Barista => "Barista",
            EggEnding.LaundryDay => "Laundry Day",
            EggEnding.ModernArt => "Modern Art",
            EggEnding.CaptainRust => "Captain Rust",
            EggEnding.FireTruck => "Fire Truck",
            EggEnding.GreenThumb => "Green Thumb",
            EggEnding.Thunderbird => "Thunderbird",
            EggEnding.SuperChicken => "Super Chicken",
            EggEnding.Lifeguard => "Lifeguard",
            EggEnding.GoodHairDay => "Good Hair Day",
            EggEnding.DryCleanOnly => "Dry Clean Only",
            _ => "Partly Cloudy",
        };

        public static string Line(EggEnding ending) => ending switch {
            EggEnding.AllAboard => "It runs on steam and it's never on time.",
            EggEnding.Sauna => "Bring your own towel.",
            EggEnding.Lighthouse => "No boat has hit it yet.",
            EggEnding.FoamParty => "Someone put soap in the sprinklers.",
            EggEnding.BlurryPhoto => "Nobody believes it either way.",
            EggEnding.FrontRow => "Keep your wings inside the ride.",
            EggEnding.RockStar => "It was a prince before the band.",
            EggEnding.Charge => "The horse takes two batteries.",
            EggEnding.DoNotShake => "It was written right on the bottle.",
            EggEnding.SmallHop => "There are no flies on the moon.",
            EggEnding.WarmUp => "Nobody skips leg day here.",
            EggEnding.HighScore => "It got to the other side 9999 times.",
            EggEnding.Barista => "It spelled your name with a Q.",
            EggEnding.LaundryDay => "One sock didn't make it.",
            EggEnding.ModernArt => "It's worth more now that it's crooked.",
            EggEnding.CaptainRust => "The ship is in better shape.",
            EggEnding.FireTruck => "It puts out what it starts.",
            EggEnding.GreenThumb => "The rest of it is still metal.",
            EggEnding.Thunderbird => "It brings its own weather.",
            EggEnding.SuperChicken => "Rain is its only weakness.",
            EggEnding.Lifeguard => "Everyone out of the water!",
            EggEnding.GoodHairDay => "It takes two hours every morning.",
            EggEnding.DryCleanOnly => "The label was under the other wing.",
            _ => "With a small chance of eggs.",
        };

        /// <summary>For the ones that weren't found yet. It's about what the steps do, so it can be worked out.</summary>
        public static string Clue(EggEnding ending) => ending switch {
            EggEnding.AllAboard => "Steam needs some power before it gets moving.",
            EggEnding.Sauna => "Steam, warm stones, and a sign that lights up.",
            EggEnding.Lighthouse => "It glows, and the sea is getting rough.",
            EggEnding.FoamParty => "It glows, it dances, and then it gets wet.",
            EggEnding.BlurryPhoto => "Something dizzy in the lake. Use the flash.",
            EggEnding.FrontRow => "Loops, electricity, and a splash at the end.",
            EggEnding.RockStar => "Royalty plugs in, then rocks.",
            EggEnding.Charge => "Royalty rides something that needs a charge.",
            EggEnding.DoNotShake => "A genius heats something up. Then it gets shaken.",
            EggEnding.SmallHop => "A genius wants to go far. Light the fuse.",
            EggEnding.WarmUp => "It's bouncy and it's warm. Turn the music on.",
            EggEnding.HighScore => "It's bouncy, it's plugged in, and it's on fire.",
            EggEnding.Barista => "Hot metal, water, and a good shake.",
            EggEnding.LaundryDay => "Hot metal that tumbles. Just add water.",
            EggEnding.ModernArt => "Rust under a warm light, and a bit crooked.",
            EggEnding.CaptainRust => "Rust on the waves. Light the cannon.",
            EggEnding.FireTruck => "Loose parts, welded, with a hose.",
            EggEnding.GreenThumb => "Loose parts, watered, and some sun.",
            EggEnding.Thunderbird => "A bird on fire, then rain, then thunder.",
            EggEnding.SuperChicken => "A bird on fire gets powers. Then it rains.",
            EggEnding.Lifeguard => "It can swim, the sun is out, and there's thunder.",
            EggEnding.GoodHairDay => "Wash, plug it in, then blow-dry.",
            EggEnding.DryCleanOnly => "Something fluffy and warm goes in the wash.",
            _ => "Something fluffy soaks up water. Then the sun is out.",
        };
    }
}
