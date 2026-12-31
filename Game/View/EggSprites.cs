using System;
using Apos.Shapes;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>
    /// The egg, what comes out of it, and what it turns into. They all stand at 0 and face the player, with their hands
    /// in the same place, so anything one of them can hold or wear fits the others.
    /// </summary>
    public partial class EggSprites {
        public EggSprites(Pen pen, Sprites art, ShapeFont font) {
            _p = pen;
            _art = art;
            _font = font;

            _bowl = new ShapePath();
            _bowl.MoveTo(new Vector2(-104, 30));
            _bowl.CubicTo(new Vector2(-60, 10), new Vector2(60, 10), new Vector2(104, 30));
            _bowl.CubicTo(new Vector2(96, -18), new Vector2(52, -36), new Vector2(0, -36));
            _bowl.CubicTo(new Vector2(-52, -36), new Vector2(-96, -18), new Vector2(-104, 30));
            _bowl.Close();
            _bowl.Prepare();

            _shell = new ShapePath();
            _shell.MoveTo(new Vector2(-30, 0));
            _shell.CubicTo(new Vector2(-28, 26), new Vector2(-14, 40), new Vector2(0, 40));
            _shell.CubicTo(new Vector2(14, 40), new Vector2(28, 26), new Vector2(30, 0));
            for (int i = 0; i < 5; i++) {
                _shell.LineTo(new Vector2(24 - i * 12, i % 2 == 0 ? 9 : 0));
            }
            _shell.LineTo(new Vector2(-30, 0));
            _shell.Close();
            _shell.Prepare();
        }

        public enum Look { Open, Happy, Dizzy, Asleep }

        public void NestBack() => _p.Oval(0, 28, 104, 20, Palette.Hex(0x4A2B33));
        public void NestFront() {
            _p.Shape(_bowl, 0, 0, _twig);
            for (int i = 0; i < 9; i++) {
                float x = -76 + i * 19, dip = 1f - x * x / 11000f;
                _p.Line(x - 13, 12 - 26 * dip + i % 3 * 7, x + 14, 6 - 22 * dip + i % 2 * 12, 2.4f, i % 2 == 0 ? Palette.Hex(0xEDB67C) : Palette.Hex(0x9A5F42));
            }
            _p.Line(-104, 28, -122, 40, 3.5f, _twig);
            _p.Line(100, 24, 124, 28, 3.5f, _twig);
            _p.Line(84, 4, 108, -4, 3, _twig);
        }

        /// <param name="crack">How far along the first step is.</param>
        public void Egg(float t, float crack) {
            _p.Oval(0, 78, 60, 76, Palette.Cream);
            _p.Oval(0, 60, 54, 54, Palette.Hex(0xFFE7C2));
            Color spot = Palette.Hex(0x9B7BD0);
            _p.Circle(-30, 104, 11, spot);
            _p.Circle(18, 124, 8, Palette.Hex(0xF58AA8));
            _p.Circle(34, 84, 12, spot);
            _p.Circle(-8, 74, 8, Palette.Hex(0x59C3B0));
            _p.Circle(-36, 58, 8, Palette.Hex(0xF58AA8));
            _p.Circle(12, 44, 10, spot);
            _p.Oval(-22, 126, 9, 14, Color.White, -0.5f);
            if (crack > 0.15f) _p.Line(-46, 88, -28, 78, 2.6f, Palette.Ink);
            if (crack > 0.35f) _p.Line(-28, 78, -14, 92, 2.6f, Palette.Ink);
            if (crack > 0.55f) _p.Line(-14, 92, 4, 76, 2.6f, Palette.Ink);
            if (crack > 0.75f) _p.Line(4, 76, 20, 94, 2.6f, Palette.Ink);
            if (crack > 0.9f) _p.Line(20, 94, 46, 84, 2.6f, Palette.Ink);
        }

        /// <summary>What came out, before anything else was done to it.</summary>
        public void Baby(Care first, float t) {
            Frame f = _p.F;
            Creature(first, null, t, first == Care.Rock ? Look.Dizzy : Look.Open);
            _p.F = f.Move(4, first == Care.Zap ? 164 : 146, 0.16f + MathF.Sin(t * 2.4f) * 0.05f, 1.15f);
            _p.Shape(_shell, 0, -8, Palette.Cream);
            _p.Circle(-8, 16, 5, Palette.Hex(0x9B7BD0));
            _p.Circle(10, 20, 4, Palette.Hex(0xF58AA8));
            _p.F = f;
        }
        /// <param name="second">What was done to it after it hatched.</param>
        public void Creature(Care first, Care? second, float t, Look look = Look.Open, float left = 0f, float right = 0f) {
            switch (first) {
                case Care.Warm: Dragon(second, t, second == Care.Rock ? Look.Dizzy : look, left, right, second == Care.Rock ? 34f : 0f); break;
                case Care.Water: Frog(second, t, look, left, right); break;
                case Care.Zap: Robot(second, t, look, left, right); break;
                default: Chicken(second, t, look, left, right); break;
            }
        }

        // Water puts its fire out, a zap makes it glow, and rocking it leaves it with a wobbly neck.
        private void Dragon(Care? trait, float t, Look look, float left = 0f, float right = 0f, float neck = 0f, Color? hue = null, bool dives = false) {
            Color skin = hue ?? trait switch { Care.Water => Palette.Hex(0x6FA8C9), Care.Zap => Palette.Hex(0xBDEB4A), Care.Rock => Palette.Hex(0xA77BE0), _ => Palette.Hex(0xF2704E) };
            Color dark = Color.Lerp(skin, Palette.Ink, 0.28f), belly = Color.Lerp(skin, Palette.Cream, 0.72f), wing = Color.Lerp(skin, Palette.Cream, 0.36f);
            float b = MathF.Sin(t * 2.2f) * 1.5f, flap = MathF.Sin(t * 3f) * 5f;

            if (trait == Care.Zap) Halo(0, 80, 104, skin);
            _p.Line(34, 16, 74, 10, 11, dark);
            _p.Line(74, 10, 96, 32, 7, dark);
            _p.Triangle(84, 34, 112, 40, 106, 66, dark, 3);
            for (int s = -1; s <= 1; s += 2) {
                _p.Triangle(s * 26, 76, s * 92, 112 + flap, s * 80, 52 + flap * 0.5f, wing, 5);
                _p.Triangle(s * 26, 62, s * 80, 52 + flap * 0.5f, s * 56, 36, wing, 5);
                _p.Line(s * 28, 72, s * 88, 110 + flap, 4, skin);
                _p.Oval(s * 24, 6, 22, 11, dark);
            }
            _p.Oval(0, 46 + b, 43, 44, skin);
            _p.Oval(0, 40 + b, 28, 35, belly);
            for (int i = 0; i < 3; i++) _p.Line(-17 + i * 1.5f, 24 + i * 15 + b, 17 - i * 1.5f, 24 + i * 15 + b, 1.6f, Color.Lerp(belly, skin, 0.5f));

            float sway = 0f;
            if (neck > 0f) {
                float high = 72;
                for (int i = 0; i < 6; i++) {
                    float next = MathF.Sin(t * 2.4f + (i + 1) * 0.9f) * (i + 1) * 3.2f;
                    _p.Line(sway, high, next, high + (neck + 34) / 6f, 21, skin);
                    sway = next;
                    high += (neck + 34) / 6f;
                }
            }
            Arms(skin, left, right);

            Frame f = _p.F;
            _p.F = f.Move(sway, neck + b);
            for (int s = -1; s <= 1; s += 2) {
                _p.Triangle(s * 14, 146, s * 34, 140, s * 40, 176, Palette.Cream, 3);
                _p.Triangle(s * 38, 122, s * 44, 104, s * 66, 124, dark, 3);
            }
            _p.Triangle(-9, 150, 9, 150, 0, 170, dark, 3);
            _p.Oval(0, 118, 46, 38, skin);
            _p.Oval(0, 103, 33, 20, belly);
            _p.Circle(-10, 110, 3, dark);
            _p.Circle(10, 110, 3, dark);
            _p.Arc(0, 106, MathF.PI * 1.2f, MathF.PI * 1.8f, 14, 2, Palette.Ink);
            Eyes(130, 21, 7.5f, look, t);
            if (dives) Snorkel(0, 130);
            if (trait == Care.Water) {
                Puffs(-34, 104, 3, t, 46, 7, Color.White, -40);
                Puffs(34, 104, 3, t + 0.4f, 46, 7, Color.White, 40);
            }
            _p.F = f;
        }

        // Warm makes it a prince, a zap makes it a genius, and rocking it puts springs in its legs.
        private void Frog(Care? trait, float t, Look look, float left = 0f, float right = 0f, Color? hue = null, bool wild = false) {
            Color skin = hue ?? (trait == Care.Zap ? Palette.Hex(0x52C39B) : Palette.Hex(0x74C94C));
            Color dark = Color.Lerp(skin, Palette.Ink, 0.28f), belly = Color.Lerp(skin, Palette.Cream, 0.72f);
            float b = MathF.Sin(t * 2.6f) * 1.6f;
            Frame f = _p.F;
            if (trait == Care.Rock) {
                float up = 14 + 20 * MathF.Abs(MathF.Sin(t * 4f));
                for (int s = -1; s <= 1; s += 2) {
                    for (int i = 0; i < 4; i++) _p.Line(s * 30 + (i % 2 == 0 ? -10 : 10), 6 + up * i / 4f, s * 30 + (i % 2 == 0 ? 10 : -10), 6 + up * (i + 1) / 4f, 3, Palette.Hex(0x9A8FC8));
                    _p.Oval(s * 32, 3, 20, 6, dark);
                }
                _p.F = f.Move(0, up);
            } else {
                for (int s = -1; s <= 1; s += 2) _p.Oval(s * 54, 4, 21, 7, dark);
            }
            for (int s = -1; s <= 1; s += 2) _p.Oval(s * 42, 17, 24, 16, dark);
            _p.Oval(0, 44 + b, 46, 42, skin);
            _p.Oval(0, 37 + b, 32, 31, belly);
            Arms(skin, left, right);
            for (int s = -1; s <= 1; s += 2) _p.Circle(s * 32, 128 + b, 20, skin);
            _p.Oval(0, 98 + b, 58, 37, skin);
            _p.Oval(0, 84 + b, 40, 18, belly);
            for (int s = -1; s <= 1; s += 2) {
                _p.Circle(s * 32, 130 + b, 14, Palette.Cream);
                _p.Circle(s * 44, 98 + b, 7, Palette.Hex(0xF59AA0));
            }
            Eyes(130 + b, 32, 8.5f, look, t);
            _p.Arc(0, 122 + b, MathF.PI * 1.25f, MathF.PI * 1.75f, 32, 2.4f, Palette.Ink);

            if (trait == Care.Warm) Crown(0, 142 + b, 1f);
            if (trait == Care.Zap) {
                Color hair = Palette.Hex(0xF1EDF7);
                float big = wild ? 1.5f : 1f;
                for (int i = 0; i < 9; i++) {
                    float a = 0.15f + i * (MathF.PI - 0.3f) / 8f, r = (32 + i % 2 * 9) * big + MathF.Sin(t * 5f + i) * 2f;
                    float x = MathF.Cos(a), y = MathF.Sin(a);
                    _p.Triangle(x * 24 - y * 9, 138 + y * 10 + x * 9, x * 24 + y * 9, 138 + y * 10 - x * 9, x * (24 + r), 138 + y * (10 + r), hair, 4);
                }
                for (int s = -1; s <= 1; s += 2) _p.Hoop(s * 32, 130 + b, 19, 3.5f, Palette.Ink);
                _p.Line(-13, 130 + b, 13, 130 + b, 1.8f, Palette.Ink);
            }
            _p.F = f;
        }

        // Warm makes it red hot, water makes it rusty, and rocking it shakes its parts loose.
        private void Robot(Care? trait, float t, Look look, float left = 0f, float right = 0f, bool pot = false) {
            Color metal = trait switch { Care.Warm => Palette.Hex(0xE59A86), Care.Water => Palette.Hex(0xB9977F), Care.Rock => Palette.Hex(0xA3B6E6), _ => Palette.Hex(0xB4C6D4) };
            Color dark = Color.Lerp(metal, Palette.Ink, 0.4f), light = trait == Care.Warm ? Palette.LavaHot : Palette.Hex(0xB9F56A);
            float apart = trait == Care.Rock ? 7 + 4 * MathF.Sin(t * 3f) : 0f, wobble = trait == Care.Rock ? MathF.Sin(t * 5f) * 0.1f : 0f;

            for (int s = -1; s <= 1; s += 2) {
                _p.Box(s * 22, 20, 12, 20, dark);
                _p.Box(s * 24, 7 - (s < 0 ? 0f : apart * 0.3f), 34, 14, dark, 6);
            }
            _p.Box(0, 92 + apart * 0.5f, 22, 16, dark);
            Arms(dark, left, right, 7f, apart);
            _p.Box(0, 56, 84, 62, metal, 13);
            if (!pot) {
                _p.Box(0, 56, 50, 32, dark, 8);
                if (trait == Care.Warm) {
                    for (int i = 0; i < 3; i++) _p.Line(-17, 46 + i * 10, 17, 46 + i * 10, 2.6f, Color.Lerp(Palette.Lava, Palette.LavaHot, 0.5f + 0.5f * MathF.Sin(t * 5f + i)));
                } else {
                    _p.Circle(-11, 56, 7, light);
                    _p.Circle(11, 56, 7, Palette.Red);
                }
            }
            for (int s = -1; s <= 1; s += 2) _p.Circle(s * 34, 78, 3, dark);

            Frame f = _p.F;
            _p.F = f.Move(wobble * 60, apart * 1.6f, wobble);
            if (!pot) {
                _p.Line(0, 148, trait == Care.Water ? 14 : 0, 168, 3, dark);
                _p.Circle(trait == Care.Water ? 16 : 0, trait == Care.Water ? 166 : 172, 8, trait == Care.Warm ? Palette.LavaHot : Palette.Red);
            }
            _p.Box(0, 122, 112, 20, dark, 5);
            _p.Box(0, 122, 92, 56, metal, 15);
            _p.Box(0, 122, 74, 38, Palette.Ink, 10);
            if (!_p.IsFlat) {
                for (int s = -1; s <= 1; s += 2) {
                    if (look == Look.Dizzy) {
                        _p.Line(s * 18 - 6, 119, s * 18 + 6, 131, 2.4f, light);
                        _p.Line(s * 18 - 6, 131, s * 18 + 6, 119, 2.4f, light);
                    } else if (look == Look.Happy || t % 3.7f > 3.58f) {
                        _p.Arc(s * 18, 121, 0.3f, MathF.PI - 0.3f, 8, 2.4f, light);
                    } else {
                        _p.Circle(s * 18, 126, 8, light);
                    }
                }
                _p.Arc(0, 116, MathF.PI * 1.15f, MathF.PI * 1.85f, 8, 2, light);
            }
            if (trait == Care.Water) {
                Color rust = Palette.Hex(0xB5592F);
                _p.Oval(-33, 143, 13, 7, rust);
                _p.Oval(38, 106, 8, 12, rust);
                _p.F = f;
                _p.Oval(-32, 34, 12, 9, rust);
                _p.Oval(34, 68, 9, 13, rust);
                _p.Circle(-35, 60, 4, rust);
            }
            if (trait == Care.Rock) {
                // A couple of screws that should be somewhere.
                _p.F = f;
                for (int i = 0; i < 2; i++) {
                    float a = t * 2f + i * MathF.PI;
                    _p.Circle(MathF.Cos(a) * 74, 92 + MathF.Sin(a) * 18, 5, dark);
                }
            }
            if (trait == Care.Warm) Puffs(0, 176, 3, t, 40, 7, Palette.Hex(0xFFE3D0));
            _p.F = f;
        }

        // Warm sets it on fire, water teaches it to swim, and a zap makes it all fluffy.
        private void Chicken(Care? trait, float t, Look look, float left = 0f, float right = 0f) {
            Color skin = trait switch { Care.Warm => Palette.Hex(0xFFA62B), _ => Palette.Hex(0xFFF9EC) };
            Color shade = trait switch { Care.Warm => Palette.Hex(0xF2603A), Care.Zap => Palette.Hex(0xFFE9B0), _ => Palette.Hex(0xE3D6CF) };
            float b = MathF.Sin(t * 2.4f) * 1.6f;
            Frame f = _p.F;

            for (int s = -1; s <= 1; s += 2) {
                _p.Line(s * 18, 22, s * 18, 4, 3.5f, Palette.Lava);
                _p.Line(s * 18 - 11, 2, s * 18 + 11, 2, 3.5f, Palette.Lava);
            }
            if (trait == Care.Warm) {
                for (int i = 0; i < 3; i++) {
                    _p.F = f.Move(40 + i * 7, 54 + i * 2, 0.35f + i * 0.4f, 0.66f - i * 0.08f);
                    _art.Flame(t + i);
                }
                _p.F = f;
            } else {
                for (int i = 0; i < 3; i++) _p.Oval(52 + i * 5, 84 - i * 15, 22, 9, i == 1 ? skin : shade, 0.8f - i * 0.35f);
            }
            if (trait == Care.Zap) {
                Fluff(0, 58, 56, 13, t, shade);
                Fluff(0, 58, 46, 11, t, skin);
                Fluff(0, 122, 38, 10, t, shade);
            }
            _p.Oval(0, 56 + b, 52, 47, skin);
            _p.Oval(0, 44 + b, 36, 28, shade);
            _p.Oval(0, 52 + b, 36, 28, skin);
            Arms(shade, left, right, 13f);

            if (trait == Care.Warm) {
                for (int i = -1; i <= 1; i++) {
                    _p.F = f.Move(i * 14, 142 + b - MathF.Abs(i) * 6, i * 0.4f, 0.5f);
                    _art.Flame(t * 1.2f + i);
                }
                _p.F = f;
            } else if (trait != Care.Water) {
                _p.Circle(-14, 150 + b, 10, Palette.Red);
                _p.Circle(1, 156 + b, 12, Palette.Red);
                _p.Circle(15, 149 + b, 9, Palette.Red);
            }
            _p.Circle(0, 120 + b, 35, skin);
            if (trait == Care.Water) {
                // A cap and goggles.
                _p.Arc(0, 124 + b, 0.1f, MathF.PI - 0.1f, 22, 15, Palette.Hex(0x3BA7D8));
                _p.Box(0, 136 + b, 72, 9, Palette.Hex(0x3BA7D8), 4);
                _p.Oval(0, 153 + b, 14, 5, Palette.Cream);
            }
            _p.Circle(-5, 96 + b, 6, Palette.Red);
            _p.Circle(5, 96 + b, 6, Palette.Red);
            _p.Triangle(-11, 114 + b, 11, 114 + b, 0, 99 + b, Palette.Lava, 3);
            _p.Circle(-25, 110 + b, 5, Palette.Hex(0xF9B0A8));
            _p.Circle(25, 110 + b, 5, Palette.Hex(0xF9B0A8));
            Eyes(125 + b, 15, 6.5f, look, t);
            if (trait == Care.Water && look != Look.Dizzy) {
                for (int s = -1; s <= 1; s += 2) _p.Hoop(s * 15, 125 + b, 13, 3.5f, Palette.Hex(0xF08A3C));
            }
            if (look == Look.Dizzy) {
                for (int i = 0; i < 3; i++) {
                    float a = t * 3f + i * MathF.Tau / 3f;
                    Star(MathF.Cos(a) * 50, 158 + MathF.Sin(a) * 9, 8, Palette.LavaHot);
                }
            }
        }

        /// <summary>Where a hand is. 0 is down and 1 is all the way up.</summary>
        /// <param name="side">-1 for the one on the left.</param>
        private static Vector2 Hand(int side, float up) => new(side * (58 + 8 * MathF.Sin(up * MathF.PI)), 40 + 66 * up);
        private void Arms(Color c, float left, float right, float r = 9f, float apart = 0f) {
            for (int s = -1; s <= 1; s += 2) {
                Vector2 hand = Hand(s, s < 0 ? left : right);
                _p.Line(s * (36 + apart), 64, hand.X + s * apart, hand.Y, r, c);
                _p.Circle(hand.X + s * apart, hand.Y, r * 1.25f, c);
            }
        }
        private void Eyes(float y, float apart, float r, Look look, float t) {
            for (int s = -1; s <= 1; s += 2) {
                float x = s * apart;
                switch (look) {
                    case Look.Dizzy:
                        _p.Circle(x, y, r * 1.6f, Palette.Cream);
                        if (_p.IsFlat) break;
                        float a = t * 4f * s;
                        _p.Arc(x, y, a, a + 4.4f, r * 1.05f, 1.6f, Palette.Ink);
                        _p.Arc(x, y, a + 3.4f, a + 7.6f, r * 0.5f, 1.6f, Palette.Ink);
                        break;
                    case Look.Happy:
                        if (!_p.IsFlat) _p.Arc(x, y - r * 0.4f, 0.3f, MathF.PI - 0.3f, r, 2.2f, Palette.Ink);
                        break;
                    case Look.Asleep:
                        if (!_p.IsFlat) _p.Arc(x, y + r * 0.4f, MathF.PI + 0.3f, MathF.Tau - 0.3f, r, 2.2f, Palette.Ink);
                        break;
                    default:
                        if (_p.IsFlat) break;
                        if (t % 3.7f > 3.58f) _p.Line(x - r, y, x + r, y, 2, Palette.Ink);
                        else _p.Eye(x, y, r);
                        break;
                }
            }
        }

        private void Crown(float x, float y, float size) {
            Color gold = Palette.Hex(0xFFD23F);
            _p.Box(x, y + 5 * size, 44 * size, 14 * size, gold, 2);
            for (int i = -1; i <= 1; i++) {
                _p.Triangle(x + (i * 15 - 8) * size, y + 9 * size, x + (i * 15 + 8) * size, y + 9 * size, x + i * 17 * size, y + 30 * size, gold, 1);
                _p.Circle(x + i * 17 * size, y + 31 * size, 4 * size, i == 0 ? Palette.Red : gold);
            }
        }
        private void Halo(float x, float y, float r, Color c) {
            if (_p.IsFlat) return;
            _p.Circle(x, y, r * 1.25f, new Color(c, 0.16f));
            _p.Circle(x, y, r, new Color(c, 0.2f));
        }
        private void Fluff(float x, float y, float r, int count, float t, Color c) {
            for (int i = 0; i < count; i++) {
                float a = i * MathF.Tau / count + 0.2f;
                _p.Circle(x + MathF.Cos(a) * r, y + MathF.Sin(a) * r * 0.86f, r * 0.34f + MathF.Sin(t * 3f + i * 1.7f) * 1.5f, c);
            }
        }
        /// <summary>Small clouds that keep going up. They're too thin to be part of a shadow.</summary>
        private void Puffs(float x, float y, int count, float t, float rise, float size, Color c, float drift = 0f) {
            if (_p.IsFlat) return;
            for (int i = 0; i < count; i++) {
                float k = (t * 0.7f + i / (float)count) % 1f;
                _p.Circle(x + drift * k + MathF.Sin(k * 7f + i) * 5f, y + k * rise, size * (0.5f + k), new Color(c, 0.75f * MathF.Min(1f, (1f - k) * 2f)));
            }
        }
        private void Star(float x, float y, float r, Color c) {
            if (_p.IsFlat) _p.Circle(x, y, r * 0.8f, c);
            else _p.Sb.FillStar(_p.F.At(x, y), 5, r * _p.F.Scale, r * 0.5f * _p.F.Scale, c, 1f);
        }
        /// <summary>Text around a point. It turns with whatever it's on.</summary>
        private void Text(string text, float x, float y, float size, Color c) {
            if (_p.IsFlat) return;
            Vector2 half = _font.MeasureString(text, size) * 0.5f;
            Frame f = _p.F;
            Vector2 at = f.At(x, y);
            var (sin, cos) = MathF.SinCos(f.Rotation);
            half *= f.Scale;
            at -= new Vector2(half.X * cos - half.Y * sin, half.X * sin + half.Y * cos);
            _p.Sb.DrawString(_font, text, at, size * f.Scale, new Color(c, c.A / 255f * MathF.Min(1f, _p.Alpha)), f.Rotation);
        }

        /// <summary>The cloud, with what it still has hanging under it.</summary>
        public void Cloud(float t, float dark, bool rain, bool bolt) {
            Frame f = _p.F;
            if (rain) {
                for (int i = 0; i < 2; i++) _art.Drop(-46 + i * 26, -62 - i * 9 + MathF.Sin(t * 3f + i * 2f) * 3f, 8);
            }
            if (bolt) {
                _p.F = f.Move(34, -58, MathF.Sin(t * 2f) * 0.08f, 0.62f);
                _art.Bolt();
                _p.F = f;
            }
            _art.Cloud(dark);
        }

        /// <summary>What was done, as a small picture that fits in a circle with a radius of 50.</summary>
        public void Icon(Care care) {
            Frame f = _p.F;
            switch (care) {
                case Care.Warm:
                    _p.F = f.Move(0, -34, 0, 0.8f);
                    _art.Flame(0f);
                    break;
                case Care.Water:
                    _art.Drop(0, -10, 20);
                    _p.Circle(-7, -8, 5, Palette.WaterLight);
                    break;
                case Care.Zap:
                    _p.F = f.Move(0, 0, 0, 0.62f);
                    _art.Bolt();
                    break;
                default:
                    _p.F = f.Move(0, -8, -0.3f, 0.34f);
                    Egg(0f, 0f);
                    NestFront();
                    break;
            }
            _p.F = f;
        }

        /// <summary>The level as a planet, for the map.</summary>
        public void Planet(float t, float radius) {
            Frame f = _p.F;
            _p.F = f.Move(0, -radius * 0.66f, MathF.Sin(t * 1.3f) * 0.05f, radius / 92f);
            NestBack();
            Egg(t, 0.8f);
            NestFront();
            _p.F = f;
        }

        private static readonly Color _twig = Palette.Hex(0xC98A58);

        private readonly Pen _p;
        private readonly Sprites _art;
        private readonly ShapeFont _font;
        private readonly ShapePath _bowl, _shell;
    }
}
