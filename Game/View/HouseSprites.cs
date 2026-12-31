using System;
using Apos.Shapes;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>Everyone in the haunted house and their things. Most of them stand on the origin and look to the right.</summary>
    public class HouseSprites {
        public HouseSprites(Pen pen, Sprites art) {
            _p = pen;
            _art = art;

            _sheet = new ShapePath();
            _sheet.MoveTo(new Vector2(-42, -46));
            _sheet.CubicTo(new Vector2(-46, 10), new Vector2(-46, 58), new Vector2(0, 58));
            _sheet.CubicTo(new Vector2(46, 58), new Vector2(46, 10), new Vector2(42, -46));
            _sheet.CubicTo(new Vector2(34, -62), new Vector2(24, -58), new Vector2(18, -42));
            _sheet.CubicTo(new Vector2(10, -60), new Vector2(-8, -60), new Vector2(-14, -42));
            _sheet.CubicTo(new Vector2(-22, -60), new Vector2(-36, -62), new Vector2(-42, -46));
            _sheet.Close();
            _sheet.Prepare();
        }

        /// <param name="run">1 when the legs are going.</param>
        /// <param name="fright">1 with both arms up and a big open mouth.</param>
        private void Body(float t, Color shirt, Color legs, float run, float fright) {
            float step = MathF.Sin(t * 18f) * run;
            float shiver = MathF.Sin(t * 60f) * 1.5f * fright;
            _p.Line(-11, 36, -11 + step * 20, 6 + MathF.Max(0f, -step) * 14, 8, legs);
            _p.Line(11, 36, 11 - step * 20, 6 + MathF.Max(0f, step) * 14, 8, legs);
            for (int i = -1; i <= 1; i += 2) {
                float reach = MathHelper.Lerp(34, 48, fright), high = MathHelper.Lerp(48 + step * i * 14, 128, fright);
                _p.Line(i * 20, 78, i * reach + shiver, high, 7, shirt);
                _p.Circle(i * reach + shiver, high, 8, _skin);
            }
            _p.Box(0, 62, 52, 58, shirt, 20);
            _p.Circle(shiver, 114, 28, _skin);
            Face(shiver + 8, 114, fright);
        }
        private void Face(float x, float y, float fright) {
            float r = 3.6f + 2f * fright;
            _p.Eye(x - 9, y + 3, r);
            _p.Eye(x + 9, y + 3, r);
            if (fright > 0.5f) _p.Oval(x, y - 13, 6, 9, Palette.Hex(0x7A2B3A));
            else _p.Arc(x, y - 7, MathF.PI * 1.15f, MathF.PI * 1.85f, 6, 1.6f, Palette.Ink);
        }

        public void Cook(float t, float run, float fright) {
            Body(t, Palette.Cream, Palette.Hex(0x4B5A8C), run, fright);
            _p.Box(0, 52, 38, 42, Palette.Red, 8);
            _p.Box(0, 142, 46, 20, Color.White, 5);
            _p.Circle(-16, 160, 16, Color.White);
            _p.Circle(16, 160, 16, Color.White);
            _p.Circle(0, 166, 18, Color.White);
            _p.Line(-20, 136, 20, 136, 2.5f, Palette.Hex(0xD8CFE6));
        }
        /// <summary>Flat on the back, with stars going around.</summary>
        public void KnockedOut(float t) {
            Frame f = _p.F;
            _p.F = f.Move(110, 26, -1.5f);
            Cook(0f, 0f, 0f);
            _p.F = f;
            for (int i = 0; i < 3; i++) {
                float a = t * 3f + i * MathF.Tau / 3f;
                Vector2 at = f.At(MathF.Cos(a) * 42, 84 + MathF.Sin(a) * 12);
                _p.Sb.FillStar(at, 5, 13f, 6f, Palette.LavaHot, 2f, a);
            }
        }
        public void Grandpa(float t, float run, float fright, bool sitting) {
            Color gown = Palette.Hex(0x7FA8DC);
            if (sitting) {
                _p.Line(6, 42, 44, 42, 10, gown);
                _p.Line(44, 42, 46, 8, 8, _skin);
                _p.Oval(52, 6, 15, 8, Palette.Red);
                _p.Box(0, 66, 50, 58, gown, 20);
                _p.Line(16, 80, 42, 58, 7, gown);
                _p.Circle(2, 116, 27, _skin);
                Face(12, 117, 0f);
            } else {
                Body(t, gown, _skin, run, fright);
            }
            Color beard = Palette.Hex(0xE9E4F2);
            float drop = 8f * fright;
            _p.Circle(-4, 94 - drop, 13, beard);
            _p.Circle(12, 90 - drop, 15, beard);
            _p.Circle(24, 97 - drop, 9, beard);
            for (int i = 0; i < 2; i++) {
                _p.Circle(1 + i * 20, 118, 11, Palette.Hex(0x8A6A4A));
                _p.Circle(1 + i * 20, 118, 8.5f, Palette.Hex(0xE4F4F7));
                _p.Eye(3 + i * 20, 118, 3.4f + 1.5f * fright);
            }
            // The nightcap jumps when he does.
            float hat = 26f * fright;
            _p.Triangle(-28, 130 + hat, 26, 134 + hat, -30, 170 + hat, Palette.Red, 5);
            _p.Line(-27, 129 + hat, 25, 134 + hat, 7, Palette.Cream);
            _p.Circle(-36, 166 + hat, 9, Palette.Cream);
        }
        public void Kid(float t, float run, float fright) {
            Frame f = _p.F;
            _p.F = f.Move(0, 0, 0, 0.76f);
            Body(t, Palette.Hex(0x59C2A8), Palette.Hex(0x59C2A8), run, fright);
            _p.Line(-18, 70, 18, 70, 3, Palette.Hex(0x3E9C86));
            _p.Line(-20, 54, 20, 54, 3, Palette.Hex(0x3E9C86));
            Hair(0, 114);
            _p.F = f;
        }
        private void Hair(float x, float y) {
            Color hair = Palette.Hex(0x9C4A2E);
            _p.Arc(x, y, 0.5f, MathF.PI + 0.3f, 24, 8, hair);
            _p.Triangle(x - 8, y + 26, x + 12, y + 26, x + 12, y + 46, hair, 3);
            _p.Triangle(x - 20, y + 22, x, y + 26, x - 10, y + 43, hair, 3);
        }

        /// <summary>From one end of the bed to the other is 220. The pillow is on the right.</summary>
        public void Bed(float t, Kid kid) {
            Color wood = Palette.Hex(0x8A4B38), cover = Palette.Hex(0xE86A6A);
            _p.Box(108, 62, 18, 124, wood, 6);
            _p.Box(-108, 42, 16, 84, wood, 6);
            _p.Box(0, 32, 210, 24, Palette.Hex(0x6E3A2E), 5);
            _p.Box(0, 52, 206, 24, Palette.Cream, 10);
            _p.Oval(74, 72, 32, 15, Color.White);
            if (kid == GameProject.Kid.Asleep) {
                float breath = MathF.Sin(t * 1.8f) * 2f;
                _p.Circle(64, 88, 21, _skin);
                Frame f = _p.F;
                _p.F = f.Move(64, 88, 1.35f, 0.78f);
                Hair(0, 0);
                _p.F = f;
                _p.Line(50, 91, 58, 89, 1.8f, Palette.Ink);
                _p.Line(66, 89, 74, 91, 1.8f, Palette.Ink);
                _p.Box(-26, 70 + breath * 0.5f, 146, 46 + breath, cover, 20);
            } else if (kid == GameProject.Kid.Awake) {
                Frame f = _p.F;
                _p.F = f.Move(44, 30, 0, 1f, true);
                Kid(0f, 0f, 0f);
                _p.F = f;
                _p.Box(-14, 68, 166, 42, cover, 18);
            } else if (kid == GameProject.Kid.Hiding) {
                float shiver = MathF.Sin(t * 50f) * 2f;
                _p.Circle(20 + shiver, 88, 34, cover);
                _p.Box(-14 + shiver * 0.5f, 72, 170, 48, cover, 22);
                _p.Oval(24 + shiver, 82, 22, 12, Palette.Ink);
            } else {
                // It was thrown off in a hurry.
                _p.Box(-52, 68, 92, 30, cover, 14);
                _p.Circle(-66, 76, 20, cover);
            }
            if (kid != GameProject.Kid.Hiding) for (int i = 0; i < 3; i++) _p.Circle(-76 + i * 26, 68, 5, Palette.Hex(0xF6A9A0));
        }

        /// <param name="fat">1 after dinner.</param>
        public void CatSitting(float t, float fat) {
            float tail = MathF.Sin(t * 2f) * 8f;
            _p.Line(-14, 8, -40 - 20 * fat, 10, 6, _fur);
            _p.Line(-40 - 20 * fat, 10, -48 - 20 * fat, 26 + tail, 6, _fur);
            _p.Oval(0, 27 + 3 * fat, 25 + 25 * fat, 28 + 5 * fat, _fur);
            _p.Oval(8, 20 + 4 * fat, 12 + 24 * fat, 17 + 6 * fat, _belly);
            _p.Oval(12, 4, 13, 6, _fur);
            CatHead(10, 62 + 9 * fat, t, 0f);
        }
        public void CatWalking(float t, float fat) {
            float step = MathF.Sin(t * 20f) * 12f;
            _p.Line(-28, 34, -56, 58 + step * 0.4f, 6, _fur);
            _p.Line(-22, 24, -22 + step, 4, 6, _dark);
            _p.Line(-12, 24, -12 - step, 4, 6, _fur);
            _p.Line(18, 24, 18 + step, 4, 6, _dark);
            _p.Line(26, 24, 26 - step, 4, 6, _fur);
            _p.Oval(0, 34, 38, 19 + 9 * fat, _fur);
            _p.Line(-12, 50, -9, 38, 3, _dark);
            _p.Line(2, 52, 4, 40, 3, _dark);
            CatHead(38, 54, t, 0f);
        }
        /// <summary>By the fire, where nothing can go wrong.</summary>
        public void CatLoaf(float t, float fat) {
            float breath = MathF.Sin(t * 1.6f) * 1.5f;
            _p.Oval(0, 18, 38 + 8 * fat, 20 + breath + 6 * fat, _fur);
            _p.Line(-34, 8, 10, 5, 6, _dark);
            _p.Line(-14, 36 + breath, -10, 24, 3, _dark);
            _p.Line(0, 37 + breath, 3, 25, 3, _dark);
            CatHead(28, 32, t, 1f);
        }
        /// <summary>Held by the scruff of the neck, which is on the origin.</summary>
        public void CatHeld(float t) {
            float kick = MathF.Sin(t * 9f) * 5f;
            _p.Line(-8, -74, -18 + kick, -100, 6, _dark);
            _p.Line(8, -74, 14 - kick, -102, 6, _fur);
            _p.Line(-8, -84, -30, -104 - kick, 5, _fur);
            _p.Oval(0, -52, 22, 36, _fur);
            _p.Oval(4, -56, 12, 24, _belly);
            _p.Line(-12, -34, -24, -52 - kick, 6, _fur);
            _p.Line(14, -34, 26, -52 + kick, 6, _fur);
            CatHead(4, -8, t, 0f);
        }
        private void CatHead(float x, float y, float t, float sleepy) {
            _p.Triangle(x - 19, y + 6, x - 3, y + 16, x - 16, y + 30, _fur, 3);
            _p.Triangle(x + 19, y + 6, x + 3, y + 16, x + 16, y + 30, _fur, 3);
            _p.Circle(x, y, 20, _fur);
            _p.Line(x, y + 18, x, y + 10, 2.5f, _dark);
            _p.Oval(x + 5, y - 7, 9, 6, _belly);
            if (sleepy > 0.5f || MathF.Sin(t * 0.9f) > 0.985f) {
                _p.Line(x - 8, y + 2, x - 1, y + 1, 1.8f, Palette.Ink);
                _p.Line(x + 9, y + 1, x + 16, y + 2, 1.8f, Palette.Ink);
            } else {
                _p.Eye(x - 4, y + 2, 4);
                _p.Eye(x + 12, y + 2, 4);
            }
            _p.Circle(x + 5, y - 4, 2.4f, Palette.Hex(0xE8677A));
        }
        /// <summary>All you see of someone who's hiding in the dark.</summary>
        public void Eyes(float t, float apart = 11f) {
            if (MathF.Sin(t * 1.3f) > 0.97f) return;
            for (int i = -1; i <= 1; i += 2) {
                _p.Oval(i * apart, 0, 7, 8, Palette.Hex(0xFFF1B8));
                _p.Oval(i * apart + 1, 0, 2.6f, 6, Palette.Ink);
            }
        }

        /// <param name="boo">1 with its arms up.</param>
        public void Ghost(float t, float boo, bool happy = false) {
            Color sheet = Palette.Hex(0xF7F4FF), shade = Palette.Hex(0xCFC9EE);
            for (int i = -1; i <= 1; i += 2) {
                float wave = MathF.Sin(t * 5f + i) * 5f;
                _p.Line(i * 32, 4, i * MathHelper.Lerp(52, 64, boo), MathHelper.Lerp(-14, 44, boo) + wave, 10, sheet);
            }
            _p.Shape(_sheet, 0, 0, sheet);
            _p.Oval(-24, -14, 7, 24, shade);
            float look = 8f;
            _p.Oval(look - 13, 18, 6 + 2 * boo, 10 + 3 * boo, Palette.Ink);
            _p.Oval(look + 13, 18, 6 + 2 * boo, 10 + 3 * boo, Palette.Ink);
            _p.Circle(look - 11, 22, 2.6f, Palette.Cream);
            _p.Circle(look + 15, 22, 2.6f, Palette.Cream);
            _p.Oval(look - 24, 6, 6, 4, Palette.Hex(0xF7B2CC));
            _p.Oval(look + 24, 6, 6, 4, Palette.Hex(0xF7B2CC));
            if (happy) _p.Arc(look, 4, MathF.PI * 1.1f, MathF.PI * 1.9f, 9, 2.4f, Palette.Ink);
            else _p.Oval(look, -4, 5 + 7 * boo, 5 + 12 * boo, Palette.Ink);
        }
        public void Mouse(float t, float run) {
            Color grey = Palette.Hex(0xB9B4CC);
            float step = MathF.Sin(t * 26f) * 5f * run;
            _p.Line(-18, 8, -40, 12 + step, 2.5f, Palette.Hex(0xF0A5B4));
            _p.Line(-8, 4, -8 + step, 0, 3, grey);
            _p.Line(8, 4, 8 - step, 0, 3, grey);
            _p.Oval(0, 13, 21, 13, grey);
            _p.Circle(8, 27, 9, grey);
            _p.Circle(8, 27, 5, Palette.Hex(0xF0A5B4));
            _p.Circle(22, 13, 3, Palette.Hex(0xE8677A));
            _p.Eye(13, 17, 3);
        }
        public void Cheese() {
            _p.Triangle(-34, 2, 34, 2, 34, 42, Palette.Hex(0xFFD23F), 4);
            _p.Triangle(-34, 2, 34, 2, 34, 16, Palette.Hex(0xF6B52E), 4);
            _p.Circle(20, 24, 6, Palette.Hex(0xE59E1F));
            _p.Circle(4, 12, 5, Palette.Hex(0xE59E1F));
            _p.Circle(27, 9, 4, Palette.Hex(0xD98E1A));
        }
        public void Crumbs() {
            _p.Circle(-14, 3, 4, Palette.Hex(0xFFD23F));
            _p.Circle(4, 3, 3, Palette.Hex(0xF6B52E));
            _p.Circle(18, 2, 4, Palette.Hex(0xFFD23F));
        }

        /// <param name="hour">In turns of the small hand. 0 is midnight.</param>
        public void Clock(float t, float hour) {
            Color wood = Palette.Hex(0x7A3E33), light = Palette.Hex(0xA35B45);
            _p.Box(0, 10, 108, 24, wood, 5);
            _p.Box(0, 96, 82, 160, wood, 5);
            _p.Box(0, 90, 50, 120, Palette.Hex(0x3A2140), 8);
            float a = MathF.Sin(t * 2.6f) * 0.24f;
            _p.Line(0, 140, MathF.Sin(a) * 78, 140 - MathF.Cos(a) * 78, 2.5f, Palette.Hex(0xE9B872));
            _p.Circle(MathF.Sin(a) * 78, 140 - MathF.Cos(a) * 78, 13, Palette.LavaHot);
            _p.Triangle(-50, 240, 50, 240, 0, 262, light, 5);
            _p.Circle(0, ClockFace, 56, wood);
            ClockDial(hour);
        }
        public void ClockDial(float hour) {
            _p.Circle(0, ClockFace, 47, Palette.Cream);
            for (int i = 0; i < 12; i++) {
                float b = i * MathF.Tau / 12f;
                _p.Circle(MathF.Sin(b) * 38, ClockFace + MathF.Cos(b) * 38, i % 3 == 0 ? 4 : 2, Palette.Hex(0x7C6A9A));
            }
            Hand(hour * MathF.Tau, 20, 5);
            Hand(hour * MathF.Tau * 12f, 32, 3.5f);
            _p.Circle(0, ClockFace, 5.5f, Palette.Red);

            void Hand(float angle, float length, float r) => _p.Line(0, ClockFace, MathF.Sin(angle) * length, ClockFace + MathF.Cos(angle) * length, r, Palette.Ink);
        }
        public const float ClockFace = 200f;

        /// <param name="open">From 0 to 1.</param>
        /// <param name="outside">The color of what's behind it.</param>
        public void Door(float open, Color outside, Color ground, float rattle) {
            _p.Box(0, 104, 138, 210, Palette.Hex(0x6E3A2E), 8);
            _p.Box(0, 100, 112, 200, outside, 4);
            _p.Box(0, 14, 112, 28, ground, 0);
            // The hinges are on the left.
            float w = MathF.Max(14f, 112f * (1f - 0.86f * open));
            float x = -56 + w * 0.5f;
            _p.Box(x, 100, w, 200, Palette.Hex(0xB5533C), 4);
            _p.Box(x, 146, w * 0.66f, 70, Palette.Hex(0x96402F), 4);
            _p.Box(x, 56, w * 0.66f, 70, Palette.Hex(0x96402F), 4);
            _p.Circle(-56 + w * 0.86f, 98 + rattle, 8, Palette.LavaHot);
        }
        public void Fireplace(float t, float fire) {
            Color brick = Palette.Hex(0xB26558);
            _p.Box(0, 70, 150, 140, brick, 4);
            Bricks(-75, 75, 0, 140);
            _p.Box(0, 48, 96, 96, Palette.Hex(0x3A2130), 14);
            _p.Box(0, 146, 176, 20, Palette.Hex(0x7A3E33), 5);
            _p.Line(-28, 8, 26, 14, 8, Palette.Wood);
            _p.Line(28, 8, -26, 14, 8, Palette.Hex(0x6E3A2E));
            if (fire < 0.02f) return;
            Frame f = _p.F;
            _p.F = f.Move(-18, 12);
            _art.Flame(t, 0.6f * fire);
            _p.F = f.Move(20, 12);
            _art.Flame(t + 1f, 0.55f * fire);
            _p.F = f.Move(0, 12);
            _art.Flame(t + 2f, 0.85f * fire);
            _p.F = f;
        }
        /// <summary>The joints between bricks.</summary>
        public void Bricks(float left, float right, float bottom, float top, float shade = 0f) {
            Color joint = Color.Lerp(Palette.Hex(0x98503F), Palette.Ink, shade);
            int row = 0;
            for (float y = bottom + 24; y < top; y += 24, row++) {
                _p.Line(left + 2, y, right - 2, y, 1.4f, joint);
                for (float x = left + (row % 2 == 0 ? 26 : 50); x < right - 6; x += 48) _p.Line(x, y - 23, x, y - 1, 1.4f, joint);
            }
        }
        public void ChairBack() {
            _p.Box(-28, 78, 52, 136, Palette.Hex(0x3F8F7F), 22);
            _p.Box(8, 32, 92, 36, Palette.Hex(0x3F8F7F), 12);
        }
        public void ChairFront() {
            _p.Line(-34, 2, -36, 14, 5, Palette.Wood);
            _p.Line(38, 2, 40, 14, 5, Palette.Wood);
            _p.Box(4, 40, 88, 26, Palette.Hex(0x52AD9A), 13);
        }
        public void Trunk(float lid) {
            Color wood = Palette.Hex(0x9C5B3C), band = Palette.Hex(0xE9B872);
            Frame f = _p.F;
            _p.F = f.Move(60, 56, -lid * 1.1f);
            _p.Box(-60, 14, 128, 34, Palette.Hex(0xB26F4B), 14);
            _p.Box(-60, 14, 14, 34, band, 2);
            _p.F = f;
            if (lid > 0.1f) _p.Box(0, 50, 112, 14, Palette.Hex(0x3A2130), 3);
            _p.Box(0, 28, 124, 56, wood, 6);
            _p.Box(-44, 28, 10, 56, band, 1);
            _p.Box(44, 28, 10, 56, band, 1);
            _p.Box(0, 48, 22, 22, band, 4);
        }
        public void Stove(float t, bool on) {
            Color metal = Palette.Hex(0xD9DCEB);
            _p.Box(0, 52, 118, 104, metal, 6);
            _p.Box(0, 44, 84, 52, Palette.Ink, 8);
            _p.Box(0, 44, 72, 40, on ? Palette.Hex(0xE8703C) : Palette.Hex(0x3E2F55), 5);
            for (int i = -1; i <= 1; i++) _p.Circle(i * 30, 88, 6, Palette.Red);
            _p.Box(0, 106, 126, 10, Palette.Hex(0x7C6A9A), 3);
            float boil = on ? MathF.Abs(MathF.Sin(t * 7f)) * 5f : 0f;
            _p.Box(-14, 132, 72, 42, Palette.Hex(0x4F86C6), 8);
            _p.Line(-60, 142, -48, 142, 4, Palette.Hex(0x4F86C6));
            _p.Line(20, 142, 32, 142, 4, Palette.Hex(0x4F86C6));
            _p.Box(-14, 158 + boil, 80, 9, Palette.Hex(0x39659B), 4);
            _p.Circle(-14, 168 + boil, 6, Palette.Hex(0x39659B));
        }
        /// <param name="top">How high it goes.</param>
        public void Ladder(float top) {
            Color wood = Palette.Hex(0xC98A57);
            for (float y = 22; y < top; y += 36) _p.Line(-24, y, 24, y, 5, Palette.Hex(0xA86C40));
            _p.Line(-25, 6, -25, top, 6, wood);
            _p.Line(25, 6, 25, top, 6, wood);
        }
        /// <param name="drop">How far it hangs from the ceiling.</param>
        public void Lamp(float drop, float light, Color shade) {
            _p.Line(0, 0, 0, -drop, 2, Palette.Ink);
            _p.Circle(0, -drop - 26, 13, Color.Lerp(Palette.Hex(0x5B5470), Palette.Hex(0xFFF1B8), light));
            _p.Triangle(-34, -drop - 24, 34, -drop - 24, 0, -drop + 8, shade, 5);
        }
        public void Candle(float t) {
            _p.Box(0, 12, 12, 26, Palette.Cream, 2);
            _p.Oval(0, 0, 16, 5, Palette.LavaHot);
            Frame f = _p.F;
            _p.F = f.Move(0, 25);
            _art.Flame(t, 0.3f);
            _p.F = f;
        }
        public void Heart(float size, Color c) {
            _p.Circle(-7 * size, 4 * size, 9 * size, c);
            _p.Circle(7 * size, 4 * size, 9 * size, c);
            _p.Triangle(-14.5f * size, 0, 14.5f * size, 0, 0, -17 * size, c, size);
        }
        /// <summary>The one that means someone's asleep.</summary>
        public void Zed(float size, Color c) {
            _p.Line(-8 * size, 9 * size, 8 * size, 9 * size, 2.6f * size, c);
            _p.Line(8 * size, 9 * size, -8 * size, -9 * size, 2.6f * size, c);
            _p.Line(-8 * size, -9 * size, 8 * size, -9 * size, 2.6f * size, c);
        }

        /// <summary>A small house, whole or with a crack in it. It's as big as an icon.</summary>
        public void SmallHouse(bool cracked) {
            _p.Box(20, 28, 13, 28, Palette.Hex(0xB26558), 2);
            _p.Box(0, -14, 58, 46, Palette.Hex(0xF3D9A8), 3);
            _p.Triangle(-42, 8, 42, 8, 0, 42, Palette.Hex(0x5B4B8A), 4);
            _p.Box(-12, -24, 15, 26, Palette.Hex(0xB5533C), 2);
            _p.Box(13, -12, 16, 16, Palette.LavaHot, 2);
            if (!cracked) return;
            _p.Line(-2, 42, 8, 24, 3, Palette.Ink);
            _p.Line(8, 24, -6, 8, 3, Palette.Ink);
            _p.Line(-6, 8, 4, -10, 2.4f, Palette.Ink);
        }

        public void Icon(Trick trick) {
            Frame f = _p.F;
            switch (trick) {
                case Trick.Cat:
                    _p.F = f.Move(-10, -6, 0, 1.35f);
                    CatHead(5, 0, 0f, 0f);
                    break;
                case Trick.Cheese:
                    _p.F = f.Move(0, -16, 0, 0.82f);
                    Cheese();
                    break;
                case Trick.Ghost:
                    _p.F = f.Move(0, 0, 0, 0.6f);
                    Ghost(0f, 0f);
                    break;
                case Trick.Lightning:
                    _art.Icon(Power.Lightning);
                    break;
                case Trick.Rain:
                    _art.Icon(Power.Rain);
                    break;
                case Trick.Clock:
                    _p.F = f.Move(0, -ClockFace * 0.74f, 0, 0.74f);
                    ClockDial(0f);
                    break;
                case Trick.Door:
                    _p.F = f.Move(0, -34, 0, 0.32f);
                    Door(0.55f, Palette.Hex(0x38408C), Palette.Hex(0x2F3560), 0f);
                    break;
            }
            _p.F = f;
        }
        public void Icon(HouseEnding ending) {
            Frame f = _p.F;
            switch (ending) {
                case HouseEnding.Boo:
                    _p.F = f.Move(0, -2, 0, 0.62f);
                    Ghost(0f, 1f);
                    break;
                case HouseEnding.Friends:
                    _p.F = f.Move(-14, 2, 0, 0.42f);
                    Ghost(0f, 0f, true);
                    _p.F = f.Move(20, -30, 0, 0.55f, true);
                    Kid(0f, 0f, 0f);
                    _p.F = f.Move(4, 32);
                    Heart(0.6f, Palette.Red);
                    break;
                case HouseEnding.NightLight:
                    _p.F = f.Move(0, -28, 0, 0.75f);
                    _art.Bulb(true, false);
                    break;
                case HouseEnding.DeadBolt:
                    _p.Arc(0, 6, 0, MathF.PI, 15, 5, Palette.StoneDark);
                    _p.Box(0, -10, 46, 36, Palette.LavaHot, 6);
                    _p.Circle(0, -7, 6, Palette.Ink);
                    _p.Line(0, -8, 0, -19, 3, Palette.Ink);
                    break;
                case HouseEnding.FatCat:
                    _p.F = f.Move(0, -34, 0, 0.8f);
                    CatSitting(0f, 1f);
                    break;
                case HouseEnding.Snack:
                    _p.F = f.Move(4, -20, 0, 1.3f);
                    Mouse(0f, 0f);
                    break;
                case HouseEnding.PowerCut:
                    _p.F = f.Move(0, -26, 0, 1.15f);
                    Candle(0f);
                    break;
                case HouseEnding.Blanket:
                    _p.Circle(0, -8, 34, Palette.Hex(0xE86A6A));
                    _p.Box(0, -34, 80, 34, Palette.Hex(0xE86A6A), 14);
                    _p.Oval(0, -8, 23, 13, Palette.Ink);
                    _p.F = f.Move(0, -8);
                    Eyes(0f, 10);
                    break;
                case HouseEnding.HeavySleeper:
                    _p.F = f.Move(-12, -12);
                    Zed(1.5f, Palette.Ink);
                    _p.F = f.Move(18, 18);
                    Zed(0.9f, Palette.Ink);
                    break;
                default:
                    _p.F = f.Move(0, -4, 0, 0.38f);
                    _art.Sun(0f, 0f, 0f);
                    break;
            }
            _p.F = f;
        }

        private static readonly Color _skin = Palette.Hex(0xF0B98A);
        private static readonly Color _fur = Palette.Hex(0xF2994A);
        private static readonly Color _dark = Palette.Hex(0xC96F2C);
        private static readonly Color _belly = Palette.Hex(0xFFE3BF);

        private readonly Pen _p;
        private readonly Sprites _art;
        private readonly ShapePath _sheet;
    }
}
