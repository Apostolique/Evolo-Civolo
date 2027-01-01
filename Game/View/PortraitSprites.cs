using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>A family, a camera, and what it takes to get them to look at it.</summary>
    public class PortraitSprites {
        public PortraitSprites(Pen pen, Sprites art) {
            _p = pen;
            _art = art;
            _fridge = new FridgeSprites(pen, art);
        }

        public enum Mood { Calm, Upset, Happy, Scared, Sick, Chewing }

        private static readonly Color Chair = Palette.Hex(0xB5485D), ChairDark = Palette.Hex(0x8F3449), White = Palette.Hex(0xF4F0FA), Blush = Palette.Hex(0xF2998A), Mouth = Palette.Hex(0x7A2B3A), Green = Palette.Hex(0xA9C765);

        /// <param name="lids">1 when they're shut.</param>
        private void Eyes(float x, float y, float gap, float r, Vector2 look, float lids, Color skin) {
            if (_p.IsFlat) return;
            // Eyes are the last thing to go dark.
            Color light = _p.Light;
            _p.Light = Color.White;
            for (int i = -1; i <= 1; i += 2) {
                float at = x + i * gap;
                if (lids > 0.9f) {
                    _p.Arc(at, y + r * 0.3f, MathF.PI * 1.1f, MathF.PI * 1.9f, r * 0.8f, r * 0.2f, Palette.Ink);
                    continue;
                }
                _p.Circle(at, y, r, Color.White);
                _p.Circle(at + look.X * r * 0.42f, y + look.Y * r * 0.42f, r * 0.52f, Palette.Ink);
                _p.Circle(at + look.X * r * 0.42f + r * 0.16f, y + look.Y * r * 0.42f + r * 0.18f, r * 0.16f, Palette.Cream);
                if (lids > 0.1f) _p.Arc(at, y, MathF.PI * (0.5f - 0.42f * lids), MathF.PI * (0.5f + 0.42f * lids), r * 0.7f, r * 0.36f, skin);
            }
            _p.Light = light;
        }
        private void Smile(float x, float y, float r, float half = 3f) => _p.Arc(x, y, MathF.PI * 1.12f, MathF.PI * 1.88f, r, half, Palette.Ink);
        /// <summary>A hand on the nose.</summary>
        private void Pinch(float fromX, float fromY, float x, float y, Color sleeve, Color skin) {
            _p.Line(fromX, fromY, x, y - 8, 11, sleeve);
            _p.Circle(x, y, 13, skin);
        }

        /// <summary>He's in his chair, and 350 tall.</summary>
        public void Grandpa(float t, Mood mood, float lids, Vector2 look) {
            bool asleep = lids > 0.9f && mood == Mood.Calm;
            Color skin = mood == Mood.Sick ? Palette.Hex(0xC9D68F) : Palette.Hex(0xF2C3A0), wool = Palette.Hex(0x4C8C6B), dark = Palette.Hex(0x387053);
            for (int i = -1; i <= 1; i += 2) _p.Box(i * 92, 14, 24, 32, Palette.Hex(0x5E2A35), 6);
            _p.Box(0, 200, 236, 310, Chair, 64);
            if (!_p.IsFlat) for (int i = 0; i < 6; i++) _p.Circle(-60 + i % 3 * 60, 300 - i / 3 * 62, 6, ChairDark);
            _p.Box(0, 78, 250, 96, Chair, 24);
            for (int i = -1; i <= 1; i += 2) {
                _p.Line(i * 30, 112, i * 42, 24, 21, Palette.Hex(0x5D5A7E));
                _p.Oval(i * 46, 12, 32, 13, Palette.Hex(0xC98B52));
            }
            float breathe = MathF.Sin(t * (asleep ? 1.6f : 2.6f)) * (asleep ? 4f : 2f);
            _p.Box(0, 168 + breathe * 0.5f, 126, 146 + breathe, wool, 44);
            if (!_p.IsFlat) for (int i = 0; i < 3; i++) _p.Circle(0, 130 + i * 34, 6, Palette.Cream);
            for (int i = -1; i <= 1; i += 2) _p.Box(i * 116, 118, 52, 146, ChairDark, 24);
            bool up = mood == Mood.Scared;
            for (int i = -1; i <= 1; i += 2) {
                if (mood == Mood.Sick && i == 1) continue;
                float hx = up ? i * 118 : i * 104, hy = up ? 330 + 5 * MathF.Sin(t * 30f) : 190;
                _p.Line(i * 54, 214, hx, hy, 16, dark);
                _p.Circle(hx, hy, 17, skin);
            }
            Frame f = _p.F;
            _p.F = f.Move(asleep ? 12 : 0, (asleep ? 268 : 288) + breathe, asleep ? 0.34f : 0f);
            _p.Circle(-54, 0, 14, skin);
            _p.Circle(54, 0, 14, skin);
            _p.Oval(0, 6, 56, 58, skin);
            for (int i = -1; i <= 1; i += 2) _p.Circle(i * 54, 20, 15, White);
            if (!_p.IsFlat) {
                _p.Oval(-18, 46, 17, 7, Color.Lerp(skin, Color.White, 0.5f), 0.3f);
                for (int i = -1; i <= 1; i += 2) _p.Circle(i * 36, -12, 10, Color.Lerp(skin, Blush, 0.6f));
                Eyes(0, 12, 22, mood == Mood.Scared ? 15 : 13, look, mood == Mood.Scared ? 0f : lids, skin);
                for (int i = -1; i <= 1; i += 2) _p.Hoop(i * 22, 12, 21, 2.5f, Palette.Hex(0xC9912E));
                _p.Line(-3, 14, 3, 14, 2.5f, Palette.Hex(0xC9912E));
                for (int i = -1; i <= 1; i += 2) _p.Line(i * 14, 37, i * 32, mood == Mood.Scared ? 46 : 35, 5, White);
            }
            if (!_p.IsFlat) {
                if (mood == Mood.Scared || asleep) _p.Oval(0, -36, asleep ? 9 + breathe : 13, asleep ? 9 + breathe : 15, Mouth);
                else if (mood != Mood.Sick) Smile(0, -28, 15);
            }
            _p.Oval(-17, -20, 21, 10, White, 0.25f);
            _p.Oval(17, -20, 21, 10, White, -0.25f);
            _p.Circle(0, -8, 12, Color.Lerp(skin, Blush, 0.45f));
            if (mood == Mood.Sick) Pinch(62, -80, 2, -10, dark, skin);
            _p.F = f;
        }

        /// <summary>On a pouf, 245 tall.</summary>
        public void Baby(float t, Mood mood, bool rattle, bool bone, Vector2 look) {
            Color skin = mood == Mood.Sick ? Palette.Hex(0xC9D68F) : mood == Mood.Upset ? Palette.Hex(0xF59C86) : Palette.Hex(0xF7CDA8), suit = Palette.Hex(0x6CB8E0);
            _p.Box(0, 52, 136, 104, Palette.Hex(0xE7A83C), 30);
            if (!_p.IsFlat) for (int i = -1; i <= 1; i++) _p.Line(i * 36, 20, i * 36, 84, 3, Palette.Hex(0xC48723));
            bool cries = mood == Mood.Upset;
            float kick = MathF.Sin(t * (cries ? 16f : 4f)) * (cries ? 7f : 3f);
            for (int i = -1; i <= 1; i += 2) {
                _p.Line(i * 16, 112, i * 42, 106 + i * kick, 12, skin);
                float hx = i * 50, hy = cries ? 176 - i * kick : 138 + i * kick * 0.5f;
                if (i == 1 && (rattle || bone)) (hx, hy) = bone ? (26, 158) : (56, 168 + 8 * MathF.Sin(t * 13f));
                if (mood == Mood.Scared) hy = 196 + 4 * MathF.Sin(t * 30f + i);
                _p.Line(i * 22, 144, hx, hy, 9, suit);
                _p.Circle(hx, hy, 10, skin);
                if (i == 1 && rattle) {
                    Frame g = _p.F;
                    _p.F = g.Move(hx, hy, 0.3f + 0.35f * MathF.Sin(t * 13f), 0.62f);
                    Rattle();
                    _p.F = g;
                }
            }
            _p.Oval(0, 132, 34, 34, suit);
            _p.Oval(0, 112, 36, 17, Color.White);
            _p.Circle(0, 196, 46, skin);
            _p.Circle(-46, 192, 9, skin);
            _p.Circle(46, 192, 9, skin);
            _p.Arc(0, 236, -0.6f, MathF.PI, 9, 4, Palette.Hex(0x9A5A2A));
            if (_p.IsFlat) return;
            for (int i = -1; i <= 1; i += 2) _p.Circle(i * 31, 180, 9, Color.Lerp(skin, Blush, 0.7f));
            if (cries) {
                for (int i = -1; i <= 1; i += 2) {
                    _p.Line(i * 28, 208, i * 12, 202, 3.5f, Palette.Ink);
                    float fall = (t * 1.6f + i * 0.25f + 1f) % 1f;
                    _p.Oval(i * (30 + 34 * fall), 200 + 46 * fall * (1f - fall) * 2f - 46 * fall, 6, 9, Palette.Water);
                }
                _p.Oval(0, 174, 19, 17 + 3 * MathF.Sin(t * 16f), Mouth);
                _p.Oval(0, 166, 10, 6, Palette.Hex(0xE8677A));
                return;
            }
            Eyes(0, 204, 17, mood == Mood.Scared ? 12 : 10, look, mood == Mood.Sick ? 1f : 0f, skin);
            if (bone) {
                Frame g = _p.F;
                _p.F = g.Move(4, 172, -0.2f + 0.06f * MathF.Sin(t * 9f), 0.8f);
                Bone();
                _p.F = g;
                _p.Box(0, 176, 12, 12, Color.White, 2);
            } else if (mood == Mood.Scared) _p.Oval(0, 176, 11, 13, Mouth);
            else if (mood == Mood.Sick) _p.Circle(0, 186, 10, skin);
            else Smile(0, 184, 13);
        }

        /// <summary>300 tall, with a tongue that won't stay in.</summary>
        public void Kid(float t, Mood mood, Vector2 look) {
            bool laughs = mood == Mood.Happy;
            Color skin = mood == Mood.Sick ? Palette.Hex(0xC9D68F) : Palette.Hex(0xF7C79E), hair = Palette.Hex(0xE0752F), shirt = Palette.Hex(0x8A62C8);
            float shake = laughs ? MathF.Sin(t * 24f) * 3f : 0f;
            for (int i = -1; i <= 1; i += 2) {
                _p.Line(i * 18, 70, i * 22, 20, 11, skin);
                _p.Line(i * 18, 96, i * 21, 62, 18, Palette.Hex(0x3F5FB8));
                _p.Oval(i * 26, 10, 23, 11, Palette.Red);
            }
            _p.Box(shake * 0.5f, 136, 84, 92, shirt, 24);
            if (!_p.IsFlat) for (int i = 0; i < 2; i++) _p.Box(shake * 0.5f, 120 + i * 30, 84, 11, Palette.Hex(0xF2C14E));
            for (int i = -1; i <= 1; i += 2) {
                float hx = i * 62, hy = 98;
                if (laughs) (hx, hy) = (i * 20, 112);
                else if (mood == Mood.Scared) (hx, hy) = (i * 74, 226 + 4 * MathF.Sin(t * 30f));
                else if (mood != Mood.Sick && mood != Mood.Happy) (hx, hy) = (i * 66, 226);
                if (mood == Mood.Sick && i == 1) continue;
                _p.Line(i * 38, 160, hx, hy, 11, shirt);
                _p.Circle(hx, hy, 12, skin);
                // Thumbs in the ears.
                if (mood == Mood.Calm) for (int k = 0; k < 3; k++) _p.Line(hx, hy, hx + i * (14 - k * 3), hy + 4 + k * 9 + 3 * MathF.Sin(t * 9f + k), 4.5f, skin);
            }
            float y = 232;
            for (int i = 0; i < 6; i++) _p.Triangle(-50 + i * 17 + shake, y + 24, -32 + i * 17 + shake, y + 24, -47 + i * 19 + shake, y + 74 - MathF.Abs(i - 2.5f) * 7, hair, 5);
            _p.Circle(shake, y, 52, skin);
            _p.Arc(shake, y + 2, 0.5f, MathF.PI - 0.5f, 45, 9, hair);
            if (_p.IsFlat) return;
            for (int i = -1; i <= 1; i += 2) for (int k = 0; k < 3; k++) _p.Circle(shake + i * (28 + k % 2 * 8), y - 8 - k * 5, 2.2f, Palette.Hex(0xC9793F));
            if (laughs) {
                for (int i = -1; i <= 1; i += 2) _p.Arc(shake + i * 20, y + 4, 0.2f, MathF.PI - 0.2f, 10, 3, Palette.Ink);
                _p.Oval(shake, y - 20, 17, 13, Mouth);
                _p.Box(shake, y - 12, 24, 6, Color.White, 2);
                return;
            }
            Eyes(shake, y + 8, 19, mood == Mood.Scared ? 14 : 12, look, mood == Mood.Sick ? 1f : 0f, skin);
            if (mood == Mood.Scared) _p.Oval(0, y - 22, 12, 14, Mouth);
            else if (mood == Mood.Sick) Pinch(50, 150, 0, y - 6, shirt, skin);
            else {
                _p.Oval(0, y - 20, 17, 8, Mouth);
                _p.Oval(2 + 2 * MathF.Sin(t * 6f), y - 32, 11, 16, Palette.Hex(0xF06E86));
                _p.Line(2, y - 24, 2, y - 34, 1.6f, Palette.Hex(0xC94A68));
            }
        }
        /// <summary>It looks to the right. It's 230 wide and 170 tall.</summary>
        public void Dog(float t, Mood mood, Vector2 look) {
            Color fur = mood == Mood.Sick ? Palette.Hex(0xB5C27A) : Palette.Hex(0xD99A5B), dark = Palette.Hex(0x8A5636), belly = Palette.Hex(0xF6DDB8);
            bool lies = mood == Mood.Chewing;
            float run = mood == Mood.Calm ? 1f : 0f, step = MathF.Sin(t * 15f) * 16f * run, hop = MathF.Abs(MathF.Sin(t * 15f)) * 6f * run, low = lies ? -34 : 0;
            float wag = MathF.Sin(t * (lies ? 14f : 10f)) * (mood == Mood.Scared ? 2f : 14f);
            _p.Line(-70, 88 + hop + low, -108, 132 + wag + low, 10, fur);
            _p.Circle(-108, 132 + wag + low, 12, belly);
            if (lies) {
                _p.Oval(-44, 14, 34, 14, dark);
                _p.Oval(52, 12, 40, 12, fur);
            } else for (int i = 0; i < 4; i++) {
                float x = -58 + i * 34 + (i > 1 ? 14 : 0);
                _p.Line(x, 54, x + (i % 2 == 0 ? step : -step), 9, 10, i % 2 == 0 ? dark : fur);
            }
            _p.Oval(-4, 76 + hop + low, 78, 42, fur);
            if (!_p.IsFlat) {
                _p.Oval(8, 58 + hop + low, 50, 18, belly);
                _p.Oval(-34, 92 + hop + low, 24, 17, dark, 0.3f);
            }
            Frame f = _p.F;
            _p.F = f.Move(74, 122 + hop + low * 1.2f, lies ? 0.16f + 0.05f * MathF.Sin(t * 12f) : 0f);
            _p.Circle(0, 0, 40, fur);
            _p.Oval(32, -12, 30, 20, belly);
            _p.Oval(56, -3, 11, 9, Palette.Ink);
            if (lies) {
                Frame g = _p.F;
                _p.F = g.Move(38, -34, 0.25f, 0.8f);
                Bone();
                _p.F = g;
            }
            _p.Oval(-26, -4, 15, 34, dark, 0.25f);
            if (!_p.IsFlat) {
                if (mood == Mood.Sick) _p.Arc(8, 12, 0.2f, MathF.PI - 0.2f, 8, 3, Palette.Ink);
                else Eyes(10, 14, 11, mood == Mood.Scared ? 11 : 9, look, 0f, fur);
                if (mood == Mood.Calm) _p.Oval(34, -32, 9, 14, Palette.Hex(0xF06E86), 0.1f);
                else if (mood != Mood.Chewing) _p.Arc(34, -14, MathF.PI * 1.1f, MathF.PI * 1.7f, 13, 3, Palette.Ink);
            }
            _p.F = f;
        }
        /// <summary>It walked in front of the lens. The origin is the bottom of it.</summary>
        public void TailEnd(float t) {
            Color fur = Palette.Hex(0xD99A5B), dark = Palette.Hex(0x8A5636), belly = Palette.Hex(0xF6DDB8);
            float wag = MathF.Sin(t * 10f) * 30f;
            for (int i = -1; i <= 1; i += 2) _p.Box(i * 84, 60, 74, 160, fur, 34);
            _p.Oval(0, 170, 150, 126, fur);
            _p.Oval(-64, 196, 52, 44, dark, 0.4f);
            _p.Line(0, 240, 40 + wag, 372, 26, fur);
            _p.Circle(40 + wag, 372, 32, belly);
            _p.Arc(0, 176, MathF.PI * 1.1f, MathF.PI * 1.9f, 22, 5, dark);
            _p.Line(0, 150, 0, 92, 5, dark);
        }

        public void Horn(float squeeze) {
            _p.Triangle(4, 22, 58, 50, 58, -6, Palette.Hex(0xF2C14E), 6);
            _p.Oval(60, 22, 11, 34, Palette.Hex(0xC9912E));
            _p.Line(-22, 22, 20, 22, 7, Palette.Hex(0xC9912E));
            _p.Oval(-40, 22, 30 - 10 * squeeze, 25 + 3 * squeeze, Palette.Red);
            if (!_p.IsFlat) _p.Oval(-48, 32, 9, 5, Palette.Hex(0xF59C86), 0.4f);
        }
        /// <summary>It's held at 0, and its head is 62 above.</summary>
        public void Rattle() {
            _p.Hoop(0, -30, 15, 5, Palette.Hex(0x59C2A8));
            _p.Line(0, -14, 0, 38, 7, Palette.Hex(0x59C2A8));
            _p.Circle(0, 62, 32, Palette.Hex(0xF27CA8));
            if (_p.IsFlat) return;
            _p.Box(0, 62, 64, 13, Palette.Cream);
            _p.Circle(-12, 80, 5, Palette.LavaHot);
            _p.Circle(12, 80, 5, Palette.LavaHot);
            _p.Circle(0, 44, 5, Palette.LavaHot);
        }
        /// <summary>Around its middle, 104 wide.</summary>
        public void Bone() {
            _p.Line(-32, 0, 32, 0, 10, Palette.Bone);
            for (int i = -1; i <= 1; i += 2) for (int k = -1; k <= 1; k += 2) _p.Circle(i * 38, k * 11, 14, Palette.Bone);
            if (!_p.IsFlat) _p.Line(-22, 4, 14, 4, 2, Color.White);
        }
        public void Cheese() => _fridge.Cheese();
        public void Mouse(float t, float run) => _fridge.Mouse(t, run, 0f, FridgeSprites.Rodent.Hungry);

        /// <summary>The lens points to the left. The top of it is 430 above the floor.</summary>
        public void Camera(float turn) {
            for (int i = -1; i <= 1; i++) _p.Line(i * 6, 312, i * 66 + (i == 0 ? 14 : 0), 6, 8, Palette.Hex(i == 0 ? 0x6E3A2Eu : 0x8A4B38u));
            _p.Box(0, 318, 60, 24, Palette.Hex(0x35304A), 6);
            float k = MathF.Cos(turn * MathF.PI), side = MathF.Abs(k) < 0.15f ? 0.15f * MathF.Sign(k + 0.001f) : k;
            _p.Box(-62 * side, 374, 66 * MathF.Abs(side) + 10, 66, Palette.Hex(0x35304A), 6);
            _p.Box(-98 * side, 374, 24, 84, Palette.Hex(0xC9912E), 6);
            _p.Box(0, 376, 126, 106, Palette.Hex(0xA8633F), 12);
            if (!_p.IsFlat) {
                _p.Box(0, 376, 100, 80, Palette.Hex(0xC27C4E), 8);
                _p.Circle(0, 376, 24, Palette.Hex(0x8A4B38));
                _p.Circle(0, 376, 12, Palette.Hex(0xF2C14E));
                _p.Oval(-110 * side, 374, 5, 32, Palette.WaterLight);
            }
            _p.Box(0, 434, 76, 12, Palette.Hex(0x35304A), 4);
            _p.Line(58, 350, 84, 290, 3, Palette.Ink);
            _p.Line(84, 290, 82, 236, 3, Palette.Ink);
            _p.Oval(82, 216, 20, 25, Palette.Red);
            if (!_p.IsFlat) _p.Oval(75, 224, 5, 8, Palette.Hex(0xF59C86));
        }
        /// <summary>What's behind the camera, from too close.</summary>
        public void Photographer(float t) {
            _p.Box(0, -210, 420, 260, Palette.Hex(0x3F5FB8), 90);
            _p.Circle(0, 20, 190, Palette.Skin);
            _p.Arc(0, 30, 0.35f, MathF.PI - 0.35f, 176, 34, Palette.Hex(0x4A2B33));
            Eyes(0, 60, 66, 46, new Vector2(0f, -0.3f), 0f, Palette.Skin);
            _p.Oval(0, 2, 34, 28, Palette.Hex(0xE8A883));
            for (int i = -1; i <= 1; i += 2) {
                _p.Oval(i * 50, -44, 62, 22, Palette.Hex(0x4A2B33), i * -0.25f);
                _p.Line(i * 92, -34, i * 122, -4, 10, Palette.Hex(0x4A2B33));
            }
            _p.Oval(0, -96, 28, 34, Mouth);
        }

        public void Gold(float w, float h) {
            _p.Box(0, 0, w + 56, h + 56, Palette.Hex(0xB57C26), 20);
            _p.Box(0, 0, w + 40, h + 40, Palette.Hex(0xE5A93C), 14);
            for (int i = 0; i < 4; i++) _p.Circle((i % 2 * 2 - 1) * (w / 2 + 16), (i / 2 * 2 - 1) * (h / 2 + 16), 20, Palette.Hex(0xF2C766));
        }

        private void At(float x, float y, float size, Action draw, float turn = 0f) {
            Frame f = _p.F;
            _p.F = f.Move(x, y, turn, size);
            draw();
            _p.F = f;
        }
        private static readonly Vector2 Us = Vector2.Zero;
        public void Icon(Pose move) {
            switch (move) {
                case Pose.Honk:
                    At(-8, -16, 0.66f, () => Horn(0f));
                    break;
                case Pose.Rattle:
                    At(-4, -18, 0.58f, Rattle, 0.4f);
                    break;
                case Pose.Bone:
                    At(0, 0, 0.72f, Bone, -0.5f);
                    break;
                case Pose.BoneBaby:
                    At(0, -62, 0.45f, () => Baby(0f, Mood.Calm, false, false, Us));
                    At(0, -26, 0.5f, Bone, -0.3f);
                    break;
                case Pose.Cheese:
                    At(0, -22, 0.7f, Cheese);
                    break;
                case Pose.CheeseDog:
                    At(-12, -36, 0.36f, () => Dog(0f, Mood.Scared, Us));
                    At(20, 2, 0.4f, Cheese);
                    break;
                case Pose.Tickle:
                    At(0, -110, 0.48f, () => Kid(0f, Mood.Happy, Us));
                    break;
                default:
                    At(8, -124, 0.33f, () => Camera(move == Pose.Selfie ? 1f : 0f));
                    if (move == Pose.Selfie) _p.Arc(8, 2, 0.4f, MathF.PI - 0.4f, 38, 3.5f, Palette.Ink);
                    else for (int i = -1; i <= 1; i++) _p.Line(-36, 0 + i * 5, -46, i * 14, 3, Palette.Hex(0xE59E1F));
                    break;
            }
        }
        public void Icon(PortraitEnding ending) {
            switch (ending) {
                case PortraitEnding.PicturePerfect:
                    At(0, 0, 1f, () => { _p.Box(0, 0, 80, 64, Palette.Hex(0xE5A93C), 6); _p.Box(0, 0, 66, 50, Palette.Hex(0xF6C9A8)); });
                    At(-17, -24, 0.15f, () => Grandpa(0f, Mood.Calm, 0f, Us));
                    At(6, -24, 0.16f, () => Baby(0f, Mood.Calm, false, false, Us));
                    At(21, -24, 0.15f, () => Kid(0f, Mood.Happy, Us));
                    break;
                case PortraitEnding.NapShot:
                    At(0, -118, 0.44f, () => Grandpa(0f, Mood.Calm, 1f, Us));
                    At(32, 30, 0.8f, () => _art.Zed(1f, Palette.Ink));
                    break;
                case PortraitEnding.PhotoBawl:
                    At(0, -98, 0.52f, () => Baby(0.3f, Mood.Upset, false, false, Us));
                    break;
                case PortraitEnding.TailEnd:
                    At(0, -56, 0.26f, () => TailEnd(0f));
                    break;
                case PortraitEnding.TongueTied:
                    At(0, -116, 0.52f, () => Kid(0f, Mood.Calm, Us));
                    break;
                case PortraitEnding.LookAway:
                    for (int i = -1; i <= 1; i += 2) {
                        _p.Circle(i * 20, 0, 19, Color.White);
                        _p.Circle(i * 20 - 9, 7, 9, Palette.Ink);
                    }
                    break;
                case PortraitEnding.JumpScare:
                    At(-6, -26, 0.72f, () => Mouse(0f, 0f));
                    for (int i = -1; i <= 1; i++) _p.Line(i * 20, 34, i * 27, 44, 3.5f, Palette.Red);
                    break;
                case PortraitEnding.CutTheCheese:
                    for (int i = 0; i < 5; i++) _p.Circle(-26 + i * 13, 24 + i % 2 * 10, 14, Green);
                    At(-4, -38, 0.38f, () => Dog(0f, Mood.Sick, Us));
                    break;
                case PortraitEnding.Teething:
                    At(0, -98, 0.52f, () => Baby(0f, Mood.Calm, false, true, Us));
                    break;
                case PortraitEnding.Selfie:
                    At(0, 0, 0.24f, () => Photographer(0f));
                    break;
                default:
                    _p.Circle(0, 0, 46, Palette.Hex(0x1D1630));
                    for (int i = 0; i < 6; i++) {
                        float x = -26 + i / 2 * 26 + (i % 2 * 12 - 6), y = -8 + i / 2 % 2 * 20;
                        _p.Circle(x, y, 5, Color.White);
                        _p.Circle(x, y, 2.4f, Palette.Ink);
                    }
                    break;
            }
        }

        /// <summary>For the map: a small planet with a camera and a mouse on it.</summary>
        public void Planet(float t, float radius) {
            Frame f = _p.F;
            _p.Circle(0, 0, radius, Palette.Hex(0xE7A83C));
            if (!_p.IsFlat) {
                _p.Circle(0, 0, radius - 22, Palette.Hex(0xC9783C));
                _p.Circle(0, 0, 86, Palette.Hex(0x9A5236));
            }
            _p.F = f.Move(6, radius - 8, 0.04f, 0.32f);
            Camera(0f);
            _p.F = f.Move(6, radius + 130, 0.04f, 0.5f, true);
            Mouse(t, 0f);
            _p.F = f;
        }

        private readonly Pen _p;
        private readonly Sprites _art;
        private readonly FridgeSprites _fridge;
    }
}
