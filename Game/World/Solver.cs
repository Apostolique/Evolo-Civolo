using System.Collections.Generic;

namespace GameProject {
    /// <summary>Knows whether a level can still get to its good ending. The answers are kept, so asking again is free.</summary>
    public class Solver<TWorld, TMove> where TWorld : IPuzzle<TWorld, TMove> {
        public int Known => _distance.Count;

        public bool CanWin(TWorld world) => Distance(world) >= 0;
        /// <summary>Whether it can still make it in that many moves.</summary>
        public bool CanWin(TWorld world, int moves) => Distance(world) is >= 0 and int d && d <= moves;

        /// <summary>How many moves the good ending is away, or -1 when it's out of reach.</summary>
        public int Distance(TWorld world) {
            if (world.Won) return 0;
            if (_distance.TryGetValue(world.Key(), out int known)) return known;

            Explore(world);
            return _distance[world.Key()];
        }

        // Finds everything that can come after this one, then walks back from the good endings.
        private void Explore(TWorld start) {
            var index = new Dictionary<ulong, int> { [start.Key()] = 0 };
            var worlds = new List<TWorld> { start };
            var parents = new List<List<int>> { new() };
            var wins = new List<int>();

            for (int i = 0; i < worlds.Count; i++) {
                TWorld w = worlds[i];
                if (w.Won) {
                    wins.Add(i);
                    continue;
                }
                foreach (TMove move in TWorld.Moves) {
                    if (!w.TryDo(move, out TWorld next)) continue;
                    ulong key = next.Key();
                    if (!index.TryGetValue(key, out int j)) {
                        j = worlds.Count;
                        index[key] = j;
                        worlds.Add(next);
                        parents.Add([]);
                    }
                    parents[j].Add(i);
                }
            }

            foreach (ulong key in index.Keys) _distance[key] = -1;

            var queue = new Queue<int>();
            foreach (int i in wins) {
                _distance[worlds[i].Key()] = 0;
                queue.Enqueue(i);
            }
            while (queue.TryDequeue(out int i)) {
                int d = _distance[worlds[i].Key()];
                foreach (int p in parents[i]) {
                    ulong key = worlds[p].Key();
                    if (_distance[key] >= 0) continue;
                    _distance[key] = d + 1;
                    queue.Enqueue(p);
                }
            }
        }

        private readonly Dictionary<ulong, int> _distance = [];
    }

    /// <summary>The one for planets.</summary>
    public class Solver : Solver<World, Move> { }
}
