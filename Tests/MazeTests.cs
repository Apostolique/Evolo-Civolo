using System.Collections.Generic;
using GameProject;
using static GameProject.Turn;

namespace Tests {
    public class MazeTests : PuzzleTests<Maze, Turn, MazeEnding> {
        protected override Maze Start => Maze.New;
        protected override MazeEnding? End(Maze maze) => maze.End;
        protected override (string, string) Text(MazeEnding ending) => (MazeEndings.Name(ending), MazeEndings.Line(ending));
        protected override Turn[] Good => [Bite, Shear, Blind, Bite, Drink, Bite, Ride];
        protected override Dictionary<MazeEnding, Turn[]> Runs => new() {
            [MazeEnding.SheepThrills] = Good,
            [MazeEnding.Bottleneck] = [Bite, Bite],
            [MazeEnding.Fleeced] = [Shear, Blind, Bite, Bite, Drink, Bite],
            [MazeEnding.CropCircles] = [Shear, Blind, Bite, Shear, Blind, Bite, Shear, Blind, Drink],
            [MazeEnding.StrawMan] = [Scarecrow],
            [MazeEnding.BullsEye] = [Bull],
            [MazeEnding.GiftShop] = [Shop],
            [MazeEnding.KnitWit] = [Shear, Sweater],
            [MazeEnding.CuttingCorners] = [Trim],
            [MazeEnding.CloseShave] = [Haircut],
            [MazeEnding.Shrunk] = [Wash],
            [MazeEnding.GrowthSpurt] = [Water],
            [MazeEnding.CreamOfTheCrop] = [Mow],
        };
    }
}
