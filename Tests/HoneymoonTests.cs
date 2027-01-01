using System.Collections.Generic;
using GameProject;
using Xunit;
using static GameProject.Romance;

namespace Tests {
    public class HoneymoonTests : PuzzleTests<Honeymoon, Romance, HoneymoonEnding> {
        protected override Honeymoon Start => Honeymoon.New;
        protected override HoneymoonEnding? End(Honeymoon honeymoon) => honeymoon.End;
        protected override (string, string) Text(HoneymoonEnding ending) => (HoneymoonEndings.Name(ending), HoneymoonEndings.Line(ending));
        protected override Romance[] Good => [Light, Can, Fill, Frog, Light, Douse, Sock, Light];
        protected override Dictionary<HoneymoonEnding, Romance[]> Runs => new() {
            [HoneymoonEnding.LoveAtFirstBite] = Good,
            [HoneymoonEnding.BrightLights] = [Light, Can, Fill, Frog, Light, Douse, Sock, Fill],
            [HoneymoonEnding.ThreesACrowd] = [Can],
            [HoneymoonEnding.OldFlames] = [Frog, Can],
            [HoneymoonEnding.BugOff] = [Light, Fill, Frog, Light, Douse, Sock],
            [HoneymoonEnding.ColdFeet] = [Light, Can, Fill, Frog, Light, Douse, Fill, Light],
            [HoneymoonEnding.UnderWraps] = [Light, Can, Fill, Douse, Frog, Light, Fill, Frog, Light],
            [HoneymoonEnding.UnderPressure] = [Toast],
            [HoneymoonEnding.SlapHappy] = [Treat],
            [HoneymoonEnding.ColdShower] = [Light, Fill, Splash],
            [HoneymoonEnding.MoodLighting] = [Light, Fill, Short],
            [HoneymoonEnding.HoneymoonsOver] = [Light, Frog, Frog, Frog, Frog, Frog, Frog, Frog, Frog, Frog, Frog, Frog],
        };
    }
}
