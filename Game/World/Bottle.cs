using System;

namespace GameProject {
    /// <summary>One thing the player did. The tablet can go to three different places.</summary>
    public enum Fiddle { Twist, TipLeft, TipRight, Shake, DropIn, FeedSnail, FeedFlower }

    /// <summary>
    /// A water bottle on a table, between a dry flower and a cat. Open, it pours when it tips. Closed, it turns over. The
    /// snail never stops climbing, so where it is depends on when things happen.
    /// </summary>
    public readonly record struct Bottle : IPuzzle<Bottle, Fiddle> {
        /// <summary>When the moon goes down. The good ending takes 8 moves.</summary>
        public const int Length = 12;
        public const int Full = 4;
        /// <summary>How tall the flower gets. It can't hold anything before that.</summary>
        public const int Grown = 2;
        /// <summary>The highest the snail can go. Upright, that's the cap.</summary>
        public const int Top = 4;
        /// <summary>It takes this much to get to the moon, and the bottle doesn't survive <see cref="Burst"/>.</summary>
        public const int Enough = 3, Burst = 6;

        public int Time { get; init; }
        public int Water { get; init; }
        public int Flower { get; init; }
        public bool IsOpen { get; init; }
        /// <summary>Upside down in the arms of the flower.</summary>
        public bool IsHeld { get; init; }
        public bool Tablet { get; init; }
        public bool Fizzes { get; init; }
        /// <summary>It builds up while the bottle is closed.</summary>
        public int Pressure { get; init; }
        /// <summary>How far up the snail is. It's on the table at 0 and below.</summary>
        public int Snail { get; init; }
        /// <summary>Set as soon as something happened that there's no way back from.</summary>
        public BottleEnding? End { get; init; }

        public static Bottle New => new() { Water = Full, Tablet = true, Snail = -2 };
        public static Fiddle[] Moves { get; } = Enum.GetValues<Fiddle>();

        public bool Won => End == BottleEnding.OneSmallSlime;

        public bool TryDo(Fiddle move, out Bottle next) => TryDo(move, out _, out next);

        /// <summary>Does the move. Also gives the bottle right after it, before the snail goes on.</summary>
        public bool TryDo(Fiddle move, out Bottle hit, out Bottle next) {
            hit = this;
            next = this;
            if (End != null || !CanUse(move)) return false;

            hit = Apply(move);
            next = hit.Wait(Fizzes && IsOpen);
            return true;
        }

        public bool CanUse(Fiddle move) => move switch {
            Fiddle.TipLeft => !IsHeld && (!IsOpen || Water > 0),
            Fiddle.TipRight => IsHeld || !IsOpen || Water > 0,
            Fiddle.DropIn => Tablet && IsOpen && !IsHeld && Water > 0,
            Fiddle.FeedSnail or Fiddle.FeedFlower => Tablet,
            _ => true,
        };

        public ulong Key() {
            ulong k = 0;
            void Add(int value, int size) => k = k * (ulong)size + (ulong)value;
            Add(Time, Length + 1); Add(Water, Full + 1); Add(Flower, Grown + 1); Add(Pressure, Burst + 2); Add(Snail + 2, Top + 3); Add(End is BottleEnding e ? (int)e + 1 : 0, BottleEndings.Count + 1);
            Add(IsOpen ? 1 : 0, 2); Add(IsHeld ? 1 : 0, 2); Add(Tablet ? 1 : 0, 2); Add(Fizzes ? 1 : 0, 2);
            return k;
        }

        private Bottle Apply(Fiddle move) => move switch {
            Fiddle.Twist => IsOpen ? this with { IsOpen = false } : Open(),
            Fiddle.TipLeft => IsOpen ? this with { Water = Water - 1, Flower = Math.Min(Grown, Flower + 1) }
                : Flower == Grown ? TurnOver()
                : this with { End = BottleEnding.Butterfingers },
            Fiddle.TipRight => IsHeld ? TurnOver()
                : this with { End = IsOpen ? BottleEnding.CatPerson : BottleEnding.FindersKeepers },
            // An open bottle goes everywhere, and the cat is part of everywhere.
            Fiddle.Shake => IsOpen && Water > 0 ? this with { End = BottleEnding.CatPerson }
                : this with { Snail = Math.Min(Snail, 0), Pressure = Fizzes ? Pressure + 1 : 0 },
            Fiddle.DropIn => this with { Tablet = false, Fizzes = true },
            Fiddle.FeedSnail => this with { Tablet = false, End = BottleEnding.SelfPropelled },
            _ => this with { Tablet = false, End = BottleEnding.Heartburn },
        };

        private Bottle Open() {
            Bottle next = this with { IsOpen = true };
            if (!IsHeld) {
                if (Fizzes) return next with { End = BottleEnding.PartyPopper };
                // The cap isn't a good place to sit.
                return Snail == Top ? next with { Snail = 0 } : next;
            }
            if (!Fizzes) return Water > 0 ? next with { Water = 0, End = BottleEnding.Beanstalk } : next;
            if (Snail < 3) return next with { End = BottleEnding.JetWash };
            return next with { End = Pressure < Enough || Water < 2 ? BottleEnding.ShortTrip : BottleEnding.OneSmallSlime };
        }
        /// <summary>The snail holds on, so whoever was at the bottom is now at the top.</summary>
        private Bottle TurnOver() => this with { IsHeld = !IsHeld, Snail = Snail > 0 ? Top + 1 - Snail : Snail };

        private Bottle Wait(bool foams) {
            if (End != null) return this;
            if (foams && IsOpen) return this with { End = BottleEnding.BubbleBath };

            Bottle next = this with { Time = Time + 1, Snail = Math.Min(Top, Snail + 1), Pressure = Fizzes && !IsOpen ? Pressure + 1 : Pressure };
            if (next.Pressure >= Burst) return next with { End = BottleEnding.Pop };
            if (next.Snail == Top && IsOpen && !IsHeld) return next with { End = BottleEnding.SkinnyDip };
            return next.Time == Length ? next with { End = BottleEnding.GoodMorning } : next;
        }
    }
}
