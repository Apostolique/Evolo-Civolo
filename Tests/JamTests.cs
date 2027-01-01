using System.Collections.Generic;
using GameProject;
using static GameProject.Squeeze;

namespace Tests {
    public class JamTests : PuzzleTests<Jam, Squeeze, JamEnding> {
        protected override Jam Start => Jam.New;
        protected override JamEnding? End(Jam jam) => jam.End;
        protected override (string, string) Text(JamEnding ending) => (JamEndings.Name(ending), JamEndings.Line(ending));
        protected override Squeeze[] Good => [LetGo, ButterDriver, FrontTire, BackTire, ButterBus, Drive];
        protected override Dictionary<JamEnding, Squeeze[]> Runs => new() {
            [JamEnding.LowRider] = Good,
            [JamEnding.OpenTop] = [Drive],
            [JamEnding.Butterfingers] = [ButterRoof, Drive],
            [JamEnding.RaisingTheRoof] = [LetGo, ButterBus, Drive],
            [JamEnding.Blowout] = [ButterDriver, ButterBus, FrontTire],
            [JamEnding.FoodComa] = [ButterElephant],
            [JamEnding.FlightRisk] = [Lift],
            [JamEnding.Accordion] = [Push],
            [JamEnding.JackedUp] = [Jack],
            [JamEnding.RearEnded] = [Reverse],
            [JamEnding.ParkingSpot] = [FrontTire, FrontTire, BackTire, LetGo, ButterDriver, FrontTire, BackTire, ButterBus],
        };
    }
}
