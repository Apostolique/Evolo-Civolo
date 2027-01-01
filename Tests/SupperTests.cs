using System.Collections.Generic;
using GameProject;
using Xunit;
using static GameProject.Hosting;

namespace Tests {
    public class SupperTests : PuzzleTests<Supper, Hosting, SupperEnding> {
        protected override Supper Start => Supper.New;
        protected override SupperEnding? End(Supper supper) => supper.End;
        protected override (string, string) Text(SupperEnding ending) => (SupperEndings.Name(ending), SupperEndings.Line(ending));
        protected override Hosting[] Good => [Dig, Rocks, Boil, Cloth, Torch, Rain, Serve, Bell];
        protected override Dictionary<SupperEnding, Hosting[]> Runs => new() {
            [SupperEnding.FiveStars] = Good,
            [SupperEnding.LastSupper] = [Bell],
            [SupperEnding.WetBlanket] = [Rain, Cloth, Bell],
            [SupperEnding.WrongAddress] = [Cloth, Bell],
            [SupperEnding.Flambe] = [Cloth, Torch, Bell],
            [SupperEnding.TakeASeat] = [Cloth, Boil, Serve, Rain, Torch, Rain, Bell],
            [SupperEnding.FingerFood] = [Cloth, Dig, Rocks, Torch, Boil, Rain, Bell],
            [SupperEnding.WateredDown] = [Cloth, Dig, Rocks, Serve, Rain, Rain, Torch, Bell],
            [SupperEnding.ClearSoup] = [Cloth, Dig, Boil, Serve, Torch, Rain, Bell],
            [SupperEnding.StoneCold] = [Cloth, Dig, Rocks, Serve, Torch, Rain, Bell],
            [SupperEnding.BoilingOver] = [Cloth, Boil, Dig, Torch, Rain, Rain],
            [SupperEnding.TaDa] = [Serve, Cloth],
        };
    }
}
