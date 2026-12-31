using System;
using System.Collections.Generic;

namespace GameProject {
    /// <summary>What can be done to the egg. The first one also picks what comes out of it.</summary>
    public enum Care { Warm, Water, Zap, Rock }

    /// <summary>One egg, from the nest to whatever it became. Each thing is done to it once, and every order leads somewhere else.</summary>
    public class Egg {
        public const int Length = 4;

        public IReadOnlyList<Care> Steps => _steps;
        public EggEnding? Ending => _steps.Count == Length ? EggEndings.After(_steps) : null;

        public bool CanUse(Care care) => !_steps.Contains(care);
        public bool TryDo(Care care) {
            if (!CanUse(care)) return false;

            _steps.Add(care);
            return true;
        }

        private readonly List<Care> _steps = [];
    }
}
