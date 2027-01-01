using System.Collections.Generic;
using GameProject;
using Xunit;
using static GameProject.Primp;

namespace Tests {
    public class VanityTests : PuzzleTests<Vanity, Primp, VanityEnding> {
        protected override Vanity Start => Vanity.New;
        protected override VanityEnding? End(Vanity vanity) => vanity.End;
        protected override (string, string) Text(VanityEnding ending) => (VanityEndings.Name(ending), VanityEndings.Line(ending));
        protected override Primp[] Good => [Candle, Shoe, Perfume, Take, Back, Wear, Cover, Leave];
        protected override Dictionary<VanityEnding, Primp[]> Runs => new() {
            [VanityEnding.BelleOfTheBall] = Good,
            [VanityEnding.DoubleDate] = [Candle, Shoe, Perfume, Take, Back, Wear, Leave],
            [VanityEnding.HopToIt] = [Leave],
            [VanityEnding.Footloose] = [Shoe, Leave],
            [VanityEnding.LookingGlass] = [Candle, Shoe, Perfume, Back, Take],
            [VanityEnding.FairTrade] = [Candle, Shoe, Perfume, Take, Wear],
            [VanityEnding.BlessYou] = [Candle, Perfume, Perfume],
            [VanityEnding.FootDown] = [Candle, Shoe, Perfume, Take, Back, Wear, Perfume],
            [VanityEnding.FashionablyLate] = [Shoe, Back, Shoe, Back, Shoe, Back, Shoe, Back, Shoe, Back, Shoe, Back],
            [VanityEnding.SelfLove] = [Candle, Kiss],
            [VanityEnding.HotDate] = [Candle, Burn],
        };
    }
}
