namespace GameProject {
    public enum PortraitEnding {
        PicturePerfect, NapShot, PhotoBawl, TailEnd, TongueTied, LookAway, JumpScare, CutTheCheese, Teething, Selfie, Underexposed,
    }

    public static class PortraitEndings {
        public const int Count = 11;

        public static string Name(PortraitEnding ending) => ending switch {
            PortraitEnding.PicturePerfect => "Picture Perfect",
            PortraitEnding.NapShot => "Nap Shot",
            PortraitEnding.PhotoBawl => "Photo Bawl",
            PortraitEnding.TailEnd => "Tail End",
            PortraitEnding.TongueTied => "Tongue Tied",
            PortraitEnding.LookAway => "Look Away",
            PortraitEnding.JumpScare => "Jump Scare",
            PortraitEnding.CutTheCheese => "Cut the Cheese",
            PortraitEnding.Teething => "Teething",
            PortraitEnding.Selfie => "Selfie",
            _ => "Underexposed",
        };

        /// <summary>A line about what went wrong. It hints at the fix without giving it away.</summary>
        public static string Line(PortraitEnding ending) => ending switch {
            PortraitEnding.PicturePerfect => "That one goes over the fireplace.",
            PortraitEnding.NapShot => "Grandpa slept through it.",
            PortraitEnding.PhotoBawl => "The baby didn't feel like it.",
            PortraitEnding.TailEnd => "The dog had somewhere to be.",
            PortraitEnding.TongueTied => "There's one in every family.",
            PortraitEnding.LookAway => "Nobody looked at the camera.",
            PortraitEnding.JumpScare => "The mouse doesn't like the horn.",
            PortraitEnding.CutTheCheese => "Dogs shouldn't have cheese.",
            PortraitEnding.Teething => "First tooth, first bone.",
            PortraitEnding.Selfie => "The camera was the wrong way around.",
            _ => "They're all in there. It's just dark.",
        };
    }
}
