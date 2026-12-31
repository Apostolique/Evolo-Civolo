using System;
using Apos.Shapes;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>Everyone on and around the island. Most of them stand on the origin and look to the right.</summary>
    public class IslandSprites {
        public IslandSprites(Pen pen, Sprites art) {
            _p = pen;
            _art = art;

            _frond = new ShapePath();
            _frond.MoveTo(new Vector2(0, -9));
            _frond.CubicTo(new Vector2(40, 52), new Vector2(130, 48), new Vector2(182, -44));
            _frond.CubicTo(new Vector2(130, 4), new Vector2(60, 6), new Vector2(0, -9));
            _frond.Close();
            _frond.Prepare();

            _shorts = new ShapePath();
            _shorts.MoveTo(new Vector2(-54, 0));
            _shorts.LineTo(new Vector2(54, 0));
            _shorts.CubicTo(new Vector2(58, -30), new Vector2(68, -70), new Vector2(76, -100));
            _shorts.LineTo(new Vector2(14, -106));
            _shorts.LineTo(new Vector2(0, -52));
            _shorts.LineTo(new Vector2(-14, -106));
            _shorts.LineTo(new Vector2(-76, -100));
            _shorts.CubicTo(new Vector2(-68, -70), new Vector2(-58, -30), new Vector2(-54, 0));
            _shorts.Close();
            _shorts.Prepare();

            _fin = new ShapePath();
            _fin.MoveTo(new Vector2(-34, -30));
            _fin.CubicTo(new Vector2(-24, 10), new Vector2(-14, 40), new Vector2(-32, 60));
            _fin.CubicTo(new Vector2(6, 52), new Vector2(26, 14), new Vector2(34, -30));
            _fin.Close();
            _fin.Prepare();
        }

        /// <param name="bump">How big the bump on the head is, from 0 to 1.</param>
        public void Castaway(float t, float run, float fright, float bump = 0f, bool dressed = false) {
            _art.Body(t, _shirt, _pants, run, fright);
            _p.Triangle(-24, 36, -8, 36, -18, 24, _shirt, 2);
            _p.Triangle(-4, 36, 12, 36, 3, 25, _shirt, 2);
            _p.Triangle(14, 36, 26, 36, 22, 24, _shirt, 2);
            if (dressed) {
                Frame f = _p.F;
                _p.F = f.Move(0, 60, 0, 0.5f);
                Shorts();
                _p.F = f;
            }
            Hair(0, 114, fright);
            Bump(-6, 146, bump);
        }
        /// <param name="belly">1 after eating.</param>
        /// <param name="up">1 with the closest arm up.</param>
        public void Sitting(float t, float belly = 0f, float up = 0f, float bump = 0f) {
            _p.Line(4, 14, 38, 34, 9, _pants);
            _p.Line(38, 34, 50, 6, 8, _pants);
            _p.Oval(56, 5, 13, 7, Palette.Skin);
            _p.Box(0, 38, 50, 58, _shirt, 20);
            _p.Circle(12, 30, 14 + 12 * belly, _shirt);
            float wave = MathF.Sin(t * 9f) * 8f * up;
            _p.Line(14, 52, MathHelper.Lerp(38, 40, up) + wave, MathHelper.Lerp(38, 104, up), 7, _shirt);
            _p.Circle(MathHelper.Lerp(40, 42, up) + wave, MathHelper.Lerp(37, 108, up), 8, Palette.Skin);
            _p.Circle(2, 90, 28, Palette.Skin);
            _art.Face(10, 90, 0f);
            Hair(2, 90, 0f);
            Bump(-4, 122, bump);
        }
        private void Hair(float x, float y, float fright) {
            float drop = 7f * fright;
            _p.Circle(x - 10, y - 21 - drop, 13, _hair);
            _p.Circle(x + 6, y - 27 - drop, 15, _hair);
            _p.Circle(x + 21, y - 19 - drop, 10, _hair);
            if (fright > 0.5f) _p.Oval(x + 8, y - 14, 6, 8, Palette.Hex(0x7A2B3A));
            else _p.Arc(x + 9, y - 10, MathF.PI * 1.15f, MathF.PI * 1.85f, 7, 2f, Palette.Cream);
            _p.Arc(x, y, 0.75f, MathF.PI + 0.35f, 24, 9, _hair);
            _p.Triangle(x - 22, y + 18, x - 4, y + 24, x - 24, y + 42, _hair, 3);
            _p.Triangle(x - 8, y + 24, x + 12, y + 24, x + 2, y + 45, _hair, 3);
        }
        private void Bump(float x, float y, float size) {
            if (size < 0.02f) return;
            _p.Circle(x, y + 6 * size, 11 * size, Palette.Hex(0xF08A7B));
            _p.Box(x, y + 11 * size, 18 * size, 6 * size, Palette.Cream, 2, 0.6f);
        }
        /// <summary>On the back, with the feet at the left end and the head at the right one.</summary>
        public void Asleep(float t, float belly, bool hat = true) {
            float breath = MathF.Sin(t * 1.8f) * 2f;
            _p.Line(-74, 9, -20, 12, 8, _pants);
            _p.Line(-68, 13, -24, 24, 8, _pants);
            _p.Oval(-80, 18, 7, 13, Palette.Skin);
            _p.Box(4, 18, 66, 32 + breath, _shirt, 15);
            _p.Oval(-2, 28 + breath, 25 + 6 * belly, 10 + 22 * belly, _shirt);
            _p.Circle(-2, 34 + breath + 21 * belly, 8, Palette.Skin);
            _p.Circle(56, 24, 27, Palette.Skin);
            _p.Circle(40, 32, 12, _hair);
            _p.Circle(37, 21, 12, _hair);
            _p.Arc(56, 24, -MathF.PI * 0.75f, 0.5f, 23, 8, _hair);
            if (!hat) {
                _p.Line(52, 42, 52, 34, 2, Palette.Ink);
                _p.Line(66, 42, 66, 34, 2, Palette.Ink);
                return;
            }
            // Straw, right on the face.
            _p.Oval(58, 47, 38, 7, Palette.Hex(0xD9A441), -0.1f);
            _p.Box(60, 57, 40, 20, Palette.Hex(0xF0C869), 9, -0.1f);
            _p.Box(59, 51, 40, 6, Palette.Red, 1, -0.1f);
        }
        /// <summary>After the barrel.</summary>
        public void Flat(float t) {
            _p.Box(0, 4, 172, 9, _shirt, 4);
            _p.Box(-62, 4, 52, 9, _pants, 4);
            _p.Oval(70, 5, 36, 7, Palette.Skin);
            _p.Oval(48, 6, 17, 7, _hair);
            _p.Circle(66, 8, 2.6f, Palette.Ink);
            _p.Circle(82, 8, 2.6f, Palette.Ink);
            float up = MathF.Sin(t * 2f) * 3f;
            _p.Line(12, 6, 20, 32 + up, 4, Palette.Skin);
            _p.Box(21, 48 + up, 30, 22, Color.White, 3);
            _p.Line(14, 48 + up, 28, 48 + up, 2, Palette.Ink);
        }

        /// <summary>It lost its shell and it's not happy about it.</summary>
        /// <param name="up">1 with the claws up.</param>
        public void Crab(float t, float up, bool rope = false) {
            float snap = MathF.Max(0f, MathF.Sin(t * 5f)) * 0.5f + 0.15f;
            for (int i = 0; i < 3; i++) _p.Line(-6 + i * 11, 14, -14 + i * 16, 1, 3.5f, _shellDark);
            // The part that should be in a shell.
            _p.Circle(-26, 17, 15, Palette.Hex(0xF9C3B0));
            _p.Circle(-41, 24, 11, Palette.Hex(0xF9C3B0));
            _p.Circle(-50, 34, 7, Palette.Hex(0xF9C3B0));
            _p.Oval(-28, 17, 14, 8, Palette.Leaf, 0.5f);
            _p.Line(-38, 12, -20, 23, 1.6f, Palette.LeafDark);
            _p.Oval(4, 20, 25, 17, _shell);
            CrabFace(12, 30, t);
            Claw(-2, 16, 40, MathHelper.Lerp(18, 62, up), snap);
            Claw(16, 14, 58, MathHelper.Lerp(12, 54, up), snap);
            if (rope) {
                _p.Line(56, 60, 78, 40, 3.5f, Palette.Sand);
                _p.Line(78, 40, 74, 18, 3.5f, Palette.Sand);
            }
        }
        /// <summary>The bottle is on its side, and the cork is long gone.</summary>
        public void CrabAtHome(float t) {
            for (int i = 0; i < 3; i++) _p.Line(6 + i * 10, 12, 0 + i * 15, 0, 3.5f, _shellDark);
            Frame f = _p.F;
            _p.F = f.Move(30, 26, -_side);
            Glass(0f);
            _p.F = f;
            _p.Oval(16, 22, 18, 15, _shell);
            CrabFace(18, 31, t);
            Claw(18, 14, 46, 12, 0.2f);
            _p.Box(-40, 40, 12, 12, Palette.LavaHot, 2);
            _p.Line(-40, 34, -40, 46, 1.4f, Palette.Ink);
            _p.Line(-46, 40, -34, 40, 1.4f, Palette.Ink);
        }
        private void CrabFace(float x, float y, float t) {
            for (int i = 0; i < 2; i++) {
                float sway = MathF.Sin(t * 2f + i) * 2f;
                _p.Line(x - 9 + i * 16, y - 4, x - 10 + i * 18 + sway, y + 13, 2.6f, _shell);
                _p.Circle(x - 10 + i * 18 + sway, y + 17, 7, Palette.Cream);
                _p.Eye(x - 9 + i * 18 + sway, y + 17, 4);
            }
            _p.Arc(x, y - 7, MathF.PI * 1.15f, MathF.PI * 1.85f, 6, 1.6f, Palette.Ink);
        }
        private void Claw(float x1, float y1, float x, float y, float open) {
            _p.Line(x1, y1, x, y - 8, 4, _shellDark);
            _p.Circle(x, y, 11, _shell);
            _p.Line(x + 2, y + 4, x + 8 - open * 14, y + 21, 5, _shell);
            _p.Line(x + 6, y - 2, x + 18 + open * 6, y + 14 - open * 8, 4, _shell);
        }

        /// <summary>Standing up, with a cork.</summary>
        public void Bottle(float full = 1f, bool cork = true) {
            Glass(full);
            if (cork) _p.Box(0, 80, 13, 14, Palette.Hex(0xC98A57), 3);
        }
        private void Glass(float full) {
            var glass = Palette.Hex(0x7FD6B0);
            _p.Box(0, 26, 42, 52, glass, 12);
            _p.Box(0, 60, 17, 30, glass, 5);
            _p.Box(0, 74, 22, 7, Palette.Hex(0x56B08C), 3);
            if (full > 0.02f) _p.Box(0, 5 + 18 * full, 32, 36 * full, Palette.Hex(0xE08A3C), 8);
            _p.Line(-12, 20, -12, 38, 2.5f, Color.White);
            if (full > 0.02f) _p.Box(3, 24, 24, 17, Palette.Cream, 3);
            if (full > 0.02f) {
                for (int i = 0; i < 3; i++) _p.Line(-3 + i * 6, 20, -3 + i * 6, 28, 1.4f, Palette.Ink);
            }
        }

        public void Coconut() {
            _p.Circle(0, 24, 25, Palette.Hex(0x7A4A36));
            _p.Arc(0, 24, 2f, 3.6f, 17, 2.5f, Palette.Hex(0x9A6449));
            _p.Circle(4, 30, 3.6f, Palette.Hex(0x40242A));
            _p.Circle(15, 30, 3.6f, Palette.Hex(0x40242A));
            _p.Circle(10, 20, 3.6f, Palette.Hex(0x40242A));
        }
        public void HalfCoconut() {
            _p.Arc(0, 20, MathF.PI, MathF.Tau, 11, 11, Palette.Hex(0x7A4A36));
            _p.Oval(0, 20, 22, 8, Color.White);
            _p.Oval(0, 20, 15, 5, Palette.Hex(0xDDE9EE));
        }
        /// <summary>Someone painted a face on it.</summary>
        public void Friend(float t) {
            Coconut();
            _p.Oval(5, 24, 19, 17, Palette.Cream);
            _p.Eye(-1, 29, 4);
            _p.Eye(13, 29, 4);
            _p.Arc(6, 21, MathF.PI * 1.1f, MathF.PI * 1.9f, 8, 2.2f, Palette.Red);
            for (int i = -1; i <= 1; i++) _p.Line(i * 5, 47, i * 13 + MathF.Sin(t * 2f + i) * 2f, 64, 3, Palette.Leaf);
        }

        /// <summary>The waist is on the origin.</summary>
        /// <param name="wind">Pushes the legs to one side.</param>
        public void Shorts(float t = 0f, float wind = 0f) {
            float sway = MathF.Sin(t * 3f) * 0.03f + wind * 0.22f;
            Frame f = _p.F;
            _p.F = f.Move(0, 0, sway);
            _p.Shape(_shorts, 0, 0, Palette.Red);
            foreach (Vector2 dot in _dots) _p.Circle(dot.X, dot.Y, 8, Palette.Cream);
            _p.Box(0, -5, 114, 13, Palette.Hex(0xB92E3A), 4);
            _p.F = f;
        }
        public void Barrel(float turn) {
            _p.Circle(0, 0, 42, Palette.Hex(0x6E3A2E));
            _p.Circle(0, 0, 35, Palette.Hex(0xB2734B));
            for (int i = 0; i < 3; i++) {
                float a = turn + i * MathF.PI / 3f, x = MathF.Cos(a) * 32, y = -MathF.Sin(a) * 32;
                _p.Line(-x, -y, x, y, 1.6f, Palette.Hex(0x8A5236));
            }
            _p.Hoop(0, 0, 42, 5, Palette.StoneDark);
            _p.Circle(MathF.Cos(turn) * 19, -MathF.Sin(turn) * 19, 6, Palette.Hex(0x4A2A2A));
        }
        /// <summary>It used to be a door. The top of it is on the origin.</summary>
        public void Raft() {
            _p.Box(0, -9, 216, 20, Palette.Hex(0xA35B45), 4);
            _p.Box(-52, -8, 78, 9, Palette.Hex(0x7A3E33), 2);
            _p.Box(44, -8, 78, 9, Palette.Hex(0x7A3E33), 2);
            _p.Circle(94, 5, 8, Palette.LavaHot);
            _p.Line(94, -4, 94, 4, 3, Palette.StoneDark);
        }
        public const float Mast = 196f;
        public void Pole() {
            _p.Line(0, -4, 0, Mast, 6, Palette.Wood);
            _p.Line(-58, Mast - 18, 58, Mast - 18, 4.5f, Palette.Hex(0xA86C40));
        }
        /// <summary>What keeps the barrel under the raft.</summary>
        public void Ropes(float x) {
            _p.Line(x - 22, 2, x - 22, -52, 4, Palette.Sand);
            _p.Line(x + 22, 2, x + 22, -52, 4, Palette.Sand);
        }

        /// <param name="bend">How far to the side the top is.</param>
        /// <param name="burnt">1 when there's only a stick left.</param>
        public void Palm(float t, float bend, int coconuts, float burnt = 0f) {
            Color bark = Color.Lerp(Palette.Hex(0xA8714A), Palette.Hex(0x3A2430), burnt);
            Color ring = Color.Lerp(Palette.Hex(0x855337), Palette.Hex(0x2A1B26), burnt);
            const int parts = 11;
            Vector2 last = Trunk(0f, bend);
            for (int i = 1; i <= parts; i++) {
                Vector2 now = Trunk(i / (float)parts, bend);
                _p.Line(last.X, last.Y, now.X, now.Y, 19 - i * 0.6f, bark);
                last = now;
            }
            for (int i = 1; i < parts; i++) {
                Vector2 now = Trunk(i / (float)parts, bend);
                _p.Line(now.X - 12, now.Y - 3, now.X + 10, now.Y + 4, 2.4f, ring);
            }

            Frame f = _p.F;
            Vector2 top = Trunk(1f, bend);
            if (burnt > 0.5f) {
                for (int i = 0; i < 4; i++) {
                    float a = 0.5f + i * 0.7f;
                    _p.Line(top.X, top.Y, top.X + MathF.Cos(a) * 50, top.Y + MathF.Sin(a) * 40 - 8, 3.5f, ring);
                }
                return;
            }
            float sway = MathF.Sin(t * 1.3f) * 0.04f - bend * 0.0016f;
            Leaf(-0.75f, 0.92f, true, Palette.LeafDark);
            Leaf(-0.75f, 0.92f, false, Palette.LeafDark);
            Leaf(0.75f, 0.86f, true, Palette.LeafDark);
            Leaf(0.75f, 0.86f, false, Palette.LeafDark);
            Leaf(0f, 1.04f, true, Palette.Leaf);
            Leaf(0f, 1.04f, false, Palette.Leaf);
            Leaf(0.42f, 0.98f, true, Palette.Hex(0x55C97E));
            Leaf(0.42f, 0.98f, false, Palette.Hex(0x55C97E));
            _p.F = f;
            _p.Circle(top.X, top.Y - 2, 15, Palette.LeafDark);
            for (int i = 0; i < coconuts; i++) {
                Vector2 at = Nut(i, bend);
                _p.F = f.Move(at.X, at.Y, 0, 0.92f);
                Coconut();
            }
            _p.F = f;

            void Leaf(float angle, float size, bool left, Color c) {
                _p.F = f.Move(top.X, top.Y, (left ? angle : -angle) + sway, size, left);
                _p.Shape(_frond, 0, 0, c);
            }
        }
        private static Vector2 Trunk(float p, float bend) => new(-104f * p * p + bend * p * p, 318f * p);
        /// <summary>Where a coconut hangs, from the foot of the tree.</summary>
        public static Vector2 Nut(int i, float bend) => Trunk(1f, bend) + new Vector2(i == 0 ? -30f : 16f, -56f + i * 6f);

        public void Fin() => _p.Shape(_fin, 0, 0, _shark);
        /// <summary>Head out of the water.</summary>
        /// <param name="open">How open the mouth is.</param>
        public void Shark(float t, float open, bool happy = false) {
            Frame f = _p.F;
            Color belly = Palette.Hex(0xE4ECF5);
            _p.F = f.Move(-96, 22, -0.45f);
            Fin();
            _p.F = f;
            _p.Line(-70, -40, -14, 22, 52, _shark);
            _p.Line(-44, -60, 4, 0, 36, belly);
            if (open > 0.05f) _p.Triangle(-6, 14, 84, 34 + 34 * open, 74, 4 - 22 * open, Palette.Hex(0x7A2B3A), 6);
            _p.Line(-10, 34, 86, 40 + 38 * open, 25, _shark);
            _p.Line(-4, 4, 72, 6 - 28 * open, 15, belly);
            for (int i = 0; i < 4; i++) {
                float x = 24 + i * 18, y = 19 + (x + 10) / 96f * 38f * open;
                _p.Triangle(x - 8, y + 2, x + 8, y + 3, x + 1, y - 13, Color.White, 1);
            }
            if (happy) _p.Arc(20, 56, 0.2f, MathF.PI - 0.2f, 8, 3, Palette.Ink);
            else _p.Eye(20, 56, 8);
            _p.Line(-34, 14, -40, -6, 2.5f, Palette.Hex(0x5C7391));
            _p.Line(-46, 12, -52, -8, 2.5f, Palette.Hex(0x5C7391));
        }

        /// <param name="fly">1 with the wings going.</param>
        public void Gull(float t, float fly, float squawk) {
            Color wing = Palette.Hex(0xA9B4CE);
            if (fly < 0.5f) {
                _p.Line(-3, 12, -3, 0, 2.2f, Palette.Lava);
                _p.Line(6, 12, 6, 0, 2.2f, Palette.Lava);
            }
            _p.Triangle(-20, 24, -42, 26, -22, 16, wing, 3);
            _p.Oval(0, 22, 25, 15, Color.White, 0.15f);
            _p.Circle(19, 40, 13, Color.White);
            _p.Triangle(30, 43, 30, 37, 48, 40 + 5 * squawk, Palette.LavaHot, 2);
            if (squawk > 0.1f) _p.Triangle(30, 38, 30, 34, 45, 34 - 8 * squawk, Palette.Lava, 2);
            _p.Eye(23, 43, 3.4f);
            if (fly > 0.5f) {
                float flap = MathF.Sin(t * 14f) * 34f;
                _p.Line(-4, 26, -18, 34 + flap, 8, wing);
                _p.Line(-18, 34 + flap, -42, 32 + flap * 1.3f, 6, wing);
            } else {
                _p.Oval(-6, 23, 20, 9, wing, 0.12f);
            }
        }
        public void Fish(float t, Color c) {
            float flap = MathF.Sin(t * 8f) * 5f;
            _p.Triangle(-18, 0, -36, 12 + flap, -36, -12 + flap, c, 3);
            _p.Oval(0, 0, 24, 14, c);
            _p.Eye(11, 3, 3.6f);
        }
        /// <summary>Very far away.</summary>
        public void Ship(float t) {
            _p.Triangle(-74, 24, -48, 0, -48, 24, Palette.Hex(0xB23A48), 2);
            _p.Triangle(74, 24, 50, 0, 50, 24, Palette.Hex(0xB23A48), 2);
            _p.Box(0, 12, 102, 26, Palette.Hex(0xB23A48), 2);
            _p.Box(4, 34, 82, 20, Palette.Cream, 3);
            _p.Box(20, 56, 18, 28, Palette.LavaHot, 2);
            _p.Box(20, 66, 18, 7, Palette.Ink);
            for (int i = 0; i < 4; i++) {
                float wave = MathF.Sin(t * 10f + i * 1.7f) * 5f;
                _p.Line(-30 + i * 14, 46, -30 + i * 14 + wave, 62, 2, Palette.Skin);
                _p.Circle(-34 + i * 14, 50, 4.5f, Palette.Skin);
                _p.Circle(-20 + i * 18, 34, 4, Palette.Water);
            }
        }
        public void Letter() {
            _p.Box(0, 0, 46, 58, Color.White, 3);
            for (int i = 0; i < 4; i++) _p.Line(-14, 18 - i * 10, i == 3 ? 2 : 14, 18 - i * 10, 1.8f, Palette.Hex(0x7C6A9A));
            _art.Heart(0.5f, Palette.Red);
        }
        /// <summary>Cheeks and a mouth for a cloud that's about to blow.</summary>
        public void Breath(float full, bool blowing) {
            _p.Circle(-46, -12, 8 + 13 * full, Palette.Hex(0xF7B2CC));
            _p.Circle(46, -12, 8 + 13 * full, Palette.Hex(0xF7B2CC));
            _p.Oval(-4, -18, blowing ? 11 : 5, blowing ? 13 : 4 + 2 * full, Palette.Ink);
        }
        public void SmallIsland(bool cracked) {
            _p.Oval(0, -30, 44, 20, Palette.Sand);
            _p.Box(0, -44, 100, 24, Palette.Water);
            _p.Line(4, -16, -6, 18, 4.5f, Palette.Hex(0xA8714A));
            Frame f = _p.F;
            for (int i = 0; i < 4; i++) {
                _p.F = f.Move(-6, 18, i % 2 == 0 ? 0f : i == 1 ? -0.7f : 0.7f, 0.2f, i >= 2);
                _p.Shape(_frond, 0, 0, i % 2 == 0 ? Palette.Leaf : Palette.LeafDark);
            }
            _p.F = f;
            if (!cracked) return;
            _p.Line(16, -12, 22, -22, 3, Palette.Ink);
            _p.Line(22, -22, 12, -30, 3, Palette.Ink);
        }

        public void Icon(Tool tool) {
            Frame f = _p.F;
            switch (tool) {
                case Tool.Tree:
                    _p.F = f.Move(24, -58, 0, 0.26f);
                    Palm(0f, 0f, 2);
                    break;
                case Tool.Coconut:
                    _p.F = f.Move(-6, -32, 0, 1.3f);
                    Coconut();
                    break;
                case Tool.Bottle:
                    _p.F = f.Move(-16, -30, 0.4f, 0.8f);
                    Bottle();
                    break;
                case Tool.Shorts:
                    _p.F = f.Move(0, 28, 0, 0.5f);
                    Shorts();
                    break;
                case Tool.Barrel:
                    _p.F = f.Move(0, 0, 0, 0.78f);
                    Barrel(0.4f);
                    break;
                case Tool.Cloud:
                    _p.F = f.Move(0, 0, 0, 0.46f);
                    _art.Cloud(0f);
                    Breath(1f, true);
                    break;
            }
            _p.F = f;
        }
        public void Icon(IslandEnding ending) {
            Frame f = _p.F;
            switch (ending) {
                case IslandEnding.BonVoyage:
                    _p.Box(0, -40, 100, 34, Palette.Water);
                    _p.F = f.Move(0, -20, 0, 0.32f);
                    Raft();
                    Pole();
                    _p.F = f.Move(0, 36, 0, 0.36f);
                    Shorts(0f, 0.8f);
                    break;
                case IslandEnding.Siesta:
                    _p.F = f.Move(-2, -26, 0, 0.5f);
                    Asleep(0f, 1f);
                    _p.F = f.Move(-18, 26);
                    _art.Zed(0.9f, Palette.Ink);
                    break;
                case IslandEnding.PenPal:
                    _p.F = f.Move(0, 0, -0.15f, 1.1f);
                    Letter();
                    break;
                case IslandEnding.Barbecue:
                    _p.F = f.Move(0, -30);
                    _art.Campfire(0f, 1.1f);
                    break;
                case IslandEnding.SpeedBump:
                    _p.F = f.Move(-8, 8, 0, 0.72f);
                    Barrel(0.4f);
                    _p.F = f.Move(0, -34, 0, 0.5f);
                    Flat(0f);
                    break;
                case IslandEnding.LooseEnds:
                    _p.F = f.Move(-8, -26, 0, 0.72f);
                    Crab(0.3f, 1f);
                    break;
                case IslandEnding.ToughNut:
                    _p.F = f.Move(-6, -34, 0, 1.3f);
                    Coconut();
                    _p.F = f;
                    _p.Box(18, 24, 34, 10, Palette.Cream, 3, 0.7f);
                    _p.Box(18, 24, 34, 10, Palette.Cream, 3, -0.7f);
                    break;
                case IslandEnding.NewFriend:
                    _p.F = f.Move(-4, -34, 0, 1.15f);
                    Friend(0f);
                    break;
                case IslandEnding.NiceShorts:
                    _p.F = f.Move(0, 28, 0, 0.52f);
                    Shorts();
                    _p.F = f;
                    _p.Sb.FillStar(f.At(26, 26), 4, 13f * f.Scale, 5f * f.Scale, Palette.Cream);
                    break;
                case IslandEnding.JustADoor:
                    _p.Box(0, -4, 40, 68, Palette.Hex(0xA35B45), 3);
                    _p.Box(0, 12, 26, 24, Palette.Hex(0x7A3E33), 2);
                    _p.Box(0, -19, 26, 24, Palette.Hex(0x7A3E33), 2);
                    _p.Circle(14, -4, 4, Palette.LavaHot);
                    _p.Box(0, -36, 100, 30, new Color(Palette.Water, 0.75f));
                    break;
                case IslandEnding.FastFood:
                    _p.F = f.Move(-14, -20, 0, 0.62f);
                    Shark(0f, 1f);
                    break;
                default:
                    _p.Box(0, -20, 100, 62, Palette.Water);
                    _p.F = f.Move(-2, -14, 0, 0.9f);
                    Fish(0f, Palette.LavaHot);
                    _p.F = f;
                    _p.Hoop(22, 4, 5, 2, Palette.Cream);
                    _p.Hoop(28, 20, 7, 2, Palette.Cream);
                    break;
            }
            _p.F = f;
        }

        private const float _side = MathF.PI / 2f;
        private static readonly Color _shirt = Palette.Hex(0xF4E3C1), _pants = Palette.Hex(0x4F6FA8), _hair = Palette.Hex(0x7C4327);
        private static readonly Color _shell = Palette.Hex(0xE8533F), _shellDark = Palette.Hex(0xB63A34), _shark = Palette.Hex(0x7C93B2);
        private static readonly Vector2[] _dots = [new(-32, -26), new(4, -30), new(36, -24), new(-50, -62), new(-26, -78), new(28, -60), new(54, -84)];

        private readonly Pen _p;
        private readonly Sprites _art;
        private readonly ShapePath _frond, _shorts, _fin;
    }
}
