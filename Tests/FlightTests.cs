using System;
using System.Collections.Generic;
using System.Linq;
using GameProject;
using Xunit;
using static GameProject.Stunt;

namespace Tests {
    public class FlightTests {
        private static readonly Stunt[] Fed = [Shake, FeedGiraffe];
        private static readonly Stunt[] Good = [.. Fed, Sign, NoseUp, Sign, Exit, NoseDown];

        // The last move of each one is the one that ends it.
        private static readonly Dictionary<FlightEnding, Stunt[]> Runs = new() {
            [FlightEnding.SmoothLanding] = Good,
            [FlightEnding.FreshAir] = [Exit],
            [FlightEnding.FreeFall] = [Sign, Exit],
            [FlightEnding.NoRefills] = [.. Fed, Sign, Sign, Exit],
            [FlightEnding.DoubleEspresso] = [.. Fed, Sign, NoseDown],
            [FlightEnding.UnaccompaniedMinor] = [.. Fed, Sign, NoseUp, NoseDown, NoseDown],
            [FlightEnding.SpaDay] = [Shake, FeedCaptain],
            [FlightEnding.FoodFight] = [Shake, FeedKid],
            [FlightEnding.FrequentFlyers] = [Shake, FeedGoose],
            [FlightEnding.Convertible] = [Shake, Shake],
            [FlightEnding.AirSick] = [.. Fed, Shake],
            [FlightEnding.Submarine] = [NoseDown, NoseDown],
            [FlightEnding.SeventhHeaven] = [NoseUp, NoseUp],
            [FlightEnding.RoundTrip] = [.. Enumerable.Range(0, Flight.Length).Select(i => i % 2 == 0 ? NoseUp : NoseDown)],
        };

        public static TheoryData<FlightEnding> AllEndings => [.. Enum.GetValues<FlightEnding>()];

        private static Trip Play(params Stunt[] moves) {
            var trip = new Trip(new Solver<Flight, Stunt>());
            foreach (Stunt move in moves) Assert.True(trip.TryDo(move, out _), $"{move} did nothing");
            return trip;
        }

        [Fact]
        public void TheGoodEndingWorks() {
            Trip trip = Play(Good);
            Assert.True(trip.Flight.Won);
            Assert.Equal(-1, trip.Fatal);
        }

        [Fact]
        public void EveryShortestWayUsesTheSameMoves() {
            var solver = new Solver<Flight, Stunt>();
            var found = new List<Stunt[]>();
            void Walk(Flight flight, Stunt[] done) {
                if (flight.Won) found.Add(done);
                foreach (Stunt move in Flight.Moves) {
                    if (flight.TryDo(move, out Flight next) && solver.CanWin(next, Good.Length - done.Length - 1)) Walk(next, [.. done, move]);
                }
            }
            Walk(Flight.New, []);
            Assert.Equal(Good.Length, solver.Distance(Flight.New));
            Assert.InRange(found.Count, 1, 2);
            Assert.All(found, way => Assert.Equal(Good.Order(), way.Order()));
        }

        [Fact]
        public void RandomMovesAlmostNeverMakeIt() {
            var solver = new Solver<Flight, Stunt>();
            var random = new Random(1);
            int won = 0;
            for (int i = 0; i < 20000; i++) {
                var trip = new Trip(solver);
                while (trip.Ending == null) trip.TryDo(Flight.Moves[random.Next(Flight.Moves.Length)], out _);
                if (trip.Flight.Won) won++;
            }
            Assert.InRange(won, 0, 5);
        }

        [Fact]
        public void EveryFlightIsSound() {
            var keys = new HashSet<ulong>();
            foreach (Flight f in Reachable()) {
                Assert.True(keys.Add(f.Key()), "Two flights share a key");
                Assert.InRange(f.Time, 0, Flight.Length);
                Assert.InRange(f.Altitude, 0, Flight.Top);
                Assert.InRange(f.Kid, 0, Flight.Cockpit);
                Assert.True(!f.HasCart || f.Captain < f.Cart, "Nobody can pass the cart");
                Assert.Equal(f.End == null, Flight.Moves.Any(m => f.TryDo(m, out _)));
            }
        }

        [Fact]
        public void EveryEndingCanBeFound() {
            FlightEnding[] found = [.. Reachable().Where(f => f.End != null).Select(f => f.End.Value).Distinct().Order()];
            Assert.Equal(FlightEndings.Count, Enum.GetValues<FlightEnding>().Length);
            Assert.Equal(Enum.GetValues<FlightEnding>(), found);
        }

        [Theory]
        [MemberData(nameof(AllEndings))]
        public void EachEndingHasARun(FlightEnding ending) {
            Trip trip = Play(Runs[ending]);
            Assert.Equal(ending, trip.Ending);
            Assert.Equal(ending == FlightEnding.SmoothLanding, trip.Fatal < 0);
            Assert.False(trip.TryDo(Shake, out _));
        }

        [Fact]
        public void EveryEndingHasItsOwnText() {
            FlightEnding[] endings = Enum.GetValues<FlightEnding>();
            Assert.Distinct(endings.Select(FlightEndings.Name));
            Assert.Distinct(endings.Select(FlightEndings.Line));
        }

        [Fact]
        public void TheCartOnlyMovesOnceTheKidBrokeTheLock() {
            Assert.Equal(Flight.Front, Play([.. Fed, NoseUp]).Flight.Cart);
            Assert.Equal(Flight.Front, Play([.. Fed, Exit]).Flight.Cart);
            Assert.Equal(Flight.Front, Play(Sign, NoseUp).Flight.Cart);
            Assert.Equal(1, Play([.. Fed, Sign, NoseUp]).Flight.Cart);
        }

        [Fact]
        public void NothingGetsPastTheGiraffe() {
            Flight flight = Play(NoseDown).Flight;
            Assert.Equal(1, flight.Captain);
            Assert.Equal(2, Play([.. Fed, NoseDown]).Flight.Captain);
            Assert.Equal(1, Play(Sign, NoseUp, NoseDown, NoseUp).Flight.Kid);
        }

        [Fact]
        public void TheDoorAlwaysTakesALooseCart() {
            int loose = 0;
            foreach (Flight f in Reachable()) {
                if (!f.TryDo(Exit, out Flight next)) continue;
                Assert.Equal(!f.CartIsLoose, next.HasCart);
                if (f.CartIsLoose) loose++;
            }
            Assert.NotEqual(0, loose);
        }

        private static List<Flight> Reachable() {
            var seen = new HashSet<Flight> { Flight.New };
            var all = new List<Flight> { Flight.New };
            for (int i = 0; i < all.Count; i++) {
                foreach (Stunt move in Flight.Moves) {
                    if (all[i].TryDo(move, out Flight next) && seen.Add(next)) all.Add(next);
                }
            }
            return all;
        }
    }
}
