using System;

namespace GameProject {
    public enum Undo { Foam, Dad, Cake, Vase, Balloon, Toss, Pack, Lid, Clock }
    public enum CatSpot { Shelf, Stool, Box }

    /// <summary>
    /// A birthday party that already went wrong, played backward. A clown jumped out of the present and popped the balloon,
    /// which scared the cat, who dropped the vase, which made the dad slip, who threw the cake at the ceiling, which grandma
    /// put out. Something that's undone before what came after it makes a mess of its own.
    /// </summary>
    public readonly record struct Party : IPuzzle<Party, Undo> {
        public bool FoamIsGone { get; init; }
        public bool DadIsUp { get; init; }
        public bool CakeIsDown { get; init; }
        public bool VaseIsFixed { get; init; }
        public bool BalloonIsFixed { get; init; }
        public bool ClownIsGone { get; init; }
        public CatSpot Cat { get; init; }
        public PartyEnding? End { get; init; }

        public static Party New => default;
        public static Undo[] Moves { get; } = Enum.GetValues<Undo>();

        public bool Won => End == PartyEnding.Surprise;
        private bool IsFixed => FoamIsGone && DadIsUp && CakeIsDown && VaseIsFixed && BalloonIsFixed;

        public bool CanUse(Undo move) => move switch {
            Undo.Foam => !FoamIsGone,
            Undo.Dad => !DadIsUp,
            Undo.Cake => !CakeIsDown,
            Undo.Vase => !VaseIsFixed,
            Undo.Balloon => !BalloonIsFixed,
            Undo.Toss => !ClownIsGone,
            Undo.Pack => Cat != CatSpot.Box,
            _ => true,
        };

        public bool TryDo(Undo move, out Party next) {
            next = this;
            if (End != null || !CanUse(move)) return false;
            next = Apply(move);
            return true;
        }

        private Party Apply(Undo move) => move switch {
            Undo.Foam => this with { FoamIsGone = true },
            Undo.Dad => FoamIsGone ? this with { DadIsUp = true } : Ends(PartyEnding.SlipperySlope),
            Undo.Cake => (this with { CakeIsDown = true }).Checked(!FoamIsGone ? PartyEnding.WhippedCream : !DadIsUp ? PartyEnding.InYourFace : null),
            Undo.Vase => (this with { VaseIsFixed = true }).Checked(!DadIsUp ? PartyEnding.DadJar : !CakeIsDown ? PartyEnding.UpsideDownCake : Cat != CatSpot.Shelf ? PartyEnding.NobodyDidIt : null),
            Undo.Balloon when ClownIsGone => (this with { BalloonIsFixed = true }).Ends(PartyEnding.FlewOff),
            Undo.Balloon => this with { BalloonIsFixed = true, Cat = CatSpot.Stool },
            Undo.Toss => this with { ClownIsGone = true },
            Undo.Pack => (this with { Cat = CatSpot.Box }).Checked(ClownIsGone ? null : PartyEnding.BoxingMatch),
            Undo.Lid when !IsFixed => Ends(PartyEnding.WrapParty),
            // It all happens again.
            Undo.Lid when !ClownIsGone => New.Ends(PartyEnding.DejaVu),
            Undo.Lid => Ends(Cat == CatSpot.Box ? PartyEnding.Surprise : PartyEnding.EmptyBox),
            _ => Ends(PartyEnding.BabySteps),
        };
        private Party Checked(PartyEnding? ending) => this with { End = ending };
        private Party Ends(PartyEnding ending) => this with { End = ending };

        public ulong Key() {
            ulong k = (ulong)((End is PartyEnding e ? (int)e + 1 : 0) * 3 + (int)Cat);
            foreach (bool b in (ReadOnlySpan<bool>)[FoamIsGone, DadIsUp, CakeIsDown, VaseIsFixed, BalloonIsFixed, ClownIsGone]) k = k * 2 + (b ? 1u : 0u);
            return k;
        }
    }
}
