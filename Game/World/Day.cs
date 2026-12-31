using System.Collections.Generic;

namespace GameProject {
    /// <summary>One try at leaving the island, from low tide to whatever happened.</summary>
    public class Day {
        public Day(Solver<Island, Nudge> solver) {
            _solver = solver;
        }

        public Island Island { get; private set; } = Island.New;
        public IReadOnlyList<Nudge> Moves => _moves;
        /// <summary>The first move after which the good ending was out of reach. -1 if there isn't one.</summary>
        public int Fatal { get; private set; } = -1;
        public IslandEnding? Ending => Island.End;

        public bool TryDo(Nudge move, out Island hit) {
            if (!Island.TryDo(move, out hit, out Island next)) return false;

            Island = next;
            _moves.Add(move);
            if (Fatal < 0 && !_solver.CanWin(next)) Fatal = _moves.Count - 1;
            return true;
        }

        private readonly Solver<Island, Nudge> _solver;
        private readonly List<Nudge> _moves = [];
    }
}
