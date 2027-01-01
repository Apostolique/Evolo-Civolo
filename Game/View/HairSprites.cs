using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>The llama, the tools, and the judges.</summary>
    public partial class HairSprites {
        public HairSprites(Pen pen, Sprites art) {
            _p = pen;
            _art = art;
        }

        public enum Mood { Fine, Worried, Proud }

        /// <summary>Looks at us, with the feet at the origin. The head is at <see cref="Head"/>.</summary>
        public void Body(float t) {
            for (int i = -1; i <= 1; i += 2) {
                _p.Line(i * 44, 110, i * 44, 24, 20, _wool);
                _p.Box(i * 44, 10, 42, 22, Palette.Ink, 7);
            }
            float breath = MathF.Sin(t * 1.8f) * 3f;
            _p.Oval(0, 190, 104 + breath, 104, _wool);
            for (int i = 0; i < 7; i++) _p.Circle(MathF.Cos(i * 0.52f + 3.14f) * 88, 176 + MathF.Sin(i * 0.52f + 3.14f) * 74, 30, _wool);
            _p.Line(0, 230, 0, 390, 48, _wool);
            if (_p.IsFlat) return;
            // A woven blanket and a few tassels.
            _p.Arc(0, 262, MathF.PI * 1.1f, MathF.PI * 1.9f, 62, 15, Palette.Red);
            _p.Arc(0, 262, MathF.PI * 1.12f, MathF.PI * 1.88f, 62, 6, Palette.LavaHot);
            for (int i = -2; i <= 2; i++) {
                float a = MathF.PI * 1.5f + i * 0.42f, x = MathF.Cos(a) * 80, y = 262 + MathF.Sin(a) * 80;
                _p.Circle(x, y, 12, i % 2 == 0 ? Palette.Hex(0x3E8FC4) : Palette.Hex(0xE8507E));
            }
        }
        public static readonly Vector2 Head = new(0f, 452f);

        /// <summary>The head without the hair. The middle of it is at the origin.</summary>
        public void Face(float t, Mood mood, bool tongue = false) {
            for (int i = -1; i <= 1; i += 2) {
                float flick = MathF.Max(0f, MathF.Sin(t * 1.1f + i) - 0.93f) * 3f;
                _p.Oval(i * 60, 88, 18, 50, _wool, i * (-0.28f - flick));
                _p.Oval(i * 60, 86, 9, 34, Palette.Hex(0xF2A7A0), i * (-0.28f - flick));
            }
            _p.Oval(0, 6, 72, 80, _wool);
            _p.Oval(0, -38, 50, 42, Palette.Hex(0xFFF6E6));
            if (_p.IsFlat) return;
            for (int i = -1; i <= 1; i += 2) {
                if (mood == Mood.Proud) {
                    _p.Arc(i * 36, 10, 0.2f, MathF.PI - 0.2f, 13, 4, Palette.Ink);
                } else {
                    _p.Oval(i * 36, 14, 15, mood == Mood.Worried ? 19 : 16, Palette.Ink);
                    _p.Circle(i * 36 + 5, 21, 5, Color.White);
                }
                _p.Line(i * 47, 30, i * 58, 36, 3, Palette.Ink);
                _p.Line(i * 50, 22, i * 62, 25, 3, Palette.Ink);
            }
            _p.Triangle(-14, -20, 14, -20, 0, -34, Palette.Hex(0x7A4B3A), 5);
            _p.Line(0, -34, 0, -46, 3, Palette.Hex(0x7A4B3A));
            if (tongue) _p.Oval(10, -64, 11, 17, Palette.Hex(0xE8677A));
            if (mood == Mood.Worried) _p.Arc(0, -62, 0.4f, MathF.PI - 0.4f, 14, 3, Palette.Hex(0x7A4B3A));
            else _p.Arc(0, -42, MathF.PI * 1.15f, MathF.PI * 1.85f, 19, 3, Palette.Hex(0x7A4B3A));
        }

        private static readonly float[] _choppy = [1f, 0.3f, 0.75f, 0.45f, 0.95f, 0.25f, 0.6f, 0.9f, 0.4f];
        private const int Locks = 9;

        /// <summary>All of the hair, in the same frame as the face.</summary>
        /// <param name="puff">1 most of the time. It goes up and down when something was just done to it.</param>
        public void Hair(float t, Shape shape, Texture texture, float puff = 1f, Color? color = null) {
            bool wet = texture is Texture.Wet or Texture.WetCurlers or Texture.Waves;
            Color c = color ?? (wet ? _brownWet : _brown), light = color is Color k ? Color.Lerp(k, Color.White, 0.35f) : wet ? _brown : _brownLight;
            Frame f = _p.F;
            _p.F = f.Move(0, 50, 0, puff).Move(0, -50);
            switch (shape) {
                case Shape.Round:
                    _p.Circle(0, 130, 126, c);
                    for (int i = 0; i < 12; i++) _p.Circle(MathF.Cos(i * 0.5236f) * 112, 130 + MathF.Sin(i * 0.5236f) * 112, 32, c);
                    if (!_p.IsFlat) for (int i = 0; i < 5; i++) _p.Arc(-50 + i * 27, 150 + i * 41 % 60, 0.4f, 2.4f, 18, 5, light);
                    if (texture is Texture.Tower or Texture.Curlers or Texture.WetCurlers) Curlers(0.9f, 3, 150f, c);
                    break;
                case Shape.Poodle:
                    for (int i = -1; i <= 1; i += 2) Pom(i * 92, 48, 46);
                    Pom(0, 142, 92);
                    break;
                case Shape.FlatTop:
                    _p.Box(0, 150, 176, 210, c, 16);
                    _p.Box(0, 62, 158, 44, c, 20);
                    if (!_p.IsFlat) for (int i = 0; i < 6; i++) _p.Line(-66 + i * 26, 92, -66 + i * 26, 236 - i * 37 % 50, 3.5f, light);
                    break;
                case Shape.Spiky:
                    for (int i = 0; i < 7; i++) {
                        float a = MathF.PI * (0.5f + (i - 3) * 0.115f), far = 228 - MathF.Abs(i - 3) * 20;
                        if (wet) {
                            // It still tries.
                            _p.Line(MathF.Cos(a) * 50, 40 + MathF.Sin(a) * 30, MathF.Cos(a) * 120, 40 + MathF.Sin(a) * 92, 15, c);
                            _p.Line(MathF.Cos(a) * 120, 40 + MathF.Sin(a) * 92, MathF.Cos(a) * 168 + (i - 3) * 6, 40 + MathF.Sin(a) * 62, 10, c);
                        } else {
                            _p.Triangle(MathF.Cos(a + 0.35f) * 62, 20 + MathF.Sin(a + 0.35f) * 62, MathF.Cos(a - 0.35f) * 62, 20 + MathF.Sin(a - 0.35f) * 62, MathF.Cos(a) * far, 20 + MathF.Sin(a) * far, i % 2 == 0 ? c : light, 5);
                        }
                    }
                    if (texture is Texture.Curlers or Texture.WetCurlers) Curlers(0.8f, 3, 84f, c);
                    break;
                default:
                    Strands();
                    break;
            }
            _p.F = f;

            void Pom(float x, float y, float r) {
                _p.Circle(x, y, r, c);
                for (int i = 0; i < 9; i++) _p.Circle(x + MathF.Cos(i * 0.698f) * r * 0.82f, y + MathF.Sin(i * 0.698f) * r * 0.82f, r * 0.33f, c);
                if (_p.IsFlat) return;
                for (int i = 0; i < 6; i++) {
                    float a = i * 1.047f + 0.3f;
                    if (wet) _p.Line(x + MathF.Cos(a) * r * 0.5f, y + MathF.Sin(a) * r * 0.5f, x + MathF.Cos(a) * r * 0.5f + 5, y + MathF.Sin(a) * r * 0.5f - r * 0.3f, r * 0.05f + 2f, light);
                    else _p.Arc(x + MathF.Cos(a) * r * 0.55f, y + MathF.Sin(a) * r * 0.55f, a, a + 4.2f, r * 0.17f, r * 0.05f + 1.5f, light);
                }
                if (!wet) _p.Arc(x, y, 0.5f, 5f, r * 0.17f, r * 0.05f + 1.5f, light);
            }

            void Strands() {
                bool patchy = shape == Shape.Patchy;
                float Long(int i) => shape switch { Shape.Long => 1f, Shape.Neat => 0.5f, _ => _choppy[i] };
                if (!patchy && texture is not (Texture.Puffy or Texture.Tower)) _p.Oval(0, 62, 68, 34, c);
                switch (texture) {
                    case Texture.Puffy:
                        _p.Oval(0, 90, 96, 70, c);
                        for (int i = 0; i < Locks; i++) {
                            float a = MathF.PI * (1.12f - 1.24f * i / (Locks - 1)), far = 74 + 84 * Long(i);
                            _p.Line(0, 74, MathF.Cos(a) * far, 74 + MathF.Sin(a) * far, 42, c);
                            if (!_p.IsFlat) _p.Arc(MathF.Cos(a) * far, 74 + MathF.Sin(a) * far, a - 0.9f, a + 0.9f, 24, 5, light);
                        }
                        break;
                    case Texture.Static:
                        for (int i = 0; i < 17; i++) {
                            float a = MathF.PI * (1.08f - 1.16f * i / 16f), far = 90 + 130 * Long(i % Locks), jig = MathF.Sin(t * 23f + i * 2f) * 4f;
                            _p.Line(MathF.Cos(a) * 54, 50 + MathF.Sin(a) * 40, MathF.Cos(a) * far * 0.7f + jig, 50 + MathF.Sin(a) * far * 0.7f, 6.5f, c);
                            _p.Line(MathF.Cos(a) * far * 0.7f + jig, 50 + MathF.Sin(a) * far * 0.7f, MathF.Cos(a) * far - jig, 50 + MathF.Sin(a) * far, 4.5f, i % 3 == 0 ? light : c);
                        }
                        break;
                    case Texture.Curlers or Texture.WetCurlers:
                        Curlers(patchy ? 0.85f : 1f, patchy ? 2 : 5, 84f, c);
                        if (shape == Shape.Choppy) for (int i = 0; i < 4; i++) _p.Line(-76 + i * 50, 60, -96 + i * 62, -10 - i * 29 % 60, 7, c);
                        if (patchy) for (int i = 0; i < 4; i++) _p.Line(-46 + i * 30, 70, -52 + i * 35, 100 + i * 13 % 20, 4, c);
                        break;
                    case Texture.Tower: {
                        int floors = shape == Shape.Choppy ? 5 : 6;
                        for (int i = 0; i < floors; i++) {
                            float w = 112 - i * i * 2.6f + (shape == Shape.Choppy ? (i % 2 == 0 ? 16 : -14) : 0), x = shape == Shape.Choppy ? (i % 2 == 0 ? -10 : 12) : 0;
                            _p.Oval(x, 66 + i * 37, w, 30, c);
                            if (!_p.IsFlat) _p.Arc(x, 130 + i * 37, MathF.PI * 1.36f, MathF.PI * 1.64f, 92, 4, light);
                        }
                        if (shape == Shape.Choppy) for (int i = 0; i < 9; i++) _p.Line(-80 + i * 20, 96 + i * 53 % 130, -130 + i * 33, 130 + i * 67 % 130, 5, i % 2 == 0 ? light : c);
                        else if (shape == Shape.Long) Curlers(0.9f, 3, 128f, c);
                        break;
                    }
                    default:
                        for (int i = 0; i < Locks; i++) {
                            if (patchy && i % 4 != 0) continue;
                            float u = i / (Locks - 1f) * 2f - 1f, l = patchy ? 0.55f : Long(i);
                            float side = MathF.Abs(u), x0 = u * 46, x1 = u * (texture == Texture.Wet ? 78 : 92), x2 = u * (texture switch { Texture.Curls => 118, Texture.Wet => 76, _ => 98 });
                            float y0 = 76 - side * 12, y1 = 54 - side * 20, y2 = y1 - (38 + 130 * side) * l;
                            Lock(x0, y0, x1, y1, x2, y2, l, i);
                        }
                        if (patchy) for (int i = 0; i < 3; i++) _p.Line(-28 + i * 28, 84, -30 + i * 32, 104, 3.5f, c);
                        break;
                }
            }
            void Lock(float x0, float y0, float x1, float y1, float x2, float y2, float l, int i) {
                switch (texture) {
                    case Texture.Curls: {
                        _p.Line(x0, y0, x1, y1, 20, c);
                        int n = 1 + (int)MathF.Ceiling(3 * l);
                        for (int j = 0; j < n; j++) {
                            float p = (j + 0.4f) / n, x = MathHelper.Lerp(x1, x2, p), y = MathHelper.Lerp(y1, y2, p) + (shape == Shape.Long ? 0 : 6);
                            _p.Circle(x, y, 27, c);
                            if (!_p.IsFlat) _p.Arc(x, y, i + j, i + j + 4.4f, 13, 4, light);
                        }
                        break;
                    }
                    case Texture.Waves: {
                        _p.Line(x0, y0, x1, y1, 16, c);
                        float ox = x1, oy = y1;
                        for (int j = 1; j <= 6; j++) {
                            float p = j / 6f, x = MathHelper.Lerp(x1, x2 * 1.12f, p) + MathF.Sin(p * 9f + t * 1.5f) * 9, y = MathHelper.Lerp(y1, y2 - 16, p);
                            _p.Line(ox, oy, x, y, 14, c);
                            if (!_p.IsFlat && i % 2 == 0) _p.Line(ox - 3, oy, x - 3, y, 3, light);
                            (ox, oy) = (x, y);
                        }
                        break;
                    }
                    default: {
                        float w = texture == Texture.Wet ? 11 : 17;
                        _p.Line(x0, y0, x1, y1, w, c);
                        _p.Line(x1, y1, x2, y2, w, c);
                        if (!_p.IsFlat && i % 2 == 1) _p.Line(x1, y1 - 4, x2, y2 + 8, 3, light);
                        break;
                    }
                }
            }
        }
        private void Curlers(float size, int count, float y, Color hair) {
            Frame f = _p.F;
            for (int row = 0; row < (count > 3 ? 2 : 1); row++) {
                int n = row == 0 ? count - (count > 3 ? 2 : 0) : 2;
                for (int i = 0; i < n; i++) {
                    float u = n == 1 ? 0f : i / (n - 1f) * 2f - 1f;
                    _p.F = f.Move(u * (row == 0 ? 72 : 38) * size, y + row * 54 * size - MathF.Abs(u) * 20, -u * 0.4f, size);
                    Curler(hair);
                }
            }
            _p.F = f;
        }
        public void Curler(Color? hair = null) {
            _p.Box(0, 0, 78, 46, Palette.Hex(0xF27CA8), 14);
            if (_p.IsFlat) return;
            if (hair is Color c) _p.Box(0, 0, 46, 52, c, 12);
            else for (int i = 0; i < 6; i++) _p.Circle(-22 + i % 3 * 22, 9 - i / 3 * 18, 5, Palette.Hex(0xC94F80));
        }

        /// <summary>What makes it that hairdo and not another one.</summary>
        public void Extra(float t, HairEnding ending) {
            Frame f = _p.F;
            switch (ending) {
                case HairEnding.BestInShow:
                    Rosette(104, 128, 1f);
                    for (int i = 0; i < 4; i++) Sparkle(-130 + i * 84, 250 - i * 67 % 120, 0.7f + 0.4f * MathF.Sin(t * 4f + i * 1.7f));
                    break;
                case HairEnding.WetDog:
                    for (int i = 0; i < 5; i++) Drip(-110 + i * 55, 60 - (t * 120f + i * 47) % 130);
                    _p.Box(0, -96, 92, 20, Palette.Hex(0x3F6FD0), 8);
                    _p.Circle(0, -116, 15, Palette.LavaHot);
                    break;
                case HairEnding.FlatTop: {
                    _p.Oval(0, 260, 70, 10, Palette.Ink);
                    _p.Box(0, 262, 12, 4, Palette.Cream);
                    _p.F = f.Move(0, 312 + MathF.Sin(t * 2f) * 6f, 0, 0.9f);
                    _p.Box(-62, 6, 84, 12, Palette.Red, 6);
                    _p.Box(-100, 18, 12, 30, Palette.Red, 4);
                    _p.Oval(4, 0, 46, 30, Palette.Red);
                    _p.Oval(20, 4, 22, 18, Palette.Hex(0xBFE6F5));
                    _p.Line(-30, -36, 40, -36, 4, Palette.Ink);
                    _p.Box(0, 42, 190 * MathF.Abs(MathF.Cos(t * 16f)) + 12, 8, Palette.Ink, 4);
                    break;
                }
                case HairEnding.CottonCandy:
                    for (int i = 0; i < 4; i++) _p.Arc(-58 + i * 40, 120 + i * 53 % 70, 0.3f, 2.6f, 20, 6, Color.White);
                    break;
                case HairEnding.Beehive:
                    _p.Oval(0, 118, 22, 26, Palette.Ink);
                    for (int i = 0; i < 3; i++) Bee(MathF.Cos(t * 1.6f + i * 2.1f) * 168, 190 + MathF.Sin(t * 2.3f + i * 2.1f) * 66, MathF.Cos(t * 1.6f + i * 2.1f) > 0 ? 1 : -1);
                    break;
                case HairEnding.BirdsNest:
                    for (int i = 0; i < 2; i++) _p.Oval(-46 + i * 88, 262, 20, 26, Palette.Hex(0xBFE6F5));
                    _p.Oval(0, 272, 32, 30, Palette.LavaHot);
                    _p.Circle(0, 306, 24, Palette.LavaHot);
                    _p.Circle(-9, 310, 4, Palette.Ink);
                    _p.Circle(9, 310, 4, Palette.Ink);
                    _p.Triangle(-8, 302, 8, 302, 0, 290, Palette.Hex(0xFF8A3D), 2);
                    break;
                case HairEnding.OrderInCourt:
                    _p.Triangle(-40, -88, 40, -88, 0, -60, Palette.Cream, 4);
                    _p.Triangle(-4, -84, -36, -150, 0, -150, Palette.Cream, 4);
                    _p.Triangle(4, -84, 36, -150, 0, -150, Palette.Cream, 4);
                    _p.F = f.Move(150, -20, -0.5f + 0.3f * MathF.Max(0f, MathF.Sin(t * 5f)));
                    _p.Box(0, -34, 14, 100, Palette.Hex(0x8A5636), 6);
                    _p.Box(0, 24, 92, 46, Palette.Hex(0xA8633F), 10);
                    break;
                case HairEnding.BedHead:
                    _p.F = f.Move(-96, 66, 0.5f);
                    _p.Box(0, 0, 112, 66, Palette.Hex(0xBBD7F5), 24);
                    _p.Box(0, 0, 84, 40, Palette.Hex(0xDCEBFC), 16);
                    break;
                case HairEnding.ShampooAd:
                    for (int i = 0; i < 5; i++) Sparkle(-120 + i * 60, 96 - i * 71 % 130, 0.7f + 0.5f * MathF.Sin(t * 4f + i * 1.7f));
                    break;
                case HairEnding.SurfsUp:
                    _p.Box(150, 0, 62, 330, Palette.Hex(0xFF8A3D), 31, -0.12f);
                    _p.Box(150, 0, 10, 300, Palette.Cream, 4, -0.12f);
                    for (int i = -1; i <= 1; i += 2) _p.Box(i * 34, 14, 58, 36, Palette.Ink, 12);
                    _p.Line(-60, 26, 60, 26, 5, Palette.Ink);
                    break;
                case HairEnding.CombOver:
                    for (int i = 0; i < 4; i++) _p.Arc(-10, 12, 0.5f, 2.55f, 66 + i * 7, 3.5f, _brownWet);
                    _p.F = f.Move(112, 104, 0.7f);
                    _p.Box(0, 10, 96, 18, Palette.Ink, 5);
                    for (int i = 0; i < 8; i++) _p.Box(-40 + i * 11.5f, -8, 5, 26, Palette.Ink, 2);
                    break;
                case HairEnding.HalfPrice:
                    _p.Line(66, 40, 112, -4, 3, Palette.Ink);
                    _p.F = f.Move(126, -44, 0.12f * MathF.Sin(t * 2f));
                    _p.Box(0, 0, 76, 92, Palette.LavaHot, 10);
                    _p.Circle(0, 32, 7, Palette.Ink);
                    _p.Line(-18, -26, 18, 10, 5, Palette.Red);
                    _p.Circle(-17, 4, 9, Palette.Red);
                    _p.Circle(17, -22, 9, Palette.Red);
                    break;
                case HairEnding.FallingOut:
                    for (int i = 0; i < 6; i++) {
                        float p = (t * 0.3f + i * 0.167f) % 1f;
                        _p.Arc(-110 + i * 44 + MathF.Sin(p * 8f) * 14, 70 - p * 240, 0.3f, 2.8f, 15, 5, _brown);
                    }
                    break;
                case HairEnding.NotReady:
                    for (int i = -1; i <= 1; i += 2) {
                        _p.Circle(i * 36, 14, 27, Palette.Hex(0x7FD68A));
                        _p.Circle(i * 36, 14, 18, Palette.Hex(0xBFF0B8));
                    }
                    break;
                case HairEnding.WorkInProgress:
                    _p.F = f.Move(4, 88, -0.14f);
                    _p.Box(0, 4, 104, 18, Palette.Hex(0xE8662E), 6);
                    _p.Triangle(-38, 10, 38, 10, 0, 124, Palette.Hex(0xFF8A3D), 8);
                    _p.Box(0, 44, 46, 18, Palette.Cream, 2);
                    break;
                default:
                    _p.Line(-60, -98, 60, -98, 13, Palette.Ink);
                    for (int i = -2; i <= 2; i++) _p.Triangle(i * 25 - 8, -104, i * 25 + 8, -104, i * 25, -126, Palette.Stone, 2);
                    for (int i = 0; i < 4; i++) Drip(-120 + i * 78, 90 - (t * 130f + i * 47) % 150);
                    break;
            }
            _p.F = f;
        }
        /// <summary>For when the hair isn't its own color anymore.</summary>
        public static Color? ColorOf(HairEnding? ending) => ending switch {
            HairEnding.CottonCandy => Palette.Hex(0xF9A3C6),
            HairEnding.OrderInCourt => Palette.Hex(0xD9D3E4),
            HairEnding.PunksNotDry => Palette.Hex(0x58C46B),
            _ => null,
        };
        private void Rosette(float x, float y, float size) {
            Frame f = _p.F;
            _p.F = f.Move(x, y, 0.15f, size);
            _p.Triangle(-22, -16, 2, -16, -26, -84, Palette.Hex(0x3F6FD0), 4);
            _p.Triangle(22, -16, -2, -16, 26, -84, Palette.Hex(0x3F6FD0), 4);
            for (int i = 0; i < 10; i++) _p.Circle(MathF.Cos(i * 0.628f) * 30, MathF.Sin(i * 0.628f) * 30, 13, Palette.Hex(0x3F6FD0));
            _p.Circle(0, 0, 28, Palette.LavaHot);
            _p.Box(1, 0, 7, 30, Palette.Ink, 2);
            _p.F = f;
        }
        private void Sparkle(float x, float y, float size) {
            if (size <= 0.05f) return;
            _p.Triangle(x - 6 * size, y, x + 6 * size, y, x, y + 26 * size, Color.White, 2);
            _p.Triangle(x - 6 * size, y, x + 6 * size, y, x, y - 26 * size, Color.White, 2);
            _p.Triangle(x, y - 6 * size, x, y + 6 * size, x + 20 * size, y, Color.White, 2);
            _p.Triangle(x, y - 6 * size, x, y + 6 * size, x - 20 * size, y, Color.White, 2);
        }
        private void Drip(float x, float y) {
            _p.Circle(x, y, 8, Palette.Hex(0x6FC3F0));
            _p.Triangle(x - 7, y + 3, x + 7, y + 3, x, y + 20, Palette.Hex(0x6FC3F0), 1);
        }
        private void Bee(float x, float y, int way) {
            _p.Oval(x - 4, y + 15, 12, 9, new Color(Color.White, 0.8f));
            _p.Oval(x, y, 18, 13, Palette.LavaHot);
            _p.Line(x - 3, y - 9, x - 3, y + 9, 2.5f, Palette.Ink);
            _p.Line(x + 5, y - 9, x + 5, y + 9, 2.5f, Palette.Ink);
            _p.Circle(x + way * 14, y + 2, 3, Palette.Ink);
        }

        // The tools.
        /// <param name="open">How far apart the blades are.</param>
        public void Scissors(float open) {
            Frame f = _p.F;
            for (int i = -1; i <= 1; i += 2) {
                _p.F = f.Move(0, 0, i * (0.16f + 0.34f * open));
                _p.Triangle(-9, 0, 9, 0, i * -5, 122, Palette.Hex(0xD9E0EC), 4);
                _p.Box(0, -24, 16, 54, Palette.Red, 7);
                _p.Arc(i * -4, -72, 0f, MathF.Tau, 25, 9, Palette.Red);
            }
            _p.F = f;
            _p.Circle(0, 0, 9, Palette.Ink);
        }
        public void Basket(bool full) {
            Frame f = _p.F;
            if (full) {
                for (int i = 0; i < 3; i++) {
                    _p.F = f.Move(-44 + i * 44, 78 + (i == 1 ? 18 : 0), -0.5f + i * 0.5f, 0.85f);
                    Curler();
                }
                _p.F = f;
            }
            _p.Triangle(-86, 66, 86, 66, 62, 0, Palette.Hex(0xC98B52), 10);
            _p.Triangle(-86, 66, 62, 0, -62, 0, Palette.Hex(0xC98B52), 10);
            if (_p.IsFlat) return;
            _p.Box(0, 66, 186, 20, Palette.Hex(0xA8633F), 9);
            for (int i = 0; i < 6; i++) _p.Line(-58 + i * 23, 46, -50 + i * 20, 8, 3.5f, Palette.Hex(0xA8633F));
            _p.Line(-70, 28, 70, 28, 3.5f, Palette.Hex(0xA8633F));
        }
        /// <summary>A dryer from a hair salon, without the chair. The rope is at the origin.</summary>
        public void Dryer(float t, float on) {
            float shake = on > 0.1f ? MathF.Sin(t * 50f) * 2f : 0f;
            _p.Box(shake, -18, 52, 44, Palette.Hex(0x7E8AA3), 10);
            _p.Circle(shake, -112, 96, Palette.Hex(0xF27CA8));
            _p.Box(shake, -170, 210, 92, Palette.Hex(0xF27CA8), 20);
            if (_p.IsFlat) return;
            _p.Box(shake, -208, 214, 26, Color.Lerp(Palette.Hex(0x6B2237), Palette.Hex(0xFF8A3D), on), 12);
            _p.Box(shake, -150, 210, 14, Palette.Cream);
            _p.Arc(shake, -112, 1.9f, 2.7f, 72, 7, Palette.Hex(0xFCC0D6));
            _p.Circle(shake + 44, -106, 14, Palette.Cream);
            _p.Circle(shake + 44, -106, 7, on > 0.1f ? Palette.Red : Palette.Hex(0x58C46B));
        }
        /// <summary>It's full of water.</summary>
        public void Cloud(float t) {
            Color c = Palette.Hex(0x7C8FC0);
            _p.Circle(-58, -6, 44, c);
            _p.Circle(0, 18, 62, c);
            _p.Circle(62, -4, 46, c);
            _p.Box(0, -24, 190, 54, c, 27);
            if (_p.IsFlat) return;
            for (int i = -1; i <= 1; i += 2) _p.Circle(i * 22, 4, 7, Palette.Ink);
            _p.Arc(0, -4, MathF.PI * 1.15f, MathF.PI * 1.85f, 10, 3, Palette.Ink);
            _p.Circle(-38, -6, 8, Palette.Hex(0xA9B7DE));
            _p.Circle(38, -6, 8, Palette.Hex(0xA9B7DE));
        }

        // The judges. They sit behind the desk, so they stop at the origin.
        public void Condor(float t) {
            Color black = Palette.Hex(0x2A2340);
            _p.Oval(0, 60, 78, 92, black);
            for (int i = -1; i <= 1; i += 2) _p.Oval(i * 66, 50, 24, 74, Palette.Hex(0x3D3458), i * -0.18f);
            for (int i = 0; i < 7; i++) _p.Circle(-48 + i * 16, 124 + MathF.Sin(i * 0.52f) * 12, 18, Color.White);
            _p.Line(0, 130, 0, 176, 17, Palette.Hex(0xE98E8A));
            _p.Circle(0, 194, 34, Palette.Hex(0xE98E8A));
            if (_p.IsFlat) return;
            _p.Oval(0, 228, 12, 18, Palette.Hex(0xB33F4A));
            for (int i = -1; i <= 1; i += 2) {
                _p.Circle(i * 14, 200, 9, Color.White);
                _p.Circle(i * 14, 200, 4, Palette.Ink);
                _p.Line(i * 24, 214, i * 6, 208, 3, Palette.Hex(0x8A3A42));
            }
            _p.Triangle(-10, 190, 10, 190, 0, 160, Palette.Cream, 4);
        }
        public void GuineaPig(float t) {
            Color tan = Palette.Hex(0xE8A45C);
            float chew = MathF.Sin(t * 12f) * 1.5f;
            _p.Oval(0, 64, 84, 86, tan);
            for (int i = -1; i <= 1; i += 2) _p.Oval(i * 62, 124, 24, 18, Palette.Hex(0x8A5636), i * -0.4f);
            if (_p.IsFlat) return;
            _p.Oval(0, 80, 26, 74, Color.White);
            _p.Oval(0, 78 + chew, 38, 28, Color.White);
            for (int i = -1; i <= 1; i += 2) {
                _p.Circle(i * 42, 102, 11, Palette.Ink);
                _p.Circle(i * 42 + 3, 106, 4, Color.White);
                _p.Circle(i * 54, 78, 12, Palette.Hex(0xF2A7A0));
            }
            _p.Oval(0, 90, 11, 8, Palette.Hex(0xE8778C));
            _p.Box(0, 62 + chew, 16, 18, Color.White, 3);
            _p.Line(0, 56 + chew, 0, 70 + chew, 1.5f, Palette.Stone);
            // A hat with a pom-pom.
            _p.Triangle(-44, 142, 44, 142, 0, 196, Palette.Red, 10);
            _p.Box(0, 142, 96, 16, Palette.LavaHot, 6);
            _p.Circle(0, 200, 14, Palette.Hex(0x3E8FC4));
        }
        public void Bear(float t) {
            Color fur = Palette.Hex(0x4A2F35), cream = Palette.Hex(0xF3D9A4);
            _p.Oval(0, 50, 84, 80, fur);
            for (int i = -1; i <= 1; i += 2) {
                _p.Circle(i * 54, 192, 22, fur);
                _p.Circle(i * 54, 192, 11, Palette.Hex(0x8A5A5A));
            }
            _p.Circle(0, 148, 66, fur);
            if (_p.IsFlat) return;
            for (int i = -1; i <= 1; i += 2) {
                _p.Arc(i * 26, 156, 0f, MathF.Tau, 20, 9, cream);
                _p.Circle(i * 26, 156, 8, Palette.Ink);
                _p.Circle(i * 26 + 3, 159, 3, Color.White);
            }
            _p.Oval(0, 122, 30, 23, cream);
            _p.Oval(0, 132, 11, 8, Palette.Ink);
            _p.Arc(0, 126, MathF.PI * 1.2f, MathF.PI * 1.8f, 14, 2.5f, Palette.Ink);
            _p.Triangle(0, 84, -32, 100, -32, 68, Palette.Red, 4);
            _p.Triangle(0, 84, 32, 100, 32, 68, Palette.Red, 4);
            _p.Circle(0, 84, 9, Palette.LavaHot);
        }

        public void Icon(Styling move) {
            Frame f = _p.F;
            switch (move) {
                case Styling.Cut: _p.F = f.Move(-4, -4, -0.5f, 0.38f); Scissors(0.7f); break;
                case Styling.Wash: _p.F = f.Move(0, 6, 0, 0.42f); Cloud(0f); _p.F = f; for (int i = -1; i <= 1; i++) _p.Line(i * 16, -22, i * 16 - 4, -36, 3.5f, Palette.Hex(0x3E8FC4)); break;
                case Styling.Dry: _p.F = f.Move(0, 42, 0, 0.36f); Dryer(0f, 1f); break;
                default: _p.F = f.Move(0, 0, 0.35f, 0.78f); Curler(); break;
            }
            _p.F = f;
        }
        public void Icon(HairEnding ending) {
            var (shape, texture) = ending switch {
                HairEnding.BestInShow => (Shape.Poodle, Texture.Curls),
                HairEnding.WetDog => (Shape.Poodle, Texture.Waves),
                HairEnding.FlatTop => (Shape.FlatTop, Texture.Tower),
                HairEnding.CottonCandy => (Shape.Round, Texture.Puffy),
                HairEnding.Beehive => (Shape.Neat, Texture.Tower),
                HairEnding.BirdsNest => (Shape.Choppy, Texture.Tower),
                HairEnding.OrderInCourt => (Shape.Neat, Texture.Curls),
                HairEnding.BedHead => (Shape.Choppy, Texture.Curls),
                HairEnding.ShampooAd => (Shape.Neat, Texture.Waves),
                HairEnding.SurfsUp => (Shape.Choppy, Texture.Waves),
                HairEnding.CombOver => (Shape.Patchy, Texture.Waves),
                HairEnding.HalfPrice => (Shape.Patchy, Texture.Curls),
                HairEnding.FallingOut => (Shape.Patchy, Texture.Curlers),
                HairEnding.NotReady => (Shape.Neat, Texture.WetCurlers),
                HairEnding.WorkInProgress => (Shape.Choppy, Texture.WetCurlers),
                _ => (Shape.Spiky, Texture.Wet),
            };
            bool tall = ending is HairEnding.FlatTop or HairEnding.Beehive or HairEnding.BirdsNest or HairEnding.CottonCandy or HairEnding.BestInShow or HairEnding.WetDog;
            Frame f = _p.F;
            _p.F = tall ? f.Move(0, -22, 0, 0.22f) : f.Move(0, -10, 0, 0.28f);
            Face(0f, Mood.Fine);
            Hair(0f, shape, texture, 1f, ColorOf(ending));
            Extra(0.5f, ending);
            _p.F = f;
        }
        /// <summary>For the map: a mountain with someone on top.</summary>
        public void Planet(float t, float radius) {
            Frame f = _p.F;
            _p.Circle(0, 0, radius, Palette.Hex(0x4FA36A));
            if (!_p.IsFlat) {
                _p.Circle(0, 0, radius - 26, Palette.Hex(0x3C8658));
                _p.Circle(0, 0, 92, Palette.Hex(0x2D6B48));
            }
            _p.Triangle(-92, radius - 26, 92, radius - 26, 8, radius + 84, Palette.Hex(0x3C8658), 14);
            for (int i = 0; i < 3; i++) _p.Box(4, radius - 2 + i * 24, 108 - i * 30, 9, Palette.Hex(0xCDBE9A), 4);
            _p.F = f.Move(8, radius + 62, 0, 0.3f);
            Body(t);
            _p.F = _p.F.Move(0, Head.Y);
            Face(t, Mood.Fine);
            Hair(t, Shape.Long, Texture.Flat);
            _p.F = f;
        }

        private static readonly Color _wool = Palette.Hex(0xF3E3CB), _brown = Palette.Hex(0xA8552E), _brownWet = Palette.Hex(0x6E3522), _brownLight = Palette.Hex(0xD07F4A);
        private readonly Pen _p;
        private readonly Sprites _art;
    }
}
