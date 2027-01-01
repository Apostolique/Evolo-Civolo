using System.Collections.Generic;
using GameProject;
using static GameProject.Lull;

namespace Tests {
    public class ToothTests : PuzzleTests<Tooth, Lull, ToothEnding> {
        protected override Tooth Start => Tooth.New;
        protected override ToothEnding? End(Tooth tooth) => tooth.End;
        protected override (string, string) Text(ToothEnding ending) => (ToothEndings.Name(ending), ToothEndings.Line(ending));
        protected override Lull[] Good => [Window, Feather, Blanket, Fan, Grab, Coin];
        protected override Dictionary<ToothEnding, Lull[]> Runs => new() {
            [ToothEnding.FlyingColors] = Good,
            [ToothEnding.FlownTheCoop] = [Feather, Blanket, Fan],
            [ToothEnding.OutOfPocket] = [Window, Feather, Blanket, Fan, Grab, Fan],
            [ToothEnding.HardLanding] = [Window, Feather, Blanket, Fan, Feather, Feather, Feather],
            [ToothEnding.ColdFront] = [Blanket, Window, Feather],
            [ToothEnding.CaughtInTheAct] = [Grab],
            [ToothEnding.DropOfADime] = [Coin],
            [ToothEnding.WaterBed] = [Shell],
            [ToothEnding.MidnightSnack] = [Pizza],
            [ToothEnding.KickStart] = [Foot],
            [ToothEnding.OnStrike] = [Quit],
            [ToothEnding.RiseAndShine] = [Window, Fan, Window, Fan, Window, Fan, Window, Fan],
        };
    }
}
