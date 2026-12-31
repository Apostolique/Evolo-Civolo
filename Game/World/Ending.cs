namespace GameProject {
    public enum Ending {
        Civolo, Pompeii, StoneAge, DinoWorld, Apes, Grounded, SmallTown, Fossils,
        Pressure, Bullseye, Glass, Snowball, FishBowl, DustBowl, LonelyRock,
    }

    public static class Endings {
        public const int Count = 15;

        /// <param name="world">A planet that made it, that can't anymore, or that ran out of time.</param>
        /// <param name="buried">Whether an eruption ever landed on people.</param>
        public static Ending Of(World world, bool buried) {
            if (world.Won) return Ending.Civolo;
            if (buried && world.Town == Town.None) return Ending.Pompeii;
            if (world.Town == Town.Camp && world.Boulder == Boulder.Henge) return Ending.StoneAge;
            if (world.Town >= Town.City) return Ending.Grounded;
            if (world.Town > Town.None) return Ending.SmallTown;
            if (world.Folk == Folk.Dino) return Ending.DinoWorld;
            if (world.Folk == Folk.Ape) return Ending.Apes;
            if (world.Ice) return Ending.Snowball;
            if (world.Folk == Folk.Bones) return Ending.Fossils;
            if (world.Boulder == Boulder.Cork) return Ending.Pressure;
            if (world.Ground == Ground.Crater) return Ending.Bullseye;
            if (world.Ground == Ground.Obsidian) return Ending.Glass;
            if (world.Life != Life.None) return Ending.FishBowl;
            if (!world.Comet && (world.Ground == Ground.Desert || world.Lake + world.Cloud == 0)) return Ending.DustBowl;
            return Ending.LonelyRock;
        }

        public static string Name(Ending ending) => ending switch {
            Ending.Civolo => "Civolo!",
            Ending.Pompeii => "Pompeii",
            Ending.StoneAge => "Stone Age",
            Ending.DinoWorld => "Dino World",
            Ending.Apes => "Monkey Business",
            Ending.Grounded => "Grounded",
            Ending.SmallTown => "Small Town",
            Ending.Fossils => "Fossils",
            Ending.Pressure => "Under Pressure",
            Ending.Bullseye => "Bullseye",
            Ending.Glass => "Hall of Glass",
            Ending.Snowball => "Snowball",
            Ending.FishBowl => "Fish Bowl",
            Ending.DustBowl => "Dust Bowl",
            _ => "Lonely Rock",
        };

        /// <summary>A line about what went wrong. It hints at the fix without giving it away.</summary>
        public static string Line(Ending ending) => ending switch {
            Ending.Civolo => "They left to go start another one.",
            Ending.Pompeii => "The view was great until it wasn't.",
            Ending.StoneAge => "They had a big rock before they had lunch.",
            Ending.DinoWorld => "All that grass and nothing to climb.",
            Ending.Apes => "Nobody ever showed them fire.",
            Ending.Grounded => "Everything was ready except the launch.",
            Ending.SmallTown => "Nice place. Nothing to build with.",
            Ending.Fossils => "They showed up at the wrong time.",
            Ending.Pressure => "The volcano had something to say.",
            Ending.Bullseye => "Ice makes a bad garden.",
            Ending.Glass => "Rain and lava don't mix.",
            Ending.Snowball => "The comet needed a warmer welcome.",
            Ending.FishBowl => "The fish never got their big wave.",
            Ending.DustBowl => "Every last drop went somewhere else.",
            _ => "Nothing ever moved in.",
        };
    }
}
