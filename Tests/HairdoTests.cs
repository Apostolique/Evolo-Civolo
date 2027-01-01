using System;
using System.Collections.Generic;
using System.Linq;
using GameProject;
using Xunit;
using static GameProject.Styling;

namespace Tests {
    public class HairdoTests {
        // Every order of the four, and the hairdo it makes.
        private static readonly (Styling[] Steps, HairEnding Ending)[] _all = [
            ([Cut, Wash, Dry, Curl], HairEnding.BirdsNest), ([Cut, Wash, Curl, Dry], HairEnding.BedHead),
            ([Cut, Dry, Wash, Curl], HairEnding.WorkInProgress), ([Cut, Dry, Curl, Wash], HairEnding.WorkInProgress),
            ([Cut, Curl, Wash, Dry], HairEnding.BedHead), ([Cut, Curl, Dry, Wash], HairEnding.SurfsUp),
            ([Wash, Cut, Dry, Curl], HairEnding.Beehive), ([Wash, Cut, Curl, Dry], HairEnding.OrderInCourt),
            ([Wash, Dry, Cut, Curl], HairEnding.CottonCandy), ([Wash, Dry, Curl, Cut], HairEnding.FlatTop),
            ([Wash, Curl, Cut, Dry], HairEnding.HalfPrice), ([Wash, Curl, Dry, Cut], HairEnding.BestInShow),
            ([Dry, Cut, Wash, Curl], HairEnding.PunksNotDry), ([Dry, Cut, Curl, Wash], HairEnding.PunksNotDry),
            ([Dry, Wash, Cut, Curl], HairEnding.NotReady), ([Dry, Wash, Curl, Cut], HairEnding.FallingOut),
            ([Dry, Curl, Cut, Wash], HairEnding.FallingOut), ([Dry, Curl, Wash, Cut], HairEnding.FallingOut),
            ([Curl, Cut, Wash, Dry], HairEnding.HalfPrice), ([Curl, Cut, Dry, Wash], HairEnding.CombOver),
            ([Curl, Wash, Cut, Dry], HairEnding.HalfPrice), ([Curl, Wash, Dry, Cut], HairEnding.BestInShow),
            ([Curl, Dry, Cut, Wash], HairEnding.WetDog), ([Curl, Dry, Wash, Cut], HairEnding.ShampooAd),
        ];

        [Fact]
        public void EveryOrderMakesItsHairdo() {
            Assert.Equal(24, _all.Select(a => string.Join(' ', a.Steps)).Distinct().Count());
            foreach (var (steps, ending) in _all) {
                Hairdo hair = Hairdo.New;
                foreach (Styling step in steps) {
                    Assert.Null(hair.End);
                    Assert.True(hair.TryDo(step, out hair));
                    Assert.False(hair.TryDo(step, out _));
                }
                Assert.Equal(ending, hair.End);
            }
            Assert.Equal(Enum.GetValues<HairEnding>(), _all.Select(a => a.Ending).Distinct().Order());
            Assert.Equal(HairEndings.Count, Enum.GetValues<HairEnding>().Length);
        }

        [Fact]
        public void OnlyTheWinnerGetsAPerfectScore() {
            foreach (HairEnding ending in Enum.GetValues<HairEnding>()) {
                var (a, b, c) = HairEndings.Scores(ending);
                Assert.All((int[])[a, b, c], s => Assert.InRange(s, 1, 10));
                Assert.Equal(ending == HairEnding.BestInShow, a + b + c == 30);
            }
            Assert.Distinct(Enum.GetValues<HairEnding>().Select(HairEndings.Name));
            Assert.Distinct(Enum.GetValues<HairEnding>().Select(HairEndings.Line));
        }

        [Fact]
        public void NoTwoHairdosShareAKey() {
            var all = new List<Hairdo> { Hairdo.New };
            var seen = new HashSet<Hairdo>(all);
            for (int i = 0; i < all.Count; i++) {
                foreach (Styling move in Hairdo.Moves) {
                    if (all[i].TryDo(move, out Hairdo next) && seen.Add(next)) all.Add(next);
                }
            }
            Assert.Distinct(all.Select(h => h.Key()));
        }
    }
}
