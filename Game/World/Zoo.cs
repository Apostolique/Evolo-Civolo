using System;

namespace GameProject {
    public enum Head { Keeper, Magpie, Elephant, Sloth, Mouse }
    public enum Thought { Lunch, Shiny, Bath, Nap, Love }
    public enum KeySpot { Belt, Bench, Nest, Trunk }
    /// <summary>Whose thought goes to whom.</summary>
    public enum Notion {
        KeeperMagpie, KeeperElephant, KeeperSloth, KeeperMouse,
        MagpieKeeper, MagpieElephant, MagpieSloth, MagpieMouse,
        ElephantKeeper, ElephantMagpie, ElephantSloth, ElephantMouse,
        SlothKeeper, SlothMagpie, SlothElephant, SlothMouse,
        MouseKeeper, MouseMagpie, MouseElephant, MouseSloth,
    }

    /// <summary>
    /// A zoo where everyone does what they think about. A thought can be copied from one head to another, and it takes the
    /// place of the one that was there.
    /// </summary>
    public readonly record struct Zoo : IPuzzle<Zoo, Notion> {
        /// <summary>How many moves are left before the zoo closes.</summary>
        public const int Length = 9;

        public int Time { get; init; }
        public Thought Keeper { get; init; }
        public Thought Magpie { get; init; }
        public Thought Elephant { get; init; }
        public Thought Sloth { get; init; }
        public Thought Mouse { get; init; }
        public KeySpot Key { get; init; }
        public ZooEnding? End { get; init; }

        public static Zoo New => new() { Keeper = Thought.Lunch, Magpie = Thought.Shiny, Elephant = Thought.Bath, Sloth = Thought.Nap, Mouse = Thought.Love };
        public static Notion[] Moves { get; } = Enum.GetValues<Notion>();

        public bool Won => End == ZooEnding.MakingASplash;
        /// <summary>She has the key, so she let herself out.</summary>
        public bool IsOpen => Key == KeySpot.Trunk;
        public bool IsMouseAtDoor => Mouse is Thought.Love or Thought.Nap or Thought.Shiny;

        public static Head From(Notion move) => (Head)((int)move / 4);
        public static Head To(Notion move) {
            int from = (int)move / 4, to = (int)move % 4;
            return (Head)(to >= from ? to + 1 : to);
        }
        public static Notion Copy(Head from, Head to) => (Notion)((int)from * 4 + (int)to - (to > from ? 1 : 0));

        public Thought In(Head head) => head switch {
            Head.Keeper => Keeper,
            Head.Magpie => Magpie,
            Head.Elephant => Elephant,
            Head.Sloth => Sloth,
            _ => Mouse,
        };
        public Zoo Think(Head head, Thought thought) => head switch {
            Head.Keeper => this with { Keeper = thought },
            Head.Magpie => this with { Magpie = thought },
            Head.Elephant => this with { Elephant = thought },
            Head.Sloth => this with { Sloth = thought },
            _ => this with { Mouse = thought },
        };

        public bool CanUse(Notion move) => In(From(move)) != In(To(move));

        public bool TryDo(Notion move, out Zoo next) {
            next = this;
            if (End != null || !CanUse(move)) return false;

            next = (this with { Time = Time + 1 }).Think(To(move), In(From(move))).React(To(move));
            if (next.End == null && next.Time == Length) next = next.Ends(ZooEnding.ClosingTime);
            return true;
        }

        private Zoo React(Head who) {
            Zoo z = this;
            switch (who) {
                case Head.Keeper when Keeper == Thought.Love:
                    return Ends(ZooEnding.BigCrush);
                case Head.Keeper when Keeper == Thought.Shiny && Key == KeySpot.Nest:
                    return Ends(ZooEnding.OutOnALimb);
                case Head.Keeper when Keeper == Thought.Bath && Key == KeySpot.Belt:
                    z = z with { Key = KeySpot.Bench };
                    break;
                case Head.Keeper when Keeper != Thought.Bath && Key == KeySpot.Bench:
                    z = z with { Key = KeySpot.Belt };
                    break;
                case Head.Magpie when Magpie == Thought.Lunch && Keeper == Thought.Lunch:
                    return Ends(ZooEnding.Takeaway);
                case Head.Elephant when Elephant == Thought.Nap:
                    return Ends(ZooEnding.SleepingGiant);
                case Head.Elephant when Elephant == Thought.Lunch && Key == KeySpot.Nest:
                    return Ends(ZooEnding.KeyIngredient);
            }
            // Whoever wants something shiny takes the key as soon as they can reach it.
            if (z.Key == KeySpot.Bench && z.Magpie == Thought.Shiny) z = z with { Key = KeySpot.Nest };
            if (z.Key == KeySpot.Nest && z.Elephant == Thought.Shiny) z = z with { Key = KeySpot.Trunk };
            if (z.Key == KeySpot.Nest && z.Sloth == Thought.Shiny) return z.Ends(ZooEnding.HangInThere);

            if (z.IsOpen && z.Keeper is (Thought.Lunch or Thought.Shiny)) return z.Ends(ZooEnding.NiceTry);
            if (z.Keeper == z.Magpie && z.Magpie == z.Elephant && z.Elephant == z.Sloth && z.Sloth == z.Mouse) return z.Ends(ZooEnding.GreatMinds);
            if (!z.Remembers(Thought.Bath)) return z.Ends(ZooEnding.ForgetIt);
            if (!z.IsOpen || z.Elephant != Thought.Bath) return z;
            return z.Ends(z.IsMouseAtDoor ? ZooEnding.Eek
                : z.Mouse == Thought.Bath ? ZooEnding.SomethingInTheWater
                : z.Keeper == Thought.Bath ? ZooEnding.Occupied
                : ZooEnding.MakingASplash);
        }
        private bool Remembers(Thought thought) => Keeper == thought || Magpie == thought || Elephant == thought || Sloth == thought || Mouse == thought;
        private Zoo Ends(ZooEnding ending) => this with { End = ending };

        // Not called Key, since that's the one that opens the cage.
        ulong IPuzzle<Zoo, Notion>.Key() {
            ulong k = (ulong)(Time * (ZooEndings.Count + 1) + (End is ZooEnding e ? (int)e + 1 : 0));
            foreach (int part in (ReadOnlySpan<int>)[(int)Keeper, (int)Magpie, (int)Elephant, (int)Sloth, (int)Mouse, (int)Key]) k = k * 5 + (ulong)part;
            return k;
        }
    }
}
