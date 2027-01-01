using System.Collections.Generic;
using GameProject;
using Xunit;
using static GameProject.Hush;

namespace Tests {
    public class SnoreTests : PuzzleTests<Snore, Hush, SnoreEnding> {
        protected override Snore Start => Snore.New;
        protected override SnoreEnding? End(Snore snore) => snore.End;
        protected override (string, string) Text(SnoreEnding ending) => (SnoreEndings.Name(ending), SnoreEndings.Line(ending));
        protected override Hush[] Good => [Window, Lamp, Sock, Window, Pillow, Harmonica, Pin];
        protected override Dictionary<SnoreEnding, Hush[]> Runs => new() {
            [SnoreEnding.Lullaby] = Good,
            [SnoreEnding.FootInMouth] = [Window, Sock],
            [SnoreEnding.Jukebox] = [Window, Lamp, Sock, Harmonica],
            [SnoreEnding.FlyingSolo] = [Window, Lamp, Sock, Lamp, Harmonica],
            [SnoreEnding.TickTock] = [Lamp, Clock],
            [SnoreEnding.WakeUpCall] = [Clock],
            [SnoreEnding.HotAir] = [Pillow, Pin],
            [SnoreEnding.HowlAlong] = [Window, Lamp, Sock, Pillow, Harmonica, Pin],
            [SnoreEnding.BlessYou] = [Lamp, Smother],
            [SnoreEnding.PillowFight] = [Smother],
            [SnoreEnding.BearHug] = [Shove],
            [SnoreEnding.RiseAndShine] = [Lamp, Lamp, Lamp, Lamp, Lamp, Lamp, Lamp, Lamp, Lamp, Lamp, Lamp],
        };

        [Fact]
        public void HeStillPlaysWithTheLightOn() {
            var run = Play(Window, Pin, Sock);
            Assert.False(run.State.PillowIsUnder);
            run = Play(Window, Lamp, Sock, Lamp, Window, Pillow, Harmonica, Pin);
            Assert.Null(run.State.End);
            Assert.True(run.State.IsMusic);
            Assert.True(run.TryDo(Lamp) && run.State.Won);
        }
    }
}
