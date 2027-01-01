using System;
using Apos.Shapes;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>A mouse, a cat, and everything that looks like something else once there's a light on it.</summary>
    public class ShadowSprites {
        public ShadowSprites(Pen pen, Sprites art, ShapeFont font) {
            _p = pen;
            _art = art;
            _parcel = new ParcelSprites(pen, art, font);
            _fridge = new FridgeSprites(pen, art);
            _zoo = new ZooSprites(pen, art);
        }

        private static readonly Color Leather = Palette.Hex(0x9C5B3C), LeatherDark = Palette.Hex(0x6E3A2E), Rubber = Palette.Hex(0xF06A9B), RubberDark = Palette.Hex(0xC9457A), Metal = Palette.Hex(0x3FB5A8), MetalDark = Palette.Hex(0x2A8A80);

        /// <summary>It stands on its sole, with the toe on the left. 130 wide and 130 tall.</summary>
        public void Boot() {
            _p.Box(22, 76, 54, 104, Leather, 10);
            _p.Oval(-22, 34, 44, 28, Leather);
            _p.Box(0, 24, 90, 32, Leather, 8);
            _p.Box(-6, 8, 120, 16, LeatherDark, 6);
            _p.Box(36, 0, 32, 20, LeatherDark, 4);
            _p.Box(22, 124, 62, 16, LeatherDark, 6);
            if (_p.IsFlat) return;
            for (int i = 0; i < 3; i++) _p.Line(-6, 56 + i * 20, 16, 60 + i * 20, 3.5f, Palette.Cream);
            _p.Oval(-34, 44, 12, 7, Color.Lerp(Leather, Color.White, 0.3f), 0.4f);
        }
        /// <summary>A pair that stands up, 120 wide and 116 tall.</summary>
        public void Gloves(float t = 0f) {
            for (int i = -1; i <= 1; i += 2) {
                Frame f = _p.F;
                _p.F = f.Move(i * 30, 0, i * 0.12f, 1f, i < 0);
                _p.Box(0, 12, 42, 28, RubberDark, 8);
                _p.Box(0, 42, 44, 46, Rubber, 16);
                for (int k = 0; k < 3; k++) _p.Line(-13 + k * 13, 60, -15 + k * 15, 98 - MathF.Abs(k - 1) * 8, 7.5f, Rubber);
                _p.Line(18, 40, 34, 60, 7.5f, Rubber);
                if (!_p.IsFlat) _p.Oval(-8, 46, 5, 11, Color.Lerp(Rubber, Color.White, 0.45f));
                _p.F = f;
            }
        }
        /// <summary>Held at the bottom, 190 tall.</summary>
        public void Duster(float t = 0f) {
            _p.Line(0, 4, 0, 78, 7, LeatherDark);
            ReadOnlySpan<uint> colors = [0x8A62C8, 0x3F9BE0, 0x54BF6F, 0xF2C14E, 0xF5803A];
            for (int i = 0; i < 9; i++) {
                float a = (i - 4) * 0.24f + 0.02f * MathF.Sin(t * 2f + i);
                float x = MathF.Sin(a) * 66, y = 88 + MathF.Cos(a) * 62;
                _p.Oval(x, y, 15, 42, Palette.Hex(colors[i % 5]), -a);
            }
            _p.Circle(0, 84, 15, LeatherDark);
        }

        public void Stool() {
            for (int i = -1; i <= 1; i += 2) _p.Line(i * 44, 110, i * 60, 4, 8, Palette.Hex(0x8A4B38));
            _p.Line(-50, 48, 50, 48, 6, Palette.Hex(0x6E3A2E));
            _p.Box(0, 120, 136, 24, Palette.Hex(0xB5744A), 10);
        }
        /// <summary>It stands on the floor and points to the left, 190 tall.</summary>
        public void Lamp(float on) {
            _p.Oval(16, 10, 50, 13, MetalDark);
            _p.Line(20, 14, 48, 84, 7, MetalDark);
            _p.Line(48, 84, 6, 142, 7, MetalDark);
            _p.Circle(48, 84, 11, Metal);
            Color bulb = Color.Lerp(Palette.Hex(0xB9C3D6), Palette.Hex(0xFFF1B8), on);
            _p.Circle(-36, 136, 23, bulb);
            _p.Triangle(18, 168, -46, 178, -26, 92, Metal, 10);
            _p.Triangle(18, 168, 8, 124, -26, 92, Metal, 10);
            if (!_p.IsFlat) _p.Circle(2, 146, 8, Palette.LavaHot);
        }

        public void Cheese() => _fridge.Cheese();
        public void Plate() => _p.Oval(0, 4, 80, 11, Palette.Hex(0xDAD5E6));
        /// <summary>Looks to the left.</summary>
        public void Mouse(float t, ZooSprites.Mood mood) => _zoo.Mouse(t, mood, false);
        /// <summary>Looks to the right, on all fours.</summary>
        public void Runner(float t, float run) => _fridge.Mouse(t, run, 0f, FridgeSprites.Rodent.Hungry);

        /// <summary>She lies there with her head on the left.</summary>
        /// <param name="peek">One eye opens, from 0 to 1.</param>
        public void Sleeper(float t, float peek) {
            _parcel.Cat(t, ParcelSprites.Mood.Asleep);
            if (peek < 0.05f || _p.IsFlat) return;
            Frame f = _p.F;
            _p.F = f.Move(-84, 94 + MathF.Sin(t * 1.7f) * 2.4f, 0.12f);
            _p.Circle(25, 8, 15 * peek, Palette.Hex(0xBFE86A));
            _p.Oval(25, 8, 5 * peek, 12 * peek, Palette.Ink);
            _p.F = f;
        }
        public void Runs(float t, ParcelSprites.Mood mood) => _parcel.Cat(t, mood, 0f, null, 1f);
        public void Sitter(float t, ParcelSprites.Mood mood) => _parcel.Sitting(t, mood);
        public void Head(float t, ParcelSprites.Mood mood) => _parcel.CatHead(t, mood);

        /// <summary>What the wall shows, in one color. The ground is at 0, and it's up to 330 tall.</summary>
        public void Shade(float t, Shadow what, bool isMouse, Color c) {
            if (isMouse) {
                float bob = MathF.Sin(t * 3f) * 3f;
                _p.Oval(20, 96, 92, 96, c);
                for (int i = -1; i <= 1; i += 2) _p.Circle(-26 + i * 74, 262 + bob, 52, c);
                _p.Oval(-26, 196 + bob, 88, 74, c);
                _p.Circle(-118, 184 + bob, 15, c);
                _p.Arc(120, 60, -1.3f, 1.8f, 62, 9, c);
                for (int i = 0; i < 2; i++) _p.Line(-90, 186 + i * 14 + bob, -160, 200 + i * 34 + bob, 2.5f, c);
                return;
            }
            float s = MathF.Sin(t * 5f);
            switch (what.HasBoot, what.HasGloves, what.HasDuster) {
                case (true, true, true):
                    // A dog, in the middle of a bark.
                    float bark = MathF.Max(0f, MathF.Sin(t * 7f)) * 16f;
                    _p.Oval(66, 104, 110, 66, c);
                    for (int i = 0; i < 4; i++) _p.Box(-10 + i * 52, 42, 30, 96, c, 12);
                    _p.Box(-36, 158, 84, 120, c, 36, 0.25f);
                    _p.Oval(-62, 226, 66, 54, c);
                    _p.Box(-134, 226 + bark * 0.4f, 112, 38, c, 16, -0.08f);
                    _p.Box(-122, 192 - bark, 90, 24, c, 11, 0.14f);
                    for (int i = 0; i < 2; i++) _p.Triangle(-92 + i * 50, 262, -50 + i * 50, 258, -62 + i * 58, 334, c, 8);
                    for (int i = 0; i < 4; i++) _p.Oval(182 + i * 9, 186 + i * 16, 17, 46, c, -0.9f + i * 0.32f + 0.1f * s);
                    for (int i = 0; i < 3; i++) _p.Triangle(-164 + i * 26, 212 + bark * 0.3f, -150 + i * 26, 212 + bark * 0.3f, -157 + i * 26, 198 + bark * 0.3f, c, 1);
                    break;
                case (true, true, false):
                    _p.Oval(36, 84, 92, 84, c);
                    _p.Oval(-44, 166, 58, 50, c);
                    for (int i = -1; i <= 1; i += 2) _p.Oval(-38 + i * 26, 262, 19, 72, c, i * -0.14f + 0.03f * s);
                    _p.Oval(-34, 18, 56, 18, c);
                    _p.Circle(124, 76, 20, c);
                    break;
                case (true, false, true):
                    // A rooster.
                    _p.Oval(18, 126, 92, 70, c);
                    _p.Line(-46, 150, -72, 232, 30, c);
                    _p.Circle(-76, 246, 36, c);
                    _p.Triangle(-104, 262, -104, 234, -150, 252 + 4 * s, c, 4);
                    for (int i = 0; i < 3; i++) _p.Circle(-96 + i * 20, 284 - MathF.Abs(i - 1) * 7, 15, c);
                    _p.Oval(-88, 206, 13, 20, c);
                    for (int i = 0; i < 5; i++) _p.Oval(104 + i * 10, 162 + i * 22, 20, 66, c, -1.2f + i * 0.3f);
                    for (int i = -1; i <= 1; i += 2) _p.Line(14 + i * 24, 62, 10 + i * 24, 6, 7, c);
                    break;
                case (true, false, false):
                    // Someone's leg, all the way up.
                    _p.Box(50, 220, 84, 240, c, 20);
                    _p.Box(50, 90, 76, 150, c, 14);
                    _p.Oval(-22, 42, 74, 42, c);
                    _p.Box(10, 14, 170, 28, c, 10);
                    break;
                case (false, true, true):
                    // A turkey, seen from the front.
                    for (int i = 0; i < 9; i++) {
                        float a = (i - 4) * 0.37f;
                        _p.Oval(MathF.Sin(a) * 118, 128 + MathF.Cos(a) * 118, 28, 82, c, -a + 0.02f * s);
                    }
                    _p.Oval(0, 106, 92, 92, c);
                    _p.Circle(0, 214, 32, c);
                    for (int i = -1; i <= 1; i += 2) _p.Line(i * 30, 30, i * 34, 6, 8, c);
                    break;
                case (false, true, false):
                    // Two hands that flap.
                    float flap = 0.35f * s;
                    _p.Oval(0, 170, 34, 58, c);
                    _p.Circle(-4, 238, 31, c);
                    _p.Triangle(-30, 250, -28, 226, -70, 236, c, 3);
                    for (int i = -1; i <= 1; i++) _p.Line(0, 130, i * 34, 66, 13, c);
                    for (int i = -1; i <= 1; i += 2) {
                        Frame f = _p.F;
                        _p.F = f.Move(i * 14, 176, 0f, 1f, i < 0);
                        for (int k = 0; k < 4; k++) _p.Line(10, 0, 142 - k * 16, 74 - k * 32 + 120 * flap, 15, c);
                        _p.F = f;
                    }
                    break;
                case (false, false, true):
                    // A peacock.
                    for (int i = 0; i < 11; i++) {
                        float a = (i - 5) * 0.29f;
                        _p.Line(0, 90, MathF.Sin(a) * 180, 90 + MathF.Cos(a) * 180, 7, c);
                        _p.Circle(MathF.Sin(a) * 192, 90 + MathF.Cos(a) * 192, 24, c);
                    }
                    _p.Oval(0, 72, 44, 64, c);
                    _p.Line(0, 110, -6, 196, 15, c);
                    _p.Circle(-8, 206, 21, c);
                    for (int i = -1; i <= 1; i++) _p.Line(-8, 220, -8 + i * 13, 246, 3, c);
                    _p.Triangle(-26, 212, -26, 198, -50, 204, c, 2);
                    break;
                default:
                    for (int i = -1; i <= 1; i += 2) _p.Line(i * 74, 180, i * 100, 4, 14, c);
                    _p.Line(-84, 84, 84, 84, 10, c);
                    _p.Box(0, 196, 232, 40, c, 16);
                    break;
            }
        }

        private void At(float x, float y, float size, Action draw, float turn = 0f) {
            Frame f = _p.F;
            _p.F = f.Move(x, y, turn, size);
            draw();
            _p.F = f;
        }
        private static readonly Color Wall = Palette.Hex(0xFFE3A0), Dark = Palette.Hex(0x3A2B5E);
        public void Icon(Prop move) {
            switch (move) {
                case Prop.Boot:
                    At(2, -36, 0.58f, Boot);
                    break;
                case Prop.Gloves:
                    At(0, -36, 0.66f, () => Gloves());
                    break;
                case Prop.Duster:
                    At(-16, -38, 0.44f, () => Duster(), 0.35f);
                    break;
                case Prop.Near:
                    At(12, -30, 0.36f, () => Lamp(1f));
                    _p.Line(-4, -36, -24, -36, 4, Palette.Ink);
                    _p.Triangle(-24, -26, -24, -46, -38, -36, Palette.Ink, 2);
                    break;
                case Prop.Light:
                    At(6, -34, 0.38f, () => Lamp(1f));
                    for (int i = -1; i <= 1; i++) _p.Line(-24, 16 + i * 6, -38, 14 + i * 16, 3, Palette.Hex(0xE59E1F));
                    break;
                case Prop.Go:
                    At(-16, -30, 0.5f, () => Mouse(0f, ZooSprites.Mood.Happy));
                    At(16, 2, 0.36f, Cheese);
                    break;
                default:
                    At(0, -42, 0.5f, Stool);
                    At(0, 14, 0.4f, () => Mouse(0f, ZooSprites.Mood.Happy));
                    break;
            }
        }
        public void Icon(ShadowEnding ending) {
            void Show(Shadow what, float size = 0.2f, bool isMouse = false) {
                _p.Circle(0, 0, 48, Wall);
                At(2, -36, size, () => Shade(0.2f, what, isMouse, Dark));
            }
            switch (ending) {
                case ShadowEnding.BigCheese:
                    At(0, -14, 0.68f, Cheese);
                    At(-6, -44, 0.46f, () => Mouse(0f, ZooSprites.Mood.Happy));
                    break;
                case ShadowEnding.ToyBreed:
                    Show(new Shadow { HasBoot = true, HasGloves = true, HasDuster = true }, 0.11f);
                    break;
                case ShadowEnding.SomeBunny:
                    Show(new Shadow { HasBoot = true, HasGloves = true });
                    At(30, 22, 1f, () => _art.Heart(1f, Palette.Hex(0xE8507E)));
                    break;
                case ShadowEnding.WakeUpCall: Show(new Shadow { HasBoot = true, HasDuster = true }); break;
                case ShadowEnding.PussInBoot:
                    At(8, 4, 0.34f, () => Head(1f, ParcelSprites.Mood.Happy));
                    At(0, -46, 0.52f, Boot);
                    break;
                case ShadowEnding.TurkeyDinner: Show(new Shadow { HasGloves = true, HasDuster = true }, 0.24f); break;
                case ShadowEnding.BirdWatching: Show(new Shadow { HasGloves = true }, 0.24f); break;
                case ShadowEnding.PeaCocky: Show(new Shadow { HasDuster = true }, 0.24f); break;
                case ShadowEnding.Limelight: Show(new Shadow(), 0.24f); break;
                case ShadowEnding.LargerThanLife: Show(new Shadow(), 0.23f, true); break;
                case ShadowEnding.FastFood:
                    At(0, 6, 0.55f, () => Head(1f, ParcelSprites.Mood.Happy));
                    _p.Arc(6, -34, 0.6f, 3f, 14, 3, Palette.Hex(0xF2A9C4));
                    break;
                case ShadowEnding.LightSleeper:
                    At(0, -4, 0.62f, () => Head(1f, ParcelSprites.Mood.Cross));
                    break;
                case ShadowEnding.BlessYou:
                    At(8, -34, 0.68f, () => Mouse(0f, ZooSprites.Mood.Scared));
                    for (int i = 0; i < 4; i++) _p.Oval(-34 + i * 5, -14 + i * 13, 8, 4, Palette.Hex(0x3F9BE0), i * 0.7f);
                    break;
                default:
                    Show(new Shadow(), 0.2f, true);
                    At(20, -26, 0.32f, () => Head(1f, ParcelSprites.Mood.Happy));
                    break;
            }
        }

        /// <summary>For the map: a small planet with a lamp, and a bigger dog than there is.</summary>
        public void Planet(float t, float radius) {
            Frame f = _p.F;
            _p.Circle(0, 0, radius, Palette.Hex(0x6A57A5));
            if (!_p.IsFlat) {
                _p.Circle(0, 0, radius - 22, Palette.Hex(0x4F3F86));
                _p.Circle(0, 0, 86, Palette.Hex(0x382C66));
            }
            _p.F = f.Move(-42, radius - 8, -0.1f);
            _p.Circle(0, 52, 62, Wall);
            if (!_p.IsFlat) {
                _p.F = f.Move(-38, radius - 2, -0.1f, 0.3f);
                Shade(t, new Shadow { HasBoot = true, HasGloves = true, HasDuster = true }, false, Dark);
            }
            _p.F = f.Move(74, radius - 24, 0.22f, 0.5f);
            Lamp(1f);
            _p.F = f;
        }

        private readonly Pen _p;
        private readonly Sprites _art;
        private readonly ParcelSprites _parcel;
        private readonly FridgeSprites _fridge;
        private readonly ZooSprites _zoo;
    }
}
