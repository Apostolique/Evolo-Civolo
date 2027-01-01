using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>Two dinosaurs, their guest, and what's for dinner.</summary>
    public class SupperSprites {
        public SupperSprites(Pen pen, Sprites art) {
            _p = pen;
            _art = art;
        }

        public enum Mood { Waiting, Happy, Scared, Flat }
        public enum Guest { Falling, Cool, Happy, Hungry, Puzzled }

        /// <summary>The middle of it is at the origin, with a radius of 100.</summary>
        /// <param name="heat">From 0 to 1.</param>
        public void Asteroid(float t, Guest mood, float heat, bool napkin = false) {
            Color rock = Color.Lerp(Palette.Hex(0x8D7FA3), Palette.Hex(0xD9573F), heat), dark = Color.Lerp(Palette.Hex(0x6A5C85), Palette.Hex(0xA8323A), heat), light = Color.Lerp(Palette.Hex(0xB0A3C4), Palette.Hex(0xFF8F4A), heat);
            _p.Circle(0, 0, 96, rock);
            _p.Circle(-62, 46, 34, rock);
            _p.Circle(66, 38, 36, rock);
            _p.Circle(44, -66, 32, rock);
            _p.Circle(-52, -58, 34, rock);
            if (_p.IsFlat) return;
            _p.Oval(-30, 62, 34, 16, light, 0.4f);
            _p.Circle(64, 44, 20, dark);
            _p.Circle(68, 40, 15, rock);
            _p.Circle(-70, -28, 15, dark);
            _p.Circle(-67, -31, 11, rock);
            _p.Circle(38, -74, 13, dark);
            _p.Circle(20, 76, 9, dark);
            for (int i = -1; i <= 1; i += 2) {
                if (mood == Guest.Happy) {
                    _p.Arc(i * 32, 6, 0.2f, MathF.PI - 0.2f, 15, 5, Palette.Ink);
                    continue;
                }
                _p.Circle(i * 32, 12, 20, Color.White);
                _p.Circle(i * 32 + (mood == Guest.Puzzled ? 7 : 0), mood == Guest.Hungry ? 4 : 10, 10, Palette.Ink);
                _p.Circle(i * 32 + 3, 15, 3.5f, Color.White);
            }
            for (int i = -1; i <= 1; i += 2) _p.Circle(i * 58, -14, 11, new Color(Palette.Hex(0xFF9AA8), 0.7f));
            switch (mood) {
                case Guest.Happy:
                    _p.Arc(0, -14, MathF.PI * 1.05f, MathF.PI * 1.95f, 22, 6, Palette.Hex(0x6B2237));
                    break;
                case Guest.Hungry:
                    float open = 20 + MathF.Sin(t * 8f) * 7f;
                    _p.Oval(0, -36, 32, open, Palette.Hex(0x6B2237));
                    _p.Oval(0, -36 - open * 0.4f, 18, open * 0.4f, Palette.Hex(0xE8677A));
                    break;
                case Guest.Puzzled:
                    _p.Line(-14, -32, 14, -26, 4, Palette.Hex(0x6B2237));
                    break;
                default:
                    _p.Arc(0, -18, MathF.PI * 1.15f, MathF.PI * 1.85f, 18, 4.5f, Palette.Hex(0x6B2237));
                    break;
            }
            // It's a special evening.
            if (!napkin) {
                _p.Triangle(0, -84, -36, -66, -36, -104, Palette.Hex(0x35508A), 5);
                _p.Triangle(0, -84, 36, -66, 36, -104, Palette.Hex(0x35508A), 5);
                _p.Circle(0, -84, 11, Palette.Hex(0x5E82C9));
            } else {
                _p.Triangle(-58, -64, 58, -64, 0, -128, Palette.Cream, 8);
                _p.Line(-58, -64, 58, -64, 9, Palette.Red);
            }
        }
        /// <summary>What's behind it on the way down.</summary>
        public void Tail(float t, float heat) {
            for (int i = 0; i < 5; i++) {
                float x = -70 + i * 35, h = (210 + i * 53 % 90) * (1f + 0.1f * MathF.Sin(t * 13f + i * 2f)) * heat;
                _p.Triangle(x - 32, 20, x + 32, 20, x * 1.3f, 50 + h, i % 2 == 0 ? Palette.Lava : Palette.Hex(0xE8413C), 12);
            }
            for (int i = 0; i < 3; i++) _p.Triangle(-60 + i * 45, 20, -10 + i * 45, 20, -35 + i * 42, 40 + 150 * heat * (1f + 0.1f * MathF.Sin(t * 17f + i)), Palette.LavaHot, 10);
        }

        /// <summary>A chequered cloth, as a parachute above the origin.</summary>
        public void Parachute(float t, bool wet) {
            float w = wet ? 62 : 190, top = wet ? 120 : 250, sway = wet ? 0f : MathF.Sin(t * 1.4f) * 6f;
            for (int i = -1; i <= 1; i++) _p.Line(i * 46, 20, i * w * 0.9f, top - 60, 3, Palette.Cream);
            if (wet) {
                _p.Box(0, top - 50, 110, 150, _cloth, 30);
                if (_p.IsFlat) return;
                for (int i = 0; i < 3; i++) _p.Line(-32 + i * 32, top + 10, -36 + i * 34, top - 108, 8, Palette.Cream);
                for (int i = 0; i < 3; i++) _art.Drop(-36 + i * 36, top - 148 - (t * 90 + i * 31) % 50, 8);
                return;
            }
            const int parts = 6;
            for (int i = 0; i < parts; i++) {
                float a = MathF.PI * i / parts, b = MathF.PI * (i + 1) / parts;
                _p.Triangle(MathF.Cos(a) * w, top - 60 + MathF.Sin(a) * 120, MathF.Cos(b) * w, top - 60 + MathF.Sin(b) * 120, sway, top - 62, i % 2 == 0 ? _cloth : Palette.Cream, 7);
            }
        }
        /// <summary>The cloth in a hand.</summary>
        public void Bundle() {
            _p.Triangle(-70, -44, 70, -44, 0, 60, _cloth, 14);
            _p.Box(0, -30, 150, 56, _cloth, 22);
            if (_p.IsFlat) return;
            for (int i = 0; i < 3; i++) _p.Line(-44 + i * 44, -50, -24 + i * 24, 20, 7, Palette.Cream);
        }

        /// <summary>A slab of stone with its top at 150.</summary>
        public void Table(bool cloth, bool wet, float pull) {
            Color stone = Palette.Hex(0xA99BB5), dark = Palette.Hex(0x7C6E8E);
            _p.Box(-104, 62, 54, 128, dark, 12);
            _p.Box(104, 62, 54, 128, dark, 12);
            _p.Box(0, 134, 330, 34, stone, 14);
            _p.Box(0, 122, 310, 10, dark, 4);
            if (!cloth) return;
            Color c = wet ? Palette.Hex(0xA82F45) : _cloth, w = wet ? Palette.Hex(0xC9C2C9) : Palette.Cream;
            _p.Box(0, 148, 344, 18, c, 8);
            for (int i = 0; i < 7; i++) {
                float x = -150 + i * 50;
                _p.Triangle(x - 25, 146, x + 25, 146, x, 92 - pull, i % 2 == 0 ? c : w, 6);
            }
            if (!wet) return;
            for (int i = 0; i < 4; i++) _art.Drop(-130 + i * 88, 66 - i % 2 * 16, 7);
        }

        /// <param name="boil">From 0 to 1, how much it bubbles.</param>
        public void Pot(float t, bool rocks, float boil, bool watery = false) {
            Color iron = Palette.Hex(0x4A4468), light = Palette.Hex(0x6D6690);
            _p.Line(-30, 4, -38, -10, 8, iron);
            _p.Line(30, 4, 38, -10, 8, iron);
            _p.Oval(0, 46, 72, 48, iron);
            _p.Box(0, 74, 140, 22, iron, 10);
            for (int i = -1; i <= 1; i += 2) _p.Hoop(i * 78, 62, 15, 7, iron);
            if (_p.IsFlat) {
                if (rocks) _p.Circle(0, 92, 30, iron);
                return;
            }
            _p.Oval(-34, 44, 11, 22, light, 0.25f);
            _p.Oval(0, 84, 62, 13, watery ? Palette.Hex(0x8FC6EA) : rocks ? Color.Lerp(Palette.Hex(0x9C7A52), Palette.Hex(0xE88A3A), boil) : Palette.Hex(0x6FC3DE));
            if (rocks) {
                float bob = MathF.Sin(t * 5f) * 4f * boil;
                _p.Circle(-26, 90 + bob, 17, Palette.Stone);
                _p.Circle(8, 94 - bob, 21, Palette.Hex(0xB9AEC6));
                _p.Circle(34, 88 + bob, 13, Palette.StoneDark);
            }
            for (int i = 0; i < 4 && boil > 0.3f; i++) {
                float p = (t * 1.3f + i * 0.27f) % 1f;
                _p.Circle(-40 + i * 27, 86 + p * 24, 7 * (1f - p) + 2, new Color(Palette.Cream, 0.8f));
            }
        }
        public void Steam(float t, float strong) {
            for (int i = 0; i < 3; i++) {
                float p = (t * 0.5f + i * 0.33f) % 1f;
                _p.Circle(-26 + i * 26 + MathF.Sin(t * 2f + i) * 8f, 110 + p * 90, 12 + p * 14, new Color(Palette.Cream, 0.4f * strong * (1f - p)));
            }
        }
        public void Rocks() {
            _p.Circle(-34, 20, 26, Palette.StoneDark);
            _p.Circle(34, 18, 24, Palette.StoneDark);
            _p.Circle(2, 28, 32, Palette.Stone);
            if (_p.IsFlat) return;
            _p.Oval(-8, 40, 12, 6, Palette.Hex(0xC4BBD0), 0.4f);
            _p.Oval(-40, 28, 8, 5, Palette.Stone, 0.4f);
        }

        /// <summary>Stands at the origin and looks left. The arms are too short for most things.</summary>
        public void Rex(float t, Mood mood) {
            Color green = Palette.Hex(0x3FA66B), dark = Palette.Hex(0x2C7F57), belly = Palette.Hex(0xCDE8A0);
            float shake = mood == Mood.Scared ? MathF.Sin(t * 50f) * 2.5f : 0f;
            // The tail, then the legs.
            _p.Triangle(30, 60, 50, 150, 190, 34 + MathF.Sin(t * 1.6f) * 8f, dark, 16);
            _p.Line(44, 80, 52, 14, 24, dark);
            _p.Oval(40, 10, 34, 13, dark);
            _p.Oval(10, 132, 66, 88, green);
            _p.Line(-14, 80, -12, 16, 26, green);
            _p.Oval(-24, 12, 38, 14, green);
            _p.Oval(-16, 120, 42, 68, belly);
            _p.Line(-14, 200, -24 + shake, 268, 42, green);
            Frame f = _p.F;
            _p.F = f.Move(-34 + shake, 286, mood == Mood.Happy ? MathF.Sin(t * 5f) * 0.05f : 0f);
            RexHead(t, mood);
            _p.F = f;
            // Two fingers each.
            float reach = mood == Mood.Scared ? 26f : MathF.Sin(t * 2.3f) * 3f;
            for (int i = 0; i < 2; i++) {
                float x = -44 + i * 34, y = 166 - i * 6;
                _p.Line(x, y, x - 24, y - 12 + reach, 9, i == 0 ? green : dark);
                _p.Line(x - 24, y - 12 + reach, x - 36, y - 6 + reach, 4, i == 0 ? green : dark);
                _p.Line(x - 24, y - 12 + reach, x - 35, y - 18 + reach, 4, i == 0 ? green : dark);
            }
            if (_p.IsFlat) return;
            _p.Triangle(-44, 220, -70, 234, -70, 206, Palette.Red, 4);
            _p.Triangle(-44, 220, -18, 234, -18, 206, Palette.Red, 4);
            _p.Circle(-44, 220, 9, Palette.Hex(0xB32B3A));
        }
        public void RexHead(float t, Mood mood) {
            Color green = Palette.Hex(0x3FA66B), dark = Palette.Hex(0x2C7F57);
            float jaw = mood == Mood.Scared ? 26f : mood == Mood.Happy ? 12f : 3f;
            _p.Box(-44, -24 - jaw * 0.6f, 124, 30, dark, 13);
            _p.Box(-34, 12, 158, 66, green, 30);
            _p.Circle(18, 22, 44, green);
            if (_p.IsFlat) return;
            _p.Box(-52, -16 - jaw * 0.3f, 104, jaw, Palette.Hex(0x6B2237), 3);
            for (int i = 0; i < 6; i++) _p.Triangle(-102 + i * 17, -18, -90 + i * 17, -18, -96 + i * 17, -32, Color.White, 1);
            _p.Circle(-96, 26, 5, dark);
            _p.Circle(4, 42, 22, green);
            _p.Circle(0, 40, mood == Mood.Scared ? 19 : 16, Color.White);
            if (mood == Mood.Happy) {
                _p.Circle(0, 40, 17, green);
                _p.Arc(0, 36, 0.2f, MathF.PI - 0.2f, 11, 4, Palette.Ink);
            } else {
                _p.Circle(-4, mood == Mood.Scared ? 46 : 40, mood == Mood.Scared ? 6 : 9, Palette.Ink);
            }
        }

        /// <summary>The little one. Faces right.</summary>
        /// <param name="dig">From 0 to 1 while it digs.</param>
        public void Trike(float t, Mood mood, float dig) {
            Color blue = Palette.Hex(0x4F8FD6), dark = Palette.Hex(0x3567A8), frill = Palette.Hex(0xF2A03D);
            float paw = MathF.Sin(t * 26f) * 14f * dig;
            _p.Triangle(-60, 70, -50, 36, -108, 30 + MathF.Sin(t * 3f) * 6f, dark, 9);
            _p.Line(-36, 40, -38, 10, 15, dark);
            _p.Line(38, 40, 42 + paw, 10, 15, dark);
            _p.Oval(-4, 60, 66, 42, blue);
            _p.Line(-18, 40, -18, 10, 16, blue);
            _p.Line(20, 40, 24 - paw, 10, 16, blue);
            Frame f = _p.F;
            _p.F = f.Move(58, 78, 0.35f * dig + (mood == Mood.Happy ? MathF.Sin(t * 6f) * 0.06f : 0f));
            TrikeHead(mood);
            _p.F = f;
        }
        public void TrikeHead(Mood mood) {
            Color blue = Palette.Hex(0x4F8FD6), frill = Palette.Hex(0xF2A03D);
            _p.Circle(-16, 18, 47, Palette.Hex(0xC9742A));
            _p.Circle(-14, 18, 39, frill);
            for (int i = 0; i < 5 && !_p.IsFlat; i++) _p.Circle(-14 + MathF.Cos(1.1f + i * 0.6f) * 32, 18 + MathF.Sin(1.1f + i * 0.6f) * 32, 5, Palette.Cream);
            _p.Line(6, 32, 24, 68, 6, Palette.Cream);
            _p.Line(22, 26, 46, 56, 6, Palette.Cream);
            _p.Oval(14, 4, 38, 31, blue);
            _p.Triangle(40, 14, 56, 12, 56, 36, Palette.Cream, 3);
            if (_p.IsFlat) return;
            _p.Triangle(40, -6, 46, -20, 60, -8, Palette.Hex(0x3567A8), 5);
            if (mood == Mood.Happy) _p.Arc(14, 6, 0.2f, MathF.PI - 0.2f, 8, 3, Palette.Ink);
            else _p.Eye(14, 10, mood == Mood.Scared ? 10 : 7.5f);
            _p.Arc(28, -10, MathF.PI * 1.2f, MathF.PI * 1.8f, 9, 2.6f, Palette.Ink);
        }

        public void Bell(float ring) {
            _p.Line(-62, 0, -62, 250, 9, Palette.Hex(0x8A4B38));
            _p.Line(-62, 244, 10, 250, 8, Palette.Hex(0xA8633F));
            _p.Line(-62, 196, -22, 246, 6, Palette.Hex(0x8A4B38));
            Frame f = _p.F;
            _p.F = f.Move(4, 246, ring);
            _p.Line(0, 0, 0, -16, 4, Palette.Ink);
            _p.F = _p.F.Move(0, -18);
            Rope(0f);
            Clapper();
            _p.F = f;
        }
        public void Clapper() {
            _p.Circle(0, -86, 13, Palette.Hex(0xC9742A));
            _p.Circle(0, -30, 31, Palette.LavaHot);
            _p.Triangle(-31, -34, 31, -34, -46, -78, Palette.LavaHot, 5);
            _p.Triangle(31, -34, 46, -78, -46, -78, Palette.LavaHot, 5);
            if (_p.IsFlat) return;
            _p.Box(0, -70, 84, 8, Palette.Hex(0xE8A12E), 3);
            _p.Line(-15, -26, -22, -58, 5, Palette.Hex(0xFFE98A));
        }
        public void Rope(float pull) {
            _p.Line(0, -80, 0, -150 - pull, 3.5f, Palette.Cream);
            _p.Circle(0, -158 - pull, 11, Palette.Red);
        }

        public void Torch(float t, bool lit) {
            _p.Line(0, 0, 0, 176, 8, Palette.Hex(0xA8633F));
            _p.Triangle(-21, 210, 21, 210, 0, 160, Palette.Hex(0x8A4B38), 6);
            _p.Box(0, 210, 52, 12, Palette.Hex(0xC9764A), 5);
            if (!lit) {
                _p.Oval(0, 217, 18, 6, Palette.Ink);
                return;
            }
            if (!_p.IsFlat) _p.Circle(0, 246, 92, new Color(Palette.LavaHot, 0.17f + 0.03f * MathF.Sin(t * 9f)));
            Frame f = _p.F;
            _p.F = f.Move(0, 212);
            _art.Flame(t, 1.15f);
            _p.F = f;
        }
        public void Crater(float deep) {
            _p.Oval(0, 0, 150, 30, Palette.Hex(0x8C5F4A));
            _p.Oval(0, 3, 132 * deep, 23 * deep, Palette.Hex(0x53324A));
        }

        public void Icon(Hosting move) {
            Frame f = _p.F;
            switch (move) {
                case Hosting.Cloth:
                    _p.F = f.Move(0, -36, 0, 0.27f);
                    Parachute(0f, false);
                    break;
                case Hosting.Dig:
                    _p.F = f.Move(-26, -36, 0, 0.66f);
                    Trike(0f, Mood.Waiting, 0f);
                    break;
                case Hosting.Rocks:
                    _p.F = f.Move(0, -20, 0, 0.72f);
                    Rocks();
                    break;
                case Hosting.Boil:
                    _p.F = f.Move(0, -38, 0, 0.9f);
                    _art.Flame(0f, 0.9f);
                    _p.F = f.Move(0, -14, 0, 0.46f);
                    Pot(0f, true, 0.2f);
                    break;
                case Hosting.Serve:
                    _p.Box(0, -24, 78, 11, _cloth, 4);
                    _p.F = f.Move(0, -14, 0, 0.5f);
                    Pot(0f, true, 0f);
                    break;
                case Hosting.Rain:
                    _p.F = f.Move(0, 12, 0, 0.42f);
                    _art.Cloud(0.7f);
                    _p.F = f;
                    for (int i = 0; i < 3; i++) _art.Drop(-18 + i * 18, -22 - i % 2 * 8, 5);
                    break;
                case Hosting.Torch:
                    _p.F = f.Move(0, -98, 0, 0.5f);
                    Torch(0f, true);
                    break;
                default:
                    _p.F = f.Move(0, 42, 0.2f, 0.8f);
                    Clapper();
                    break;
            }
            _p.F = f;
        }
        public void Icon(SupperEnding ending) {
            Frame f = _p.F;
            switch (ending) {
                case SupperEnding.FiveStars:
                    _p.F = f.Move(0, 4, 0, 0.33f);
                    Asteroid(0f, Guest.Happy, 0f, true);
                    break;
                case SupperEnding.LastSupper:
                    _p.F = f.Move(8, -10, 0.5f, 0.28f);
                    Tail(0f, 0.7f);
                    Asteroid(0f, Guest.Falling, 1f);
                    break;
                case SupperEnding.WetBlanket:
                    _p.F = f.Move(0, -28, 0, 0.44f);
                    Parachute(0.2f, true);
                    break;
                case SupperEnding.WrongAddress:
                    _p.F = f.Move(-14, 2, 0, 0.26f);
                    Asteroid(0f, Guest.Puzzled, 0f);
                    _p.F = f.Move(26, 16, 0, 0.7f);
                    _p.Arc(0, 6, -0.6f, MathF.PI, 11, 4, Palette.Ink);
                    _p.Line(5, -4, 0, -14, 4, Palette.Ink);
                    _p.Circle(0, -28, 5, Palette.Ink);
                    break;
                case SupperEnding.Flambe:
                    _p.Box(0, -28, 72, 12, Palette.Hex(0xA99BB5), 4);
                    _p.F = f.Move(0, -24, 0, 1f);
                    _art.Flame(0f, 1.05f);
                    break;
                case SupperEnding.TakeASeat:
                    _p.F = f.Move(4, 12, 0, 0.26f);
                    Asteroid(0f, Guest.Happy, 0f);
                    _p.F = f;
                    _p.Line(-34, -28, 34, -28, 9, Palette.Hex(0x3FA66B));
                    _p.Line(-34, -28, -42, -24, 9, Palette.Hex(0x3FA66B));
                    _p.Eye(-36, -24, 5);
                    break;
                case SupperEnding.FingerFood:
                    _p.F = f.Move(0, 4, 0, 0.34f);
                    Asteroid(0f, Guest.Hungry, 0f);
                    _p.F = f;
                    _p.Triangle(-4, -12, 10, -12, 20, -38, Palette.Hex(0x3FA66B), 4);
                    break;
                case SupperEnding.WateredDown or SupperEnding.ClearSoup or SupperEnding.StoneCold:
                    _p.F = f.Move(0, -24, 0, 0.5f);
                    Pot(0f, ending != SupperEnding.ClearSoup, 0f, ending == SupperEnding.WateredDown);
                    _p.F = f;
                    if (ending == SupperEnding.WateredDown) for (int i = 0; i < 3; i++) _art.Drop(-20 + i * 20, 28 + i % 2 * 6, 5);
                    if (ending == SupperEnding.StoneCold) for (int i = 0; i < 3; i++) _p.Line(0, 34, MathF.Cos(i * 1.047f + 0.5f) * 11, 34 + MathF.Sin(i * 1.047f + 0.5f) * 11, 2.5f, Color.White);
                    if (ending == SupperEnding.StoneCold) for (int i = 0; i < 3; i++) _p.Line(0, 34, -MathF.Cos(i * 1.047f + 0.5f) * 11, 34 - MathF.Sin(i * 1.047f + 0.5f) * 11, 2.5f, Color.White);
                    break;
                case SupperEnding.BoilingOver:
                    _p.F = f.Move(0, -40, 0, 0.5f);
                    _art.Volcano(1f, true);
                    _p.F = f.Move(0, 26, 0.5f, 0.26f);
                    Pot(0f, true, 0.2f);
                    break;
                default:
                    _p.F = f.Move(-14, -18, -0.4f, 0.42f);
                    Bundle();
                    _p.F = f.Move(18, 10, 0.9f, 0.34f);
                    Pot(0f, true, 0f);
                    break;
            }
            _p.F = f;
        }

        /// <summary>For the map: a small planet about to have a guest.</summary>
        public void Planet(float t, float radius) {
            Frame f = _p.F;
            _p.Circle(0, 0, radius, Palette.Hex(0xC9794F));
            if (!_p.IsFlat) {
                _p.Circle(0, 0, radius - 24, Palette.Hex(0x9C5148));
                _p.Circle(0, 0, 90, Palette.Hex(0x6E3550));
            }
            _p.F = f.Move(-84, radius - 32, 0.5f, 0.56f);
            _art.Volcano(1f, true);
            _p.F = f.Move(52, radius - 16, 0, 0.36f);
            Rex(t, Mood.Waiting);
            _p.F = f.Move(-18, radius + 132 + MathF.Sin(t * 1.4f) * 6f, 0.35f, 0.3f);
            Tail(t, 0.45f);
            Asteroid(t, Guest.Falling, 0.8f);
            _p.F = f;
        }

        private static readonly Color _cloth = Palette.Hex(0xE8413C);
        private readonly Pen _p;
        private readonly Sprites _art;
    }
}
