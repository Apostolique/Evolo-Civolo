using System.Collections.Generic;

namespace GameProject {
    /// <summary>One run, from bare rock to whatever it turned into.</summary>
    public class Story {
        /// <summary>A lost planet keeps going for a few ages before it's called.</summary>
        public const int Mercy = 3;

        public Story(Solver solver) {
            _solver = solver;
        }

        public World World { get; private set; } = World.New;
        public IReadOnlyList<Move> Moves => _moves;
        /// <summary>The move that put the good ending out of reach, or -1.</summary>
        public int Fatal { get; private set; } = -1;
        public Ending? Ending { get; private set; }

        public bool TryDo(Move move, out World hit) {
            World before = World;
            if (!before.TryDo(move, out hit, out World next)) return false;

            World = next;
            _moves.Add(move);
            _buried |= before.Town > Town.None && next.Ground == Ground.Lava;
            if (Fatal < 0 && !_solver.CanWin(next)) Fatal = _moves.Count - 1;

            bool called = Fatal >= 0 && (_moves.Count - 1 - Fatal >= Mercy || !HasMoves(next));
            if (next.Won || called) Ending = Endings.Of(next, _buried);
            return true;
        }

        public static bool HasMoves(World world) {
            foreach (Move move in World.Moves) {
                if (world.TryDo(move, out _)) return true;
            }
            return false;
        }

        private readonly Solver _solver;
        private readonly List<Move> _moves = [];
        private bool _buried;
    }
}
