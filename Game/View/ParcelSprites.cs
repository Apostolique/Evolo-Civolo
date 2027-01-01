using System;
using Apos.Shapes;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>A parcel, a cat that's too big for it, and letters that are good for other things than reading.</summary>
    public class ParcelSprites {
        public ParcelSprites(Pen pen, Sprites art, ShapeFont font) {
            _p = pen;
            _art = art;
            _font = font;
        }

        public enum Mood { Asleep, Awake, Happy, Cross, Shocked }

        /// <summary>The height of a letter for a size of 1, and where its middle is from the top of the line.</summary>
        public const float Tall = 0.79f, Middle = 0.567f;
        /// <summary>A letter around its middle.</summary>
        public void Glyph(string letter, float size, Color color, float rotation = 0f) {
            float s = size * _p.F.Scale;
            var origin = new Vector2(_font.MeasureString(letter, s).X * 0.5f, s * Middle);
            Vector2 at = _p.F.At(0, 0);
            Color ink = _p.Ink(color);
            if (_p.Grow > 0f) _p.Sb.DrawString(_font, letter, at, s, ink, ink, _p.Grow * _p.F.Scale, _p.F.Rotation - rotation, origin);
            else _p.Sb.DrawString(_font, letter, at, s, ink, _p.F.Rotation - rotation, origin);
        }
        public void Yellow(string letter, float size, float rotation = 0f) => Glyph(letter, size, Gold, rotation);
        public static readonly Color Gold = Palette.Hex(0xFFD23F);

        private void CatFace(float x, float y, Mood mood, float t) {
            if (_p.IsFlat) return;
            for (int i = -1; i <= 1; i += 2) {
                float at = x + i * 25;
                switch (mood) {
                    case Mood.Asleep:
                        _p.Arc(at, y + 4, MathF.PI * 1.1f, MathF.PI * 1.9f, 11, 2.6f, Palette.Cream);
                        break;
                    case Mood.Happy:
                        _p.Arc(at, y - 5, 0.2f, MathF.PI - 0.2f, 11, 2.6f, Palette.Cream);
                        break;
                    default:
                        float r = mood == Mood.Shocked ? 16 : 14;
                        _p.Circle(at, y, r, Palette.Hex(0xBFE86A));
                        bool blink = (t + 0.3f) % 3.4f < 0.12f;
                        if (blink) _p.Line(at - 12, y, at + 12, y, 4, Fur);
                        else _p.Oval(at, y, mood == Mood.Shocked ? 4 : 7, r - 3, Palette.Ink);
                        if (mood == Mood.Cross) _p.Line(at - i * 16, y + 8, at + i * 16, y + 19, 5, Fur);
                        break;
                }
            }
            _p.Triangle(x - 6, y - 16, x + 6, y - 16, x, y - 23, Palette.Hex(0xF2A9C4), 2);
            for (int i = -1; i <= 1; i += 2) {
                _p.Arc(x + i * 7, y - 23, MathF.PI * 1.05f, MathF.PI * 1.95f, 7, 2, Palette.Cream);
                for (int k = 0; k < 2; k++) _p.Line(x + i * 24, y - 20 - k * 6, x + i * 52, y - 17 - k * 10, 1.4f, Palette.Cream);
            }
            if (mood == Mood.Shocked) _p.Oval(x, y - 33, 7, 8, Palette.Hex(0x7A2B3A));
        }
        /// <summary>Only the head, around its middle.</summary>
        public void CatHead(float t, Mood mood, Color? fur = null) {
            Color c = fur ?? Fur, inner = Palette.Hex(0xF2A9C4);
            for (int i = -1; i <= 1; i += 2) {
                _p.Triangle(i * 56, 22, i * 16, 48, i * 50, 82, c, 6);
                if (!_p.IsFlat) _p.Triangle(i * 47, 34, i * 27, 48, i * 45, 66, inner, 3);
            }
            _p.Oval(0, 0, 64, 55, c);
            CatFace(0, 4, mood, t);
        }
        /// <summary>Lies down with the head on the left. She's 380 wide.</summary>
        /// <param name="paw">How far a paw reaches, from 0 to 1.</param>
        public void Cat(float t, Mood mood, float paw = 0f, Color? fur = null, float run = 0f) {
            Color c = fur ?? Fur, dark = fur == null ? Palette.Hex(0x2C2746) : Palette.Hex(0xA79FC4);
            float breathe = MathF.Sin(t * 1.7f) * (mood == Mood.Asleep ? 6f : 3f), wag = mood == Mood.Asleep ? 0f : MathF.Sin(t * 3.6f) * 26f;
            _p.Line(150, 40, 200, 70 + wag, 15, c);
            _p.Line(200, 70 + wag, 196 - wag * 0.3f, 128 + wag, 14, c);
            if (run > 0f) for (int i = 0; i < 4; i++) _p.Line(-80 + i * 62, 50, -80 + i * 62 + MathF.Sin(t * 20f + i * 1.7f) * 34f, 4, 17, i % 2 == 0 ? c : dark);
            _p.Oval(40, 84, 140, 82 + breathe, c);
            _p.Oval(84, 62, 84, 60, c);
            if (!_p.IsFlat) {
                _p.Arc(92, 54, 0.3f, 2.5f, 64, 4, dark);
                for (int i = 0; i < 3; i++) _p.Line(6 + i * 40, 150 + breathe - i * 3, 16 + i * 40, 122 + breathe - i * 3, 5, dark);
            }
            if (run <= 0f) {
                _p.Oval(-62, 15, 46, 16, c);
                _p.Oval(-20 - 130 * paw, 15 + 10 * MathF.Sin(t * 12f) * paw, 44, 15, c);
                if (paw > 0f) _p.Line(-20, 24, -20 - 110 * paw, 17, 14, c);
                if (!_p.IsFlat) _p.Oval(-88, 13, 17, 12, Palette.Cream);
            }
            if (!_p.IsFlat) _p.Oval(-60, 72, 44, 42, Palette.Cream);
            Frame f = _p.F;
            _p.F = f.Move(-84, 112 + breathe * 0.4f + (mood == Mood.Asleep ? -18f : 0f), mood == Mood.Asleep ? 0.12f : 0f);
            CatHead(t, mood, fur);
            _p.F = f;
        }
        /// <summary>Sits up and looks at us. Her chin is about 190 above the bottom.</summary>
        public void Sitting(float t, Mood mood) {
            float breathe = MathF.Sin(t * 1.9f) * 4f;
            _p.Oval(0, 96, 150, 104 + breathe, Fur);
            if (!_p.IsFlat) _p.Oval(0, 92, 70, 78, Palette.Cream);
            for (int i = -1; i <= 1; i += 2) _p.Oval(i * 52, 16, 42, 17, Fur);
            Frame f = _p.F;
            _p.F = f.Move(0, 226 + breathe, 0f, 1.12f);
            CatHead(t, mood);
            _p.F = f;
        }

        public void Man(float t, float run, float fright) {
            _art.Body(t, Palette.Hex(0xE8604F), Palette.Hex(0x3F5FB8), run, fright);
            if (_p.IsFlat) return;
            _p.Arc(0, 116, 0.25f, MathF.PI - 0.25f, 25, 5, Palette.Hex(0x6B3A2A));
            _p.Circle(-5, 143, 7, Palette.Hex(0x6B3A2A));
        }

        /// <summary>It's 640 wide, and we can see what's in it.</summary>
        public void BoxBack(float height) {
            _p.Box(0, height / 2f, 640, height, Inside);
            if (height < 200f) return;
            _p.Box(0, 12, 640, 24, InsideDark);
            // This side up.
            for (int i = 0; i < 2; i++) {
                float x = -262 + i * 46;
                _p.Box(x, height - 138, 12, 44, InsideDark, 2);
                _p.Triangle(x - 19, height - 118, x + 19, height - 118, x, height - 90, InsideDark, 2);
            }
            _p.Box(-239, height - 172, 92, 9, InsideDark, 2);
        }
        /// <param name="open">From 0 to 1, for the lid.</param>
        public void BoxFront(float height, float open, bool taped) {
            for (int i = -1; i <= 1; i += 2) {
                _p.Box(i * 320, height / 2f, 20, height + 12, Card, 4);
                float a = open * 2.15f;
                var hinge = new Vector2(i * 320, height);
                Vector2 end = hinge + new Vector2(-i * MathF.Cos(a), MathF.Sin(a)) * 312f;
                _p.Line(hinge.X, hinge.Y, end.X, end.Y, 10, Card);
                if (!_p.IsFlat) _p.Line(hinge.X, hinge.Y + 4, end.X, end.Y + 4, 3, CardLight);
            }
            _p.Box(0, 2, 660, 18, Card, 4);
            if (!taped) return;
            _p.Box(0, height + 4, 250, 22, Tape, 3);
            if (!_p.IsFlat) for (int i = -3; i <= 3; i++) _p.Box(i * 36, height + 4, 12, 22, Palette.Hex(0x56A9A0));
        }

        /// <summary>Two hands that came for the box. They're at its sides, and their sleeves go up out of sight.</summary>
        public void Hands(float height) {
            for (int i = -1; i <= 1; i += 2) {
                _p.Line(i * 372, height * 0.55f, i * 440, height + 1500, 52, Palette.Hex(0x3F7BD1));
                _p.Line(i * 372, height * 0.5f, i * 375, height * 0.62f, 56, Palette.Hex(0xF2C14E));
                _p.Circle(i * 358, height * 0.36f, 50, Palette.Skin);
                for (int k = 0; k < 3; k++) _p.Line(i * 350, height * 0.36f + 26 - k * 30, i * 296, height * 0.36f + 20 - k * 30, 15, Palette.Skin);
            }
        }

        public void Icon(Letter move) {
            Frame f = _p.F;
            Color brown = Palette.Hex(0x8A5A3A);
            string letter = move switch {
                Letter.Arch or Letter.Cup => "U",
                Letter.Pillar or Letter.Pick => "T",
                Letter.Ladder or Letter.Climb => "H",
                Letter.Snip or Letter.Tape or Letter.Close => "X",
                Letter.Wake => "B",
                Letter.Yarn or Letter.Hole => "O",
                Letter.Flag => "F",
                Letter.Comb => "E",
                _ => "",
            };
            switch (move) {
                case Letter.Arch:
                    _p.Circle(0, 0, 44, Inside);
                    Glyph(letter, 82, Palette.Ink, MathF.PI);
                    break;
                case Letter.Go:
                    _p.Circle(0, 0, 44, Inside);
                    _p.Box(0, -12, 46, 54, Palette.Hex(0xBFE3DC), 4);
                    _p.Circle(0, 12, 23, Palette.Hex(0xBFE3DC));
                    _p.F = f.Move(0, -36, 0, 0.42f);
                    Man(0f, 0f, 0f);
                    break;
                case Letter.Climb:
                    _p.F = f.Move(-10, -2);
                    Glyph(letter, 76, Palette.Ink);
                    _p.F = f.Move(12, -28, 0, 0.42f);
                    Man(0f, 0f, 1f);
                    break;
                case Letter.Cup or Letter.Comb or Letter.Wake:
                    _p.F = f.Move(-2, -12, 0, 0.52f);
                    CatHead(1f, move == Letter.Comb ? Mood.Happy : Mood.Awake);
                    _p.F = f.Move(move == Letter.Cup ? 0 : 24, move == Letter.Cup ? -24 : 24);
                    Glyph(letter, move == Letter.Cup ? 62 : 52, move == Letter.Cup ? Gold : Palette.Ink);
                    break;
                case Letter.Pick or Letter.Flag or Letter.Close:
                    _p.F = f.Move(-14, -42, 0, 0.5f);
                    Man(0f, 0f, move == Letter.Close ? 1f : 0f);
                    _p.F = f.Move(19, 2);
                    Glyph(letter, 64, Palette.Ink, move == Letter.Pick ? -0.5f : 0f);
                    break;
                case Letter.Tape or Letter.Snip:
                    _p.Circle(0, 0, 44, move == Letter.Tape ? Tape : Inside);
                    for (int i = 0; i < 3; i++) _p.Line(-30 + i * 26, -28, -20 + i * 26, -28, 3, brown);
                    _p.F = f.Move(0, 6);
                    Glyph(letter, 76, Palette.Ink);
                    break;
                case Letter.Hole:
                    _p.Circle(0, 0, 44, Inside);
                    _p.Circle(0, 0, 24, Palette.Ink);
                    Glyph(letter, 82, Gold);
                    break;
                case Letter.Pillar:
                    _p.Box(0, 34, 84, 10, brown, 3);
                    _p.Box(0, -36, 84, 10, brown, 3);
                    Glyph(letter, 80, Palette.Ink);
                    break;
                default:
                    if (move == Letter.Yarn) for (int i = 0; i < 3; i++) _p.Line(-44, -12 + i * 14, -32, -12 + i * 14, 3, brown);
                    _p.F = f.Move(move == Letter.Yarn ? 6 : 0, 0);
                    Glyph(letter, 78, Palette.Ink);
                    break;
            }
            _p.F = f;
        }
        public void Icon(ParcelEnding ending) {
            Frame f = _p.F;
            switch (ending) {
                case ParcelEnding.TradingPlaces:
                    _p.Circle(0, 0, 48, Palette.Hex(0x9ED6CB));
                    _p.F = f.Move(-12, -38, 0, 0.1f);
                    BoxBack(300);
                    _p.F = f.Move(-12, 8, 0, 0.42f);
                    CatHead(1f, Mood.Happy);
                    _p.F = f.Move(-12, -38, 0, 0.1f);
                    _p.Box(0, 120, 660, 240, Card, 20);
                    _p.F = f.Move(30, -38, 0, 0.36f);
                    Man(0f, 0f, 0.4f);
                    break;
                case ParcelEnding.IfItFits:
                    _p.F = f.Move(0, 2, 0, 0.6f);
                    CatHead(1f, Mood.Happy);
                    _p.F = f;
                    _p.Box(0, -30, 78, 28, Card, 3);
                    for (int i = -1; i <= 1; i += 2) _p.Line(i * 39, -17, i * 50, -2, 4, CardLight);
                    break;
                case ParcelEnding.Folded:
                    _p.Box(0, -24, 80, 12, Card, 3);
                    _p.Box(0, -11, 76, 10, CardLight, 3);
                    _p.F = f.Move(4, -6, 0, 0.24f);
                    Cat(1f, Mood.Asleep);
                    break;
                case ParcelEnding.PickOfTheLitter:
                    _p.F = f.Move(8, 12, 0, 0.56f);
                    CatHead(1f, Mood.Awake);
                    _p.F = f.Move(-4, -48, 0.25f, 0.36f);
                    Man(0f, 0f, 1f);
                    break;
                case ParcelEnding.LowCeiling:
                    _p.Box(0, 22, 88, 14, Card, 3);
                    _p.F = f.Move(0, -62, 0, 0.56f);
                    Man(0f, 0f, 1f);
                    _p.F = f;
                    for (int i = -1; i <= 1; i += 2) _p.Sb.FillStar(_p.F.At(i * 31, 2), 5, 10 * _p.F.Scale, 5 * _p.F.Scale, Gold);
                    break;
                case ParcelEnding.TightFit:
                    _p.Circle(0, 4, 42, Inside);
                    Glyph("O", 84, Gold);
                    Stuck(0f);
                    break;
                case ParcelEnding.BottomedOut:
                    Glyph("T", 90, Gold, 0.45f);
                    _p.F = f.Move(-2, -44, 0, 0.44f);
                    Man(0f, 0f, 1f);
                    break;
                case ParcelEnding.Closed:
                    Glyph("X", 106, Palette.Red);
                    break;
                case ParcelEnding.HomeSweetHome:
                    _p.F = f.Move(14, 2);
                    Glyph("F", 88, Palette.Red);
                    _p.F = f.Move(-18, -40, 0, 0.48f);
                    Man(0f, 0f, 0f);
                    break;
                case ParcelEnding.Catpuccino:
                    _p.F = f.Move(0, 14, 0, 0.46f);
                    CatHead(1f, Mood.Happy);
                    _p.F = f.Move(0, -18);
                    _p.Box(0, 4, 24, 26, Fur, 8);
                    Glyph("U", 68, Gold);
                    break;
                case ParcelEnding.FurReal:
                    _p.F = f.Move(20, 8, 0, 0.42f);
                    CatHead(1f, Mood.Happy, Fluff);
                    _p.F = f.Move(-16, -10, 0, 0.46f);
                    CatHead(1f, Mood.Shocked);
                    break;
                default:
                    _p.Box(0, -6, 66, 50, Card, 4);
                    _p.Box(0, -6, 16, 50, Tape);
                    _p.Box(0, 12, 66, 5, CardLight);
                    for (int i = 0; i < 3; i++) _p.Line(-48, -22 + i * 16, -40, -22 + i * 16, 3, Palette.Ink);
                    break;
            }
            _p.F = f;
        }
        /// <summary>The half of him that didn't make it through.</summary>
        public void Stuck(float t) {
            Color pants = Palette.Hex(0x3F5FB8);
            for (int i = -1; i <= 1; i += 2) {
                float kick = MathF.Sin(t * 11f + i) * 7f;
                _p.Line(i * 9, -10, i * 14 + kick, -38, 7, pants);
                _p.Oval(i * 14 + kick, -44, 10, 6, Palette.Hex(0x6B3A2A));
            }
            _p.Oval(0, 2, 24, 22, pants);
            if (!_p.IsFlat) _p.Line(0, 14, 0, -6, 2, Palette.Hex(0x2C4590));
        }

        /// <summary>For the map: a small planet with a parcel on it.</summary>
        public void Planet(float t, float radius) {
            Frame f = _p.F;
            _p.Circle(0, 0, radius, Palette.Hex(0x4FA79C));
            if (!_p.IsFlat) {
                _p.Circle(0, 0, radius - 24, Palette.Hex(0x3C8880));
                _p.Circle(0, 0, 90, Palette.Hex(0x2C655F));
            }
            _p.F = f.Move(0, radius - 10, -0.03f);
            _p.Box(0, 36, 118, 76, Card, 5);
            if (!_p.IsFlat) {
                _p.Box(0, 36, 26, 76, Tape);
                _p.Box(0, 66, 118, 7, CardLight);
            }
            _p.F = f.Move(2, radius + 64, -0.03f, 0.3f);
            Cat(t, Mood.Asleep);
            _p.F = f;
        }

        public static readonly Color Fur = Palette.Hex(0x433C66), Fluff = Palette.Hex(0xCFC8E4);
        public static readonly Color Card = Palette.Hex(0xB97A45), CardLight = Palette.Hex(0xD9A066), Inside = Palette.Hex(0xE0B07A), InsideDark = Palette.Hex(0xC8935B), Tape = Palette.Hex(0x7CCBC1);
        private readonly Pen _p;
        private readonly Sprites _art;
        private readonly ShapeFont _font;
    }
}
