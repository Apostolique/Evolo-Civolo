using System.Collections.Generic;

namespace GameProject {
    /// <summary>One try at a puzzle, with the moves that led to where it is.</summary>
    public class Attempt<TPuzzle, TMove> where TPuzzle : struct, IPuzzle<TPuzzle, TMove> {
        public Attempt(Solver<TPuzzle, TMove> solver, TPuzzle start) {
            _solver = solver;
            State = start;
        }

        public TPuzzle State { get; private set; }
        public IReadOnlyList<TMove> Moves => _moves;
        /// <summary>The first move after which the good ending was out of reach. -1 if there isn't one.</summary>
        public int Fatal { get; private set; } = -1;

        public bool TryDo(TMove move) {
            if (!State.TryDo(move, out TPuzzle next)) return false;

            State = next;
            _moves.Add(move);
            if (Fatal < 0 && !_solver.CanWin(next)) Fatal = _moves.Count - 1;
            return true;
        }

        private readonly Solver<TPuzzle, TMove> _solver;
        private readonly List<TMove> _moves = [];
    }
}
