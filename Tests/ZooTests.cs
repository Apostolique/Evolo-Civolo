using System.Collections.Generic;
using GameProject;
using Xunit;
using static GameProject.Notion;

namespace Tests {
    public class ZooTests : PuzzleTests<Zoo, Notion, ZooEnding> {
        protected override Zoo Start => Zoo.New;
        protected override ZooEnding? End(Zoo zoo) => zoo.End;
        protected override (string, string) Text(ZooEnding ending) => (ZooEndings.Name(ending), ZooEndings.Line(ending));
        protected override Notion[] Good => [KeeperMouse, ElephantKeeper, MagpieElephant, KeeperMagpie, SlothKeeper, MagpieElephant];
        // The sloth can hold on to the bath too.
        protected override Notion[][] Others => [[KeeperMouse, ElephantKeeper, SlothKeeper, ElephantSloth, MagpieElephant, SlothElephant]];
        protected override Dictionary<ZooEnding, Notion[]> Runs => new() {
            [ZooEnding.MakingASplash] = Good,
            [ZooEnding.Eek] = [ElephantKeeper, MagpieElephant, KeeperElephant],
            [ZooEnding.SomethingInTheWater] = [ElephantKeeper, MagpieElephant, KeeperMouse, MouseElephant],
            [ZooEnding.Occupied] = [KeeperMouse, ElephantKeeper, MagpieElephant, KeeperElephant],
            [ZooEnding.NiceTry] = [KeeperMouse, ElephantKeeper, MagpieElephant, KeeperMagpie, MouseKeeper],
            [ZooEnding.KeyIngredient] = [KeeperMouse, ElephantKeeper, MouseElephant],
            [ZooEnding.SleepingGiant] = [SlothElephant],
            [ZooEnding.BigCrush] = [MouseKeeper],
            [ZooEnding.Takeaway] = [KeeperMagpie],
            [ZooEnding.HangInThere] = [ElephantKeeper, MagpieSloth],
            [ZooEnding.OutOnALimb] = [ElephantKeeper, MagpieKeeper],
            [ZooEnding.ForgetIt] = [MagpieElephant],
            [ZooEnding.GreatMinds] = [ElephantMagpie, ElephantKeeper, ElephantSloth, ElephantMouse],
            [ZooEnding.ClosingTime] = [KeeperMouse, MagpieMouse, KeeperMouse, MagpieMouse, KeeperMouse, MagpieMouse, KeeperMouse, MagpieMouse, KeeperMouse],
        };

        [Fact]
        public void EveryMoveIsACopyFromOneHeadToAnother() {
            foreach (Notion move in Zoo.Moves) {
                Assert.NotEqual(Zoo.From(move), Zoo.To(move));
                Assert.Equal(move, Zoo.Copy(Zoo.From(move), Zoo.To(move)));
                Assert.Equal(move.ToString(), $"{Zoo.From(move)}{Zoo.To(move)}");
            }
        }
    }
}
