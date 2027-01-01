using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>Two mosquitoes, a campsite, and the one who sleeps there.</summary>
    public class HoneymoonSprites {
        public HoneymoonSprites(Pen pen, Sprites art) {
            _p = pen;
            _art = art;
        }

        public enum Bug { Flying, Happy, Shocked, Burnt, Bent, Ghost, Asleep, Ill }
        public enum Camper { Asleep, Awake, Wrapped, Drenched, Sticky, Spraying, Sooty }

        /// <summary>Faces right.</summary>
        public void Mosquito(float t, bool bride, Bug mood) {
            Color body = mood switch { Bug.Burnt => Palette.Hex(0x3A2A3F), Bug.Ghost => new Color(Color.White, 0.75f), Bug.Ill => Palette.Hex(0x8FB85A), _ => bride ? Palette.Hex(0xC78BD9) : Palette.Hex(0x6FA0E8) };
            Color dark = mood switch { Bug.Burnt => Palette.Hex(0x241733), Bug.Ghost => new Color(Color.White, 0.75f), Bug.Ill => Palette.Hex(0x6A9140), _ => bride ? Palette.Hex(0x9A5CB5) : Palette.Hex(0x4673BF) };
            bool flies = mood is Bug.Flying or Bug.Happy or Bug.Shocked or Bug.Bent or Bug.Ghost;
            float flap = flies ? MathF.Sin(t * 47f + (bride ? 1f : 0f)) * 0.35f : -0.5f;
            for (int i = 0; i < 2; i++) _p.Oval(-12 - i * 13, 32, 11, 30, new Color(mood == Bug.Burnt ? Palette.Hex(0x6F6480) : Palette.Hex(0xDFF5F2), 0.85f), 0.5f + i * 0.4f + flap);
            for (int i = 0; i < 3; i++) {
                float x = -12 + i * 11, kick = flies ? MathF.Sin(t * 6f + i) * 3f : 0f;
                _p.Line(x, -8, x - 9, -22 + kick, 2.5f, dark);
                _p.Line(x - 9, -22 + kick, x - 3, -36 + kick, 2.5f, dark);
            }
            _p.Line(-4, 0, -46, -12, 11, body);
            _p.Circle(-50, -14, 8, dark);
            _p.Circle(4, 3, 16, body);
            if (!_p.IsFlat && mood is not (Bug.Ghost or Bug.Burnt)) for (int i = 0; i < 2; i++) _p.Line(-22 - i * 15, 6 - i * 4, -19 - i * 15, -14 - i * 4, 3, dark);
            _p.Circle(26, 12, 19, body);
            // The straw.
            if (mood == Bug.Bent) {
                _p.Line(40, 6, 54, 2, 3, Palette.Ink);
                _p.Line(54, 2, 50, 14, 3, Palette.Ink);
                _p.Line(50, 14, 62, 16, 3, Palette.Ink);
            } else {
                _p.Line(40, 5, 66, mood == Bug.Happy ? -14 : -4, 3, Palette.Ink);
            }
            if (bride) {
                Color veil = new(Color.White, mood == Bug.Ghost ? 0.6f : 0.9f);
                _p.Triangle(18, 32, 0, 30, -26, -2, veil, 8);
                for (int i = 0; i < 3; i++) _p.Circle(12 + i * 9, 32, 6, i == 1 ? Palette.Hex(0xFFF3DC) : Palette.Hex(0xF27CA8));
            } else {
                _p.Box(22, 32, 42, 6, Palette.Ink, 3);
                _p.Box(22, 44, 27, 25, Palette.Ink, 4);
                _p.Box(22, 36, 27, 6, Palette.Red);
            }
            if (_p.IsFlat) return;
            if (mood is Bug.Happy or Bug.Asleep) {
                float a = mood == Bug.Happy ? 0.2f : MathF.PI * 1.1f;
                _p.Arc(20, mood == Bug.Happy ? 12 : 16, a, mood == Bug.Happy ? MathF.PI - 0.2f : MathF.PI * 1.9f, 5, 2.4f, Palette.Ink);
                _p.Arc(34, mood == Bug.Happy ? 12 : 16, a, mood == Bug.Happy ? MathF.PI - 0.2f : MathF.PI * 1.9f, 5, 2.4f, Palette.Ink);
            } else if (mood is Bug.Ill or Bug.Ghost) {
                for (int i = 0; i < 2; i++) {
                    _p.Line(16 + i * 14, 18, 23 + i * 14, 11, 2.2f, Palette.Ink);
                    _p.Line(23 + i * 14, 18, 16 + i * 14, 11, 2.2f, Palette.Ink);
                }
            } else {
                float r = mood is Bug.Shocked or Bug.Burnt ? 9f : 7.5f;
                _p.Circle(20, 16, r, Color.White);
                _p.Circle(35, 16, r, Color.White);
                _p.Circle(mood == Bug.Flying ? 23 : 20, 16, 3.6f, Palette.Ink);
                _p.Circle(mood == Bug.Flying ? 38 : 35, 16, 3.6f, Palette.Ink);
            }
            if (mood == Bug.Ghost) _p.Arc(24, bride ? 52 : 70, 0f, MathF.Tau, 13, 2.5f, Palette.LavaHot);
        }

        public void Tent(bool open) {
            Color orange = Palette.Hex(0xE8853C), dark = Palette.Hex(0xB85F2E);
            _p.Triangle(-176, 0, 150, 0, 0, 262, orange, 10);
            _p.Triangle(60, 0, 190, 0, 0, 262, dark, 10);
            _p.Triangle(-78, 0, 44, 0, -4, 188, Palette.Hex(0x3A2A3F), 8);
            if (!open) _p.Triangle(-78, 0, 0, 0, -6, 188, Palette.Hex(0xF2A85F), 8);
            _p.Line(0, 262, 0, 290, 5, Palette.Wood);
            _p.Triangle(2, 294, 2, 268, 40, 280, Palette.LavaHot, 2);
        }
        public void Pond(float t) {
            _p.Oval(0, 0, 158, 46, Palette.Hex(0x1F5F86));
            _p.Oval(0, 3, 144, 37, Palette.Hex(0x3592BE));
            for (int i = 0; i < 3; i++) _p.Line(-96 + i * 74 + MathF.Sin(t + i) * 6f, -14 + i * 17 % 26, -66 + i * 74 + MathF.Sin(t + i) * 6f, -14 + i * 17 % 26, 3, Palette.WaterLight);
            _p.Oval(18, 6, 66, 18, Palette.Hex(0x3F9B58));
            _p.Triangle(18, 6, 92, -4, 88, 18, Palette.Hex(0x3592BE), 2);
            for (int i = 0; i < 2; i++) {
                float x = -124 + i * 24, sway = MathF.Sin(t * 1.2f + i) * 4f;
                _p.Line(x, 8, x + sway, 116 - i * 30, 4, Palette.Leaf);
                _p.Line(x + sway, 106 - i * 30, x + sway, 138 - i * 30, 9, Palette.Hex(0x8A4B38));
            }
        }
        /// <param name="full">How much is in its mouth, from 0 to 1.</param>
        public void Frog(float t, float full, bool licks) {
            _art.Frog(0f);
            if (_p.IsFlat) return;
            if (full > 0.02f) {
                float chew = MathF.Sin(t * 12f) * 1.5f;
                _p.Circle(30, 20, 15 * full, Palette.Hex(0x6CC24A));
                _p.Circle(-6, 20, 11 * full, Palette.Hex(0x85D463));
                _p.Oval(23, 20 + chew, 13 * full, 8 * full, Color.White);
                _p.Line(16, 12, 17, 4, 2f * full, Color.White);
                _p.Line(28, 12, 28, 6, 2f * full, Color.White);
            } else if (licks) {
                _p.Oval(24, 20, 5, 3, Palette.Hex(0xF27CA8));
            }
        }

        public void Logs() {
            for (int i = -2; i <= 2; i++) _p.Circle(i * 34, -6, 15, i % 2 == 0 ? Palette.StoneDark : Palette.Stone);
            _p.Line(-46, 8, 42, 30, 12, Palette.Hex(0x8A4B38));
            _p.Line(46, 8, -42, 30, 12, Palette.Hex(0x6E3A2E));
            _p.Circle(44, 30, 9, Palette.Hex(0xC98B5A));
            _p.Circle(-43, 30, 9, Palette.Hex(0xB5774A));
        }
        public void Bucket(bool full) {
            Color tin = Palette.Hex(0xA9B8C9), dark = Palette.Hex(0x7A8AA0);
            _p.Arc(0, 76, 0.15f, MathF.PI - 0.15f, 42, 4, dark);
            _p.Triangle(-46, 76, 46, 76, -34, 4, tin, 6);
            _p.Triangle(46, 76, 34, 4, -34, 4, tin, 6);
            if (_p.IsFlat) return;
            _p.Triangle(46, 76, 34, 4, 20, 4, dark, 5);
            _p.Triangle(46, 76, 24, 76, 20, 4, dark, 5);
            _p.Oval(0, 78, 48, 11, dark);
            _p.Oval(0, 78, 41, 7, full ? Palette.Hex(0x4FB6DC) : Palette.Hex(0x4A5670));
        }
        public void Marshmallow() {
            _p.Line(-58, -34, 34, 22, 5, Palette.Hex(0xA8633F));
            _p.Box(26, 18, 46, 40, Color.White, 13, 0.55f);
            if (_p.IsFlat) return;
            _p.Box(34, 12, 24, 30, Palette.Hex(0xF3E3DC), 10, 0.55f);
        }
        public void Bag() {
            _p.Box(0, 40, 78, 84, Palette.Hex(0xF27CA8), 14);
            _p.Box(0, 82, 86, 12, Palette.Hex(0xC9517F), 4);
            if (_p.IsFlat) return;
            _p.Box(0, 36, 54, 34, Palette.Cream, 8);
            for (int i = -1; i <= 1; i++) _p.Box(i * 15, 36, 11, 14, Color.White, 5);
        }
        public void Can() {
            _p.Box(0, 42, 52, 84, Palette.Hex(0x58C46B), 9);
            _p.Box(0, 90, 30, 16, Palette.Cream, 5);
            _p.Box(-4, 102, 16, 12, Palette.Red, 3);
            if (_p.IsFlat) return;
            _p.Box(0, 42, 52, 44, Palette.Cream);
            // Everyone can read this label.
            _p.Oval(0, 42, 10, 7, Palette.Ink);
            _p.Circle(10, 44, 5, Palette.Ink);
            _p.Line(14, 42, 19, 38, 1.6f, Palette.Ink);
            _p.Hoop(1, 42, 19, 4, Palette.Red);
            _p.Line(-12, 29, 14, 55, 2.5f, Palette.Red);
        }

        /// <summary>Hangs from the origin. Bugs love it.</summary>
        public void Lantern(float t, float on, bool broken) {
            _p.Line(0, 0, 0, -36, 4, Palette.Ink);
            _p.Triangle(-52, -74, 52, -74, 0, -34, Palette.Hex(0x43335F), 9);
            Color glass = Color.Lerp(Palette.Hex(0x4A3F73), Palette.Hex(0xC9A8FF), on);
            _p.Box(0, -138, 88, 120, glass, 12);
            _p.Box(0, -206, 108, 22, Palette.Hex(0x43335F), 8);
            if (_p.IsFlat) return;
            for (int i = -1; i <= 1; i++) _p.Line(i * 22, -92, i * 22, -184, 7, Color.Lerp(Palette.Hex(0x6F6480), Color.White, on));
            for (int i = 0; i < 4; i++) _p.Line(-42, -96 - i * 28, 42, -96 - i * 28, 2.5f, Palette.Hex(0x43335F));
            _p.Circle(0, -206, 7, broken ? Palette.Ink : on > 0.5f ? Palette.Hex(0x9BF06B) : Palette.Red);
        }

        /// <summary>In a chair with a foot up. The big toe is at <see cref="Toe"/>.</summary>
        /// <param name="sock">How far on the sock is.</param>
        /// <param name="breath">From 0 to 1.</param>
        public void Sleeper(float t, Camper mood, bool sock, float breath) {
            Color blue = Palette.Hex(0x3E6FC4), blueDark = Palette.Hex(0x2C4F96), shirt = Palette.Hex(0xC9463F), pants = Palette.Hex(0xC9A57A), skin = mood == Camper.Sooty ? Palette.Hex(0x7A5548) : Palette.Skin;
            // The stump and the chair.
            _p.Box(-176, 42, 92, 96, Palette.Hex(0x8A4B38), 10);
            _p.Oval(-176, 90, 47, 12, Palette.Hex(0xC98B5A));
            _p.Line(-40, 92, 66, 0, 7, Palette.Hex(0x9A8FA8));
            _p.Line(60, 92, -40, 0, 7, Palette.Hex(0x9A8FA8));
            _p.Line(66, 92, 128, 268, 15, blueDark);
            _p.Line(-44, 96, 70, 92, 15, blue);

            bool wrapped = mood == Camper.Wrapped;
            _p.Line(-150, 116, -52, 146, 20, skin);
            _p.Line(-70, 142, 28, 128, 30, pants);
            Foot(sock || wrapped, skin);
            _p.Line(26, 142, 78, 232, 54 + breath * 5f, shirt);
            if (!_p.IsFlat && !wrapped) {
                for (int i = 0; i < 3; i++) _p.Line(-14 + i * 30, 190 + i * 22 - 24, 62 + i * 18, 150 + i * 30 - 24, 3.5f, Palette.Hex(0x8C2B3F));
                _p.Line(6, 120, 74, 250, 3.5f, Palette.Hex(0x8C2B3F));
            }

            bool up = mood is Camper.Awake or Camper.Drenched or Camper.Sooty;
            if (!wrapped) {
                if (mood == Camper.Spraying) {
                    _p.Line(66, 226, -30, 262, 15, shirt);
                    _p.Circle(-42, 266, 17, skin);
                } else if (up) {
                    _p.Line(66, 232, 0, 322, 15, shirt);
                    _p.Circle(-4, 334, 16, skin);
                } else {
                    _p.Line(72, 226, 126, 140, 15, shirt);
                    _p.Circle(130, 128, 16, skin);
                }
            }

            Frame f = _p.F;
            _p.F = f.Move(104, 304, mood == Camper.Asleep || wrapped ? 0.28f : 0f);
            Head(t, mood, skin, breath);
            _p.F = f;
            if (!wrapped) return;
            // A burrito.
            Color wool = Palette.Hex(0xE9B872), stripe = Palette.Hex(0xC9583F);
            _p.Line(-182, 128, -178, 196, 34, wool);
            _p.Line(-170, 124, 20, 140, 40, wool);
            _p.Line(20, 150, 88, 262, 64, wool);
            if (_p.IsFlat) return;
            for (int i = 0; i < 3; i++) _p.Line(-126 + i * 46, 92 + i * 6, -132 + i * 46, 156 + i * 8, 6, stripe);
            _p.Line(-12, 212, 74, 140, 6, stripe);
            _p.Line(18, 268, 118, 196, 6, stripe);
        }
        private void Foot(bool sock, Color skin) {
            _p.Line(-180, 116, -182, 178, 23, skin);
            if (sock) {
                Color wool = Palette.Hex(0xF2C14E);
                _p.Line(-180, 124, -184, 198, 28, wool);
                _p.Line(-172, 118, -142, 122, 26, wool);
                if (_p.IsFlat) return;
                _p.Circle(-185, 208, 18, Palette.Red);
                _p.Line(-206, 166, -158, 168, 6, Palette.Red);
                _p.Line(-142, 98, -140, 146, 6, Palette.Red);
                return;
            }
            _p.Circle(Toe.X, Toe.Y, 19, skin);
            for (int i = 0; i < 3; i++) _p.Circle(-172 + i * 8, 204 - i * 8, 10 - i, skin);
            if (_p.IsFlat) return;
            _p.Oval(Toe.X - 8, Toe.Y + 9, 8, 6, Palette.Hex(0xFBDDC2), 0.7f);
        }
        private void Head(float t, Camper mood, Color skin, float breath) {
            _p.Circle(-30, -2, 12, skin);
            _p.Circle(0, 0, 45, skin);
            _p.Circle(38, 2, 12, skin);
            if (_p.IsFlat) {
                _p.Box(-4, 30, 92, 40, Palette.Cream, 18);
                return;
            }
            bool asleep = mood is Camper.Asleep or Camper.Wrapped;
            // A mustache, and the hair around the ears.
            _p.Circle(36, 18, 15, Palette.Hex(0x6B3E2E));
            if (!asleep) {
                for (int i = 0; i < 2; i++) {
                    _p.Circle(-24 + i * 30, 10, 12, Color.White);
                    _p.Circle(-28 + i * 30, 10, 4.5f, Palette.Ink);
                }
            }
            float open = asleep ? 6 + breath * 8 : mood == Camper.Spraying ? 4 : 13;
            _p.Oval(-12, -28, 12, open, Palette.Hex(0x6B2237));
            _p.Oval(-23, -15, 16, 9, Palette.Hex(0x6B3E2E), 0.25f);
            _p.Oval(1, -15, 16, 9, Palette.Hex(0x6B3E2E), -0.25f);
            _p.Circle(-14, -4, 12, Palette.Hex(0xE8967A));
            // The hat slid down.
            float hat = asleep ? 0 : 20;
            if (mood != Camper.Drenched) {
                _p.Box(2, 34 + hat, 84, 40, Palette.Hex(0x2F9A7C), 18);
                _p.Box(-18, 17 + hat, 112, 13, Palette.Hex(0x227560), 6);
            } else {
                Frame f = _p.F;
                _p.F = f.Move(4, 88, 2.9f, 1.1f);
                Bucket(false);
                _p.F = f;
            }
            if (mood != Camper.Sticky) return;
            _p.Oval(-20, -26, 30, 20, Color.White, 0.2f);
            _p.Circle(-42, 2, 13, Color.White);
            _p.Circle(10, -38, 11, Color.White);
        }
        public void Cooler() {
            _p.Box(0, 30, 104, 64, Palette.Hex(0x5AB8C4), 9);
            _p.Box(0, 66, 112, 20, Palette.Cream, 7);
            _p.Box(0, 34, 40, 10, Palette.Hex(0x3C8E9C), 4);
        }
        public void Halo(Color c, float strong) {
            for (int i = 0; i < 3; i++) _p.Circle(0, 0, 90 + i * 62, new Color(c, 0.13f * strong));
        }

        public void Icon(Romance move) {
            Frame f = _p.F;
            switch (move) {
                case Romance.Light:
                    _p.F = f.Move(0, 50, 0, 0.44f);
                    Lantern(0f, 1f, false);
                    break;
                case Romance.Can:
                    _p.F = f.Move(-14, -30, 0, 0.58f);
                    Can();
                    _p.F = f.Move(22, -30, 0, 0.16f);
                    Tent(true);
                    break;
                case Romance.Toast:
                    _p.F = f.Move(0, -38, 0, 1f);
                    _art.Flame(0f, 1f);
                    _p.F = f.Move(0, -22, 0, 0.5f);
                    Can();
                    break;
                case Romance.Fill:
                    _p.F = f.Move(0, -34, 0, 0.72f);
                    Bucket(true);
                    break;
                case Romance.Douse:
                    _p.F = f.Move(-6, -38, 0, 0.8f);
                    _art.Flame(0f, 1f);
                    _p.F = f;
                    for (int i = 0; i < 4; i++) _art.Drop(-16 + i * 13, 10 + i * 17 % 24, 8);
                    break;
                case Romance.Splash or Romance.Short:
                    _p.F = f.Move(move == Romance.Short ? -14 : 10, move == Romance.Short ? 40 : -12, 0, move == Romance.Short ? 0.36f : 0.66f);
                    if (move == Romance.Short) Lantern(0f, 0f, true);
                    else Head(0f, Camper.Asleep, Palette.Skin, 0f);
                    _p.F = f;
                    for (int i = 0; i < 3; i++) _art.Drop(8 + i * 13, 22 - i * 13 % 30, 8);
                    break;
                case Romance.Frog:
                    _p.F = f.Move(-4, -26, 0, 1.15f);
                    Frog(0f, 1f, false);
                    break;
                case Romance.Treat:
                    _p.F = f.Move(0, 0, 0, 0.78f);
                    Marshmallow();
                    break;
                default:
                    _p.F = f.Move(124, -110, 0, 0.72f);
                    Foot(true, Palette.Skin);
                    break;
            }
            _p.F = f;
        }
        public void Icon(HoneymoonEnding ending) {
            Frame f = _p.F;
            switch (ending) {
                case HoneymoonEnding.LoveAtFirstBite:
                    _p.Line(0, -50, 0, -26, 20, Palette.Skin);
                    _p.Circle(0, -12, 20, Palette.Skin);
                    _p.F = f.Move(-28, 10, 0, 0.42f);
                    Mosquito(0f, false, Bug.Happy);
                    _p.F = f.Move(28, 10, 0, 0.42f, true);
                    Mosquito(0f, true, Bug.Happy);
                    _p.F = f.Move(0, 36, 0, 0.9f);
                    _art.Heart(1f, Palette.Red);
                    break;
                case HoneymoonEnding.BrightLights:
                    _p.F = f.Move(-20, -14, 0, 0.5f);
                    Mosquito(0f, false, Bug.Ghost);
                    _p.F = f.Move(14, 12, 0, 0.5f);
                    Mosquito(0f, true, Bug.Ghost);
                    break;
                case HoneymoonEnding.ThreesACrowd:
                    _p.F = f.Move(-4, -34, 0, 1.25f);
                    Frog(0f, 0f, true);
                    _p.Box(3, 46, 30, 4, Palette.Ink, 2);
                    _p.Box(3, 54, 19, 15, Palette.Ink, 2);
                    break;
                case HoneymoonEnding.OldFlames:
                    _p.F = f.Move(0, -40, 0, 1f);
                    _art.Flame(0f, 1.15f);
                    _p.F = f.Move(0, -14, 0, 0.55f);
                    Mosquito(0f, false, Bug.Burnt);
                    break;
                case HoneymoonEnding.BugOff:
                    _p.F = f.Move(14, -34, 0, 0.66f);
                    Can();
                    _p.F = f;
                    for (int i = 0; i < 4; i++) _p.Circle(-12 - i * 9, 28 + i * 13 % 17 - 8, 7 + i * 2, new Color(Palette.Hex(0x9BE07A), 0.9f));
                    break;
                case HoneymoonEnding.ColdFeet:
                    _p.F = f.Move(112, -130, 0, 0.72f);
                    Foot(true, Palette.Skin);
                    _p.F = f.Move(-26, 20, 0, 0.45f);
                    Mosquito(0f, false, Bug.Bent);
                    break;
                case HoneymoonEnding.UnderWraps:
                    _p.Line(-4, -40, 10, 0, 32, Palette.Hex(0xE9B872));
                    _p.Line(-32, -12, 30, -34, 4, Palette.Hex(0xC9583F));
                    _p.F = f.Move(10, 20, 0, 0.55f);
                    Head(0f, Camper.Asleep, Palette.Skin, 0f);
                    break;
                case HoneymoonEnding.UnderPressure:
                    _p.Sb.FillStar(_p.F.Origin, 9, 46f * f.Scale, 28f * f.Scale, _p.IsFlat ? Palette.Ink : Palette.Lava, 2f);
                    _p.Sb.FillStar(_p.F.Origin, 9, 32f * f.Scale, 19f * f.Scale, _p.IsFlat ? Palette.Ink : Palette.LavaHot, 2f, 0.3f);
                    _p.F = f.Move(-4, -20, 0.4f, 0.42f);
                    Can();
                    break;
                case HoneymoonEnding.SlapHappy:
                    _p.F = f.Move(4, -6, 0, 0.72f);
                    Head(0f, Camper.Sticky, Palette.Skin, 0f);
                    break;
                case HoneymoonEnding.ColdShower:
                    _p.F = f.Move(0, -18, 0, 0.5f);
                    Head(0f, Camper.Drenched, Palette.Skin, 0f);
                    break;
                case HoneymoonEnding.MoodLighting:
                    _p.Circle(0, 0, 50, Palette.Hex(0x1B1636));
                    for (int i = 0; i < 2; i++) {
                        _p.Circle(-26 + i * 32, 6 - i * 10, 9, Color.White);
                        _p.Circle(-8 + i * 32, 6 - i * 10, 9, Color.White);
                        _p.Circle(-24 + i * 32, 6 - i * 10, 4, Palette.Ink);
                        _p.Circle(-6 + i * 32, 6 - i * 10, 4, Palette.Ink);
                    }
                    break;
                default:
                    _p.F = f.Move(0, 6, 0, 0.36f);
                    _art.Sun(0f, 0f, 0f);
                    _p.F = f;
                    _p.Box(0, -38, 110, 32, Palette.Hex(0x2F7150));
                    break;
            }
            _p.F = f;
        }

        /// <summary>For the map: a small planet with a tent on it.</summary>
        public void Planet(float t, float radius) {
            Frame f = _p.F;
            _p.Circle(0, 0, radius, Palette.Hex(0x3F8A5B));
            if (!_p.IsFlat) {
                _p.Circle(0, 0, radius - 24, Palette.Hex(0x2C6B52));
                _p.Circle(0, 0, 90, Palette.Hex(0x1F4F48));
            }
            _p.F = f.Move(40, radius - 14, 0, 0.42f);
            Tent(true);
            _p.F = f.Move(-78, radius - 22, 0.35f, 1.1f);
            _art.Campfire(t);
            _p.F = f.Move(-44 + MathF.Sin(t * 1.3f) * 8f, radius + 92 + MathF.Sin(t * 2.1f) * 6f, 0, 0.72f);
            Mosquito(t, false, Bug.Flying);
            _p.F = f.Move(36 + MathF.Sin(t * 1.3f + 1f) * 8f, radius + 128 + MathF.Sin(t * 2.1f + 1f) * 6f, 0, 0.72f);
            Mosquito(t, true, Bug.Flying);
            _p.F = f;
        }

        public static readonly Vector2 Toe = new(-192f, 206f);
        private readonly Pen _p;
        private readonly Sprites _art;
    }
}
