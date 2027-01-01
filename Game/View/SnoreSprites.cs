using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>The bedroom, and the two people in it.</summary>
    public partial class SnoreSprites {
        public SnoreSprites(Pen pen, Sprites art) {
            _p = pen;
            _art = art;
        }

        public enum Sleeper { Asleep, Awake, Ill, Peaceful }

        /// <summary>On its back, with the chin to the left. The middle of the head is at the origin.</summary>
        /// <param name="open">How wide the mouth is, from 0 to 1.</param>
        public void Head(float t, float open, Sleeper mood, bool pin) {
            Color skin = mood == Sleeper.Ill ? Palette.Hex(0xA9C77A) : Palette.Skin, shade = mood == Sleeper.Ill ? Palette.Hex(0x86A85E) : Palette.Hex(0xDD9A6E);
            // A nightcap.
            _p.Triangle(36, 66, 62, -52, 176, -34, Palette.Hex(0x3F6FD0), 12);
            _p.Line(38, 70, 64, -56, 15, Palette.Cream);
            _p.Circle(184, -38, 19, Palette.Cream);
            _p.Circle(0, 0, 76, skin);
            _p.Circle(26, 76, 23, skin);
            _p.Oval(-44, 46, 38, 30, skin, 0.7f);
            if (_p.IsFlat) return;
            _p.Circle(30, 82, 13, mood == Sleeper.Ill ? shade : Palette.Hex(0xF2998A));
            _p.Circle(14, -14, 19, shade);
            _p.Circle(16, -12, 11, skin);
            for (int i = 0; i < 5; i++) _p.Circle(-62 + i * 9, 14 - i * 13, 2.5f, shade);
            // The mouth points up.
            float w = 8 + 25 * open, h = 7 + 15 * open;
            _p.Oval(-26, 66, w + 7, h + 6, shade, 0.5f);
            _p.Oval(-26, 68, w, h, Palette.Hex(0x6B2237), 0.5f);
            if (open > 0.4f) _p.Oval(-30, 60, w * 0.55f, h * 0.45f, Palette.Hex(0xE8677A), 0.5f);
            _p.Oval(-2, 74, 24, 9, Palette.Hex(0x6B3E2E), -0.9f);
            _p.Oval(-4, 84, 18, 8, Palette.Hex(0x6B3E2E), -0.4f);
            if (mood is Sleeper.Asleep or Sleeper.Peaceful) {
                _p.Arc(44, 50, MathF.PI * -0.15f, MathF.PI * 0.75f, mood == Sleeper.Peaceful ? 9 : 12, 3.5f, Palette.Ink);
            } else {
                _p.Circle(46, 52, 15, Color.White);
                _p.Circle(43, 57, 6, Palette.Ink);
                _p.Line(50, 74, 62, 62, 4, Palette.Hex(0x6B3E2E));
            }
            if (pin) Pin(26, 96, -0.1f);
        }
        /// <summary>A clothespin, closed on whatever is under it.</summary>
        public void Pin(float x, float y, float rotation = 0f) {
            Frame f = _p.F;
            _p.F = f.Move(x, y, rotation);
            _p.Box(-8, 10, 12, 52, Palette.Hex(0xE9A74A), 4, 0.1f);
            _p.Box(8, 10, 12, 52, Palette.Hex(0xF6C56E), 4, -0.1f);
            _p.Box(0, 12, 30, 7, Palette.Stone, 3);
            _p.F = f;
        }

        /// <summary>The bed, the blanket, and the belly under it. The origin is on the floor and X is the same as on the screen.</summary>
        /// <param name="belly">How full the lungs are.</param>
        public void BedBack() {
            _p.Box(1000, 250, 34, 430, _wood, 14);
            _p.Box(1000, 462, 52, 26, _woodLight, 12);
            _p.Box(545, 200, 900, 56, Palette.Cream, 24);
        }
        public void Blanket(float belly, bool body = true) {
            Color cover = Palette.Hex(0x2A9D8F), fold = Palette.Hex(0x5CC7B2);
            if (body) {
                _p.Oval(420, 212 + 28 * belly, 232, 118 + 28 * belly, cover);
                _p.Oval(190, 236, 60, 66, cover);
            } else {
                _p.Oval(400, 232, 260, 34, cover);
            }
            _p.Box(390, 176, 620, 108, cover, 26);
            _p.Box(390, 138, 620, 14, fold, 7);
            if (body) for (int i = 0; i < 5; i++) _p.Circle(262 + i * 78, 190 + 28 * belly + (118 + 28 * belly) * MathF.Sqrt(1f - MathF.Pow((262 + i * 78 - 420) / 232f, 2f)), 11, fold);
            _p.Box(545, 104, 930, 42, _wood, 10);
            _p.Box(545, 116, 900, 8, _woodLight, 4);
            _p.Box(98, 130, 34, 200, _wood, 14);
            _p.Box(98, 232, 50, 22, _woodLight, 11);
            _p.Box(98, 20, 26, 44, _wood, 6);
            _p.Box(1000, 20, 26, 44, _wood, 6);
        }

        public enum You { Tired, Asleep, Shocked, Cross }

        /// <summary>Sits up in bed. The bottom of the pajamas is at the origin.</summary>
        public void Partner(float t, You mood, float squash = 0f) {
            Color top = Palette.Hex(0xF08A4B);
            float breath = mood == You.Asleep ? MathF.Sin(t * 1.6f) * 3f : 0f;
            _p.Box(0, 74, 128, 170, top, 46);
            if (!_p.IsFlat) {
                for (int i = 0; i < 3; i++) _p.Circle(0, 46 + i * 36, 6, Palette.Cream);
                _p.Line(-62, 110, -52, 30, 15, Palette.Hex(0xD9723A));
                _p.Line(62, 110, 52, 30, 15, Palette.Hex(0xD9723A));
                _p.Circle(-50, 24, 15, Palette.Skin);
                _p.Circle(50, 24, 15, Palette.Skin);
            }
            Frame f = _p.F;
            _p.F = f.Move(mood == You.Asleep ? -8 : 0, 212 + breath - 20 * squash, mood == You.Asleep ? -0.22f : 0f);
            Face(mood);
            _p.F = f;
        }
        public void Face(You mood) {
            Color hair = Palette.Hex(0x4A2B33);
            _p.Circle(0, 66, 30, hair);
            _p.Circle(0, 4, 66, hair);
            _p.Oval(0, -8, 54, 52, Palette.Skin);
            if (!_p.IsFlat) {
                _p.Arc(0, 2, 0.35f, MathF.PI - 0.35f, 47, 11, hair);
                for (int i = -1; i <= 1; i += 2) {
                    float x = i * 23;
                    if (mood == You.Asleep) {
                        _p.Arc(x, -6, MathF.PI * 1.1f, MathF.PI * 1.9f, 11, 3, Palette.Ink);
                        continue;
                    }
                    _p.Oval(x, -18, 15, 9, Palette.Hex(0xA9678E));
                    _p.Circle(x, -6, mood == You.Shocked ? 17 : 14, Color.White);
                    if (mood != You.Shocked) _p.Arc(x, -6, 0.1f, MathF.PI - 0.1f, 9, 5.5f, Palette.Hex(0xDD9A6E));
                    _p.Circle(x - 3, -8, mood == You.Shocked ? 5 : 6, Palette.Ink);
                    if (mood == You.Cross) _p.Line(x - i * 13, 8, x + i * 13, 16, 3.5f, hair);
                }
                if (mood == You.Shocked) _p.Oval(0, -36, 9, 12, Palette.Hex(0x7A2B3A));
                else if (mood == You.Asleep) _p.Arc(0, -28, MathF.PI * 1.15f, MathF.PI * 1.85f, 10, 2.5f, Palette.Ink);
                else _p.Line(-11, -37, 11, -37, 3, Palette.Ink);
            }
        }

        /// <summary>A double window. Its middle is at the origin.</summary>
        /// <param name="open">How far the bottom half went up.</param>
        /// <param name="outside">Drawn behind the glass.</param>
        public void Window(float open, float day, Action outside) {
            _p.Box(0, 0, 330, 380, Palette.Hex(0xF7E3C0), 14);
            if (_p.IsFlat) return;
            _p.Box(0, 0, 290, 340, Color.Lerp(Palette.Hex(0x1B2A5E), Palette.Hex(0xFFD08A), day));
            outside();
            Sash(86);
            Sash(-86 + 158 * open);
            _p.Box(0, -198, 370, 26, Palette.Hex(0xF7E3C0), 8);
            _p.Box(0, -210, 360, 8, Palette.Hex(0xC9A57A), 4);

            void Sash(float y) {
                _p.Box(0, y, 286, 164, new Color(Palette.Hex(0x9FD3EA), 0.22f));
                _p.Line(-110, y - 30, -60, y + 50, 5, new Color(Color.White, 0.3f));
                _p.Box(0, y - 80, 290, 15, Palette.Cream, 4);
                _p.Box(0, y + 80, 290, 11, Palette.Cream, 4);
                _p.Box(0, y, 9, 164, Palette.Cream);
            }
        }
        public void Curtain(float side) {
            Color red = Palette.Hex(0xD9567C), dark = Palette.Hex(0xB33F66);
            _p.Triangle(side * 150, 218, side * 232, 218, side * 232, -236, red, 10);
            _p.Triangle(side * 216, -60, side * 168, -236, side * 236, -236, red, 10);
            _p.Line(side * 196, 208, side * 212, -20, 5, dark);
            _p.Line(side * 226, 208, side * 224, -226, 5, dark);
        }

        /// <summary>Hangs from the origin.</summary>
        /// <param name="pull">How far the cord is pulled.</param>
        public void Lamp(float on, float pull) {
            if (!_p.IsFlat && on > 0.02f) {
                _p.Circle(0, -96, 260, new Color(Palette.Hex(0xFFE08A), 0.10f * on));
                _p.Circle(0, -96, 160, new Color(Palette.Hex(0xFFE08A), 0.14f * on));
            }
            _p.Line(0, 0, 0, -50, 4, Palette.Ink);
            Cord(pull);
            _p.Circle(0, -106, 27, Color.Lerp(Palette.Hex(0x9A8FA8), Palette.Hex(0xFFF1B8), on));
            _p.Triangle(-40, -46, 40, -46, 0, -40, Palette.Hex(0xFFB23F), 12);
            _p.Triangle(-40, -46, 40, -46, 84, -104, Palette.Hex(0xFFB23F), 6);
            _p.Triangle(-40, -46, 84, -104, -84, -104, Palette.Hex(0xFFB23F), 6);
        }
        public void Cord(float pull) {
            _p.Line(46, -100, 46, -210 - pull, 2.5f, Palette.Cream);
            _p.Circle(46, -218 - pull, 13, Palette.Red);
        }

        public void Sock() {
            Color c = Palette.Hex(0xF2C14E);
            _p.Box(0, 20, 34, 66, c, 8);
            _p.Line(0, -14, 26, -22, 17, c);
            if (_p.IsFlat) return;
            _p.Box(0, 46, 36, 14, Palette.Red, 5);
            _p.Box(0, 24, 34, 8, Palette.Red);
            _p.Circle(32, -24, 11, Palette.Red);
            _p.Circle(-2, -2, 6, Palette.Hex(0xA8742E));
        }
        public void Harmonica(float t = 0f) {
            _p.Box(0, 0, 112, 38, Palette.Hex(0xB9C3D6), 10);
            if (_p.IsFlat) return;
            _p.Box(0, 0, 112, 13, Palette.Red);
            for (int i = 0; i < 6; i++) _p.Box(-40 + i * 16, 0, 9, 9, Palette.Ink, 2);
            _p.Line(-42, 13, 30, 13, 2.5f, Color.White);
        }
        /// <summary>Its bottom is at the origin.</summary>
        public void Clock(float t, bool rings) {
            float a = rings ? MathF.Sin(t * 60f) * 0.1f : 0f;
            Frame f = _p.F;
            _p.F = f.Move(0, 0, a);
            _p.Line(-22, 4, -16, 18, 5, Palette.Ink);
            _p.Line(22, 4, 16, 18, 5, Palette.Ink);
            _p.Circle(-24, 84, 15, Palette.LavaHot);
            _p.Circle(24, 84, 15, Palette.LavaHot);
            _p.Circle(0, 48, 42, Palette.Hex(0x3F6FD0));
            if (!_p.IsFlat) {
                _p.Circle(0, 48, 32, Palette.Cream);
                _p.Line(0, 48, 0, 70, 3.5f, Palette.Ink);
                _p.Line(0, 48, 15, 40, 3.5f, Palette.Ink);
            }
            _p.F = f;
            if (!rings) return;
            for (int i = -1; i <= 1; i += 2) {
                _p.Arc(i * 24, 84, i > 0 ? -0.3f : MathF.PI - 0.7f, i > 0 ? 0.7f : MathF.PI + 0.3f, 32, 3, Palette.LavaHot);
                _p.Arc(i * 24, 84, i > 0 ? -0.3f : MathF.PI - 0.7f, i > 0 ? 0.7f : MathF.PI + 0.3f, 46, 3, Palette.LavaHot);
            }
        }
        public void Pillow() {
            _p.Box(0, 0, 176, 84, Palette.Hex(0xBBD7F5), 34);
            for (int i = -1; i <= 1; i += 2) {
                _p.Triangle(i * 70, 30, i * 94, 46, i * 84, 14, Palette.Hex(0xBBD7F5), 4);
                _p.Triangle(i * 70, -30, i * 94, -46, i * 84, -14, Palette.Hex(0xBBD7F5), 4);
            }
            if (_p.IsFlat) return;
            _p.Box(0, 8, 142, 50, Palette.Hex(0xDCEBFC), 24);
        }
        public void Dog(float t, bool howls) {
            Color fur = Palette.Hex(0xC98B52), dark = Palette.Hex(0x8A5636);
            Frame f = _p.F;
            _p.Oval(0, -10, 44, 48, fur);
            _p.F = f.Move(0, 46, howls ? 0.9f + MathF.Sin(t * 5f) * 0.05f : 0f);
            _p.Circle(0, 0, 34, fur);
            _p.Oval(24, -6, 27, 17, Palette.Hex(0xE8B98A));
            _p.Circle(48, 0, 8, Palette.Ink);
            _p.Oval(-26, 4, 12, 28, dark, 0.3f);
            if (howls) {
                _p.Oval(34, -18, 13, 9, Palette.Hex(0x7A2B3A), 0.3f);
                _p.Arc(8, 10, 0.2f, MathF.PI - 0.2f, 7, 2.6f, Palette.Ink);
            } else {
                _p.Arc(8, 8, MathF.PI * 1.1f, MathF.PI * 1.9f, 7, 2.6f, Palette.Ink);
            }
            _p.F = f;
        }
        public void Note(Color c, bool two = false) {
            _p.Oval(-10, -14, 11, 8, c, 0.3f);
            _p.Line(0, -12, 0, 22, 3, c);
            if (two) {
                _p.Oval(18, -10, 11, 8, c, 0.3f);
                _p.Line(28, -8, 28, 26, 3, c);
                _p.Line(0, 22, 28, 26, 5, c);
            } else {
                _p.Line(0, 22, 14, 12, 4, c);
            }
        }
        /// <summary>He kept it all in.</summary>
        public void Balloon(float t) {
            _p.Circle(0, 0, 190, Palette.Hex(0x2A9D8F));
            for (int i = -1; i <= 1; i += 2) {
                _p.Oval(i * 196, 26, 34, 20, Palette.Skin, i * 0.4f);
                _p.Oval(i * 74, -192, 26, 34, Palette.Skin, i * -0.2f);
            }
            _p.Oval(-60, 70, 40, 24, new Color(Color.White, 0.3f), 0.6f);
            for (int i = 0; i < 4; i++) _p.Circle(0, 60 - i * 54, 9, Palette.Hex(0x5CC7B2));
            Frame f = _p.F;
            _p.F = f.Move(20, 204, -0.1f);
            Head(t, 0f, Sleeper.Awake, true);
            _p.F = f;
        }

        public void Icon(Hush move) {
            Frame f = _p.F;
            switch (move) {
                case Hush.Window:
                    _p.F = f.Move(0, 0, 0, 0.19f);
                    Window(0.4f, 0f, () => { });
                    break;
                case Hush.Lamp:
                    _p.F = f.Move(0, 46, 0, 0.5f);
                    Lamp(1f, -70f);
                    break;
                case Hush.Sock:
                    _p.F = f.Move(-8, -4, 0, 0.72f);
                    Sock();
                    break;
                case Hush.Pillow:
                    _p.F = f.Move(0, -10, 0, 0.42f);
                    Pillow();
                    _p.F = f;
                    _p.Triangle(-14, 20, 14, 20, 0, 38, Palette.Ink, 2);
                    break;
                case Hush.Smother:
                    _p.F = f.Move(0, 12, 0, 0.42f);
                    Pillow();
                    _p.F = f;
                    _p.Triangle(-14, -16, 14, -16, 0, -34, Palette.Ink, 2);
                    break;
                case Hush.Harmonica:
                    _p.F = f.Move(0, 0, -0.3f, 0.68f);
                    Harmonica();
                    break;
                case Hush.Pin:
                    _p.F = f.Move(0, -10, 0.3f, 1.1f);
                    Pin(0, 0);
                    break;
                case Hush.Clock:
                    _p.F = f.Move(0, -38, 0, 0.78f);
                    Clock(0f, false);
                    break;
                default:
                    for (int i = -1; i <= 1; i += 2) _p.Arc(i * 4, 0, i > 0 ? -0.8f : MathF.PI - 0.8f, i > 0 ? 0.8f : MathF.PI + 0.8f, 32, 4, Palette.Ink);
                    _p.Box(-4, -4, 30, 28, Palette.Skin, 9);
                    for (int i = 0; i < 4; i++) _p.Line(-15 + i * 7.5f, 2, -16 + i * 9, 22, 4.5f, Palette.Skin);
                    _p.Line(10, -8, 20, 4, 5, Palette.Skin);
                    break;
            }
            _p.F = f;
        }
        public void Icon(SnoreEnding ending) {
            Frame f = _p.F;
            switch (ending) {
                case SnoreEnding.Lullaby:
                    _p.F = f.Move(-6, -14, 0, 0.5f);
                    Head(0f, 0.1f, Sleeper.Peaceful, true);
                    _p.F = f.Move(-26, 26, 0, 0.62f);
                    Note(Palette.LavaHot, true);
                    break;
                case SnoreEnding.FootInMouth:
                    _p.F = f.Move(4, -20, 0, 0.52f);
                    Head(0f, 1f, Sleeper.Ill, false);
                    _p.F = f.Move(-10, 30, 0.2f, 0.5f);
                    Sock();
                    break;
                case SnoreEnding.Jukebox:
                    _p.Circle(0, -12, 34, Palette.Hex(0x2A9D8F));
                    _p.F = f.Move(0, -12, 0, 0.42f);
                    Harmonica();
                    _p.F = f.Move(-18, 32, 0, 0.5f);
                    Note(Palette.Ink);
                    _p.F = f.Move(20, 34, 0, 0.5f);
                    Note(Palette.Ink);
                    break;
                case SnoreEnding.FlyingSolo:
                    _p.F = f.Move(6, 12, -0.6f, 0.6f);
                    Harmonica();
                    _p.F = f;
                    for (int i = 0; i < 3; i++) _p.Line(-22 + i * 14, -14 - i * 4, -32 + i * 14, -36 - i * 3, 3.5f, Palette.Ink);
                    break;
                case SnoreEnding.TickTock:
                    _p.Circle(0, -6, 42, Palette.Hex(0x2A9D8F));
                    _p.F = f.Move(0, -32, 0, 0.56f);
                    Clock(0f, false);
                    break;
                case SnoreEnding.WakeUpCall:
                    _p.F = f.Move(0, -34, 0, 0.62f);
                    Clock(0.03f, true);
                    break;
                case SnoreEnding.HotAir:
                    _p.F = f.Move(-3, -12, 0, 0.16f);
                    Balloon(0f);
                    break;
                case SnoreEnding.HowlAlong:
                    _p.F = f.Move(-8, -24, 0, 0.72f);
                    Dog(0f, true);
                    break;
                case SnoreEnding.BlessYou:
                    Feather(-12, 10, 0.5f, 1.2f);
                    Feather(16, -8, -0.4f, 1.3f);
                    Feather(-14, -28, 1.1f, 1f);
                    break;
                case SnoreEnding.PillowFight:
                    _p.F = f.Move(0, 2, -0.5f, 0.42f);
                    Pillow();
                    _p.F = f;
                    Feather(-28, 28, 0.5f, 0.8f);
                    Feather(28, -28, 0.9f, 0.8f);
                    break;
                case SnoreEnding.BearHug:
                    _p.F = f.Move(8, -66, 0, 0.44f);
                    Partner(0f, You.Shocked);
                    _p.F = f;
                    _p.Line(-40, -6, 30, -22, 10, Palette.Skin);
                    break;
                default:
                    _p.Circle(0, -20, 26, Palette.LavaHot);
                    for (int i = 0; i < 7; i++) _p.Line(MathF.Cos(i * 0.52f) * 33, -20 + MathF.Sin(i * 0.52f) * 33, MathF.Cos(i * 0.52f) * 43, -20 + MathF.Sin(i * 0.52f) * 43, 4, Palette.LavaHot);
                    _p.Box(0, -40, 110, 40, Palette.Hex(0x2A9D8F));
                    break;
            }
            _p.F = f;
        }
        public void Feather(float x, float y, float rotation, float size) {
            Frame f = _p.F;
            _p.F = f.Move(x, y, rotation, size);
            _p.Oval(0, 0, 7, 17, Color.White);
            _p.Line(0, -22, 0, 12, 1.6f, Palette.Hex(0xBBD7F5));
            _p.F = f;
        }
        /// <summary>For the map: a small planet with someone asleep on it.</summary>
        public void Planet(float t, float radius) {
            Frame f = _p.F;
            _p.Circle(0, 0, radius, Palette.Hex(0x8A4A74));
            if (!_p.IsFlat) {
                _p.Circle(0, 0, radius - 24, Palette.Hex(0x6E3B5E));
                _p.Circle(0, 0, 90, Palette.Hex(0x50294A));
            }
            _p.F = f.Move(-150, radius - 26, 0, 0.27f);
            BedBack();
            _p.F = f.Move(36, radius + 52, 0, 0.27f);
            Head(t, 0.5f + 0.5f * MathF.Sin(t * 2f), Sleeper.Asleep, false);
            _p.F = f.Move(-150, radius - 26, 0, 0.27f);
            Blanket(0.5f + 0.5f * MathF.Sin(t * 2f));
            _p.F = f;
        }

        private static readonly Color _wood = Palette.Hex(0x9C5136), _woodLight = Palette.Hex(0xC9764A);
        private readonly Pen _p;
        private readonly Sprites _art;
    }
}
