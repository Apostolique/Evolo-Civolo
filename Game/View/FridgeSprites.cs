using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>The fridge, seen from the side, and everyone in it. Unless it says otherwise, they stand on the origin.</summary>
    public partial class FridgeSprites {
        /// <summary>The fridge goes from <see cref="Left"/> to <see cref="Front"/>, and the door opens from there.</summary>
        public const float Left = 40f, Front = 760f, Top = 1000f, Bottom = 50f;
        /// <summary>How far the door reaches when it's open.</summary>
        public const float Door = 282f;
        /// <summary>The truck's shelf, and where it ends.</summary>
        public const float Shelf = 300f, Edge = 430f;
        /// <summary>The floor of the freezer, and where it ends.</summary>
        public const float Freezer = 750f, FreezerEdge = 590f;

        public FridgeSprites(Pen pen, Sprites art) {
            _p = pen;
            _art = art;
        }

        /// <summary>The origin is on the floor, and X is the same as on the screen.</summary>
        /// <param name="warm">From 0 to 1, for the color of the light.</param>
        /// <param name="melt">1 when everything in the freezer turned to water.</param>
        public void Body(float warm, float melt) {
            _p.Box(120, 18, 60, 36, Palette.Hex(0x3A2038), 8);
            _p.Box(680, 18, 60, 36, Palette.Hex(0x3A2038), 8);
            float mid = (Left + Front) * 0.5f, half = (Top + 30f) * 0.5f;
            _p.Box(mid, half, Front - Left, Top - 30f, _paint, 46);
            _p.Box(Front - 40, half, 80, Top - 30f, _paint);
            _p.Box(Left + 15, half, 12, Top - 170f, _paintLight, 6);

            Color wall = Color.Lerp(Palette.Hex(0x7CC4D6), Palette.Hex(0xF0AE72), warm), light = Color.Lerp(Palette.Hex(0x9ADBE6), Palette.Hex(0xFFCB8F), warm);
            _p.Box(Front * 0.5f + 36, (Top - 34 + Bottom) * 0.5f, Front - 72, Top - 34 - Bottom, wall);

            // The freezer.
            _p.Box((72 + FreezerEdge) * 0.5f, (Freezer + Top - 34) * 0.5f, FreezerEdge - 72, Top - 34 - Freezer, Color.Lerp(Palette.Hex(0x3F7FB5), Palette.Hex(0x5C7F9C), melt));
            if (melt < 0.99f) {
                float snow = 1f - melt;
                _p.Oval(164, Freezer + 6, 90, 62 * snow, Palette.Ice);
                _p.Oval(500, Freezer + 4, 84, 42 * snow, Palette.Ice);
                _p.Oval(330, Freezer + 2, 200, 20 * snow, Color.White);
                for (int i = 0; i < 8; i++) _p.Triangle(92 + i * 62, Top - 34, 122 + i * 62, Top - 34, 107 + i * 62, Top - 34 - (30 + i * 37 % 34) * snow, Palette.Ice, 2);
            }
            // Over whatever snow goes too low.
            _p.Box((72 + Front) * 0.5f, (Freezer - 12 + Bottom) * 0.5f, Front - 72, Freezer - 12 - Bottom, wall);
            _p.Oval(430, 560, 300, 120, light);
            for (int i = 0; i < 5; i++) _p.Line(110 + i * 32, 420, 110 + i * 32, 540, 5, Color.Lerp(wall, Palette.Ink, 0.12f));
            _p.Box((72 + FreezerEdge) * 0.5f, Freezer - 11, FreezerEdge - 72, 24, Palette.Hex(0xE3F6F8), 4);
            _p.Box((72 + FreezerEdge) * 0.5f, Freezer - 20, FreezerEdge - 72, 6, Palette.Hex(0x5FA3BC), 3);

            // The shelf the truck is on.
            _p.Box((72 + Edge) * 0.5f, Shelf - 9, Edge - 72, 18, Palette.Hex(0xE3F6F8), 4);
            _p.Box((72 + Edge) * 0.5f, Shelf - 17, Edge - 72, 5, Palette.Hex(0x5FA3BC), 2);

            // Someone lives in the back.
            _p.Circle(158, Bottom + 46, 70, Palette.Hex(0x2C2447));
            _p.Box(158, Bottom + 23, 140, 46, Palette.Hex(0x2C2447));
            _p.Box(158, 41, 180, 18, _paint);
        }

        /// <summary>The inside of the door, seen from the front.</summary>
        /// <param name="open">From 0 to 1.</param>
        public void Panel(float open) {
            float w = 30f + (Door - 30f) * open, mid = Front + w * 0.5f, half = (Top + 30f) * 0.5f;
            _p.Box(Front + w + 6, half + 60, 20, 150, Palette.Hex(0xF7E3C0), 9);
            _p.Box(mid, half, w, Top - 30f, _paint, 22);
            if (_p.IsFlat || open < 0.1f) return;
            _p.Box(mid, half, w - 30 * open, Top - 62f, Palette.Hex(0x5BAFC6), 16);
            _p.Box(mid, half, w - 50 * open, Top - 82f, Palette.Hex(0x7CC4D6), 12);
            foreach (float y in (ReadOnlySpan<float>)[PanelTop, PanelLow]) {
                _p.Box(mid, y - 10, w - 22 * open, 22, Palette.Hex(0xE3F6F8), 5);
                _p.Box(mid, y - 20, w - 22 * open, 5, Palette.Hex(0x5FA3BC), 2);
            }
        }
        /// <summary>So nothing falls off when the door moves.</summary>
        public void Rails(float open) {
            if (open < 0.1f) return;
            float w = 30f + (Door - 30f) * open;
            foreach (float y in (ReadOnlySpan<float>)[PanelTop, PanelLow]) _p.Box(Front + w * 0.5f, y + 22, w - 22 * open, 8, Palette.Hex(0xE3F6F8), 4);
        }
        /// <summary>The shelves of the door.</summary>
        public const float PanelTop = 640f, PanelLow = 360f;

        /// <summary>Its middle is at the origin.</summary>
        /// <param name="warm">From 0 to 1.</param>
        public void Dial(float warm) {
            _p.Circle(0, 0, 64, Palette.Hex(0xF7E3C0));
            if (_p.IsFlat) return;
            _p.Arc(0, 0, MathF.PI * 0.56f, MathF.PI * 1.1f, 50, 8, Palette.Hex(0x2F86D0));
            _p.Arc(0, 0, MathF.PI * -0.1f, MathF.PI * 0.44f, 50, 8, Palette.Red);
            _p.Circle(0, 0, 36, Palette.Hex(0x4A3350));
            float a = MathHelper.Lerp(MathF.PI * 0.83f, MathF.PI * 0.17f, warm);
            _p.Line(0, 0, MathF.Cos(a) * 34, MathF.Sin(a) * 34, 8, Palette.Hex(0x4A3350));
            _p.Line(MathF.Cos(a) * 12, MathF.Sin(a) * 12, MathF.Cos(a) * 32, MathF.Sin(a) * 32, 4.5f, Palette.Cream);
            Frame f = _p.F;
            _p.F = f.Move(-34, -48, 0, 0.42f);
            Flake(Palette.Hex(0x2F86D0));
            _p.F = f.Move(34, -62, 0, 0.5f);
            _art.Flame(0f, 0.9f);
            _p.F = f;
        }
        public void Flake(Color c) {
            for (int i = 0; i < 3; i++) {
                float a = i * MathF.PI / 3f + MathF.PI / 6f;
                Vector2 v = new(MathF.Cos(a) * 36, MathF.Sin(a) * 36);
                _p.Line(-v.X, -v.Y, v.X, v.Y, 6, c);
            }
        }

        public enum Driver { Toy, Asleep, Dizzy, Happy, Scared, Stuffed }

        /// <summary>Looks to the right. Its wheels are on the ground.</summary>
        /// <param name="roll">How far the wheels turned.</param>
        public void Truck(float t, float roll, Driver driver, bool spicy, bool cone = false) {
            Color green = Palette.Hex(0x2F9E62), dark = Palette.Hex(0x1F7350);
            if (cone) {
                Frame f = _p.F;
                _p.F = f.Move(-52, 276, MathF.PI + MathF.Sin(t * 2f) * 0.05f, 1.45f);
                _art.IceCream(0f);
                _p.F = f;
            }
            _p.Box(-52, 112, 190, 150, cone ? Palette.Hex(0xFF9EBB) : dark, 12);
            _p.Box(92, 88, 104, 100, green, 16);
            _p.Box(80, 142, 80, 66, green, 18);
            _p.Box(0, 36, 290, 22, Palette.Hex(0x4A3350), 8);
            if (!_p.IsFlat) {
                _p.Box(-52, 170, 166, 10, new Color(Palette.Cream, 0.35f), 5);
                if (cone) {
                    for (int i = 0; i < 4; i++) _p.Box(-118 + i * 44, 150, 22, 44, Palette.Cream, 4);
                    for (int i = 0; i < 8; i++) _p.Circle(-130 + i * 22, 130, 11, i % 2 == 0 ? Palette.Cream : Palette.Hex(0xFF9EBB));
                } else {
                    // It brings fish to penguins, which explains some of it.
                    _p.Oval(-46, 110, 44, 22, Palette.Hex(0x8FE3B4));
                    _p.Triangle(-82, 110, -112, 132, -112, 88, Palette.Hex(0x8FE3B4), 4);
                    _p.Circle(-20, 115, 5, dark);
                }
                _p.Box(88, 138, 64, 52, Palette.Hex(0xC9F1F5), 12);
                Frame f = _p.F;
                _p.F = f.Move(88, 116);
                Head(t, driver);
                _p.F = f;
                _p.Box(90, 92, 90, 46, green, 6);
                _p.Line(66, 92, 82, 92, 4, dark);
                if (driver == Driver.Stuffed) _p.Oval(92, 104, 46, 34, Palette.Hex(0xE8605A));
                _p.Circle(140, 66, 11, spicy ? Palette.LavaHot : Palette.Cream);
                _p.Box(146, 40, 16, 24, Palette.Stone, 5);
            }
            for (int i = -1; i <= 1; i += 2) {
                _p.Circle(i * 88, 32, 32, Palette.Hex(0x2C2447));
                if (_p.IsFlat) continue;
                _p.Circle(i * 88, 32, 15, Palette.Hex(0xC9C6D8));
                float a = -roll / 32f;
                for (int k = 0; k < 3; k++) _p.Circle(i * 88 + MathF.Cos(a + k * 2.1f) * 8, 32 + MathF.Sin(a + k * 2.1f) * 8, 3, Palette.Hex(0x4A3350));
            }
            if (!spicy || _p.IsFlat) return;
            for (int i = 0; i < 2; i++) {
                Frame f = _p.F;
                _p.F = f.Move(-148, 40 + i * 10, _quarter * -1f, 0.34f + 0.05f * MathF.Sin(t * 19f + i));
                _art.Flame(t + i, 1f);
                _p.F = f;
            }
        }
        /// <summary>The chin is at the origin.</summary>
        private void Head(float t, Driver driver) {
            float y = 24 + (driver == Driver.Asleep ? MathF.Sin(t * 2f) * 1.5f - 4f : 0f);
            _p.Circle(0, y, 23, Palette.Skin);
            _p.Arc(0, y + 7, 0f, MathF.PI, 12, 12, Palette.Red);
            _p.Box(14, y + 9, 40, 7, Palette.Hex(0xB02E38), 3);
            switch (driver) {
                case Driver.Asleep or Driver.Stuffed:
                    _p.Line(-1, y + 1, 6, y + 1, 1.8f, Palette.Ink);
                    _p.Line(12, y + 1, 19, y + 1, 1.8f, Palette.Ink);
                    break;
                case Driver.Dizzy:
                    Cross(2, y + 1, 3.5f);
                    Cross(15, y + 1, 3.5f);
                    break;
                default:
                    _p.Eye(2, y + 1, driver == Driver.Scared ? 5f : 3.4f);
                    _p.Eye(15, y + 1, driver == Driver.Scared ? 5f : 3.4f);
                    break;
            }
            _p.Oval(3, y - 9, 9, 4.5f, Palette.Hex(0x5A3448), 0.35f);
            _p.Oval(15, y - 9, 9, 4.5f, Palette.Hex(0x5A3448), -0.35f);
            if (driver == Driver.Scared) _p.Oval(9, y - 16, 4, 5, Palette.Hex(0x7A2B3A));
        }
        private void Cross(float x, float y, float r) {
            _p.Line(x - r, y - r, x + r, y + r, 1.8f, Palette.Ink);
            _p.Line(x - r, y + r, x + r, y - r, 1.8f, Palette.Ink);
        }

        /// <summary>A block of ice that goes around something. Its bottom is at the origin.</summary>
        /// <param name="amount">From 0 to 1.</param>
        public void Ice(float w, float h, float amount) {
            if (amount < 0.02f || _p.IsFlat) return;
            _p.Box(0, h * 0.5f, w, h, new Color(Palette.Hex(0xBFEFFF), 0.5f * amount), 22);
            _p.Box(0, h - 7, w - 16, 14, new Color(Color.White, 0.75f * amount), 7);
            _p.Line(-w * 0.38f, h * 0.45f, -w * 0.26f, h * 0.78f, 6, new Color(Color.White, 0.85f * amount));
            _p.Line(-w * 0.28f, h * 0.45f, -w * 0.22f, h * 0.62f, 4, new Color(Color.White, 0.85f * amount));
            _p.Line(w * 0.3f, h * 0.2f, w * 0.38f, h * 0.42f, 5, new Color(Color.White, 0.7f * amount));
            int teeth = Math.Max(2, (int)(w / 44f));
            for (int i = 0; i < teeth; i++) {
                float x = -w * 0.5f + (i + 0.5f) * w / teeth;
                _p.Triangle(x - 11, h - 8, x + 11, h - 8, x, h - 26 - i * 13 % 19, new Color(Color.White, 0.75f * amount), 2);
            }
        }

        /// <summary>A baguette. Its middle is at the origin.</summary>
        /// <param name="bend">1 when a truck went through it.</param>
        /// <param name="hard">How frozen it is.</param>
        /// <param name="mold">1 when it's someone.</param>
        public void Bread(float t, float bend, float hard, float mold) {
            Color crust = Color.Lerp(Color.Lerp(Palette.Hex(0xDE9440), Palette.Hex(0xA9CFE0), hard * 0.55f), Palette.Hex(0x6FA65A), mold);
            Color top = Color.Lerp(Color.Lerp(Palette.Hex(0xF6BE6A), Palette.Hex(0xE2F6FC), hard * 0.8f), Palette.Hex(0x9CCB7A), mold);
            Color cut = Color.Lerp(Color.Lerp(Palette.Hex(0xFFE3AE), Color.White, hard), Palette.Hex(0xCFE8A8), mold);
            var mid = new Vector2(0, -128 * bend);
            const float end = 186f;
            _p.Line(-end, 0, mid.X, mid.Y, 30, crust);
            _p.Line(mid.X, mid.Y, end, 0, 30, crust);
            if (_p.IsFlat) return;
            _p.Line(-end, 7, mid.X, mid.Y + 7, 21, top);
            _p.Line(mid.X, mid.Y + 7, end, 7, 21, top);
            for (int i = 0; i < 6; i++) {
                float x = -150 + i * 60, y = mid.Y * (1f - MathF.Abs(x) / end) + 8;
                _p.Line(x - 12, y - 11, x + 10, y + 12, 6, cut);
            }
            if (hard > 0.02f) {
                for (int i = 0; i < 9; i++) _p.Triangle(-176 + i * 42, -22, -156 + i * 42, -22, -166 + i * 42, -22 - (18 + i * 23 % 20) * hard, new Color(Color.White, 0.9f * hard), 2);
                for (int i = 0; i < 5; i++) _p.Circle(-140 + i * 70, 20 - i % 2 * 9, 5, new Color(Color.White, hard));
            }
            if (mold < 0.02f) return;
            for (int i = 0; i < 17; i++) {
                float x = -186 + i * 23.3f, y = (i % 2 == 0 ? 30 : -28) + MathF.Sin(t * 3f + i) * 4f;
                _p.Circle(x, y, (11 + i * 5 % 9) * mold, i % 3 == 0 ? Palette.Hex(0xCFE8A8) : Palette.Hex(0x4F8F5B));
            }
            for (int i = -1; i <= 1; i++) {
                float x = i * 62, y = 62 + MathF.Sin(t * 2.4f + i) * 7f - Math.Abs(i) * 12;
                _p.Line(x, 20, x, y * mold, 7, Palette.Hex(0x4F8F5B));
                _p.Circle(x, y * mold, 24 * mold, Palette.Cream);
                _p.Circle(x + MathF.Sin(t * 1.3f) * 7f, y * mold, 11 * mold, Palette.Ink);
            }
            _p.Arc(0, 6, MathF.PI * 1.1f, MathF.PI * 1.9f, 46 * mold, 8 * mold, Palette.Ink);
            for (int i = -1; i <= 1; i++) _p.Triangle(i * 24 - 8, -32 + Math.Abs(i) * 8, i * 24 + 8, -32 + Math.Abs(i) * 8, i * 24, -14 + Math.Abs(i) * 8, Palette.Cream);
        }

        public enum Bird { Cool, Hot, Happy, Fire }

        /// <summary>Looks at the player.</summary>
        /// <param name="flap">From 0, with the flippers down, to 1.</param>
        public void Penguin(float t, float flap, Bird mood) {
            Color coat = mood == Bird.Fire ? Palette.Hex(0xC9353B) : Palette.Hex(0x27305E), belly = mood == Bird.Fire ? Palette.Hex(0xFFC05A) : Palette.Cream;
            _p.Oval(-22, 6, 20, 9, Palette.Hex(0xF59A3E));
            _p.Oval(22, 6, 20, 9, Palette.Hex(0xF59A3E));
            for (int i = -1; i <= 1; i += 2) {
                float a = MathHelper.Lerp(-1.15f, 0.7f, flap);
                _p.Line(i * 40, 86, i * (40 + MathF.Cos(a) * 46), 86 + MathF.Sin(a) * 46, 11, coat);
            }
            _p.Oval(0, 62, 52, 60, coat);
            _p.Circle(0, 116, 40, coat);
            if (_p.IsFlat) return;
            _p.Oval(0, 54, 37, 46, belly);
            _p.Circle(-15, 114, 19, belly);
            _p.Circle(15, 114, 19, belly);
            if (mood == Bird.Hot) {
                for (int i = -1; i <= 1; i += 2) _p.Arc(i * 15, 112, 0.3f, MathF.PI - 0.3f, 7, 2.2f, Palette.Ink);
            } else if (mood == Bird.Happy) {
                for (int i = -1; i <= 1; i += 2) _p.Arc(i * 15, 114, 0.1f, MathF.PI - 0.1f, 8, 2.6f, Palette.Ink);
            } else {
                _p.Eye(-15, 118, mood == Bird.Fire ? 8f : 6f);
                _p.Eye(15, 118, mood == Bird.Fire ? 8f : 6f);
            }
            if (mood == Bird.Fire) _p.Oval(0, 98, 14, 15, Palette.Hex(0x7A2B3A));
            _p.Triangle(-12, 106, 12, 106, 0, 92, Palette.Hex(0xF59A3E), 3);
            // A scarf, in a freezer.
            _p.Box(0, 84, 78, 15, Palette.Red, 7);
            _p.Box(24, 66, 16, 36, Palette.Red, 5, 0.15f);
            if (mood == Bird.Hot) {
                _art.Drop(-48, 132 - t * 40f % 46f, 7);
                _art.Drop(50, 126 - (t * 40f + 22f) % 46f, 6);
            }
        }

        public enum Rodent { Hungry, Full, Fire }

        /// <summary>Looks to the right.</summary>
        /// <param name="fat">From 0 to 1.</param>
        public void Mouse(float t, float run, float fat, Rodent mood) {
            Color grey = mood == Rodent.Fire ? Palette.Hex(0xE8564A) : Palette.Hex(0xB9B4CC), pink = Palette.Hex(0xF0A5B4);
            float step = MathF.Sin(t * 26f) * 10f * run, belly = 26 + 34 * fat;
            _p.Line(-34, 14, -76 - fat * 20, 24 + step, 4.5f, pink);
            _p.Line(-16, 8, -16 + step, 2, 6, grey);
            _p.Line(16, 8, 16 - step, 2, 6, grey);
            _p.Oval(-fat * 10, belly, 41 + 18 * fat, belly, grey);
            float y = 24 * fat;
            _p.Circle(34, 30 + y, 21, grey);
            _p.Circle(16, 56 + y, 18, grey);
            if (_p.IsFlat) return;
            _p.Circle(16, 56 + y, 10, pink);
            _p.Oval(-fat * 10 + 4, belly - 6, (20 + 24 * fat) * (0.4f + fat * 0.6f), belly * 0.66f, Palette.Hex(0xE2DEEC));
            _p.Circle(55, 28 + y, 6, Palette.Hex(0xE8677A));
            if (mood == Rodent.Full) _p.Arc(34, 34 + y, 0.2f, MathF.PI - 0.2f, 6, 2f, Palette.Ink);
            else _p.Eye(36, 36 + y, mood == Rodent.Fire ? 8f : 6f);
            if (mood == Rodent.Fire) _p.Oval(46, 17 + y, 7, 8, Palette.Hex(0x7A2B3A));
        }
        public void Cheese() {
            _p.Triangle(-50, 3, 50, 3, 50, 62, Palette.Hex(0xFFD23F), 5);
            if (_p.IsFlat) return;
            _p.Triangle(-50, 3, 50, 3, 50, 22, Palette.Hex(0xF6B52E), 5);
            _p.Circle(30, 36, 9, Palette.Hex(0xE59E1F));
            _p.Circle(6, 18, 7, Palette.Hex(0xE59E1F));
            _p.Circle(40, 13, 6, Palette.Hex(0xD98E1A));
        }
        public void Sauce() {
            _p.Box(0, 44, 56, 88, Palette.Hex(0xD9362F), 14);
            _p.Box(0, 96, 24, 34, Palette.Hex(0xD9362F), 6);
            _p.Box(0, 118, 32, 20, Palette.Hex(0x2F9E62), 6);
            if (_p.IsFlat) return;
            _p.Box(0, 42, 56, 50, Palette.Hex(0xFFE08A));
            Frame f = _p.F;
            _p.F = f.Move(0, 20, 0, 0.5f);
            _art.Flame(0f, 1f);
            _p.F = f;
            _p.Line(-19, 76, -19, 80, 4, new Color(Palette.Cream, 0.7f));
        }

        /// <summary>A carton. It shows how many days are left.</summary>
        /// <param name="age">From 0 to 1.</param>
        /// <param name="alive">1 when it walks.</param>
        public void Milk(float t, int left, float age, float alive) {
            Color side = Color.Lerp(Color.White, Palette.Hex(0xA9C765), age), band = Color.Lerp(Palette.Hex(0x3E7BD0), Palette.Hex(0x4F7A35), age);
            float up = 30 * alive, step = MathF.Sin(t * 6f) * 8f * alive;
            Frame f = _p.F;
            if (alive > 0.02f) {
                for (int i = -1; i <= 1; i += 2) {
                    _p.Line(i * 18, up + 4, i * 20, 6 + MathF.Max(0f, i * step), 6, Palette.Hex(0x4F7A35));
                    _p.Line(i * 20, 6 + MathF.Max(0f, i * step), i * 20 + 10, 5 + MathF.Max(0f, i * step), 6, Palette.Hex(0x4F7A35));
                    _p.Line(i * 34, up + 62, i * 66, up + 84 + i * step * 2f, 6, Palette.Hex(0x4F7A35));
                }
            }
            _p.F = f.Move(0, up);
            _p.Box(0, 48, 74, 96, side, 5);
            _p.Triangle(-35, 94, 35, 94, 0, 138, side, 4);
            _p.Box(0, 136, 44, 18, band, 4);
            if (!_p.IsFlat) {
                _p.Box(0, 48, 74, 28, band);
                if (alive < 0.5f) {
                    for (int i = 0; i < Fridge.Length; i++) _p.Circle(-24 + i * 16, 48, 5.5f, i < left ? Palette.Cream : new Color(Palette.Ink, 0.45f));
                    if (left == 1) _p.Eye(0, 78, 7);
                } else {
                    _p.Eye(-15, 78, 9);
                    _p.Eye(15, 78, 9);
                    _p.Arc(0, 64, MathF.PI * 1.1f, MathF.PI * 1.9f, 16, 4, Palette.Ink);
                }
            }
            _p.F = f;
        }

        /// <summary>All there is to see of someone in the dark.</summary>
        public void Eyes(float t, float apart = 13f, float size = 9f) {
            float open = t % 3.1f < 0.13f ? 0.12f : 1f;
            for (int i = -1; i <= 1; i += 2) {
                _p.Oval(i * apart, 0, size, size * open, Palette.Cream);
                _p.Circle(i * apart + 2, 0, size * 0.45f * open, Palette.Ink);
            }
        }

        private const float _quarter = MathF.PI / 2f;
        private static readonly Color _paint = Palette.Hex(0xE0524F), _paintLight = Palette.Hex(0xFF8A78);

        private readonly Pen _p;
        private readonly Sprites _art;
    }
}
