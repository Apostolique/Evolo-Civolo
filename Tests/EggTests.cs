using System;
using System.Collections.Generic;
using System.Linq;
using GameProject;
using Xunit;

namespace Tests {
    public class EggTests {
        private static readonly Care[] Cares = Enum.GetValues<Care>();
        private static readonly EggEnding[] Endings = Enum.GetValues<EggEnding>();

        private static IEnumerable<Care[]> Orders(params Care[] done) =>
            done.Length == Egg.Length ? [done] : Cares.Except(done).SelectMany(c => Orders([.. done, c]));

        private static Egg Play(IEnumerable<Care> steps) {
            var egg = new Egg();
            foreach (Care care in steps) {
                Assert.Null(egg.Ending);
                Assert.True(egg.TryDo(care), $"{care} did nothing");
            }
            return egg;
        }

        [Fact]
        public void EveryOrderHasItsOwnEnding() {
            EggEnding[] found = [.. Orders().Select(o => Play(o).Ending.Value)];
            Assert.Equal(EggEndings.Count, Endings.Length);
            // They're listed in the order of their steps.
            Assert.Equal(Endings, found);
        }

        [Fact]
        public void TheStepsOfAnEndingLeadBackToIt() {
            foreach (EggEnding ending in Endings) Assert.Equal(ending, Play(EggEndings.Steps(ending)).Ending);
        }

        [Fact]
        public void NothingCanBeDoneTwice() {
            foreach (Care care in Cares) {
                Egg egg = Play([care]);
                Assert.False(egg.CanUse(care));
                Assert.False(egg.TryDo(care));
                Assert.Single(egg.Steps);
            }
        }

        [Fact]
        public void ThreeStepsAreEnoughToKnow() {
            foreach (EggEnding ending in Endings) Assert.Equal(ending, EggEndings.After(EggEndings.Steps(ending)[..3]));
        }

        [Fact]
        public void EveryEndingHasItsOwnText() {
            Assert.Distinct(Endings.Select(EggEndings.Name));
            Assert.Distinct(Endings.Select(EggEndings.Line));
            Assert.Distinct(Endings.Select(EggEndings.Clue));
        }
    }
}
