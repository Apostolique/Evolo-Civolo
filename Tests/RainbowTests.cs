using System.Collections.Generic;
using GameProject;
using Xunit;
using static GameProject.Shine;

namespace Tests {
    public class RainbowTests : PuzzleTests<Rainbow, Shine, RainbowEnding> {
        protected override Rainbow Start => Rainbow.New;
        protected override RainbowEnding? End(Rainbow rainbow) => rainbow.End;
        protected override (string, string) Text(RainbowEnding ending) => (RainbowEndings.Name(ending), RainbowEndings.Line(ending));
        protected override Shine[] Good => [Rain, Gate, Red, Go, Blue, Key, Yellow, Clear];
        protected override Dictionary<RainbowEnding, Shine[]> Runs => new() {
            [RainbowEnding.PotOfGold] = Good,
            [RainbowEnding.WellDone] = [Go],
            [RainbowEnding.WashedUp] = [Rain, Red, Go, Yellow],
            [RainbowEnding.KnockKnock] = [Rain, Red, Go, Blue, Key],
            [RainbowEnding.TollRoad] = [Rain, Gate, Red, Go, Blue, Key, Clear],
            [RainbowEnding.FoolsGold] = [Rain, Gate, Red, Go, Blue, Key, Yellow, Rain],
            [RainbowEnding.LockedOut] = [Rain, Red, Go, Blue, Gate, Yellow, Clear],
            [RainbowEnding.FeelingBlue] = [Him],
            [RainbowEnding.HideAndSeek] = [Rain, Green, Go],
            [RainbowEnding.FiredUp] = [Dragon],
            [RainbowEnding.LightsOut] = [Rain, Rain, Rain, Rain, Rain, Rain, Rain, Rain, Rain, Rain, Rain, Rain],
        };
    }
}
