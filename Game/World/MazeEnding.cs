namespace GameProject {
    public enum MazeEnding {
        SheepThrills, Bottleneck, Fleeced, CropCircles, StrawMan, BullsEye, GiftShop, KnitWit, CuttingCorners, CloseShave, Shrunk, GrowthSpurt, CreamOfTheCrop,
    }

    public static class MazeEndings {
        public const int Count = 13;

        public static string Name(MazeEnding ending) => ending switch {
            MazeEnding.SheepThrills => "Sheep Thrills",
            MazeEnding.Bottleneck => "Bottleneck",
            MazeEnding.Fleeced => "Fleeced",
            MazeEnding.CropCircles => "Crop Circles",
            MazeEnding.StrawMan => "Straw Man",
            MazeEnding.BullsEye => "Bull's Eye",
            MazeEnding.GiftShop => "Gift Shop",
            MazeEnding.KnitWit => "Knit Wit",
            MazeEnding.CuttingCorners => "Cutting Corners",
            MazeEnding.CloseShave => "Close Shave",
            MazeEnding.Shrunk => "Shrunk",
            MazeEnding.GrowthSpurt => "Growth Spurt",
            _ => "Cream of the Crop",
        };

        /// <summary>A line about what went wrong. It hints at the fix without giving it away.</summary>
        public static string Line(MazeEnding ending) => ending switch {
            MazeEnding.SheepThrills => "The best way through was lunch.",
            MazeEnding.Bottleneck => "That's a lot of wool for a small hole.",
            MazeEnding.Fleeced => "The farmer saw the holes.",
            MazeEnding.CropCircles => "Someone liked it from up there.",
            MazeEnding.StrawMan => "He's been lost for longer than her.",
            MazeEnding.BullsEye => "That way was taken.",
            MazeEnding.GiftShop => "She bought another ticket.",
            MazeEnding.KnitWit => "She's too cozy to leave.",
            MazeEnding.CuttingCorners => "It's prettier. It's still a maze.",
            MazeEnding.CloseShave => "He looks great, and he's watching.",
            MazeEnding.Shrunk => "Wool does that in the wash.",
            MazeEnding.GrowthSpurt => "Now it's a harder maze.",
            _ => "She's in there somewhere.",
        };
    }
}
