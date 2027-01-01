using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>A lady with a big wig, her mirror, and the one who came to dance with her.</summary>
    public class VanitySprites {
        public VanitySprites(Pen pen, Sprites art) {
            _p = pen;
            _art = art;
        }

        public enum Mood { Calm, Proud, Sneezing, Shocked, Cross, Kissing, Sooty, Bored }

        /// <summary>Looks to the right. She's 520 tall, and her feet are at <see cref="Front"/> and <see cref="Rear"/>.</summary>
        /// <param name="hand">Where her hand is, if it isn't at her side.</param>
        public void Lady(float t, Mood mood, Vector2? hand = null) {
            bool sooty = mood == Mood.Sooty;
            Color gown = sooty ? Palette.Hex(0x4A3A56) : Palette.Hex(0xE0567F), dark = sooty ? Palette.Hex(0x372A45) : Palette.Hex(0xB23A69), skin = sooty ? Palette.Hex(0x7A5548) : Palette.Hex(0xF7CDA8), wig = sooty ? Palette.Hex(0x6F6480) : Palette.Hex(0xF3EEFA), shade = sooty ? Palette.Hex(0x55496A) : Palette.Hex(0xD6CBE8);
            // Legs, in striped stockings.
            for (int i = -1; i <= 1; i += 2) {
                _p.Line(i * 36, 78, i * 36, 20, 11, skin);
                if (!_p.IsFlat) for (int k = 0; k < 3; k++) _p.Box(i * 36, 34 + k * 17, 22, 7, dark);
                _p.Oval(i * 36 + 8, 11, 20, 11, skin);
            }
            _p.Triangle(-118, 82, 118, 82, 0, 286, gown, 20);
            _p.Oval(0, 84, 130, 26, gown);
            for (int i = -3; i <= 3; i++) _p.Circle(i * 37, 76 - (i * i) * 0.8f, 19, i % 2 == 0 ? dark : gown);
            _p.Box(0, 262, 76, 92, gown, 26);
            if (!_p.IsFlat) {
                for (int i = 0; i < 3; i++) _p.Arc(0, 250 - i * 46, MathF.PI * 1.2f, MathF.PI * 1.8f, 62 + i * 22, 5, dark);
                for (int i = 0; i < 3; i++) _p.Circle(8, 292 - i * 24, 6, Palette.LavaHot);
            }
            float breathe = MathF.Sin(t * 2f) * 3f, sneeze = mood == Mood.Sneezing ? 1f : 0f;
            // The arm in the back holds a fan.
            _p.Line(-32, 290, -84, 232 + breathe, 12, dark);
            _p.Circle(-86, 228 + breathe, 11, skin);
            for (int i = 0; i < 4; i++) _p.Triangle(-88, 226 + breathe, -128 - i * 6, 262 - i * 24 + breathe, -126 - i * 6, 242 - i * 24 + breathe, i % 2 == 0 ? Palette.LavaHot : Palette.Hex(0xE59E1F), 3);
            float up = mood switch { Mood.Sneezing => 0.55f, Mood.Shocked => 1f, _ => 0f };
            Vector2 at = Vector2.Lerp(new Vector2(78, 226 - breathe), new Vector2(52, 348), up);
            Arm(Shoulder, ElbowFor(hand ?? at), hand ?? at, dark, skin);

            Frame f = _p.F;
            _p.F = f.Move(4, 312, sneeze * (0.18f + 0.05f * MathF.Sin(t * 30f)) + (mood == Mood.Bored ? 0.22f : 0f));
            _p.Box(0, 14, 28, 44, skin, 10);
            // The wig goes all the way up.
            for (int i = 0; i < 3; i++) _p.Circle(-38, 22 + i * 30, 20, i % 2 == 0 ? shade : wig);
            _p.Oval(-6, 104, 58, 62, wig);
            _p.Oval(-4, 168, 42, 42, wig);
            _p.Circle(-2, 212, 24, wig);
            _p.Oval(8, 60, 41, 45, skin);
            _p.Oval(-6, 104, 50, 19, wig);
            if (!_p.IsFlat) {
                _p.Arc(-6, 132, MathF.PI * 1.15f, MathF.PI * 1.85f, 44, 4, shade);
                _p.Arc(-4, 182, MathF.PI * 1.15f, MathF.PI * 1.85f, 32, 4, shade);
            }
            for (int i = -1; i <= 1; i += 2) _p.Triangle(16, 142, 16 + i * 30, 158, 16 + i * 30, 126, Palette.Red, 5);
            _p.Circle(16, 142, 8, Palette.LavaHot);
            Face(t, mood);
            _p.F = f;
        }
        /// <summary>The part of her arm that's out of the mirror.</summary>
        /// <param name="from">Where it comes out.</param>
        /// <param name="elbow">Null when it's still in there.</param>
        public void Arm(Vector2 from, Vector2? elbow, Vector2 hand) {
            if (elbow is Vector2 e) Arm(from, e, hand, Palette.Hex(0xB23A69), Palette.Hex(0xF7CDA8));
            else Forearm(from, hand, Palette.Hex(0xF7CDA8));
        }
        private void Arm(Vector2 from, Vector2 elbow, Vector2 hand, Color sleeve, Color skin) {
            _p.Line(from.X, from.Y, elbow.X, elbow.Y, 13, sleeve);
            Forearm(elbow, hand, skin);
            if (!_p.IsFlat) _p.Circle(elbow.X, elbow.Y, 15, Palette.Cream);
        }
        private void Forearm(Vector2 from, Vector2 hand, Color skin) {
            _p.Line(from.X, from.Y, hand.X, hand.Y, 10, skin);
            _p.Circle(hand.X, hand.Y, 13, skin);
            Vector2 way = hand - from;
            if (way.LengthSquared() < 1f) return;
            way.Normalize();
            var side = new Vector2(-way.Y, way.X);
            for (int i = -1; i <= 1; i++) {
                Vector2 tip = hand + way * (i == 0 ? 21 : 17) + side * i * 10;
                _p.Line(hand.X, hand.Y, tip.X, tip.Y, 4.5f, skin);
            }
        }
        /// <summary>It bends away from her when she reaches far.</summary>
        public static Vector2 ElbowFor(Vector2 hand) {
            Vector2 way = hand - Shoulder;
            float length = way.Length();
            return Shoulder + way * 0.5f + new Vector2(-way.Y, way.X) / length * (18f + 0.07f * length);
        }
        private void Face(float t, Mood mood) {
            if (_p.IsFlat) return;
            _p.Oval(-8, 42, 11, 7, Palette.Hex(0xF08FA0));
            _p.Oval(38, 42, 9, 7, Palette.Hex(0xF08FA0));
            bool shut = mood is Mood.Proud or Mood.Sneezing or Mood.Kissing or Mood.Bored;
            for (int i = 0; i < 2; i++) {
                float x = 2 + i * 27;
                if (shut) _p.Arc(x, mood == Mood.Proud ? 58 : 66, mood == Mood.Proud ? 0.3f : MathF.PI * 1.15f, mood == Mood.Proud ? MathF.PI - 0.3f : MathF.PI * 1.85f, 8, 2.8f, Palette.Ink);
                else {
                    float r = mood == Mood.Shocked || mood == Mood.Sooty ? 10f : 8f;
                    _p.Circle(x, 62, r, Color.White);
                    _p.Circle(x + 2, 62, r * 0.55f, Palette.Ink);
                }
                if (mood == Mood.Cross) _p.Line(x - 9 + i * 18, 77, x + 9 - i * 18, 70, 3, Palette.Ink);
                else _p.Arc(x, 72, 0.6f, MathF.PI - 0.6f, 11, 2.4f, Palette.Hex(0x6F6480));
            }
            _p.Oval(18, 50, 5, 7, Palette.Hex(0xE8A883));
            switch (mood) {
                case Mood.Sneezing or Mood.Shocked or Mood.Sooty:
                    _p.Oval(16, 30, 9, 12, Palette.Hex(0x7A2B3A));
                    break;
                case Mood.Cross:
                    _p.Arc(16, 24, 0.4f, MathF.PI - 0.4f, 9, 3, Palette.Red);
                    break;
                case Mood.Kissing:
                    _p.Circle(30, 33, 8, Palette.Red);
                    break;
                default:
                    _p.Arc(16, 40, MathF.PI * 1.15f, MathF.PI * 1.85f, 10, 3.5f, Palette.Red);
                    break;
            }
            _p.Circle(36, 28, 2.6f, Palette.Ink);
        }

        /// <summary>It points to the right, with the heel on the left.</summary>
        public void Shoe() {
            Color teal = Palette.Hex(0x2FB5A6), dark = Palette.Hex(0x1F8379);
            _p.Line(-22, 22, -26, 3, 5, dark);
            _p.Triangle(-32, 34, -14, 12, 34, 6, teal, 6);
            _p.Oval(18, 11, 23, 11, teal);
            if (_p.IsFlat) return;
            _p.Circle(14, 20, 8, Palette.LavaHot);
            _p.Circle(14, 20, 4, Palette.Cream);
        }

        /// <summary>The frame, without the glass. The glass is 380 wide and 720 tall around the origin.</summary>
        public void Frame() {
            Color gold = Palette.Hex(0xE5A93C), dark = Palette.Hex(0xB57C26);
            _p.Box(0, 0, 440, 780, dark, 220);
            _p.Box(0, 4, 424, 764, gold, 212);
            for (int i = 0; i < 12; i++) {
                float a = i * MathF.PI / 6f;
                _p.Circle(MathF.Cos(a) * 208, MathF.Sin(a) * 176 + MathF.Sign(MathF.Round(MathF.Sin(a), 3)) * 190, 14, dark);
            }
        }
        public void Sill() {
            _p.Box(0, 20, 470, 44, Palette.Hex(0xB57C26), 9);
            _p.Box(0, 36, 490, 18, Palette.Hex(0xE5A93C), 7);
            for (int i = -1; i <= 1; i += 2) _p.Box(i * 190, -12, 40, 30, Palette.Hex(0x8C5E1F), 6);
        }
        public void Cracks() {
            for (int i = 0; i < 9; i++) {
                float a = i * 0.7f + 0.2f;
                Vector2 m = new(MathF.Cos(a) * 90, MathF.Sin(a) * 130), e = new(MathF.Cos(a + 0.22f) * 300, MathF.Sin(a + 0.1f) * 400);
                _p.Line(0, 0, m.X, m.Y, 4, Color.White);
                _p.Line(m.X, m.Y, e.X, e.Y, 3, Color.White);
                _p.Line(m.X, m.Y, MathF.Cos(a + 0.7f) * 90, MathF.Sin(a + 0.7f) * 130, 2.5f, Color.White);
            }
        }
        /// <param name="down">How much of the mirror it covers, from 0 to 1.</param>
        public void Sheet(float t, float down) {
            Color cloth = Palette.Hex(0x8C7BC9), dark = Palette.Hex(0x6E5FAB);
            float h = 800 * down;
            _p.Box(0, 410 - h * 0.5f, 468, h, cloth, MathF.Min(h * 0.5f, 150));
            for (int i = -2; i <= 2; i++) _p.Circle(i * 94, 416 - h + 22 * MathF.Abs(i % 2), 47, cloth);
            if (_p.IsFlat) return;
            for (int i = -2; i <= 2; i++) _p.Line(i * 88 + 20, 360, i * 92 + 10 + MathF.Sin(t + i) * 3f, 430 - h, 5, dark);
        }
        public void Folded() {
            for (int i = 0; i < 3; i++) _p.Box(i % 2 * 4, 12 + i * 21, 132 - i * 6, 23, i % 2 == 0 ? Palette.Hex(0x8C7BC9) : Palette.Hex(0x6E5FAB), 9);
        }

        public void Table() {
            _p.Box(0, 176, 176, 22, Palette.Hex(0x8A4B38), 6);
            _p.Box(0, 160, 150, 14, Palette.Hex(0x6E3A2E), 4);
            _p.Line(0, 158, 0, 26, 12, Palette.Hex(0x8A4B38));
            for (int i = -1; i <= 1; i += 2) _p.Line(0, 36, i * 48, 6, 9, Palette.Hex(0x6E3A2E));
        }
        public void Candle(float t, float lit) {
            Color gold = Palette.Hex(0xE5A93C);
            _p.Oval(0, 6, 36, 9, gold);
            _p.Box(0, 20, 22, 26, gold, 5);
            _p.Box(0, 62, 26, 72, Palette.Cream, 5);
            _p.Circle(-12, 84, 7, Palette.Cream);
            _p.Line(0, 98, 0, 108, 2.5f, Palette.Ink);
            if (lit < 0.05f) return;
            Frame f = _p.F;
            _p.F = f.Move(0, 102);
            _art.Flame(t, 0.72f * lit);
            _p.F = f;
        }
        public void Perfume() {
            _p.Oval(0, 30, 32, 30, Palette.Hex(0xF2A0C0));
            _p.Box(0, 62, 18, 16, Palette.Hex(0xE5A93C), 3);
            _p.Line(6, 70, 26, 74, 5, Palette.Hex(0xE5A93C));
            _p.Line(-6, 70, -26, 64, 3.5f, Palette.Hex(0x8C3F6E));
            _p.Oval(-38, 58, 16, 14, Palette.Hex(0xC9517F));
            if (_p.IsFlat) return;
            _p.Oval(0, 24, 24, 20, Palette.Hex(0xE0567F));
            _p.Oval(-12, 38, 5, 9, Palette.Hex(0xFBDCE7), 0.5f);
        }
        /// <param name="open">From 0 to 1.</param>
        public void Door(float t, float open, bool late) {
            _p.Box(0, 262, 208, 536, Palette.Hex(0x6E3A2E), 10);
            _p.Box(0, 254, 176, 508, Palette.Hex(0x1F2A5C), 4);
            if (!_p.IsFlat) {
                for (int i = 0; i < 7; i++) _p.Circle(-70 + i * 23, 320 + i * 61 % 170, 2.5f, Palette.Cream);
                _p.Box(0, 24, 176, 48, Palette.Hex(0x3F8A5B));
                Frame f = _p.F;
                _p.F = f.Move(0, 44);
                Coach(t, late);
                _p.F = f;
            }
            if (open > 0.97f) return;
            float w = 176 * (1f - open);
            _p.Box(-88 + w * 0.5f, 254, w, 508, Palette.Hex(0xA8633F), 4);
            if (_p.IsFlat || w < 50) return;
            for (int i = 0; i < 2; i++) _p.Box(-88 + w * 0.5f, 140 + i * 230, w - 46 * (1f - open) - 8, 180, Palette.Hex(0x8A4B38), 5);
            _p.Circle(-88 + w - 18, 250, 9, Palette.LavaHot);
        }
        private void Coach(float t, bool late) {
            Color orange = Palette.Hex(0xF08A35);
            for (int i = -1; i <= 1; i++) _p.Oval(i * 26, 66, 32, 44, i == 0 ? orange : Palette.Hex(0xD9702A));
            _p.Line(0, 108, 6, 126, 6, Palette.Leaf);
            if (late) return;
            _p.Box(0, 66, 36, 44, Palette.Hex(0xFFE9A8), 8);
            for (int i = -1; i <= 1; i += 2) {
                _p.Circle(i * 40, 14, 20, Palette.Hex(0xE5A93C));
                _p.Circle(i * 40, 14, 8, Palette.Hex(0x8C5E1F));
            }
        }
        /// <summary>From noon to midnight.</summary>
        public void Clock(float done) {
            _p.Circle(0, 0, 62, Palette.Hex(0x8C5E1F));
            _p.Circle(0, 0, 51, Palette.Cream);
            if (_p.IsFlat) return;
            _p.Sb.FillPie(_p.F.Origin, -MathF.PI / 2f + MathF.Tau * done, MathF.PI * 1.5f, 42f * _p.F.Scale, _p.Ink(Palette.Hex(0xF2C14E)));
            for (int i = 0; i < 12; i++) _p.Circle(MathF.Cos(i * MathF.PI / 6f) * 43, MathF.Sin(i * MathF.PI / 6f) * 43, i == 3 ? 6 : 2.6f, i == 3 ? Palette.Red : Palette.Stone);
            float a = MathF.PI / 2f - MathF.Tau * done;
            _p.Line(0, 0, MathF.Cos(a) * 34, MathF.Sin(a) * 34, 4.5f, Palette.Ink);
            _p.Circle(0, 0, 6, Palette.Ink);
        }

        public void Duke(float t, bool shocked) {
            Frame f = _p.F;
            _art.Body(t, Palette.Hex(0x4650C4), Palette.Cream, 0f, shocked ? 1f : 0f);
            _p.Line(-18, 82, 18, 48, 6, Palette.Red);
            for (int i = -1; i <= 1; i += 2) _p.Box(i * 24, 84, 16, 9, Palette.LavaHot, 3);
            _p.Arc(0, 116, 0.5f, MathF.PI + 0.5f, 25, 8, Palette.Hex(0x3A2A3F));
            for (int i = -1; i <= 1; i++) _p.Triangle(-4 + i * 15 - 9, 138, -4 + i * 15 + 9, 138, -4 + i * 16, 164, Palette.LavaHot, 2);
            if (!_p.IsFlat) for (int i = -1; i <= 1; i += 2) _p.Oval(9 + i * 7, 106, 9, 4, Palette.Hex(0x3A2A3F), i * -0.3f);
            _p.F = f;
        }
        public void Star(float size, Color c) => _p.Sb.FillStar(_p.F.Origin, 4, size * _p.F.Scale, size * 0.3f * _p.F.Scale, c, 2f);

        public void Icon(Primp move) {
            Frame f = _p.F;
            switch (move) {
                case Primp.Candle:
                    _p.F = f.Move(0, -42, 0, 0.62f);
                    Candle(0f, 1f);
                    break;
                case Primp.Shoe or Primp.Back:
                    _p.F = f.Move(move == Primp.Shoe ? -2 : 2, move == Primp.Shoe ? -28 : -36, 0, 0.9f, move == Primp.Back);
                    Shoe();
                    _p.F = f.Move(0, 24, move == Primp.Shoe ? 0f : MathF.PI);
                    Arrow();
                    break;
                case Primp.Perfume:
                    _p.F = f.Move(4, -38, 0, 0.94f);
                    Perfume();
                    break;
                case Primp.Take:
                    _p.Oval(0, 0, 30, 44, Palette.Hex(0xE5A93C));
                    _p.Oval(0, 0, 23, 37, Palette.Hex(0x8FC6DE));
                    _p.F = f.Move(-2, -16, 0, 0.95f, true);
                    Shoe();
                    break;
                case Primp.Wear:
                    _p.F = f.Move(-16, -8, 0, 0.66f);
                    Shoe();
                    _p.F = f.Move(16, -28, 0, 0.66f, true);
                    Shoe();
                    break;
                case Primp.Cover:
                    _p.F = f.Move(0, -4, 0, 0.11f);
                    Frame();
                    Sheet(0f, 0.72f);
                    break;
                case Primp.Leave:
                    _p.F = f.Move(0, -44, 0, 0.165f);
                    Door(0f, 1f, false);
                    break;
                case Primp.Kiss:
                    _p.Oval(-14, 8, 17, 10, Palette.Red, -0.35f);
                    _p.Oval(14, 8, 17, 10, Palette.Red, 0.35f);
                    _p.Oval(0, -8, 26, 13, Palette.Red);
                    if (!_p.IsFlat) _p.Oval(0, 0, 18, 3.5f, Palette.Hex(0x7A2B3A));
                    break;
                default:
                    _p.F = f.Move(0, -40, 0, 0.58f);
                    Folded();
                    _p.F = f.Move(0, -8, 0, 0.9f);
                    _art.Flame(0f, 1f);
                    break;
            }
            _p.F = f;
        }
        private void Arrow() {
            _p.Line(-16, 0, 10, 0, 4, Palette.Ink);
            _p.Triangle(8, 12, 8, -12, 24, 0, Palette.Ink, 2);
        }
        private void Head(Mood mood, float x, float y, float size, bool flip = false) {
            Frame f = _p.F;
            _p.F = f.Move(x, y, 0, size, flip).Move(-8, -400);
            Lady(0f, mood);
            _p.F = f;
        }
        public void Icon(VanityEnding ending) {
            Frame f = _p.F;
            switch (ending) {
                case VanityEnding.BelleOfTheBall:
                    Head(Mood.Proud, 0, 0, 0.36f);
                    _p.F = f.Move(-30, 28);
                    Star(16, Palette.LavaHot);
                    _p.F = f.Move(32, 32);
                    Star(13, Palette.LavaHot);
                    break;
                case VanityEnding.DoubleDate:
                    Head(Mood.Proud, -20, -2, 0.27f);
                    Head(Mood.Cross, 20, -2, 0.27f, true);
                    break;
                case VanityEnding.HopToIt:
                    _p.Line(4, 46, -2, -14, 11, Palette.Hex(0xF7CDA8));
                    _p.F = f.Move(4, -32, -0.15f, 1f);
                    Shoe();
                    break;
                case VanityEnding.Footloose:
                    for (int i = 0; i < 2; i++) {
                        _p.Oval(-17 + i * 34, -8, 12, 20, Palette.Hex(0xF7CDA8), i == 0 ? 0.25f : -0.25f);
                        for (int k = 0; k < 4; k++) _p.Circle(-31 + i * 34 + k * 8, 18 + (k is 1 or 2 ? 4 : 0), 4.5f - k * (i == 0 ? -0.4f : 0.4f), Palette.Hex(0xF7CDA8));
                    }
                    break;
                case VanityEnding.LookingGlass:
                    _p.Oval(0, 0, 36, 47, Palette.Hex(0xE5A93C));
                    _p.Oval(0, 0, 29, 40, Palette.Hex(0x8FC6DE));
                    Head(Mood.Shocked, 0, 2, 0.22f);
                    break;
                case VanityEnding.FairTrade:
                    _p.F = f.Move(-8, -26, 0, 0.95f);
                    Shoe();
                    _p.F = f.Move(30, 4);
                    _p.Circle(0, 0, 11, Palette.Hex(0xF7CDA8));
                    for (int i = 0; i < 3; i++) _p.Line(0, i * 8 - 8, -20, i * 9 - 10, 5, Palette.Hex(0xF7CDA8));
                    _p.Line(8, 0, 26, 8, 9, Palette.Hex(0x9C7FC4));
                    break;
                case VanityEnding.BlessYou:
                    _p.Oval(0, 0, 36, 47, Palette.Hex(0xE5A93C));
                    _p.Oval(0, 0, 29, 40, Palette.Hex(0x4B7F9C));
                    for (int i = 0; i < 6; i++) _p.Line(0, 2, MathF.Cos(i * 1.05f + 0.3f) * 26, MathF.Sin(i * 1.05f + 0.3f) * 32, 2.4f, Color.White);
                    break;
                case VanityEnding.FootDown:
                    Head(Mood.Cross, 0, 0, 0.36f, true);
                    break;
                case VanityEnding.FashionablyLate:
                    _p.F = f.Move(0, 0, 0, 0.7f);
                    Clock(0.97f);
                    break;
                case VanityEnding.SelfLove:
                    Head(Mood.Kissing, -23, -8, 0.24f);
                    Head(Mood.Kissing, 23, -8, 0.24f, true);
                    _p.F = f.Move(0, 30, 0, 0.9f);
                    _art.Heart(1f, Palette.Red);
                    break;
                default:
                    _p.F = f.Move(0, -42, 0, 1f);
                    _art.Flame(0f, 1.2f);
                    _p.F = f;
                    Head(Mood.Sooty, 0, -10, 0.25f);
                    break;
            }
            _p.F = f;
        }

        /// <summary>For the map: a small planet with a mirror on it.</summary>
        public void Planet(float t, float radius) {
            Frame f = _p.F;
            _p.Circle(0, 0, radius, Palette.Hex(0x6E5FAB));
            if (!_p.IsFlat) {
                _p.Circle(0, 0, radius - 24, Palette.Hex(0x55478C));
                _p.Circle(0, 0, 90, Palette.Hex(0x3A3068));
            }
            _p.F = f.Move(-50, radius - 14, -0.1f, 0.31f);
            Lady(t, Mood.Calm);
            _p.F = f.Move(50, radius + 76, 0.08f, 0.2f);
            Frame();
            _p.Box(0, 0, 380, 720, Palette.Hex(0x8FC6DE), 190);
            _p.F = f.Move(50, radius + 14, 0.08f, 0.2f, true);
            Lady(t, Mood.Calm);
            _p.F = f;
        }

        public const float Front = 44f, Rear = -28f;
        public static readonly Vector2 Shoulder = new(32, 290);
        private readonly Pen _p;
        private readonly Sprites _art;
    }
}
