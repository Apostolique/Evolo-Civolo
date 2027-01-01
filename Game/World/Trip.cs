using System.Collections.Generic;

namespace GameProject {
    /// <summary>One try at landing the plane, from a sleeping captain to whatever happened.</summary>
    public class Trip {
        public Trip(Solver<Flight, Stunt> solver) {
            _solver = solver;
        }

        public Flight Flight { get; private set; } = Flight.New;
        public IReadOnlyList<Stunt> Moves => _moves;
        /// <summary>The first move after which the good ending was out of reach. -1 if there isn't one.</summary>
        public int Fatal { get; private set; } = -1;
        public FlightEnding? Ending => Flight.End;

        public bool TryDo(Stunt move, out Flight hit) {
            if (!Flight.TryDo(move, out hit, out Flight next)) return false;

            Flight = next;
            _moves.Add(move);
            if (Fatal < 0 && !_solver.CanWin(next)) Fatal = _moves.Count - 1;
            return true;
        }

        private readonly Solver<Flight, Stunt> _solver;
        private readonly List<Stunt> _moves = [];
    }
}
