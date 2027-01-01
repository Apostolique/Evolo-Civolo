using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>A family, a birthday, and everything that went wrong with it.</summary>
    public class PartySprites {
        public PartySprites(Pen pen, Sprites art) {
            _p = pen;
            _art = art;
            _house = new HouseSprites(pen, art);
        }

        /// <param name="mood">From -1 for sad to 1 for happy.</param>
        public void Girl(float t, float fright, float mood) {
            Color hair = Palette.Hex(0xE8853C);
            for (int i = -1; i <= 1; i += 2) _p.Circle(i * 34, 122, 15, hair);
            _art.Body(t, Palette.Hex(0xF27CA8), Palette.Hex(0x8C4A9E), 0f, fright);
            _p.Triangle(-32, 34, 32, 34, 0, 84, Palette.Hex(0xF27CA8), 6);
            _p.Arc(0, 116, 0.35f, MathF.PI - 0.1f, 25, 8, hair);
            PartyHat(0, 138, Palette.Hex(0x59C2A8));
            Mouth(8, 107, mood, fright);
        }
        public void Dad(float t, float fright, float mood) {
            Color hair = Palette.Hex(0x5A3428);
            _art.Body(t, Palette.Hex(0x4673BF), Palette.Hex(0x3A3358), 0f, fright);
            _p.Arc(0, 116, 0.5f, MathF.PI + 0.35f, 25, 9, hair);
            if (!_p.IsFlat) {
                _p.Hoop(-1, 117, 9, 2, Palette.Ink);
                _p.Hoop(18, 117, 9, 2, Palette.Ink);
                _p.Oval(9, 104, 12, 4.5f, hair);
            }
            Mouth(8, 98, mood, fright);
        }
        public void Grandma(float t, float mood, bool young) {
            Color hair = young ? Palette.Hex(0xC9583F) : Palette.Hex(0xDAD5E6);
            _p.Circle(-8, 152, 17, hair);
            _art.Body(t, Palette.Hex(0x8C5FC4), Palette.Hex(0x5E3F8C), 0f, 0f);
            _p.Triangle(-36, 16, 36, 16, 0, 90, Palette.Hex(0x8C5FC4), 7);
            _p.Arc(0, 116, 0.3f, MathF.PI + 0.3f, 25, 9, hair);
            if (_p.IsFlat) return;
            for (int i = -2; i <= 2; i++) _p.Circle(i * 7, 84 - MathF.Abs(i), 4, Palette.Cream);
            if (!young) {
                _p.Hoop(-1, 117, 9, 2, Palette.Red);
                _p.Hoop(18, 117, 9, 2, Palette.Red);
            }
            Mouth(8, 105, mood, 0f);
        }
        private void Mouth(float x, float y, float mood, float fright) {
            if (_p.IsFlat || fright > 0.5f) return;
            if (mood < -0.5f) _p.Arc(x, y - 8, 0.4f, MathF.PI - 0.4f, 7, 2.4f, Palette.Ink);
            else if (mood > 0.5f) _p.Oval(x, y - 1, 8, 6, Palette.Hex(0x7A2B3A));
        }
        private void PartyHat(float x, float y, Color c) {
            _p.Triangle(x - 15, y, x + 15, y, x + 2, y + 38, c, 3);
            _p.Circle(x + 2, y + 40, 6, Palette.Cream);
            if (_p.IsFlat) return;
            _p.Circle(x - 4, y + 6, 3.4f, Palette.Cream);
            _p.Circle(x + 5, y + 14, 3.4f, Palette.Cream);
        }
        /// <summary>For when it went too far back.</summary>
        public void Baby(float t, Color suit, Color hair) {
            float kick = MathF.Sin(t * 5f) * 5f;
            for (int i = -1; i <= 1; i += 2) {
                _p.Line(i * 14, 14, i * 32, 9 + i * kick, 9, Palette.Skin);
                _p.Line(i * 18, 42, i * 38, 46 - i * kick, 7, Palette.Skin);
            }
            _p.Oval(0, 32, 26, 28, suit);
            _p.Oval(0, 14, 28, 15, Color.White);
            _p.Circle(0, 78, 32, Palette.Skin);
            _p.Arc(0, 104, -0.5f, MathF.PI, 7, 3.5f, hair);
            if (_p.IsFlat) return;
            _p.Eye(-8, 82, 5);
            _p.Eye(15, 82, 5);
            _p.Circle(4, 66, 11, Palette.Hex(0x5AB8C4));
            _p.Hoop(4, 62, 7, 2.5f, Palette.Cream);
        }

        public void Cake(float t, float lit) {
            _p.Box(0, 4, 168, 9, Palette.Hex(0xDAD5E6), 4);
            _p.Box(0, 32, 136, 48, Palette.Hex(0xB5654A), 9);
            _p.Box(0, 72, 98, 38, Palette.Hex(0xB5654A), 8);
            _p.Box(0, 53, 138, 17, Color.White, 8);
            _p.Box(0, 89, 100, 16, Color.White, 8);
            for (int i = -2; i <= 2; i++) _p.Circle(i * 27, 45, 9, Color.White);
            for (int i = -1; i <= 1; i++) _p.Circle(i * 30, 81, 8, Color.White);
            for (int i = -1; i <= 1; i++) _p.Box(i * 28, 111, 9, 32, i == 0 ? Palette.Hex(0xF27CA8) : Palette.Hex(0x59C2A8), 3);
            if (_p.IsFlat) return;
            for (int i = -2; i <= 2; i++) _p.Circle(i * 26 + 4, 24, 5, i % 2 == 0 ? Palette.Red : Palette.LavaHot);
            if (lit < 0.05f) return;
            for (int i = -1; i <= 1; i++) _p.Oval(i * 28, 137 + MathF.Sin(t * 9f + i) * 1.5f, 6 * lit, 11 * lit, Palette.Hex(0xFF9F2E));
            for (int i = -1; i <= 1; i++) _p.Oval(i * 28, 134, 3 * lit, 6 * lit, Palette.Hex(0xFFF1B8));
        }
        public void Foam(float size, int puffs) {
            for (int i = 0; i < puffs; i++) {
                float a = i * 2.4f, d = 14f * MathF.Sqrt(i);
                _p.Circle(MathF.Cos(a) * d * 1.9f * size, MathF.Sin(a) * d * 0.8f * size + 20 * size, (23 - i % 3 * 4) * size, i % 3 == 1 ? Palette.Hex(0xD9E8F5) : Color.White);
            }
        }
        public void Extinguisher(bool sprays) {
            _p.Box(0, 36, 38, 72, Palette.Red, 13);
            _p.Box(0, 78, 17, 16, Palette.Ink, 3);
            _p.Line(-2, 86, 17, 92, 4, Palette.Ink);
            _p.Line(-6, 80, -34, 74, 4, Palette.Ink);
            _p.Triangle(-32, 74, -56, 94, -58, 62, Palette.Ink, 3);
            if (_p.IsFlat) return;
            _p.Box(0, 38, 38, 20, Palette.Cream);
            if (sprays) _p.Circle(-62, 78, 8, Color.White);
        }

        public void Vase() {
            Color blue = Palette.Hex(0x3592BE);
            for (int i = -1; i <= 1; i++) {
                _p.Line(i * 5, 92, i * 24, 134 + (i == 0 ? 16 : 0), 3.5f, Palette.Leaf);
                float y = 140 + (i == 0 ? 16 : 0);
                for (int k = 0; k < 5; k++) _p.Circle(i * 24 + MathF.Cos(k * 1.257f) * 9, y + MathF.Sin(k * 1.257f) * 9, 7, i == 0 ? Palette.Hex(0xF27CA8) : Palette.LavaHot);
                _p.Circle(i * 24, y, 5.5f, Palette.Cream);
            }
            _p.Oval(0, 38, 34, 38, blue);
            _p.Box(0, 80, 30, 26, blue, 4);
            _p.Box(0, 94, 46, 10, blue, 4);
            if (_p.IsFlat) return;
            _p.Box(0, 40, 66, 9, Palette.Cream);
            _p.Oval(-16, 52, 6, 10, Palette.Hex(0x8FD0EA), 0.3f);
        }
        public void Shards() {
            Color blue = Palette.Hex(0x3592BE), light = Palette.Hex(0x59B2D9);
            _p.Triangle(-62, 2, -18, 2, -48, 34, blue, 3);
            _p.Triangle(-20, 2, 22, 4, 6, 40, light, 3);
            _p.Triangle(26, 2, 66, 2, 54, 30, blue, 3);
            _p.Line(-34, 10, 18, 22, 3.5f, Palette.Leaf);
            _p.Circle(26, 26, 10, Palette.Hex(0xF27CA8));
            _p.Circle(-52, 12, 9, Palette.LavaHot);
        }
        public void Puddle(float size) {
            _p.Oval(0, 0, 190 * size, 24 * size, Palette.Hex(0x3592BE));
            _p.Oval(-34 * size, 5 * size, 96 * size, 9 * size, Palette.Hex(0x6FC3F0));
        }

        /// <summary>The string leaves from the origin.</summary>
        public void Balloon() {
            _p.Oval(0, 74, 58, 68, Palette.Red);
            _p.Triangle(-11, -2, 11, -2, 0, 14, Palette.Red, 2);
            if (_p.IsFlat) return;
            _p.Oval(-22, 98, 11, 19, Palette.Hex(0xFF8F7D), 0.5f);
        }
        public void Scrap() {
            _p.Triangle(-46, 4, -8, 8, -34, 36, Palette.Red, 4);
            _p.Triangle(-6, 6, 30, 4, 8, 30, Palette.Hex(0xC4302E), 4);
            _p.Triangle(28, 4, 52, 10, 44, 34, Palette.Red, 4);
        }

        /// <summary>It stands on a spring that comes out of the origin.</summary>
        public void Clown(float t, float height, float lean) {
            Color steel = Palette.Hex(0x9AA6BF);
            for (int i = 0; i < 7; i++) {
                float a = i / 7f, b = (i + 1) / 7f;
                _p.Line((i % 2 == 0 ? -17 : 17) + lean * a * a, height * a, (i % 2 == 0 ? 17 : -17) + lean * b * b, height * b, 5, steel);
            }
            Frame f = _p.F;
            _p.F = f.Move(lean, height, lean * 0.004f);
            _p.Triangle(-46, -4, 46, -4, 0, 36, Palette.LavaHot, 8);
            _p.Line(38, 10, 76, 46, 7, Palette.Hex(0x59C2A8));
            _p.Line(76, 46, 98, 66, 4, Palette.Hex(0xDAD5E6));
            _p.Line(-38, 10, -66, 34, 7, Palette.Hex(0x59C2A8));
            _p.Circle(-66, 36, 11, Color.White);
            _p.Circle(76, 46, 11, Color.White);
            for (int i = -1; i <= 1; i += 2) _p.Circle(i * 38, 72, 19, Palette.Hex(0xE8853C));
            _p.Circle(0, 62, 37, Color.White);
            _p.Triangle(-20, 92, 20, 92, 4, 136, Palette.Hex(0x8C5FC4), 5);
            _p.Circle(4, 138, 9, Palette.LavaHot);
            if (!_p.IsFlat) {
                _p.Oval(-12, 72, 7, 10, Palette.Hex(0x59B2D9));
                _p.Oval(16, 72, 7, 10, Palette.Hex(0x59B2D9));
                _p.Eye(-12, 72, 5);
                _p.Eye(16, 72, 5);
                _p.Arc(2, 56, MathF.PI * 1.1f, MathF.PI * 1.9f, 19, 5, Palette.Red);
                _p.Circle(2, 60, 9, Palette.Red);
            }
            _p.F = f;
        }
        public void BoxBack() => _p.Box(0, 64, 132, 124, Palette.Hex(0x1F6E68), 6);
        public void BoxFront() {
            _p.Box(0, 52, 144, 104, Palette.Hex(0x2F9A8C), 8);
            if (_p.IsFlat) return;
            _p.Box(0, 52, 26, 104, Palette.LavaHot);
            for (int i = 0; i < 4; i++) _p.Circle(-56 + i * 37 + (i > 1 ? 1 : 0), 30 + i % 2 * 42, 7, Palette.Hex(0x59C2A8));
        }
        public void Lid() {
            _p.Box(0, 12, 164, 28, Palette.Hex(0x2F9A8C), 7);
            for (int i = -1; i <= 1; i += 2) _p.Oval(i * 24, 38, 24, 14, Palette.LavaHot, i * 0.4f);
            _p.Circle(0, 34, 10, Palette.Hex(0xE59E1F));
            if (_p.IsFlat) return;
            _p.Box(0, 12, 26, 28, Palette.LavaHot);
        }
        public void Stool() {
            for (int i = -1; i <= 1; i += 2) _p.Line(i * 30, 160, i * 50, 2, 6, Palette.Hex(0x6E3A2E));
            _p.Line(-40, 70, 40, 70, 4, Palette.Hex(0x6E3A2E));
            _p.Box(0, 160, 116, 26, Palette.Hex(0x8C3F6E), 12);
            _p.Box(0, 167, 104, 14, Palette.Hex(0xC9517F), 7);
        }
        public void CatUp(float t) => _house.CatSitting(t, 0f);
        public void CatLoaf(float t) => _house.CatLoaf(t, 0f);
        public void Bow(float x, float y) {
            for (int i = -1; i <= 1; i += 2) _p.Triangle(x, y, x + i * 24, y + 13, x + i * 24, y - 13, Palette.Red, 4);
            _p.Circle(x, y, 7, Palette.Hex(0xC4302E));
        }

        public void Clock(float turn) {
            _p.Circle(0, 0, 66, Palette.Hex(0x8A4B38));
            _p.Circle(0, 0, 54, Palette.Cream);
            if (_p.IsFlat) return;
            for (int i = 0; i < 12; i++) _p.Circle(MathF.Cos(i * MathF.PI / 6f) * 44, MathF.Sin(i * MathF.PI / 6f) * 44, i % 3 == 0 ? 4.5f : 2.5f, Palette.Stone);
            float a = MathF.PI / 2f - turn;
            _p.Line(0, 0, MathF.Cos(a) * 34, MathF.Sin(a) * 34, 4, Palette.Ink);
            _p.Line(0, 0, MathF.Cos(a / 12f + 1f) * 22, MathF.Sin(a / 12f + 1f) * 22, 5, Palette.Ink);
            _p.Circle(0, 0, 6, Palette.Red);
        }
        public void Window() {
            _p.Box(0, 0, 218, 268, Palette.Cream, 8);
            _p.Box(0, 0, 186, 236, Palette.Hex(0x8FD6F0), 2);
            if (_p.IsFlat) return;
            _p.Oval(-34, 42, 36, 15, Color.White);
            _p.Oval(-14, 54, 26, 17, Color.White);
            _p.Box(0, -94, 186, 48, Palette.Hex(0x6CC24A));
            _p.Circle(52, -70, 34, Palette.Hex(0x4FA36A));
            Sill();
        }
        public void Sill() {
            _p.Box(0, -126, 218, 18, Palette.Cream, 4);
            _p.Box(0, -136, 244, 20, Palette.Hex(0xE6D5B8), 5);
        }
        public void Arrows(Color c) {
            for (int i = 0; i < 2; i++) _p.Triangle(-4 + i * 40, 24, -4 + i * 40, -24, -38 + i * 40, 0, c, 4);
        }
        /// <summary>Two of them in there, fighting.</summary>
        public void Brawl(float t) {
            for (int i = 0; i < 9; i++) {
                float a = i * 0.7f + MathF.Sin(t * 6f + i) * 0.2f;
                _p.Circle(MathF.Cos(a) * 74, MathF.Sin(a) * 52, 42 + MathF.Sin(t * 11f + i * 2f) * 6, i % 2 == 0 ? Palette.Hex(0xE6D5B8) : Palette.Cream);
            }
            _p.Circle(0, 0, 62, Palette.Cream);
            if (_p.IsFlat) return;
            for (int i = 0; i < 3; i++) {
                float a = t * 5f + i * 2.1f;
                Frame f = _p.F;
                _p.F = f.Move(MathF.Cos(a) * 78, MathF.Sin(a) * 56, -a);
                if (i == 0) {
                    _p.Circle(0, 0, 22, Palette.Red);
                    _p.Circle(-9, 15, 10, Palette.Red);
                } else if (i == 1) {
                    _p.Circle(0, 0, 17, Palette.Hex(0xF6A04D));
                    for (int k = -1; k <= 1; k++) _p.Circle(14, k * 10, 6, Palette.Cream);
                } else {
                    _p.Sb.FillStar(_p.F.Origin, 5, 26f * f.Scale, 12f * f.Scale, Palette.LavaHot, 3f);
                }
                _p.F = f;
            }
        }

        public void Icon(Undo move) {
            Frame f = _p.F;
            switch (move) {
                case Undo.Foam:
                    _p.F = f.Move(12, -36, 0, 0.82f);
                    Extinguisher(true);
                    break;
                case Undo.Dad:
                    _p.F = f.Move(-8, -92, 0, 0.92f);
                    Dad(0f, 0f, 0f);
                    break;
                case Undo.Cake:
                    _p.F = f.Move(0, 38, MathF.PI, 0.52f);
                    Cake(0f, 1f);
                    break;
                case Undo.Vase:
                    _p.F = f.Move(0, -34, 0, 0.46f);
                    Vase();
                    break;
                case Undo.Balloon:
                    _p.F = f.Move(0, -36, 0, 0.52f);
                    Balloon();
                    break;
                case Undo.Toss:
                    _p.F = f.Move(0, -36, 0.3f, 0.6f);
                    Clown(0f, 1f, 0f);
                    break;
                case Undo.Pack:
                    _p.F = f.Move(-8, -38, 0, 0.9f);
                    CatUp(0.5f);
                    break;
                case Undo.Lid:
                    _p.F = f.Move(0, -34, 0, 0.5f);
                    BoxFront();
                    _p.F = f.Move(0, 16, 0, 0.5f);
                    Lid();
                    break;
                default:
                    _p.F = f.Move(0, 0, 0, 0.62f);
                    Clock(1.2f);
                    break;
            }
            _p.F = f;
        }
        public void Icon(PartyEnding ending) {
            Frame f = _p.F;
            switch (ending) {
                case PartyEnding.Surprise:
                    _p.F = f.Move(-4, -26, 0, 0.72f);
                    CatUp(0.5f);
                    _p.F = f.Move(0, -42, 0, 0.5f);
                    BoxFront();
                    _p.F = f.Move(2, 12, 0, 0.7f);
                    Bow(0, 0);
                    break;
                case PartyEnding.DejaVu:
                    _p.F = f.Move(0, -48, 0, 0.56f);
                    Clown(0f, 50f, 0f);
                    _p.F = f.Move(0, -54, 0, 0.5f);
                    BoxFront();
                    break;
                case PartyEnding.EmptyBox:
                    _p.F = f.Move(0, -38, 0, 0.56f);
                    BoxBack();
                    BoxFront();
                    _p.F = f.Move(6, 34, 0, 1f);
                    _p.Triangle(0, 0, -16, 12, -14, -6, Palette.Stone, 2);
                    _p.Triangle(0, 0, 16, 12, 14, -6, Palette.Stone, 2);
                    break;
                case PartyEnding.WrapParty:
                    _p.F = f.Move(0, -34, 0, 0.56f);
                    BoxFront();
                    _p.F = f.Move(0, 20, 0, 0.56f);
                    Lid();
                    break;
                case PartyEnding.BoxingMatch:
                    _p.F = f.Move(0, 0, 0, 0.42f);
                    Brawl(0.4f);
                    break;
                case PartyEnding.NobodyDidIt:
                    _p.F = f.Move(-16, -34, -0.5f, 0.44f);
                    Vase();
                    _p.F = f.Move(24, 4);
                    _p.Arc(0, 10, -0.9f, MathF.PI, 11, 4, Palette.Ink);
                    _p.Line(6, 2, 0, -8, 4, Palette.Ink);
                    _p.Circle(0, -22, 5, Palette.Ink);
                    break;
                case PartyEnding.FlewOff:
                    _p.F = f.Move(0, 0, 0, 0.34f);
                    Window();
                    _p.F = f.Move(8, -20, 0.2f, 0.42f);
                    Balloon();
                    break;
                case PartyEnding.DadJar:
                    _p.F = f.Move(-2, -62, 0, 0.66f);
                    Dad(0f, 0f, -1f);
                    _p.F = f.Move(0, -52, 0, 0.78f);
                    _p.Oval(0, 38, 34, 38, Palette.Hex(0x3592BE));
                    _p.Box(0, 74, 52, 10, Palette.Hex(0x3592BE), 4);
                    break;
                case PartyEnding.InYourFace:
                    _p.F = f.Move(-6, -96, 0, 0.9f);
                    Dad(0f, 1f, 0f);
                    _p.F = f.Move(2, 36, MathF.PI, 0.38f);
                    Cake(0f, 0f);
                    break;
                case PartyEnding.SlipperySlope:
                    _p.F = f.Move(38, -18, -1.3f, 0.5f);
                    Dad(0f, 1f, 0f);
                    _p.F = f.Move(0, -46, 0, 0.7f);
                    Foam(1f, 7);
                    break;
                case PartyEnding.WhippedCream:
                    _p.F = f.Move(0, -38, 0, 0.5f);
                    Cake(0f, 0f);
                    _p.F = f.Move(0, 6, 0, 0.62f);
                    Foam(1f, 8);
                    break;
                case PartyEnding.UpsideDownCake:
                    _p.Box(0, 42, 110, 20, Palette.Hex(0x3A5A78));
                    _p.F = f.Move(0, 33, MathF.PI, 0.52f);
                    Cake(0f, 1f);
                    break;
                default:
                    _p.F = f.Move(-3, -44, 0, 0.86f);
                    Baby(0f, Palette.Hex(0xF27CA8), Palette.Hex(0xE8853C));
                    break;
            }
            _p.F = f;
        }

        /// <summary>For the map: a small planet with a party on it.</summary>
        public void Planet(float t, float radius) {
            Frame f = _p.F;
            _p.Circle(0, 0, radius, Palette.Hex(0xC9517F));
            if (!_p.IsFlat) {
                _p.Circle(0, 0, radius - 24, Palette.Hex(0x9E3F70));
                _p.Circle(0, 0, 90, Palette.Hex(0x6E2F5A));
            }
            _p.F = f.Move(-34, radius - 10, -0.12f, 0.62f);
            Clown(t, 60f + MathF.Sin(t * 3f) * 12f, MathF.Sin(t * 2f) * 14f);
            _p.F = f.Move(-34, radius - 14, -0.12f, 0.62f);
            BoxFront();
            _p.F = f.Move(52, radius - 10, 0.2f, 0.6f);
            Cake(t, 1f);
            _p.F = f;
        }

        private readonly Pen _p;
        private readonly Sprites _art;
        private readonly HouseSprites _house;
    }
}
