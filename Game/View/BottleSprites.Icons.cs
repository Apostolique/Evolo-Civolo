using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class BottleSprites {
        /// <summary>The bottle with its cap on, in a circle with a radius of 50.</summary>
        public void Small(float t, float water, float fizz = 0f, bool cap = true, float scale = 0.155f) {
            Frame f = _p.F;
            _p.F = f.Move(0, 0, 0, scale);
            Bottle(t, water, 0f, 0f, fizz);
            if (cap) {
                _p.F = _p.F.Move(0, Mouth);
                Cap(0f);
            }
            _p.F = f;
        }

        public void Icon(Fiddle move) {
            Frame f = _p.F;
            switch (move) {
                case Fiddle.Twist:
                    _p.F = f.Move(0, -24, 0, 0.72f);
                    Cap(0f);
                    _p.F = f;
                    _p.Arc(0, 8, 0.5f, MathF.PI - 0.5f, 30, 3.5f, Palette.Ink);
                    _p.Triangle(34, 32, 18, 26, 32, 14, Palette.Ink, 1);
                    break;
                case Fiddle.TipLeft:
                case Fiddle.TipRight:
                    _p.F = f.Move(0, 0, move == Fiddle.TipLeft ? -1.1f : 1.1f, 0.94f);
                    Small(0f, 3f);
                    break;
                case Fiddle.Shake:
                    Small(0f, 3f);
                    for (int i = -1; i <= 1; i += 2) {
                        _p.Line(i * 30, 22, i * 36, 0, 3.5f, Palette.Ink);
                        _p.Line(i * 36, 0, i * 30, -22, 3.5f, Palette.Ink);
                    }
                    break;
                default:
                    _p.F = f.Move(0, -8, 0, 0.9f);
                    Tablet(0.2f);
                    break;
            }
            _p.F = f;
        }

        public void Icon(BottleEnding ending) {
            Frame f = _p.F;
            switch (ending) {
                case BottleEnding.OneSmallSlime:
                    _p.F = f.Move(0, -62, 0, 0.72f);
                    Moon(0f, 0f);
                    _p.F = f.Move(-8, 5, 0, 0.44f);
                    Snail(0f, 0f, SnailMood.Happy);
                    _p.F = f.Move(-32, 2, 0, 0.42f);
                    Flag(0f);
                    break;
                case BottleEnding.Butterfingers:
                    _p.F = f.Move(-16, 14, 0, 0.5f);
                    Head(Vector2.Zero, 0f, 1f, FlowerMood.Oops);
                    _p.F = f.Move(18, -14, 2.3f, 0.66f);
                    Small(0f, 3f);
                    break;
                case BottleEnding.FindersKeepers:
                    _p.F = f.Move(0, 6, 1.45f, 0.95f);
                    Small(0f, 4f);
                    _p.F = f.Move(0, -6, 0, 0.5f);
                    CatHead(0, 0, true, 0f);
                    break;
                case BottleEnding.CatPerson:
                    _p.F = f.Move(0, -8, 0, 0.62f);
                    CatHead(0, 0, false, 0.8f);
                    _p.F = f;
                    for (int i = 0; i < 3; i++) _art.Drop(-28 + i * 27, 32 - i % 2 * 9, 11);
                    break;
                case BottleEnding.SkinnyDip:
                    _p.Box(0, -24, 110, 56, _water);
                    _p.F = f.Move(-6, -8, 0, 0.56f);
                    Snail(0f, 0f, SnailMood.Happy);
                    _p.F = f;
                    _p.Box(0, -32, 110, 40, _water);
                    break;
                case BottleEnding.BubbleBath:
                    _p.F = f.Move(-4, -14, 0, 0.56f);
                    Snail(0f, 0f, SnailMood.Happy);
                    _p.F = f.Move(0, -42, 0, 0.42f);
                    Foam(0f, 104, 78);
                    break;
                case BottleEnding.PartyPopper:
                    _p.F = f.Move(0, -32, 0, 0.9f);
                    Small(0f, 2f, 0.6f, false);
                    _p.F = f.Move(0, 6, 0, 0.3f);
                    Foam(0f, 50, 70);
                    _p.F = f.Move(4, 26, 0.5f, 0.32f);
                    Cap(0f);
                    break;
                case BottleEnding.Pop:
                    _p.Sb.FillStar(_p.F.Origin, 9, 44f * f.Scale, 24f * f.Scale, _p.IsFlat ? Palette.Hex(0xB3A4DE) : Palette.LavaHot, 2f);
                    _p.F = f.Move(0, 0, 0.4f, 0.62f);
                    Small(0f, 2f, 1f);
                    break;
                case BottleEnding.Beanstalk:
                    _p.F = f.Move(26, 22, 0, 0.24f);
                    Moon(0f, 0f);
                    _p.F = f;
                    _p.Line(-14, -60, -10, 4, 6, Palette.Hex(0x58C46B));
                    _p.Oval(-28, -26, 15, 7, Palette.Hex(0x58C46B), -0.4f);
                    _p.Oval(4, -36, 15, 7, Palette.Hex(0x58C46B), 0.4f);
                    _p.F = f.Move(-10, 6, 0, 0.42f);
                    Head(Vector2.Zero, 0f, 1f, FlowerMood.Happy);
                    break;
                case BottleEnding.JetWash:
                    _p.F = f.Move(-8, -38, 0, 0.66f);
                    Snail(0f, 0f, SnailMood.Dizzy);
                    _p.F = f.Move(-10, 8, 0, 0.28f);
                    Foam(0f, 60, 60);
                    break;
                case BottleEnding.ShortTrip:
                    _p.Arc(4, -24, 0.3f, MathF.PI, 34, 3, Palette.Ink);
                    _p.F = f.Move(28, -14, 2.6f, 0.62f);
                    Small(0f, 2f);
                    break;
                case BottleEnding.SelfPropelled:
                    _p.F = f.Move(-44, -6, 0, 0.3f);
                    Foam(0f, 46, 50);
                    _p.F = f.Move(4, -20, -0.25f, 0.62f);
                    Snail(0f, 0f, SnailMood.Happy);
                    break;
                case BottleEnding.Heartburn:
                    _p.F = f.Move(0, -4, 0, 0.56f);
                    Head(Vector2.Zero, 0f, 1f, FlowerMood.Ill);
                    _p.F = f;
                    _p.Circle(26, 30, 8, Color.White);
                    _p.Circle(36, 14, 5, Color.White);
                    break;
                default:
                    _p.Arc(0, -22, 0f, MathF.PI, 15, 15, Palette.LavaHot);
                    for (int i = 0; i < 5; i++) {
                        float a = MathF.PI * (i + 0.5f) / 5f;
                        _p.Line(MathF.Cos(a) * 40, -22 + MathF.Sin(a) * 40, MathF.Cos(a) * 48, -22 + MathF.Sin(a) * 48, 4, Palette.LavaHot);
                    }
                    _p.Box(0, -38, 110, 32, Palette.Hex(0xB5653F));
                    break;
            }
            _p.F = f;
        }

        /// <summary>For the map: a small planet with the bottle on it, and someone on the way up.</summary>
        public void Planet(float t, float radius) {
            Frame f = _p.F;
            _p.Circle(0, 0, radius, Palette.Hex(0xC8683F));
            if (!_p.IsFlat) {
                _p.Circle(0, 0, radius - 24, Palette.Hex(0x9A4A3B));
                _p.Circle(0, 0, 90, Palette.Hex(0x713343));
            }
            _p.F = f.Move(0, radius + 92, MathF.Sin(t * 1.3f) * 0.04f, 2.15f);
            Small(t, 3f);
            float up = (t * 0.06f) % 1f;
            _p.F = f.Move(-35, radius + 12 + up * 96, -MathF.PI / 2f, 0.66f);
            Snail(t, 1f);
            _p.F = f;
        }
    }
}
