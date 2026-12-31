using System;
using System.Collections.Generic;
using System.Linq;
using GameProject;
using Xunit;

namespace Tests {
    public class HouseTests {
        private static readonly Prank Zap = new(Trick.Lightning, Room.Attic);
        private static readonly Prank Rain = new(Trick.Rain, Room.Attic);
        private static readonly Prank Ring = new(Trick.Clock, Room.Bedroom);
        private static readonly Prank Open = new(Trick.Door, Room.Parlor);
        private static Prank Cat(Room r) => new(Trick.Cat, r);
        private static Prank Cheese(Room r) => new(Trick.Cheese, r);
        private static Prank Haunt(Room r) => new(Trick.Ghost, r);

        private static readonly Prank[] NoCook = [Cat(Room.Attic), Open, Cheese(Room.Kitchen)];
        private static readonly Prank[] Good = [.. NoCook, Ring, Open, Zap, Rain, Haunt(Room.Parlor)];

        // The last move of each one is the one that ends the night.
        private static readonly Dictionary<HouseEnding, Prank[]> Runs = new() {
            [HouseEnding.Boo] = Good,
            [HouseEnding.Friends] = [Ring],
            [HouseEnding.NightLight] = [.. NoCook, Ring, Haunt(Room.Parlor)],
            [HouseEnding.DeadBolt] = [Cat(Room.Attic), Cheese(Room.Kitchen)],
            [HouseEnding.FatCat] = [Cheese(Room.Kitchen)],
            [HouseEnding.Snack] = [Cat(Room.Attic), Cheese(Room.Parlor)],
            [HouseEnding.PowerCut] = [Zap],
            [HouseEnding.Blanket] = [.. NoCook, Ring, Zap],
            [HouseEnding.HeavySleeper] = [.. NoCook, Zap],
            [HouseEnding.GoodMorning] = [.. Enumerable.Repeat(Rain, Night.Length)],
        };

        public static TheoryData<HouseEnding> AllEndings => [.. Enum.GetValues<HouseEnding>()];

        private static Night Play(params Prank[] moves) {
            var night = new Night(new Solver<House, Prank>());
            foreach (Prank move in moves) Assert.True(night.TryDo(move, out _), $"{move} did nothing");
            return night;
        }

        [Fact]
        public void TheGoodEndingWorks() {
            Night night = Play(Good);
            Assert.True(night.House.Won);
            Assert.Equal(HouseEnding.Boo, night.Ending);
            Assert.Equal(-1, night.Fatal);
        }

        [Fact]
        public void NothingShorterMakesIt() => Assert.Equal(Good.Length, new Solver<House, Prank>().Distance(House.New));

        [Fact]
        public void OnlyTheRainCanGoSomewhereElseInTheShortestOne() {
            var solver = new Solver<House, Prank>();
            var found = new List<Prank[]>();
            void Walk(House house, Prank[] done) {
                if (house.Won) found.Add(done);
                foreach (Prank move in House.Moves) {
                    if (house.TryDo(move, out House next) && solver.CanWin(next, Good.Length - done.Length - 1)) Walk(next, [.. done, move]);
                }
            }
            Walk(House.New, []);
            Assert.Equal(2, found.Count);
            Assert.All(found, run => Assert.Equal(Good.Where(m => m != Rain), run.Where(m => m != Rain)));
        }

        [Fact]
        public void RandomMovesAlmostNeverMakeIt() {
            var solver = new Solver<House, Prank>();
            var random = new Random(1);
            int won = 0;
            for (int i = 0; i < 20000; i++) {
                var night = new Night(solver);
                while (night.Ending == null) night.TryDo(House.Moves[random.Next(House.Moves.Length)], out _);
                if (night.House.Won) won++;
            }
            Assert.InRange(won, 0, 5);
        }

        [Fact]
        public void EveryHouseIsSound() {
            var keys = new HashSet<ulong>();
            foreach (House h in Reachable()) {
                Assert.True(keys.Add(h.Key()), "Two houses share a key");
                Assert.Equal(h.Cheese, h.Mouse == Mouse.Hungry && h.Cook == Cook.In);
                Assert.Equal(h.Kid == Kid.Friend, h.Ghost == Ghost.Friend);
                if (!h.Won) Assert.Contains(House.Moves, m => h.TryDo(m, out _));
            }
        }

