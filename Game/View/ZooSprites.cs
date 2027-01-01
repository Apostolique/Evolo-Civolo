using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>A small zoo, whoever is in it, and what they think about.</summary>
    public class ZooSprites {
        public ZooSprites(Pen pen, Sprites art) {
            _p = pen;
            _art = art;
        }

        public enum Mood { Calm, Happy, Asleep, InLove, Chewing, Greedy, Scared, Cross }

        private void Eyes(float x, float y, float apart, float r, Mood mood, bool onDark = false) {
            Color lid = onDark ? Palette.Cream : Palette.Ink;
            if (_p.IsFlat) return;
            for (int i = 0; i < 2; i++) {
                float at = x + i * apart;
                switch (mood) {
                    case Mood.Asleep:
                        _p.Arc(at, y + r * 0.3f, MathF.PI * 1.1f, MathF.PI * 1.9f, r * 0.9f, MathF.Max(1.5f, r * 0.24f), lid);
                        break;
                    case Mood.Happy or Mood.Chewing:
                        _p.Arc(at, y - r * 0.5f, 0.25f, MathF.PI - 0.25f, r * 0.9f, MathF.Max(1.5f, r * 0.26f), lid);
                        break;
                    case Mood.InLove:
                        Frame f = _p.F;
                        _p.F = f.Move(at, y, 0f, r / 24f);
                        _art.Heart(1f, Palette.Red);
                        _p.F = f;
                        break;
                    default:
                        float wide = mood is Mood.Greedy or Mood.Scared ? 1.25f : 1f;
                        _p.Circle(at, y, r * wide, Color.White);
                        _p.Circle(at + r * 0.25f, y, r * (mood == Mood.Scared ? 0.35f : 0.62f), Palette.Ink);
                        if (mood != Mood.Scared) _p.Circle(at + r * 0.45f, y + r * 0.25f, r * 0.22f, Color.White);
                        if (mood == Mood.Cross) _p.Line(at - r, y + r * (i == 0 ? 1.5f : 0.8f), at + r, y + r * (i == 0 ? 0.8f : 1.5f), r * 0.28f, Palette.Ink);
                        break;
                }
            }
        }

        /// <summary>Looks to the right. She's 340 tall and her trunk starts at (176, 236).</summary>
        /// <param name="tip">Where the end of her trunk is.</param>
        public void Elephant(float t, Mood mood, Vector2 tip, float run, bool ate = false) {
            Color skin = Palette.Hex(0x9A95D6), dark = Palette.Hex(0x7F79C0), light = Palette.Hex(0xB5B1E8);
            float breathe = MathF.Sin(t * (mood == Mood.Asleep ? 1.4f : 2.2f)) * 4f, step = MathF.Sin(t * 13f) * run;
            _p.Line(-132, 190, -164, 110 + breathe, 7, dark);
            _p.Circle(-165, 106 + breathe, 12, dark);
            for (int i = 0; i < 2; i++) _p.Line(-62 + i * 120, 110, -62 + i * 120 - step * 26, 28 + MathF.Max(0f, step) * 16, 31, dark);
            _p.Oval(-22, 186, 142, 108 + breathe * 0.6f, skin);
            for (int i = 0; i < 2; i++) {
                float x = -98 + i * 136 + step * 26;
                _p.Line(-98 + i * 136, 110, x, 30 + MathF.Max(0f, -step) * 16, 34, skin);
                if (!_p.IsFlat) for (int k = -1; k <= 1; k++) _p.Oval(x + k * 20, 4 + MathF.Max(0f, -step) * 16, 9, 8, light);
            }
            if (ate && !_p.IsFlat) {
                Frame f = _p.F;
                _p.Oval(-30, 176, 62, 40, light);
                _p.F = f.Move(-34, 166, 0.2f, 1.1f);
                Key();
                _p.F = f;
            }
            _p.Circle(112, 244, 84, skin);
            Trunk(tip, skin, dark, mood == Mood.Chewing);
            if (!_p.IsFlat) _p.Oval(172, 196, 13, 24, Palette.Cream, 0.5f);
            float flap = MathF.Sin(t * 3f) * (mood == Mood.Scared ? 0.25f : 0.07f);
            _p.Oval(38, 240, 62, 84, dark, flap);
            _p.Oval(42, 238, 44, 64, Palette.Hex(0xF2A9C4), flap);
            Eyes(124, 268, 42, 12, mood);
            if (!_p.IsFlat) _p.Oval(118, 236, 16, 10, Palette.Hex(0xF2A9C4));
        }
        private void Trunk(Vector2 tip, Color skin, Color dark, bool eats) {
            Vector2 a = new(166, 236), b = new(MathF.Max(222, (a.X + tip.X) * 0.5f + 44), tip.Y > a.Y ? a.Y + 10 : a.Y - 6);
            Vector2 was = a;
            for (int i = 1; i <= 12; i++) {
                float p = i / 12f;
                Vector2 at = Vector2.Lerp(Vector2.Lerp(a, b, p), Vector2.Lerp(b, tip, p), p);
                _p.Line(was.X, was.Y, at.X, at.Y, 30 - 17 * p, skin);
                if (!_p.IsFlat && i % 2 == 0 && i < 12) {
                    Vector2 side = Vector2.Normalize(new Vector2(was.Y - at.Y, at.X - was.X)) * (20 - 12 * p);
                    _p.Line(at.X - side.X, at.Y - side.Y, at.X + side.X, at.Y + side.Y, 2.2f, dark);
                }
                was = at;
            }
            if (eats) for (int i = -2; i <= 2; i++) _p.Line(tip.X, tip.Y, tip.X + 10 + i * 9, tip.Y + 34 - MathF.Abs(i) * 5, 3, Palette.Hex(0xD9A441));
        }

        /// <summary>Looks to the right.</summary>
        public void Keeper(float t, Mood mood, bool bathes, float run, float fright) {
            Color shirt = Palette.Hex(0xE0A458);
            if (bathes) _art.Body(t, Palette.Skin, Palette.Red, 0f, 0f);
            else _art.Body(t, shirt, Palette.Hex(0x6B4A3A), run, fright);
            if (!bathes && !_p.IsFlat) {
                _p.Box(-12, 74, 14, 12, Palette.Hex(0xC78B40), 3);
                _p.Box(0, 42, 52, 9, Palette.Hex(0x6B4A3A));
            }
            if (mood == Mood.Asleep && !_p.IsFlat) {
                _p.Oval(9, 116, 18, 8, Palette.Skin);
                Eyes(1, 118, 15, 6, mood);
            }
            _p.Oval(15, 103, 15, 6, Palette.Hex(0xF3EEFA), -0.12f);
            _p.Circle(19, 110, 6.5f, Palette.Hex(0xE58F72));
            if (bathes) {
                // With his eyes shut, because of the shampoo.
                if (!_p.IsFlat) _p.Oval(9, 120, 20, 7, Palette.Cream);
                for (int i = 0; i < 6; i++) _p.Circle(-22 + i * 10, 134 + MathF.Sin(i * 1.3f) * 9 + MathF.Sin(t * 3f + i) * 2f, 14, i % 2 == 0 ? Palette.Cream : Palette.Ice);
                return;
            }
            _p.Box(2, 133, 78, 9, Palette.Hex(0xC78B40), 4);
            _p.Box(0, 146, 48, 24, shirt, 10);
            if (!_p.IsFlat) _p.Box(0, 140, 48, 7, Palette.Hex(0x6B4A3A));
        }
        public void Clothes() {
            _p.Box(0, 12, 96, 24, Palette.Hex(0x6B4A3A), 9);
            _p.Box(0, 32, 88, 20, Palette.Hex(0xE0A458), 8);
            _p.Box(4, 47, 78, 9, Palette.Hex(0xC78B40), 4);
            _p.Box(2, 58, 46, 20, Palette.Hex(0xE0A458), 9);
        }

        /// <summary>Looks to the left.</summary>
        public void Magpie(float t, Mood mood, float flap) {
            Color black = Palette.Hex(0x2E2A55), blue = Palette.Hex(0x3F7BD1);
            _p.Line(24, 34, 84, 16, 9, blue);
            _p.Line(24, 30, 72, 6, 7, black);
            for (int i = -1; i <= 1; i += 2) _p.Line(i * 7 + 4, 14, i * 9, 0, 3, Palette.Hex(0x8A4B38));
            _p.Oval(2, 38, 38, 28, black, -0.3f);
            _p.Oval(-6, 30, 24, 19, Palette.Cream, -0.3f);
            if (flap > 0.05f) {
                float a = MathF.Sin(t * 26f);
                _p.Triangle(-10, 46, 30, 46, 34, 50 + 62 * a, Palette.Cream, 7);
                _p.Triangle(-4, 46, 30, 46, 52, 50 + 48 * a, blue, 6);
            } else _p.Oval(16, 40, 27, 14, blue, -0.35f);
            _p.Triangle(-46, 76, -44, 62, -78, 64, Palette.LavaHot, 3);
            _p.Circle(-28, 70, 24, black);
            Eyes(-41, 76, 18, 7, mood, true);
        }
        public void Nest() {
            _p.Oval(0, 16, 62, 26, Palette.Hex(0xA8713A));
            if (_p.IsFlat) return;
            for (int i = 0; i < 9; i++) _p.Line(-54 + i * 12, 8 + i % 3 * 6, -36 + i * 12, 30 - i % 2 * 9, 3, i % 2 == 0 ? Palette.Hex(0xD9A441) : Palette.Hex(0x7A4E2A));
        }

        /// <summary>Hangs from the branch, which is at 0.</summary>
        public void Sloth(float t, Mood mood, bool towel) {
            Color fur = Palette.Hex(0xA9805C), dark = Palette.Hex(0x86623F);
            float sway = MathF.Sin(t * 0.9f) * 4f;
            for (int i = -1; i <= 1; i += 2) {
                _p.Line(i * 46, 6, i * 40 + sway, -64, 14, dark);
                for (int k = -1; k <= 1; k++) _p.Line(i * 46 + k * 9, 4, i * 46 + k * 9, 17, 3.5f, Palette.Cream);
            }
            _p.Oval(sway, -80, 66, 42, fur);
            _p.Oval(sway + 8, -74, 40, 24, Palette.Hex(0xC7A17C));
            if (towel) {
                _p.Box(sway + 6, -50, 86, 17, Palette.Hex(0xF2607E), 7);
                if (!_p.IsFlat) for (int i = -1; i <= 1; i++) _p.Box(sway + 6 + i * 26, -50, 9, 17, Palette.Cream);
            }
            _p.Circle(-58 + sway, -106, 36, fur);
            _p.Oval(-62 + sway, -108, 28, 25, Palette.Cream);
            if (!_p.IsFlat) {
                for (int i = 0; i < 2; i++) _p.Oval(-76 + i * 26 + sway, -106, 10, 7, dark, i == 0 ? 0.5f : -0.5f);
                _p.Oval(-64 + sway, -116, 7, 5, Palette.Ink);
                _p.Arc(-64 + sway, -116, MathF.PI * 1.15f, MathF.PI * 1.85f, 11, 2.2f, Palette.Ink);
            }
            Eyes(-76 + sway, -105, 26, 6, mood);
        }

        /// <summary>Looks to the left.</summary>
        public void Mouse(float t, Mood mood, bool cap) {
            Color fur = Palette.Hex(0xB9B4CC), dark = Palette.Hex(0x8F83A8), pink = Palette.Hex(0xF2A9C4);
            _p.Arc(40, 16, -1.4f, 1.9f, 20, 3, pink);
            _p.Oval(6, 24, 26, 25, fur);
            for (int i = -1; i <= 1; i += 2) _p.Oval(i * 14, 4, 13, 6, pink);
            _p.Circle(-20, 74, 17, dark);
            _p.Circle(22, 74, 19, fur);
            _p.Circle(22, 74, 11, pink);
            _p.Oval(-4, 54, 29, 24, fur);
            _p.Circle(-33, 50, 5.5f, pink);
            Eyes(-16, 60, 18, 6.5f, mood);
            if (!_p.IsFlat) for (int i = -1; i <= 1; i += 2) _p.Line(-22, 48 + i * 3, 2, 48 + i * 8, 1.3f, dark);
            if (cap) {
                _p.Oval(0, 80, 30, 13, Palette.Red);
                _p.Circle(0, 90, 9, Palette.Cream);
            }
        }
        public void Flower() {
            _p.Line(0, 0, 0, 34, 3, Palette.Leaf);
            for (int i = 0; i < 5; i++) _p.Circle(MathF.Cos(i * 1.257f) * 11, 42 + MathF.Sin(i * 1.257f) * 11, 8.5f, Palette.Hex(0xF2607E));
            _p.Circle(0, 42, 7, Palette.LavaHot);
        }

        public void Key() {
            _p.Hoop(-20, 12, 17, 8, Palette.LavaHot);
            _p.Line(-4, 12, 36, 12, 5.5f, Palette.LavaHot);
            _p.Line(22, 12, 22, -3, 5, Palette.LavaHot);
            _p.Line(35, 12, 35, -1, 5, Palette.LavaHot);
        }
        public void Sandwich() {
            _p.Box(0, 9, 74, 16, Palette.Hex(0xE8B06A), 7);
            _p.Box(0, 18, 80, 7, Palette.Hex(0xF28B82), 3);
            for (int i = -2; i <= 2; i++) _p.Circle(i * 17, 23, 10, Palette.Leaf);
            _p.Box(0, 28, 76, 7, Palette.LavaHot, 2);
            _p.Box(0, 42, 74, 22, Palette.Hex(0xE8B06A), 11);
            if (!_p.IsFlat) for (int i = -1; i <= 1; i++) _p.Oval(i * 20, 46 - MathF.Abs(i) * 2, 4, 2.5f, Palette.Cream, 0.4f);
        }
        public void LunchBox() {
            _p.Arc(0, 52, 0.1f, MathF.PI - 0.1f, 22, 5, Palette.Hex(0xB02C35));
            _p.Box(0, 28, 96, 56, Palette.Red, 9);
            if (_p.IsFlat) return;
            _p.Box(0, 38, 96, 6, Palette.Hex(0xB02C35));
            _p.Box(0, 38, 18, 14, Palette.Cream, 3);
        }

        /// <summary>The bars in front of her. The door goes up.</summary>
        public void Bars(float open) {
            Color steel = Palette.Hex(0x56508C), light = Palette.Hex(0x7770B3);
            for (int i = 0; i < 6; i++) _p.Line(-174 + i * 52, 12, -174 + i * 52, 430, 7, steel);
            float up = 300 * open;
            for (int i = 0; i < 2; i++) _p.Line(112 + i * 88, 14 + up, 112 + i * 88, 424 + up * 0.35f, 7, light);
            _p.Box(156, 118 + up, 100, 15, light, 5);
            _p.Box(156, 330 + up * 0.7f, 100, 15, light, 5);
            _p.Box(0, 440, 412, 34, steel, 9);
            _p.Box(0, 6, 412 - 96 * open, 20, steel, 7);
            if (open > 0.2f) return;
            _p.Hoop(158, 152, 18, 7, Palette.Hex(0xB9B4CC));
            _p.Box(158, 126, 50, 42, Palette.LavaHot, 8);
            if (_p.IsFlat) return;
            _p.Circle(158, 130, 6, Palette.Ink);
            _p.Line(158, 128, 158, 116, 3, Palette.Ink);
        }
        public void Bench() {
            Color wood = Palette.Hex(0xB0663F), dark = Palette.Hex(0x8A4B38);
            for (int i = -1; i <= 1; i += 2) _p.Line(i * 92, 70, i * 98, 4, 8, Palette.Hex(0x56508C));
            _p.Box(0, 140, 236, 24, wood, 8);
            for (int i = -1; i <= 1; i += 2) _p.Line(i * 84, 80, i * 84, 140, 6, dark);
            _p.Box(0, 80, 252, 24, wood, 8);
            if (!_p.IsFlat) _p.Box(0, 72, 252, 8, dark, 4);
        }
        public void Stump() {
            _p.Box(0, 24, 104, 50, Palette.Hex(0x8A4B38), 10);
            _p.Oval(0, 48, 54, 13, Palette.Hex(0xE0A877));
        }

        public void Icon(Thought thought) {
            Frame f = _p.F;
            switch (thought) {
                case Thought.Lunch:
                    _p.F = f.Move(0, -26);
                    Sandwich();
                    break;
                case Thought.Shiny:
                    _p.F = f.Move(-9, -14, -0.35f, 1.15f);
                    Key();
                    _p.F = f;
                    if (!_p.IsFlat) for (int i = 0; i < 3; i++) _p.Sb.FillStar(f.At(-30 + i * 32, 30 - i % 2 * 10), 4, (i == 1 ? 9 : 12) * f.Scale, 4 * f.Scale, Palette.Hex(0xE59E1F));
                    break;
                case Thought.Bath:
                    _p.Box(0, -12, 82, 34, Palette.Hex(0x3FA7D6), 15);
                    _p.Box(0, 6, 94, 10, Palette.Hex(0x2B7FB0), 5);
                    for (int i = -1; i <= 1; i += 2) _p.Circle(i * 24, -31, 6, Palette.Hex(0x2B7FB0));
                    for (int i = 0; i < 4; i++) _p.Circle(-29 + i * 18, 15 + i % 2 * 7, 12, i % 2 == 0 ? Palette.Hex(0xBFE3F5) : Palette.Hex(0x8FD0EA));
                    _p.Circle(20, 36, 7, Palette.Hex(0xBFE3F5));
                    break;
                case Thought.Nap:
                    _p.F = f.Move(-16, -12, 0, 1.5f);
                    _art.Zed(1f, Palette.Hex(0x6E5FAB));
                    _p.F = f.Move(20, 16, 0.1f, 1f);
                    _art.Zed(1f, Palette.Hex(0x8C7BC9));
                    break;
                default:
                    _p.F = f.Move(0, 0, 0, 1.7f);
                    _art.Heart(1f, Palette.Red);
                    break;
            }
            _p.F = f;
        }
        /// <summary>Only a face, about 50 wide.</summary>
        public void Face(Head head) {
            switch (head) {
                case Head.Keeper:
                    _p.Circle(0, 0, 22, Palette.Skin);
                    _p.Box(0, 15, 56, 7, Palette.Hex(0xC78B40), 3);
                    _p.Box(0, 24, 34, 15, Palette.Hex(0xE0A458), 6);
                    _p.Oval(0, -9, 13, 5, Palette.Cream);
                    Eyes(-8, 3, 16, 4.5f, Mood.Calm);
                    break;
                case Head.Magpie:
                    _p.Circle(0, 0, 22, Palette.Hex(0x2E2A55));
                    _p.Oval(0, -14, 13, 8, Palette.Cream);
                    _p.Triangle(-7, -1, 7, -1, 0, -17, Palette.LavaHot, 2);
                    Eyes(-9, 6, 18, 5.5f, Mood.Calm);
                    break;
                case Head.Elephant:
                    for (int i = -1; i <= 1; i += 2) _p.Oval(i * 23, 4, 14, 19, Palette.Hex(0x7F79C0));
                    _p.Circle(0, 2, 20, Palette.Hex(0x9A95D6));
                    _p.Line(0, -6, 2, -28, 7, Palette.Hex(0x9A95D6));
                    Eyes(-9, 6, 18, 4.5f, Mood.Calm);
                    break;
                case Head.Sloth:
                    _p.Circle(0, 0, 23, Palette.Hex(0xA9805C));
                    _p.Oval(0, -2, 18, 16, Palette.Cream);
                    if (!_p.IsFlat) for (int i = -1; i <= 1; i += 2) _p.Oval(i * 9, 0, 7, 5, Palette.Hex(0x86623F));
                    Eyes(-9, 1, 18, 4, Mood.Calm);
                    if (!_p.IsFlat) _p.Oval(0, -8, 4, 3, Palette.Ink);
                    break;
                default:
                    for (int i = -1; i <= 1; i += 2) {
                        _p.Circle(i * 19, 17, 14, Palette.Hex(0xB9B4CC));
                        _p.Circle(i * 19, 17, 8, Palette.Hex(0xF2A9C4));
                    }
                    _p.Circle(0, 0, 20, Palette.Hex(0xB9B4CC));
                    Eyes(-7, 3, 14, 4.5f, Mood.Calm);
                    _p.Circle(0, -8, 4, Palette.Hex(0xF2607E));
                    break;
            }
        }
        public void Icon(Notion move) {
            Frame f = _p.F;
            _p.F = f.Move(-20, 15, 0, 0.82f);
            Face(Zoo.From(move));
            _p.F = f.Move(21, -17, 0, 0.98f);
            Face(Zoo.To(move));
            _p.F = f;
            if (_p.IsFlat) return;
            _p.Arc(-4, -4, 0.35f, 1.1f, 36, 3, Palette.Ink);
            _p.Triangle(34, 15, 24, 9, 34, 4, Palette.Ink, 1);
        }
        public void Icon(ZooEnding ending) {
            Frame f = _p.F;
            switch (ending) {
                case ZooEnding.MakingASplash:
                    _p.F = f.Move(0, 2, 0, 1.25f);
                    Face(Head.Elephant);
                    _p.F = f;
                    for (int i = -2; i <= 2; i++) _p.Circle(i * 18, -40 + MathF.Abs(i) * 5, 14, Palette.Water);
                    for (int i = -1; i <= 1; i += 2) _art.Drop(i * 36, 20, 7);
                    break;
                case ZooEnding.Eek:
                    _p.F = f.Move(0, -4, 0, 1.25f);
                    Face(Head.Mouse);
                    break;
                case ZooEnding.SomethingInTheWater:
                    _p.F = f.Move(4, -34, 0, 0.8f);
                    Mouse(0f, Mood.Happy, true);
                    _p.F = f;
                    for (int i = -2; i <= 2; i++) _p.Circle(i * 18, -38 + MathF.Abs(i) * 5, 15, Palette.Water);
                    break;
                case ZooEnding.Occupied:
                    _p.F = f.Move(-4, -88, 0, 0.84f);
                    Keeper(0f, Mood.Calm, true, 0f, 0f);
                    _p.F = f;
                    for (int i = -2; i <= 2; i++) _p.Circle(i * 18, -38 + MathF.Abs(i) * 5, 15, Palette.Water);
                    break;
                case ZooEnding.NiceTry:
                    for (int i = -1; i <= 2; i++) _p.Line(i * 22 - 11, -40, i * 22 - 11, 40, 4, Palette.Hex(0x56508C));
                    _p.F = f.Move(-4, -4, 0, 1.3f);
                    Face(Head.Keeper);
                    break;
                case ZooEnding.KeyIngredient:
                    _p.F = f.Move(0, -22, 0, 0.72f);
                    Nest();
                    _p.F = f.Move(-10, 6, 0.9f, 0.95f);
                    Key();
                    break;
                case ZooEnding.SleepingGiant:
                    _p.F = f.Move(-4, -6, 0, 1.2f);
                    Face(Head.Elephant);
                    _p.F = f.Move(26, 24, 0, 1f);
                    _art.Zed(1f, Palette.Ink);
                    break;
                case ZooEnding.BigCrush:
                    _p.F = f.Move(0, 2, 0, 2.1f);
                    _art.Heart(1f, Palette.Red);
                    _p.F = f.Move(0, 2, 0, 0.9f);
                    Face(Head.Keeper);
                    break;
                case ZooEnding.Takeaway:
                    _p.F = f.Move(8, -2, 0, 0.62f);
                    Magpie(0.06f, Mood.Happy, 1f);
                    _p.F = f.Move(-20, -34, -0.2f, 0.62f);
                    Sandwich();
                    break;
                case ZooEnding.HangInThere:
                    _p.Line(-44, 32, 44, 32, 6, Palette.Hex(0x8A4B38));
                    _p.F = f.Move(8, 34, 0, 0.5f);
                    Sloth(0f, Mood.Happy, false);
                    _p.F = f.Move(8, -36, 0.1f, 0.7f);
                    Key();
                    break;
                case ZooEnding.OutOnALimb:
                    _p.F = f.Move(0, -8, 0.3f, 1.15f);
                    Face(Head.Keeper);
                    _p.F = f.Move(8, 20, 0.3f, 0.6f);
                    Nest();
                    break;
                case ZooEnding.ForgetIt:
                    _p.Arc(0, 12, -0.9f, MathF.PI, 18, 6, Palette.Ink);
                    _p.Line(9, -2, 0, -14, 6, Palette.Ink);
                    _p.Circle(0, -32, 7, Palette.Ink);
                    break;
                case ZooEnding.GreatMinds:
                    for (int i = 0; i < 4; i++) {
                        _p.F = f.Move(-21 + i % 2 * 42, 18 - i / 2 * 38, 0, 0.78f);
                        Face(i switch { 0 => Head.Keeper, 1 => Head.Magpie, 2 => Head.Sloth, _ => Head.Mouse });
                    }
                    break;
                default:
                    _p.F = f.Move(0, 0, 0, 0.68f);
                    _art.Moon();
                    break;
            }
            _p.F = f;
        }

        /// <summary>For the map: a small planet with an elephant on it.</summary>
        public void Planet(float t, float radius) {
            Frame f = _p.F;
            _p.Circle(0, 0, radius, Palette.Hex(0x4FB58A));
            if (!_p.IsFlat) {
                _p.Circle(0, 0, radius - 24, Palette.Hex(0x3A9575));
                _p.Circle(0, 0, 90, Palette.Hex(0x2B6F60));
            }
            _p.F = f.Move(-12, radius - 8, 0, 0.36f);
            Elephant(t, Mood.Calm, new Vector2(226 + 10 * MathF.Sin(t * 1.5f), 90), 0f);
            _p.F = f.Move(82, radius - 32, 0.42f, 0.6f);
            Mouse(t, Mood.InLove, false);
            _p.F = f;
        }

        private readonly Pen _p;
        private readonly Sprites _art;
    }
}
