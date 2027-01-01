using System.Collections.Generic;
using GameProject;
using static GameProject.Pose;

namespace Tests {
    public class PortraitTests : PuzzleTests<Portrait, Pose, PortraitEnding> {
        protected override Portrait Start => Portrait.New;
        protected override PortraitEnding? End(Portrait portrait) => portrait.End;
        protected override (string, string) Text(PortraitEnding ending) => (PortraitEndings.Name(ending), PortraitEndings.Line(ending));
        protected override Pose[] Good => [Honk, Rattle, Bone, Cheese, Tickle, Snap];
        protected override Dictionary<PortraitEnding, Pose[]> Runs => new() {
            [PortraitEnding.PicturePerfect] = Good,
            [PortraitEnding.NapShot] = [Snap],
            [PortraitEnding.PhotoBawl] = [Honk, Snap],
            [PortraitEnding.TailEnd] = [Honk, Rattle, Snap],
            [PortraitEnding.TongueTied] = [Honk, Rattle, Bone, Snap],
            [PortraitEnding.LookAway] = [Honk, Rattle, Bone, Tickle, Snap],
            [PortraitEnding.JumpScare] = [Cheese, Honk],
            [PortraitEnding.CutTheCheese] = [CheeseDog],
            [PortraitEnding.Teething] = [BoneBaby],
            [PortraitEnding.Selfie] = [Selfie],
            [PortraitEnding.Underexposed] = [Honk, Rattle, Bone, Tickle, Tickle, Honk, Rattle, Cheese, Bone],
        };
    }
}
