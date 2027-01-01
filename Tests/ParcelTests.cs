using System.Collections.Generic;
using GameProject;
using static GameProject.Letter;

namespace Tests {
    public class ParcelTests : PuzzleTests<Parcel, Letter, ParcelEnding> {
        protected override Parcel Start => Parcel.New;
        protected override ParcelEnding? End(Parcel parcel) => parcel.End;
        protected override (string, string) Text(ParcelEnding ending) => (ParcelEndings.Name(ending), ParcelEndings.Line(ending));
        protected override Letter[] Good => [Arch, Pillar, Snip, Wake, Yarn, Tape];
        protected override Dictionary<ParcelEnding, Letter[]> Runs => new() {
            [ParcelEnding.TradingPlaces] = Good,
            [ParcelEnding.IfItFits] = [Wake, Yarn, Tape],
            [ParcelEnding.Folded] = [Arch, Snip],
            [ParcelEnding.PickOfTheLitter] = [Arch, Pillar, Snip, Go],
            [ParcelEnding.LowCeiling] = [Ladder, Climb],
            [ParcelEnding.TightFit] = [Hole],
            [ParcelEnding.BottomedOut] = [Pick],
            [ParcelEnding.Closed] = [Close],
            [ParcelEnding.HomeSweetHome] = [Flag],
            [ParcelEnding.Catpuccino] = [Cup],
            [ParcelEnding.FurReal] = [Comb],
            [ParcelEnding.Shipped] = [Yarn, Yarn, Yarn, Ladder, Arch, Pillar, Snip, Wake],
        };
    }
}
