using System;
using System.Collections.Generic;
using System.Linq;
using GameProject;
using Xunit;
using static GameProject.Fiddle;

namespace Tests {
    public class BottleTests {
        // A third of the water is enough, and by then the flower is strong.
        private static readonly Fiddle[] Poured = [Twist, TipLeft, TipLeft];
        private static readonly Fiddle[] Fizzy = [.. Poured, DropIn, Twist];
        private static readonly Fiddle[] Good = [.. Fizzy, Shake, TipLeft, Twist];

        // The last move of each one is the one that ends it.
        private static readonly Dictionary<BottleEnding, Fiddle[]> Runs = new() {
            [BottleEnding.OneSmallSlime] = Good,
            [BottleEnding.Butterfingers] = [TipLeft],
            [BottleEnding.FindersKeepers] = [TipRight],
            [BottleEnding.CatPerson] = [Twist, TipRight],
            [BottleEnding.SkinnyDip] = [Shake, Twist, TipLeft, TipLeft, TipLeft, TipLeft],
            [BottleEnding.BubbleBath] = [Twist, DropIn, TipLeft],
            [BottleEnding.PartyPopper] = [Twist, DropIn, Twist, Twist],
            [BottleEnding.Pop] = [Twist, DropIn, Twist, Shake, Shake, Shake],
            [BottleEnding.Beanstalk] = [.. Poured, Twist, TipLeft, Twist],
            [BottleEnding.JetWash] = [.. Fizzy, TipLeft, Shake, Twist],
            [BottleEnding.ShortTrip] = [.. Fizzy, TipLeft, Twist],
            [BottleEnding.SelfPropelled] = [FeedSnail],
            [BottleEnding.Heartburn] = [FeedFlower],
            [BottleEnding.GoodMorning] = [.. Enumerable.Repeat(Shake, Bottle.Length)],
        };

        public static TheoryData<BottleEnding> AllEndings => [.. Enum.GetValues<BottleEnding>()];

        private static Countdown Play(params Fiddle[] moves) {
            var run = new Countdown(new Solver<Bottle, Fiddle>());
            foreach (Fiddle move in moves) Assert.True(run.TryDo(move, out _), $"{move} did nothing");
            return run;
        }

        [Fact]
        public void TheGoodEndingWorks() {
            Countdown run = Play(Good);
            Assert.True(run.Bottle.Won);
            Assert.Equal(-1, run.Fatal);
        }

        [Fact]
        public void ThereIsOnlyOneShortestWay() {
            var solver = new Solver<Bottle, Fiddle>();
            var found = new List<Fiddle[]>();
            void Walk(Bottle bottle, Fiddle[] done) {
                if (bottle.Won) found.Add(done);
                foreach (Fiddle move in Bottle.Moves) {
                    if (bottle.TryDo(move, out Bottle next) && solver.CanWin(next, Good.Length - done.Length - 1)) Walk(next, [.. done, move]);
                }
            }
            Walk(Bottle.New, []);
            Assert.Equal(Good.Length, solver.Distance(Bottle.New));
            Assert.Equal(Good, Assert.Single(found));
        }

        [Fact]
        public void RandomMovesAlmostNeverMakeIt() {
            var solver = new Solver<Bottle, Fiddle>();
            var random = new Random(1);
            int won = 0;
            for (int i = 0; i < 20000; i++) {
                var run = new Countdown(solver);
                while (run.Ending == null) run.TryDo(Bottle.Moves[random.Next(Bottle.Moves.Length)], out _);
                if (run.Bottle.Won) won++;
            }
            Assert.InRange(won, 0, 5);
        }

        [Fact]
        public void EveryBottleIsSound() {
            var keys = new HashSet<ulong>();
            foreach (Bottle b in Reachable()) {
                Assert.True(keys.Add(b.Key()), "Two bottles share a key");
                Assert.InRange(b.Time, 0, Bottle.Length);
                Assert.InRange(b.Water, 0, Bottle.Full);
                Assert.InRange(b.Snail, -2, Bottle.Top);
                Assert.InRange(b.Pressure, 0, Bottle.Burst + 1);
                Assert.False(b.Tablet && b.Fizzes, "There's only one tablet");
                Assert.Equal(b.End == null, Bottle.Moves.Any(m => b.TryDo(m, out _)));
            }
        }

        [Fact]
        public void EveryEndingCanBeFound() {
            BottleEnding[] found = [.. Reachable().Where(b => b.End != null).Select(b => b.End.Value).Distinct().Order()];
            Assert.Equal(BottleEndings.Count, Enum.GetValues<BottleEnding>().Length);
            Assert.Equal(Enum.GetValues<BottleEnding>(), found);
        }

        [Theory]
        [MemberData(nameof(AllEndings))]
        public void EachEndingHasARun(BottleEnding ending) {
            Countdown run = Play(Runs[ending]);
            Assert.Equal(ending, run.Ending);
            Assert.Equal(ending == BottleEnding.OneSmallSlime, run.Fatal < 0);
            Assert.False(run.TryDo(Shake, out _));
        }

        [Fact]
        public void EveryEndingHasItsOwnText() {
            BottleEnding[] endings = Enum.GetValues<BottleEnding>();
            Assert.Distinct(endings.Select(BottleEndings.Name));
            Assert.Distinct(endings.Select(BottleEndings.Line));
        }

        // Someone who sees it happen once should be able to count on it.
        [Fact]
        public void TheSameThingAlwaysHappens() {
            foreach (Bottle b in Reachable()) {
                if (b.End != null) continue;
                if (b.Fizzes && !b.IsOpen) Assert.True(End(b, Twist) is BottleEnding.PartyPopper or BottleEnding.JetWash or BottleEnding.ShortTrip or BottleEnding.OneSmallSlime);
                if (b.IsOpen && b.Water > 0) Assert.Equal(BottleEnding.CatPerson, End(b, Shake));
                if (!b.IsOpen && !b.IsHeld) Assert.Equal(BottleEnding.FindersKeepers, End(b, TipRight));
                if (!b.IsOpen && b.TryDo(Shake, out Bottle hit, out _)) Assert.InRange(hit.Snail, -2, 0);
            }

            static BottleEnding? End(Bottle b, Fiddle move) => b.TryDo(move, out Bottle next) ? next.End : null;
        }

        [Fact]
        public void TurningItOverPutsTheSnailOnTheOtherEnd() {
            Countdown run = Play([.. Fizzy, Shake]);
            Assert.Equal(1, run.Bottle.Snail);
            run.TryDo(TipLeft, out Bottle hit);
            Assert.Equal(Bottle.Top, hit.Snail);
        }

        private static List<Bottle> Reachable() {
            var seen = new HashSet<Bottle> { Bottle.New };
            var all = new List<Bottle> { Bottle.New };
            for (int i = 0; i < all.Count; i++) {
                foreach (Fiddle move in Bottle.Moves) {
                    if (all[i].TryDo(move, out Bottle next) && seen.Add(next)) all.Add(next);
                }
            }
            return all;
        }
    }
}
