using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>The bottle and everyone around it. Unless it says otherwise, they stand on the origin.</summary>
    public partial class BottleSprites {
        /// <summary>From the middle of the bottle to its bottom, and to the top of the cap.</summary>
        public const float Half = 300f;
        /// <summary>From the middle of the bottle to its side.</summary>
        public const float Side = 100f;
        /// <summary>The height of the opening.</summary>
        public const float Mouth = 246f;

        public BottleSprites(Pen pen, Sprites art) {
            _p = pen;
            _art = art;
        }

        /// <summary>The bottle without its cap. Its middle is at the origin.</summary>
        /// <param name="water">From 0 to <see cref="GameProject.Bottle.Full"/>.</param>
        /// <param name="slosh">How far the water is from being level.</param>
        /// <param name="bulge">1 when it's about to burst.</param>
        public void Bottle(float t, float water, float slosh, float bulge, float fizz) {
            float w = Side + 12f * bulge;
            Glass(w, 0f, _edge);
            if (_p.IsFlat) return;
            Glass(w, -9f, _glass);
            if (water > 0.01f) Water(w, water, _p.F.Rotation + slosh, fizz > 0f ? _fizzy : _water);

            if (fizz > 0f) {
                int count = (int)(6f + 16f * fizz);
                float r = _p.F.Rotation, upX = -MathF.Sin(r), upY = MathF.Cos(r);
                for (int i = 0; i < count; i++) {
                    float at = (t * (0.5f + 0.13f * (i % 4)) + i * 0.377f) % 1f;
                    float side = (i * 0.618f % 1f - 0.5f) * 150f;
                    // They rise from whichever end is down.
                    float y = -250f + at * 120f * MathF.Max(0.4f, water);
                    if (upY < 0f) y = -y - 120f;
                    if (MathF.Abs(upX) > 0.5f) (side, y) = (side + upX * 60f, y * 0.8f);
                    _p.Circle(side + MathF.Sin(t * 5f + i) * 4f, y, 4f + i % 3 * 2.5f, Palette.Cream);
                }
            }

            // A label with a drop on it.
            _p.Box(0, -232, w * 2f - 10f, 88, _label);
            _p.Box(0, -270, w * 2f - 10f, 9, Palette.Water);
            _p.Box(0, -194, w * 2f - 10f, 9, Palette.Water);
            _p.Circle(0, -240, 17, Palette.Water);
            _p.Triangle(-14, -232, 14, -232, 0, -204, Palette.Water, 2);
            _p.Circle(-5, -243, 5, Palette.Cream);

            _p.Line(-w + 26, 84, -w + 26, -130, 6, new Color(Palette.Cream, 0.55f));
            _p.Line(-w + 30, 112, -w + 34, 118, 6, new Color(Palette.Cream, 0.55f));
            for (int i = 0; i < 3; i++) _p.Line(w - 44, 40 - i * 62, w - 16, 40 - i * 62, 3, new Color(Palette.Cream, 0.3f));
        }
        private void Glass(float w, float inset, Color c) {
            float half = 0.5f * (-Half + 110f);
            _p.Box(0, half, (w + inset) * 2f, 110f + Half + inset * 2f, c, 26f + inset);
            _p.Triangle(-w - inset + 16f, 96, w + inset - 16f, 96, 0, 196, c, 14f + inset);
            _p.Box(0, 196, 84f + inset * 2f, 100f, c, 6f);
        }
        /// <summary>It stays level, whichever way the bottle goes.</summary>
        private void Water(float w, float amount, float rotation, Color c) {
            w -= 11f;
            ReadOnlySpan<Vector2> body = [new(-w, -Half + 12f), new(w, -Half + 12f), new(w, 104f), new(38f, 172f), new(-38f, 172f), new(-w, 104f)];
            ReadOnlySpan<Vector2> neck = [new(-33f, 160f), new(33f, 160f), new(33f, Mouth - 4f), new(-33f, Mouth - 4f)];
            var up = new Vector2(-MathF.Sin(rotation), MathF.Cos(rotation));

            float wanted = Area(body) * 0.93f * amount / GameProject.Bottle.Full, low = -420f, high = 420f;
            for (int i = 0; i < 14; i++) {
                float level = (low + high) * 0.5f;
                Below(body, up, level);
                float area = Area(_below);
                Below(neck, up, level);
                if (area + Area(_below) < wanted) low = level;
                else high = level;
            }
            Below(body, up, high);
            Fill(c);
            Below(neck, up, high);
            Fill(c);

            void Fill(Color color) {
                for (int i = 2; i < _below.Count; i++) _p.Triangle(_below[0].X, _below[0].Y, _below[i - 1].X, _below[i - 1].Y, _below[i].X, _below[i].Y, color, 2f);
            }
        }
        /// <summary>Keeps what's under that level.</summary>
        private void Below(ReadOnlySpan<Vector2> shape, Vector2 up, float level) {
            _below.Clear();
            for (int i = 0; i < shape.Length; i++) {
                Vector2 a = shape[i], b = shape[(i + 1) % shape.Length];
                float da = Vector2.Dot(a, up) - level, db = Vector2.Dot(b, up) - level;
                if (da <= 0f) _below.Add(a);
                if (da < 0f != db < 0f && da != db) _below.Add(Vector2.Lerp(a, b, da / (da - db)));
            }
        }
        private static float Area(ReadOnlySpan<Vector2> shape) {
            float sum = 0f;
            for (int i = 0; i < shape.Length; i++) {
                Vector2 a = shape[i], b = shape[(i + 1) % shape.Length];
                sum += a.X * b.Y - b.X * a.Y;
            }
            return MathF.Abs(sum) * 0.5f;
        }
        private static float Area(List<Vector2> shape) => Area(System.Runtime.InteropServices.CollectionsMarshal.AsSpan(shape));

        /// <summary>Its bottom is at the origin.</summary>
        /// <param name="turn">How far it's turned, for the ridges.</param>
        public void Cap(float turn) {
            _p.Box(0, 27, 104, 54, Palette.Red, 12);
            if (_p.IsFlat) return;
            for (int i = 0; i < 6; i++) {
                float a = (turn * 0.2f + i / 6f) % 1f;
                if (a < 0f) a += 1f;
                _p.Line(-MathF.Cos(a * MathF.PI) * 44, 12, -MathF.Cos(a * MathF.PI) * 44, 38, 2.5f, Palette.Hex(0xA82A35));
            }
            _p.Box(0, 48, 88, 7, Palette.Hex(0xFF7A6B), 3.5f);
        }

        /// <summary>Looks to the right.</summary>
        /// <param name="crawl">1 when it's on its way.</param>
        /// <param name="mood">What its eyes do.</param>
        public void Snail(float t, float crawl, SnailMood mood = SnailMood.Keen) {
            float stretch = MathF.Sin(t * 7f) * 7f * crawl;
            _p.Line(-46 - stretch, 9, 34 + stretch, 9, 9, _slime);
            _p.Line(34 + stretch, 11, 48 + stretch, 36, 10, _slime);
            _p.Circle(50 + stretch, 42, 14, _slime);
            float sway = MathF.Sin(t * 2.4f) * 3f, droop = mood == SnailMood.Dizzy ? 10f : 0f;
            _p.Line(44 + stretch, 48, 38 + stretch + sway, 76 - droop, 3.5f, _slime);
            _p.Line(56 + stretch, 48, 64 + stretch + sway, 74 - droop, 3.5f, _slime);
            _p.Circle(-6, 40, 36, _shell);
            if (!_p.IsFlat) {
                _p.Circle(-6, 40, 28, Palette.Hex(0xFF9EB8));
                _p.Circle(-4, 38, 20, _shell);
                _p.Circle(-4, 38, 13, Palette.Hex(0xFF9EB8));
                _p.Circle(-3, 37, 6, _shell);
            }
            Eye(38 + stretch + sway, 78 - droop);
            Eye(64 + stretch + sway, 76 - droop);
            if (_p.IsFlat) return;
            if (mood == SnailMood.Dizzy) _p.Arc(54 + stretch, 34, 0.2f, MathF.PI - 0.2f, 5, 2f, Palette.Ink);
            else _p.Arc(54 + stretch, 41, MathF.PI * 1.1f, MathF.PI * 1.9f, 6, 2f, Palette.Ink);

            void Eye(float x, float y) {
                _p.Circle(x, y, 12, Color.White);
                if (_p.IsFlat) return;
                if (mood == SnailMood.Dizzy) {
                    _p.Line(x - 5, y - 5, x + 5, y + 5, 2.2f, Palette.Ink);
                    _p.Line(x - 5, y + 5, x + 5, y - 5, 2.2f, Palette.Ink);
                } else if (mood == SnailMood.Happy) {
                    _p.Arc(x, y - 2, 0.2f, MathF.PI - 0.2f, 6, 2.2f, Palette.Ink);
                } else {
                    _p.Circle(x + 2, y + 4, 5, Palette.Ink);
                }
            }
        }
        public enum SnailMood { Keen, Happy, Dizzy }

        public void Pot() {
            _p.Triangle(-62, 104, 62, 104, 44, 6, _clay, 6);
            _p.Triangle(-62, 104, 44, 6, -44, 6, _clay, 6);
            _p.Box(0, 104, 154, 34, Palette.Hex(0xE08A5A), 10);
            if (_p.IsFlat) return;
            _p.Box(0, 120, 128, 8, Palette.Hex(0x4B2C3A), 4);
        }
        /// <summary>It grows out of the origin.</summary>
        /// <param name="size">0 when it's dry, <see cref="GameProject.Bottle.Grown"/> when it's strong. Any more than that doesn't stop.</param>
        /// <param name="hug">1 with its arms out to the right.</param>
        public void Flower(float t, float size, float hug, FlowerMood mood, float more = 0f) {
            float sway = MathF.Sin(t * 1.4f) * 6f, k = MathHelper.Clamp(size, 0f, 1f), m = MathHelper.Clamp(size - 1f, 0f, 1.1f);
            var head = Vector2.Lerp(Vector2.Lerp(new Vector2(-66f, 66f), new Vector2(-8f, 250f), k), new Vector2(-24f, 470f), m) + new Vector2(sway, more);
            var bend = Vector2.Lerp(Vector2.Lerp(new Vector2(14f, 250f), new Vector2(20f, 130f), k), new Vector2(26f, 250f), m) + new Vector2(0f, more * 0.5f);
            if (mood == FlowerMood.Ill) head += new Vector2(-20f, -70f);

            Color green = mood == FlowerMood.Ill ? Palette.Hex(0xA9B84A) : Color.Lerp(Palette.Hex(0x9AA05A), Palette.Hex(0x58C46B), k);
            const int parts = 14;
            Vector2 last = Vector2.Zero;
            for (int i = 1; i <= parts; i++) {
                Vector2 at = Stem(i / (float)parts);
                _p.Line(last.X, last.Y, at.X, at.Y, 8f + 4f * m, green);
                last = at;
            }
            for (int i = 0; i < (int)(more / 70f); i++) {
                Vector2 at = Stem(0.12f + 0.84f * (i + 1f) / (more / 70f + 1f));
                _p.Oval(at.X + (i % 2 == 0 ? 42 : -42), at.Y + 10, 42, 17, green, i % 2 == 0 ? 0.4f : -0.4f);
            }
            if (hug < 0.5f) {
                Arm(0.34f, -1f);
                Arm(0.52f, 1f);
            }

            Head(head, sway, k, mood);

            Vector2 Stem(float p) => Vector2.Lerp(Vector2.Lerp(Vector2.Zero, bend, p), Vector2.Lerp(bend, head, p), p);
            // Dry ones hang, and strong ones show off.
            void Arm(float p, float side) {
                Vector2 from = Stem(p);
                float flex = MathF.Sin(t * 2.2f) * 5f * m;
                Vector2 elbow = from + Vector2.Lerp(new Vector2(18f * side, -22f), new Vector2(64f * side, 2f), MathF.Max(k * 0.6f, m));
                Vector2 hand = elbow + Vector2.Lerp(new Vector2(4f * side, -34f), new Vector2(18f * side, 62f + flex), MathF.Max(k * 0.55f, m));
                _p.Line(from.X, from.Y, elbow.X, elbow.Y, 6f + 5f * m, green);
                _p.Line(elbow.X, elbow.Y, hand.X, hand.Y, 6f + 4f * m, green);
                if (m > 0.3f) _p.Circle(elbow.X * 0.5f + from.X * 0.5f, elbow.Y * 0.5f + from.Y * 0.5f + 8f * m, 15f * m, green);
                _p.Oval(hand.X, hand.Y, 13f + 10f * m, 20f + 12f * m, green, -0.3f * side);
            }
        }
        /// <summary>The arms around something, which go over it. They come from the same place as the flower.</summary>
        public void Arms(float reach, float t) {
            Color green = Palette.Hex(0x58C46B);
            for (int i = 0; i < 2; i++) {
                float y = 190f + i * 170f + MathF.Sin(t * 2.2f + i) * 3f;
                _p.Line(10, y - 30, 40, y + 14, 12, green);
                _p.Line(40, y + 14, reach, y + 6, 12, green);
                _p.Oval(reach + 14, y + 6, 40, 24, green);
                if (_p.IsFlat) continue;
                _p.Line(reach - 8, y + 6, reach + 34, y + 6, 2.5f, Palette.LeafDark);
            }
        }
        public enum FlowerMood { Thirsty, Happy, Proud, Oops, Ill }
        private void Head(Vector2 at, float sway, float alive, FlowerMood mood) {
            Frame f = _p.F;
            _p.F = f.Move(at.X, at.Y, mood == FlowerMood.Thirsty ? -0.5f * (1f - alive) : sway * 0.01f, 0.72f + 0.28f * alive);
            Color petal = mood == FlowerMood.Ill ? Palette.Hex(0xD5CC5A) : Color.Lerp(Palette.Hex(0xC9A35A), Palette.LavaHot, alive);
            for (int i = 0; i < 10; i++) {
                float a = i * MathF.Tau / 10f;
                _p.Oval(MathF.Cos(a) * 50f, MathF.Sin(a) * 50f, 27, 17, petal, a);
            }
            _p.Circle(0, 0, 42, mood == FlowerMood.Ill ? Palette.Hex(0x8FA84A) : Palette.Hex(0x8A4B2E));
            if (!_p.IsFlat) Face(mood);
            _p.F = f;
        }
        private void Face(FlowerMood mood) {
            switch (mood) {
                case FlowerMood.Thirsty:
                    for (int i = -1; i <= 1; i += 2) {
                        _p.Arc(i * 15, 8, MathF.PI, MathF.Tau, 6, 2.4f, Palette.Cream);
                    }
                    _p.Oval(4, -18, 7, 10, Palette.Hex(0xF2708F));
                    break;
                case FlowerMood.Oops:
                    for (int i = -1; i <= 1; i += 2) {
                        _p.Circle(i * 15, 8, 11, Color.White);
                        _p.Circle(i * 15 + 3, 4, 4.5f, Palette.Ink);
                    }
                    _p.Oval(0, -18, 7, 8, Palette.Ink);
                    break;
                case FlowerMood.Ill:
                    for (int i = -1; i <= 1; i += 2) {
                        _p.Line(i * 15 - 7, 12, i * 15 + 7, 4, 2.6f, Palette.Ink);
                        _p.Line(i * 15 - 7, 4, i * 15 + 7, 12, 2.6f, Palette.Ink);
                    }
                    _p.Circle(0, -18, 9, Palette.Ink);
                    break;
                default:
                    for (int i = -1; i <= 1; i += 2) {
                        _p.Circle(i * 15, 8, 9, Color.White);
                        _p.Circle(i * 15 + 3, 8, 4.5f, Palette.Ink);
                    }
                    _p.Arc(0, -10, MathF.PI * 1.05f, MathF.PI * 1.95f, mood == FlowerMood.Proud ? 17 : 11, 3f, Palette.Cream);
                    if (mood == FlowerMood.Proud) {
                        _p.Line(-24, 21, -8, 23, 3.5f, Palette.Ink);
                        _p.Line(24, 21, 8, 23, 3.5f, Palette.Ink);
                    }
                    break;
            }
        }

        /// <summary>Curled up, with its head on the left.</summary>
        public void CatAsleep(float t) {
            float breath = MathF.Sin(t * 1.7f) * 3f;
            _p.Oval(16, 58 + breath * 0.5f, 128, 60 + breath, _fur);
            _p.Line(120, 20, 20, 12, 15, _fur);
            CatHead(-82, 46 + breath * 0.3f, true, 0f);
            _p.Line(20, 12, -34, 15, 15, _fur);
            _p.Circle(-40, 16, 15, _furLight);
            if (_p.IsFlat) return;
            for (int i = 0; i < 3; i++) _p.Line(10 + i * 34, 112 + breath - i * 7, 4 + i * 36, 84 + breath - i * 6, 7, _stripe);
        }
        /// <summary>Sitting up and wet, which is why.</summary>
        public void CatAwake(float t, float anger) {
            _p.Line(86, 20, 128, 54 + MathF.Sin(t * 9f) * 18f, 14, _fur);
            _p.Triangle(-58, 8, 96, 8, 14, 176, _fur, 26);
            for (int i = 0; i < 5; i++) _p.Triangle(64 + i * 8, 30 + i * 26, 78 - i * 6, 56 + i * 26, 104 - i * 12, 40 + i * 28, _fur, 2);
            _p.Line(-22, 60, -30, 12, 16, _fur);
            _p.Line(28, 60, 26, 12, 16, _fur);
            _p.Circle(-34, 12, 14, _furLight);
            _p.Circle(24, 12, 14, _furLight);
            CatHead(-4, 176, false, anger);
            if (_p.IsFlat) return;
            for (int i = 0; i < 3; i++) _p.Line(60 + i * 4, 66 + i * 28, 36, 62 + i * 28, 6, _stripe);
        }
        /// <summary>Goes over <see cref="CatAwake"/>.</summary>
        /// <param name="swing">From 0, all the way back, to 1.</param>
        public void CatSwipe(float swing) {
            float a = MathHelper.Lerp(1.9f, 3.3f, swing * swing);
            float x = -26 + MathF.Cos(a) * 170, y = 92 + MathF.Sin(a) * 120;
            _p.Line(-22, 88, x, y, 17, _fur);
            _p.Circle(x, y, 22, _furLight);
        }
        /// <summary>On its back, holding on to something.</summary>
        public void CatHugging(float t) {
            float breath = MathF.Sin(t * 1.7f) * 3f;
            _p.Oval(16, 52 + breath * 0.5f, 128, 54 + breath, _fur);
            CatHead(-94, 58 + breath * 0.3f, true, 0f);
            if (_p.IsFlat) return;
            for (int i = 0; i < 3; i++) _p.Line(40 + i * 30, 100 + breath - i * 7, 36 + i * 32, 76 + breath - i * 6, 7, _stripe);
        }
        public void CatArms() {
            _p.Line(-40, 70, -28, 132, 17, _fur);
            _p.Circle(-26, 142, 20, _furLight);
            _p.Line(60, 70, 62, 128, 17, _fur);
            _p.Circle(62, 138, 20, _furLight);
        }
        private void CatHead(float x, float y, bool asleep, float anger) {
            for (int i = -1; i <= 1; i += 2) {
                _p.Triangle(x + i * 50, y + 14, x + i * 14, y + 42, x + i * (46 + 14 * anger), y + 72 - 30 * anger, _fur, 6);
                if (!_p.IsFlat) _p.Triangle(x + i * 42, y + 24, x + i * 22, y + 40, x + i * (41 + 12 * anger), y + 58 - 26 * anger, Palette.Hex(0xF7A6B0), 2);
            }
            _p.Oval(x, y, 62, 50, _fur);
            if (_p.IsFlat) return;
            _p.Oval(x, y - 16, 28, 20, _furLight);
            _p.Triangle(x - 7, y - 6, x + 7, y - 6, x, y - 14, Palette.Hex(0xE0607E), 2);
            for (int i = -1; i <= 1; i++) _p.Line(x + i * 15, y + 44 - MathF.Abs(i) * 4, x + i * 11, y + 27, 5, _stripe);
            if (asleep) {
                _p.Arc(x - 26, y + 8, MathF.PI, MathF.Tau, 9, 2.6f, Palette.Ink);
                _p.Arc(x + 26, y + 8, MathF.PI, MathF.Tau, 9, 2.6f, Palette.Ink);
                _p.Arc(x - 6, y - 18, MathF.PI, MathF.Tau, 6, 2f, Palette.Ink);
                _p.Arc(x + 6, y - 18, MathF.PI, MathF.Tau, 6, 2f, Palette.Ink);
            } else {
                for (int i = -1; i <= 1; i += 2) {
                    _p.Circle(x + i * 25, y + 8, 15, Palette.Hex(0xE8F58A));
                    _p.Oval(x + i * 25, y + 8, 4, 11, Palette.Ink);
                    _p.Line(x + i * 42, y + 30, x + i * 10, y + 20, 5, _fur);
                }
                _p.Arc(x, y - 30, 0.3f, MathF.PI - 0.3f, 9, 2.6f, Palette.Ink);
            }
            for (int i = -1; i <= 1; i += 2) {
                _p.Line(x + i * 34, y - 12, x + i * 72, y - 8, 1.8f, Palette.Cream);
                _p.Line(x + i * 34, y - 18, x + i * 70, y - 24, 1.8f, Palette.Cream);
            }
        }

        /// <summary>Its middle is at the origin.</summary>
        public void Tablet(float t) {
            _p.Circle(0, 0, 33, Color.White);
            if (_p.IsFlat) return;
            _p.Hoop(0, 0, 33, 7, Palette.Hex(0xFFC2D4));
            _p.Line(-17, 0, 17, 0, 3, Palette.Hex(0xE58AA8));
            for (int i = 0; i < 3; i++) {
                float a = (t * 0.7f + i * 0.33f) % 1f;
                _p.Circle(-16 + i * 16, 36 + a * 34, 7f * MathF.Sin(a * MathF.PI), Palette.Cream);
            }
        }

        /// <summary>It fills a circle with a radius of 100.</summary>
        /// <param name="hurt">1 with something in its eye.</param>
        public void Moon(float t, float hurt) {
            _p.Circle(0, 0, 100, Palette.Hex(0xFFF0BF));
            if (_p.IsFlat) return;
            foreach (var (x, y, r) in ((float, float, float)[])[(-52, 46, 17), (58, -38, 21), (-34, -62, 12), (30, 68, 10), (76, 20, 9)]) _p.Circle(x, y, r, Palette.Hex(0xEBD093));
            if (hurt > 0.5f) {
                _p.Circle(28, 12, 15, Color.White);
                _p.Circle(25, 12, 6, Palette.Ink);
                _p.Circle(0, -32, 13, Palette.Hex(0x8C5A4A));
            } else {
                _p.Arc(-26, 10, 0.2f, MathF.PI - 0.2f, 11, 3.4f, Palette.Ink);
                _p.Arc(26, 10, 0.2f, MathF.PI - 0.2f, 11, 3.4f, Palette.Ink);
                _p.Arc(0, -14, MathF.PI * 1.1f, MathF.PI * 1.9f, 18, 3.4f, Palette.Ink);
                _p.Circle(-48, -12, 11, Palette.Hex(0xFFC9A0));
                _p.Circle(48, -12, 11, Palette.Hex(0xFFC9A0));
            }
        }
        /// <summary>White, and a lot of it.</summary>
        public void Foam(float t, float w, float h) {
            for (int i = 0; i < 16; i++) {
                float a = i * 0.618f % 1f, x = (a - 0.5f) * 2f * w, top = h * (1f - 4f * (a - 0.5f) * (a - 0.5f));
                float r = 26f + i % 4 * 9f;
                _p.Circle(x, top * (0.25f + 0.75f * (i * 0.37f % 1f)) + MathF.Sin(t * 2f + i) * 5f, r, i % 3 == 0 ? _foam : Color.White);
            }
        }
        public void Flag(float t) {
            _p.Line(0, 0, 0, 92, 4, Palette.Cream);
            float wave = MathF.Sin(t * 4f) * 5f;
            _p.Triangle(4, 92, 4, 48, 66, 70 + wave, Palette.Red, 3);
            if (!_p.IsFlat) _p.Circle(22, 70 + wave * 0.3f, 8, Palette.Cream);
        }

        private static readonly Color _edge = Palette.Hex(0xBFE6F2), _glass = Palette.Hex(0x35599A), _water = Palette.Hex(0x3FC3EE), _fizzy = Palette.Hex(0x7FDCF2), _label = Palette.Hex(0xFFF3DC), _foam = Palette.Hex(0xDCF3F8);
        private static readonly Color _slime = Palette.Hex(0xC9E265), _shell = Palette.Hex(0xE8507E), _clay = Palette.Hex(0xC8683F);
        private static readonly Color _fur = Palette.Hex(0xF59A3E), _furLight = Palette.Hex(0xFFE2B8), _stripe = Palette.Hex(0xC96A24);

        private readonly Pen _p;
        private readonly Sprites _art;
        private readonly List<Vector2> _below = [];
    }
}
