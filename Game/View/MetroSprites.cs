using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>The metro and everyone on it.</summary>
    public partial class MetroSprites {
        public MetroSprites(Pen pen, Sprites art) {
            _p = pen;
            _art = art;
        }

        public enum Mood { Fine, Shocked, Happy }

        public record struct CowLook {
            public Mood Mood;
            /// <summary>How full the udder is, from 0 to 3.</summary>
            public float Milk;
            public float Chew, Walk;
            public bool Hat, Ticket, Flowers, Broom, Paper, Tie, Glasses;
        }

        /// <summary>Faces right, with the feet at the origin.</summary>
        public void Cow(float t, CowLook look) {
            Color white = Palette.Hex(0xFFF8EC), far = Palette.Hex(0xD9CBC2), spot = Palette.Hex(0x3A2A3F), pink = Palette.Hex(0xF59AA8);
            float step = MathF.Sin(look.Walk) * 22f;
            for (int i = -1; i <= 1; i += 2) {
                _p.Line(i * 92 + 24, 140, i * 92 + 24 - step * i, 26, 19, far);
                _p.Box(i * 92 + 24 - step * i, 12, 42, 24, spot, 7);
            }
            // The tail.
            float swish = MathF.Sin(t * 1.7f) * 16f;
            _p.Line(-152, 268, -186, 190, 6, white);
            _p.Line(-186, 190, -192 + swish, 120, 6, white);
            _p.Oval(-192 + swish, 106, 13, 22, spot);

            float full = MathF.Max(0f, look.Milk), wobble = full > 1.5f ? MathF.Sin(t * 14f) * 3f : 0f;
            _p.Oval(-44 + wobble, 142 - full * 7, 42 + full * 15, 30 + full * 15, pink);
            for (int i = -1; i <= 1; i += 2) _p.Line(-44 + wobble + i * (16 + full * 6), 122 - full * 20, -44 + wobble + i * (18 + full * 7), 104 - full * 23, 8, Palette.Hex(0xE8778C));

            _p.Box(0, 218, 320, 178, white, 82);
            for (int i = -1; i <= 1; i += 2) {
                _p.Line(i * 104 - 8, 150, i * 104 - 8 + step * i, 26, 20, white);
                _p.Box(i * 104 - 8 + step * i, 12, 44, 24, spot, 7);
            }
            _p.Line(118, 250, 186, 330, 44, white);
            if (!_p.IsFlat) {
                _p.Oval(-82, 252, 52, 38, spot, 0.3f);
                _p.Oval(24, 198, 42, 30, spot, -0.4f);
                _p.Oval(-20, 284, 24, 14, spot);
                _p.Circle(122, 176, 20, spot);
                _p.Line(112, 306, 184, 262, 9, Palette.Red);
                if (!look.Tie) {
                    _p.Box(160, 246, 34, 38, Palette.LavaHot, 12);
                    _p.Circle(160, 230, 7, Palette.Ink);
                }
            }
            if (look.Tie) {
                _p.Triangle(150, 288, 186, 276, 176, 190, Palette.Hex(0x3F6FD0), 5);
                _p.Triangle(150, 288, 176, 190, 150, 206, Palette.Hex(0x3F6FD0), 5);
            }
            Frame f = _p.F;
            if (look.Broom) { _p.F = f.Move(-20, 318, 1.52f, 0.95f); Broom(); }
            if (look.Paper) { _p.F = f.Move(-92, 334, 0.12f, 0.72f); Paper(); }
            if (look.Flowers) { _p.F = f.Move(14, 352, -0.25f, 0.85f); Flowers(); }
            if (look.Ticket) { _p.F = f.Move(104, 264, 0.35f, 0.72f); Ticket(); }

            _p.F = f.Move(196, 352 + (look.Mood == Mood.Happy ? MathF.Sin(t * 3f) * 4f : 0f), MathF.Sin(t * 1.3f) * 0.025f);
            CowHead(t, look);
            _p.F = f;
        }
        public void CowHead(float t, CowLook look) {
            Color white = Palette.Hex(0xFFF8EC), spot = Palette.Hex(0x3A2A3F), pink = Palette.Hex(0xF59AA8), horn = Palette.Hex(0xE9C98F);
            float chew = look.Chew > 0f ? MathF.Sin(t * 15f) * 7f * look.Chew : 0f;
            // Ears and horns.
            for (int i = -1; i <= 1; i += 2) {
                _p.Line(i * 40, 52, i * 58, 92, 9, horn);
                _p.Oval(i * 82, 34, 36, 19, i < 0 ? spot : white, i * 0.25f);
                _p.Oval(i * 82, 32, 22, 10, pink, i * 0.25f);
            }
            _p.Oval(0, 8, 62, 74, white);
            if (!_p.IsFlat) {
                _p.Oval(-31, 28, 28, 34, spot, 0.2f);
                for (int i = -1; i <= 1; i += 2) {
                    float x = i * 27;
                    if (look.Mood == Mood.Happy) {
                        if (i < 0) _p.Circle(x, 18, 17, white);
                        _p.Arc(x, 14, 0.2f, MathF.PI - 0.2f, 11, 3.5f, Palette.Ink);
                    } else {
                        _p.Circle(x, 18, look.Mood == Mood.Shocked ? 20 : 17, Color.White);
                        _p.Circle(x + 4, 16, look.Mood == Mood.Shocked ? 6 : 9, Palette.Ink);
                        if (look.Mood == Mood.Fine) _p.Circle(x + 7, 20, 3, Color.White);
                    }
                    if (look.Glasses) _p.Arc(x, 17, 0f, MathF.Tau, 23, 4, Palette.Red);
                }
                if (look.Glasses) _p.Line(-5, 20, 5, 20, 3, Palette.Red);
            }
            _p.Oval(chew * 0.5f, -50, 56, 36, pink);
            if (!_p.IsFlat) {
                _p.Oval(-20, -40, 7, 10, Palette.Hex(0xB85068));
                _p.Oval(20, -40, 7, 10, Palette.Hex(0xB85068));
                if (look.Mood == Mood.Shocked) _p.Oval(0, -66, 13, 9, Palette.Hex(0x7A2B3A));
                else _p.Arc(chew, -58, MathF.PI * 1.15f, MathF.PI * 1.85f, 16, 3.5f, Palette.Hex(0xB85068));
            }
            if (!look.Hat) return;
            Frame f = _p.F;
            _p.F = f.Move(0, 94, -0.06f, 1.05f);
            Hat();
            _p.F = f;
        }

        public void Hat() {
            Color felt = Palette.Hex(0x6B4A8A);
            _p.Box(0, 20, 96, 74, felt, 30);
            _p.Box(0, 0, 96, 34, felt, 4);
            _p.Box(0, 2, 98, 16, Palette.LavaHot);
            _p.Box(0, -14, 152, 18, felt, 9);
        }
        public void Ticket() {
            _p.Box(0, 0, 94, 54, Palette.Hex(0xFFD23F), 8);
            if (_p.IsFlat) return;
            _p.Box(0, 0, 78, 38, Palette.Hex(0xFFE88A), 4);
            _p.Box(-14, 8, 38, 7, Palette.Ink, 2);
            _p.Box(-18, -7, 30, 6, Palette.Ink, 2);
            _p.Box(26, 0, 8, 30, Palette.Red, 2);
        }
        public void Paper() {
            _p.Box(0, 0, 150, 104, Palette.Hex(0xF1EBDD), 5);
            if (_p.IsFlat) return;
            _p.Box(0, 34, 126, 16, Palette.Ink, 3);
            _p.Box(-34, -10, 56, 50, Palette.Hex(0xA9B4C6), 4);
            for (int i = 0; i < 4; i++) _p.Box(36, 10 - i * 14, 52, 6, Palette.Hex(0x9A8FA8), 2);
        }
        public void Flowers() {
            for (int i = -1; i <= 1; i++) _p.Line(0, -52, i * 32, 18, 5, Palette.Hex(0x3F9B57));
            _p.Triangle(-30, -6, 30, -6, 0, -62, Palette.Hex(0xBFE6F5), 6);
            Blossom(-34, 18, Palette.Hex(0xE8507E));
            Blossom(34, 18, Palette.Hex(0x8E6FD0));
            Blossom(0, 36, Palette.Hex(0xFF8A3D));
        }
        public void Blossom(float x, float y, Color c, float size = 1f) {
            for (int i = 0; i < 5; i++) _p.Circle(x + MathF.Cos(i * MathF.Tau / 5f) * 14 * size, y + MathF.Sin(i * MathF.Tau / 5f) * 14 * size, 12 * size, c);
            _p.Circle(x, y, 9 * size, Palette.Hex(0xFFE08A));
        }
        /// <summary>Upside down, the way it's leaning on a wall.</summary>
        public void Broom() {
            _p.Line(0, -130, 0, 90, 7, Palette.Hex(0xA8633F));
            _p.Triangle(-20, 84, 20, 84, 44, 160, _straw, 6);
            _p.Triangle(-20, 84, 44, 160, -44, 160, _straw, 6);
            if (_p.IsFlat) return;
            for (int i = -1; i <= 1; i++) _p.Line(i * 10, 100, i * 24, 154, 2.5f, Palette.Hex(0xC98B2E));
            _p.Box(0, 90, 44, 12, Palette.Red, 4);
        }
        public void Trousers() {
            Color c = Palette.Hex(0x8A5636);
            _p.Box(-24, -12, 42, 110, c, 6, -0.08f);
            _p.Box(24, -12, 42, 110, c, 6, 0.08f);
            _p.Box(0, 36, 92, 34, c, 6);
            if (!_p.IsFlat) _p.Box(0, 48, 92, 10, Palette.Ink, 3);
        }
        public void Heart(float x, float y, float size, Color c) {
            _p.Circle(x - size * 0.45f, y + size * 0.3f, size * 0.55f, c);
            _p.Circle(x + size * 0.45f, y + size * 0.3f, size * 0.55f, c);
            _p.Triangle(x - size * 0.9f, y + size * 0.1f, x + size * 0.9f, y + size * 0.1f, x, y - size, c, size * 0.1f);
        }

        /// <summary>Sits on the bench. Feet at the origin.</summary>
        public void Gentleman(float t, bool paper, bool trousers, Mood mood) {
            Color suit = Palette.Hex(0x4C5FA8), legs = trousers ? Palette.Hex(0x8A5636) : Palette.Skin;
            for (int i = -1; i <= 1; i += 2) {
                _p.Line(i * 26 - 10, 132, i * 28 + 26, 124, 21, legs);
                _p.Line(i * 28 + 26, 124, i * 28 + 24, 30, 17, legs);
                _p.Box(i * 28 + 34, 11, 54, 24, Palette.Ink, 9);
            }
            if (!trousers) {
                _p.Box(0, 140, 112, 54, Palette.Cream, 14);
                for (int i = -1; i <= 1; i++) Heart(i * 32, 138, 11, Palette.Red);
            }
            _p.Box(0, 218, 120, 156, suit, 34);
            _p.Triangle(-22, 290, 22, 290, 0, 226, Palette.Cream, 4);
            _p.Line(0, 276, 0, 236, 6, Palette.Red);
            _p.Circle(0, 340, 52, Palette.Skin);
            _p.Circle(-52, 338, 13, Palette.Skin);
            _p.Circle(52, 338, 13, Palette.Skin);
            for (int i = -1; i <= 1; i += 2) {
                _p.Circle(i * 44, 362, 15, Palette.Stone);
                _p.Circle(i * 18 + 3, 348, mood == Mood.Shocked ? 14 : 11, Color.White);
                _p.Circle(i * 18 + 6, 348, mood == Mood.Shocked ? 4.5f : 5.5f, Palette.Ink);
                _p.Oval(i * 17, 318, 22, 9, Palette.Stone, i * -0.25f);
                _p.Line(i * 30, mood == Mood.Shocked ? 374 : 366, i * 10, mood == Mood.Shocked ? 376 : 367, 4, Palette.Stone);
            }
            _p.Circle(3, 332, 10, Palette.Hex(0xE98E74));
            if (mood == Mood.Shocked) _p.Oval(2, 302, 9, 9, Palette.Hex(0x7A2B3A));
            if (paper) {
                Frame f = _p.F;
                _p.F = f.Move(14, 232, MathF.Sin(t * 0.9f) * 0.02f);
                Paper();
                _p.F = f;
                _p.Circle(-60, 224, 15, Palette.Skin);
                _p.Circle(88, 224, 15, Palette.Skin);
            } else if (!trousers) {
                _p.Line(-56, 262, -40, 168, 15, suit);
                _p.Line(56, 262, 40, 168, 15, suit);
                _p.Circle(-26, 152, 16, Palette.Skin);
                _p.Circle(26, 152, 16, Palette.Skin);
            } else {
                _p.Line(-56, 262, -62, 180, 15, suit);
                _p.Line(56, 262, 62, 180, 15, suit);
                _p.Circle(-56, 160, 15, Palette.Skin);
                _p.Circle(58, 160, 15, Palette.Skin);
            }
        }

        /// <param name="arm">How high the hand is, from 0 to 1.</param>
        public void Inspector(float t, float arm, Mood mood) {
            Color coat = Palette.Hex(0x23406E), skin = Palette.Hex(0xA8674A);
            _p.Line(-24, 110, -24, 24, 20, Palette.Ink);
            _p.Line(24, 110, 24, 24, 20, Palette.Ink);
            _p.Box(-30, 10, 52, 22, Palette.Hex(0x15102A), 8);
            _p.Box(20, 10, 52, 22, Palette.Hex(0x15102A), 8);
            _p.Box(0, 196, 126, 196, coat, 34);
            for (int i = 0; i < 3; i++) _p.Circle(0, 148 + i * 40, 7, Palette.LavaHot);
            _p.Line(52, 264, 74, 176, 17, coat);
            _p.Circle(76, 160, 16, skin);
            float a = MathHelper.Lerp(-1.9f, 2.5f, arm);
            _p.Line(-50, 264, -50 + MathF.Cos(MathF.PI - 0.5f * arm) * 60, 264 + MathF.Sin(a) * 76, 17, coat);
            _p.Circle(-54 + MathF.Cos(MathF.PI - 0.5f * arm) * 64, 264 + MathF.Sin(a) * 96, 17, skin);
            _p.Circle(0, 342, 54, skin);
            for (int i = -1; i <= 1; i += 2) {
                if (mood == Mood.Happy) {
                    _p.Arc(i * 20 - 6, 342, 0.2f, MathF.PI - 0.2f, 9, 3.5f, Palette.Ink);
                } else {
                    _p.Circle(i * 20 - 6, 346, mood == Mood.Shocked ? 15 : 12, Color.White);
                    _p.Circle(i * 20 - 9, 346, mood == Mood.Shocked ? 4.5f : 6, Palette.Ink);
                }
            }
            if (mood == Mood.Shocked) _p.Oval(-4, 312, 9, 11, Palette.Hex(0x5A1E2E));
            else _p.Oval(-6, 322, 26, 8, Palette.Ink);
            _p.Box(0, 396, 112, 44, coat, 16);
            _p.Box(0, 378, 116, 14, Palette.LavaHot, 4);
            _p.Box(-28, 370, 92, 11, Palette.Ink, 5);
            _p.Circle(0, 400, 9, Palette.LavaHot);
        }

        public void Bucket(float full) {
            _p.Arc(0, 56, 0f, MathF.PI, 42, 4, Palette.Ink);
            _p.Triangle(-46, 58, 46, 58, 34, 2, Palette.Hex(0xA9B4C6), 5);
            _p.Triangle(-46, 58, 34, 2, -34, 2, Palette.Hex(0xA9B4C6), 5);
            _p.Oval(0, 58, 46, 11, Palette.Hex(0x7E8AA3));
            if (full > 0.01f) _p.Oval(0, 58, 42, 9, Color.White);
        }

        /// <summary>A small picture of every stop, for the map of the line.</summary>
        public void StopIcon(int stop) {
            switch (stop) {
                case 0:
                    _p.Box(-14, 4, 18, 42, Palette.Hex(0x3F6FD0), 2);
                    _p.Box(8, -3, 18, 28, Palette.Hex(0x23406E), 2);
                    for (int i = 0; i < 3; i++) _p.Box(-14, 16 - i * 11, 8, 5, Palette.LavaHot);
                    break;
                case 1:
                    Blossom(0, 2, Palette.Hex(0xE8507E), 0.9f);
                    break;
                case 2:
                    _p.Triangle(-26, 10, 26, 10, 0, 26, Palette.Hex(0xC98B2E), 2);
                    for (int i = -1; i <= 1; i++) _p.Box(i * 15, -4, 7, 22, Palette.Hex(0xC98B2E));
                    _p.Box(0, -18, 50, 7, Palette.Hex(0xC98B2E));
                    break;
                case 3:
                    _p.Oval(0, -6, 17, 12, Palette.Ink);
                    _p.Triangle(-28, 8, 28, 8, 0, 22, Palette.Ink, 2);
                    _p.Triangle(-28, 8, 28, 8, 0, -5, Palette.Ink, 2);
                    _p.Line(22, 8, 22, -14, 2.5f, Palette.LavaHot);
                    break;
                default:
                    _p.Box(0, -14, 8, 20, Palette.Hex(0x8A5636));
                    _p.Circle(0, 7, 19, Palette.Hex(0x3F9B57));
                    break;
            }
        }

        public void Icon(Commute move) {
            Frame f = _p.F;
            switch (move) {
                case Commute.Go:
                    _p.Box(-18, 0, 28, 60, Palette.Hex(0xE6EEF2), 4);
                    _p.Box(18, 0, 28, 60, Palette.Hex(0xE6EEF2), 4);
                    _p.Box(-18, 8, 16, 26, Palette.Hex(0x3E8FC4), 3);
                    _p.Box(18, 8, 16, 26, Palette.Hex(0x3E8FC4), 3);
                    break;
                case Commute.GetOff:
                    for (int i = -1; i <= 1; i += 2) {
                        _p.Oval(i * 9, 3, 13, 24, Palette.Ink, i * 0.12f);
                        _p.Triangle(i * 9 - 4, -24, i * 9 + 4, -24, i * 9, 8, Palette.Hex(0xBFE3E0), 1);
                    }
                    break;
                case Commute.Paper: _p.F = f.Move(0, 0, 0.1f, 0.46f); Paper(); break;
                case Commute.Hat: _p.F = f.Move(0, -6, 0, 0.5f); Hat(); break;
                case Commute.Ticket: _p.F = f.Move(0, 0, 0.3f, 0.68f); Ticket(); break;
                case Commute.Flowers: _p.F = f.Move(0, 4, 0, 0.66f); Flowers(); break;
                case Commute.Broom: _p.F = f.Move(8, -8, 0.5f, 0.36f); Broom(); break;
                case Commute.Milk: _p.F = f.Move(0, -28, 0, 0.72f); Bucket(1f); break;
                default: _p.F = f.Move(0, 22, 0, 0.5f); Brake(0f); break;
            }
            _p.F = f;
        }
        /// <summary>Hangs from the origin.</summary>
        public void Brake(float pull) {
            _p.Line(0, 20, 0, -40 - pull, 5, Palette.Ink);
            _p.Triangle(-38, -84 - pull, 38, -84 - pull, 0, -36 - pull, Palette.Red, 8);
            if (!_p.IsFlat) _p.Triangle(-16, -74 - pull, 16, -74 - pull, 0, -56 - pull, Palette.Cream, 3);
        }

        public void Icon(MetroEnding ending) {
            Frame f = _p.F;
            CowLook look = new();
            switch (ending) {
                case MetroEnding.GreenerPastures:
                    _p.Box(0, -44, 120, 50, Palette.Hex(0x58C46B));
                    Head(look with { Mood = Mood.Happy });
                    Blossom(-30, -30, Palette.Hex(0xE8507E), 0.6f);
                    break;
                case MetroEnding.CitySlicker: Head(look with { Tie = true, Hat = true }, -0.08f); break;
                case MetroEnding.AllYouCanEat:
                    Head(look with { Mood = Mood.Happy });
                    Blossom(-4, -26, Palette.Hex(0xE8507E), 0.8f);
                    Blossom(22, -24, Palette.Hex(0xFF8A3D), 0.7f);
                    break;
                case MetroEnding.Mooseum:
                    _p.Box(0, 0, 84, 84, Palette.Hex(0xC98B2E), 4);
                    _p.Box(0, 0, 66, 66, Palette.Hex(0xFFE3A8), 2);
                    _p.F = f.Move(-4, -30, 0, 0.17f);
                    Cow(0f, look);
                    break;
                case MetroEnding.TeachersPet: Head(look with { Glasses = true, Mood = Mood.Fine }); break;
                case MetroEnding.EndOfTheLine:
                    _p.Circle(0, 0, 50, Palette.Hex(0x2B2540));
                    Head(look with { Mood = Mood.Shocked });
                    break;
                case MetroEnding.DressDown:
                    _p.F = f.Move(0, -124, 0, 0.95f);
                    _p.Box(0, 136, 92, 50, Palette.Cream, 12);
                    _p.Box(-26, 110, 40, 36, Palette.Cream, 8);
                    _p.Box(26, 110, 40, 36, Palette.Cream, 8);
                    for (int i = -1; i <= 1; i++) Heart(i * 27, 134, 10, Palette.Red);
                    break;
                case MetroEnding.FareDodger:
                    _p.F = f.Move(0, 0, 0.2f, 0.8f);
                    Ticket();
                    _p.F = f;
                    _p.Arc(0, 0, 0f, MathF.Tau, 42, 8, Palette.Red);
                    _p.Line(-28, 28, 28, -28, 5, Palette.Red);
                    break;
                case MetroEnding.HolyCow:
                    _p.F = f.Move(6, -172, 0, 0.5f);
                    Inspector(0f, 0f, Mood.Shocked);
                    break;
                case MetroEnding.MilkRun:
                    Head(look);
                    _p.Box(0, -38, 130, 50, Color.White);
                    for (int i = -2; i <= 2; i++) _p.Circle(i * 22, -14, 13, Color.White);
                    break;
                default:
                    _p.F = f.Move(0, 48, 0, 0.72f);
                    Brake(0f);
                    break;
            }
            _p.F = f;

            void Head(CowLook l, float y = 0f) {
                _p.F = f.Move(0, -2 + y * 300, 0, 0.47f);
                CowHead(0f, l);
                _p.F = f;
            }
        }
        /// <summary>For the map: a planet with a line that goes all the way around.</summary>
        public void Planet(float t, float radius) {
            Frame f = _p.F;
            _p.Circle(0, 0, radius, Palette.Hex(0x58C46B));
            if (!_p.IsFlat) {
                _p.Circle(0, 0, radius - 26, Palette.Hex(0x8A5636));
                _p.Arc(0, 0, 0f, MathF.Tau, 112, 42, Palette.Hex(0x3A2A3F));
                _p.Arc(0, 0, 0f, MathF.Tau, 97, 4, Palette.Stone);
                for (int i = 0; i < 4; i++) {
                    _p.F = f.Move(0, 0, t * 0.5f - i * 0.47f).Move(0, 112);
                    _p.Box(0, 0, 50, 27, Palette.LavaHot, 8);
                    _p.Box(-10, 3, 13, 11, Palette.Cream, 3);
                    _p.Box(10, 3, 13, 11, Palette.Cream, 3);
                }
            }
            _p.F = f.Move(-8, radius - 6, 0, 0.36f);
            Cow(t, new CowLook { Hat = true, Mood = Mood.Fine });
            _p.F = f;
        }

        private static readonly Color _straw = Palette.Hex(0xF2C14E);
        private readonly Pen _p;
        private readonly Sprites _art;
    }
}
