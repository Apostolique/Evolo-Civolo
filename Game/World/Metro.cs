using System;

namespace GameProject {
    public enum Commute { Go, GetOff, Paper, Hat, Ticket, Flowers, Broom, Milk, Brake }

    /// <summary>
    /// A cow on the metro. She eats one thing between every two stops, whatever it is, and it turns into milk. Some of what
    /// she can get is only at one of the stops.
    /// </summary>
    public readonly record struct Metro : IPuzzle<Metro, Commute> {
        /// <summary>Downtown, the flower market, the museum, the school, and the meadow.</summary>
        public const int Stops = 5;
        /// <summary>The inspector gets on here.</summary>
        public const int Museum = 2;
        /// <summary>More than she can hold.</summary>
        public const int Burst = 3;

        public int Stop { get; init; }
        /// <summary>How many meals ago she was milked.</summary>
        public int Milk { get; init; }
        public Item Paper { get; init; }
        public Item Hat { get; init; }
        public Item Ticket { get; init; }
        public Item Flowers { get; init; }
        public Item Broom { get; init; }
        public MetroEnding? End { get; init; }

        public static Metro New => new();
        public static Commute[] Moves { get; } = Enum.GetValues<Commute>();

        public bool Won => End == MetroEnding.GreenerPastures;

        /// <summary>What she eats on the way to the next stop. The tasty things go first.</summary>
        public Commute? Meal =>
            Flowers == Item.Given ? Commute.Flowers :
            Broom == Item.Given ? Commute.Broom :
            Paper == Item.Given ? Commute.Paper :
            Ticket == Item.Given ? Commute.Ticket :
            Hat == Item.Given ? Commute.Hat : null;

        public bool CanUse(Commute move) => move switch {
            Commute.Paper => Paper == Item.There,
            Commute.Hat => Hat == Item.There,
            Commute.Ticket => Ticket == Item.There && Stop == 0,
            Commute.Flowers => Flowers == Item.There && Stop == 1,
            Commute.Broom => Broom == Item.There && Stop == Museum,
            Commute.Milk => Milk > 0,
            _ => true,
        };

        public bool TryDo(Commute move, out Metro next) {
            next = this;
            if (End != null || !CanUse(move)) return false;

            next = move switch {
                Commute.Go => Ride(),
                Commute.GetOff => this with { End = Stop switch { 0 => MetroEnding.CitySlicker, 1 => MetroEnding.AllYouCanEat, Museum => MetroEnding.Mooseum, 3 => MetroEnding.TeachersPet, _ => MetroEnding.GreenerPastures } },
                Commute.Paper => this with { Paper = Item.Given },
                Commute.Hat => this with { Hat = Item.Given },
                Commute.Ticket => this with { Ticket = Item.Given },
                Commute.Flowers => this with { Flowers = Item.Given },
                Commute.Broom => this with { Broom = Item.Given },
                Commute.Milk => this with { Milk = 0 },
                _ => this with { End = MetroEnding.PileUp },
            };
            return true;
        }

        private Metro Ride() {
            if (Stop == Stops - 1) return this with { End = MetroEnding.EndOfTheLine };
            if (Meal == null) return this with { End = MetroEnding.DressDown };

            Metro next = Meal switch {
                Commute.Flowers => this with { Flowers = Item.Gone },
                Commute.Broom => this with { Broom = Item.Gone },
                Commute.Paper => this with { Paper = Item.Gone },
                Commute.Ticket => this with { Ticket = Item.Gone },
                _ => this with { Hat = Item.Gone },
            };
            next = next with { Milk = Milk + 1 };
            if (next.Milk == Burst) return next with { End = MetroEnding.MilkRun };
            if (Stop == Museum && next.Ticket != Item.Given) return next with { End = MetroEnding.FareDodger };
            if (Stop == Museum && next.Hat != Item.Given) return next with { End = MetroEnding.HolyCow };
            return next with { Stop = Stop + 1 };
        }

        public ulong Key() {
            ulong k = (ulong)(Stop * 4 + Milk);
            foreach (Item i in (ReadOnlySpan<Item>)[Paper, Hat, Ticket, Flowers, Broom]) k = k * 3 + (ulong)i;
            return k * (MetroEndings.Count + 1) + (End is MetroEnding e ? (ulong)e + 1 : 0);
        }
    }

    public enum Item { There, Given, Gone }
}
