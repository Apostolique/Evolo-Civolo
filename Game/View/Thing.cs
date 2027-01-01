using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>Someone or something that can go places. The height is from the floor.</summary>
    public class Thing {
        public Spring X, Y, A;

        public Vector2 At(float floor) => new(X.Value, floor - Y.Value);
        public Frame Frame(float floor, float scale = 1f, bool flip = false) => new(At(floor), A.Value, scale, flip);
        public void Go(float x, float y, float a = 0f) {
            X.Target = x;
            Y.Target = y;
            A.Target = a;
        }
        public void Put(float x, float y, float a = 0f) {
            X.Set(x);
            Y.Set(y);
            A.Set(a);
        }
        public void Land() => Put(X.Target, Y.Target, A.Target);
        public void Update(float dt) {
            X.Update(dt, 130f, 17f);
            Y.Update(dt, 130f, 17f);
            A.Update(dt, 130f, 15f);
        }
    }

    /// <summary>A number that swings to where it should be, for stages that keep a list of them.</summary>
    public class Soft(float stiffness, float damping) {
        public float Value => _spring.Value;
        /// <summary>The same thing, without going past the ends.</summary>
        public float Clamped => MathHelper.Clamp(_spring.Value, 0f, 1f);
        public float Target { get => _spring.Target; set => _spring.Target = value; }
        public bool Moving => _spring.Moving;

        public void Kick(float speed) => _spring.Velocity += speed;
        public void Set(float value) => _spring.Set(value);
        public void Land() => _spring.Set(_spring.Target);
        public void Update(float dt) => _spring.Update(dt, stiffness, damping);

        private Spring _spring;
    }
}
