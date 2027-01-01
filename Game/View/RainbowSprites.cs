using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>A leprechaun, everyone who's in his way, and the colors that they are.</summary>
    public class RainbowSprites {
        public RainbowSprites(Pen pen, Sprites art) {
            _p = pen;
            _art = art;
        }

        public enum Mood { Calm, Happy, Scared, Sooty, Blue }

        /// <param name="run">1 when he's walking.</param>
        public void Man(float t, Mood mood, float run, bool hat = true) {
            Color suit = mood switch { Mood.Blue => Blue, Mood.Sooty => Palette.Hex(0x3A2F45), _ => Green }, dark = mood switch { Mood.Blue => Palette.Hex(0x1F66A3), Mood.Sooty => Palette.Hex(0x2A2036), _ => Palette.Hex(0x23805A) };
            Color beard = mood switch { Mood.Blue => Palette.Hex(0x6FB4E8), Mood.Sooty => Palette.Hex(0x5A4A52), _ => Palette.Hex(0xE8743C) };
            float fright = mood is Mood.Scared or Mood.Sooty or Mood.Happy ? 1f : 0f;
            _art.Body(t, suit, dark, run, fright);
            _p.Box(0, 52, 52, 11, Palette.Ink);
            if (!_p.IsFlat) _p.Box(4, 52, 16, 15, Palette.Hex(0xE6D5B8), 3);
            for (int i = 0; i < 5; i++) {
                float a = MathF.PI * (1.02f + i * 0.24f);
                _p.Circle(2 + MathF.Cos(a) * 23, 110 + MathF.Sin(a) * 21, 13, beard);
            }
            _p.Circle(-25, 118, 9, beard);
            if (!_p.IsFlat) {
                if (fright > 0.5f) _p.Oval(8, 99, 7, 8, Palette.Hex(0x7A2B3A));
                else _p.Arc(8, 104, MathF.PI * 1.15f, MathF.PI * 1.85f, 7, 2, Palette.Ink);
                _p.Circle(16, 111, 6, Palette.Hex(0xE8967A));
            }
            if (hat) Hat(0, 134, suit, dark);
            else _p.Circle(-4, 143, 5, beard);
        }
        public void Hat(float x, float y) => Hat(x, y, Green, Palette.Hex(0x23805A));
        private void Hat(float x, float y, Color suit, Color dark) {
            _p.Box(x, y, 78, 11, dark, 5);
            _p.Box(x, y + 26, 50, 48, suit, 6);
            _p.Box(x, y + 12, 50, 13, Palette.Ink);
            if (!_p.IsFlat) _p.Box(x + 3, y + 12, 17, 15, Palette.Hex(0xE6D5B8), 3);
        }

        /// <summary>Looks to the left.</summary>
        /// <param name="paint">How much of it is painted.</param>
        public void Dragon(float t, float anger, float paint) {
            Color red = Color.Lerp(Red, Blue, paint), dark = Color.Lerp(Palette.Hex(0xB02C35), Palette.Hex(0x1F66A3), paint), belly = Color.Lerp(Palette.Hex(0xF58A6B), Palette.Hex(0x8FC6EE), paint);
            float breath = MathF.Sin(t * 2f) * 3f;
            _p.Line(50, 30, 96, 20, 17, red);
            _p.Line(96, 20, 112, 52, 11, red);
            _p.Triangle(98, 48, 130, 52, 116, 84, dark, 4);
            _p.Triangle(14, 120, 104, 190 + breath, 88, 96, dark, 7);
            _p.Triangle(14, 120, 60, 214 + breath, 104, 190 + breath, dark, 7);
            for (int i = 0; i < 3; i++) _p.Triangle(30 + i * 15, 138 - i * 32, 56 + i * 12, 136 - i * 32, 30 + i * 14, 108 - i * 30, dark, 3);
            _p.Oval(10, 66, 58, 64, red);
            _p.Oval(-10, 58, 36, 50 + breath * 0.5f, belly);
            for (int i = -1; i <= 1; i += 2) _p.Oval(i * 28, 9, 25, 13, red);
            _p.Line(-24, 92, -58, 78, 9, red);
            _p.Line(-4, 110, -18, 168, 23, red);
            Frame f = _p.F;
            _p.F = f.Move(-26, 182, -0.06f * anger);
            _p.Triangle(8, 24, 26, 20, 30, 62, Palette.Cream, 3);
            _p.Circle(0, 6, 35, red);
            _p.Oval(-38, -6, 32, 19 + 3 * anger, red);
            if (anger > 0.5f) _p.Oval(-46, -16, 20, 9, Palette.Hex(0x6B2237));
            if (!_p.IsFlat) {
                _p.Circle(-60, 4, 4, dark);
                _p.Circle(-50, 6, 4, dark);
                _p.Circle(-8, 18, 11, Color.White);
                _p.Circle(-11, 17, 5.5f, Palette.Ink);
                if (anger > 0.5f) _p.Line(-24, 26, 2, 36, 4, Palette.Ink);
                else for (int i = 0; i < 2; i++) _p.Triangle(-56 + i * 17, -18, -44 + i * 17, -18, -50 + i * 17, -28, Palette.Cream, 1);
            }
            _p.F = f;
        }
        public void Breath(float t) {
            for (int i = 0; i < 6; i++) {
                float p = (t * 1.8f + i / 6f) % 1f;
                _p.Circle(-p * 150, MathF.Sin(p * 8f + i) * 14 * p, 12 + 30 * p, new Color(Color.Lerp(Palette.LavaHot, Palette.Lava, p), 1f - p * p));
            }
        }

        /// <summary>Looks to the left, with a hand out.</summary>
        public void Troll(float t, bool hat, float mood) {
            Color yellow = Yellow, dark = Palette.Hex(0xDB9F22);
            float sway = MathF.Sin(t * 1.7f) * 2f;
            for (int i = -1; i <= 1; i += 2) _p.Line(i * 28, 40, i * 30, 12, 17, dark);
            _p.Line(54, 104, 72, 54, 14, dark);
            _p.Oval(0, 86, 64, 62, yellow);
            _p.Box(0, 42, 92, 36, Palette.Hex(0x6E4A7A), 9);
            _p.Line(-50, 104, -92, 92 + sway, 13, yellow);
            _p.Oval(-102, 96 + sway, 19, 11, yellow);
            Frame f = _p.F;
            _p.F = f.Move(-6, 158 + sway);
            for (int i = -1; i <= 1; i += 2) _p.Triangle(i * 36, 16, i * 74, 28, i * 38, -12, yellow, 5);
            _p.Oval(0, 4, 48, 42, yellow);
            for (int i = -1; i <= 1; i++) _p.Line(i * 9, 42, i * 17, 62, 5, Palette.Hex(0x6E4A7A));
            _p.Oval(-18, -4, 17, 13, dark);
            if (!_p.IsFlat) {
                for (int i = 0; i < 2; i++) {
                    _p.Circle(-28 + i * 30, 18, 9, Color.White);
                    _p.Circle(-31 + i * 30, 18, 4.5f, Palette.Ink);
                }
                if (mood > 0.5f) _p.Arc(-10, -16, MathF.PI * 1.1f, MathF.PI * 1.9f, 15, 3, Palette.Ink);
                else _p.Line(-26, -26, 8, -24, 3, Palette.Ink);
                _p.Triangle(-24, -24, -14, -24, -19, -10, Palette.Cream, 1);
                _p.Triangle(-4, -23, 6, -23, 1, -10, Palette.Cream, 1);
            }
            if (hat) Hat(0, 44);
            _p.F = f;
        }
        public void Toll() {
            _p.Line(0, 0, 0, 84, 6, Palette.Hex(0x6E3A2E));
            _p.Box(0, 104, 86, 56, Palette.Hex(0xE6D5B8), 6);
            if (_p.IsFlat) return;
            Frame f = _p.F;
            _p.F = f.Move(0, 88, 0, 0.55f);
            Hat(0, 4, Palette.Hex(0x6F6480), Palette.Ink);
            _p.F = f;
        }

        public void Arch() {
            Color stone = Palette.Hex(0x8F83A8), dark = Palette.Hex(0x6F6480);
            _p.Box(0, 118, 176, 236, stone, 16);
            _p.Circle(0, 228, 64, stone);
            if (_p.IsFlat) return;
            for (int i = 0; i < 4; i++) for (int k = -1; k <= 1; k += 2) _p.Box(k * 74, 30 + i * 54, 20, 34, dark, 5);
            _p.Box(0, 92, 118, 184, Palette.Hex(0x3A2F55), 6);
            _p.Circle(0, 184, 59, Palette.Hex(0x3A2F55));
        }
        public void Gate(float paint) {
            Color red = Color.Lerp(Red, Blue, paint), dark = Color.Lerp(Palette.Hex(0xB02C35), Palette.Hex(0x1F66A3), paint);
            _p.Box(0, 92, 118, 184, red, 6);
            _p.Circle(0, 184, 59, red);
            if (_p.IsFlat) return;
            for (int i = -1; i <= 1; i++) _p.Box(i * 29, 112, 5, 210, dark);
            for (int i = 0; i < 2; i++) _p.Box(0, 50 + i * 104, 118, 13, Palette.Hex(0x4A3A56));
            _p.Hoop(-36, 104, 13, 5, Palette.Hex(0xE6D5B8));
        }

        public void Pot(float t, bool open) {
            Color dark = Palette.Hex(0xDB9F22);
            for (int i = -2; i <= 2; i++) _p.Circle(i * 22, 108 + 12 - MathF.Abs(i) * 7, 16, i % 2 == 0 ? Yellow : dark);
            _p.Oval(0, 52, 66, 54, Yellow);
            _p.Box(0, 99, 132, 18, dark, 8);
            for (int i = -1; i <= 1; i += 2) _p.Line(i * 36, 10, i * 42, 1, 9, dark);
            if (_p.IsFlat) return;
            _p.Oval(-32, 66, 9, 20, Palette.Hex(0xFFE99A), 0.3f);
            if (open) {
                for (int i = 0; i < 3; i++) Star(new Vector2(-46 + i * 44, 138 + i % 2 * 26), 15f + 6f * MathF.Sin(t * 5f + i * 2f));
                return;
            }
            _p.Line(-56, 82, 56, 116, 5, Palette.Hex(0x6F6480));
            _p.Line(-56, 116, 56, 82, 5, Palette.Hex(0x6F6480));
            _p.Hoop(0, 82, 15, 5, Palette.Hex(0x4A3A56));
            _p.Box(0, 62, 44, 36, Palette.Hex(0x4A3A56), 7);
            _p.Circle(0, 66, 6, Palette.Cream);
            _p.Line(0, 64, 0, 54, 3, Palette.Cream);
        }
        private void Star(Vector2 at, float size) => _p.Sb.FillStar(_p.F.At(at.X, at.Y), 4, size * _p.F.Scale, size * 0.3f * _p.F.Scale, Palette.Cream, 2f);

        public void Key() {
            Color c = Palette.Hex(0xE6D5B8);
            _p.Hoop(-22, 14, 17, 8, c);
            _p.Line(-6, 14, 38, 14, 5, c);
            _p.Line(22, 14, 22, 0, 4.5f, c);
            _p.Line(35, 14, 35, 2, 4.5f, c);
        }
        public void Paint(bool full) {
            Color tin = Palette.Hex(0xB9B4CC), dark = Palette.Hex(0x8F83A8);
            _p.Arc(0, 70, 0.15f, MathF.PI - 0.15f, 44, 4, dark);
            _p.Box(0, 36, 84, 72, tin, 8);
            _p.Oval(0, 72, 43, 12, dark);
            if (full) {
                _p.Oval(0, 73, 37, 9, Blue);
                _p.Box(-22, 54, 15, 38, Blue, 7);
                _p.Box(2, 60, 13, 24, Blue, 6);
            }
            if (_p.IsFlat) return;
            _p.Box(0, 20, 84, 9, dark);
        }
        public void Glass(Color c) {
            _p.Circle(0, 0, 62, new Color(c, 0.85f));
            _p.Hoop(0, 0, 66, 9, Palette.Cream);
            if (_p.IsFlat) return;
            _p.Arc(0, 0, 2f, 2.9f, 44, 5, new Color(Color.White, 0.7f));
        }

        public static Color ColorOf(Hue hue) => hue switch {
            Hue.Red => Red,
            Hue.Yellow => Yellow,
            Hue.Green => Green,
            Hue.Blue => Blue,
            _ => Palette.Cream,
        };

        public void Icon(Shine move) {
            Frame f = _p.F;
            switch (move) {
                case Shine.Rain:
                    _p.F = f.Move(0, 14, 0, 0.44f);
                    _art.Cloud(0.4f);
                    _p.F = f;
                    for (int i = 0; i < 3; i++) _art.Drop(-18 + i * 18, -24 - i % 2 * 8, 6);
                    break;
                case Shine.Red or Shine.Yellow or Shine.Green or Shine.Blue:
                    _p.F = f.Move(0, 0, 0, 0.46f);
                    _art.Sun(0f, 0f, 0f);
                    _p.F = f.Move(5, -5, 0, 0.44f);
                    Glass(ColorOf(Rainbow.HueOf(move)));
                    break;
                case Shine.Clear:
                    _p.F = f.Move(0, 0, 0, 0.44f);
                    _art.Sun(0f, 0f, 0f);
                    break;
                case Shine.Dragon:
                    _p.F = f.Move(12, -58, 0, 0.5f);
                    Dragon(0f, 0f, 1f);
                    break;
                case Shine.Gate:
                    _p.F = f.Move(0, -46, 0, 0.38f);
                    Gate(1f);
                    break;
                case Shine.Him:
                    _p.F = f.Move(-4, -76, 0, 0.72f);
                    Man(0f, Mood.Blue, 0f);
                    break;
                case Shine.Key:
                    _p.F = f.Move(-8, -14, 0.5f, 1.05f);
                    Key();
                    break;
                default:
                    _p.F = f.Move(-4, -76, 0, 0.72f);
                    Man(0f, Mood.Calm, 0f);
                    break;
            }
            _p.F = f;
        }
        public void Icon(RainbowEnding ending) {
            Frame f = _p.F;
            switch (ending) {
                case RainbowEnding.PotOfGold:
                    _p.F = f.Move(0, -42, 0, 0.56f);
                    Pot(0f, true);
                    break;
                case RainbowEnding.WellDone:
                    _p.F = f.Move(-4, -76, 0, 0.72f);
                    Man(0f, Mood.Sooty, 0f);
                    break;
                case RainbowEnding.WashedUp:
                    _p.F = f.Move(-2, -72, 0, 0.62f);
                    Man(0f, Mood.Scared, 0f);
                    _p.F = f;
                    for (int i = -1; i <= 1; i++) _p.Circle(i * 26, -34, 22, Blue);
                    _p.Box(0, -46, 100, 30, Blue);
                    break;
                case RainbowEnding.KnockKnock:
                    _p.F = f.Move(0, -46, 0, 0.38f);
                    Gate(0f);
                    break;
                case RainbowEnding.TollRoad:
                    _p.F = f.Move(4, -92, 0, 0.58f);
                    Troll(0f, true, 1f);
                    break;
                case RainbowEnding.FoolsGold:
                    _p.Arc(0, 12, -0.9f, MathF.PI, 19, 6, Yellow);
                    _p.Line(9, -2, 0, -16, 6, Yellow);
                    _p.Circle(0, -34, 7, Yellow);
                    break;
                case RainbowEnding.LockedOut:
                    _p.Hoop(0, 14, 20, 7, Palette.Hex(0x4A3A56));
                    _p.Box(0, -12, 62, 48, Palette.Hex(0x4A3A56), 9);
                    _p.Circle(0, -6, 8, Yellow);
                    _p.Line(0, -8, 0, -22, 4, Yellow);
                    break;
                case RainbowEnding.FeelingBlue:
                    _p.F = f.Move(-4, -76, 0, 0.72f);
                    Man(0f, Mood.Blue, 0f);
                    break;
                case RainbowEnding.HideAndSeek:
                    for (int i = 0; i < 2; i++) {
                        _p.Circle(-14 + i * 30, 4, 12, Color.White);
                        _p.Circle(-10 + i * 30, 4, 5.5f, Palette.Ink);
                    }
                    break;
                case RainbowEnding.FiredUp:
                    _p.F = f.Move(-16, 0, 0, 0.72f);
                    Dragon(0f, 1f, 1f);
                    _p.F = f.Move(14, -126, 0, 0.72f);
                    Dragon(0f, 1f, 1f);
                    break;
                default:
                    _p.F = f.Move(0, 0, 0, 0.68f);
                    _art.Moon();
                    break;
            }
            _p.F = f;
        }

        /// <summary>For the map: a small planet with a rainbow on it.</summary>
        public void Planet(float t, float radius) {
            Frame f = _p.F;
            for (int i = 0; i < 4; i++) _p.Arc(0, radius - 24, 0.05f, MathF.PI - 0.05f, 108 - i * 15, 8, ColorOf((Hue)(i + 1)));
            _p.Circle(0, 0, radius, Palette.Hex(0xB58BC4));
            if (!_p.IsFlat) {
                _p.Circle(0, 0, radius - 24, Palette.Hex(0x9670AB));
                _p.Circle(0, 0, 90, Palette.Hex(0x6E5088));
            }
            _p.F = f.Move(-16, radius - 7, 0, 0.5f);
            Man(t, Mood.Calm, 0f);
            _p.F = f.Move(76, radius - 30, 0.42f, 0.42f);
            Pot(t, true);
            _p.F = f;
        }

        public static readonly Color Red = Palette.Hex(0xE8413C), Yellow = Palette.Hex(0xFFD23F), Green = Palette.Hex(0x3FB56B), Blue = Palette.Hex(0x2E8FD9);
        private readonly Pen _p;
        private readonly Sprites _art;
    }
}
