using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>A bed, whoever sleeps in it, and the one who works nights.</summary>
    public class ToothSprites {
        public ToothSprites(Pen pen, Sprites art) {
            _p = pen;
            _art = art;
            _snore = new SnoreSprites(pen, art);
        }

        public enum Mood { Asleep, Happy, Shocked, Sad, Cold, Chewing, Tired, Dizzy }

        private static readonly Color Wood = Palette.Hex(0xA9633F), WoodLight = Palette.Hex(0xCB8455), Pajamas = Palette.Hex(0xF2C14E), PajamasDark = Palette.Hex(0xD99A2B), Quilt = Palette.Hex(0xE0567F), QuiltLight = Palette.Hex(0xF58BA8), Hair = Palette.Hex(0x5A3448), Mouth = Palette.Hex(0x7A2B3A), Skin = Palette.Hex(0xE8AE80);

        /// <summary>From the headboard on the right to the other end, 640 wide. The mattress is 200 above the floor.</summary>
        public void BedBack() {
            _p.Box(318, 200, 34, 400, Wood, 14);
            _p.Box(318, 398, 54, 26, WoodLight, 12);
            _p.Box(0, 166, 640, 76, Palette.Cream, 26);
        }
        public void BedFront() {
            _p.Box(0, 116, 650, 50, Wood, 10);
            _p.Box(0, 130, 610, 9, WoodLight, 4);
            _p.Box(-318, 140, 34, 280, Wood, 14);
            _p.Box(-318, 284, 54, 24, WoodLight, 11);
        }
        public void Pillow() {
            Color blue = Palette.Hex(0xBBD7F5);
            _p.Box(0, 0, 190, 70, blue, 32);
            for (int i = -1; i <= 1; i += 2) _p.Circle(i * 88, -20, 15, blue);
            if (_p.IsFlat) return;
            _p.Box(0, 8, 150, 38, Palette.Hex(0xDCEBFC), 18);
        }

        /// <summary>He's on his back with his head on the right, 220 from the middle of him.</summary>
        public void Lying(float t, Mood mood, bool flies, float cold) {
            float breathe = MathF.Sin(t * 1.7f) * 3f, shiver = MathF.Sin(t * 55f) * 2f * cold;
            float kick = flies ? MathF.Sin(t * 5f) * 7f : 0f;
            for (int i = 0; i < 2; i++) {
                _p.Line(40, 38 + i * 6, -128, 30 + i * 10 + (i == 0 ? kick : -kick), 19, i == 0 ? PajamasDark : Pajamas);
                Foot(-158, 42 + i * 8 + (i == 0 ? kick : -kick));
            }
            _p.Box(92 + shiver, 44 + breathe * 0.5f, 176, 78 + breathe, Pajamas, 34);
            if (!_p.IsFlat) for (int i = 0; i < 5; i++) _p.Circle(28 + i * 30 + shiver, 36 + i % 2 * 26, 6, Palette.Cream);
            if (flies) {
                float flap = MathF.Sin(t * 5f) * 30f;
                _p.Line(140, 66, 96, 142 + flap, 14, PajamasDark);
                _p.Circle(94, 146 + flap, 15, Skin);
                _p.Line(140, 30, 104, -44 - flap * 0.6f, 14, Pajamas);
                _p.Circle(102, -48 - flap * 0.6f, 15, Skin);
            } else {
                _p.Line(150, 62, 92 + shiver, 78 + breathe, 13, PajamasDark);
                _p.Circle(88 + shiver, 79 + breathe, 14, Skin);
            }
            Frame f = _p.F;
            _p.F = f.Move(222 + shiver, 60, flies ? 0.95f : 1.2f);
            Head(t, mood, cold);
            _p.F = f;
        }
        private void Foot(float x, float y) {
            _p.Oval(x, y, 17, 27, Skin);
            for (int i = 0; i < 4; i++) _p.Circle(x - 7 + i * 5, y + 25 - i * 2, 6 - i * 0.6f, Skin);
        }
        /// <summary>The one that never stays in.</summary>
        public void Toes(float t, float wiggle) {
            _p.F = _p.F.Move(0, 0, MathF.Sin(t * 14f) * 0.25f * wiggle);
            _p.Line(44, 0, 10, 0, 16, Pajamas);
            Foot(0, 6);
        }
        /// <summary>He sits up, and his legs are on the left. The mattress is at 0.</summary>
        public void Sitting(float t, Mood mood, bool coin = false) {
            float cold = mood == Mood.Cold ? 1f : 0f, shiver = MathF.Sin(t * 55f) * 2.5f * cold;
            _p.Box(shiver, 66, 92, 128, Pajamas, 34);
            if (!_p.IsFlat) for (int i = 0; i < 5; i++) _p.Circle(-20 + i % 2 * 40 + shiver, 30 + i * 18, 6, Palette.Cream);
            for (int i = -1; i <= 1; i += 2) {
                float hx = i * 64, hy = 40;
                if (mood == Mood.Cold) (hx, hy) = (-i * 20, 76);
                else if (mood == Mood.Shocked || mood == Mood.Happy) (hx, hy) = (i * 82, 150);
                _p.Line(i * 38, 100, hx + shiver, hy, 13, PajamasDark);
                _p.Circle(hx + shiver, hy, 14, Skin);
                if (coin && i == -1) {
                    Frame g = _p.F;
                    _p.F = g.Move(hx, hy + 24);
                    Coin();
                    _p.F = g;
                }
            }
            Frame f = _p.F;
            _p.F = f.Move(shiver, 182);
            Head(t, mood, cold);
            _p.F = f;
        }
        public void Head(float t, Mood mood, float cold = 0f) {
            Color skin = Color.Lerp(Skin, Palette.Hex(0x7FB4F5), 0.75f * cold);
            _p.Circle(-56, -4, 12, skin);
            _p.Circle(56, -4, 12, skin);
            for (int i = 0; i < 5; i++) _p.Circle(-38 + i * 19, 36 + 12 * MathF.Sin(i * 0.8f), 20, Hair);
            _p.Circle(0, 0, 56, skin);
            _p.Arc(0, 2, 0.45f, MathF.PI - 0.45f, 48, 11, Hair);
            if (_p.IsFlat) return;
            for (int i = -1; i <= 1; i += 2) _p.Circle(i * 34, -16, 9, Color.Lerp(skin, Palette.Hex(0xF2998A), 0.7f));
            for (int i = -1; i <= 1; i += 2) {
                float x = i * 21;
                if (mood is Mood.Asleep or Mood.Chewing) _p.Arc(x, 4, MathF.PI * 1.1f, MathF.PI * 1.9f, 10, 3, Palette.Ink);
                else if (mood == Mood.Happy) _p.Arc(x, -2, 0.2f, MathF.PI - 0.2f, 10, 3, Palette.Ink);
                else {
                    _p.Circle(x, 2, mood == Mood.Shocked ? 15 : 12, Color.White);
                    _p.Circle(x + 3, 2, mood == Mood.Shocked ? 6 : 7, Palette.Ink);
                    if (mood == Mood.Sad || mood == Mood.Cold) _p.Line(x - i * 11, 22, x + i * 11, 15, 3, Hair);
                }
            }
            switch (mood) {
                case Mood.Asleep:
                    Smile(0, -16, 10);
                    break;
                case Mood.Happy:
                    _p.Oval(0, -24, 17, 12, Mouth);
                    _p.Box(-6, -16, 9, 7, Color.White, 2);
                    break;
                case Mood.Shocked:
                    _p.Oval(0, -28, 11, 14, Mouth);
                    _p.Box(-4, -18, 7, 6, Color.White, 2);
                    break;
                case Mood.Chewing:
                    _p.Oval(0, -24, 13, 7 + 4 * MathF.Sin(t * 9f), Mouth);
                    break;
                default:
                    _p.Arc(0, -36, 0.5f, MathF.PI - 0.5f, 12, 3, Palette.Ink);
                    break;
            }
        }
        private void Smile(float x, float y, float r) => _p.Arc(x, y, MathF.PI * 1.15f, MathF.PI * 1.85f, r, 2.8f, Palette.Ink);

        /// <summary>It covers him from his feet to his shoulders.</summary>
        public void Blanket(float t) {
            float breathe = MathF.Sin(t * 1.7f) * 5f;
            _p.Box(0, 50, 350, 100 + breathe, Quilt, 46);
            _p.Box(0, 6, 372, 84, Quilt, 18);
            if (_p.IsFlat) return;
            for (int i = 0; i < 5; i++) _p.Box(-138 + i * 69, 16 + i % 2 * 46, 44, 38, i % 2 == 0 ? QuiltLight : Palette.Hex(0xF2C14E), 7);
            _p.Box(166, 40, 24, 118 + breathe, QuiltLight, 12);
        }
        public void Heap() {
            _p.Oval(0, 26, 104, 34, Quilt);
            _p.Oval(-34, 50, 52, 30, Quilt);
            _p.Oval(42, 46, 46, 26, QuiltLight);
            if (_p.IsFlat) return;
            _p.Box(-40, 50, 36, 28, QuiltLight, 7, 0.3f);
            _p.Box(22, 22, 36, 26, Palette.Hex(0xF2C14E), 7, -0.2f);
        }

        /// <summary>340 tall. It blows to the right.</summary>
        public void Fan(float turn, float on) {
            _p.Oval(0, 10, 54, 13, Palette.Hex(0x3E4C86));
            _p.Line(0, 14, 0, 262, 8, Palette.Hex(0x3E4C86));
            _p.Circle(0, 290, 66, Palette.Hex(0xE6F1F3));
            if (!_p.IsFlat) {
                _p.Circle(0, 290, 56, Palette.Hex(0x9CCFE0));
                for (int i = 0; i < 3; i++) {
                    float a = turn + i * MathF.Tau / 3f;
                    _p.Oval(MathF.Cos(a) * 28, 290 + MathF.Sin(a) * 28, 28, 15, Palette.Hex(0x3F7BD1), a + 0.3f);
                }
                for (int i = 0; i < 4; i++) _p.Line(-58 * MathF.Cos(i * 0.785f), 290 - 58 * MathF.Sin(i * 0.785f), 58 * MathF.Cos(i * 0.785f), 290 + 58 * MathF.Sin(i * 0.785f), 2, Palette.Hex(0xE6F1F3));
            }
            _p.Circle(0, 290, 13, Palette.Hex(0x3E4C86));
            _p.Circle(0, 180, 15, on > 0.5f ? Palette.Hex(0x54BF6F) : Palette.Red);
        }

        /// <summary>She hovers, 250 tall with her feet at 0.</summary>
        public void Fairy(float t, Mood mood, bool tooth) {
            float beat = MathF.Sin(t * 22f) * 0.25f;
            Color gown = Palette.Hex(0x7FD1C0), dark = Palette.Hex(0x4FA897), skin = Palette.Hex(0xB97A55), hair = Palette.Hex(0xF4F0FA);
            for (int i = -1; i <= 1; i += 2) {
                _p.Oval(i * 62, 156, 58, 30, Palette.Hex(0xCDEFFA), i * (0.5f + beat));
                _p.Oval(i * 52, 104, 42, 22, Palette.Hex(0xA9DDF0), i * (-0.3f - beat));
            }
            for (int i = -1; i <= 1; i += 2) {
                _p.Line(i * 14, 54, i * 16, 14, 8, skin);
                _p.Oval(i * 18, 8, 17, 9, Palette.Hex(0xF27CA8));
            }
            _p.Triangle(-52, 54, 52, 54, 0, 138, gown, 12);
            for (int i = -2; i <= 2; i++) _p.Circle(i * 23, 50, 13, i % 2 == 0 ? dark : gown);
            _p.Box(0, 116, 50, 56, gown, 18);
            bool up = mood is Mood.Happy or Mood.Shocked;
            // One hand for the wand.
            _p.Line(-22, 128, -58, up ? 168 : 100, 8, gown);
            _p.Circle(-60, up ? 170 : 98, 10, skin);
            _p.Line(-60, up ? 170 : 98, -92, up ? 224 : 74, 4, Palette.Hex(0xC9912E));
            if (!_p.IsFlat) _p.Sb.FillStar(_p.F.At(-94, up ? 230 : 70), 5, 23 * _p.F.Scale, 11 * _p.F.Scale, Palette.LavaHot, 3f);
            _p.Line(22, 128, 56, tooth || up ? 166 : 104, 8, gown);
            _p.Circle(58, tooth || up ? 168 : 102, 10, skin);
            if (tooth) {
                Frame g = _p.F;
                _p.F = g.Move(62, 196, 0.2f, 1.1f);
                Molar();
                _p.F = g;
            }
            _p.Circle(0, 228, 26, hair);
            _p.Circle(0, 184, 44, hair);
            _p.Oval(0, 178, 37, 35, skin);
            _p.Arc(0, 184, 0.5f, MathF.PI - 0.5f, 33, 8, hair);
            _p.Box(0, 216, 42, 9, Palette.LavaHot, 3);
            for (int i = -1; i <= 1; i++) _p.Triangle(i * 15 - 7, 218, i * 15 + 7, 218, i * 15, 234, Palette.LavaHot, 1);
            if (_p.IsFlat) return;
            for (int i = -1; i <= 1; i += 2) {
                float x = i * 14;
                if (mood == Mood.Happy) _p.Arc(x, 176, 0.2f, MathF.PI - 0.2f, 7, 2.6f, Palette.Ink);
                else if (mood == Mood.Dizzy) {
                    _p.Line(x - 6, 173, x + 6, 185, 2.6f, Palette.Ink);
                    _p.Line(x - 6, 185, x + 6, 173, 2.6f, Palette.Ink);
                } else {
                    float r = mood == Mood.Shocked ? 11 : 9;
                    _p.Circle(x, 179, r, Color.White);
                    _p.Circle(x - 2, 177, r * 0.5f, Palette.Ink);
                    // It's been a long night.
                    if (mood == Mood.Tired) {
                        _p.Arc(x, 179, 0.1f, MathF.PI - 0.1f, 6.5f, 3.6f, Palette.Hex(0x96603F));
                        _p.Arc(x, 172, MathF.PI * 1.2f, MathF.PI * 1.8f, 9, 1.8f, Palette.Hex(0x8A5238));
                    }
                }
            }
            if (mood == Mood.Happy) _p.Oval(0, 161, 11, 8, Mouth);
            else if (mood == Mood.Shocked || mood == Mood.Dizzy) _p.Oval(0, 159, 7, 9, Mouth);
            else _p.Line(-7, 160, 7, 160, 2.4f, Palette.Ink);
        }

        /// <summary>Around its middle, 40 wide.</summary>
        public void Molar() {
            _p.Oval(-9, 7, 13, 12, Color.White);
            _p.Oval(9, 7, 13, 12, Color.White);
            _p.Box(0, 2, 34, 16, Color.White, 6);
            _p.Line(-10, 0, -9, -16, 6.5f, Color.White);
            _p.Line(10, 0, 9, -16, 6.5f, Color.White);
            if (!_p.IsFlat) _p.Oval(-12, 9, 4, 5, Palette.Hex(0xCDEFFA));
        }
        public void Coin() {
            _p.Circle(0, 0, 27, Palette.Hex(0xD99A2B));
            _p.Circle(0, 0, 22, Palette.LavaHot);
            if (_p.IsFlat) return;
            _p.F = _p.F.Move(0, 1, 0, 0.68f);
            _p.Oval(-9, 7, 13, 12, Palette.Hex(0xD99A2B));
            _p.Oval(9, 7, 13, 12, Palette.Hex(0xD99A2B));
            for (int i = -1; i <= 1; i += 2) _p.Line(i * 9, 0, i * 9, -15, 6, Palette.Hex(0xD99A2B));
        }
        /// <summary>It leans to the right, and it's held at 0.</summary>
        public void Feather() {
            Color blue = Palette.Hex(0x59A9E8), dark = Palette.Hex(0x3579BD);
            Frame f = _p.F;
            _p.F = f.Move(0, 0, 0.35f);
            _p.Oval(-7, 66, 19, 48, blue, 0.06f);
            _p.Oval(7, 64, 19, 46, dark, -0.06f);
            _p.Triangle(-14, 96, 14, 96, 0, 128, blue, 4);
            _p.Line(0, 0, 0, 104, 3, Palette.Cream);
            _p.F = f;
        }
        /// <summary>The sea's in it.</summary>
        public void Shell() {
            Color pink = Palette.Hex(0xF7A98B), dark = Palette.Hex(0xD97C62);
            for (int i = 0; i < 5; i++) {
                float a = (i - 2) * 0.42f;
                _p.Oval(MathF.Sin(a) * 34, 12 + MathF.Cos(a) * 36, 17, 36, i % 2 == 0 ? pink : dark, -a);
            }
            _p.Box(0, 10, 42, 20, dark, 8);
            if (!_p.IsFlat) for (int i = 0; i < 3; i++) _p.Line(0, 16, (i - 1) * 24, 62, 2, Palette.Cream);
        }
        public void Pizza() {
            _p.Triangle(-46, 66, 46, 66, 0, 2, Palette.Hex(0xF8CF5B), 4);
            _p.Box(0, 74, 112, 22, Palette.Hex(0xC9783C), 10);
            if (_p.IsFlat) return;
            _p.Circle(-17, 52, 11, Palette.Hex(0xD9362F));
            _p.Circle(16, 50, 11, Palette.Hex(0xD9362F));
            _p.Circle(1, 27, 9, Palette.Hex(0xD9362F));
            _p.Line(0, 62, 4, 66, 3, Palette.Leaf);
        }
        public void Stand() {
            _p.Box(0, 78, 166, 156, Wood, 8);
            _p.Box(0, 158, 186, 18, WoodLight, 7);
            if (_p.IsFlat) return;
            for (int i = 0; i < 2; i++) {
                _p.Box(0, 48 + i * 62, 138, 50, Palette.Hex(0x8A4B38), 6);
                _p.Circle(0, 48 + i * 62, 8, Palette.LavaHot);
            }
        }
        public void Window(float open, float day, Action outside) => _snore.Window(open, day, outside);
        public void Curtain(float side) {
            Color red = Palette.Hex(0xF2A65A), dark = Palette.Hex(0xD9853C);
            _p.Triangle(side * 150, 218, side * 232, 218, side * 232, -236, red, 10);
            _p.Triangle(side * 216, -60, side * 168, -236, side * 236, -236, red, 10);
            _p.Line(side * 196, 208, side * 212, -20, 5, dark);
            _p.Line(side * 226, 208, side * 224, -226, 5, dark);
        }
        public void Bird(float t, Color c) {
            float flap = MathF.Sin(t * 12f) * 12f;
            _p.Oval(0, 0, 18, 12, c);
            _p.Circle(15, 7, 9, c);
            _p.Triangle(22, 9, 22, 3, 32, 6, Palette.Lava, 1);
            _p.Triangle(-16, 2, -30, 9, -30, -5, c, 2);
            _p.Triangle(-8, 2, 8, 2, -5, 12 + flap, Color.Lerp(c, Palette.Ink, 0.25f), 3);
            _p.Circle(17, 9, 2.2f, Palette.Ink);
        }
        public void Flake(float size) {
            for (int i = 0; i < 3; i++) {
                float a = i * MathF.PI / 3f + 0.5f;
                _p.Line(-MathF.Cos(a) * 11 * size, -MathF.Sin(a) * 11 * size, MathF.Cos(a) * 11 * size, MathF.Sin(a) * 11 * size, 2.2f * size, Color.White);
            }
        }

        private void At(float x, float y, float size, Action draw, float turn = 0f) {
            Frame f = _p.F;
            _p.F = f.Move(x, y, turn, size);
            draw();
            _p.F = f;
        }
        public void Icon(Lull move) {
            switch (move) {
                case Lull.Window or Lull.Quit:
                    At(0, 0, 0.19f, () => Window(move == Lull.Quit ? 1f : 0.3f, 0f, () => { }));
                    if (move == Lull.Quit) At(6, -36, 0.26f, () => Fairy(0f, Mood.Tired, false));
                    break;
                case Lull.Blanket:
                    At(0, -22, 0.38f, Heap);
                    break;
                case Lull.Feather:
                    At(-16, -38, 0.66f, Feather);
                    break;
                case Lull.Fan:
                    At(0, -162, 0.56f, () => Fan(0.4f, 1f));
                    break;
                case Lull.Grab:
                    At(0, -2, 1.5f, Molar);
                    break;
                case Lull.Coin:
                    At(0, 0, 1.2f, Coin);
                    break;
                case Lull.Shell:
                    At(0, -28, 0.8f, Shell);
                    break;
                case Lull.Pizza:
                    At(0, -32, 0.72f, Pizza);
                    break;
                default:
                    At(0, -10, 1.15f, () => Foot(0, 0));
                    break;
            }
        }
        public void Icon(ToothEnding ending) {
            switch (ending) {
                case ToothEnding.FlyingColors:
                    At(-12, 2, 0.58f, () => Head(0f, Mood.Asleep));
                    At(26, -22, 0.72f, Coin);
                    break;
                case ToothEnding.FlownTheCoop:
                    _p.Circle(0, 0, 48, Palette.Hex(0x1B2A5E));
                    _p.Circle(10, 12, 24, Palette.Hex(0xFFF0BF));
                    At(-12, -12, 0.2f, () => Lying(0.3f, Mood.Asleep, true, 0f));
                    break;
                case ToothEnding.OutOfPocket:
                    At(0, 4, 0.6f, () => Head(0f, Mood.Sad));
                    break;
                case ToothEnding.HardLanding:
                    At(0, -6, 0.6f, () => Head(0f, Mood.Shocked));
                    for (int i = -1; i <= 1; i++) _p.Sb.FillStar(_p.F.At(i * 24, 36 - i * i * 7), 5, 9 * _p.F.Scale, 4.5f * _p.F.Scale, Palette.LavaHot);
                    break;
                case ToothEnding.ColdFront:
                    At(0, 0, 0.64f, () => Head(0f, Mood.Cold, 1f));
                    At(-30, 26, 1f, () => Flake(1f));
                    At(32, 22, 0.8f, () => Flake(1f));
                    break;
                case ToothEnding.CaughtInTheAct:
                    At(0, 4, 0.66f, () => Head(0f, Mood.Shocked));
                    break;
                case ToothEnding.DropOfADime:
                    At(-8, 6, 0.56f, () => Head(0f, Mood.Shocked));
                    At(24, -24, 0.72f, Coin);
                    break;
                case ToothEnding.WaterBed:
                    At(0, 8, 0.56f, () => Head(0f, Mood.Shocked));
                    for (int i = 0; i < 4; i++) _p.Circle(-42 + i * 28, -32, 18, Palette.Water);
                    break;
                case ToothEnding.MidnightSnack:
                    At(4, 8, 0.56f, () => Head(0f, Mood.Chewing));
                    At(-4, -24, 0.38f, Pillow);
                    break;
                case ToothEnding.KickStart:
                    At(-10, -12, 1.1f, () => Foot(0, 0));
                    for (int i = -1; i <= 1; i++) _p.Line(20, i * 12, 36, i * 20, 3.5f, Palette.Red);
                    break;
                case ToothEnding.OnStrike:
                    _p.Box(0, 12, 62, 44, Palette.Cream, 5);
                    _p.Line(0, -10, 0, -44, 4, Wood);
                    At(0, 12, 0.9f, Molar);
                    _p.Hoop(0, 12, 22, 5, Palette.Red);
                    _p.Line(-14, 26, 14, -2, 2.6f, Palette.Red);
                    break;
                default:
                    At(0, 0, 0.44f, () => _art.Sun(0f, 0f, 0f));
                    break;
            }
        }

        /// <summary>For the map: a small planet with a bed on it, and someone above the bed.</summary>
        public void Planet(float t, float radius) {
            Frame f = _p.F;
            _p.Circle(0, 0, radius, Palette.Hex(0x4C79B8));
            if (!_p.IsFlat) {
                _p.Circle(0, 0, radius - 22, Palette.Hex(0x3A5E9A));
                _p.Circle(0, 0, 86, Palette.Hex(0x2B477A));
            }
            _p.F = f.Move(0, radius - 12, 0f, 0.26f);
            BedBack();
            _p.F = f.Move(68, radius + 46, 0f, 0.26f);
            Pillow();
            _p.F = f.Move(0, radius - 12, 0f, 0.26f);
            BedFront();
            _p.F = f.Move(-8, radius + 62 + MathF.Sin(t * 1.8f) * 6f, 0f, 0.27f);
            Lying(t, Mood.Asleep, true, 0f);
            _p.F = f;
        }

        private readonly Pen _p;
        private readonly Sprites _art;
        private readonly SnoreSprites _snore;
    }
}
