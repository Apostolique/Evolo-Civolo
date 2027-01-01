using System;
using Apos.Shapes;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>A corn maze from above, and everyone around it from the side.</summary>
    public class MazeSprites {
        public MazeSprites(Pen pen, Sprites art) {
            _p = pen;
            _art = art;
        }

        public enum Mood { Calm, Happy, Scared, Thirsty, Cross }

        public static readonly Color Corn = Palette.Hex(0x6FAE3A), CornDark = Palette.Hex(0x4F8A2E), CornLight = Palette.Hex(0x9CCB4E), Ear = Palette.Hex(0xFFD23F);
        public static readonly Color Grass = Palette.Hex(0xA8D86A), Dirt = Palette.Hex(0xE2B878), DirtDark = Palette.Hex(0xCC9E5E), Wool = Palette.Hex(0xFBF6EC), WoolDark = Palette.Hex(0xDCD3E6);

        /// <summary>One plant of the wall.</summary>
        public void Plant(float t, int seed, float size) {
            float sway = MathF.Sin(t * 1.5f + seed * 1.9f) * 0.06f, a = seed * 2.4f;
            _p.Oval(0, 0, 28 * size, 26 * size, CornDark, sway);
            _p.Oval(-9 * size, 7 * size, 17 * size, 15 * size, Corn, a);
            _p.Oval(10 * size, 3 * size, 15 * size, 13 * size, Corn, -a);
            _p.Oval(MathF.Cos(a) * 9 * size, 5 * size + MathF.Sin(a) * 8 * size, 5.5f * size, 11 * size, seed % 3 == 2 ? CornLight : Ear, sway * 3f + a * 0.3f);
        }

        /// <summary>It looks to the right.</summary>
        /// <param name="fluff">How much wool it has, from 0 to 4.</param>
        public void Sheep(float t, float fluff, Mood mood, float run, bool eats) {
            float step = MathF.Sin(t * 20f) * run, w = 30 + fluff * 9, h = 24 + fluff * 8, y = 30 + h * 0.7f;
            for (int i = 0; i < 4; i++) _p.Line(-18 + i * 12, 26, -18 + i * 12 + (i % 2 == 0 ? step : -step) * 12, 5, 5.5f, Palette.Ink);
            if (fluff < 0.5f) {
                _p.Oval(0, y, w + 2, h, Palette.Hex(0xF3CDBE));
                if (!_p.IsFlat) for (int i = 0; i < 3; i++) _p.Line(-14 + i * 12, y + 10, -10 + i * 12, y - 8, 1.6f, Palette.Hex(0xDDA997));
            } else {
                for (int i = 0; i < 10; i++) {
                    float a = i * MathF.Tau / 10f;
                    _p.Circle(MathF.Cos(a) * w * 0.82f, y + MathF.Sin(a) * h * 0.78f, 11 + fluff * 2.4f, Wool);
                }
                _p.Oval(0, y, w * 0.9f, h * 0.9f, Wool);
                if (!_p.IsFlat) for (int i = 0; i < 4; i++) _p.Arc(-w * 0.5f + i * w * 0.3f, y + (i % 2 == 0 ? h * 0.2f : -h * 0.3f), MathF.PI * 1.1f, MathF.PI * 1.9f, 8 + fluff, 1.8f, WoolDark);
            }
            float x = w * 0.72f + 12, top = y + h * 0.35f + 4 + (eats ? MathF.Sin(t * 22f) * 3f : 0f);
            _p.Oval(x - 15, top + 6, 13, 6, Palette.Hex(0x4B4064), 0.4f);
            _p.Oval(x, top, 18, 22, Palette.Hex(0x4B4064), 0.25f);
            _p.Circle(x - 3, top + 18, 10, fluff < 0.5f ? Palette.Hex(0xF3CDBE) : Wool);
            _p.Circle(x - 11, top + 15, 8, fluff < 0.5f ? Palette.Hex(0xF3CDBE) : Wool);
            if (_p.IsFlat) return;
            for (int i = 0; i < 2; i++) {
                float e = x - 3 + i * 12;
                if (mood == Mood.Happy) _p.Arc(e, top + 2, 0.2f, MathF.PI - 0.2f, 4.5f, 1.8f, Palette.Cream);
                else {
                    _p.Circle(e, top + 4, mood == Mood.Scared ? 6.5f : 5, Palette.Cream);
                    _p.Circle(e + 1, top + 4 - (mood == Mood.Thirsty ? 2 : 0), 2.5f, Palette.Ink);
                }
            }
            if (mood == Mood.Thirsty) _p.Oval(x + 9, top - 15, 4, 8, Palette.Hex(0xF2A9C4));
            else if (mood == Mood.Scared) _p.Oval(x + 6, top - 10, 4, 5, Palette.Hex(0xF2A9C4));
            else _p.Arc(x + 6, top - 6, MathF.PI * 1.1f, MathF.PI * 1.9f, 4.5f, 1.5f, Palette.Cream);
        }

        public void Girl(float t, float run, float fright, bool cozy = false) {
            Color hair = Palette.Hex(0xD9542E), coat = Palette.Hex(0xE8507E);
            for (int i = -1; i <= 1; i += 2) {
                _p.Circle(i * 31, 108, 11, hair);
                _p.Circle(i * 37, 94, 8, hair);
            }
            _art.Body(t, coat, Palette.Hex(0x3F5FB8), run, fright);
            _p.Arc(0, 117, 0.05f, MathF.PI - 0.05f, 25, 7, hair);
            if (!cozy) return;
            _p.Oval(0, 56, 50, 58, Wool);
            for (int i = 0; i < 9; i++) _p.Circle(MathF.Cos(i * 0.7f) * 44, 56 + MathF.Sin(i * 0.7f) * 50, 13, Wool);
            if (!_p.IsFlat) for (int i = 0; i < 3; i++) _p.Arc(0, 84 - i * 24, MathF.PI * 1.15f, MathF.PI * 1.85f, 36, 2, WoolDark);
        }
        /// <param name="blind">How far the wool is over his eyes, from 0 to 1.</param>
        public void Farmer(float t, float blind, bool isCross, bool isShaved) {
            Color beard = Palette.Hex(0xB9773F), straw = Palette.Hex(0xF3C969);
            _art.Body(t, Palette.Hex(0xE8413C), Palette.Hex(0x3A58A8), 0f, 0f);
            _p.Box(0, 52, 38, 34, Palette.Hex(0x3A58A8), 6);
            for (int i = -1; i <= 1; i += 2) _p.Line(i * 14, 66, i * 16, 88, 3, Palette.Hex(0x3A58A8));
            if (isShaved) {
                _p.Oval(-2, 144, 25, 15, beard);
                _p.Oval(13, 158, 17, 12, beard, 0.5f);
                if (!_p.IsFlat) _p.Arc(6, 104, MathF.PI * 1.1f, MathF.PI * 1.9f, 11, 2.4f, Palette.Ink);
            } else {
                _p.Arc(4, 110, MathF.PI * 1.05f, MathF.PI * 1.95f, 22, 9, beard);
                _p.Oval(4, 90, 20, 13, beard);
                _p.Oval(0, 133, 46, 9, straw);
                _p.Oval(0, 143, 25, 17, straw);
                if (!_p.IsFlat) _p.Box(0, 137, 46, 7, Palette.Red, 2);
            }
            if (!_p.IsFlat && isCross) for (int i = -1; i <= 1; i += 2) _p.Line(8 + i * 17, 129, 8 + i * 5, 123, 3, Palette.Ink);
            if (blind <= 0.01f) return;
            float y = 118 - (1f - blind) * 34;
            for (int i = -2; i <= 2; i++) _p.Circle(4 + i * 11, y + (i % 2 == 0 ? 3 : -2), 11, Wool);
        }
        public void Scarecrow(float t, bool lives) {
            float wave = lives ? MathF.Sin(t * 9f) * 16f : 0f;
            _p.Line(0, 0, 0, 90, 5, Palette.Wood);
            _p.Line(-52, 74, 0, 74, 9, Palette.Hex(0x8A62C8));
            _p.Line(0, 74, 50, 74 + (lives ? 34 + wave : 0), 9, Palette.Hex(0x8A62C8));
            for (int i = -1; i <= 1; i++) {
                _p.Line(-56, 74, -70, 74 + i * 9, 2.5f, Ear);
                _p.Line(52, 76 + (lives ? 34 + wave : 0), 66, 78 + (lives ? 40 + wave : 0) + i * 9, 2.5f, Ear);
            }
            _p.Box(0, 60, 42, 52, Palette.Hex(0x8A62C8), 8);
            _p.Circle(0, 108, 25, Palette.Hex(0xEBCB92));
            if (!_p.IsFlat) {
                for (int i = -1; i <= 1; i += 2) _p.Eye(i * 9, 111, 4);
                _p.Arc(0, 104, MathF.PI * 1.1f, MathF.PI * 1.9f, 9, 2, Palette.Ink);
                _p.Box(-4, 52, 15, 15, Palette.Hex(0x54BF6F), 2);
            }
            _p.Box(0, 126, 62, 8, Palette.Hex(0x4B4064), 4);
            _p.Triangle(-20, 128, 20, 128, 10, 160, Palette.Hex(0x4B4064), 5);
        }
        /// <summary>It looks to the left.</summary>
        public void Bull(float t, bool runs) {
            Color fur = Palette.Hex(0x7A4038), dark = Palette.Hex(0x5E2F2B);
            float step = runs ? MathF.Sin(t * 20f) : 0f;
            for (int i = 0; i < 4; i++) _p.Line(-28 + i * 20, 34, -28 + i * 20 + (i % 2 == 0 ? step : -step) * 15, 6, 8, i % 2 == 0 ? fur : dark);
            _p.Line(50, 62, 68, 40 + step * 8, 3.5f, dark);
            _p.Oval(8, 54, 48, 32, fur);
            _p.Oval(-22, 66, 30, 30, fur);
            for (int i = -1; i <= 1; i += 2) {
                _p.Line(-44 + i * 17, 84, -44 + i * 32, 92, 5, Palette.Cream);
                _p.Line(-44 + i * 32, 92, -44 + i * 33, 106, 4, Palette.Cream);
            }
            _p.Oval(-44, 66, 24, 26, fur);
            if (_p.IsFlat) return;
            _p.Oval(-46, 53, 17, 12, Palette.Hex(0xE3A892));
            for (int i = -1; i <= 1; i += 2) {
                _p.Circle(-46 + i * 7, 54, 2.6f, dark);
                _p.Eye(-45 + i * 9, 73, 4);
                _p.Line(-45 + i * 16, 84, -45 + i * 4, 79, 3, Palette.Ink);
            }
            _p.Arc(-46, 47, MathF.PI, MathF.Tau, 6, 2, Ear);
        }
        /// <summary>A way out that isn't one.</summary>
        public void Shop(ShapeFont font) {
            _p.Box(0, 46, 124, 92, Palette.Hex(0xF2ECDC), 5);
            _p.Box(0, 34, 46, 68, Palette.Hex(0x8C5A3A), 4);
            if (!_p.IsFlat) _p.Circle(14, 34, 4, Ear);
            for (int i = 0; i < 6; i++) _p.Box(-55 + i * 22, 88, 22, 24, i % 2 == 0 ? Palette.Red : Palette.Cream, 4);
            _p.Box(0, 122, 112, 38, Palette.Hex(0x2F9E5B), 7);
            if (_p.IsFlat) return;
            float s = 32f * _p.F.Scale;
            Vector2 size = font.MeasureString("EXIT", s);
            _p.Sb.DrawString(font, "EXIT", _p.F.At(0, 122) - new Vector2(size.X / 2f, s * 0.567f), s, _p.Ink(Color.White));
        }

        /// <param name="open">From 0 to 1.</param>
        public void Shears(float open) {
            for (int i = -1; i <= 1; i += 2) {
                float a = i * (0.1f + open * 0.35f);
                float c = MathF.Cos(a), s = MathF.Sin(a);
                _p.Line(0, 0, s * 58, c * 58, 6, Palette.Hex(0xC9C2DA));
                _p.Line(0, 0, -s * 22 - i * 6, -c * 22, 5, Palette.Red);
                _p.Hoop(-s * 30 - i * 12, -c * 36, 15, 6, Palette.Red);
            }
            _p.Circle(0, 0, 5, Palette.Ink);
        }
        public void Ball() {
            _p.Circle(0, 34, 34, Wool);
            for (int i = 0; i < 8; i++) _p.Circle(MathF.Cos(i * 0.785f) * 27, 34 + MathF.Sin(i * 0.785f) * 27, 12, Wool);
            if (!_p.IsFlat) for (int i = 0; i < 3; i++) _p.Arc(0, 26 + i * 4, MathF.PI * (0.1f + i * 0.3f), MathF.PI * (0.8f + i * 0.3f), 24 - i * 6, 2, WoolDark);
        }
        public void Bucket(float full) {
            _p.Arc(0, 52, 0.15f, MathF.PI - 0.15f, 33, 2.5f, Palette.StoneDark);
            _p.Box(0, 28, 58, 52, Palette.Hex(0x5FA8D8), 8);
            _p.Oval(0, 53, 34, 9, Palette.Hex(0x3F82B8));
            if (!_p.IsFlat && full > 0.1f) _p.Oval(0, 52, 28, 6, Palette.WaterLight);
        }
        public void Tractor(float t, float run) {
            float shake = MathF.Sin(t * 40f) * run;
            _p.Box(-30, 54 + shake, 78, 40, Palette.Hex(0xE8413C), 8);
            _p.Box(28, 76 + shake, 52, 74, Palette.Hex(0xE8413C), 8);
            if (!_p.IsFlat) _p.Box(26, 88 + shake, 36, 34, Palette.Hex(0xBFE3F5), 5);
            _p.Line(-50, 74 + shake, -50, 104 + shake, 5, Palette.Ink);
            for (int i = 0; i < 4; i++) _p.Line(-86, 12 + i * 15, -70, 20 + i * 12, 4, Palette.Hex(0xC9C2DA));
            _p.Line(-88, 8, -88, 62, 5, Palette.Hex(0xC9C2DA));
            _p.Circle(26, 32, 34, Palette.Ink);
            _p.Circle(-46, 22, 22, Palette.Ink);
            if (_p.IsFlat) return;
            _p.Circle(26, 32, 16, Ear);
            _p.Circle(-46, 22, 10, Ear);
        }
        public void Saucer(float t) {
            _p.Oval(0, 20, 46, 34, Palette.Hex(0x9FE8D8));
            if (!_p.IsFlat) {
                _p.Oval(0, 26, 17, 20, Palette.Hex(0x6CCB6A));
                for (int i = -1; i <= 1; i += 2) _p.Oval(i * 7, 29, 5, 7, Palette.Ink, i * -0.3f);
            }
            _p.Oval(0, 0, 104, 24, Palette.Hex(0xB9AEDD));
            _p.Oval(0, -6, 84, 14, Palette.Hex(0x8F82BE));
            if (!_p.IsFlat) for (int i = -2; i <= 2; i++) _p.Circle(i * 36, -4 + MathF.Abs(i) * 2, 7, ((int)(t * 4f) + i) % 2 == 0 ? Ear : Palette.Hex(0xF2607E));
        }
        public void Bale() {
            _p.Circle(0, 44, 44, Palette.Hex(0xE8C05A));
            if (_p.IsFlat) return;
            for (int i = 0; i < 3; i++) _p.Hoop(0, 44, 36 - i * 12, 3, Palette.Hex(0xC99A3A));
        }

        private void At(float x, float y, float size, Action draw, float turn = 0f) {
            Frame f = _p.F;
            _p.F = f.Move(x, y, turn, size);
            draw();
            _p.F = f;
        }
        private void Patch(float x, float y, float size) => At(x, y, size, () => { for (int i = 0; i < 3; i++) { Frame f = _p.F; _p.F = f.Move(-26 + i * 26, i == 1 ? 12 : 0); Plant(0f, i, 0.9f); _p.F = f; } });
        public void Icon(Turn move) {
            switch (move) {
                case Turn.Bite:
                    At(-14, -28, 0.62f, () => Sheep(0f, 2f, Mood.Calm, 0f, false));
                    Patch(27, 2, 0.5f);
                    break;
                case Turn.Drink:
                    At(-14, -28, 0.6f, () => Sheep(0f, 2f, Mood.Happy, 0f, false));
                    At(25, -28, 0.58f, () => Bucket(1f));
                    break;
                case Turn.Shear:
                    At(-8, -32, 0.62f, () => Sheep(0f, 0f, Mood.Calm, 0f, false));
                    At(18, 18, 0.42f, () => Shears(0.7f), 2.4f);
                    break;
                case Turn.Blind: At(-2, -40, 0.54f, () => Farmer(0f, 1f, false, false)); break;
                case Turn.Haircut:
                    At(-10, -40, 0.5f, () => Farmer(0f, 0f, false, false));
                    At(24, 8, 0.45f, () => Shears(0.7f), -0.6f);
                    break;
                case Turn.Ride:
                    At(-4, -36, 0.68f, () => Sheep(0f, 2f, Mood.Happy, 0f, false));
                    At(-8, -2, 0.33f, () => Girl(0f, 0f, 0f));
                    break;
                case Turn.Scarecrow: At(0, -40, 0.54f, () => Scarecrow(0f, false)); break;
                case Turn.Bull: At(2, -30, 0.64f, () => Bull(0f, false)); break;
                case Turn.Shop:
                    _p.Box(0, 0, 76, 36, Palette.Hex(0x2F9E5B), 7);
                    _p.Line(-24, 0, 16, 0, 6, Color.White);
                    _p.Triangle(12, 15, 12, -15, 30, 0, Color.White, 2);
                    break;
                case Turn.Sweater: At(0, -38, 0.54f, () => Girl(0f, 0f, 0f, true)); break;
                case Turn.Trim:
                    Patch(-8, -16, 0.85f);
                    At(16, 12, 0.5f, () => Shears(0.7f), -2.2f);
                    break;
                case Turn.Wash or Turn.Water:
                    At(0, 18, 0.32f, () => _art.Cloud(0.5f));
                    if (move == Turn.Wash) At(-4, -40, 0.5f, () => Sheep(0f, 1f, Mood.Calm, 0f, false));
                    else Patch(0, -28, 0.62f);
                    break;
                default: At(4, -32, 0.5f, () => Tractor(0f, 0f)); break;
            }
        }
        public void Icon(MazeEnding ending) {
            switch (ending) {
                case MazeEnding.SheepThrills:
                    _p.Circle(0, 0, 48, Grass);
                    At(-4, -38, 0.74f, () => Sheep(0f, 2f, Mood.Happy, 0f, false));
                    At(-8, 0, 0.35f, () => Girl(0f, 0f, 1f));
                    break;
                case MazeEnding.Bottleneck:
                    At(-4, -36, 0.68f, () => Sheep(0f, 4f, Mood.Scared, 0f, false));
                    Patch(0, 36, 0.5f);
                    Patch(0, -38, 0.5f);
                    break;
                case MazeEnding.Fleeced: At(0, -40, 0.56f, () => Farmer(0f, 0f, true, false)); break;
                case MazeEnding.CropCircles:
                    _p.Circle(0, 0, 50, Palette.Hex(0x3B3874));
                    _p.Triangle(-16, 10, 16, 10, 0, -44, new Color(Palette.Hex(0xBFF5E4), 0.5f), 6);
                    _p.Triangle(-34, -40, 34, -40, 0, 12, new Color(Palette.Hex(0xBFF5E4), 0.5f));
                    At(0, 14, 0.38f, () => Saucer(0f));
                    break;
                case MazeEnding.StrawMan: At(0, -42, 0.54f, () => Scarecrow(0.15f, true)); break;
                case MazeEnding.BullsEye: At(2, -32, 0.7f, () => Bull(0.1f, true)); break;
                case MazeEnding.GiftShop: 
                    _p.Box(0, -10, 48, 50, Palette.Hex(0xF06C8A), 5);
                    _p.Arc(0, 14, 0f, MathF.PI, 13, 3, Palette.Ink);
                    At(0, -6, 1f, () => _art.Heart(1f, Palette.Cream));
                    break;
                case MazeEnding.KnitWit: At(0, -40, 0.56f, () => Girl(0f, 0f, 0f, true)); break;
                case MazeEnding.CuttingCorners: At(0, -36, 0.62f, Topiary); break;
                case MazeEnding.CloseShave: At(0, -44, 0.52f, () => Farmer(0f, 0f, false, true)); break;
                case MazeEnding.Shrunk:
                    At(-4, -16, 0.42f, () => Sheep(0f, 1f, Mood.Scared, 0f, false));
                    for (int i = -1; i <= 1; i += 2) _art.Drop(i * 30, 4, 6);
                    break;
                case MazeEnding.GrowthSpurt: for (int i = 0; i < 5; i++) At(-30 + i * 15, -26 + i % 2 * 30, 0.9f, () => Plant(0f, 2 + i, 0.9f)); break;
                default:
                    At(-4, -36, 0.8f, Bale);
                    for (int i = -1; i <= 1; i += 2) _p.Line(22 + i * 2, 4 + i * 8, 42, 8 + i * 12, 4.5f, Palette.Hex(0x3F5FB8));
                    break;
            }
        }
        /// <summary>A bush in the shape of a duck.</summary>
        public void Topiary() {
            _p.Box(0, 10, 12, 24, Palette.Wood);
            _p.Oval(-6, 46, 46, 30, Corn);
            _p.Circle(30, 84, 22, Corn);
            _p.Line(22, 54, 30, 80, 13, Corn);
            _p.Triangle(-44, 54, -66, 76, -36, 68, Corn, 5);
            _p.Triangle(48, 90, 48, 76, 70, 82, CornLight, 3);
            if (!_p.IsFlat) _p.Oval(-10, 46, 24, 14, CornDark, 0.2f);
        }

        /// <summary>For the map: a small planet with a maze on it.</summary>
        public void Planet(float t, float radius) {
            Frame f = _p.F;
            _p.Circle(0, 0, radius, Corn);
            if (!_p.IsFlat) for (int i = 0; i < 3; i++) {
                _p.Circle(0, 0, radius - 22 - i * 40, Dirt);
                _p.Circle(0, 0, radius - 42 - i * 40, i == 2 ? Dirt : Corn);
            }
            _p.F = f.Move(4, radius - 4, 0.02f, 0.72f);
            Sheep(t, 2.4f, Mood.Calm, 0f, false);
            _p.F = f;
        }

        private readonly Pen _p;
        private readonly Sprites _art;
    }
}
