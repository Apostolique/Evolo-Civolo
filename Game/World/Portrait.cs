using System;

namespace GameProject {
    public enum Pose { Honk, Rattle, Bone, Cheese, Tickle, Snap, Selfie, CheeseDog, BoneBaby }

    /// <summary>
    /// A family photo. Everyone has their own problem, and nothing that fixes one of them lasts. They only look at the camera
    /// while there's a mouse on it.
    /// </summary>
    public readonly record struct Portrait : IPuzzle<Portrait, Pose> {
        /// <summary>How many moves there are before it's too dark.</summary>
        public const int Length = 9;
        /// <summary>How many moves everything lasts.</summary>
        public const int Awake = 5, Meal = 4, Visit = 4;

        public int Time { get; init; }
        /// <summary>How much longer grandpa stays awake.</summary>
        public int Wake { get; init; }
        /// <summary>The baby holds the rattle, so there's no crying.</summary>
        public bool HasRattle { get; init; }
        /// <summary>How much longer the dog has something to chew on.</summary>
        public int Chew { get; init; }
        /// <summary>How much longer the mouse stays on the camera.</summary>
        public int Mouse { get; init; }
        /// <summary>The kid just got tickled, and that's the only time the tongue stays in.</summary>
        public bool IsLaughing { get; init; }
        public PortraitEnding? End { get; init; }

        public static Portrait New => default;
        public static Pose[] Moves { get; } = Enum.GetValues<Pose>();

        public bool Won => End == PortraitEnding.PicturePerfect;

        public bool CanUse(Pose move) => move switch {
            Pose.Rattle => !HasRattle,
            Pose.Bone or Pose.BoneBaby => Chew == 0,
            Pose.Cheese or Pose.CheeseDog => Mouse == 0,
            _ => true,
        };

        public bool TryDo(Pose move, out Portrait next) {
            next = this;
            if (End != null || !CanUse(move)) return false;

            next = (this with {
                Time = Time + 1, Wake = Math.Max(0, Wake - 1), Chew = Math.Max(0, Chew - 1), Mouse = Math.Max(0, Mouse - 1), IsLaughing = false,
            }).Apply(move, this);
            if (next.End == null && next.Time == Length) next = next with { End = PortraitEnding.Underexposed };
            return true;
        }

        private Portrait Apply(Pose move, Portrait was) => move switch {
            Pose.Honk => was.Mouse > 0 ? this with { End = PortraitEnding.JumpScare } : this with { Wake = Awake, HasRattle = false },
            Pose.Rattle => this with { HasRattle = true },
            Pose.Bone => this with { Chew = Meal },
            Pose.Cheese => this with { Mouse = Visit },
            Pose.Tickle => this with { IsLaughing = true },
            // Everyone stays the way they were in the photo.
            Pose.Snap => was with {
                Time = Time,
                End = was.Wake == 0 ? PortraitEnding.NapShot
                    : !was.HasRattle ? PortraitEnding.PhotoBawl
                    : was.Chew == 0 ? PortraitEnding.TailEnd
                    : !was.IsLaughing ? PortraitEnding.TongueTied
                    : was.Mouse == 0 ? PortraitEnding.LookAway : PortraitEnding.PicturePerfect,
            },
            Pose.Selfie => this with { End = PortraitEnding.Selfie },
            Pose.CheeseDog => this with { End = PortraitEnding.CutTheCheese },
            _ => this with { End = PortraitEnding.Teething },
        };

        public ulong Key() {
            ulong k = (ulong)(Time * (PortraitEndings.Count + 1) + (End is PortraitEnding e ? (int)e + 1 : 0));
            foreach (int part in (ReadOnlySpan<int>)[Wake, Chew, Mouse]) k = k * 8 + (ulong)part;
            return k * 4 + (HasRattle ? 1u : 0u) + (IsLaughing ? 2u : 0u);
        }
    }
}
