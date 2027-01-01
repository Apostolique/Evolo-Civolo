using System;

namespace GameProject {
    public enum Turn { Bite, Drink, Shear, Blind, Ride, Scarecrow, Bull, Shop, Sweater, Trim, Haircut, Wash, Water, Mow }

    /// <summary>
    /// A corn maze without a way out. A sheep can eat one, but it gets rounder with every wall and it's thirsty after two.
    /// The farmer finds the holes after a while, unless there's wool over his eyes, and that doesn't stay on for long.
    /// </summary>
    public readonly record struct Maze : IPuzzle<Maze, Turn> {
        /// <summary>How many moves there are before the night.</summary>
        public const int Length = 9;
        /// <summary>How many walls there are between the sheep and the middle.</summary>
        public const int Walls = 3;
        /// <summary>How round the sheep can get before it's stuck.</summary>
        public const int Round = 4;
        /// <summary>How long the farmer takes to notice, and how long the wool stays on.</summary>
        public const int Patience = 3, Wool = 4;

        public int Time { get; init; }
        public int Holes { get; init; }
        /// <summary>How much wool the sheep has on. It grows when it eats.</summary>
        public int Less { get; init; }
        public bool HasDrunk { get; init; }
        /// <summary>There's a ball of wool on the grass.</summary>
        public bool HasWool { get; init; }
        /// <summary>How much longer the farmer can't see.</summary>
        public int Blind { get; init; }
        public int Doubt { get; init; }
        public MazeEnding? End { get; init; }

        public static Maze New => default;
        public static Turn[] Moves { get; } = Enum.GetValues<Turn>();

        public bool Won => End == MazeEnding.SheepThrills;
        public int Fluff => 2 + Holes - Less;
        public bool IsThirsty => Holes == Walls - 1 && !HasDrunk;

        public bool CanUse(Turn move) => move switch {
            Turn.Bite => Holes < Walls && !IsThirsty,
            Turn.Drink => IsThirsty,
            Turn.Ride => Holes == Walls,
            Turn.Shear => Fluff > 0 && !HasWool,
            Turn.Blind or Turn.Sweater => HasWool,
            _ => true,
        };

        public bool TryDo(Turn move, out Maze next) {
            next = this;
            if (End != null || !CanUse(move)) return false;

            next = (this with { Time = Time + 1, Blind = Math.Max(0, Blind - 1) }).Apply(move);
            if (next.End != null) return true;

            bool slips = Blind == 1 && next.Blind == 0;
            next = next with { Doubt = next.Holes == 0 || next.Blind > 0 ? 0 : slips ? Patience : next.Doubt + 1 };
            next = next with {
                End = next.Fluff >= Round ? MazeEnding.Bottleneck
                    : next.Doubt >= Patience ? MazeEnding.Fleeced
                    : next.Time == Length ? MazeEnding.CropCircles : null,
            };
            return true;
        }

        private Maze Apply(Turn move) => move switch {
            Turn.Bite => this with { Holes = Holes + 1 },
            Turn.Drink => this with { HasDrunk = true },
            Turn.Shear => this with { Less = Less + Fluff, HasWool = true },
            Turn.Blind => this with { HasWool = false, Blind = Wool },
            Turn.Ride => this with { End = MazeEnding.SheepThrills },
            Turn.Scarecrow => this with { End = MazeEnding.StrawMan },
            Turn.Bull => this with { End = MazeEnding.BullsEye },
            Turn.Shop => this with { End = MazeEnding.GiftShop },
            Turn.Sweater => this with { HasWool = false, End = MazeEnding.KnitWit },
            Turn.Trim => this with { End = MazeEnding.CuttingCorners },
            Turn.Haircut => this with { End = MazeEnding.CloseShave },
            Turn.Wash => this with { End = MazeEnding.Shrunk },
            Turn.Water => this with { End = MazeEnding.GrowthSpurt },
            _ => this with { End = MazeEnding.CreamOfTheCrop },
        };

        public ulong Key() {
            ulong k = (ulong)(Time * (MazeEndings.Count + 1) + (End is MazeEnding e ? (int)e + 1 : 0));
            foreach (int part in (ReadOnlySpan<int>)[Holes, Less, Blind, Doubt]) k = k * 6 + (ulong)part;
            return k * 4 + (HasWool ? 1u : 0u) + (HasDrunk ? 2u : 0u);
        }
    }
}
