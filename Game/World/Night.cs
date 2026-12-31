using System.Collections.Generic;

namespace GameProject {
    /// <summary>One try at emptying the house, from the evening to whatever happened.</summary>
    public class Night {
        /// <summary>How many hours there are until the sun comes up. The good ending takes 8.</summary>
        public const int Length = 12;

        public Night(Solver<House, Prank> solver) {
            _solver = solver;
        }

        public House House { get; private set; } = House.New;
        public IReadOnlyList<Prank> Moves => _moves;
        /// <summary>The first move after which the good ending was out of reach, or too far for the hours that were left. -1 if there isn't one.</summary>
        public int Fatal { get; private set; } = -1;
        public HouseEnding? Ending { get; private set; }

        public bool TryDo(Prank move, out House hit) {
            hit = House;
            if (Ending != null || !House.TryDo(move, out hit, out House next)) return false;

            House = next;
            _moves.Add(move);
            if (Fatal < 0 && !_solver.CanWin(next, Length - _moves.Count)) Fatal = _moves.Count - 1;
            // When it's only too late, it goes on until the morning.
            if (_moves.Count == Length || next.Won || !_solver.CanWin(next)) Ending = HouseEndings.Of(next);
            return true;
        }

        /// <summary>Lets the kid finish going up to the attic. It doesn't count as a move and the ending stays the same.</summary>
        public bool GoOn(out House hit) {
            hit = House;
            if (Ending != HouseEnding.Friends || House.Ghost != Ghost.Awake || !House.TryDo(new Prank(Trick.None, Room.Attic), out hit, out House next)) return false;

            House = next;
            return true;
        }

        private readonly Solver<House, Prank> _solver;
        private readonly List<Prank> _moves = [];
    }
}
