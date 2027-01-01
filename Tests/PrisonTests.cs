using System.Collections.Generic;
using GameProject;
using Xunit;
using static GameProject.Sob;

namespace Tests {
    public class PrisonTests : PuzzleTests<Prison, Sob, PrisonEnding> {
        protected override Prison Start => Prison.New;
        protected override PrisonEnding? End(Prison prison) => prison.End;
        protected override (string, string) Text(PrisonEnding ending) => (PrisonEndings.Name(ending), PrisonEndings.Line(ending));
        protected override Sob[] Good => [Toe, Feather, Sting, Rat, Unlock, Photo, Hair];
        protected override Dictionary<PrisonEnding, Sob[]> Runs => new() {
            [PrisonEnding.SmoothSailing] = Good,
            [PrisonEnding.DownTheDrain] = [Hair, Photo],
            [PrisonEnding.Anchored] = [Plug, Feather, Photo, Hair],
            [PrisonEnding.RunDry] = [Plug, Feather, Photo, Sting, Rat, Unlock, Hair],
            [PrisonEnding.SmellARat] = [Toe, Feather, Rat],
            [PrisonEnding.Flushed] = [Toe, Unplug],
            [PrisonEnding.ShoulderToCryOn] = [Mom],
            [PrisonEnding.OpenDoorPolicy] = [Toe, Feather, Sting, Rat, Door],
            [PrisonEnding.ChainReaction] = [Bowl],
            [PrisonEnding.RiseAndShine] = [Plug, Unplug, Plug, Unplug, Plug, Unplug, Plug, Unplug, Plug, Unplug],
        };

        [Fact]
        public void TheBallOnHisToeSavesTheLastTear() {
            // Without it he can do everything right and still come up short.
            var solver = new Solver<Prison, Sob>();
            Assert.True(Start.TryDo(Plug, out Prison plugged));
            Assert.Equal(-1, WithoutUnplugging(plugged));
            Assert.True(Start.TryDo(Toe, out Prison hurt));
            Assert.True(solver.CanWin(hurt));
        }
        private static int WithoutUnplugging(Prison prison) {
            if (prison.Won) return 0;
            foreach (Sob move in Prison.Moves) {
                if (move == Unplug || !prison.TryDo(move, out Prison next)) continue;
                int found = WithoutUnplugging(next);
                if (found >= 0) return found + 1;
            }
            return -1;
        }
    }
}
