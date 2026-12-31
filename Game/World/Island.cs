namespace GameProject {
    public enum Tool { Tree, Coconut, Bottle, Shorts, Barrel, Cloud }
    public enum Spot { Hill, Sky, Castaway, Fire, Crab, Raft, Sea }
    public enum Castaway { Asleep, Hungry, Fed }

    /// <summary>One thing the player did. The spot only matters for the things that can be brought somewhere.</summary>
    public readonly record struct Nudge(Tool Tool, Spot Spot);

    /// <summary>
    /// A small island with someone stuck on it. The water comes up a bit with every move. It brings things in, it
    /// puts out the fire, it lifts the raft, and in the end there's no island left.
    /// </summary>
    public readonly record struct Island : IPuzzle<Island, Nudge> {
        /// <summary>When the water gets to the top. The good ending takes 8 moves.</summary>
        public const int Length = 12;
        private const int _shorts = 2, _shark = 6, _raft = 7;

        public int Tide { get; init; }
        public Castaway Castaway { get; init; }
        /// <summary>How many coconuts are still in the tree.</summary>
        public int Coconuts { get; init; }
        /// <summary>How many are on the ground.</summary>
        public int Loose { get; init; }
        /// <summary>Whether the crab lives in the bottle. Until then the bottle is in the sand.</summary>
        public bool CrabIsHome { get; init; }
        /// <summary>Whether it's tied to the raft.</summary>
        public bool Barrel { get; init; }
        /// <summary>Whether the shorts are up on the raft.</summary>
        public bool Sail { get; init; }
        public bool SharkIsFull { get; init; }
        /// <summary>Set as soon as something happened that there's no way back from.</summary>
        public IslandEnding? End { get; init; }

        public static Island New => new() { Coconuts = 2 };
        public static Nudge[] Moves => _moves;

        public bool Won => End == IslandEnding.BonVoyage;
        public bool FireIsLit => Tide < _raft;
        public bool Afloat => Tide >= _raft;
        public bool ShortsAreHere => Tide >= _shorts && !Sail;
        public bool SharkIsHere => Tide >= _shark && !SharkIsFull;
        /// <summary>Nobody leaves on an empty stomach.</summary>
        public bool Aboard => Barrel && Sail && Castaway == Castaway.Fed;

        public bool TryDo(Nudge move, out Island next) => TryDo(move, out _, out next);

        /// <summary>Does the move. Also gives the island right after it, before the water comes up and anyone reacts.</summary>
        public bool TryDo(Nudge move, out Island hit, out Island next) {
            hit = this;
            next = this;
            if (End != null || !CanUse(move)) return false;

            hit = Apply(move);
            next = hit.Wait(this);
            return true;
        }

        /// <summary>Whether the thing you'd grab is there.</summary>
        public bool CanUse(Tool tool) => tool switch {
            Tool.Coconut => Loose > 0,
            Tool.Bottle => !CrabIsHome,
            Tool.Shorts => ShortsAreHere,
            Tool.Barrel => !Barrel,
            _ => true,
        };
        public bool CanUse(Nudge move) => CanUse(move.Tool) && move.Spot switch {
            Spot.Fire => FireIsLit,
            _ => true,
        };

        public ulong Key() {
            ulong k = 0;
            void Add(int value, int size) => k = k * (ulong)size + (ulong)value;
            Add(Tide, Length + 1); Add((int)Castaway, 3); Add(Coconuts, 3); Add(Loose, 3); Add(End is IslandEnding e ? (int)e + 1 : 0, IslandEndings.Count + 1);
            Add(CrabIsHome ? 1 : 0, 2); Add(Barrel ? 1 : 0, 2); Add(Sail ? 1 : 0, 2); Add(SharkIsFull ? 1 : 0, 2);
            return k;
        }

        private Island Apply(Nudge move) => move switch {
            { Tool: Tool.Tree } => Coconuts == 0 ? this : this with {
                Coconuts = Coconuts - 1,
                Loose = Loose + 1,
                // Right on the head.
                Castaway = Castaway == Castaway.Asleep ? Castaway.Hungry : Castaway,
            },
            { Tool: Tool.Barrel } => this with { Barrel = true, End = Castaway == Castaway.Asleep ? IslandEnding.SpeedBump : null },
            { Tool: Tool.Cloud } => Blow(),
            { Spot: Spot.Fire } => this with { End = IslandEnding.Barbecue },

            { Tool: Tool.Bottle, Spot: Spot.Castaway } => this with { End = IslandEnding.Siesta },
            { Tool: Tool.Bottle, Spot: Spot.Crab } => this with { CrabIsHome = true },
            { Tool: Tool.Bottle } => this with { End = IslandEnding.PenPal },

            { Tool: Tool.Shorts, Spot: Spot.Raft } => this with { Sail = true },
            { Tool: Tool.Shorts } => this with { End = IslandEnding.NiceShorts },

            { Tool: Tool.Coconut, Spot: Spot.Crab } => Crack(),
            { Tool: Tool.Coconut, Spot: Spot.Castaway } => Castaway == Castaway.Fed ? this with { End = IslandEnding.NewFriend } : this,
            // The waves bring it right back, unless something eats it first.
            { Tool: Tool.Coconut, Spot: Spot.Sea } => SharkIsHere ? this with { Loose = Loose - 1, SharkIsFull = true } : this,
            _ => this,
        };

        /// <summary>The crab is the only one who can open a coconut, and it can't reach from inside the bottle.</summary>
        private Island Crack() {
            if (CrabIsHome) return this;
            Island next = this with { Loose = Loose - 1 };
            return Castaway == Castaway.Fed ? next with { End = IslandEnding.Siesta } : next with { Castaway = Castaway.Fed };
        }

        private Island Blow() {
            if (FireIsLit) return this with { End = IslandEnding.Barbecue };
            if (!Aboard) return this;
            return this with { End = SharkIsHere ? IslandEnding.FastFood : IslandEnding.BonVoyage };
        }

        private Island Wait(Island before) {
            if (End != null) return this;

            Island next = this with { Tide = Tide + 1 };
            return next with { End = next.WhatNow(before) };
        }
        private IslandEnding? WhatNow(Island before) {
            // It can't leave a rope alone.
            if (!CrabIsHome && (Barrel || Sail)) return IslandEnding.LooseEnds;
            if (CrabIsHome && Castaway != Castaway.Fed) return IslandEnding.ToughNut;
            // One that's been there for a while starts to look like someone.
            if (before.Castaway == Castaway.Fed && before.Loose > 0 && Loose > 0) return IslandEnding.NewFriend;
            if (Afloat && !Barrel) return IslandEnding.JustADoor;
            if (Tide > _raft && !Sail && SharkIsHere) return IslandEnding.NiceShorts;
            if (Tide >= Length) return IslandEnding.Atlantis;
            return null;
        }

        private static readonly Nudge[] _moves = [
            new(Tool.Tree, Spot.Hill), new(Tool.Barrel, Spot.Hill), new(Tool.Cloud, Spot.Sky),
            new(Tool.Coconut, Spot.Castaway), new(Tool.Coconut, Spot.Fire), new(Tool.Coconut, Spot.Crab), new(Tool.Coconut, Spot.Sea),
            new(Tool.Bottle, Spot.Castaway), new(Tool.Bottle, Spot.Fire), new(Tool.Bottle, Spot.Crab), new(Tool.Bottle, Spot.Sea),
            new(Tool.Shorts, Spot.Castaway), new(Tool.Shorts, Spot.Fire), new(Tool.Shorts, Spot.Raft),
        ];
    }
}
