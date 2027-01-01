using System;
using Apos.Shapes;
using Microsoft.Xna.Framework;
using MonoGame.Extended;

namespace GameProject {
    /// <summary>Where something stands. X goes to its right and Y goes up, away from the ground.</summary>
    public readonly struct Frame {
        public Frame(Vector2 origin, float rotation = 0f, float scale = 1f, bool flip = false) {
            Origin = origin;
            Rotation = rotation;
            Scale = scale;
            Side = flip ? -1f : 1f;
            _x = new Vector2(MathF.Cos(rotation), MathF.Sin(rotation)) * scale;
        }

        public readonly Vector2 Origin;
        public readonly float Rotation;
        public readonly float Scale;
        /// <summary>-1 when it's mirrored, so that X goes left.</summary>
        public readonly float Side;

        public Vector2 At(float x, float y) {
            x *= Side;
            return Origin + new Vector2(_x.X * x + _x.Y * y, _x.Y * x - _x.X * y);
        }
        /// <summary>The other way around, from the screen to this frame.</summary>
        public Vector2 To(Vector2 p) {
            Vector2 d = (p - Origin) / (Scale * Scale);
            return new Vector2((d.X * _x.X + d.Y * _x.Y) * Side, d.X * _x.Y - d.Y * _x.X);
        }
        public Frame Move(float x, float y, float rotation = 0f, float scale = 1f, bool flip = false) =>
            new(At(x, y), Rotation + rotation * Side, Scale * scale, Side < 0f != flip);

        private readonly Vector2 _x;
    }

    /// <summary>Draws shapes in a <see cref="Frame"/>.</summary>
    public class Pen {
        public Pen(ShapeBatch sb) {
            Sb = sb;
        }

        public readonly ShapeBatch Sb;
        public Frame F;
        public float Alpha = 1f;
        /// <summary>The light that falls on what's drawn. White leaves the colors as they are.</summary>
        public Color Light = Color.White;

        /// <summary>
        /// Between these two, everything is drawn thicker and in one color. Draw something like that first,
        /// then normally on top, and it looks like a sticker. Stickers are what the player can grab.
        /// </summary>
        public void BeginOutline(float width, Color color) {
            _grow = width;
            _flat = color;
        }
        public void EndOutline() {
            _grow = 0f;
            _flat = null;
        }

        /// <summary>Whether it's between those two. Faces and anything see-through can be left out then.</summary>
        public bool IsFlat => _flat != null;

        public void Circle(float x, float y, float r, Color c) {
            Sb.FillCircle(F.At(x, y), (r + _grow) * F.Scale, Ink(c));
        }
        public void Hoop(float x, float y, float r, float thickness, Color c) {
            Sb.BorderCircle(F.At(x, y), (r + _grow) * F.Scale, Ink(c), (thickness + _grow) * F.Scale);
        }
        public void Oval(float x, float y, float rx, float ry, Color c, float rotation = 0f) {
            Sb.FillEllipse(F.At(x, y), (rx + _grow) * F.Scale, (ry + _grow) * F.Scale, Ink(c), F.Rotation - rotation * F.Side);
        }
        /// <summary>A rectangle around its center.</summary>
        public void Box(float x, float y, float w, float h, Color c, float round = 0f, float rotation = 0f) {
            Vector2 size = new Vector2(w + _grow * 2f, h + _grow * 2f) * F.Scale;
            Sb.FillRectangle(F.At(x, y) - size * 0.5f, size, Ink(c), (round + _grow) * F.Scale, F.Rotation - rotation * F.Side);
        }
        public void Line(float x1, float y1, float x2, float y2, float r, Color c) {
            Sb.FillLine(F.At(x1, y1), F.At(x2, y2), (r + _grow) * F.Scale, Ink(c));
        }
        public void Triangle(float x1, float y1, float x2, float y2, float x3, float y3, Color c, float round = 0f) {
            Vector2 p1 = F.At(x1, y1), p2 = F.At(x2, y2), p3 = F.At(x3, y3);
            Color ink = Ink(c);
            Sb.FillTriangle(p1, p2, p3, ink);
            float r = (round + _grow) * F.Scale;
            if (r > 0f) Sb.FillPath([p1, p2, p3], r, ink, closed: true);
        }
        /// <summary>Goes counterclockwise from the first angle to the second. 0 points right.</summary>
        public void Arc(float x, float y, float a1, float a2, float r, float half, Color c) {
            if (F.Side < 0f) (a1, a2) = (MathF.PI - a2, MathF.PI - a1);
            Sb.FillArc(F.At(x, y), F.Rotation - a2, F.Rotation - a1, r * F.Scale, (half + _grow) * F.Scale, Ink(c));
        }
        public void Shape(ShapePath path, float x, float y, Color c, float scaleX = 1f, float scaleY = 1f) {
            var scale = new Vector2(scaleX * F.Side, -scaleY) * F.Scale;
            Color ink = Ink(c);
            if (_grow > 0f) Sb.DrawPath(path, F.At(x, y), ink, ink, _grow * 2f * F.Scale, F.Rotation, scale);
            else Sb.FillPath(path, F.At(x, y), ink, F.Rotation, scale);
        }
        public void Eye(float x, float y, float r) {
            if (_flat != null) return;
            Circle(x, y, r, Palette.Ink);
            Circle(x + r * 0.3f, y + r * 0.35f, r * 0.35f, Palette.Cream);
        }

        /// <summary>How much thicker everything is between those two.</summary>
        public float Grow => _grow;

        public Color Ink(Color c) {
            if (_flat != null) c = _flat.Value;
            else if (Light != Color.White) c = new Color(c.R * Light.R / 255, c.G * Light.G / 255, c.B * Light.B / 255, c.A);
            return Alpha >= 1f ? c : new Color(c, c.A / 255f * MathF.Max(0f, Alpha));
        }

        private float _grow;
        private Color? _flat;
    }

    /// <summary>A value that swings to where it should be.</summary>
    public struct Spring {
        public Spring(float value) {
            Value = value;
            Target = value;
        }

        public float Value;
        public float Target;
        public float Velocity;

        public readonly bool Moving => MathF.Abs(Target - Value) > 0.002f || MathF.Abs(Velocity) > 0.01f;

        public void Update(float dt, float stiffness = 160f, float damping = 14f) {
            // Small steps, so it stays stable when the game slows its updates down.
            int steps = (int)MathF.Ceiling(dt * 120f);
            float h = dt / steps;
            for (int i = 0; i < steps; i++) {
                Velocity += ((Target - Value) * stiffness - Velocity * damping) * h;
                Value += Velocity * h;
            }
            if (!Moving) {
                Value = Target;
                Velocity = 0f;
            }
        }
        /// <summary>Starts over from nothing, for something that just showed up.</summary>
        public void Pop() {
            Value = 0f;
            Target = 1f;
            Velocity = 0f;
        }
        public void Set(float value) {
            Value = value;
            Target = value;
            Velocity = 0f;
        }
    }

    /// <summary>Something floating that drifts back to its place.</summary>
    public struct Drifter {
        public Vector2 Position, Velocity;

        public void Set(Vector2 position) {
            Position = position;
            Velocity = Vector2.Zero;
        }
        public void Toward(Vector2 target, float dt, float stiffness, float damping) {
            int steps = (int)MathF.Ceiling(dt * 120f);
            float h = dt / steps;
            for (int i = 0; i < steps; i++) {
                Velocity += ((target - Position) * stiffness - Velocity * damping) * h;
                Position += Velocity * h;
            }
        }
    }
}
