using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>A prisoner with a lot to cry about, his guard, and what's in the cell.</summary>
    public class PrisonSprites {
        public PrisonSprites(Pen pen, Sprites art) {
            _p = pen;
            _art = art;
        }

        public enum Mood { Calm, Crying, Laughing, Sad, Underwater, Happy, Sore, Cross, Shocked }

        private void Eyes(float x, float y, float apart, float r, Mood mood) {
            if (_p.IsFlat) return;
            for (int i = 0; i < 2; i++) {
                float at = x + i * apart;
                if (mood is Mood.Crying or Mood.Sore) _p.Arc(at, y + r * 0.4f, MathF.PI * 1.1f, MathF.PI * 1.9f, r, 2.2f, Palette.Ink);
                else if (mood is Mood.Happy or Mood.Laughing) _p.Arc(at, y - r * 0.4f, 0.2f, MathF.PI - 0.2f, r, 2.2f, Palette.Ink);
                else {
                    float wide = mood is Mood.Underwater or Mood.Shocked ? 1.3f : 1f;
                    _p.Circle(at, y, r * wide, Color.White);
                    _p.Circle(at + 1, y, r * (wide > 1f ? 0.45f : 0.6f), Palette.Ink);
                }
                if (mood is Mood.Sad or Mood.Crying) _p.Line(at - r, y + r * (i == 0 ? 1.3f : 2f), at + r, y + r * (i == 0 ? 2f : 1.3f), 2, Palette.Ink);
                if (mood == Mood.Cross) _p.Line(at - r, y + r * (i == 0 ? 2f : 1.3f), at + r, y + r * (i == 0 ? 1.3f : 2f), 2, Palette.Ink);
            }
        }
        private void Mouth(float x, float y, Mood mood) {
            if (_p.IsFlat) return;
            switch (mood) {
                case Mood.Crying or Mood.Laughing or Mood.Shocked:
                    _p.Oval(x, y - 2, 9, 9, Palette.Hex(0x7A2B3A));
                    break;
                case Mood.Underwater:
                    _p.Circle(x, y, 4, Palette.Hex(0x7A2B3A));
                    break;
                case Mood.Sad or Mood.Cross or Mood.Sore:
                    _p.Arc(x, y - 6, 0.5f, MathF.PI - 0.5f, 8, 2.2f, Palette.Ink);
                    break;
                default:
                    _p.Arc(x, y + 4, MathF.PI * 1.15f, MathF.PI * 1.85f, 8, 2.2f, Palette.Ink);
                    break;
            }
        }

        /// <param name="hair">Where the end of his nose hair is, from his nose, or null once it's gone.</param>
        public void Man(float t, Mood mood, Vector2? hair, float swim) {
            Color stripe = Palette.Hex(0x3A3357);
            float up = mood is Mood.Laughing or Mood.Happy or Mood.Shocked ? 1f : mood == Mood.Underwater ? 0.8f : 0f;
            _art.Body(t, Palette.Cream, Palette.Cream, swim, up);
            if (!_p.IsFlat) {
                for (int i = 0; i < 3; i++) _p.Box(0, 42 + i * 18, 51, 8, stripe);
                for (int i = -1; i <= 1; i += 2) _p.Box(i * 11, 22, 16, 7, stripe);
                _p.Circle(0, 114, 28, Palette.Skin);
            }
            for (int i = -1; i <= 1; i += 2) _p.Circle(i * 27, 112, 6.5f, Palette.Skin);
            _p.Oval(0, 138, 27, 13, Palette.Cream);
            _p.Box(0, 133, 54, 9, stripe, 4);
            Eyes(0, 120, 17, 6, mood);
            _p.Oval(10, 108, 7, 8.5f, Palette.Hex(0xE58F72));
            Mouth(8, 96, mood);
            if (mood == Mood.Underwater && !_p.IsFlat) for (int i = -1; i <= 1; i += 2) _p.Circle(8 + i * 17, 100, 9, Palette.Hex(0xE8A08A));
            if (hair is Vector2 end) Hair(end);
        }
        /// <summary>It hangs from <see cref="Nose"/>.</summary>
        public void Hair(Vector2 end) {
            Vector2 was = Nose;
            float curl = MathF.Max(0f, 7f - end.Length() * 0.06f);
            for (int i = 1; i <= 14; i++) {
                float p = i / 14f;
                Vector2 at = Nose + end * p + new Vector2(MathF.Sin(p * 15f) * curl * MathF.Min(1f, p * 3f), 0);
                _p.Line(was.X, was.Y, at.X, at.Y, 1.9f, Palette.Ink);
                was = at;
            }
        }

        /// <summary>Looks to the left.</summary>
        public void Guard(float t, Mood mood, bool reads, float fright) {
            Color blue = Palette.Hex(0x3F5FB8), dark = Palette.Hex(0x2C4590);
            _art.Body(t, blue, dark, 0f, fright);
            if (!_p.IsFlat) {
                for (int i = 0; i < 3; i++) _p.Circle(-4, 80 - i * 15, 3.2f, Palette.LavaHot);
                _p.Circle(0, 114, 28, Palette.Skin);
            }
            Eyes(-17, 118, 17, 6, mood);
            _p.Oval(-12, 106, 8, 7, Palette.Hex(0xE58F72));
            for (int i = -1; i <= 1; i += 2) _p.Oval(-11 + i * 9, 97, 12, 6, Palette.Hex(0x6B3A2A), i * 0.25f);
            _p.Box(0, 142, 56, 24, blue, 8);
            _p.Box(-10, 131, 66, 8, dark, 4);
            if (!_p.IsFlat) _p.Circle(-8, 143, 6, Palette.LavaHot);
            if (!reads) return;
            _p.Box(-34, 66, 54, 62, Palette.Cream, 3, -0.06f);
            if (_p.IsFlat) return;
            for (int i = 0; i < 4; i++) _p.Box(-34 + (i == 3 ? -7 : 0), 84 - i * 12, i == 3 ? 26 : 40, 5, Palette.Hex(0xB9B4CC), 0, -0.06f);
            _p.Circle(-8, 56, 7, Palette.Skin);
        }

        /// <summary>Looks to the right.</summary>
        public void Rat(float t, Mood mood, bool tin, bool key) {
            Color fur = Palette.Hex(0x8C7B9E), dark = Palette.Hex(0x6E5F80), pink = Palette.Hex(0xF2A9C4);
            _p.Arc(-36, 26, 0.8f, 4f, 18, 3.2f, pink);
            _p.Oval(-2, 30, 28, 26, fur);
            _p.Circle(-12, 78, 15, dark);
            _p.Circle(8, 82, 16, fur);
            _p.Circle(8, 82, 9, pink);
            _p.Oval(14, 60, 30, 21, fur, 0.15f);
            _p.Circle(44, 57, 6, pink);
            Eyes(14, 67, 15, 5.5f, mood);
            if (!_p.IsFlat) _p.Box(34, 46, 6, 9, Palette.Cream, 1);
            if (key) {
                Frame f = _p.F;
                _p.F = f.Move(34, 34, 0.5f, 0.75f);
                Key();
                _p.F = f;
            }
            if (tin) Tin();
        }
        public void Tin() {
            _p.Box(0, 13, 92, 28, Palette.Hex(0xB9B4CC), 7);
            if (_p.IsFlat) return;
            _p.Box(0, 13, 92, 12, Palette.Hex(0xE8604F));
            _p.Oval(6, 13, 13, 4, Palette.Cream);
            _p.Triangle(-6, 13, -14, 18, -14, 8, Palette.Cream);
        }

        public void Key() {
            _p.Hoop(-20, 12, 16, 7, Palette.LavaHot);
            _p.Line(-5, 12, 34, 12, 5, Palette.LavaHot);
            _p.Line(21, 12, 21, -2, 4.5f, Palette.LavaHot);
            _p.Line(33, 12, 33, 0, 4.5f, Palette.LavaHot);
        }
        /// <summary>Sits on 0.</summary>
        public void Ball() {
            _p.Circle(0, 44, 44, Palette.Hex(0x3A3357));
            _p.Hoop(0, 92, 12, 6, Palette.Hex(0x6F6799));
            if (_p.IsFlat) return;
            _p.Circle(-10, 54, 28, Palette.Hex(0x4D4672));
            _p.Oval(-18, 62, 11, 7, Palette.Hex(0x8C84B8), 0.6f);
        }
        public void Drain(bool gulps, float t) {
            _p.Oval(0, 0, 52, 13, Palette.Hex(0x3A2C4F));
            _p.Oval(0, -1, 42, 9, Palette.Hex(0x1E1530));
            if (!gulps) for (int i = -2; i <= 2; i++) _p.Line(i * 15, -7 + MathF.Abs(i), i * 15, 6 - MathF.Abs(i), 2.5f, Palette.Hex(0x6F6799));
            else for (int i = 0; i < 4; i++) {
                float r = 1f - (t * 1.2f + i * 0.25f) % 1f;
                _p.Oval(MathF.Cos(t * 9f + i * 1.6f) * 30 * r, MathF.Sin(t * 9f + i * 1.6f) * 6 * r, 5 + 9 * r, 3 + 2 * r, Palette.WaterLight);
            }
        }
        /// <param name="onion">Whether it's still in the soup.</param>
        public void Bowl(bool onion) {
            if (onion) {
                Frame f = _p.F;
                _p.F = f.Move(0, 40);
                Onion();
                _p.F = f;
            }
            _p.Box(0, 27, 124, 40, Palette.Hex(0xC9683F), 19);
            _p.Box(0, 44, 136, 13, Palette.Hex(0xE08A52), 6);
            _p.Box(0, 5, 54, 11, Palette.Hex(0xA8502F), 4);
        }
        public void Onion() {
            _p.Oval(0, 24, 29, 26, Palette.Hex(0xD9A0C0));
            _p.Triangle(-11, 44, 11, 44, 0, 64, Palette.Hex(0xD9A0C0), 4);
            for (int i = -1; i <= 1; i++) _p.Line(0, 62, i * 9, 76, 3, Palette.Leaf);
            if (_p.IsFlat) return;
            for (int i = -1; i <= 1; i += 2) _p.Arc(i * -16, 24, i < 0 ? -0.9f : MathF.PI - 0.9f, i < 0 ? 0.9f : MathF.PI + 0.9f, 26, 2, Palette.Hex(0xA8648C));
            _p.Oval(-10, 32, 5, 9, Palette.Hex(0xF6D9E6), 0.3f);
        }
        public void Pillow() {
            _p.Box(0, 27, 138, 54, Palette.Cream, 24);
            if (_p.IsFlat) return;
            for (int i = 0; i < 3; i++) _p.Box(-34 + i * 34, 27, 8, 52, Palette.Hex(0xBFD3F0));
        }
        public void Feather(bool wet) {
            if (wet) {
                _p.Arc(8, 0, MathF.PI * 0.55f, MathF.PI, 38, 4, Palette.Hex(0xB9C4DC));
                return;
            }
            _p.Line(0, 0, 10, 72, 2.6f, Palette.Hex(0xB9B4CC));
            _p.Oval(10, 52, 14, 33, Palette.Hex(0xF2A0C0), -0.14f);
            if (!_p.IsFlat) {
                _p.Line(3, 20, 13, 80, 2, Palette.Cream);
                for (int i = 0; i < 3; i++) _p.Line(9 + i, 44 + i * 13, 21 + i, 52 + i * 13, 1.6f, Palette.Cream);
            }
        }
        /// <param name="wet">The ink is gone.</param>
        public void Photo(bool wet) {
            _p.Box(0, 0, 110, 132, Palette.Hex(0xE5A93C), 7);
            _p.Box(0, 0, 90, 112, wet ? Palette.Hex(0xB5D9EA) : Palette.Hex(0xF5DCC0), 3);
            if (_p.IsFlat) return;
            if (wet) {
                for (int i = 0; i < 4; i++) _p.Oval(-20 + i * 14, 10 - i * i % 3 * 16, 15, 9, Palette.Hex(0x8FC0DA), 0.5f);
                return;
            }
            _p.Oval(0, -44, 34, 24, Palette.Hex(0xB23A69));
            _p.Circle(0, 30, 17, Palette.Hex(0xE3DCF0));
            _p.Circle(0, 0, 27, Palette.Hex(0xE3DCF0));
            _p.Oval(0, -4, 21, 23, Palette.Skin);
            _p.Oval(0, 14, 20, 9, Palette.Hex(0xE3DCF0));
            Eyes(-8, -2, 16, 5, Mood.Happy);
            Mouth(0, -16, Mood.Calm);
            _p.Box(0, -51, 90, 10, Palette.Hex(0xF5DCC0));
        }

        /// <summary>Seen from the side, with a hatch to look through.</summary>
        /// <param name="open">From 0 to 1.</param>
        public void Door(float open, bool broken) {
            Color wood = Palette.Hex(0xA8633F), dark = Palette.Hex(0x7A4430), iron = Palette.Hex(0x4D4672);
            if (open > 0.5f) {
                _p.Box(66, 140, 150, 276, wood, 5);
                _p.Box(66, 196, 54, 44, Palette.Hex(0x3A2C4F), 4);
                for (int i = 0; i < 2; i++) _p.Box(66, 70 + i * 186, 150, 16, iron);
                return;
            }
            _p.Box(0, 140, 34, 276, wood, 4);
            for (int i = 0; i < 2; i++) _p.Box(0, 50 + i * 210, 42, 17, iron, 3);
            _p.Box(0, 186, 36, 66, Palette.Hex(0x3A2C4F), 4);
            for (int i = -1; i <= 1; i++) _p.Line(-15, 186 + i * 20, 15, 186 + i * 20, 3, iron);
            if (!broken) return;
            _p.Circle(0, 116, 52, Palette.Hex(0x5A4468));
            for (int i = 0; i < 7; i++) _p.Triangle(MathF.Cos(i * 0.9f) * 56, 116 + MathF.Sin(i * 0.9f) * 56, MathF.Cos(i * 0.9f + 0.4f) * 56, 116 + MathF.Sin(i * 0.9f + 0.4f) * 56, MathF.Cos(i * 0.9f + 0.2f) * 34, 116 + MathF.Sin(i * 0.9f + 0.2f) * 34, dark, 2);
        }
        public void Tray() {
            _p.Box(0, 0, 96, 9, Palette.Hex(0xB9B4CC), 4);
            _p.Box(-16, 17, 46, 26, Palette.Hex(0xE08A52), 11);
            _p.Oval(-16, 29, 21, 6, Palette.Cream);
            _p.Box(28, 16, 20, 23, Palette.Hex(0x8FD0EA), 4);
        }

        public void Icon(Sob move) {
            Frame f = _p.F;
            switch (move) {
                case Sob.Toe:
                    _p.Box(0, -32, 64, 16, Palette.Skin, 8);
                    for (int i = 0; i < 3; i++) _p.Circle(20 + i * 10, -25 - i * 3, 9 - i * 1.6f, Palette.Skin);
                    _p.F = f.Move(-4, -20, 0, 0.64f);
                    Ball();
                    break;
                case Sob.Plug or Sob.Unplug:
                    _p.F = f.Move(0, move == Sob.Plug ? -26 : -34, 0, 1f);
                    Drain(false, 0f);
                    _p.F = f.Move(0, move == Sob.Plug ? -28 : -8, 0, 0.62f);
                    Ball();
                    break;
                case Sob.Bowl:
                    _p.F = f.Move(20, -42, 0, 0.3f);
                    Door(0f, false);
                    _p.F = f.Move(-16, -14, 0.4f, 0.5f);
                    Ball();
                    _p.F = f;
                    for (int i = 0; i < 3; i++) _p.Line(-42, -4 + i * 12, -34, -4 + i * 12, 2.5f, Palette.Ink);
                    break;
                case Sob.Feather:
                    _p.F = f.Move(-6, -38, 0.1f, 0.98f);
                    Feather(false);
                    break;
                case Sob.Hair:
                    _p.Oval(-4, 10, 24, 27, Palette.Hex(0xE58F72));
                    for (int i = -1; i <= 1; i += 2) _p.Oval(-4 + i * 10, -7, 5, 5, Palette.Hex(0x7A2B3A));
                    Vector2 was = new(6, -8);
                    for (int i = 1; i <= 7; i++) {
                        Vector2 at = new(6 + i * 2 + MathF.Sin(i * 1.5f) * 5, -8 - i * 4.6f);
                        _p.Line(was.X, was.Y, at.X, at.Y, 2.6f, Palette.Ink);
                        was = at;
                    }
                    break;
                case Sob.Photo or Sob.Mom:
                    _p.F = f.Move(move == Sob.Mom ? -12 : 0, 0, 0, 0.6f);
                    Photo(false);
                    if (move == Sob.Mom) Cap(f);
                    break;
                case Sob.Onion or Sob.Sting:
                    _p.F = f.Move(move == Sob.Sting ? -12 : 0, -34, 0, 0.92f);
                    Onion();
                    if (move == Sob.Sting) Cap(f);
                    break;
                case Sob.Rat:
                    _p.F = f.Move(-3, -40, 0, 0.84f);
                    Rat(0f, Mood.Calm, false, false);
                    break;
                case Sob.Unlock:
                    _p.Hoop(8, 10, 24, 9, Palette.Hex(0x6F6799));
                    _p.F = f.Move(-10, -26, 0.5f, 0.95f);
                    Key();
                    break;
                default:
                    _p.F = f.Move(16, -42, 0, 0.3f);
                    Door(0f, false);
                    _p.F = f.Move(-18, -10, 0.2f, 0.85f);
                    Key();
                    break;
            }
            _p.F = f;
        }
        private void Cap(Frame f) {
            _p.F = f.Move(24, 18, 0, 0.75f);
            _p.Box(0, 11, 50, 22, Palette.Hex(0x3F5FB8), 8);
            _p.Box(-6, 0, 58, 8, Palette.Hex(0x2C4590), 4);
            _p.Circle(-4, 12, 5, Palette.LavaHot);
        }
        public void Icon(PrisonEnding ending) {
            Frame f = _p.F;
            switch (ending) {
                case PrisonEnding.SmoothSailing:
                    _p.F = f.Move(-2, -26, 0, 0.5f);
                    Man(0f, Mood.Happy, null, 0f);
                    _p.F = f.Move(0, -38, 0, 0.66f);
                    Bowl(false);
                    _p.F = f;
                    for (int i = -2; i <= 2; i++) _p.Circle(i * 18, -42 + MathF.Abs(i) * 4, 12, Palette.Water);
                    break;
                case PrisonEnding.DownTheDrain:
                    _p.F = f.Move(0, -14, 0, 0.86f);
                    Drain(false, 0f);
                    _p.F = f;
                    for (int i = 0; i < 3; i++) _art.Drop(-16 + i * 16, 6 + i % 2 * 16, 9);
                    break;
                case PrisonEnding.Anchored:
                    _p.Hoop(0, 30, 9, 4, Palette.Hex(0x3A3357));
                    _p.Line(0, 22, 0, -30, 5, Palette.Hex(0x3A3357));
                    _p.Line(-16, 12, 16, 12, 4, Palette.Hex(0x3A3357));
                    _p.Arc(0, -4, MathF.PI * 1.08f, MathF.PI * 1.92f, 28, 5, Palette.Hex(0x3A3357));
                    break;
                case PrisonEnding.RunDry:
                    _p.F = f.Move(-3, -98, 0, 0.92f);
                    Man(0f, Mood.Sad, null, 0f);
                    break;
                case PrisonEnding.SmellARat:
                    _p.F = f.Move(-3, -44, 0, 0.84f);
                    Rat(0f, Mood.Shocked, false, true);
                    break;
                case PrisonEnding.Flushed:
                    for (int i = 0; i < 4; i++) _p.Arc(0, 0, i * 1.5f, i * 1.5f + 4.6f, 9 + i * 10, 3.6f, i % 2 == 0 ? Palette.Water : Palette.Hex(0x2B7FB0));
                    break;
                case PrisonEnding.ShoulderToCryOn:
                    _p.F = f.Move(14, -86, 0, 0.82f);
                    Guard(0f, Mood.Crying, false, 0f);
                    _p.F = f.Move(-18, -82, 0, 0.74f);
                    Man(0f, Mood.Crying, null, 0f);
                    break;
                case PrisonEnding.OpenDoorPolicy:
                    _p.F = f.Move(4, -98, 0, 0.92f);
                    Guard(0f, Mood.Cross, false, 0f);
                    break;
                case PrisonEnding.ChainReaction:
                    for (int i = 0; i < 3; i++) _p.Hoop(-28 + i * 17, 22 - i * 13, 11, 4, Palette.Hex(0x6F6799));
                    _p.F = f.Move(18, -40, 0.5f, 0.5f);
                    Ball();
                    break;
                default:
                    _p.F = f.Move(0, -10, 0, 0.84f);
                    Tray();
                    break;
            }
            _p.F = f;
        }

        /// <summary>For the map: a small planet with a prison tower on it.</summary>
        public void Planet(float t, float radius) {
            Frame f = _p.F;
            _p.Circle(0, 0, radius, Palette.Hex(0x8A6A9C));
            if (!_p.IsFlat) {
                _p.Circle(0, 0, radius - 24, Palette.Hex(0x6E527F));
                _p.Circle(0, 0, 90, Palette.Hex(0x4E3A60));
            }
            _p.F = f.Move(-6, radius - 10, -0.02f);
            Color stone = Palette.Hex(0xB9A3C9), dark = Palette.Hex(0x9683A8);
            _p.Box(0, 52, 92, 106, stone, 4);
            for (int i = -1; i <= 1; i++) _p.Box(i * 36, 112, 24, 26, stone, 3);
            if (!_p.IsFlat) {
                for (int i = 0; i < 4; i++) _p.Box(-26 + i * 37 % 60, 16 + i * 17, 20, 9, dark, 2);
                _p.Circle(0, 72, 20, Palette.Hex(0x2C2350));
                _p.Box(0, 62, 40, 22, Palette.Hex(0x2C2350));
                _p.Box(0, 56, 40, 12, Palette.Water);
            }
            for (int i = 0; i < 4; i++) _p.Circle(i % 2 * 5 - 3, 44 - i * 13, 9 + i, Palette.Water);
            _p.Oval(0, -1, 34, 9, Palette.WaterLight);
            _p.F = f;
        }

        public static readonly Vector2 Nose = new(11, 101);
        private readonly Pen _p;
        private readonly Sprites _art;
    }
}
