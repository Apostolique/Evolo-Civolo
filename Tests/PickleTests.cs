using System.Collections.Generic;
using GameProject;
using Xunit;
using static GameProject.Tinker;

namespace Tests {
    public class PickleTests : PuzzleTests<Pickle, Tinker, PickleEnding> {
        protected override Pickle Start => Pickle.New;
        protected override PickleEnding? End(Pickle pickle) => pickle.End;
        protected override (string, string) Text(PickleEnding ending) => (PickleEndings.Name(ending), PickleEndings.Line(ending));
        protected override Tinker[] Good => [Rain, Fill, Jar, Lid, Bulb, Wire, Lamp, Zap];
        protected override Dictionary<PickleEnding, Tinker[]> Runs => new() {
            [PickleEnding.GreenLight] = Good,
            [PickleEnding.TossedSalad] = [Bulb, Wire, Lamp, Zap],
            [PickleEnding.SoupOfTheDay] = [Rain, Jar, Lid, Bulb, Wire, Lamp, Zap],
            [PickleEnding.NightLight] = [Fill, Jar, Lid, Bulb, Wire, Lamp, Zap],
            [PickleEnding.BrightSpark] = [Wire, Zap],
            [PickleEnding.HairRaiser] = [Bulb, Wire, Zap],
            [PickleEnding.FishFry] = [Dip, Zap],
            [PickleEnding.MidnightSnack] = [Feed],
            [PickleEnding.SourPuss] = [Fill, Jar, Lid, Bulb, Wire, Feed],
            [PickleEnding.Takeaway] = [Jar, Bulb],
            [PickleEnding.SeaCucumber] = [Swim],
            [PickleEnding.TallOrder] = [Rain, Rain],
            [PickleEnding.OnTheRocks] = [Zap, Zap, Zap, Zap, Zap, Zap, Zap, Zap, Zap, Zap, Zap],
        };

        [Fact]
        public void RainWashesTheSeaOutOfAnOpenJar() {
            Assert.Equal(JarWater.Rain, Play(Fill, Rain).State.Water);
            Assert.Equal(JarWater.Sea, Play(Rain, Fill).State.Water);
            Assert.Equal(JarWater.Sea, Play(Fill, Jar, Lid, Rain).State.Water);
        }
        [Fact]
        public void TakingItOutTooSoonIsStillRaw() {
            Assert.Equal(Flavor.Raw, Play(Rain, Fill, Bulb, Jar, Lid, Lamp).State.Flavor);
            Assert.Equal(PickleEnding.TossedSalad, Play(Rain, Fill, Bulb, Jar, Lid, Wire, Lamp, Zap).State.End);
        }
    }
}
