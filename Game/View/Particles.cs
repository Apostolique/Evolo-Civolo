using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    public class Particles {
        public bool Any => _count > 0;

        public static float Range(float a, float b) => a + (b - a) * Random.Shared.NextSingle();

        public void Add(Vector2 position, Vector2 velocity, float life, float size, Color color, float gravity = 0f, float drag = 0f, float grow = 0f, bool streak = false) {
            if (_count == _all.Length) return;
            _all[_count++] = new Particle {
                Position = position, Velocity = velocity, Life = life, Total = life, Size = size,
                Color = color, Gravity = gravity, Drag = drag, Grow = grow, Streak = streak,
            };
        }
        public void Burst(Vector2 position, int count, float speed, float life, float size, Color color, float gravity = 0f, float grow = 0f) {
            for (int i = 0; i < count; i++) {
                float a = Range(0f, MathF.Tau);
                Add(position, new Vector2(MathF.Cos(a), MathF.Sin(a)) * Range(0.35f, 1f) * speed, life * Range(0.6f, 1f), size * Range(0.6f, 1.2f), color, gravity, 2.5f, grow);
            }
        }

        /// <param name="dt">In seconds.</param>
        /// <param name="center">Where gravity pulls to.</param>
        public void Update(float dt, Vector2 center) {
            for (int i = _count - 1; i >= 0; i--) {
                ref Particle p = ref _all[i];
                p.Life -= dt;
                if (p.Life <= 0f) {
                    _all[i] = _all[--_count];
                    continue;
                }
                Vector2 down = center - p.Position;
                if (down != Vector2.Zero) down.Normalize();
                p.Velocity += down * p.Gravity * dt;
                p.Velocity *= MathF.Exp(-p.Drag * dt);
                p.Position += p.Velocity * dt;
                p.Size += p.Grow * dt;
            }
        }
        public void Draw(Pen pen) {
            for (int i = 0; i < _count; i++) {
                ref Particle p = ref _all[i];
                float left = p.Life / p.Total;
                Color c = new(p.Color, p.Color.A / 255f * MathF.Min(1f, left * 2.5f));
                float size = MathF.Max(0.5f, p.Size * (p.Grow > 0f ? 1f : MathF.Min(1f, left * 2f)));
                if (p.Streak) pen.Sb.FillLine(p.Position, p.Position - p.Velocity * 0.03f, size, c);
                else pen.Sb.FillCircle(p.Position, size, c);
            }
        }
        public void Clear() => _count = 0;

        private struct Particle {
            public Vector2 Position, Velocity;
            public float Life, Total, Size, Gravity, Drag, Grow;
            public Color Color;
            public bool Streak;
        }

        private readonly Particle[] _all = new Particle[400];
        private int _count;
    }
}
