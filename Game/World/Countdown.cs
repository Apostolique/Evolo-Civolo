using System.Collections.Generic;

namespace GameProject {
    /// <summary>One try at getting the snail to the moon.</summary>
    public class Countdown {
        public Countdown(Solver<Bottle, Fiddle> solver) {
            _solver = solver;
        }

        public Bottle Bottle { get; private set; } = Bottle.New;
        public IReadOnlyList<Fiddle> Moves => _moves;
        /// <summary>The first move after which the good ending was out of reach. -1 if there isn't one.</summary>
        public int Fatal { get; private set; } = -1;
        public BottleEnding? Ending => Bottle.End;

        public bool TryDo(Fiddle move, out Bottle hit) {
            if (!Bottle.TryDo(move, out hit, out Bottle next)) return false;

            Bottle = next;
            _moves.Add(move);
            if (Fatal < 0 && !_solver.CanWin(next)) Fatal = _moves.Count - 1;
            return true;
        }

        private readonly Solver<Bottle, Fiddle> _solver;
        private readonly List<Fiddle> _moves = [];
    }
}
