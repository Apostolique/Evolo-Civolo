using System.Collections.Generic;

namespace GameProject {
    /// <summary>One run, from bare rock to whatever it turned into.</summary>
    public class Story {
        /// <summary>How many more moves a lost planet gets to turn into something when nothing has happened on it yet.</summary>
        public const int Mercy = 3;
        /// <summary>The most moves in a run. The good ending takes 14.</summary>
        public const int Length = 20;

        public Story(Solver solver) {
            _solver = solver;
        }

        public World World { get; private set; } = World.New;
        public IReadOnlyList<Move> Moves => _moves;
        /// <summary>The first move after which the good ending was out of reach, or too far for the moves that were left. -1 if there isn't one.</summary>
        public int Fatal { get; private set; } = -1;
        public Ending? Ending { get; private set; }

        public bool TryDo(Move move, out World hit) {
            World before = World;
            hit = before;
            if (Ending != null || !before.TryDo(move, out hit, out World next)) return false;

            World = next;
            _moves.Add(move);
            _buried |= before.Town > Town.None && next.Ground == Ground.Lava;
            if (Fatal < 0 && !_solver.CanWin(next, Length - _moves.Count)) Fatal = _moves.Count - 1;

            Ending ending = Endings.Of(next, _buried);
            bool lost = Fatal >= 0 && (ending != GameProject.Ending.LonelyRock || _moves.Count - 1 - Fatal >= Mercy);
            if (next.Won || lost || _moves.Count == Length) Ending = ending;
            return true;
        }

        /// <summary>What the planet still does by itself after a bad ending, if anything.</summary>
        public Move? Next => Ending switch {
            GameProject.Ending.Pressure when World.Boulder == Boulder.Cork && World.Magma > 0 => new Move(Power.Erupt, Site.Volcano),
            GameProject.Ending.DinoWorld when World.Folk == Folk.Dino => new Move(Power.None, Site.Plain),
            GameProject.Ending.SmallTown when World.Town == Town.Village && World.Lake == 0 && !World.Stormy => new Move(Power.Sun, Site.Plain),
            _ => null,
        };

        /// <summary>Lets the planet do its next thing. It doesn't count as a move and the ending stays the same.</summary>
        public bool GoOn(out Move move, out World hit) {
            move = Next ?? default;
            hit = World;
            if (Next == null || !World.TryDo(move, out hit, out World next)) return false;

            World = next;
            return true;
        }

        private readonly Solver _solver;
        private readonly List<Move> _moves = [];
        private bool _buried;
    }
}
