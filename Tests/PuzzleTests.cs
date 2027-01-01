using System;
using System.Collections.Generic;
using System.Linq;
using GameProject;
using Xunit;

namespace Tests {
    /// <summary>What has to be true of every level with one good ending.</summary>
    public abstract class PuzzleTests<TPuzzle, TMove, TEnding> where TPuzzle : struct, IPuzzle<TPuzzle, TMove> where TEnding : struct, Enum {
        protected abstract TPuzzle Start { get; }
        protected abstract TEnding? End(TPuzzle puzzle);
        protected abstract TMove[] Good { get; }
        /// <summary>The last move of each one is the one that ends it.</summary>
        protected abstract Dictionary<TEnding, TMove[]> Runs { get; }
        protected abstract (string Name, string Line) Text(TEnding ending);
        /// <summary>Other ways that are just as short, when there are some.</summary>
        protected virtual TMove[][] Others => [];
        /// <summary>Out of 20000 tries.</summary>
        protected virtual int MostLucky => 20;

        protected Attempt<TPuzzle, TMove> Play(params TMove[] moves) {
            var run = new Attempt<TPuzzle, TMove>(_solver, Start);
            foreach (TMove move in moves) Assert.True(run.TryDo(move), $"{move} did nothing");
            return run;
        }

        [Fact]
        public void TheGoodEndingWorksAndIsTheShortest() {
            Attempt<TPuzzle, TMove> run = Play(Good);
            Assert.True(run.State.Won);
            Assert.Equal(-1, run.Fatal);
            Assert.Equal(Good.Length, _solver.Distance(Start));
        }

        [Fact]
        public void EveryShortestWayUsesTheSameMoves() {
            var found = new List<TMove[]>();
            void Walk(TPuzzle at, TMove[] done) {
                if (at.Won) found.Add(done);
                foreach (TMove move in TPuzzle.Moves) {
                    if (at.TryDo(move, out TPuzzle next) && _solver.CanWin(next, Good.Length - done.Length - 1)) Walk(next, [.. done, move]);
                }
            }
            Walk(Start, []);
            Assert.NotEmpty(found);
            Assert.All(found, way => Assert.Contains([Good, .. Others], known => known.Order().SequenceEqual(way.Order())));
        }

        [Fact]
        public void RandomMovesAlmostNeverMakeIt() {
            var random = new Random(1);
            int won = 0;
            for (int i = 0; i < 20000; i++) {
                TPuzzle at = Start;
                while (End(at) == null) {
                    if (at.TryDo(TPuzzle.Moves[random.Next(TPuzzle.Moves.Length)], out TPuzzle next)) at = next;
                }
                if (at.Won) won++;
            }
            Assert.InRange(won, 0, MostLucky);
        }

        [Fact]
        public void EveryStateIsSound() {
            var keys = new HashSet<ulong>();
            foreach (TPuzzle p in Reachable()) {
                Assert.True(keys.Add(p.Key()), "Two states share a key");
                Assert.Equal(End(p) == null, TPuzzle.Moves.Any(m => p.TryDo(m, out _)));
            }
        }

        [Fact]
        public void EveryEndingHasARunAndItsOwnText() {
            TEnding[] all = Enum.GetValues<TEnding>();
            Assert.Equal(all, Runs.Keys.Order());
            foreach (var (ending, moves) in Runs) {
                Attempt<TPuzzle, TMove> run = Play(moves);
                Assert.Equal(ending, End(run.State));
                Assert.Equal(run.State.Won, run.Fatal < 0);
            }
            Assert.Distinct(all.Select(e => Text(e).Name));
            Assert.Distinct(all.Select(e => Text(e).Line));
        }

        protected List<TPuzzle> Reachable() {
            var seen = new HashSet<TPuzzle> { Start };
            var all = new List<TPuzzle> { Start };
            for (int i = 0; i < all.Count; i++) {
                foreach (TMove move in TPuzzle.Moves) {
                    if (all[i].TryDo(move, out TPuzzle next) && seen.Add(next)) all.Add(next);
                }
            }
            return all;
        }

        protected readonly Solver<TPuzzle, TMove> _solver = new();
    }
}
