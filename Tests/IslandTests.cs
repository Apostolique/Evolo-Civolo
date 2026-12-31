using System;
using System.Collections.Generic;
using System.Linq;
using GameProject;
using Xunit;

namespace Tests {
    public class IslandTests {
        private static readonly Nudge Shake = new(Tool.Tree, Spot.Hill);
        private static readonly Nudge Roll = new(Tool.Barrel, Spot.Hill);
        private static readonly Nudge Blow = new(Tool.Cloud, Spot.Sky);
        private static readonly Nudge Sail = new(Tool.Shorts, Spot.Raft);
        private static Nudge Coconut(Spot s) => new(Tool.Coconut, s);
        private static Nudge Bottle(Spot s) => new(Tool.Bottle, s);

        private static readonly Nudge[] Ready = [Shake, Coconut(Spot.Crab), Bottle(Spot.Crab), Roll, Sail];
        private static readonly Nudge[] Good = [.. Ready, Shake, Coconut(Spot.Sea), Blow];
        // The castaway can't open it, so nothing happens except the water.
        private static readonly Nudge Wait = Coconut(Spot.Castaway);

        // The last move of each one is the one that ends it.
        private static readonly Dictionary<IslandEnding, Nudge[]> Runs = new() {
            [IslandEnding.BonVoyage] = Good,
            [IslandEnding.Siesta] = [Bottle(Spot.Castaway)],
            [IslandEnding.PenPal] = [Bottle(Spot.Sea)],
            [IslandEnding.Barbecue] = [Blow],
            [IslandEnding.SpeedBump] = [Roll],
            [IslandEnding.LooseEnds] = [Shake, Roll],
            [IslandEnding.ToughNut] = [Bottle(Spot.Crab)],
            [IslandEnding.NewFriend] = [.. Ready, Shake, Shake],
            [IslandEnding.NiceShorts] = [Shake, Wait, new(Tool.Shorts, Spot.Castaway)],
            [IslandEnding.JustADoor] = [Shake, Wait, Wait, Wait, Coconut(Spot.Crab), Bottle(Spot.Crab), Sail],
            [IslandEnding.FastFood] = [Shake, Wait, Wait, .. Ready.Skip(1), Blow],
            [IslandEnding.Atlantis] = [.. Good.SkipLast(1), .. Enumerable.Repeat(Shake, Island.Length - Good.Length + 1)],
        };

        public static TheoryData<IslandEnding> AllEndings => [.. Enum.GetValues<IslandEnding>()];

        private static Day Play(params Nudge[] moves) {
            var day = new Day(new Solver<Island, Nudge>());
            foreach (Nudge move in moves) Assert.True(day.TryDo(move, out _), $"{move} did nothing");
            return day;
        }

        [Fact]
        public void TheGoodEndingWorks() {
            Day day = Play(Good);
            Assert.True(day.Island.Won);
            Assert.Equal(-1, day.Fatal);
        }

        [Fact]
        public void NothingShorterMakesIt() => Assert.Equal(Good.Length, new Solver<Island, Nudge>().Distance(Island.New));

        [Fact]
        public void OnlyTheRaftCanBeBuiltInAnotherOrderInTheShortestOne() {
            var solver = new Solver<Island, Nudge>();
            var found = new List<Nudge[]>();
            void Walk(Island island, Nudge[] done) {
                if (island.Won) found.Add(done);
                foreach (Nudge move in Island.Moves) {
                    if (island.TryDo(move, out Island next) && solver.CanWin(next, Good.Length - done.Length - 1)) Walk(next, [.. done, move]);
                }
            }
            Walk(Island.New, []);
            Assert.Equal(2, found.Count);
            Assert.All(found, run => Assert.Equal(Good.Where(m => m != Roll), run.Where(m => m != Roll)));
        }

        [Fact]
        public void RandomMovesAlmostNeverMakeIt() {
            var solver = new Solver<Island, Nudge>();
            var random = new Random(1);
            int won = 0;
            for (int i = 0; i < 20000; i++) {
                var day = new Day(solver);
                while (day.Ending == null) day.TryDo(Island.Moves[random.Next(Island.Moves.Length)], out _);
                if (day.Island.Won) won++;
            }
            Assert.InRange(won, 0, 5);
        }

        [Fact]
        public void EveryIslandIsSound() {
            var keys = new HashSet<ulong>();
            foreach (Island i in Reachable()) {
                Assert.True(keys.Add(i.Key()), "Two islands share a key");
                Assert.InRange(i.Tide, 0, Island.Length);
                Assert.InRange(i.Loose + i.Coconuts, 0, 2);
                Assert.Equal(i.End == null, Island.Moves.Any(m => i.TryDo(m, out _)));
            }
        }

        [Fact]
        public void EveryEndingCanBeFound() {
            IslandEnding[] found = [.. Reachable().Where(i => i.End != null).Select(i => i.End.Value).Distinct().Order()];
            Assert.Equal(IslandEndings.Count, Enum.GetValues<IslandEnding>().Length);
            Assert.Equal(Enum.GetValues<IslandEnding>(), found);
        }

        [Theory]
        [MemberData(nameof(AllEndings))]
        public void EachEndingHasARun(IslandEnding ending) {
            Day day = Play(Runs[ending]);
            Assert.Equal(ending, day.Ending);
            Assert.Equal(ending == IslandEnding.BonVoyage, day.Fatal < 0);
            Assert.False(day.TryDo(Shake, out _));
        }

        [Fact]
        public void EveryEndingHasItsOwnText() {
            IslandEnding[] endings = Enum.GetValues<IslandEnding>();
            Assert.Distinct(endings.Select(IslandEndings.Name));
            Assert.Distinct(endings.Select(IslandEndings.Line));
        }

        [Fact]
        public void TheLastMoveCanStillMakeIt() {
            Day day = Play([.. Good.SkipLast(1), .. Enumerable.Repeat(Shake, Island.Length - Good.Length), Blow]);
            Assert.Equal(Island.Length, day.Moves.Count);
            Assert.Equal(IslandEnding.BonVoyage, day.Ending);
        }

        [Fact]
        public void TheWaterBringsThingsAndTakesThings() {
            Island island = Island.New;
            Assert.False(island.CanUse(Tool.Shorts));
            Assert.True((island with { Tide = 2 }).CanUse(Tool.Shorts));
            Assert.True((island with { Tide = 6 }).SharkIsHere);
            Assert.True((island with { Tide = 6 }).FireIsLit);
            Assert.False((island with { Tide = 7 }).FireIsLit);
            Assert.False((island with { Tide = 7 }).CanUse(Coconut(Spot.Fire)));
        }

        [Fact]
        public void TheSeaGivesACoconutBackUntilThereIsAShark() {
            Day day = Play(Shake, Coconut(Spot.Sea));
            Assert.Equal(1, day.Island.Loose);
            Assert.False(day.Island.SharkIsFull);
        }

        private static List<Island> Reachable() {
            var seen = new HashSet<Island> { Island.New };
            var all = new List<Island> { Island.New };
            for (int i = 0; i < all.Count; i++) {
                foreach (Nudge move in Island.Moves) {
                    if (all[i].TryDo(move, out Island next) && seen.Add(next)) all.Add(next);
                }
            }
            return all;
        }
    }
}
