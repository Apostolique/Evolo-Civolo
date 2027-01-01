using System.Collections.Generic;
using GameProject;
using Xunit;
using static GameProject.Undo;

namespace Tests {
    public class PartyTests : PuzzleTests<Party, Undo, PartyEnding> {
        protected override Party Start => Party.New;
        protected override PartyEnding? End(Party party) => party.End;
        protected override (string, string) Text(PartyEnding ending) => (PartyEndings.Name(ending), PartyEndings.Line(ending));
        protected override Undo[] Good => [Foam, Dad, Cake, Vase, Balloon, Toss, Pack, Lid];
        protected override Dictionary<PartyEnding, Undo[]> Runs => new() {
            [PartyEnding.Surprise] = Good,
            [PartyEnding.DejaVu] = [Foam, Dad, Cake, Vase, Balloon, Lid],
            [PartyEnding.EmptyBox] = [Foam, Dad, Cake, Vase, Balloon, Toss, Lid],
            [PartyEnding.WrapParty] = [Lid],
            [PartyEnding.BoxingMatch] = [Foam, Pack],
            [PartyEnding.NobodyDidIt] = [Foam, Dad, Cake, Balloon, Vase],
            [PartyEnding.FlewOff] = [Toss, Balloon],
            [PartyEnding.DadJar] = [Foam, Vase],
            [PartyEnding.InYourFace] = [Foam, Cake],
            [PartyEnding.SlipperySlope] = [Dad],
            [PartyEnding.WhippedCream] = [Cake],
            [PartyEnding.UpsideDownCake] = [Foam, Dad, Vase],
            [PartyEnding.BabySteps] = [Foam, Clock],
        };
    }
}
