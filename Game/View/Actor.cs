using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>Someone who can walk around. Y goes up.</summary>
    public class Actor {
        public Vector2 At;
        public readonly Queue<Vector2> Path = new();
        public float Speed;
        /// <summary>1 when they're scared.</summary>
        public float Fright;
        public bool Left, Shown;

        public bool Moving => Path.Count > 0;

        public void Update(float dt) {
            float left = Speed * dt;
            while (left > 0f && Path.TryPeek(out Vector2 to)) {
                Vector2 way = to - At;
                float d = way.Length();
                if (MathF.Abs(way.X) > 1f) Left = way.X < 0f;
                if (d > left) {
                    At += way / d * left;
                    break;
                }
                At = to;
                left -= d;
                Path.Dequeue();
            }
        }
        /// <summary>Leaves whatever it was doing to stand there.</summary>
        public void Put(Vector2 at, bool shown) {
            Path.Clear();
            At = at;
            Shown = shown;
            Fright = 0f;
            Left = false;
        }
        /// <summary>Goes straight there, and returns how long it takes.</summary>
        public float Go(float speed, params ReadOnlySpan<Vector2> path) {
            Path.Clear();
            Speed = speed;
            float length = 0f;
            Vector2 at = At;
            foreach (Vector2 to in path) {
                length += Vector2.Distance(at, to);
                Path.Enqueue(to);
                at = to;
            }
            return length / speed;
        }
    }
}
