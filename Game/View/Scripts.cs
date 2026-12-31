using System;
using System.Collections.Generic;

namespace GameProject {
    /// <summary>Plays scripts side by side. Each one gives back how many seconds to wait before it goes on.</summary>
    public class Scripts {
        /// <summary>Give this back to wait until every other script is done.</summary>
        public const float Others = -1f;

        public bool Any => _scripts.Count > 0;

        public void Run(IEnumerable<float> script) => _scripts.Add(new Script { Steps = script.GetEnumerator() });
        public void Clear() => _scripts.Clear();

        public void Update(float dt) {
            for (int i = 0; i < _scripts.Count; i++) {
                Script script = _scripts[i];
                script.Wait -= dt;
                while (script.Wait <= 0f && !(script.WaitsForOthers && _scripts.Count > 1)) {
                    script.WaitsForOthers = false;
                    if (!script.Steps.MoveNext()) {
                        _scripts.Remove(script);
                        i--;
                        break;
                    }
                    script.WaitsForOthers = script.Steps.Current == Others;
                    script.Wait = MathF.Max(0f, script.Wait) + MathF.Max(0f, script.Steps.Current);
                }
            }
        }

        private class Script {
            public IEnumerator<float> Steps;
            public float Wait;
            public bool WaitsForOthers;
        }

        private readonly List<Script> _scripts = [];
    }
}
