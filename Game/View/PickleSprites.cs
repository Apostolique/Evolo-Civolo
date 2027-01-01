using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>The lighthouse, and whatever could light it.</summary>
    public class PickleSprites {
        public PickleSprites(Pen pen, Sprites art) {
            _p = pen;
            _art = art;
        }

        public enum Look { Calm, Worried, Sour, Bright }
        public enum Keeper { Waiting, Scared, Happy, Chewing, Sour, Spiky, Asleep, Spa, Slimed }

        /// <summary>Upright, with its middle at the origin.</summary>
        public void Cucumber(float t, Flavor flavor, Look look, float glow = 0f) {
            Color skin = flavor switch { Flavor.Pickled => Palette.Hex(0xA8AE35), Flavor.Soggy => Palette.Hex(0x93CBA6), _ => Palette.Hex(0x45A84A) };
            Color light = flavor switch { Flavor.Pickled => Palette.Hex(0xCCD05E), Flavor.Soggy => Palette.Hex(0xBFE6C9), _ => Palette.Hex(0x7FCF6B) };
            Color dark = flavor switch { Flavor.Pickled => Palette.Hex(0x7D8426), Flavor.Soggy => Palette.Hex(0x6FAE8A), _ => Palette.Hex(0x2C7F3F) };
            skin = Color.Lerp(skin, Palette.Hex(0xD9FF57), glow);
            light = Color.Lerp(light, Palette.Hex(0xFBFFD0), glow);
            dark = Color.Lerp(dark, Palette.Hex(0xA6DB3A), glow);
            _p.Line(0, 90, 7, 110, 5, dark);
            _p.Line(0, -58, 0, 58, 36, skin);
            if (_p.IsFlat) return;
            _p.Line(-19, -46, -19, 44, 4.5f, light);
            _p.Line(20, -52, 20, 50, 4.5f, light);
            for (int i = 0; i < 7; i++) _p.Circle(-9 + i * 13 % 21, -72 + i * 23, 3.5f, i is 3 or 4 ? skin : dark);

            float y = 18f;
            _p.Oval(0, y - 4, 29, 25, skin);
            switch (look) {
                case Look.Sour:
                    for (int i = -1; i <= 1; i += 2) {
                        _p.Line(i * 20, y + 10, i * 7, y + 3, 3, Palette.Ink);
                        _p.Line(i * 20, y - 4, i * 7, y + 3, 3, Palette.Ink);
                    }
                    _p.Circle(0, y - 16, 5, Palette.Ink);
                    break;
                case Look.Bright:
                    for (int i = -1; i <= 1; i += 2) _p.Arc(i * 13, y, 0.2f, MathF.PI - 0.2f, 8, 3, Palette.Ink);
                    _p.Oval(0, y - 15, 10, 8, Palette.Hex(0x7A2B3A));
                    break;
                default:
                    _p.Eye(-12, y + 3, look == Look.Worried ? 8 : 6);
                    _p.Eye(12, y + 3, look == Look.Worried ? 8 : 6);
                    if (look == Look.Worried) _p.Oval(0, y - 16, 6, 8, Palette.Hex(0x7A2B3A));
                    else _p.Arc(0, y - 8, MathF.PI * 1.15f, MathF.PI * 1.85f, 7, 2.5f, Palette.Ink);
                    break;
            }
        }
        /// <summary>A slice, flat side up.</summary>
        public void Slice(float r) {
            _p.Circle(0, 0, r, Palette.Hex(0x2C7F3F));
            if (_p.IsFlat) return;
            _p.Circle(0, 0, r * 0.84f, Palette.Hex(0xD6F2A8));
            for (int i = 0; i < 6; i++) _p.Oval(MathF.Cos(i * 1.047f) * r * 0.45f, MathF.Sin(i * 1.047f) * r * 0.45f, r * 0.15f, r * 0.09f, Palette.Hex(0xF7FBD8), i * 1.047f);
        }

        /// <summary>What it grows on.</summary>
        public void Plant(float t) {
            _p.Line(-46, 0, -40, 336, 6, Palette.Hex(0xA8633F));
            _p.Line(48, 0, 40, 336, 6, Palette.Hex(0xA8633F));
            for (int i = 0; i < 3; i++) _p.Line(-46, 90 + i * 104, 46, 90 + i * 104, 5, Palette.Hex(0xC9764A));
            float sway = MathF.Sin(t * 1.4f) * 3f;
            _p.Line(-58, 0, -50, 150, 6, Palette.LeafDark);
            _p.Line(-50, 150, 2, 308, 6, Palette.LeafDark);
            Leaf(-60 + sway, 120, 0.3f, 32);
            Leaf(58 + sway, 312, -0.5f, 34);
            Leaf(-38 + sway, 318, 0.4f, 38);
            Leaf(56 - sway, 42, -0.2f, 30);
            Leaf(-62 - sway, 226, 0.9f, 27);
            _p.Circle(62 + sway, 232, 15, Palette.LavaHot);
            _p.Circle(62 + sway, 232, 6, Palette.Lava);
        }
        private void Leaf(float x, float y, float rotation, float r) {
            _p.Oval(x, y, r, r * 0.72f, Palette.Leaf, rotation);
            _p.Line(x - MathF.Cos(rotation) * r * 0.6f, y - MathF.Sin(rotation) * r * 0.6f, x + MathF.Cos(rotation) * r * 0.6f, y + MathF.Sin(rotation) * r * 0.6f, 2.5f, Palette.LeafDark);
        }

        /// <summary>The bottom of the glass is at 650, and the tip of the rod at 1020.</summary>
        /// <param name="inside">What's in the lamp, drawn behind the glass.</param>
        public void Tower(float glow, Color light, bool burnt, Action inside) {
            Color white = Palette.Hex(0xF7E9DC), shade = Palette.Hex(0xD3BEC4), red = Palette.Hex(0xE0473F), redShade = Palette.Hex(0xB23440);
            const int bands = 6;
            for (int i = 0; i < bands; i++) {
                float y0 = 20 + i * 102, y1 = y0 + 103, w0 = 128 - y0 * 0.068f, w1 = 128 - y1 * 0.068f;
                Color c = i % 2 == 0 ? white : red, d = i % 2 == 0 ? shade : redShade;
                _p.Triangle(-w0, y0, w0, y0, -w1, y1, c);
                _p.Triangle(w0, y0, w1, y1, -w1, y1, c);
                _p.Triangle(w0, y0, w1, y1, w0 * 0.5f, y0, d);
                _p.Triangle(w1, y1, w0 * 0.5f, y0, w1 * 0.5f, y1, d);
            }
            _p.Box(-6, 82, 84, 130, Palette.Hex(0x5A3448), 40);
            _p.Box(-6, 76, 66, 110, Palette.Hex(0x8A4B38), 32);
            _p.Circle(14, 76, 6, Palette.LavaHot);
            for (int i = 0; i < 2; i++) {
                _p.Box(-4, 270 + i * 204, 50, 72, Palette.Hex(0x5A3448), 25);
                _p.Box(-4, 270 + i * 204, 36, 58, Palette.Hex(0xFFD08A), 18);
            }

            _p.Box(0, 740, 196, 196, Color.Lerp(Palette.Hex(0x2B2F63), light, glow * 0.75f), 10);
            if (burnt) _p.Oval(0, 760, 80, 78, Palette.Hex(0x1B1630));
            _p.Box(0, 664, 46, 42, Palette.Hex(0x6F6480), 6);
            _p.Box(0, 688, 58, 12, Palette.Hex(0x9A8FA8), 5);
            inside();
            if (!_p.IsFlat) {
                _p.Line(-66, 704, -40, 790, 7, new Color(Color.White, 0.22f));
                _p.Line(-46, 690, -34, 730, 4, new Color(Color.White, 0.22f));
            }
            for (int i = -1; i <= 1; i += 2) _p.Box(i * 96, 740, 13, 190, Palette.Hex(0x43335F), 4);
            _p.Box(0, 638, 270, 24, Palette.Hex(0x43335F), 8);
            for (int i = -3; i <= 3; i++) if (Math.Abs(i) > 1) _p.Line(i * 42, 642, i * 42, 690, 4, Palette.Hex(0x43335F));
            for (int i = -1; i <= 1; i += 2) _p.Line(i * 92, 690, i * 128, 690, 4, Palette.Hex(0x43335F));
            _p.Triangle(-112, 838, 112, 838, 0, 920, red, 14);
            _p.Triangle(20, 838, 112, 838, 0, 920, redShade, 14);
            _p.Line(0, 924, 0, 1008, 6, Palette.Hex(0xC9A15A));
            _p.Circle(0, 1016, 13, Palette.LavaHot);
            _p.Circle(0, 944, 10, Palette.Hex(0xC9A15A));
        }

        public void Jar(JarWater water, float level, bool lid, Action inside) {
            if (_p.IsFlat) {
                _p.Box(0, 78, 128, 156, Palette.Cream, 26);
                return;
            }
            _p.Box(0, 78, 128, 156, Palette.Hex(0x5F93A6), 26);
            Color c = water == JarWater.Sea ? Palette.Hex(0x1FA2B8) : Palette.Hex(0xA9D4F2);
            float h = 112 * level;
            if (h > 4f) _p.Box(0, 10 + h / 2, 108, h, new Color(c, 0.85f), MathF.Min(18f, h / 2));
            inside();
            if (h > 4f) _p.Box(0, 10 + h / 2, 108, h, new Color(c, 0.35f), MathF.Min(18f, h / 2));
            if (water == JarWater.Sea && h > 40f) {
                for (int i = 0; i < 5; i++) _p.Box(-38 + i * 19, 24 + i * 29 % 62, 7, 7, new Color(Color.White, 0.9f), 1, 0.5f);
            }
            _p.Line(-44, 40, -44, 118, 5, new Color(Color.White, 0.55f));
            _p.Box(0, 156, 116, 12, new Color(Palette.Hex(0xDFF5F2), 0.9f), 6);
            if (!lid) return;
            Frame f = _p.F;
            _p.F = f.Move(0, 172);
            Lid();
            _p.F = f;
        }
        public void Lid() {
            _p.Box(0, 0, 124, 32, Palette.Hex(0xF2A03D), 9);
            if (_p.IsFlat) return;
            for (int i = 0; i < 6; i++) _p.Box(-45 + i * 18, -3, 5, 18, Palette.Hex(0xC9742A), 2);
        }
        /// <summary>The end of the wire, with its pins pointing down.</summary>
        public void Plug() {
            _p.Line(-13, -14, -13, -40, 5, Palette.Hex(0xC9C6D6));
            _p.Line(13, -14, 13, -40, 5, Palette.Hex(0xC9C6D6));
            _p.Box(0, 4, 58, 44, Palette.Hex(0xF2A03D), 12);
            _p.Box(0, 30, 24, 18, Palette.Hex(0xC9742A), 5);
        }

        /// <summary>The one who should have bought a spare bulb.</summary>
        public void Man(float t, Keeper mood) {
            bool up = mood is Keeper.Scared or Keeper.Spiky or Keeper.Slimed;
            Color coat = mood == Keeper.Spiky ? Palette.Hex(0x8A6A3A) : Palette.Hex(0xFFC53D), white = mood == Keeper.Spiky ? Palette.Hex(0x8F8796) : Palette.Hex(0xF7F1EA);
            _art.Body(t, coat, Palette.Hex(0x35508A), 0f, up ? 1f : 0f);
            if (_p.IsFlat) {
                _p.Oval(2, 98, 30, 24, white);
                _p.Box(0, 140, 62, 26, Palette.Ink, 10);
                return;
            }
            for (int i = 0; i < 3; i++) _p.Circle(0, 78 - i * 18, 3.5f, Palette.Hex(0xB2742A));
            Color skin = mood switch { Keeper.Sour => Palette.Hex(0xC6CF6A), Keeper.Spiky => Palette.Hex(0x8C6A5E), _ => Palette.Skin };
            _p.Circle(0, 116, 28, skin);
            if (mood == Keeper.Spiky) {
                for (int i = 0; i < 11; i++) {
                    float a = -0.5f + i * 0.415f;
                    _p.Triangle(MathF.Cos(a - 0.2f) * 24, 118 + MathF.Sin(a - 0.2f) * 24, MathF.Cos(a + 0.2f) * 24, 118 + MathF.Sin(a + 0.2f) * 24, MathF.Cos(a) * 56, 118 + MathF.Sin(a) * 56, white, 2);
                }
                _p.Circle(0, 118, 26, skin);
            }
            // The beard goes all the way around.
            float chew = mood == Keeper.Chewing ? MathF.Sin(t * 13f) * 2.5f : 0f;
            _p.Arc(0, 116, MathF.PI * 1.02f, MathF.PI * 1.98f, 23, 8, white);
            _p.Oval(0, 95 + chew, 25, 17, white);
            switch (mood) {
                case Keeper.Scared or Keeper.Spiky or Keeper.Slimed:
                    for (int i = -1; i <= 1; i += 2) {
                        _p.Circle(i * 11, 122, 9, Color.White);
                        _p.Circle(i * 11, 122, 3.5f, Palette.Ink);
                    }
                    _p.Oval(0, 98, 8, 10, Palette.Hex(0x7A2B3A));
                    break;
                case Keeper.Happy or Keeper.Chewing or Keeper.Asleep:
                    for (int i = -1; i <= 1; i += 2) _p.Arc(i * 11, mood == Keeper.Asleep ? 126 : 118, mood == Keeper.Asleep ? MathF.PI * 1.1f : 0.25f, mood == Keeper.Asleep ? MathF.PI * 1.9f : MathF.PI - 0.25f, 6, 2.4f, Palette.Ink);
                    if (mood == Keeper.Chewing) for (int i = -1; i <= 1; i += 2) _p.Circle(i * 22, 103 + chew, 13, Palette.Skin);
                    else _p.Arc(0, 103, MathF.PI * 1.15f, MathF.PI * 1.85f, 9, 2.6f, Palette.Hex(0x7A2B3A));
                    break;
                case Keeper.Sour:
                    for (int i = -1; i <= 1; i += 2) {
                        _p.Line(i * 18, 128, i * 6, 121, 2.6f, Palette.Ink);
                        _p.Line(i * 18, 114, i * 6, 121, 2.6f, Palette.Ink);
                    }
                    _p.Circle(0, 102, 5, Palette.Hex(0x7A2B3A));
                    break;
                case Keeper.Spa:
                    Frame f = _p.F;
                    for (int i = -1; i <= 1; i += 2) {
                        _p.F = f.Move(i * 12, 121);
                        Slice(12);
                    }
                    _p.F = f;
                    _p.Arc(0, 104, MathF.PI * 1.15f, MathF.PI * 1.85f, 8, 2.6f, Palette.Hex(0x7A2B3A));
                    break;
                default:
                    _p.Eye(-8, 121, 4);
                    _p.Eye(12, 121, 4);
                    _p.Line(-3, 102, 8, 102, 2.2f, Palette.Hex(0x7A2B3A));
                    break;
            }
            _p.Circle(mood == Keeper.Waiting ? 3 : 0, 112, 6, mood == Keeper.Spiky ? skin : Palette.Hex(0xE8967A));
            if (mood == Keeper.Spiky) return;
            float hat = mood is Keeper.Scared or Keeper.Slimed ? 20 + MathF.Sin(t * 9f) * 3f : 0f;
            _p.Box(0, 148 + hat, 56, 22, Palette.Hex(0x35508A), 9);
            _p.Box(4, 137 + hat, 66, 9, Palette.Ink, 4);
            _p.Circle(3, 148 + hat, 6, Palette.LavaHot);
            if (mood != Keeper.Slimed) return;
            Color goo = Palette.Hex(0x93CBA6);
            _p.Oval(0, 158 + hat, 34, 12, goo);
            for (int i = 0; i < 4; i++) _p.Line(-26 + i * 17, 156 + hat, -26 + i * 17, 140 - i * 23 % 34, 5, goo);
            _p.Oval(-8, 66, 17, 12, goo);
        }

        /// <summary>Sits at the origin, looking left.</summary>
        public void Gull(float t, bool flies, bool wants) {
            Color white = Palette.Hex(0xFFFBF2), gray = Palette.Hex(0xA9B4C6);
            if (!flies) {
                _p.Line(-6, 0, -6, 20, 3.5f, Palette.Lava);
                _p.Line(10, 0, 10, 20, 3.5f, Palette.Lava);
            }
            float flap = flies ? MathF.Sin(t * 16f) : 0f;
            _p.Triangle(30, 46, 74, 46, 70, 30, Palette.Hex(0x3A2A3F), 4);
            _p.Oval(4, 44, 46, 29, white);
            _p.Circle(-30, 78, 23, white);
            _p.Line(-22, 54, -28, 74, 17, white);
            if (flies) {
                _p.Triangle(-10, 52, 34, 52, 30, 52 + flap * 84, gray, 8);
                _p.Triangle(34, 52, 30, 52 + flap * 84, 54, 54 + flap * 92, Palette.Hex(0x3A2A3F), 3);
            } else {
                _p.Oval(16, 48, 35, 18, gray, -0.15f);
            }
            _p.Triangle(-50, 84, -50, 70, -82, 72, Palette.LavaHot, 3);
            if (wants) _p.Triangle(-50, 72, -46, 62, -74, 58, Palette.LavaHot, 3);
            _p.Circle(-76, 70, 4, Palette.Red);
            _p.Eye(-36, 84, wants ? 7 : 4.5f);
        }

        /// <summary>Goes to the left. The water is at the origin.</summary>
        public void Ship(float t, bool scared) {
            _p.Triangle(-116, 62, 100, 62, -80, 0, Palette.Hex(0xE0473F), 4);
            _p.Triangle(100, 62, 84, 0, -80, 0, Palette.Hex(0xE0473F), 4);
            _p.Box(-4, 12, 176, 18, Palette.Hex(0x8C2B3F), 4);
            _p.Box(14, 90, 120, 52, Palette.Cream, 6);
            _p.Box(22, 128, 74, 30, Palette.Cream, 6);
            _p.Box(36, 168, 32, 54, Palette.LavaHot, 4);
            _p.Box(36, 184, 32, 12, Palette.Ink);
            if (_p.IsFlat) return;
            for (int i = 0; i < 3; i++) {
                _p.Circle(-22 + i * 34, 92, 12, Palette.Hex(0x2B2F63));
                _p.Circle(-22 + i * 34, 92, 9, Palette.Hex(0xFFD08A));
            }
            for (int i = -1; i <= 1; i += 2) {
                _p.Circle(-52 + i * 15, 42, scared ? 11 : 8, Color.White);
                _p.Circle(-54 + i * 15, 42, 4, Palette.Ink);
            }
            if (scared) _p.Oval(-52, 20, 8, 9, Palette.Ink);
        }
        public void Rocks() {
            _p.Triangle(-84, -20, 36, -20, -30, 74, Palette.Hex(0x5B4A78), 10);
            _p.Triangle(-10, -20, 92, -20, 46, 48, Palette.Hex(0x4A3A66), 10);
            _p.Triangle(-46, -20, 4, -20, -28, 52, Palette.Hex(0x7A679A), 6);
        }
        /// <summary>Belly up.</summary>
        public void Fish(float t, bool bones) {
            Color c = bones ? Palette.Bone : Palette.Hex(0xF2A03D);
            _p.Triangle(34, 0, 62, 20, 62, -20, c, 3);
            if (bones) {
                _p.Line(-20, 0, 40, 0, 4, c);
                for (int i = 0; i < 4; i++) _p.Line(-8 + i * 12, -16 + i * 2, -8 + i * 12, 16 - i * 2, 3, c);
                _p.Circle(-32, 0, 17, c);
                _p.Circle(-36, 3, 4.5f, Palette.Ink);
                return;
            }
            _p.Oval(0, 0, 44, 23, c);
            _p.Line(-30, 10, -20, 0, 3, Palette.Ink);
            _p.Line(-20, 10, -30, 0, 3, Palette.Ink);
        }

        public void Icon(Tinker move) {
            Frame f = _p.F;
            switch (move) {
                case Tinker.Rain:
                    _p.F = f.Move(0, 12, 0, 0.42f);
                    _art.Cloud(0.7f);
                    _p.F = f;
                    for (int i = 0; i < 3; i++) _art.Drop(-18 + i * 18, -22 - i % 2 * 8, 5);
                    break;
                case Tinker.Zap:
                    _p.F = f.Move(0, 0, 0, 0.7f);
                    _art.Bolt();
                    break;
                case Tinker.Fill:
                    _p.F = f.Move(0, -32, 0, 0.42f);
                    Jar(JarWater.Sea, 1f, false, () => { });
                    break;
                case Tinker.Jar:
                    _p.F = f.Move(0, -34, 0, 0.42f);
                    Jar(JarWater.None, 0f, false, () => { _p.F = _p.F.Move(0, 92, 0, 0.82f); Cucumber(0f, Flavor.Raw, Look.Calm); });
                    break;
                case Tinker.Lid:
                    _p.F = f.Move(0, 0, 0, 0.6f);
                    Lid();
                    break;
                case Tinker.Bulb:
                    _p.F = f.Move(0, -40, 0, 0.92f);
                    _art.Bulb(false, false);
                    break;
                case Tinker.Wire or Tinker.Dip:
                    _p.F = f.Move(move == Tinker.Dip ? 0 : -14, move == Tinker.Dip ? 12 : 0, 0, 0.62f);
                    Plug();
                    _p.F = f;
                    if (move == Tinker.Dip) {
                        for (int i = 0; i < 3; i++) _p.Arc(-24 + i * 24, -24, MathF.PI * 1.05f, MathF.PI * 1.95f, 12, 4, Palette.Water);
                    } else {
                        _p.F = f.Move(20, -18, 0, 0.45f);
                        _art.Bulb(true, false);
                    }
                    break;
                case Tinker.Lamp:
                    _p.Box(0, -28, 40, 20, Palette.Hex(0x6F6480), 5);
                    _p.F = f.Move(0, 8, 0, 0.4f);
                    Cucumber(0f, Flavor.Raw, Look.Calm);
                    break;
                case Tinker.Feed:
                    _p.F = f.Move(0, -88, 0, 0.82f);
                    Man(0f, Keeper.Chewing);
                    break;
                default:
                    _p.F = f.Move(0, 8, 0.5f, 0.38f);
                    Cucumber(0f, Flavor.Raw, Look.Calm);
                    _p.F = f;
                    for (int i = 0; i < 3; i++) _p.Arc(-26 + i * 26, -20, MathF.PI * 1.05f, MathF.PI * 1.95f, 13, 5, Palette.Water);
                    break;
            }
            _p.F = f;
        }
        public void Icon(PickleEnding ending) {
            Frame f = _p.F;
            switch (ending) {
                case PickleEnding.GreenLight or PickleEnding.NightLight:
                    bool small = ending == PickleEnding.NightLight;
                    for (int i = 0; i < 10; i++) _p.Line(MathF.Cos(i * 0.628f) * (small ? 24 : 32), MathF.Sin(i * 0.628f) * (small ? 24 : 32), MathF.Cos(i * 0.628f) * (small ? 29 : 44), MathF.Sin(i * 0.628f) * (small ? 29 : 44), 3.5f, Palette.Hex(0xC4EE4A));
                    _p.F = f.Move(0, 0, 0, small ? 0.2f : 0.36f);
                    Cucumber(0f, Flavor.Pickled, Look.Bright, 1f);
                    break;
                case PickleEnding.TossedSalad:
                    _p.F = f.Move(-15, 10);
                    Slice(18);
                    _p.F = f.Move(18, 14);
                    Slice(15);
                    _p.F = f.Move(4, -18);
                    Slice(17);
                    break;
                case PickleEnding.SoupOfTheDay:
                    _p.Oval(0, 4, 36, 12, Palette.Hex(0x93CBA6));
                    _p.Arc(0, 4, MathF.PI, MathF.Tau, 24, 14, Palette.Cream);
                    _p.Box(0, 4, 76, 7, Palette.Hex(0x93CBA6), 3);
                    for (int i = 0; i < 2; i++) _p.Line(-10 + i * 20, 18, -6 + i * 20, 34, 3.5f, Color.White);
                    break;
                case PickleEnding.BrightSpark:
                    _p.F = f.Move(-4, -30, 0, 1.1f);
                    _art.Bulb(false, true);
                    _p.F = f.Move(22, 18, 0, 0.35f);
                    _art.Bolt();
                    break;
                case PickleEnding.HairRaiser:
                    _p.F = f.Move(0, -72, 0, 0.62f);
                    Man(0f, Keeper.Spiky);
                    break;
                case PickleEnding.FishFry:
                    _p.F = f.Move(-4, 4, 0, 0.72f);
                    Fish(0f, true);
                    break;
                case PickleEnding.MidnightSnack:
                    _p.F = f.Move(0, -84, 0, 0.78f);
                    Man(0f, Keeper.Chewing);
                    break;
                case PickleEnding.SourPuss:
                    _p.F = f.Move(0, -84, 0, 0.78f);
                    Man(0f, Keeper.Sour);
                    break;
                case PickleEnding.Takeaway:
                    _p.F = f.Move(4, -26, 0, 0.52f);
                    Gull(0.1f, true, true);
                    _p.F = f.Move(-36, 4, 1.2f, 0.2f);
                    Cucumber(0f, Flavor.Raw, Look.Worried);
                    break;
                case PickleEnding.SeaCucumber:
                    _p.F = f.Move(0, 6, 0, 0.36f);
                    Cucumber(0f, Flavor.Raw, Look.Calm);
                    Snorkel();
                    _p.F = f;
                    _p.Box(0, -32, 110, 36, Palette.Water);
                    break;
                case PickleEnding.TallOrder:
                    _p.F = f.Move(8, -22, 0.25f, 0.68f);
                    Cucumber(0f, Flavor.Raw, Look.Worried);
                    _p.F = f.Move(-26, -42, 0, 0.07f);
                    Tower(0f, Palette.LavaHot, false, () => { });
                    break;
                default:
                    _p.F = f.Move(4, -14, -0.35f, 0.3f);
                    Ship(0f, true);
                    _p.F = f.Move(-16, -22, 0, 0.36f);
                    Rocks();
                    break;
            }
            _p.F = f;
        }
        public void Snorkel() {
            _p.Box(0, 21, 66, 30, Palette.Hex(0xE8507E), 13);
            _p.Box(0, 21, 52, 18, Palette.Hex(0x8FE3F5), 8);
            _p.Eye(-12, 21, 6);
            _p.Eye(12, 21, 6);
            _p.Line(38, 0, 46, 88, 5, Palette.LavaHot);
            _p.Line(38, 0, 12, -2, 5, Palette.LavaHot);
        }

        /// <summary>For the map: a small sea with a lighthouse on it.</summary>
        public void Planet(float t, float radius) {
            Frame f = _p.F;
            _p.Circle(0, 0, radius, Palette.Hex(0x2C6E9E));
            if (!_p.IsFlat) {
                _p.Circle(0, 0, radius - 24, Palette.Hex(0x235685));
                _p.Circle(0, 0, 90, Palette.Hex(0x1B3F6B));
            }
            _p.Oval(-20, radius - 8, 92, 28, Palette.Hex(0x4C8F5A));
            _p.F = f.Move(-26, radius + 2, 0, 0.165f);
            float glow = 0.6f + 0.4f * MathF.Sin(t * 2f);
            Tower(glow, Palette.Hex(0xD9FF57), false, () => {
                _p.F = _p.F.Move(0, 768, 0, 0.9f);
                Cucumber(t, Flavor.Pickled, Look.Bright, glow);
                _p.F = f.Move(-26, radius + 2, 0, 0.165f);
            });
            _p.F = f.Move(96, radius - 34 + MathF.Sin(t * 1.3f) * 3f, -0.35f, 0.34f);
            Ship(t, false);
            _p.F = f;
        }

        private readonly Pen _p;
        private readonly Sprites _art;
    }
}
