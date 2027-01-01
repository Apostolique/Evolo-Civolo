using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>What the bus looks like right now. Heights are in pixels, from how it stands when it's empty.</summary>
    public struct BusLook {
        /// <summary>How flat the tires are, from 0 to 1.</summary>
        public float Front, Back;
        /// <summary>How far the body went down.</summary>
        public float FrontLow, BackLow;
        /// <summary>How long it is. 1 is normal.</summary>
        public float Long;
        public bool HasRoof, IsGreased, IsSticky, HasDriver, HasElephant, IsNight;
        /// <summary>From 0 to 1, for everyone on board.</summary>
        public float Fright;
        public float Spin;
    }

    /// <summary>A bus, a bridge and some peanut butter.</summary>
    public class JamSprites {
        public JamSprites(Pen pen, Sprites art) {
            _p = pen;
            _art = art;
            _zoo = new ZooSprites(pen, art);
        }

        public const float BusTall = 318f, Gap = 276f;
        public static readonly Color Butter = Palette.Hex(0xC68642), ButterLight = Palette.Hex(0xE3AC66), Stone = Palette.Hex(0xA58FB0), StoneDark = Palette.Hex(0x7D688C), StoneLight = Palette.Hex(0xC2AFCB);
        private static readonly Color Yellow = Palette.Hex(0xFFC52E), YellowDark = Palette.Hex(0xE09A1C), Tire = Palette.Hex(0x35304A), Skin = Palette.Hex(0x9A95D6), SkinDark = Palette.Hex(0x7F79C0);

        /// <summary>The front is on the right, 235 from the middle.</summary>
        public void Bus(float t, in BusLook look) {
            float k = look.Long;
            Frame ground = _p.F;
            float lean = MathF.Atan2(look.FrontLow - look.BackLow, 280f * k);
            _p.F = ground.Move(0, 44 - (look.FrontLow + look.BackLow) / 2f, lean);
            Frame body = _p.F;
            void Box(float x1, float y1, float x2, float y2, Color c, float round = 0f) => _p.Box((x1 + x2) / 2f * k, (y1 + y2) / 2f - 44, (x2 - x1) * k, y2 - y1, c, round);

            // What's in it goes between the back of it and its sides.
            if (!_p.IsFlat) Box(-222, 130, 224, look.HasRoof ? 300 : 200, look.IsNight ? Palette.Hex(0xFFE9A0) : Palette.Hex(0x6FA9C9));
            else Box(-235, 36, 235, look.HasRoof ? BusTall : 190, Yellow, 26);
            if (!_p.IsFlat) {
                ReadOnlySpan<uint> shirts = [0xE8604F, 0x4FB58A, 0x8A62C8];
                for (int i = 0; i < 3; i++) {
                    _p.F = body.Move((-176 + i * 92) * k, look.HasElephant ? 58 : 66, 0f, 0.72f);
                    _art.Body(t + i * 0.7f, Palette.Hex(shirts[i]), Palette.Ink, 0f, look.Fright);
                    _p.Arc(0, 118, 0.2f, MathF.PI - 0.2f, 24, 7, Palette.Hex(i == 1 ? 0x3B2A24u : 0x9A5A2Au));
                }
                if (look.HasElephant) {
                    _p.F = body.Move(-66 * k, 148);
                    Head(t);
                }
                _p.F = body.Move(170 * k, 62, 0f, 0.74f);
                if (look.HasDriver) Driver(t, look.IsSticky, look.Fright);
                _p.F = body;
                _p.Line(212 * k, 92, 190 * k, 134, 5, Palette.Ink);
                if (look.IsSticky) for (int i = 0; i < 3; i++) _p.Circle((190 + i * 9) * k, 128 - i * 14, 11, Butter);
            }

            _p.F = body;
            if (!_p.IsFlat) {
                Box(-235, 36, 235, 176, Yellow, 18);
                Box(-235, 62, 235, 80, Palette.Ink);
                Box(-235, 96, 235, 104, YellowDark);
                Box(-235, 140, -216, look.HasRoof ? 290 : 196, Yellow);
                Box(218, 140, 235, look.HasRoof ? 290 : 196, Yellow);
                Box(106, 140, 124, look.HasRoof ? 290 : 196, Yellow);
                if (look.HasRoof) {
                    Box(-62, 140, -54, 290, YellowDark);
                    Roof(k);
                }
                // The door and the lights.
                Box(130, 44, 196, 170, YellowDark, 6);
                _p.Line(163 * k, 4, 163 * k, 122, 2, Yellow);
                _p.Circle(226 * k, 74, 11, look.IsNight ? Color.White : Palette.Cream);
                _p.Circle(-228 * k, 74, 9, Palette.Red);
                if (look.IsNight) _p.Triangle(236 * k, 74, 420 * k, 114, 420 * k, 10, new Color(Palette.Hex(0xFFF1B8), 0.35f));
            }
            if (look.IsGreased && look.HasRoof) {
                _p.Box(-40 * k, BusTall - 44, 330 * k, 16, Butter, 8);
                for (int i = 0; i < 5; i++) _p.Line((-170 + i * 62) * k, BusTall - 46, (-170 + i * 62) * k, BusTall - 62 - i * 17 % 23, 8, Butter);
                if (!_p.IsFlat) _p.Box(-50 * k, BusTall - 40, 250 * k, 4, ButterLight, 2);
            }
            if (look.HasElephant && !_p.IsFlat) {
                // Out of the window, there's no room in there.
                _p.F = body.Move(-66 * k, 148);
                float sway = MathF.Sin(t * 2.4f) * 10f;
                _p.Line(10, -6, 22 + sway * 0.4f, -52, 15, Skin);
                _p.Line(22 + sway * 0.4f, -52, 40 + sway, -84, 12, Skin);
            }
            _p.F = ground;
            Wheel(-140 * k, look.Back, look.Spin);
            Wheel(140 * k, look.Front, look.Spin);
        }
        /// <summary>It can also be left behind.</summary>
        public void Roof(float k = 1f) {
            _p.Box(0, BusTall - 62, 470 * k, 36, Yellow, 17);
            if (!_p.IsFlat) _p.Box(0, BusTall - 77, 440 * k, 6, YellowDark);
        }
        private void Wheel(float x, float flat, float spin) {
            float ry = 44 - flat * 15, rx = 44 + flat * 9;
            _p.Oval(x, ry, rx, ry, Tire);
            if (_p.IsFlat) return;
            _p.Oval(x, ry, 22, 22 - flat * 4, Palette.Hex(0xC9C2DA));
            for (int i = 0; i < 4; i++) {
                float a = spin + i * MathF.PI / 2f;
                _p.Circle(x + MathF.Cos(a) * 12, ry + MathF.Sin(a) * (12 - flat * 2), 3.5f, Tire);
            }
        }
        private void Head(float t) {
            float flap = MathF.Sin(t * 3f) * 0.07f;
            for (int i = -1; i <= 1; i += 2) {
                _p.Oval(i * 82, 4, 46, 54, SkinDark, i * flap);
                _p.Oval(i * 82, 4, 32, 40, Palette.Hex(0xF2A9C4), i * flap);
            }
            _p.Oval(0, 4, 74, 62, Skin);
            for (int i = -1; i <= 1; i += 2) {
                _p.Arc(i * 28, 14, 0.2f, MathF.PI - 0.2f, 9, 3, Palette.Ink);
                _p.Circle(i * 44, -8, 9, Palette.Hex(0xF2A9C4));
            }
        }
        public void Driver(float t, bool isSticky, float fright) {
            _art.Body(t, Palette.Hex(0x3F5FB8), Palette.Hex(0x2E3C6E), 0f, fright);
            _p.Box(4, 139, 54, 16, Palette.Hex(0x2E3C6E), 6);
            _p.Line(10, 132, 40, 132, 4, Palette.Ink);
            if (_p.IsFlat) return;
            _p.Line(0, 103, 18, 103, 4, Palette.Hex(0x6B4A3A));
            if (isSticky) _p.Circle(14, 100, 5, Butter);
        }
        /// <param name="down">From 0 to 1.</param>
        public void Pump(float down) {
            _p.Line(-14, 2, 14, 2, 4, Palette.Ink);
            _p.Line(0, 4, 0, 58, 9, Palette.Red);
            float y = 92 - down * 28;
            _p.Line(0, 58, 0, y, 3, Palette.Stone);
            _p.Line(-16, y, 16, y, 4.5f, Palette.Ink);
        }

        /// <summary>It's 320 wide and as tall at a scale of 1, and it looks to the right.</summary>
        public void Elephant(float t, ZooSprites.Mood mood, float run, float reach = 0f) =>
            _zoo.Elephant(t, mood, new Vector2(226 + 24 * reach, 92 + 150 * reach + 10 * MathF.Sin(t * 2f)), run);

        public void BridgeBack() {
            for (int i = 0; i < 2; i++) {
                float x = 8 + i * 160;
                _p.Box(x, Gap / 2f, 34, Gap + 10, StoneDark);
                _p.Box(x, 10, 46, 20, StoneDark, 4);
                for (int k = 0; k < 4; k++) _p.Box(x + (k % 2 * 10 - 5), 44 + k * 62, 20, 24, Palette.Hex(0x6E5A7E), 4);
            }
            _p.Box(88, Gap - 12, 176, 30, Palette.Hex(0x6E5A7E));
        }
        /// <param name="lift">How far the bridge is pushed up.</param>
        public void Bridge(float t, float lift) {
            Frame f = _p.F;
            _p.F = f.Move(0, lift, lift > 0f ? 0.05f : 0f);
            _p.Box(88, Gap + 52, 196, 104, Stone, 6);
            _p.Box(88, Gap + 108, 216, 18, StoneLight, 5);
            for (int i = 0; i < 4; i++) _p.Box(30 + i % 2 * 30 + i / 2 * 72, Gap + 44 + i % 2 * 28, 44, 20, StoneDark, 4);
            // Stripes, for those who can't read the sign.
            _p.Box(88, Gap + 9, 196, 18, Palette.Hex(0xFFD23F), 3);
            for (int i = 0; i < 5; i++) _p.Triangle(4 + i * 38, Gap + 1, 20 + i * 38, Gap + 1, 30 + i * 38, Gap + 17, Palette.Ink);
            for (int i = 0; i < 6; i++) _p.Line(-6 + i * 38, Gap + 116, -6 + i * 38, Gap + 150, 4, StoneLight);
            _p.Line(-10, Gap + 150, 188, Gap + 150, 5, StoneLight);
            _p.F = f;
        }
        public void Car(float t, Color c) {
            _p.Box(0, 24, 96, 28, c, 10);
            _p.Box(-4, 46, 54, 26, c, 10);
            if (!_p.IsFlat) _p.Box(-4, 45, 42, 16, Palette.Hex(0xBFE3F5), 5);
            for (int i = -1; i <= 1; i += 2) _p.Circle(i * 28, 11, 12, Tire);
        }

        /// <param name="full">How many spoons are left, out of 2.</param>
        public void Jar(float full) {
            _p.Box(0, 36, 66, 72, Palette.Hex(0xE6F1F3), 12);
            if (!_p.IsFlat && full > 0.02f) _p.Box(0, 6 + 29 * full / 2f, 54, 58 * full / 2f, Butter, 8);
            if (!_p.IsFlat) {
                _p.Box(0, 32, 66, 30, Palette.Cream);
                _p.Oval(-9, 32, 11, 9, ButterLight);
                _p.Oval(9, 32, 11, 9, ButterLight);
                _p.Circle(0, 32, 6, ButterLight);
            }
            _p.Box(0, 78, 72, 16, Palette.Red, 5);
        }
        public void Jack(float up) {
            _p.Box(0, 6, 80, 12, Palette.Red, 4);
            _p.Line(-28, 12, 0, 30 + up, 6, Palette.Red);
            _p.Line(28, 12, 0, 30 + up, 6, Palette.Red);
            _p.Line(0, 30 + up, 0, 38 + up, 7, Palette.Stone);
            _p.Box(0, 42 + up, 46, 9, Palette.Red, 3);
            _p.Line(30, 22, 58, 44, 4, Palette.Ink);
        }
        /// <summary>A bunch of them. The strings end at 0.</summary>
        public void Balloons(float t) {
            ReadOnlySpan<Vector3> all = [new(-52, 150, 0), new(44, 158, 1), new(-6, 204, 2), new(6, 120, 3)];
            ReadOnlySpan<uint> colors = [0xE8507E, 0x3F9BE0, 0x54BF6F, 0xF5803A];
            for (int i = 0; i < all.Length; i++) _p.Line(0, 0, all[i].X + 4 * MathF.Sin(t * 1.7f + i), all[i].Y - 36, 2, Palette.Ink);
            for (int i = 0; i < all.Length; i++) {
                float x = all[i].X + 4 * MathF.Sin(t * 1.7f + i);
                Color c = Palette.Hex(colors[i]);
                _p.Triangle(x - 8, all[i].Y - 42, x + 8, all[i].Y - 42, x, all[i].Y - 30, c, 2);
                _p.Oval(x, all[i].Y, 34, 41, c);
                if (!_p.IsFlat) _p.Oval(x - 12, all[i].Y + 15, 7, 11, Color.Lerp(c, Color.White, 0.6f), 0.4f);
            }
        }

        private void Mini(float x, float y, float size) {
            Frame f = _p.F;
            _p.F = f.Move(x, y, 0f, size);
            Bus(0f, new BusLook { Long = 1f, HasRoof = true, HasDriver = true });
            _p.F = f;
        }
        private void At(float x, float y, float size, Action draw, float turn = 0f) {
            Frame f = _p.F;
            _p.F = f.Move(x, y, turn, size);
            draw();
            _p.F = f;
        }
        public void Icon(Squeeze move) {
            Color line = Palette.Ink;
            void Arrow(float x, float y, int way) {
                _p.Line(x - way * 14, y, x + way * 6, y, 5, line);
                _p.Triangle(x + way * 6, y + 13, x + way * 6, y - 13, x + way * 22, y, line, 2);
            }
            switch (move) {
                case Squeeze.Drive or Squeeze.Reverse:
                    Mini(0, -18, 0.15f);
                    Arrow(0, -32, move == Squeeze.Drive ? 1 : -1);
                    break;
                case Squeeze.FrontTire or Squeeze.BackTire:
                    At(0, -26, 0.9f, () => Wheel(0, 1f, 0.4f));
                    for (int i = 0; i < 3; i++) _p.Line((move == Squeeze.FrontTire ? 1 : -1) * 26, 20, (move == Squeeze.FrontTire ? 1 : -1) * (38 - i * 12), 36 + i * 2, 3.5f, line);
                    break;
                case Squeeze.LetGo:
                    At(0, -44, 0.36f, () => Balloons(0f));
                    break;
                case Squeeze.Lift:
                    At(0, -4, 0.22f, () => Balloons(0f));
                    At(-8, -38, 0.15f, () => Elephant(0f, ZooSprites.Mood.Calm, 0f));
                    break;
                case Squeeze.Push:
                    At(-4, -38, 0.23f, () => Elephant(0f, ZooSprites.Mood.Calm, 0f));
                    break;
                case Squeeze.Jack:
                    At(0, -30, 0.95f, () => Jack(14f));
                    break;
                default:
                    At(-16, -34, 0.72f, () => Jar(2f));
                    if (move == Squeeze.ButterElephant) At(17, -28, 0.15f, () => Elephant(0f, ZooSprites.Mood.Calm, 0f));
                    else if (move == Squeeze.ButterDriver) At(23, -34, 0.44f, () => Driver(0f, false, 0f));
                    else {
                        Mini(20, -12, 0.1f);
                        if (move == Squeeze.ButterRoof) _p.Box(20, 21, 46, 7, Butter, 3);
                    }
                    break;
            }
        }
        public void Icon(JamEnding ending) {
            switch (ending) {
                case JamEnding.LowRider:
                    _p.Circle(0, 0, 48, Palette.Hex(0x8FD0EE));
                    At(-4, -30, 0.17f, () => Bus(0f, new BusLook { Long = 1f, HasRoof = true, HasDriver = true, HasElephant = true, Front = 1f, Back = 1f, FrontLow = 40f, BackLow = 40f }));
                    _p.Box(0, 27, 84, 15, Stone, 3);
                    break;
                case JamEnding.OpenTop:
                    At(0, -32, 0.17f, () => Bus(0f, new BusLook { Long = 1f, HasDriver = true, Fright = 1f }));
                    At(0, -32, 0.17f, () => { _p.F = _p.F.Move(-20, 150, 0.35f); Roof(); });
                    break;
                case JamEnding.Butterfingers:
                    At(0, -24, 0.17f, () => Bus(0f, new BusLook { Long = 1f, HasRoof = true, HasDriver = true, IsGreased = true, Fright = 1f }), 0.3f);
                    break;
                case JamEnding.RaisingTheRoof:
                    At(-9, -12, 0.17f, () => Elephant(0f, ZooSprites.Mood.Scared, 0f));
                    At(0, -36, 0.17f, () => Bus(0f, new BusLook { Long = 1f, HasDriver = true }));
                    break;
                case JamEnding.Blowout:
                    for (int i = 0; i < 9; i++) _p.Triangle(MathF.Cos(i * 0.7f - 0.2f) * 20, MathF.Sin(i * 0.7f - 0.2f) * 20, MathF.Cos(i * 0.7f + 0.2f) * 20, MathF.Sin(i * 0.7f + 0.2f) * 20, MathF.Cos(i * 0.7f) * 46, MathF.Sin(i * 0.7f) * 46, i % 2 == 0 ? Palette.Lava : Palette.LavaHot);
                    At(0, -20, 0.72f, () => Wheel(0, 1f, 0.4f));
                    break;
                case JamEnding.FoodComa:
                    At(-8, -34, 0.22f, () => Elephant(0f, ZooSprites.Mood.Asleep, 0f));
                    At(28, 30, 0.9f, () => _art.Zed(1f, Palette.Ink));
                    break;
                case JamEnding.FlightRisk:
                    At(0, -6, 0.24f, () => Balloons(0f));
                    At(-8, -46, 0.17f, () => Elephant(0f, ZooSprites.Mood.Scared, 0f));
                    break;
                case JamEnding.Accordion:
                    At(0, -36, 0.24f, () => Bus(0f, new BusLook { Long = 0.42f, HasRoof = true, HasDriver = true, Fright = 1f }));
                    break;
                case JamEnding.JackedUp:
                    Mini(0, -12, 0.17f);
                    At(0, -44, 0.6f, () => Jack(10f));
                    break;
                case JamEnding.RearEnded:
                    At(-16, -34, 0.16f, () => Elephant(0f, ZooSprites.Mood.Scared, 0f));
                    Mini(28, -34, 0.13f);
                    break;
                default:
                    _p.Box(0, 2, 62, 62, Palette.Hex(0x3F7BD1), 10);
                    _p.Line(-10, -18, -10, 22, 6, Palette.Cream);
                    _p.Hoop(0, 10, 18, 10, Palette.Cream);
                    break;
            }
        }

        /// <summary>For the map: a small planet with a bus that doesn't fit.</summary>
        public void Planet(float t, float radius) {
            Frame f = _p.F;
            _p.Circle(0, 0, radius, Palette.Hex(0x6DB65A));
            if (!_p.IsFlat) {
                _p.Circle(0, 0, radius - 22, Palette.Hex(0x8A7A9C));
                _p.Circle(0, 0, 86, Palette.Hex(0x675879));
            }
            _p.F = f.Move(-30, radius - 6, 0.12f, 0.32f);
            Bus(t, new BusLook { Long = 1f, HasRoof = true, HasDriver = true });
            _p.F = f.Move(34, radius - 10, -0.12f, 0.32f);
            if (!_p.IsFlat) BridgeBack();
            Bridge(t, 0f);
            _p.F = f;
        }

        private readonly Pen _p;
        private readonly Sprites _art;
        private readonly ZooSprites _zoo;
    }
}
