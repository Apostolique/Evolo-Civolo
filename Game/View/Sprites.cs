using System;
using Apos.Shapes;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>Everything that stands on the planet or floats around it. Each one is drawn in the pen's current frame.</summary>
    public class Sprites {
        public Sprites(Pen pen) {
            _p = pen;

            _cone = new ShapePath();
            _cone.MoveTo(new Vector2(-165, -70));
            _cone.CubicTo(new Vector2(-85, 0), new Vector2(-62, 70), new Vector2(-44, 128));
            _cone.LineTo(new Vector2(44, 128));
            _cone.CubicTo(new Vector2(62, 70), new Vector2(85, 0), new Vector2(165, -70));
            _cone.Close();
            _cone.Prepare();

            _coneShade = new ShapePath();
            _coneShade.MoveTo(new Vector2(20, -70));
            _coneShade.CubicTo(new Vector2(10, 30), new Vector2(22, 80), new Vector2(12, 128));
            _coneShade.LineTo(new Vector2(44, 128));
            _coneShade.CubicTo(new Vector2(62, 70), new Vector2(85, 0), new Vector2(165, -70));
            _coneShade.Close();
            _coneShade.Prepare();

            _hill = new ShapePath();
            _hill.MoveTo(new Vector2(-180, -80));
            _hill.CubicTo(new Vector2(-115, 6), new Vector2(-75, 74), new Vector2(-10, 74));
            _hill.CubicTo(new Vector2(70, 74), new Vector2(110, 4), new Vector2(180, -80));
            _hill.Close();
            _hill.Prepare();

            _flame = new ShapePath();
            _flame.MoveTo(new Vector2(0, 0));
            _flame.CubicTo(new Vector2(-34, 0), new Vector2(-30, 38), new Vector2(-10, 56));
            _flame.CubicTo(new Vector2(-8, 74), new Vector2(0, 86), new Vector2(6, 96));
            _flame.CubicTo(new Vector2(10, 72), new Vector2(34, 52), new Vector2(28, 24));
            _flame.CubicTo(new Vector2(24, 6), new Vector2(14, 0), new Vector2(0, 0));
            _flame.Close();
            _flame.Prepare();

            _bolt = new ShapePath();
            _bolt.MoveTo(new Vector2(8, 60));
            _bolt.LineTo(new Vector2(-34, -8));
            _bolt.LineTo(new Vector2(-6, -8));
            _bolt.LineTo(new Vector2(-14, -60));
            _bolt.LineTo(new Vector2(34, 14));
            _bolt.LineTo(new Vector2(6, 14));
            _bolt.LineTo(new Vector2(26, 60));
            _bolt.Close();
            _bolt.Prepare();
        }

        public void Volcano(float hot, bool alive) {
            Color rock = Palette.Hex(0x6A4568);
            _p.Shape(_cone, 0, 0, rock);
            _p.Shape(_coneShade, 0, 0, Palette.Hex(0x533456));
            _p.Oval(0, 128, 46, 14, Palette.Hex(0x3A2140));
            if (alive) _p.Oval(0, 126, 34, 8, Color.Lerp(Palette.Hex(0xB23A48), Palette.LavaHot, hot));
            if (hot > 0.02f) {
                Color lava = Color.Lerp(Palette.Lava, Palette.LavaHot, hot * 0.5f);
                _p.Line(-20, 120, -30, 120 - 60 * hot, 9, lava);
                _p.Line(4, 120, 6, 120 - 92 * hot, 11, lava);
                _p.Line(28, 120, 40, 120 - 44 * hot, 8, lava);
            }
        }
        public void Capsule(float t) {
            _p.Triangle(-34, 0, -16, 34, -16, 0, Palette.Red, 3);
            _p.Triangle(34, 0, 16, 34, 16, 0, Palette.Red, 3);
            _p.Oval(0, 48, 26, 52, Palette.Cream);
            _p.Triangle(-17, 84, 17, 84, 0, 112, Palette.Red, 4);
            _p.Circle(0, 56, 13, Palette.Ink);
            _p.Circle(0, 56, 9, Palette.WaterLight);
            _p.Eye(-3, 56, 2.5f);
            _p.Eye(4, 56, 2.5f);
        }
        public void Hill() {
            _p.Shape(_hill, 0, 0, Palette.Hex(0x7F6C92));
            _p.Oval(-70, 4, 24, 14, Palette.Hex(0x6B5880), 0.5f);
            _p.Oval(62, -2, 18, 10, Palette.Hex(0x6B5880), -0.4f);
            _p.Oval(26, 42, 12, 7, Palette.Hex(0x9684A8));
        }
        public void Rock() {
            _p.Circle(0, 44, 44, Palette.Stone);
            _p.Oval(8, 34, 34, 30, Palette.StoneDark);
            _p.Circle(-4, 48, 34, Palette.Stone);
            _p.Oval(-16, 62, 12, 7, Palette.Hex(0xC4BBD0), 0.5f);
            _p.Oval(12, 32, 7, 5, Palette.StoneDark);
        }
        public void Rubble() {
            _p.Circle(-38, 6, 16, Palette.StoneDark);
            _p.Circle(-8, 8, 20, Palette.Stone);
            _p.Circle(26, 5, 14, Palette.StoneDark);
            _p.Circle(48, 2, 9, Palette.Stone);
        }
        public void Tree(float t, float wilt = 0f) {
            float sway = MathF.Sin(t * 1.3f + _p.F.Origin.X * 0.01f) * 3f;
            Color leaf = Color.Lerp(Palette.Leaf, Palette.Hex(0x7C8B4A), wilt);
            Color dark = Color.Lerp(Palette.LeafDark, Palette.Hex(0x59653C), wilt);
            _p.Line(0, -6, 0, 60, 8, Palette.Wood);
            _p.Circle(-20 + sway * 0.6f, 74, 30, dark);
            _p.Circle(22 + sway * 0.6f, 72, 28, dark);
            _p.Circle(sway, 98, 36, leaf);
            _p.Circle(-12 + sway, 108, 10, Palette.Hex(0x7BD88F));
        }
        public void Burnt() {
            Color coal = Palette.Hex(0x33202E);
            _p.Line(0, -6, 0, 62, 8, coal);
            _p.Line(0, 40, 24, 66, 5, coal);
            _p.Line(0, 30, -20, 52, 5, coal);
        }
        public void Flame(float t, float size = 1f) {
            float a = 1f + 0.12f * MathF.Sin(t * 11f);
            float b = 1f + 0.12f * MathF.Sin(t * 14f + 2f);
            _p.Shape(_flame, 0, 0, Palette.Lava, size * b, size * a);
            _p.Shape(_flame, 1 * size, 2, Palette.LavaHot, size * 0.62f, size * 0.62f * b);
            _p.Shape(_flame, 1 * size, 3, Palette.Cream, size * 0.3f, size * 0.32f * a);
        }
        public void Tuft(float t) {
            float sway = MathF.Sin(t * 1.7f + _p.F.Origin.Y * 0.02f) * 3f;
            _p.Line(-7, -4, -13 + sway, 18, 3.5f, Palette.LeafDark);
            _p.Line(0, -4, sway, 26, 3.5f, Palette.Leaf);
            _p.Line(7, -4, 13 + sway, 17, 3.5f, Palette.LeafDark);
        }
        public void Shard(float lean, float height) {
            _p.Triangle(-14, -8, 14, -8, lean, height, Palette.Hex(0x3B2A5E), 2);
            _p.Triangle(0, -8, 14, -8, lean, height, Palette.Hex(0x6E54A8), 1);
        }

        public void Fish(float t) {
            float tail = MathF.Sin(t * 9f) * 6f;
            _p.Triangle(-12, 0, -28, 11 + tail, -28, -11 + tail, Palette.Hex(0xF2784B), 2);
            _p.Oval(0, 0, 18, 11, Palette.Hex(0xFF9F5A));
            _p.Eye(9, 3, 3.2f);
        }
        public void Cell(float t) {
            float r = 8f + MathF.Sin(t * 3f + _p.F.Origin.X) * 1.2f;
            _p.Circle(0, 0, r, new Color(Palette.Hex(0xB9F56A), 0.55f));
            _p.Circle(1, 1, r * 0.45f, Palette.Hex(0xF4FFD0));
        }
        public void Newt(float t) {
            Color skin = Palette.Hex(0xFF7F6B);
            float step = MathF.Sin(t * 8f) * 6f;
            _p.Line(-26, 16, -54, 8 + step * 0.6f, 6, skin);
            _p.Line(-16, 12, -18 + step, 0, 5, Palette.Hex(0xD95B55));
            _p.Line(14, 12, 16 - step, 0, 5, Palette.Hex(0xD95B55));
            _p.Oval(-2, 17, 30, 13, skin);
            _p.Circle(30, 27, 16, skin);
            _p.Circle(-8, 22, 4, Palette.Hex(0xFFC2A6));
            _p.Circle(6, 23, 3, Palette.Hex(0xFFC2A6));
            _p.Eye(35, 32, 4.5f);
        }
        public void Dino(float t) {
            Color skin = Palette.Hex(0x8B5FC7);
            Color dark = Palette.Hex(0x6B45A3);
            float chomp = MathF.Max(0f, MathF.Sin(t * 3f)) * 8f;
            float tail = MathF.Sin(t * 2f) * 8f;
            _p.Line(-34, 58, -100, 30 + tail, 12, skin);
            _p.Line(-14, 40, -20, 0, 13, dark);
            _p.Line(18, 40, 20, 0, 13, skin);
            _p.Oval(-4, 66, 48, 38, skin);
            _p.Line(16, 80, 40, 128, 19, skin);
            _p.Oval(8, 56, 26, 24, Palette.Hex(0xC9A5EE));
            _p.Box(66, 126 - chomp, 56, 14, dark, 7);
            _p.Box(62, 144, 68, 32, skin, 14);
            _p.Line(36, 84, 56, 78, 5, dark);
            _p.Triangle(-44, 92, -30, 102, -44, 114, dark, 2);
            _p.Triangle(-20, 106, -4, 106, -14, 126, dark, 2);
            _p.Eye(58, 149, 5.5f);
        }
        public void Ape(float t) {
            Color fur = Palette.Hex(0x9C5B3C);
            Color skin = Palette.Hex(0xF2C08C);
            float arm = MathF.Sin(t * 2.5f) * 7f;
            _p.Line(-24, 18, -48, 34 + arm * 0.5f, 5, fur);
            _p.Line(-10, 10, -18, 2, 8, fur);
            _p.Line(12, 10, 20, 2, 8, fur);
            _p.Oval(0, 32, 26, 28, fur);
            _p.Oval(2, 28, 15, 18, skin);
            _p.Line(20, 44, 42, 30 + arm, 7, fur);
            _p.Circle(-20, 74, 8, skin);
            _p.Circle(24, 74, 8, skin);
            _p.Circle(2, 74, 23, fur);
            _p.Oval(4, 69, 17, 14, skin);
            _p.Eye(-2, 75, 3.5f);
            _p.Eye(11, 75, 3.5f);
        }
        public void Person(float t, Color shirt) {
            float hop = MathF.Abs(MathF.Sin(t * 4f)) * 5f;
            _p.Line(-6, 14 + hop, -7, 0, 5, Palette.Ink);
            _p.Line(6, 14 + hop, 7, 0, 5, Palette.Ink);
            _p.Box(0, 26 + hop, 26, 30, shirt, 10);
            _p.Circle(0, 53 + hop, 15, Palette.Hex(0xF0B98A));
            _p.Arc(0, 55 + hop, 0.3f, MathF.PI - 0.3f, 12, 5, Palette.Hex(0x4A2A33));
            _p.Eye(3, 52 + hop, 2.6f);
            _p.Eye(11, 52 + hop, 2.6f);
        }
        public void Bones() {
            _p.Line(-62, 2, -38, 26, 3.5f, Palette.Bone);
            _p.Line(-38, 26, 26, 32, 4.5f, Palette.Bone);
            for (int i = 0; i < 4; i++) {
                float x = -32 + i * 15, y = 27 + i * 1.4f;
                _p.Line(x, y, x + 7, y - 13, 3, Palette.Bone);
                _p.Line(x + 7, y - 13, x + 2, 0, 3, Palette.Bone);
            }
            _p.Oval(42, 36, 19, 15, Palette.Bone);
            _p.Box(56, 28, 26, 13, Palette.Bone, 5);
            _p.Line(42, 17, 62, 15, 3, Palette.Bone);
            _p.Circle(42, 38, 5.5f, Palette.Ink);
            _p.Circle(63, 31, 2, Palette.Ink);
        }

        public void Campfire(float t) {
            _p.Line(-22, 2, 20, 10, 6, Palette.Wood);
            _p.Line(22, 2, -20, 10, 6, Palette.Hex(0x6E3A2E));
            _p.F = _p.F.Move(0, 6);
            Flame(t, 0.62f);
        }
        public void Hut(Color roof) {
            _p.Box(0, 22, 62, 50, Palette.Hex(0xF3D9A8), 4);
            _p.Box(0, 14, 18, 30, Palette.Wood, 8);
            _p.Triangle(-46, 44, 46, 44, 0, 88, roof, 4);
        }
        public void Wheat(float t, int rows) {
            for (int i = 0; i < rows; i++) {
                float x = (i - (rows - 1) * 0.5f) * 14f;
                float sway = MathF.Sin(t * 1.5f + i * 0.7f) * 3f;
                _p.Line(x, -6, x + sway, 20, 2.5f, Palette.Hex(0xD9A441));
                _p.Oval(x + sway, 25, 4.5f, 9, Palette.Hex(0xF6C945));
            }
        }
        public void Tower(float height, int floors, Color wall, float lights, float t, int seed) {
            _p.Box(0, height * 0.5f - 10, 46, height + 20, wall, 5);
            _p.Box(14, height * 0.5f - 10, 18, height + 20, Color.Lerp(wall, Palette.Ink, 0.22f), 5);
            for (int i = 0; i < floors; i++) {
                float y = 20 + i * (height - 26) / floors;
                for (int j = 0; j < 2; j++) {
                    bool on = (seed * 7 + i * 3 + j * 5 + (int)(t * 0.4f + seed)) % 4 != 0;
                    Color window = Color.Lerp(Palette.Hex(0x4B3A5C), on ? Palette.LavaHot : Palette.Hex(0x7C6A9A), lights);
                    _p.Box(-11 + j * 22, y, 11, 12, window, 2);
                }
            }
        }
        /// <summary>The stone that made the town a city, stood up on its end.</summary>
        public void Monument(float lights, float t) {
            _p.Box(0, 10, 66, 28, Palette.StoneDark, 6);
            _p.Box(0, 80, 40, 130, Palette.Stone, 14);
            _p.Box(11, 80, 16, 124, Palette.StoneDark, 8);
            _p.Line(0, 140, 0, 186, 3, Palette.Ink);
            _p.Circle(0, 188, 8, Color.Lerp(Palette.StoneDark, Palette.LavaHot, lights));
            if (lights > 0.5f) _p.Hoop(0, 188, 14 + (t * 22f) % 22f, 3, new Color(Palette.LavaHot, 1f - (t * 22f) % 22f / 22f));
        }
        public void Henge() {
            _p.Box(-44, 30, 24, 72, Palette.StoneDark, 6);
            _p.Box(0, 30, 24, 72, Palette.Stone, 6);
            _p.Box(44, 30, 24, 72, Palette.StoneDark, 6);
            _p.Box(-22, 76, 74, 22, Palette.Stone, 7);
            _p.Box(26, 78, 62, 20, Palette.StoneDark, 7);
        }

        public void Sun(float t, float charge, float blocked) {
            Color ray = Color.Lerp(Palette.Hex(0xFFB627), Palette.Hex(0xFFF1B8), charge);
            for (int i = 0; i < 10; i++) {
                float a = i * MathF.Tau / 10f + t * 0.15f;
                float reach = 92 + (i % 2 == 0 ? 14 : 0) + charge * 34;
                _p.Line(MathF.Cos(a) * 74, MathF.Sin(a) * 74, MathF.Cos(a) * reach, MathF.Sin(a) * reach, 7, ray);
            }
            _p.Circle(0, 0, 64, Color.Lerp(Palette.Hex(0xFFD23F), Palette.Hex(0xFFF1B8), charge));
            _p.Oval(-20, 24, 18, 10, Palette.Hex(0xFFE98A), 0.6f);
            if (blocked > 0.5f) {
                _p.Line(-28, 2, -14, 2, 3, Palette.Ink);
                _p.Line(14, 2, 28, 2, 3, Palette.Ink);
            } else {
                _p.Eye(-21, 2, 6);
                _p.Eye(21, 2, 6);
            }
            _p.Arc(0, -8, MathF.PI * 1.2f, MathF.PI * 1.8f, 13, 2.6f, Palette.Ink);
        }
        public void Cloud(float dark) {
            Color puff = Color.Lerp(Palette.Hex(0xFFFFFF), Palette.Hex(0x6B6A94), dark);
            Color low = Color.Lerp(Palette.Hex(0xD6E6F5), Palette.Hex(0x4A486F), dark);
            _p.Circle(-62, -4, 34, low);
            _p.Circle(60, -6, 32, low);
            _p.Box(0, -20, 150, 40, low, 20);
            _p.Circle(-28, 18, 44, puff);
            _p.Circle(28, 10, 38, puff);
            _p.Circle(-60, 2, 27, puff);
            _p.Circle(60, 0, 25, puff);
            _p.Eye(-18, 2, 5);
            _p.Eye(18, 2, 5);
            if (dark > 0.5f) {
                _p.Line(-28, 14, -12, 8, 3, Palette.Ink);
                _p.Line(28, 14, 12, 8, 3, Palette.Ink);
            }
        }
        public void Moon() {
            _p.Circle(0, 0, 54, Palette.Hex(0xEDE6F7));
            _p.Circle(22, 20, 11, Palette.Hex(0xCFC3E3));
            _p.Circle(-30, 24, 7, Palette.Hex(0xCFC3E3));
            _p.Circle(10, -32, 8, Palette.Hex(0xCFC3E3));
            _p.Arc(-16, 0, MathF.PI * 1.1f, MathF.PI * 1.9f, 8, 2.4f, Palette.Ink);
            _p.Arc(14, 0, MathF.PI * 1.1f, MathF.PI * 1.9f, 8, 2.4f, Palette.Ink);
        }
        public void Comet(float t) {
            _p.Circle(0, 0, 44, Palette.Hex(0x9BDDF2));
            _p.Circle(-8, 8, 32, Palette.Hex(0xD5F4FD));
            _p.Circle(16, -14, 9, Palette.Hex(0x6BBBDD));
            _p.Circle(-18, -10, 6, Palette.Hex(0x9BDDF2));
            _p.Eye(-14, 8, 5);
            _p.Eye(8, 8, 5);
            _p.Circle(-3, -4, 4, Palette.Ink);
        }
        public void Bolt() => _p.Shape(_bolt, 0, 0, Palette.LavaHot);
        public void Drop(float x, float y, float size) {
            _p.Circle(x, y, size, Palette.Water);
            _p.Triangle(x - size * 0.86f, y + size * 0.5f, x + size * 0.86f, y + size * 0.5f, x, y + size * 2.1f, Palette.Water);
        }

        /// <summary>A power as a small picture that fits in a circle with a radius of 50.</summary>
        public void Icon(Power power) {
            Frame f = _p.F;
            switch (power) {
                case Power.Erupt:
                    _p.F = f.Move(0, -26, 0, 0.34f);
                    Volcano(1f, true);
                    _p.F = f.Move(0, 16, 0, 0.3f);
                    Flame(0f);
                    break;
                case Power.Comet:
                    _p.Line(4, 4, 32, 32, 9, Palette.WaterLight);
                    _p.F = f.Move(-8, -8, 0, 0.6f);
                    Comet(0f);
                    break;
                case Power.Sun:
                    _p.F = f.Move(0, 0, 0, 0.38f);
                    Sun(0f, 0f, 0f);
                    break;
                case Power.Rain:
                    _p.F = f.Move(0, 12, 0, 0.42f);
                    Cloud(0f);
                    _p.F = f;
                    Drop(-18, -24, 6);
                    Drop(0, -32, 6);
                    Drop(18, -24, 6);
                    break;
                case Power.Lightning:
                    _p.F = f.Move(0, 0, 0, 0.62f);
                    Bolt();
                    break;
                case Power.Moon:
                    _p.F = f.Move(0, 0, 0, 0.62f);
                    Moon();
                    break;
                case Power.River:
                    for (int i = 0; i < 3; i++) {
                        _p.Arc(-14, 14 - i * 15, 0.2f, MathF.PI - 0.2f, 13, 4, Palette.Water);
                        _p.Arc(12, 20 - i * 15, MathF.PI + 0.2f, MathF.Tau - 0.2f, 13, 4, Palette.Water);
                    }
                    break;
                case Power.Boulder:
                    _p.F = f.Move(0, -32, 0, 0.75f);
                    Rock();
                    break;
            }
            _p.F = f;
        }

        /// <summary>An ending as a small picture that fits in a circle with a radius of 50.</summary>
        public void Icon(Ending ending) {
            Frame f = _p.F;
            switch (ending) {
                case Ending.Civolo:
                    _p.F = f.Move(-2, -36, 0.3f, 0.66f);
                    Capsule(0f);
                    break;
                case Ending.Pompeii:
                    _p.F = f.Move(0, -26, 0, 0.34f);
                    Volcano(1f, true);
                    _p.F = f.Move(-24, -30, 0, 0.3f);
                    Hut(Palette.Red);
                    break;
                case Ending.StoneAge:
                    _p.F = f.Move(0, -24, 0, 0.55f);
                    Henge();
                    break;
                case Ending.DinoWorld:
                    _p.F = f.Move(-4, -32, 0, 0.42f);
                    Dino(0f);
                    break;
                case Ending.Apes:
                    _p.F = f.Move(0, -34, 0, 0.7f);
                    Ape(0f);
                    break;
                case Ending.Grounded:
                    _p.F = f.Move(-15, -28, 0, 0.42f);
                    Tower(130, 5, Palette.Hex(0xE58A8A), 0f, 0f, 1);
                    _p.F = f.Move(13, -28, 0, 0.42f);
                    Tower(90, 3, Palette.Hex(0xF3D9A8), 0f, 0f, 2);
                    break;
                case Ending.SmallTown:
                    _p.F = f.Move(0, -26, 0, 0.62f);
                    Hut(Palette.Red);
                    break;
                case Ending.Fossils:
                    _p.Circle(0, 0, 60, Palette.Hex(0x8A5A44));
                    _p.Line(-18, -18, 18, 18, 7, Palette.Bone);
                    _p.Circle(-25, -15, 9, Palette.Bone);
                    _p.Circle(-15, -25, 9, Palette.Bone);
                    _p.Circle(25, 15, 9, Palette.Bone);
                    _p.Circle(15, 25, 9, Palette.Bone);
                    break;
                case Ending.Pressure:
                    _p.F = f.Move(0, -28, 0, 0.34f);
                    Volcano(0f, false);
                    _p.F = f.Move(0, 10, 0, 0.36f);
                    Rock();
                    break;
                case Ending.Bullseye:
                    _p.Circle(0, 0, 34, Palette.Red);
                    _p.Circle(0, 0, 24, Palette.Cream);
                    _p.Circle(0, 0, 13, Palette.Red);
                    break;
                case Ending.Glass:
                    _p.F = f.Move(-10, -24, 0, 0.8f);
                    Shard(-8, 54);
                    _p.F = f.Move(12, -24, 0, 0.8f);
                    Shard(10, 72);
                    break;
                case Ending.Snowball:
                    for (int i = 0; i < 3; i++) {
                        float a = i * MathF.PI / 3f + MathF.PI / 2f;
                        _p.Line(MathF.Cos(a) * 32, MathF.Sin(a) * 32, -MathF.Cos(a) * 32, -MathF.Sin(a) * 32, 4.5f, Palette.Water);
                    }
                    _p.Hoop(0, 0, 16, 5, Palette.Water);
                    break;
                case Ending.FishBowl:
                    _p.F = f.Move(4, 0, 0, 1.35f);
                    Fish(0f);
                    break;
                case Ending.DustBowl:
                    _p.Oval(0, -20, 36, 10, Palette.Sand);
                    _p.Line(0, -20, 0, 26, 8, Palette.LeafDark);
                    _p.Line(0, -4, 18, -2, 5, Palette.LeafDark);
                    _p.Line(18, -2, 18, 12, 5, Palette.LeafDark);
                    _p.Line(0, 4, -18, 6, 5, Palette.LeafDark);
                    _p.Line(-18, 6, -18, 20, 5, Palette.LeafDark);
                    break;
                default:
                    _p.F = f.Move(0, -30, 0, 0.7f);
                    Rock();
                    break;
            }
            _p.F = f;
        }

        private readonly Pen _p;
        private readonly ShapePath _cone, _coneShade, _hill, _flame, _bolt;
    }
}
