using System.Collections.Generic;

namespace GameProject {
    /// <summary>One try at getting the truck out.</summary>
    public class Errand {
        public Errand(Solver<Fridge, Chore> solver) {
            _solver = solver;
        }

        public Fridge Fridge { get; private set; } = Fridge.New;
        public IReadOnlyList<Chore> Moves => _moves;
        /// <summary>The first move after which the good ending was out of reach. -1 if there isn't one.</summary>
        public int Fatal { get; private set; } = -1;
        public FridgeEnding? Ending => Fridge.End;

        public bool TryDo(Chore move) {
            if (!Fridge.TryDo(move, out Fridge next)) return false;

            Fridge = next;
            _moves.Add(move);
            if (Fatal < 0 && !_solver.CanWin(next)) Fatal = _moves.Count - 1;
            return true;
        }

        private readonly Solver<Fridge, Chore> _solver;
        private readonly List<Chore> _moves = [];
    }
}
