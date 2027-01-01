using System;
using Apos.Shapes;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>The plane and everyone on it. People stand on the origin and look to the right.</summary>
    public partial class FlightSprites {
        /// <summary>The floor of the cabin, its ceiling, and the floor of the hold, from the middle of the plane.</summary>
        public const float Floor = -62f, Ceiling = 178f, Hold = -226f;
        public const float DoorX = 185f, HatchX = 22f, WallX = 268f;

        public FlightSprites(Pen pen, Sprites art) {
            _p = pen;
            _art = art;

            _hull.MoveTo(new Vector2(-400, 216));
            _hull.LineTo(new Vector2(290, 216));
            _hull.CubicTo(new Vector2(420, 216), new Vector2(506, 90), new Vector2(506, -36));
            _hull.CubicTo(new Vector2(506, -170), new Vector2(430, -256), new Vector2(290, -256));
            _hull.LineTo(new Vector2(-270, -256));
            _hull.CubicTo(new Vector2(-420, -256), new Vector2(-490, -80), new Vector2(-516, 120));
            _hull.CubicTo(new Vector2(-524, 190), new Vector2(-470, 216), new Vector2(-400, 216));
            _hull.Close();
            _hull.Prepare();

            _belly.MoveTo(new Vector2(-466, -92));
            _belly.LineTo(new Vector2(502, -92));
            _belly.CubicTo(new Vector2(480, -200), new Vector2(410, -256), new Vector2(290, -256));
            _belly.LineTo(new Vector2(-270, -256));
            _belly.CubicTo(new Vector2(-376, -256), new Vector2(-434, -180), new Vector2(-466, -92));
            _belly.Close();
            _belly.Prepare();

            _tail.MoveTo(new Vector2(-500, 150));
            _tail.LineTo(new Vector2(-530, 352));
            _tail.CubicTo(new Vector2(-530, 372), new Vector2(-520, 378), new Vector2(-505, 378));
            _tail.LineTo(new Vector2(-440, 378));
            _tail.CubicTo(new Vector2(-395, 370), new Vector2(-360, 260), new Vector2(-270, 208));
            _tail.Close();
            _tail.Prepare();

            _dome.MoveTo(new Vector2(-70, 0));
            _dome.CubicTo(new Vector2(-66, 88), new Vector2(66, 88), new Vector2(70, 0));
            for (int i = 0; i < 4; i++) _dome.CubicTo(new Vector2(62 - i * 35, 14), new Vector2(43 - i * 35, 14), new Vector2(35 - i * 35, 0));
            _dome.Close();
            _dome.Prepare();
        }

        /// <summary>Behind the plane: the tail and the wing on the other side.</summary>
        public void Back() {
            _p.Shape(_tail, 0, 0, Palette.Red);
            if (_p.IsFlat) return;
            Frame f = _p.F;
            _p.F = f.Move(-466, 310, 0.1f, 1.7f);
            _art.Heart(1f, Palette.Cream);
            _p.F = f;
        }
        /// <param name="hole">How far the roof is open.</param>
        public void Hull(float t, float hole) {
            _p.Shape(_hull, 0, 0, _white);
            if (_p.IsFlat) return;
            _p.Shape(_belly, 0, 0, Palette.Red);
            _p.Box(16, -92, 968, 12, Palette.LavaHot);
            if (hole > 0.02f) {
                _p.Box(HatchX, 206, 104 * hole, 40, Palette.Ink, 6);
                for (int i = -1; i <= 1; i += 2) {
                    _p.Triangle(HatchX + i * 52 * hole, 206, HatchX + i * 84 * hole, 212, HatchX + i * 66 * hole, 254, _white, 3);
                    _p.Triangle(HatchX + i * 40 * hole, 212, HatchX + i * 62 * hole, 212, HatchX + i * 34 * hole, 238, _white, 3);
                }
            }
        }
        /// <summary>The engine in front, and the wing it hangs from.</summary>
        public void Engine(float t) {
            _p.Triangle(-130, -244, 150, -244, -190, -318, _white, 8);
            if (_p.IsFlat) return;
            _p.Box(6, -292, 120, 58, Palette.Hex(0xD9CBD6), 26);
            _p.Oval(62, -292, 14, 29, Palette.Ink);
            float turn = t * 21f;
            for (int i = 0; i < 2; i++) _p.Oval(66, -292, 4, 4 + 24 * MathF.Abs(MathF.Sin(turn + i * 1.57f)), Palette.Cream);
        }
        public void Wheels(float down) {
            if (down < 0.02f) return;
            foreach (float x in (ReadOnlySpan<float>)[-250, 270]) {
                _p.Line(x, -240, x, -240 - 66 * down, 7, Palette.Hex(0x8C88A8));
                _p.Circle(x, -240 - 72 * down, 23, Palette.Ink);
                _p.Circle(x, -240 - 72 * down, 9, Palette.Cream);
            }
        }

        /// <summary>The rooms, cut open.</summary>
        public void Rooms(Color outside, float t) {
            _p.Box(-74, (Floor + Ceiling) / 2, 684, Ceiling - Floor, _wall, 30);
            _p.Box(-74, Floor + 34, 684, 68, _wallDark, 8);
            for (int i = 0; i < 3; i++) Window(i == 0 ? -352 : i == 1 ? -232 : 100, 52, outside, t);
            // The cockpit.
            _p.Box(364, 44, 168, 212, _wall, 34);
            _p.Box(364, Floor + 34, 168, 68, _wallDark, 8);
            _p.Box(412, 78, 64, 92, outside, 24);
            _p.Box(270, (Floor + Ceiling) / 2, 16, Ceiling - Floor, _white);

            _p.Box(56, (Hold - 96) / 2 - 2, 690, -Hold - 96, Palette.Hex(0x43264C), 26);
            for (int i = 0; i < 5; i++) _p.Box(-230 + i * 142, (Hold - 96) / 2 - 2, 9, -Hold - 104, Palette.Hex(0x583560));
        }
        private void Window(float x, float y, Color outside, float t) {
            _p.Box(x, y, 66, 84, _white, 26);
            _p.Box(x, y, 50, 68, outside, 20);
            _p.Circle(x + 34 - (t * 26f + x) % 68f * 0.5f - 17, y - 12, 9, new Color(Palette.Cream, 0.35f));
        }

        /// <summary>The door that opens in the air, on the other side of the aisle.</summary>
        /// <param name="open">1 when it's all the way up.</param>
        /// <param name="pull">1 when the handle is down.</param>
        public void Exit(float open, Color outside, float t) {
            _p.Box(DoorX, 48, 118, 210, _white, 18);
            _p.Box(DoorX, 46, 98, 196, outside, 12);
            if (open > 0.02f) {
                for (int i = 0; i < 4; i++) {
                    float x = (t * 330f + i * 37f) % 98f - 49f;
                    _p.Box(DoorX - x * 0.6f, -20 + i * 46, 30, 5, new Color(Palette.Cream, 0.6f), 2.5f);
                }
            }
            float h = 196 * (1f - 0.9f * open);
            _p.Box(DoorX, 144 - h / 2, 98, h, Palette.Hex(0x8FC7C0), 12);
        }
        public void Handle(float pull) {
            _p.Box(DoorX, 92, 54, 62, Palette.Hex(0xFFE9A8), 10);
            _p.Line(DoorX - 15, 106 - 28 * pull, DoorX + 15, 106 - 28 * pull, 8, Palette.Red);
        }
        /// <summary>Two halves of a buckle, or one that's done up.</summary>
        public void Sign(float on) {
            _p.Box(0, 0, 92, 48, Palette.Ink, 12);
            if (_p.IsFlat) return;
            Color c = Color.Lerp(Palette.Hex(0x7C6B8C), Palette.LavaHot, on);
            float apart = 8f * (1f - on);
            _p.Line(-36, 0, -16 - apart, 0, 6, c);
            _p.Line(36, 0, 18 + apart, 0, 6, c);
            _p.Box(-6 - apart, 0, 20, 28, c, 5);
            _p.Box(9 + apart, 0, 12, 14, c, 3);
        }
        public void Bin(float open) {
            _p.Box(0, 0, 124, 50, _white, 14);
            _p.Box(0, 0, 108, 36, Palette.Hex(0x24505E), 8);
            if (open < 0.98f) _p.Box(0, 18 * open, 108, 36 * (1f - open), Palette.Hex(0xE6D8DC), 8);
            _p.Box(0, 24 + 3 * open, 40, 6, Palette.Red, 3);
        }
        public void CockpitDoor(float open) {
            float h = 200 * (1f - 0.92f * open);
            _p.Box(270, Floor + 200 - h / 2, 22, h, Palette.Hex(0xD9A05B), 5);
            if (open < 0.4f) _p.Circle(262, 6, 6, Palette.Ink);
        }
        /// <summary>The wheel and the blinking lights. Nobody's holding it, so it does what it wants.</summary>
        public void Controls(float t, float turn) {
            _p.Triangle(446, Floor + 4, 446, 28, 398, Floor + 4, Palette.Hex(0x33294F), 6);
            for (int i = 0; i < 3; i++) _p.Circle(438, -40 + i * 24, 6, MathF.Sin(t * (3f + i) + i * 2f) > 0f ? i == 1 ? Palette.LavaHot : Palette.Red : Palette.Hex(0x6A5A7C));
            _p.Line(418, -34, 404, 4, 5, Palette.Cream);
            Frame f = _p.F;
            _p.F = f.Move(402, 12, 0.35f + turn);
            _p.Box(0, 0, 12, 50, Palette.Cream, 6);
            _p.F = f;
        }

        public void Seat() {
            _p.Box(-17, 50, 20, 84, _seat, 9);
            _p.Box(6, 22, 58, 24, _seat, 9);
            _p.Line(6, 14, 6, 0, 6, Palette.Hex(0x33294F));
        }

        /// <summary>In a chair that rolls, which is how all of this started.</summary>
        public void Captain(float t, bool awake, bool cup = false, bool hat = true) {
            Frame f = _p.F;
            for (int i = -1; i <= 1; i++) {
                _p.Line(0, 26, i * 26, 11, 4, Palette.Hex(0x5B4A73));
                _p.Circle(i * 28, 7, 7, Palette.Ink);
            }
            _p.Box(0, 32, 9, 20, Palette.Hex(0x5B4A73));
            _p.Box(-26, 82, 17, 78, _chair, 8);
            _p.Box(0, 44, 66, 17, _chair, 8);

            _p.Line(-2, 56, 28, 55, 10, _navy);
            _p.Line(28, 55, 33, 25, 8, _navy);
            _p.Oval(40, 19, 14, 7, Palette.Ink);
            _p.Box(-4, 80, 48, 56, _shirt, 18);
            if (!_p.IsFlat) {
                _p.Triangle(12, 100, 20, 100, 17, 68, _navy, 2);
                _p.Box(-12, 98, 18, 9, _navy, 3);
                _p.Box(-12, 98, 14, 3, Palette.LavaHot, 1);
            }

            float breath = awake ? MathF.Sin(t * 47f) * 1.2f : MathF.Sin(t * 1.8f) * 2f;
            if (awake) {
                _p.Line(-6, 90, 24, 72 + breath, 7, _shirt);
                _p.Circle(27, 73 + breath, 8, Palette.Skin);
                if (cup) Cup(34, 76 + breath);
            } else {
                _p.Line(-8, 88, -12, 52, 7, _shirt);
                _p.Circle(-12, 48, 8, Palette.Skin);
            }

            _p.F = awake ? f.Move(4 + breath, 128) : f.Move(10, 119 + breath, 0.42f);
            _p.Circle(0, 0, 28, Palette.Skin);
            if (!_p.IsFlat) {
                _p.Circle(-21, -2, 9, _gray);
                if (awake) {
                    for (int i = 0; i < 2; i++) {
                        _p.Circle(2 + i * 20, 4, 9.5f, Color.White);
                        _p.Circle(4 + i * 20, 4, 3.6f, Palette.Ink);
                    }
                } else {
                    _p.Arc(1, 6, MathF.PI, MathF.Tau, 6, 1.8f, Palette.Ink);
                    _p.Arc(18, 6, MathF.PI, MathF.Tau, 6, 1.8f, Palette.Ink);
                }
                _p.Oval(5, -11, 11, 6, _gray, 0.25f);
                _p.Oval(20, -11, 11, 6, _gray, -0.25f);
            }
            if (hat) {
                if (!awake) _p.F = _p.F.Move(5, -3, 0.12f);
                CaptainHat();
            }
            _p.F = f;
        }
        /// <summary>On a head with its middle at the origin.</summary>
        public void CaptainHat() {
            _p.Box(-1, 32, 62, 22, _shirt, 11);
            _p.Box(-1, 21, 50, 12, _navy, 3);
            _p.Box(22, 16, 32, 7, Palette.Ink, 3.5f);
            if (!_p.IsFlat) _p.Circle(6, 24, 5, Palette.LavaHot);
        }
        private void Cup(float x, float y) {
            _p.Hoop(x + 10, y, 7, 3, Color.White);
            _p.Box(x, y, 19, 21, Color.White, 4);
        }

        /// <param name="run">1 when the legs are going.</param>
        /// <param name="fright">1 with both arms up.</param>
        public void Kid(float t, float run, float fright, bool cap = true) {
            _art.Body(t, Palette.LavaHot, Palette.Hex(0xD9567C), run, fright);
            if (!_p.IsFlat) {
                _p.Circle(0, 62, 11, Palette.Red);
                _p.Circle(0, 62, 5, Palette.Cream);
            }
            for (int i = -1; i <= 1; i += 2) {
                _p.Circle(-4 + i * 24, 116, 9, _red);
                _p.Circle(-6 + i * 32, 108, 8, _red);
            }
            _p.Arc(0, 114, 0.5f, MathF.PI - 0.2f, 24, 8, _red);
            if (!cap) return;
            // With a propeller on it.
            _p.Arc(0, 124, 0f, MathF.PI, 13, 13, Palette.Hex(0x4B7BE0));
            _p.Box(12, 124, 44, 7, Palette.Hex(0x4B7BE0), 3);
            _p.Line(0, 148, 0, 158, 2.5f, Palette.Cream);
            float w = 24f * MathF.Abs(MathF.Cos(t * 9f)) + 4f;
            _p.Box(0, 160, w * 2, 8, Palette.Red, 4);
        }
        /// <summary>In the seat, with a belt on.</summary>
        public void KidSitting(float t) {
            Seat();
            Frame f = _p.F;
            _p.F = f.Move(4, 18, 0, 0.8f);
            _p.Line(0, 26, 32, 26, 9, Palette.Hex(0xD9567C));
            float kick = MathF.Sin(t * 5f) * 8f;
            _p.Line(32, 26, 38 + kick, 4, 8, Palette.Hex(0xD9567C));
            _p.F = f.Move(4, 2, 0, 0.8f);
            KidTop(t);
            _p.F = f;
            _p.Line(-10, 34, 26, 32, 4.5f, Palette.Ink);
            _p.Box(12, 33, 13, 13, Palette.Cream, 3);
        }
        private void KidTop(float t) {
            _p.Box(0, 66, 52, 54, Palette.LavaHot, 20);
            _p.Circle(0, 62, 11, Palette.Red);
            _p.Circle(0, 62, 5, Palette.Cream);
            _p.Circle(0, 114, 28, Palette.Skin);
            _art.Face(8, 114, 0f);
            for (int i = -1; i <= 1; i += 2) {
                _p.Circle(-4 + i * 24, 116, 9, _red);
                _p.Circle(-6 + i * 32, 108, 8, _red);
            }
            _p.Arc(0, 114, 0.5f, MathF.PI - 0.2f, 24, 8, _red);
            _p.Arc(0, 124, 0f, MathF.PI, 13, 13, Palette.Hex(0x4B7BE0));
            _p.Box(12, 124, 44, 7, Palette.Hex(0x4B7BE0), 3);
            _p.Line(0, 148, 0, 158, 2.5f, Palette.Cream);
            _p.Box(0, 160, (24f * MathF.Abs(MathF.Cos(t * 3f)) + 4f) * 2, 8, Palette.Red, 4);
        }

        /// <summary>The coffee, on wheels.</summary>
        public void Cart(float t, bool locked, float full = 1f) {
            _p.Circle(-34, 9, 9, Palette.Ink);
            _p.Circle(34, 9, 9, Palette.Ink);
            _p.Box(0, 48, 92, 66, _white, 8);
            _p.Line(-50, 82, -50, 58, 4, Palette.Hex(0x8C88A8));
            _p.Line(-50, 82, -40, 82, 4, Palette.Hex(0x8C88A8));
            // The pot.
            _p.Box(14, 102, 38, 40, Palette.Hex(0xBFE8EC), 11);
            _p.Hoop(38, 102, 11, 4, Palette.Ink);
            _p.Box(14, 124, 26, 8, Palette.Ink, 3);
            _p.Box(-22, 90, 19, 20, Color.White, 4);
            if (_p.IsFlat) return;
            _p.Box(14, 88 + 9 * full, 32, 4 + 18 * full, Palette.Hex(0x6B3A26), 6);
            _p.Box(0, 62, 78, 16, Palette.Red, 4);
            _p.Box(0, 36, 78, 22, Palette.Hex(0xD5C6D0), 4);
            _p.Box(0, 38, 22, 5, Palette.Hex(0x8C88A8), 2);
            if (!locked) return;
            _p.Triangle(-60, 0, -42, 0, -44, 16, Palette.LavaHot, 2);
            _p.Triangle(60, 0, 42, 0, 44, 16, Palette.LavaHot, 2);
            _p.F = _p.F.Move(-40, 18);
            Padlock();
        }
        /// <summary>What keeps the coffee where it is.</summary>
        public void Padlock(bool broken = false) {
            if (broken) _p.Arc(4, 26, 0.5f, MathF.PI + 0.5f, 10, 3.5f, Palette.Cream);
            else _p.Arc(0, 18, 0f, MathF.PI, 10, 3.5f, Palette.Cream);
            _p.Box(0, 8, 34, 26, Palette.LavaHot, 6);
            _p.Circle(0, 9, 4, Palette.Ink);
            _p.Line(0, 8, 0, 2, 2, Palette.Ink);
        }

        public void Salad() {
            _p.Circle(-17, 18, 14, Palette.Leaf);
            _p.Circle(4, 24, 16, Palette.Hex(0x7ED36B));
            _p.Circle(20, 17, 12, Palette.Leaf);
            _p.Circle(-5, 26, 7, Palette.Red);
            _p.Circle(15, 26, 6, Palette.Red);
            _p.Arc(0, 16, MathF.PI, MathF.Tau, 16, 16, Color.White);
            if (!_p.IsFlat) _p.Box(0, 13, 64, 6, Palette.Hex(0x5BB9D6), 3);
        }

        /// <summary>The part in the hold. It stands on the origin.</summary>
        public void GiraffeBody(float t, float breath) {
            _p.Line(-62, 60, -86, 34 + MathF.Sin(t * 2f) * 5f, 4, _yellow);
            _p.Circle(-88, 30 + MathF.Sin(t * 2f) * 5f, 8, _brown);
            _p.Line(-40, 18, -8, 10, 10, _yellow);
            _p.Line(30, 18, 56, 10, 10, _yellow);
            _p.Circle(-4, 9, 9, _brown);
            _p.Circle(60, 9, 9, _brown);
            _p.Oval(0, 48, 66, 38 + breath, _yellow);
            if (_p.IsFlat) return;
            _p.Circle(-36, 56, 12, _brown);
            _p.Circle(-8, 68, 10, _brown);
            _p.Circle(-12, 38, 13, _brown);
            _p.Circle(20, 46, 11, _brown);
        }
        /// <summary>A neck that goes through all of these.</summary>
        public void Neck(Vector2 from, Vector2 bend, Vector2 to, float bulge = -1f) {
            const int parts = 14;
            Vector2 last = from;
            for (int i = 1; i <= parts; i++) {
                Vector2 at = Along(from, bend, to, i / (float)parts);
                _p.Line(last.X, last.Y, at.X, at.Y, 19f - 4f * i / parts, _yellow);
                last = at;
            }
            if (_p.IsFlat) return;
            for (int i = 0; i < 6; i++) {
                Vector2 at = Along(from, bend, to, 0.08f + i * 0.16f);
                _p.Circle(at.X + (i % 2 == 0 ? -6 : 7), at.Y, 7, _brown);
            }
            if (bulge is <= 0f or >= 1f) return;
            Vector2 lump = Along(from, bend, to, bulge);
            _p.Circle(lump.X, lump.Y, 31, _yellow);
            _p.Circle(lump.X, lump.Y, 20, Palette.Hex(0xC8D65A));
        }
        private static Vector2 Along(Vector2 a, Vector2 b, Vector2 c, float t) => Vector2.Lerp(Vector2.Lerp(a, b, t), Vector2.Lerp(b, c, t), t);

        public enum Mood { Curious, Asleep, Windy, Sick, Cool, Proud }
        /// <summary>The back of the head is at the origin.</summary>
        public void GiraffeHead(float t, Mood mood) {
            Color skin = mood == Mood.Sick ? Palette.Hex(0xB9CF5C) : _yellow;
            float ear = mood == Mood.Windy ? MathF.Sin(t * 31f) * 9f : MathF.Sin(t * 2.3f) * 3f;
            _p.Line(-2, 18, -6, 40, 4, skin);
            _p.Line(12, 20, 13, 42, 4, skin);
            _p.Circle(-6, 43, 7, _brown);
            _p.Circle(13, 45, 7, _brown);
            _p.Oval(-26, 18 + ear, 18, 9, skin, -0.4f);
            _p.Circle(4, 6, 24, skin);
            _p.Oval(32, -5, 25, 17, mood == Mood.Sick ? Palette.Hex(0xD9E59A) : Palette.Hex(0xFFE3A1));
            if (_p.IsFlat) return;
            _p.Circle(44, 0, 2.6f, _brown);
            switch (mood) {
                case Mood.Asleep:
                    _p.Arc(10, 14, MathF.PI, MathF.Tau, 7, 2f, Palette.Ink);
                    _p.Arc(34, -8, MathF.PI * 1.1f, MathF.PI * 1.9f, 9, 1.8f, _brown);
                    break;
                case Mood.Windy:
                    _p.Arc(10, 10, 0.2f, MathF.PI - 0.2f, 8, 2.4f, Palette.Ink);
                    _p.Line(38, -16, 4 + MathF.Sin(t * 23f) * 5f, -27 + MathF.Sin(t * 29f) * 8f, 7, Palette.Hex(0xF2708F));
                    break;
                case Mood.Sick:
                    _p.Hoop(10, 12, 8, 2.4f, Palette.Ink);
                    _p.Circle(10, 12, 2.4f, Palette.Ink);
                    _p.Circle(30, -13, 11 + MathF.Sin(t * 6f) * 2f, Palette.Hex(0xD9E59A));
                    _p.Line(28, -11, 48, -12, 2, _brown);
                    break;
                case Mood.Cool:
                    _p.Box(14, 12, 34, 16, Palette.Ink, 6);
                    _p.Line(-14, 14, 0, 14, 3, Palette.Ink);
                    _p.Line(8, 16, 16, 9, 2, Palette.Cream);
                    _p.Arc(34, -8, MathF.PI * 1.1f, MathF.PI * 1.9f, 11, 2f, _brown);
                    break;
                case Mood.Proud:
                    _p.Arc(10, 10, 0.2f, MathF.PI - 0.2f, 8, 2.4f, Palette.Ink);
                    _p.Arc(34, -6, MathF.PI * 1.05f, MathF.PI * 1.95f, 12, 2.4f, _brown);
                    break;
                default:
                    _p.Eye(10, 13, 6.5f);
                    float chew = MathF.Sin(t * 5f) * 3f;
                    _p.Line(24, -13, 46, -13 + chew, 2, _brown);
                    break;
            }
        }

        /// <summary>It flies on its own, and it's proud of it.</summary>
        public void Goose(float t, bool salad = false) {
            float flap = MathF.Sin(t * 7f);
            _p.Triangle(-40, 6, -66, 18, -62, -2, _white, 4);
            _p.Oval(0, 0, 46, 23, _white);
            _p.Line(28, 6, 52, 36, 9, _white);
            _p.Circle(56, 42, 14, _white);
            _p.Triangle(66, 47, 66, 34, 88, 38, Palette.Lava, 2);
            _p.Triangle(-22, 8, 20, 8, -20, 8 + 58 * flap, Palette.Hex(0xD9CBE0), 5);
            if (salad) {
                Frame f = _p.F;
                _p.F = f.Move(84, 8, 0, 0.7f);
                Salad();
                _p.F = f;
            }
            if (_p.IsFlat) return;
            _p.Line(44, 47, 66, 47, 2.5f, Palette.Ink);
            _p.Circle(60, 47, 7, Palette.Ink);
            _p.Circle(60, 47, 4.5f, Palette.WaterLight);
            _p.Line(38, 18, 46, 14, 5, Palette.Red);
            float tail = MathF.Sin(t * 11f) * 6f;
            _p.Line(38, 18, 10, 24 + tail, 4, Palette.Red);
        }

        /// <summary>Whatever hangs from it goes at the origin.</summary>
        public void Parachute(Color color) {
            for (int i = 0; i < 5; i++) _p.Line(-70 + i * 35, 128, 0, 0, 1.6f, Palette.Cream);
            _p.Shape(_dome, 0, 124, color);
            if (_p.IsFlat) return;
            _p.Shape(_dome, 0, 124, _white, 0.52f, 1f);
            _p.Shape(_dome, 0, 124, color, 0.2f, 1f);
        }

        /// <summary>A small one that fits in a circle with a radius of 50.</summary>
        public void Small(float size = 1f) {
            Frame f = _p.F;
            _p.F = f.Move(0, 0, 0, 0.088f * size);
            _p.Shape(_tail, 0, 0, Palette.Red);
            _p.Shape(_hull, 0, 0, _white);
            _p.Shape(_belly, 0, 0, Palette.Red);
            for (int i = 0; i < 4; i++) _p.Circle(-330 + i * 160, 62, 52, _wall);
            _p.Box(392, 66, 110, 130, _wall, 50);
            _p.Triangle(-60, -100, 170, -100, -210, -360, Palette.Hex(0xE3D3DA), 30);
            _p.F = f;
        }

        public void Cumulus(Color c) {
            _p.Box(0, 0, 250, 54, c, 27);
            _p.Circle(-52, 26, 42, c);
            _p.Circle(20, 40, 56, c);
            _p.Circle(76, 18, 34, c);
        }

        private static readonly Color _white = Palette.Hex(0xFFF1E2), _wall = Palette.Hex(0x2B7480), _wallDark = Palette.Hex(0x205A68), _seat = Palette.Hex(0x5C4FA0);
        private static readonly Color _chair = Palette.Hex(0xF0743C), _navy = Palette.Hex(0x2C2F66), _shirt = Palette.Hex(0xF4FAFF), _gray = Palette.Hex(0xE9DDD2), _red = Palette.Hex(0xC8452E);
        private static readonly Color _yellow = Palette.Hex(0xFFC64A), _brown = Palette.Hex(0xA25A2E);

        private readonly Pen _p;
        private readonly Sprites _art;
        private readonly ShapePath _hull = new(), _belly = new(), _tail = new(), _dome = new();
    }
}
