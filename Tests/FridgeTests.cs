using System;
using System.Collections.Generic;
using System.Linq;
using GameProject;
using Xunit;
using static GameProject.Chore;

namespace Tests {
    public class FridgeTests {
        private static readonly Chore[] Thawed = [Dial, Close];
        private static readonly Chore[] Good = [.. Thawed, SauceToTruck, Dial, BreadToShelf, CheeseToMouse, Close, Drive];

        // The last move of each one is the one that ends it.
        private static readonly Dictionary<FridgeEnding, Chore[]> Runs = new() {
            [FridgeEnding.SpecialDelivery] = Good,
            [FridgeEnding.DropOff] = [.. Thawed, SauceToTruck, Drive],
            [FridgeEnding.TooFresh] = [.. Thawed, SauceToTruck, BreadToShelf, Drive],
            [FridgeEnding.MidnightSnack] = [BreadToShelf, Close],
            [FridgeEnding.IceCreamTruck] = [.. Thawed, Close],
            [FridgeEnding.HotStuff] = [.. Thawed, SauceToMouse],
            [FridgeEnding.Meltdown] = [.. Thawed, SauceToPenguin],
            [FridgeEnding.LightsOut] = [Bulb],
            [FridgeEnding.BreadSled] = [BreadToFreezer],
            [FridgeEnding.ScienceProject] = [BreadToShelf, CheeseToMouse, Dial, Close],
            [FridgeEnding.FoodComa] = [.. Thawed, CheeseToDriver],
            [FridgeEnding.PastItsDate] = [Close, Close, Close, Close],
        };

        public static TheoryData<FridgeEnding> AllEndings => [.. Enum.GetValues<FridgeEnding>()];

        private static Attempt<Fridge, Chore> Play(params Chore[] moves) {
            var run = new Attempt<Fridge, Chore>(new Solver<Fridge, Chore>(), Fridge.New);
            foreach (Chore move in moves) Assert.True(run.TryDo(move), $"{move} did nothing");
            return run;
        }

        [Fact]
        public void TheGoodEndingWorks() {
            Attempt<Fridge, Chore> run = Play(Good);
            Assert.True(run.State.Won);
            Assert.Equal(-1, run.Fatal);
        }

        // What happens before the door closes can be done in any order.
        [Fact]
        public void EveryShortestWayUsesTheSameMoves() {
            var solver = new Solver<Fridge, Chore>();
            var found = new List<Chore[]>();
            void Walk(Fridge fridge, Chore[] done) {
                if (fridge.Won) found.Add(done);
                foreach (Chore move in Fridge.Moves) {
                    if (fridge.TryDo(move, out Fridge next) && solver.CanWin(next, Good.Length - done.Length - 1)) Walk(next, [.. done, move]);
                }
            }
            Walk(Fridge.New, []);
            Assert.Equal(Good.Length, solver.Distance(Fridge.New));
            Assert.NotEmpty(found);
            Assert.All(found, way => Assert.Equal(Good.Order(), way.Order()));
            Assert.All(found, way => Assert.Equal(Drive, way[^1]));
        }

        [Fact]
        public void RandomMovesAlmostNeverMakeIt() {
            var solver = new Solver<Fridge, Chore>();
            var random = new Random(1);
            int won = 0;
            for (int i = 0; i < 20000; i++) {
                var run = new Attempt<Fridge, Chore>(solver, Fridge.New);
                while (run.State.End == null) run.TryDo(Fridge.Moves[random.Next(Fridge.Moves.Length)]);
                if (run.State.Won) won++;
            }
            Assert.InRange(won, 0, 20);
        }

        [Fact]
        public void EveryFridgeIsSound() {
            var keys = new HashSet<ulong>();
            foreach (Fridge f in Reachable()) {
                Assert.True(keys.Add(f.Key()), "Two fridges share a key");
                Assert.InRange(f.Nights, 0, Fridge.Length);
                Assert.False(f.IsSpicy && (f.TruckIsFrozen || f.HasSauce), "The sauce keeps the truck warm");
                Assert.False(f.PenguinIsOut && f.TruckIsFrozen, "Both wait for the heat");
                Assert.Equal(f.End == null, Fridge.Moves.Any(m => f.TryDo(m, out _)));
            }
        }

        [Fact]
        public void EveryEndingCanBeFound() {
            FridgeEnding[] found = [.. Reachable().Where(f => f.End != null).Select(f => f.End.Value).Distinct().Order()];
            Assert.Equal(FridgeEndings.Count, Enum.GetValues<FridgeEnding>().Length);
            Assert.Equal(Enum.GetValues<FridgeEnding>(), found);
        }

        [Theory]
        [MemberData(nameof(AllEndings))]
        public void EachEndingHasARun(FridgeEnding ending) {
            Attempt<Fridge, Chore> run = Play(Runs[ending]);
            Assert.Equal(ending, run.State.End);
            Assert.Equal(ending == FridgeEnding.SpecialDelivery, run.Fatal < 0);
            Assert.False(run.TryDo(Close));
        }

        [Fact]
        public void EveryEndingHasItsOwnText() {
            FridgeEnding[] endings = Enum.GetValues<FridgeEnding>();
            Assert.Distinct(endings.Select(FridgeEndings.Name));
            Assert.Distinct(endings.Select(FridgeEndings.Line));
        }

        // Someone who sees it happen once should be able to count on it.
        [Fact]
        public void TheSameThingAlwaysHappens() {
            foreach (Fridge f in Reachable()) {
                if (f.End != null) continue;
                f.TryDo(Close, out Fridge night);
                if (f.HasRamp && !f.MouseIsFull) Assert.Equal(FridgeEnding.MidnightSnack, night.End);
                if (!f.IsWarm && !f.IsSpicy) Assert.True(night.TruckIsFrozen);
                if (f.IsWarm) Assert.True(!night.TruckIsFrozen && !night.SauceIsFrozen && night.PenguinIsOut);
            }
        }

        private static List<Fridge> Reachable() {
            var seen = new HashSet<Fridge> { Fridge.New };
            var all = new List<Fridge> { Fridge.New };
            for (int i = 0; i < all.Count; i++) {
                foreach (Chore move in Fridge.Moves) {
                    if (all[i].TryDo(move, out Fridge next) && seen.Add(next)) all.Add(next);
                }
            }
            return all;
        }
    }
}
