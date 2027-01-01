using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class FlightSprites {
        public void Icon(Stunt move) {
            Frame f = _p.F;
            switch (move) {
                case Stunt.NoseDown:
                case Stunt.NoseUp:
                    _p.F = f.Move(0, 0, move == Stunt.NoseDown ? 0.55f : -0.55f, 0.84f);
                    Small();
                    break;
                case Stunt.Shake:
                    _p.F = f.Move(0, 0, 0, 0.7f);
                    Small();
                    _p.F = f;
                    for (int i = -1; i <= 1; i += 2) {
                        _p.Line(-22, i * 30, 0, i * 36, 3.5f, Palette.Ink);
                        _p.Line(0, i * 36, 22, i * 30, 3.5f, Palette.Ink);
                    }
                    break;
                case Stunt.Sign:
                    _p.F = f.Move(0, 0, 0, 0.86f);
                    Sign(1f);
                    break;
                case Stunt.Exit:
                    _p.Box(0, 0, 44, 70, _white, 10);
                    _p.Box(0, 16, 26, 22, _wall, 7);
                    _p.Line(-10, -12, 10, -12, 6, Palette.Red);
                    break;
                default:
                    _p.F = f.Move(0, -22, 0, 1.15f);
                    Salad();
                    break;
            }
            _p.F = f;
        }

        public void Icon(FlightEnding ending) {
            Frame f = _p.F;
            switch (ending) {
                case FlightEnding.SmoothLanding:
                    _p.Box(0, -38, 100, 26, Palette.Hex(0x4B4468));
                    for (int i = 0; i < 3; i++) _p.Box(-32 + i * 32, -34, 18, 4, Palette.LavaHot);
                    _p.F = f.Move(0, 2, 0, 0.86f);
                    Small();
                    Wheels(1f);
                    break;
                case FlightEnding.FreshAir:
                    _p.F = f.Move(-10, -4, 0, 0.92f);
                    _p.Line(-40, -50, -6, 0, 13, _yellow);
                    GiraffeHead(0.4f, Mood.Windy);
                    break;
                case FlightEnding.FreeFall:
                    _p.F = f.Move(0, -26, 0, 0.42f);
                    Parachute(Palette.Red);
                    _p.F = f.Move(0, -42, 0, 0.26f);
                    Captain(0f, false);
                    break;
                case FlightEnding.NoRefills:
                    _p.F = f.Move(0, -6, 0, 0.38f);
                    Parachute(Palette.Hex(0x4B7BE0));
                    _p.F = f.Move(0, -42, 0, 0.38f);
                    Cart(0f, false);
                    break;
                case FlightEnding.DoubleEspresso:
                    _p.F = f.Move(-4, -42, 0, 0.52f);
                    Kid(0.1f, 0f, 1f);
                    _p.F = f.Move(32, -12);
                    Cup(0, 0);
                    break;
                case FlightEnding.UnaccompaniedMinor:
                    _p.F = f.Move(-2, -104, 0, 0.92f);
                    Kid(0f, 0f, 0f, false);
                    _p.F = f.Move(-2, 1, 0, 0.92f);
                    CaptainHat();
                    break;
                case FlightEnding.SpaDay:
                    _p.F = f.Move(-4, -8, 0, 1.15f);
                    _p.Circle(0, 0, 28, Palette.Skin);
                    Spa();
                    _p.Oval(-1, -11, 11, 6, _gray, 0.25f);
                    _p.Oval(16, -11, 11, 6, _gray, -0.25f);
                    break;
                case FlightEnding.FoodFight:
                    Splat(-12, -10, 22, Palette.Leaf);
                    Splat(20, 20, 13, Palette.Red);
                    _p.F = f.Move(8, -2, 0.7f, 0.8f);
                    Salad();
                    break;
                case FlightEnding.FrequentFlyers:
                    foreach (var (x, y) in ((float, float)[])[(12, 2), (-20, 24), (-20, -20)]) {
                        _p.F = f.Move(x, y - 4, 0, 0.4f);
                        Goose(0.2f);
                    }
                    break;
                case FlightEnding.Convertible:
                    _p.Box(0, -40, 110, 34, _white, 8);
                    _p.Line(-6, -44, -6, 0, 13, _yellow);
                    _p.F = f.Move(-6, 4, 0, 0.85f);
                    GiraffeHead(0f, Mood.Cool);
                    break;
                case FlightEnding.AirSick:
                    _p.Line(-14, -60, -12, -4, 15, _yellow);
                    _p.F = f.Move(-12, -2);
                    GiraffeHead(0f, Mood.Sick);
                    break;
                case FlightEnding.Submarine:
                    _p.Box(0, -14, 110, 80, Palette.Water);
                    _p.F = f.Move(0, -14, 0, 0.8f);
                    Small();
                    _p.F = f;
                    _p.Line(4, 6, 4, 36, 4, Palette.Ink);
                    _p.Line(4, 36, 18, 36, 5, Palette.Ink);
                    break;
                case FlightEnding.SeventhHeaven:
                    _p.F = f.Move(-4, -32, 0, 0.42f);
                    Cumulus(Color.White);
                    _p.F = f.Move(0, 0, 0, 0.72f);
                    Small();
                    _p.F = f;
                    Halo(6, 32, 18);
                    break;
                default:
                    _p.F = f.Move(0, 0, 0, 0.62f);
                    Small();
                    _p.F = f;
                    _p.Arc(0, 0, 0.35f, MathF.PI - 0.1f, 38, 4, Palette.Ink);
                    _p.Arc(0, 0, MathF.PI + 0.35f, MathF.Tau - 0.1f, 38, 4, Palette.Ink);
                    _p.Triangle(-46, 2, -28, 2, -38, -13, Palette.Ink, 1);
                    _p.Triangle(46, -2, 28, -2, 38, 13, Palette.Ink, 1);
                    break;
            }
            _p.F = f;
        }

        /// <summary>Cucumber and a towel, on a head with its middle at the origin.</summary>
        public void Spa() {
            for (int i = 0; i < 2; i++) {
                _p.Circle(-2 + i * 20, 5, 10, Palette.Hex(0x4FA85A));
                _p.Circle(-2 + i * 20, 5, 7.5f, Palette.Hex(0xD6F2B4));
            }
            _p.Box(-2, 24, 58, 18, Palette.Hex(0xF7A6C0), 9);
            _p.Circle(-6, 37, 16, Palette.Hex(0xF7A6C0));
        }
        public void Splat(float x, float y, float r, Color c) {
            _p.Circle(x, y, r, c);
            for (int i = 0; i < 6; i++) {
                float a = i * 1.05f + x, d = r * (1.15f + 0.25f * (i % 3));
                _p.Circle(x + MathF.Cos(a) * d, y + MathF.Sin(a) * d, r * (0.2f + 0.08f * (i % 2)), c);
            }
            _p.Line(x, y, x + r * 0.2f, y - r * 1.6f, r * 0.22f, c);
        }
        public void Halo(float x, float y, float r) {
            for (int i = 0; i < 20; i++) {
                float a = i * MathF.Tau / 20f, b = (i + 1) * MathF.Tau / 20f;
                _p.Line(x + MathF.Cos(a) * r, y + MathF.Sin(a) * r * 0.3f, x + MathF.Cos(b) * r, y + MathF.Sin(b) * r * 0.3f, r * 0.13f, Palette.LavaHot);
            }
        }
        /// <summary>For the map: a small planet with a plane that never lands.</summary>
        public void Planet(float t, float radius) {
            Frame f = _p.F;
            float a = t * 0.35f, over = MathF.Cos(a);
            _p.Circle(0, 0, radius, Palette.Hex(0xE0607E));
            if (!_p.IsFlat) {
                _p.Circle(0, 0, radius - 24, Palette.Hex(0xB8436F));
                _p.Circle(0, 0, 90, Palette.Hex(0x8E3163));
            }
            _p.F = f.Move(-90, 78, 0, 0.62f);
            Cumulus(_white);
            _p.F = f.Move(96, -82, 0, 0.5f, true);
            Cumulus(_white);
            _p.F = f.Move(MathF.Sin(a) * 60f, radius + 8 + over * 10f, MathF.Sin(a * 3f) * 0.08f, 2.9f);
            Small();
            _p.F = f;
        }
    }
}