        [Fact]
        public void EveryEndingCanBeFound() {
            var solver = new Solver<House, Prank>();
            // The sun coming up is the only one that isn't about the house.
            var found = new HashSet<HouseEnding> { HouseEnding.GoodMorning };
            var seen = new HashSet<House>();
            var queue = new Queue<House>([House.New]);
            while (queue.TryDequeue(out House h)) {
                foreach (Prank move in House.Moves) {
                    if (!h.TryDo(move, out House next)) continue;
                    if (next.Won || !solver.CanWin(next)) {
                        Assert.NotEqual(HouseEnding.GoodMorning, HouseEndings.Of(next));
                        found.Add(HouseEndings.Of(next));
                    } else if (seen.Add(next)) {
                        queue.Enqueue(next);
                    }
                }
            }
            Assert.Equal(HouseEndings.Count, Enum.GetValues<HouseEnding>().Length);
            Assert.Equal(Enum.GetValues<HouseEnding>(), found.Order());
        }

        [Theory]
        [MemberData(nameof(AllEndings))]
        public void EachEndingHasARun(HouseEnding ending) {
            Night night = Play(Runs[ending]);
            Assert.Equal(ending, night.Ending);
            int fatal = ending switch {
                HouseEnding.Boo => -1,
                HouseEnding.GoodMorning => Night.Length - Good.Length,
                _ => night.Moves.Count - 1,
            };
            Assert.Equal(fatal, night.Fatal);
            for (int steps = 0; night.GoOn(out _); steps++) Assert.True(steps < 5);
            Assert.Equal(ending, night.Ending);
            Assert.Equal(Runs[ending].Length, night.Moves.Count);
        }

        [Fact]
        public void EveryEndingHasItsOwnText() {
            HouseEnding[] endings = Enum.GetValues<HouseEnding>();
            Assert.Distinct(endings.Select(HouseEndings.Name));
            Assert.Distinct(endings.Select(HouseEndings.Line));
        }

        [Fact]
        public void TheLastHourCanStillMakeIt() {
            Night night = Play([.. Enumerable.Repeat(Rain, Night.Length - Good.Length), .. Good]);
            Assert.Equal(Night.Length, night.Moves.Count);
            Assert.Equal(HouseEnding.Boo, night.Ending);
        }

        [Fact]
        public void TheCatComesBackForTheCheese() {
            Night night = Play(Cat(Room.Attic));
            Assert.Equal(GameProject.Cat.Attic, night.House.Cat);
            foreach (Cat to in new[] { GameProject.Cat.Bedroom, GameProject.Cat.Parlor, GameProject.Cat.Kitchen, GameProject.Cat.Kitchen }) {
                Assert.True(night.TryDo(Rain, out _));
                Assert.Equal(to, night.House.Cat);
            }
        }

        [Fact]
        public void GrandpaShutsTheDoor() {
            Night night = Play(Open);
            Assert.True(night.House.Door);
            Assert.True(night.TryDo(Cat(Room.Attic), out House hit));
            Assert.True(hit.Door);
            Assert.False(night.House.Door);
        }

        [Fact]
        public void GrandpaLightsTheFireBeforeHeShutsTheDoor() {
            Night night = Play(Open, Rain);
            Assert.True(night.House.Door);
            Assert.False(night.House.Fire);
            night.TryDo(Cat(Room.Attic), out _);
            Assert.True(night.House.Door);
            Assert.True(night.House.Fire);
        }

        [Fact]
        public void TheKidLooksForTheNoise() {
            Night night = Play([.. NoCook, Ring]);
            Assert.Equal(Kid.Awake, night.House.Kid);
            night.TryDo(Rain, out _);
            Assert.Equal(Kid.Ladder, night.House.Kid);
            night.TryDo(Rain, out _);
            Assert.Equal(Kid.Climbing, night.House.Kid);
            Assert.Equal(HouseEnding.Friends, night.Ending);
            Assert.True(night.GoOn(out _));
            Assert.Equal(Kid.Friend, night.House.Kid);
        }

        private static List<House> Reachable() {
            var seen = new HashSet<House> { House.New };
            var all = new List<House> { House.New };
            for (int i = 0; i < all.Count; i++) {
                foreach (Prank move in House.Moves) {
                    if (all[i].TryDo(move, out House next) && seen.Add(next)) all.Add(next);
                }
            }
            return all;
        }
    }
}
