using System.Collections.Generic;
using GameProject;
using static GameProject.Prop;

namespace Tests {
    public class ShadowTests : PuzzleTests<Shadow, Prop, ShadowEnding> {
        protected override Shadow Start => Shadow.New;
        protected override ShadowEnding? End(Shadow shadow) => shadow.End;
        protected override (string, string) Text(ShadowEnding ending) => (ShadowEndings.Name(ending), ShadowEndings.Line(ending));
        protected override Prop[] Good => [Boot, Gloves, Near, Duster, Light, Light, Go];
        // There are only seven things to try.
        protected override int MostLucky => 60;
        protected override Dictionary<ShadowEnding, Prop[]> Runs => new() {
            [ShadowEnding.BigCheese] = Good,
            [ShadowEnding.ToyBreed] = [Boot, Gloves, Duster, Light],
            [ShadowEnding.SomeBunny] = [Boot, Gloves, Light],
            [ShadowEnding.WakeUpCall] = [Boot, Duster, Light],
            [ShadowEnding.PussInBoot] = [Boot, Light],
            [ShadowEnding.TurkeyDinner] = [Gloves, Duster, Light],
            [ShadowEnding.BirdWatching] = [Gloves, Light],
            [ShadowEnding.PeaCocky] = [Duster, Light],
            [ShadowEnding.Limelight] = [Light],
            [ShadowEnding.LargerThanLife] = [Prop.Mouse],
            [ShadowEnding.FastFood] = [Go],
            [ShadowEnding.LightSleeper] = [Boot, Near],
            [ShadowEnding.BlessYou] = [Duster, Boot, Gloves],
            [ShadowEnding.CatCameBack] = [Boot, Gloves, Near, Duster, Light, Go],
        };
    }
}
