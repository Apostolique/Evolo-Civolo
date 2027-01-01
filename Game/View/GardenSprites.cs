using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>Everyone who lives in the garden, and the garden itself in every season.</summary>
    public class GardenSprites {
        public GardenSprites(Pen pen, Sprites art) {
            _p = pen;
            _art = art;
        }

        public static readonly Color[] Skies = [Palette.Hex(0xF9CFDD), Palette.Hex(0x63CBF2), Palette.Hex(0xF9BE74), Palette.Hex(0x8EA3DC)];
        public static readonly Color[] Hills = [Palette.Hex(0xA9DE88), Palette.Hex(0x3FA9D6), Palette.Hex(0xE08A4A), Palette.Hex(0xBFCDF0)];
        public static readonly Color[] Grounds = [Palette.Hex(0x7CC75E), Palette.Hex(0xF2D08A), Palette.Hex(0xB9653A), Palette.Hex(0xF3F7FF)];
        public static readonly Color[] Lows = [Palette.Hex(0x5FAE4C), Palette.Hex(0xDDB56C), Palette.Hex(0x98502F), Palette.Hex(0xD5E0F8)];
        private static readonly Color Fur = Palette.Hex(0xC4602D), FurLight = Palette.Hex(0xF3C99B), Bark = Palette.Hex(0x7A4A3A), Snow = Palette.Hex(0xFBFDFF), SnowDark = Palette.Hex(0xC9D8F2), Carrot = Palette.Hex(0xFF8A2B);

        /// <summary>It stands 210 tall.</summary>
        /// <param name="melt">From 0 to 1, until there's only a puddle.</param>
        /// <param name="mood">-1 when it's sad, 1 when it's happy.</param>
        public void Snowman(float t, float melt = 0f, int mood = 1, bool nose = true, bool shades = false, bool arms = true) {
            float k = 1f - melt;
            if (melt > 0.01f) _p.Oval(0, 2, 40 + 62 * melt, 7 + 6 * melt, Palette.WaterLight);
            if (melt < 0.95f) {
                float wide = 1f + melt * 0.35f;
                if (arms) for (int i = -1; i <= 1; i += 2) {
                    float up = mood > 0 ? 142 + 7 * MathF.Sin(t * 3f + i) : 84;
                    _p.Line(i * 26 * wide, 112 * k, i * 74, up * k, 4.5f, Bark);
                    _p.Line(i * 60, (up - 8) * k, i * 72, (up - 24) * k, 3.5f, Bark);
                }
                _p.Oval(0, 42 * k, 48 * wide, 46 * k + 2, Snow);
                _p.Oval(0, 108 * k, 36 * wide, 35 * k + 2, Snow);
                if (!_p.IsFlat) {
                    _p.Arc(0, 42 * k, -1.1f, 0.5f, 40 * k, 3, SnowDark);
                    for (int i = 0; i < 2; i++) _p.Circle(0, (54 - i * 24) * k, 4.5f, Palette.Ink);
                }
            }
            float head = 162 * k + 6 * melt;
            if (melt < 0.95f) {
                _p.Circle(0, head, 29, Snow);
                _p.Box(0, head - 29, 54, 13, Palette.Red, 6);
                _p.Line(18, head - 31, 23, head - 60 * k - 4, 7, Palette.Red);
                if (!_p.IsFlat && shades) {
                    Frame f = _p.F;
                    _p.F = f.Move(0, head + 7, 0f, 0.72f);
                    _art.Shades(t * 0.4f % 3f);
                    _p.F = f;
                } else if (!_p.IsFlat) {
                    for (int i = -1; i <= 1; i += 2) {
                        _p.Circle(i * 10, head + 8, 4, Palette.Ink);
                        if (mood < 0) _p.Line(i * 15, head + 15, i * 6, head + 19, 2.2f, Palette.Ink);
                    }
                }
                if (!_p.IsFlat) {
                    if (mood > 0) _p.Arc(0, head - 7, MathF.PI * 1.1f, MathF.PI * 1.9f, 10, 2.4f, Palette.Ink);
                    else _p.Arc(0, head - 18, MathF.PI * 0.15f, MathF.PI * 0.85f, 8, 2.4f, Palette.Ink);
                }
                if (nose) _p.Triangle(-2, head + 3, -2, head - 5, 28, head - 3, Carrot, 2);
            } else {
                _p.Triangle(26, 10, 26, 2, 58, 7, Carrot, 2);
                head = -14;
            }
            _p.Box(0, head + 24, 66, 8, Palette.Ink, 4);
            _p.Box(0, head + 41, 42, 34, Palette.Ink, 5);
            if (!_p.IsFlat) _p.Box(0, head + 31, 42, 8, Palette.Red);
        }

        public void Bunny(float t, bool isCold, bool hasCarrot) {
            Color fur = isCold ? Palette.Hex(0xBBD9F2) : Palette.Hex(0xEFE3D6), pink = Palette.Hex(0xF2A9B8);
            float shake = isCold ? MathF.Sin(t * 50f) * 1.6f : 0f, twitch = MathF.Sin(t * 2.3f) > 0.9f ? 0.2f : 0f;
            _p.Circle(-34, 22, 13, Color.White);
            _p.Oval(0, 30, 34, 32, fur);
            for (int i = -1; i <= 1; i += 2) {
                _p.Oval(12 + i * 13 + shake, 116, 9, 32, fur, i * (isCold ? -0.9f : -0.12f - twitch));
                if (!_p.IsFlat) _p.Oval(12 + i * 13 + shake, 116, 4, 22, pink, i * (isCold ? -0.9f : -0.12f - twitch));
                _p.Oval(8 + i * 18, 5, 16, 8, fur);
            }
            _p.Circle(12 + shake, 72, 27, fur);
            if (!_p.IsFlat) {
                for (int i = -1; i <= 1; i += 2) _p.Eye(15 + i * 11 + shake, 78, 4.2f);
                _p.Circle(16 + shake, 68, 3.6f, pink);
                _p.Box(16 + shake, 58, 9, 9, Color.White, 2);
            }
            if (!hasCarrot) return;
            _p.Triangle(34, 50, 30, 38, 78, 34, Carrot, 4);
            for (int i = -1; i <= 1; i++) _p.Line(32, 44, 18, 46 + i * 9, 3, Palette.Leaf);
            _p.Circle(32, 44, 8, fur);
        }

        /// <param name="anger">From 0 to 1.</param>
        public void Squirrel(float t, float anger, bool hugs) {
            float wag = MathF.Sin(t * (2f + anger * 9f)) * 0.08f, shake = anger > 0.5f ? MathF.Sin(t * 55f) * 1.5f : 0f;
            _p.Oval(-36, 50, 25, 46, Fur, 0.2f + wag);
            _p.Circle(-40, 94, 24, Fur);
            if (!_p.IsFlat) _p.Arc(-38, 88, -0.4f, 3.4f, 12, 4, Palette.Hex(0x9A4820));
            _p.Oval(0, 34, 27, 34, Fur);
            if (!_p.IsFlat) _p.Oval(8, 32, 16, 24, FurLight);
            for (int i = -1; i <= 1; i += 2) {
                _p.Oval(6 + i * 15, 5, 15, 7, Fur);
                _p.Triangle(i * 9 + 8 - 6 + shake, 96, i * 9 + 8 + 6 + shake, 96, i * 14 + 8 + shake, 116, Fur, 3);
            }
            _p.Circle(8 + shake, 80, 25, Fur);
            if (!_p.IsFlat) {
                _p.Oval(14 + shake, 72, 15, 11, FurLight);
                for (int i = -1; i <= 1; i += 2) {
                    _p.Eye(12 + i * 10 + shake, 85, 4.4f);
                    if (anger > 0.3f) _p.Line(12 + i * 15 + shake, 98, 12 + i * 5 + shake, 92, 2.8f, Palette.Ink);
                }
                _p.Circle(16 + shake, 77, 3.4f, Palette.Ink);
                _p.Box(16 + shake, 66, 8, 8, Color.White, 2);
            }
            Frame f = _p.F;
            if (hugs) {
                _p.F = f.Move(24, 24);
                Acorn();
                _p.F = f;
            }
            for (int i = 0; i < 2; i++) _p.Line(6 + i * 6, 46, 30, (hugs ? 42 : 50) - i * 12 + (hugs ? 0f : anger * 18f * MathF.Sin(t * 13f + i * 2f)), 6, Fur);
        }
        /// <summary>It's 52 tall.</summary>
        public void Acorn() {
            Color nut = Palette.Hex(0xE0A050), cap = Palette.Hex(0x7A4A3A);
            _p.Oval(0, 20, 18, 21, nut);
            _p.Triangle(-7, 4, 7, 4, 0, -5, nut, 2);
            if (!_p.IsFlat) _p.Oval(-7, 20, 4, 10, Palette.Hex(0xF5C884));
            _p.Oval(0, 35, 23, 11, cap);
            _p.Line(0, 42, 4, 54, 3.5f, cap);
        }

        /// <summary>A bear in a pile of snow.</summary>
        public void Den(float t) {
            _p.Oval(0, 40, 100, 66, Palette.Hex(0xE2EAFA));
            _p.Oval(8, 32, 74, 50, Palette.Hex(0x4B4570));
            if (_p.IsFlat) return;
            float breathe = MathF.Sin(t * 1.5f) * 3f;
            _p.Oval(12, 26, 62, 40 + breathe, BearFur);
            Frame f = _p.F;
            _p.F = f.Move(-4, 32 + breathe);
            BearHead(t, true, 0);
            _p.F = f.Move(0, 0);
            _p.Box(0, -14, 212, 30, Grounds[3], 12);
            _p.F = f;
        }
        private void BearHead(float t, bool sleeps, int mood) {
            for (int i = -1; i <= 1; i += 2) {
                _p.Circle(i * 27, 28, 13, BearFur);
                if (!_p.IsFlat) _p.Circle(i * 27, 28, 7, FurLight);
            }
            _p.Oval(0, 4, 40, 35, BearFur);
            if (_p.IsFlat) return;
            _p.Oval(0, -8, 21, 16, FurLight);
            _p.Oval(0, 0, 8, 6, Palette.Ink);
            for (int i = -1; i <= 1; i += 2) {
                if (sleeps) _p.Arc(i * 17, 12, MathF.PI * 1.1f, MathF.PI * 1.9f, 7, 2.2f, Palette.Ink);
                else {
                    _p.Eye(i * 17, 13, 4.6f);
                    if (mood < 0) _p.Line(i * 26, 27, i * 10, 20, 3, Palette.Ink);
                }
            }
            if (mood < 0) _p.Oval(0, -15, 9, 7, Palette.Hex(0x7A2B3A));
            else _p.Arc(0, -9, MathF.PI * 1.15f, MathF.PI * 1.85f, 8, 2, Palette.Ink);
        }
        /// <summary>It stands up, 200 tall.</summary>
        public void Bear(float t, int mood, bool hasAcorn) {
            float up = mood < 0 ? 168 + 8 * MathF.Sin(t * 14f) : 78;
            for (int i = -1; i <= 1; i += 2) {
                _p.Oval(i * 30, 12, 26, 15, BearFur);
                _p.Line(i * 42, 106, i * (mood < 0 ? 86 : 20), up, 15, BearFur);
            }
            _p.Oval(0, 74, 62, 70, BearFur);
            if (!_p.IsFlat) _p.Oval(0, 66, 38, 46, FurLight);
            Frame f = _p.F;
            _p.F = f.Move(0, 158, mood < 0 ? 0f : MathF.Sin(t * 9f) * 0.05f);
            BearHead(t, false, mood);
            _p.F = f;
            if (!hasAcorn) return;
            _p.F = f.Move(0, 84);
            Acorn();
            _p.F = f;
            for (int i = -1; i <= 1; i += 2) _p.Line(i * 50, 104, i * 20, 92, 14, BearFur);
        }

        /// <summary>Someone in the water, with a ring around them.</summary>
        /// <param name="cold">From 0 to 1.</param>
        public void Swimmer(float t, float cold, bool cheers) {
            Color skin = Color.Lerp(Palette.Skin, Palette.Hex(0x8FC4EC), cold);
            float shake = cold > 0.3f ? MathF.Sin(t * 52f) * 2f * cold : 0f;
            for (int i = -1; i <= 1; i += 2) {
                float x = cold > 0.3f ? i * 12 : cheers ? i * 46 : i * 42, y = cold > 0.3f ? 34 : cheers ? 92 + 8 * MathF.Sin(t * 8f + i) : 18;
                _p.Line(i * 22 + shake, 34, x + shake, y, 7, skin);
            }
            _p.Box(shake, 20, 46, 52, skin, 18);
            _p.Circle(shake, 68, 28, skin);
            _p.Arc(shake, 72, 0.1f, MathF.PI - 0.1f, 24, 7, Palette.Hex(0xE8507E));
            if (!_p.IsFlat) _art.Face(shake, 66, cold > 0.6f ? 1f : 0f);
            _p.Oval(0, 8, 50, 15, Palette.Hex(0xFFD23F));
            if (!_p.IsFlat) for (int i = -1; i <= 1; i++) _p.Oval(i * 30, 7 - (i == 0 ? 5 : 0), 9, 8, Palette.Red);
        }
        public void PoolBack() {
            _p.Oval(0, 52, 146, 22, Palette.Hex(0xF06C8A));
            _p.Oval(0, 50, 128, 15, Palette.Hex(0x2EA8D9));
        }
        public void PoolFront(float t) {
            _p.Box(0, 24, 284, 48, Palette.Hex(0xF06C8A), 20);
            for (int i = -2; i <= 2; i++) _p.Circle(i * 54, 24, 11, Palette.Hex(0xFFD23F));
            _p.Box(0, 47, 268, 10, Palette.WaterLight, 5);
            for (int i = -2; i <= 2; i++) _p.Oval(i * 52 + 6 * MathF.Sin(t * 2f + i), 52, 22, 5, Palette.WaterLight);
        }
        public void Ice(float size = 1f) {
            ReadOnlySpan<Vector3> cubes = [new(-20, 18, 0.1f), new(21, 18, -0.08f), new(1, 53, 0.2f)];
            foreach (Vector3 c in cubes) {
                _p.Box(c.X * size, c.Y * size, 37 * size, 35 * size, Palette.Hex(0xA9E3F7), 7, c.Z);
                if (_p.IsFlat) continue;
                _p.Box((c.X - 2) * size, (c.Y + 2) * size, 25 * size, 23 * size, Palette.Hex(0xE4F8FF), 5, c.Z);
            }
        }

        /// <param name="season">0 for the spring, and so on.</param>
        /// <param name="grow">0.5 when it just came up, and 1 when it's big.</param>
        public void Tree(float t, int season, float grow) {
            if (grow < 0.02f) return;
            Frame f = _p.F;
            if (grow < 0.75f && season == 0) {
                float s = MathF.Min(1f, grow * 2f);
                _p.Line(0, 0, 0, 44 * s, 4.5f, Palette.LeafDark);
                for (int i = -1; i <= 1; i += 2) _p.Oval(i * 17 * s, 46 * s, 18 * s, 9 * s, Palette.Leaf, i * 0.45f);
                return;
            }
            // It's only a stick for the rest of the year, until the spring gets some sun.
            float big = MathHelper.Clamp((grow - 0.5f) * 2f, 0f, 1.2f);
            if (big < 0.05f) {
                _p.Line(0, 0, 0, 40, 4.5f, Bark);
                if (season != 3) for (int i = -1; i <= 1; i += 2) _p.Oval(i * 13, 42, 13, 7, season == 2 ? Palette.Hex(0xE8503C) : Palette.Leaf, i * 0.45f);
                return;
            }
            if (season == 0) big *= 0.62f;
            _p.F = f.Move(0, 0, MathF.Sin(t * 1.1f + season) * 0.012f, big);
            _p.Box(0, 92, 36, 190, Bark, 8);
            _p.Line(0, 140, 62, 214, 10, Bark);
            _p.Line(0, 120, -48, 186, 9, Bark);
            if (season == 3) {
                _p.Line(0, 170, 8, 268, 10, Bark);
                _p.Line(34, 182, 80, 184, 6, Bark);
                _p.Line(4, 220, -28, 262, 6, Bark);
                _p.Line(6, 236, 42, 276, 6, Bark);
                _p.Line(40, 196, 64, 219, 5, Snow);
                _p.Line(-20, 156, -48, 194, 5, Snow);
            } else {
                Color leaf = season switch { 0 => Palette.Hex(0xF59AB8), 1 => Palette.Hex(0x2F9E5B), _ => Palette.Hex(0xE8503C) };
                Color light = season switch { 0 => Palette.Hex(0xFBC4D4), 1 => Palette.Hex(0x4FBF6F), _ => Palette.Hex(0xF98A3C) };
                _p.Circle(-42, 222, 54, leaf);
                _p.Circle(34, 218, 62, leaf);
                _p.Circle(104, 218, 50, leaf);
                _p.Circle(26, 278, 64, leaf);
                if (!_p.IsFlat) {
                    _p.Circle(-36, 234, 30, light);
                    _p.Circle(28, 292, 38, light);
                    _p.Circle(96, 230, 27, light);
                }
            }
            _p.F = f;
        }
        public void Tulip(float t, float x, int color, bool isCold) {
            Color c = isCold ? Palette.Hex(0x9CC4E8) : color switch { 0 => Palette.Red, 1 => Palette.Hex(0xFFD23F), _ => Palette.Hex(0x9A5FD0) };
            Color stem = isCold ? Palette.Hex(0x6FA3B8) : Palette.LeafDark;
            float lean = isCold ? 20f : MathF.Sin(t * 1.6f + x) * 4f, h = isCold ? 32f : 52f;
            _p.Line(x, 0, x + lean, h, 4, stem);
            _p.Oval(x + 10, 16, 6, 17, stem, -0.5f);
            _p.Oval(x + lean, h + 10, 13, 15, c);
            for (int i = -1; i <= 1; i++) _p.Triangle(x + lean + i * 8 - 5, h + 14, x + lean + i * 8 + 5, h + 14, x + lean + i * 9, h + 29, c, 2);
        }
        public void Corn(float t, float x, bool popped) {
            Color leaf = Palette.Hex(0x9AA83C);
            float lean = MathF.Sin(t * 1.2f + x) * 5f;
            _p.Line(x, 0, x + lean, 172, 6, leaf);
            for (int i = 0; i < 4; i++) _p.Line(x + lean * i / 4f, 30 + i * 34, x + (i % 2 == 0 ? 38 : -38) + lean, 62 + i * 34, 6, leaf);
            _p.Oval(x + 13, 108, 14, 31, popped ? Palette.Cream : Palette.Hex(0xFFD23F), -0.15f);
            _p.Triangle(x + 4, 82, x + 26, 84, x + 26, 112, leaf, 3);
            for (int i = -1; i <= 1; i++) _p.Line(x + lean, 170, x + lean + i * 15, 196 - MathF.Abs(i) * 6, 3.5f, Palette.Hex(0xE8C05A));
        }
        public void Crow(float t) {
            float bob = MathF.Abs(MathF.Sin(t * 4f)) * 3f;
            for (int i = -1; i <= 1; i += 2) _p.Line(i * 5, 0, i * 5, 12, 2, Carrot);
            _p.Triangle(-16, 20, -12, 30, -42, 14, Palette.Ink, 3);
            _p.Oval(-2, 24, 22, 15, Palette.Ink, 0.3f);
            _p.Circle(15, 38 + bob, 13, Palette.Ink);
            _p.Triangle(24, 42 + bob, 24, 33 + bob, 44, 35 + bob, Carrot, 2);
            if (!_p.IsFlat) _p.Circle(18, 41 + bob, 4, Palette.Cream);
        }

        public static int SeasonOf(Carry move) => move switch {
            Carry.AcornSpring or Carry.RainSpring or Carry.SunSpring or Carry.IceSpring or Carry.ManSpring => 0,
            Carry.RainSummer or Carry.SunSummer or Carry.IceSummer or Carry.ManSummer => 1,
            Carry.SunAutumn or Carry.ManAutumn => 2,
            _ => 3,
        };
        /// <summary>What was carried, and the color behind it says where.</summary>
        public void Icon(Carry move) {
            Frame f = _p.F;
            switch (move) {
                case Carry.AcornSpring or Carry.AcornWinter:
                    _p.F = f.Move(0, -32, 0, 1.35f);
                    Acorn();
                    break;
                case Carry.RainSpring or Carry.RainSummer or Carry.RainWinter:
                    _p.F = f.Move(0, 8, 0, 0.42f);
                    _art.Cloud(0.8f);
                    _p.F = f;
                    for (int i = -1; i <= 1; i++) _art.Drop(i * 19, -27 - (i == 0 ? 7 : 0), 6);
                    break;
                case Carry.SunSpring or Carry.SunSummer or Carry.SunAutumn or Carry.SunWinter:
                    _p.F = f.Move(0, 0, 0, 0.4f);
                    _art.Sun(0f, 0f, 0f);
                    break;
                case Carry.IceSpring or Carry.IceSummer:
                    _p.F = f.Move(0, -32, 0, 0.9f);
                    Ice();
                    break;
                default:
                    _p.F = f.Move(-2, -40, 0, 0.38f);
                    Snowman(0f);
                    break;
            }
            _p.F = f;
        }
        public void Icon(GardenEnding ending) {
            Frame f = _p.F;
            if (ending != GardenEnding.SummerBreak) _p.Circle(0, 0, 50, Skies[ending switch {
                GardenEnding.NosedOut or GardenEnding.Nuts or GardenEnding.ColdSnap => 0,
                GardenEnding.FallGuy or GardenEnding.PopCorn => 2,
                GardenEnding.SquirreledAway or GardenEnding.SnowedIn or GardenEnding.RudeAwakening or GardenEnding.HappyNewYear => 3,
                _ => 1,
            }]);
            void At(float x, float y, float size, Action draw, float turn = 0f) {
                _p.F = f.Move(x, y, turn, size);
                draw();
                _p.F = f;
            }
            switch (ending) {
                case GardenEnding.SummerBreak:
                    _p.Circle(0, 0, 50, Skies[1]);
                    At(24, 24, 0.2f, () => _art.Sun(0f, 0f, 0f));
                    At(-6, -38, 0.38f, () => Snowman(0f, shades: true));
                    At(26, -36, 0.5f, () => Ice());
                    break;
                case GardenEnding.Meltdown:
                    At(0, -20, 0.56f, () => Snowman(0f, 1f));
                    At(0, 24, 0.22f, () => _art.Sun(0f, 0f, 0f));
                    break;
                case GardenEnding.Slush: At(0, -34, 0.52f, () => Snowman(0f, 0.45f, -1)); break;
                case GardenEnding.OffSeason:
                    _p.Circle(0, 0, 50, Palette.Hex(0x53639A));
                    At(0, -40, 0.38f, () => Snowman(0f, 0f, -1));
                    break;
                case GardenEnding.NosedOut: At(-10, -42, 0.66f, () => Bunny(0f, false, true)); break;
                case GardenEnding.FallGuy:
                    At(0, -50, 0.38f, () => Snowman(0f, 0f, -1));
                    At(-3, 27, 0.5f, () => Crow(0f));
                    break;
                case GardenEnding.Nuts: At(6, -42, 0.74f, () => Squirrel(0f, 1f, false)); break;
                case GardenEnding.ColdFeet:
                    _p.Box(0, -2, 64, 78, Palette.Hex(0xA9E3F7), 8);
                    At(0, -30, 0.62f, () => Swimmer(0f, 1f, false));
                    break;
                case GardenEnding.SquirreledAway: At(0, -44, 0.48f, () => Bear(0f, 1, true)); break;
                case GardenEnding.RainedOff:
                    At(0, 18, 0.36f, () => _art.Cloud(0.8f));
                    At(0, -38, 0.45f, () => Swimmer(0f, 0f, false));
                    for (int i = -1; i <= 1; i += 2) _art.Drop(i * 32, -18, 6);
                    break;
                case GardenEnding.SnowedIn:
                    At(0, -74, 0.5f, () => Snowman(0f));
                    _p.Oval(0, -30, 44, 30, Snow);
                    break;
                case GardenEnding.PopCorn:
                    for (int i = 0; i < 6; i++) {
                        int k = i;
                        At(-26 + k % 3 * 26, -34 + k / 3 * 28, 1f, _art.Popcorn, k * 0.5f);
                    }
                    break;
                case GardenEnding.RudeAwakening: At(0, -46, 0.45f, () => Bear(0f, -1, false)); break;
                case GardenEnding.ColdSnap:
                    At(-14, -30, 0.9f, () => Tulip(0f, 0f, 0, true));
                    At(18, -32, 0.55f, () => Ice());
                    break;
                default:
                    for (int i = 0; i < 9; i++) {
                        float a = i * MathF.Tau / 9f;
                        _p.Line(MathF.Cos(a) * 14, MathF.Sin(a) * 14, MathF.Cos(a) * 36, MathF.Sin(a) * 36, 4, i % 3 == 0 ? Palette.LavaHot : i % 3 == 1 ? Palette.Hex(0xF06C8A) : Palette.Cream);
                    }
                    break;
            }
        }

        /// <summary>For the map: a small planet with every season at once.</summary>
        public void Planet(float t, float radius) {
            Frame f = _p.F;
            _p.Circle(0, 0, radius, Grounds[1]);
            if (!_p.IsFlat) {
                for (int i = 0; i < 4; i++) {
                    float a = MathF.PI / 4f - i * MathF.PI / 2f;
                    _p.Arc(0, 0, a + 0.14f, a + MathF.PI / 2f - 0.14f, radius - 16, 16, Grounds[i == 0 ? 3 : i - 1]);
                }
                _p.Circle(0, 0, radius - 34, Palette.Hex(0x3F8F8A));
                _p.Circle(0, 0, radius - 70, Palette.Hex(0x2C6670));
            }
            _p.F = f.Move(0, radius - 6, 0f, 0.62f);
            Snowman(t);
            _p.F = f.Move(0, 0, -MathF.PI / 2f).Move(0, radius - 4, 0f, 0.3f);
            Tree(t, 2, 1f);
            _p.F = f.Move(0, 0, MathF.PI / 2f).Move(0, radius - 4, 0f, 0.3f);
            Tree(t, 0, 1f);
            _p.F = f;
        }

        private static readonly Color BearFur = Palette.Hex(0x8A5638);
        private readonly Pen _p;
        private readonly Sprites _art;
    }
}
