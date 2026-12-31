using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class EggSprites {
        /// <summary>Where it is while it lives its life. Everything loops, and starts from where it was sitting.</summary>
        /// <param name="show">In seconds, since it started.</param>
        /// <param name="on">Goes from 0 to 1 while it starts.</param>
        public static Frame Move(EggEnding life, Frame f, float show, float on) {
            float beat = MathF.Abs(MathF.Sin(show * 4f));
            switch (life) {
                case EggEnding.AllAboard:
                    return f.Move(Loop(show * 130f * on, 800f), MathF.Abs(MathF.Sin(show * 12f)) * 2f, 0f, 0.95f);
                case EggEnding.Sauna:
                    return f.Move(0, 14 * on);
                case EggEnding.Lighthouse:
                    return f.Move(0, 118 * on, 0, 1f - 0.12f * on);
                case EggEnding.FoamParty:
                    return f.Move(MathF.Sin(show * 2.5f) * 24f * on, beat * 16f, MathF.Sin(show * 5f) * 0.13f * on);
                case EggEnding.BlurryPhoto:
                    return f.Move(-34 * on, (16 + MathF.Sin(show * 1.3f) * 7f) * on, 0, 1f - 0.12f * on);
                case EggEnding.FrontRow: {
                    float d = (show * 250f * on + 330f) % (660f + MathF.Tau * _track);
                    var (x, y, turn) = (d - 330f, 0f, 0f);
                    if (d > 330f + MathF.Tau * _track) {
                        x = d - 330f - MathF.Tau * _track;
                    } else if (d > 330f) {
                        turn = x / _track;
                        x = MathF.Sin(turn) * _track;
                        y = _track - MathF.Cos(turn) * _track;
                    }
                    return f.Move(x, y + 4 * on, -turn, 1f - 0.52f * on);
                }
                case EggEnding.RockStar:
                    return f.Move(0, 20 * on + beat * 20f * on, MathF.Sin(show * 4f) * 0.12f * on);
                case EggEnding.Charge:
                    return f.Move(Loop(show * 230f * on, 800f), MathF.Abs(MathF.Sin(show * 5f)) * 34f * on, MathF.Sin(show * 10f) * 0.09f * on, 0.94f);
                case EggEnding.DoNotShake:
                    return f.Move(MathF.Sin(show * 45f) * 3f * on * MathF.Max(0f, 1f - Boom(show) * 2f), 0);
                case EggEnding.SmallHop: {
                    // It takes its time, there isn't much gravity.
                    float hop = show * 0.45f % 1f, way = MathF.Floor(show * 0.45f) % 4f;
                    float from = way switch { 0 => 0, 1 => -90, 2 => 0, _ => 90 }, to = way switch { 0 => -90, 1 => 0, 2 => 90, _ => 0 };
                    return f.Move(MathHelper.Lerp(from, to, hop) * on, (34 + 4f * hop * (1f - hop) * 130f) * on, MathF.Sin(show * 1.2f) * 0.15f * on, 1f - 0.2f * on);
                }
                case EggEnding.WarmUp:
                    return f.Move(MathF.Sin(show * 2f) * 34f * on, 0, MathF.Sin(show * 4f) * 0.06f * on);
                case EggEnding.HighScore:
                    return f.Move(MathF.Sin(show * 30f) * 1.4f * on, 0, 0, 1f + 0.12f * on + 0.02f * MathF.Sin(show * 8f) * on);
                case EggEnding.Barista:
                    return f.Move(MathF.Sin(show * 22f) * 4f * on * (show % 2.4f < 1f ? 1f : 0f), 34 * on);
                case EggEnding.LaundryDay:
                    return f.Move(MathF.Sin(show * 31f) * 3f * on, MathF.Abs(MathF.Sin(show * 17f)) * 5f * on, MathF.Sin(show * 13f) * 0.035f * on);
                case EggEnding.ModernArt:
                    return f.Move(-8 * on, 72 * on, -0.2f * on, 1f - 0.05f * on);
                case EggEnding.CaptainRust:
                    return f.Move(28 * MathF.Sin(show * 1.4f) * 0.4f * on, (92 + 6 * MathF.Sin(show * 1.4f)) * on, MathF.Sin(show * 1.4f) * 0.07f * on, 1f - 0.18f * on);
                case EggEnding.FireTruck:
                    return f.Move((86 + 4 * MathF.Sin(show * 3f)) * on, 0);
                case EggEnding.Thunderbird:
                    return f.Move(MathF.Sin(show * 1.3f) * 40f * on, (92 + MathF.Sin(show * 2.6f) * 18f) * on, MathF.Sin(show * 1.3f) * 0.1f * on, 1.05f);
                case EggEnding.SuperChicken:
                    return f.Move(MathF.Sin(show * 0.9f) * 90f * on, (120 + MathF.Sin(show * 1.8f) * 26f) * on, (0.18f + MathF.Cos(show * 0.9f) * 0.22f) * on);
                case EggEnding.Lifeguard:
                    return f.Move(-96 * on, 128 * on, 0, 1f - 0.22f * on);
                case EggEnding.GoodHairDay:
                    return f.Move(0, 0, MathF.Sin(show * 1.6f) * 0.05f * on);
                case EggEnding.DryCleanOnly:
                    return f.Move(0, (64 + beat * 22f) * on, 0, 1f - 0.54f * on);
                case EggEnding.PartlyCloudy:
                    return f.Move(MathF.Sin(show * 0.8f) * 46f * on, (150 + MathF.Sin(show * 1.7f) * 9f) * on);
                default:
                    return f;
            }
        }

        /// <summary>What shows up around it, from the ground up.</summary>
        public void Behind(EggEnding life, float t, float show) {
            Frame f = _p.F;
            Color dark = Palette.Hex(0x3A3350);
            switch (life) {
                case EggEnding.AllAboard:
                    for (int i = -30; i <= 30; i++) _p.Box(i * 34, -4, 14, 14, Palette.Wood, 3);
                    _p.Box(0, 1, 2080, 6, Palette.Stone, 2);
                    // The rest of the train.
                    Color[] paint = [Palette.Hex(0x3BA7D8), Palette.Hex(0x7CC79B)];
                    for (int i = 0; i < 2; i++) {
                        _p.F = f.Move(Loop(show * 130f - 190f - i * 158f, 800f), 0, 0, 0.95f);
                        _p.Line(70, 34, 110, 34, 4, dark);
                        _p.Box(0, 58, 138, 58, paint[i], 8);
                        _p.Box(0, 90, 148, 10, Palette.Cream, 4);
                        for (int j = -1; j <= 1; j++) _p.Box(j * 40, 62, 26, 26, Palette.Hex(0xFFE9A8), 5);
                        for (int s = -1; s <= 1; s += 2) Wheel(s * 42, 20, 17, -show * 7.8f, paint[i]);
                    }
                    break;
                case EggEnding.Sauna:
                    for (int i = 0; i < 9; i++) _p.Box(0, 16 + i * 30, 410, 28, i % 2 == 0 ? Palette.Hex(0xC98A55) : Palette.Hex(0xB97A48), 5);
                    _p.Triangle(-228, 276, 228, 276, 0, 356, Palette.Hex(0x7A4A38), 8);
                    _p.Box(0, 292, 176, 54, dark, 12);
                    bool lit = show % 3f > 0.12f && MathF.Abs(show % 3f - 0.3f) > 0.06f;
                    Text("SAUNA", 0, 293, 48, lit ? Palette.Hex(0xFF7FA5) : Palette.Hex(0x7A6A8E));
                    _p.Box(0, 4, 330, 30, Palette.Hex(0x8A5A3C), 6);
                    _p.Box(-120, 168, 70, 60, Palette.Hex(0x7A4A38), 6);
                    _p.Box(-120, 168, 56, 46, Palette.Hex(0xBFE3E0), 4);
                    _p.Line(-120, 146, -120, 190, 2, Palette.Hex(0x7A4A38));
                    break;
                case EggEnding.Lighthouse:
                    // It looks around.
                    float turn = MathF.Sin(show * 0.9f);
                    for (int s = -1; s <= 1; s += 2) {
                        float reach = 1200f * turn * s, wide = 40f + 170f * MathF.Abs(turn);
                        _p.Triangle(0, 272, reach, 272 + wide, reach, 272 - wide, new Color(Palette.Hex(0xFFF1B8), 0.75f));
                    }
                    for (int i = 0; i < 4; i++) _p.Box(0, 14 + i * 30, 124 - i * 10, 31, i % 2 == 0 ? Palette.Cream : Palette.Red, 3);
                    _p.Box(0, 118, 118, 12, dark, 3);
                    _p.Box(0, 22, 26, 40, dark, 12);
                    break;
                case EggEnding.FoamParty:
                    for (int i = 0; i < 6; i++) {
                        float a = -MathF.PI / 2f + (i - 2.5f) * 0.32f + MathF.Sin(show * 1.4f + i) * 0.14f;
                        float x = MathF.Cos(a) * 350, y = 340 + MathF.Sin(a) * 350;
                        _p.Triangle(0, 340, x - 26, y, x + 26, y, new Color(Neon(show + i * 0.7f), 0.38f));
                    }
                    _p.Line(0, 340, 0, 640, 2, dark);
                    _p.Circle(0, 340, 40, Palette.Hex(0xB9B4D6));
                    for (int i = 0; i < 18; i++) {
                        float a = i * 2.4f + show * 0.8f, r = 7f * MathF.Sqrt(i) + 3f;
                        _p.Box(MathF.Cos(a) * r, 340 + MathF.Sin(a) * r, 10, 10, i % 3 == 0 ? Color.White : i % 3 == 1 ? Palette.Hex(0x8E88B8) : Neon(show * 2f + i), 2);
                    }
                    break;
                case EggEnding.BlurryPhoto:
                    _p.Box(0, 158, 470, 372, Palette.Cream, 8);
                    _p.Box(0, 176, 430, 300, Palette.Hex(0x9DB4B8), 4);
                    _p.Oval(-110, 176, 90, 60, Palette.Hex(0x7F9BA2));
                    _p.Oval(80, 170, 120, 84, Palette.Hex(0x88A3A9));
                    _p.Box(0, 100, 430, 148, Palette.Hex(0x5E8793));
                    break;
                case EggEnding.FrontRow:
                    for (int i = -11; i <= 11; i++) _p.Box(i * 30, -8, 8, 18, Palette.Hex(0x4B62C9), 2);
                    for (int s = -1; s <= 1; s += 2) _p.Line(s * 150, -10, s * 60, _track * 2f + 4, 5, Palette.Hex(0x4B62C9));
                    for (int i = 0; i < 24; i++) {
                        float a = i * MathF.Tau / 24f;
                        _p.Line(MathF.Cos(a) * (_track + 1), _track + MathF.Sin(a) * (_track + 1), MathF.Cos(a) * (_track + 16), _track + MathF.Sin(a) * (_track + 16), 3, Palette.Hex(0x4B62C9));
                    }
                    _p.Hoop(0, _track, _track + 6, 7, Palette.Red);
                    _p.Hoop(0, _track, _track + 19, 5, Palette.Hex(0xF08A3C));
                    _p.Box(0, -1, 690, 7, Palette.Red, 3);
                    break;

                case EggEnding.RockStar:
                    for (int s = -1; s <= 1; s += 2) {
                        float lean = MathF.Sin(show * 1.7f + s) * 60f;
                        _p.Triangle(s * 170, 420, s * 60 + lean - 62, 8, s * 60 + lean + 62, 8, new Color(s < 0 ? Palette.Hex(0xF58AF0) : Palette.LavaHot, 0.4f));
                        float thump = 1f + 0.07f * MathF.Abs(MathF.Sin(show * 8f));
                        for (int i = 0; i < 2; i++) {
                            _p.Box(s * 190, 62 + i * 92, 104, 90, dark, 8);
                            _p.Circle(s * 190, 62 + i * 92, 34 * thump, Palette.Hex(0x6B6188));
                            _p.Circle(s * 190, 62 + i * 92, 15 * thump, dark);
                        }
                    }
                    _p.Box(0, 6, 540, 34, Palette.Hex(0x6E3FA8), 6);
                    _p.Box(0, 20, 540, 8, Palette.Hex(0xF0457D), 3);
                    break;
                case EggEnding.Charge:
                    _p.F = f.Move(178, 0);
                    _p.Box(0, 80, 110, 170, Palette.Hex(0xB7A9D6), 3);
                    for (int s = -1; s <= 1; s += 2) {
                        _p.Box(s * 58, 104, 44, 218, Palette.Hex(0xA193C6), 3);
                        for (int i = -1; i <= 1; i++) _p.Box(s * 58 + i * 16, 218, 10, 16, Palette.Hex(0xA193C6), 1);
                        _p.Box(s * 58, 150, 12, 28, dark, 6);
                    }
                    for (int i = -1; i <= 1; i++) _p.Box(i * 24, 172, 14, 18, Palette.Hex(0xB7A9D6), 1);
                    _p.Box(0, 32, 46, 76, Palette.Wood, 20);
                    for (int s = -1; s <= 1; s += 2) {
                        _p.Line(s * 58, 218, s * 58, 270, 2.6f, dark);
                        _p.Triangle(s * 58, 270, s * 58, 244, s * 58 + 36, 257 + MathF.Sin(show * 5f + s) * 5f, Palette.Hex(0x74C94C), 2);
                    }
                    break;
                case EggEnding.DoNotShake: {
                    float k = Boom(show);
                    _p.Box(0, 46, 480, 14, Palette.Wood, 4);
                    for (int s = -1; s <= 1; s += 2) _p.Box(s * 210, 18, 16, 50, Palette.Wood, 3);
                    Flask(-196, 66, t, Palette.Hex(0xF58AF0), 0f);
                    Flask(-140, 66, t + 0.3f, Palette.Hex(0x5CE0D8), 0f);
                    _p.Box(196, 84, 60, 62, Palette.Hex(0x8E88B8), 6);
                    _p.Box(196, 92, 44, 30, Palette.Ink, 4);
                    for (int i = 0; i < 4; i++) _p.Line(178 + i * 9, 92 + MathF.Sin(t * 9f + i) * 9f, 187 + i * 9, 92 + MathF.Sin(t * 9f + i + 1) * 9f, 1.6f, Palette.Hex(0xB9F56A));
                    if (k is > 0f and < 1f) {
                        // The kind of cloud that means it's over.
                        Color brew = new(Color.Lerp(Palette.Hex(0xC9FF8A), Palette.Hex(0x7CB84A), k), MathF.Min(1f, (1f - k) * 2.5f));
                        float r = 60 + 90 * MathF.Sqrt(k), y = 150 + 170 * MathF.Sqrt(k);
                        _p.Box(0, y * 0.5f, 60 + 20 * k, y, brew, 24);
                        for (int i = 0; i < 7; i++) {
                            float a = i * MathF.Tau / 7f + k;
                            _p.Circle(MathF.Cos(a) * r * 0.9f, y + MathF.Sin(a) * r * 0.45f, r * 0.55f, brew);
                        }
                    }
                    break;
                }
                case EggEnding.SmallHop:
                    _p.Circle(0, 170, 262, Palette.City.Sky4);
                    for (int i = 0; i < 26; i++) {
                        float a = i * 2.4f, r = 244f * MathF.Sqrt((i + 0.5f) / 26f);
                        _p.Circle(MathF.Cos(a) * r, 170 + MathF.Sin(a) * r, 1.4f + i % 3 + MathF.Sin(show * 3f + i) * 0.8f, Palette.Cream);
                    }
                    _p.Circle(-168, 280, 32, Palette.Hex(0x3BA7D8));
                    _p.Oval(-178, 288, 14, 10, Palette.Leaf);
                    _p.Oval(-156, 270, 12, 8, Palette.Leaf);
                    _p.Oval(0, -40, 274, 90, Palette.Hex(0xCFC3E3));
                    _p.Oval(-120, 8, 32, 9, Palette.Hex(0xA99BC8));
                    _p.Oval(60, -14, 44, 11, Palette.Hex(0xA99BC8));
                    _p.F = f.Move(172, 28, 0.16f, 1.25f);
                    _art.Capsule(show);
                    _p.F = f;
                    _p.Line(-196, 20, -196, 108, 3, Palette.Cream);
                    _p.Box(-168, 92, 54, 34, Palette.Hex(0x74C94C), 3);
                    _p.F = f.Move(-168, 78, 0, 0.36f);
                    Frog(null, 1f, Look.Open);
                    break;
                case EggEnding.WarmUp:
                    _p.Box(0, 150, 520, 300, Palette.Hex(0xF7A9C0), 16);
                    for (int i = 0; i < 5; i++) _p.Box(-208 + i * 104, 150, 50, 300, Palette.Hex(0xF9BCCB));
                    _p.Box(0, 250, 230, 60, Palette.Hex(0x6E3FA8), 14);
                    Text(((int)(show * 1.9f) % 4) switch { 1 => "AND TWO", 3 => "RIBBIT", _ => "AND ONE" }, 0, 251, 40, Palette.LavaHot);
                    _p.Box(0, 0, 520, 22, Palette.Hex(0x6E3FA8), 6);
                    for (int s = -1; s <= 1; s += 2) {
                        _p.F = f.Move(s * 176, 10, MathF.Sin(show * 4f) * 0.06f, 0.62f);
                        Frog(null, show, Look.Happy, 0.5f + 0.5f * MathF.Sin(show * 6f), 0.5f - 0.5f * MathF.Sin(show * 6f), s < 0 ? Palette.Hex(0x5CC9C0) : Palette.Hex(0xE9C46A));
                        _p.Box(0, 112, 118, 12, Palette.Hex(0x3BA7D8), 5);
                    }
                    break;
                case EggEnding.HighScore:
                    for (int i = 0; i < 7; i++) {
                        _p.F = f.Move((i - 3) * 34, 150 - MathF.Abs(i - 3) * 34, (i - 3) * 0.22f, 1.6f + 0.2f * MathF.Sin(show * 7f + i * 2));
                        _art.Flame(show + i);
                    }
                    for (int s = -1; s <= 1; s += 2) {
                        _p.F = f.Move(s * 190, 0, 0, 0.66f, s > 0);
                        // Nobody else gets a turn.
                        if (s < 0) Chicken(null, show, Look.Open);
                        else Frog(null, show + 1f, Look.Open);
                    }
                    break;

                case EggEnding.Barista:
                    _p.Box(0, 140, 440, 250, Palette.Hex(0xF3D9A8), 10);
                    for (int i = 0; i < 9; i++) {
                        Color c = i % 2 == 0 ? Palette.Hex(0x2F7D5B) : Palette.Cream;
                        _p.Box(-200 + i * 50, 290, 50, 58, c);
                        _p.Circle(-200 + i * 50, 262, 25, c);
                    }
                    _p.Box(-146, 196, 100, 78, Palette.Hex(0x4A3A44), 6);
                    Text("COFFEE", -146, 214, 22, Palette.Cream);
                    for (int i = 0; i < 2; i++) _p.Line(-184, 194 - i * 14, -112 - i * 18, 194 - i * 14, 2, Palette.Hex(0xBDB0B8));
                    _p.Box(150, 172, 96, 8, Palette.Wood, 2);
                    for (int i = 0; i < 3; i++) _p.Box(122 + i * 28, 188, 18, 24, i == 1 ? Palette.Red : Palette.Hex(0x59C3B0), 4);
                    break;
                case EggEnding.LaundryDay:
                    for (int s = -1; s <= 1; s += 2) _p.Line(s * 250, 0, s * 250, 280, 6, Palette.Wood);
                    for (int i = 0; i < 10; i++) _p.Line(-250 + i * 50, Rope(-250 + i * 50), -200 + i * 50, Rope(-200 + i * 50), 2, Palette.Cream);
                    for (int i = 0; i < 5; i++) {
                        float x = -190 + i * 95;
                        _p.F = f.Move(x, Rope(x), MathF.Sin(show * 2f + i) * 0.12f);
                        Clothes(i);
                    }
                    break;
                case EggEnding.ModernArt:
                    _p.Box(0, 170, 480, 340, Palette.Hex(0xEDE6F0), 6);
                    _p.Box(0, 6, 480, 16, Palette.Hex(0xB97A48), 2);
                    _p.Triangle(-190, 350, -96, 0, 90, 0, new Color(Palette.Hex(0xFFE9A8), 0.7f));
                    _p.Box(178, 236, 76, 92, Palette.Hex(0xC98A55), 3);
                    _p.Box(178, 236, 62, 78, Palette.Cream);
                    _p.F = f.Move(178, 208, 0, 0.36f);
                    Chicken(null, 1f, Look.Open);
                    _p.F = f;
                    _p.Box(0, 36, 130, 72, Color.White, 3);
                    _p.Box(0, 70, 146, 12, Palette.Hex(0xD8D0E0), 3);
                    _p.Box(30, 34, 52, 26, Palette.Cream, 2);
                    Text("SOLD", 30, 34, 20, Palette.Red);
                    break;
                case EggEnding.CaptainRust:
                    float tilt = MathF.Sin(show * 1.4f) * 0.07f;
                    _p.F = f.Move(0, 6 * MathF.Sin(show * 1.4f), tilt);
                    _p.Line(-96, 80, -96, 400, 7, Palette.Wood);
                    _p.Box(-96, 386, 150, 9, Palette.Wood, 4);
                    _p.Box(-96, 232, 150, 9, Palette.Wood, 4);
                    _p.Box(-96, 310, 134, 144, Palette.Hex(0x3A2B4F), 10);
                    _p.Circle(-96, 318, 32, Palette.Cream);
                    _p.Box(-96, 290, 34, 24, Palette.Cream, 5);
                    for (int s = -1; s <= 1; s += 2) _p.Circle(-96 + s * 12, 316, 8, Palette.Hex(0x3A2B4F));
                    _p.Triangle(-96, 442, -96, 414, -44, 428 + MathF.Sin(show * 6f) * 5f, Palette.Red, 2);
                    _p.Line(-96, 442, -96, 400, 4, Palette.Wood);
                    break;
                case EggEnding.FireTruck: {
                    float fire = 0.55f + 0.45f * MathF.Sin(show * 1.3f + 1.5f);
                    _p.F = f.Move(-196, 0);
                    _p.Box(0, 44, 100, 90, Palette.Hex(0xF3D9A8), 4);
                    _p.Triangle(-66, 88, 66, 88, 0, 142, Palette.Hex(0x7A4A38), 5);
                    _p.Box(0, 32, 30, 56, Palette.Wood, 4);
                    for (int i = 0; i < 3; i++) {
                        _p.F = f.Move(-232 + i * 36, 92 + (i == 1 ? 30 : 0), 0, fire * (0.8f + 0.2f * MathF.Sin(show * 5f + i)));
                        _art.Flame(show + i);
                    }
                    break;
                }
                case EggEnding.GreenThumb:
                    _p.F = f.Move(-176, 330, 0, 0.62f);
                    _art.Sun(show, 0.3f, 0f);
                    _p.F = f;
                    for (int i = 0; i < 6; i++) {
                        if (i is 2 or 3) continue;
                        _p.F = f.Move(-225 + i * 90, 0, MathF.Sin(show * 1.8f + i) * 0.08f, 0.8f + i % 3 * 0.24f);
                        _art.Sunflower(1f, 1f);
                    }
                    for (int i = 0; i < 9; i++) {
                        _p.F = f.Move(-250 + i * 62, 0, 0, 0.9f);
                        _art.Tuft(show + i);
                    }
                    break;

                case EggEnding.Thunderbird:
                    for (int i = 0; i < 3; i++) {
                        float x = -180 + i * 180, y = 372 + i % 2 * 26;
                        float flash = (show * 0.8f + i * 0.37f) % 1f;
                        if (flash < 0.22f) {
                            _p.F = f.Move(x + 20, y - 100, 0.1f * (i - 1), 1.5f);
                            _art.Bolt();
                        }
                        _p.F = f.Move(x + MathF.Sin(show + i) * 8f, y, 0, 1.2f);
                        _art.Cloud(1f);
                    }
                    Rain(f, show, 60);
                    break;
                case EggEnding.SuperChicken:
                    for (int i = 0; i < 7; i++) {
                        float high = 96 + i * 53 % 90;
                        _p.F = f.Move(-228 + i * 76, 0, 0, 1.2f);
                        _art.Tower(high, 5, i % 3 == 0 ? Palette.Hex(0x8E88C8) : i % 3 == 1 ? Palette.Hex(0x7A74B6) : Palette.Hex(0xA49EDA), 1f, show, i + 2);
                    }
                    break;
                case EggEnding.Lifeguard:
                    for (int i = 0; i < 2; i++) {
                        _p.F = f.Move(-150 + i * 270, 392, 0, 1.15f);
                        _art.Cloud(0.9f);
                        if ((show * 0.7f + i * 0.5f) % 1f > 0.18f) continue;
                        _p.F = f.Move(-140 + i * 270, 300, 0.1f, 1.3f);
                        _art.Bolt();
                    }
                    _p.F = f.Move(-96, 0);
                    for (int s = -1; s <= 1; s += 2) _p.Line(s * 62, -6, s * 40, 128, 6, Palette.Cream);
                    for (int i = 0; i < 3; i++) _p.Line(-56 + i * 6, 26 + i * 34, 56 - i * 6, 26 + i * 34, 5, Palette.Hex(0xE8DCC8));
                    _p.Box(0, 168, 116, 92, Palette.Red, 8);
                    _p.Box(0, 126, 124, 12, Palette.Cream, 4);
                    break;
                case EggEnding.GoodHairDay:
                    _p.Box(0, 200, 330, 380, Palette.Hex(0x6E3FA8), 30);
                    _p.Box(0, 200, 278, 328, Palette.Hex(0xBFE3E0), 16);
                    _p.Triangle(-130, 200, -40, 360, -110, 360, new Color(Color.White, 0.5f));
                    for (int i = 0; i < 14; i++) {
                        bool side = i < 10;
                        float x = side ? (i % 2 == 0 ? -152 : 152) : -78 + (i - 10) * 52, y = side ? 60 + i / 2 * 70 : 377;
                        _p.Circle(x, y, 10, (i + (int)(show * 3f)) % 3 == 0 ? Palette.LavaHot : Palette.Cream);
                    }
                    break;
                case EggEnding.DryCleanOnly:
                    // It's the size of a sock now.
                    Tub(1f);
                    break;
                case EggEnding.PartlyCloudy:
                    Color[] bow = [Palette.Red, Palette.Hex(0xF08A3C), Palette.LavaHot, Palette.Hex(0x7CC95A), Palette.Hex(0x3BA7D8), Palette.Hex(0x8C6BD8)];
                    for (int i = 0; i < bow.Length; i++) _p.Arc(0, 0, 0f, MathF.PI, 252 - i * 17, 9, bow[i]);
                    _p.F = f.Move(186, 330, 0, 0.72f);
                    _art.Sun(show, 0.4f, 0f);
                    break;
            }
            _p.F = f;

            static float Rope(float x) => 268f - 34f * (1f - x * x / 62500f);
        }

        /// <summary>What goes in front of it.</summary>
        public void Before(EggEnding life, float t, float show) {
            Frame f = _p.F;
            switch (life) {
                case EggEnding.Sauna:
                    for (int i = 0; i < 6; i++) _p.Circle(134 + i % 3 * 26 - i / 3 * -12, 10 + i / 3 * 20, 18, i % 2 == 0 ? Palette.Stone : Palette.StoneDark);
                    Puffs(164, 40, 6, show * 0.8f, 190, 20, Color.White, -20);
                    Puffs(-150, 10, 4, show * 0.6f, 150, 17, Color.White, 20);
                    _p.F = f.Move(-168, -2);
                    SaunaBucket();
                    break;
                case EggEnding.Lighthouse:
                    _p.F = f.Move(Loop(show * 46f + 170f, 700f), 2 + MathF.Sin(show * 3f) * 7f, MathF.Sin(show * 2.4f) * 0.24f, 1.15f);
                    _art.Boat();
                    _p.F = f;
                    Sea(show, 2);
                    break;
                case EggEnding.FoamParty:
                    for (int i = 0; i < 80; i++) {
                        float x = -1040 + i * 26, bob = MathF.Sin(show * 2f + i * 1.3f) * 4f;
                        _p.Circle(x, -4 + i * 7 % 13 + bob, 27 + i * 5 % 9, i % 3 == 0 ? Palette.Hex(0xE6F3FB) : Color.White);
                    }
                    for (int i = 0; i < 9; i++) {
                        float k = (show * 0.22f + i * 0.618f) % 1f;
                        _p.Hoop(-240 + i * 60 + MathF.Sin(show + i) * 14f, 20 + k * 330, 9 + i % 4 * 3, 2.4f, new Color(Color.White, 0.9f * MathF.Min(1f, (1f - k) * 4f)));
                    }
                    break;
                case EggEnding.BlurryPhoto:
                    _p.Box(0, 44, 430, 40, Palette.Hex(0x5E8793));
                    for (int i = 0; i < 6; i++) _p.Line(-190 + i * 72 + MathF.Sin(show + i) * 6f, 50 - i % 3 * 9, -160 + i * 72 + MathF.Sin(show + i) * 6f, 50 - i % 3 * 9, 2, Palette.Hex(0x9DB4B8));
                    _p.Box(0, 0, 470, 54, Palette.Cream, 8);
                    Text("WHAT IS THIS??", 0, 0, 34, Palette.Hex(0x4B62C9));
                    // Someone keeps taking more of them.
                    float flash = show % 3.2f;
                    if (flash < 0.3f) _p.Box(0, 176, 430, 300, new Color(Color.White, 0.9f * (1f - flash / 0.3f)));
                    break;
                case EggEnding.FrontRow: {
                    _p.Oval(228, -10, 84, 20, Palette.Water);
                    _p.Oval(228, -8, 62, 11, Palette.WaterLight);
                    float d = (show * 250f + 330f) % (660f + MathF.Tau * _track) - 330f - MathF.Tau * _track, wet = (d - 170f) / 330f;
                    if (d < -200f) wet = (d + 660f + MathF.Tau * _track - 170f) / 330f;
                    if (wet is > 0f and < 1f) {
                        for (int i = 0; i < 12; i++) {
                            float x = (i - 5.5f) * 26f * wet;
                            _p.Circle(228 + x, 4 + 4f * wet * (1f - wet) * (60 + i * 37 % 90), 9 * (1f - wet) + 2, Palette.WaterLight);
                        }
                    }
                    break;
                }
                case EggEnding.RockStar:
                    for (int i = 0; i < 9; i++) {
                        float x = -256 + i * 64, y = -30 + MathF.Abs(MathF.Sin(show * 4f + i * 1.1f)) * 16f;
                        _p.Circle(x, y, 21, Palette.Hex(0x4A3E78));
                        for (int s = -1; s <= 1; s += 2) _p.Line(x + s * 20, y - 14, x + s * 25, y + 30 + (i + s) % 3 * 5, 5, Palette.Hex(0x4A3E78));
                    }
                    break;
                case EggEnding.Charge:
                    Dust(f, Loop(show * 230f, 800f) - 70f, show);
                    break;
                case EggEnding.WarmUp:
                    _p.F = f.Move(-228, 4);
                    float bass = 1f + 0.1f * MathF.Abs(MathF.Sin(show * 8f));
                    _p.Box(0, 26, 88, 48, Palette.Ink, 8);
                    _p.Arc(0, 48, 0.2f, MathF.PI - 0.2f, 26, 3, Palette.Ink);
                    for (int s = -1; s <= 1; s += 2) {
                        _p.Circle(s * 23, 24, 16 * bass, Palette.Hex(0x8E88B8));
                        _p.Circle(s * 23, 24, 7 * bass, Palette.LavaHot);
                    }
                    break;
                case EggEnding.Barista:
                    _p.Box(0, 14, 460, 60, Palette.Hex(0x8A5A3C), 6);
                    _p.Box(0, 46, 484, 14, Palette.Hex(0xC98A55), 5);
                    string[] names = ["QATE", "QOB", "SAM?"];
                    for (int i = 0; i < 3; i++) {
                        _p.F = f.Move(i == 0 ? -186 : i == 1 ? -112 : 186, 54);
                        _p.Triangle(-19, 44, 19, 44, 0, -30, Palette.Cream);
                        _p.Box(0, 22, 32, 44, Palette.Cream, 4);
                        _p.Box(0, 46, 40, 8, Palette.Hex(0x2F7D5B), 3);
                        _p.Box(0, 22, 34, 18, Palette.Hex(0xE9B872), 2);
                        Text(names[i], 0, 22, 13, Palette.Ink);
                        Puffs(0, 52, 3, show + i, 40, 6, Color.White);
                    }
                    break;
                case EggEnding.LaundryDay:
                    for (int i = 0; i < 78; i++) {
                        float x = -1040 + i * 27, bob = MathF.Sin(show * 3f + i * 1.7f) * 3f, up = 26f * MathF.Exp(-x * x / 9000f);
                        _p.Circle(x, -10 + i * 5 % 11 + bob, 22 + i * 7 % 10, i % 3 == 0 ? Palette.Hex(0xCDEFFA) : Color.White);
                        if (MathF.Abs(x) is > 60f and < 190f) _p.Circle(x, up * 0.6f + 6 + bob, 15, Color.White);
                    }
                    // And the one that got away.
                    _p.F = f.Move(Loop(show * 40f + 80f, 660f), 14 + MathF.Abs(MathF.Sin(show * 5f)) * 16f, 0.1f, 1.1f);
                    Sock(Palette.Red);
                    _p.Eye(-3, 22, 3);
                    _p.Eye(6, 22, 3);
                    break;
                case EggEnding.ModernArt:
                    for (int i = 0; i < 4; i++) {
                        float x = -186 + i * 124;
                        if (i < 3) _p.Arc(x + 62, 74, MathF.PI * 1.18f, MathF.PI * 1.82f, 70, 4, Palette.Red);
                        _p.Line(x, -14, x, 34, 4.5f, Palette.Hex(0xFFD23F));
                        _p.Circle(x, 38, 8, Palette.Hex(0xFFD23F));
                        _p.Oval(x, -16, 15, 5, Palette.Hex(0xD9A441));
                    }
                    _p.F = f.Move(-128, -36, 0, 1.35f);
                    _art.Person(0.2f, Palette.Hex(0x3BA7D8));
                    _p.F = f.Move(138, -36, 0, 1.35f, true);
                    _art.Person(0.2f, Palette.Hex(0xF0457D));
                    break;
                case EggEnding.CaptainRust: {
                    float tilt = MathF.Sin(show * 1.4f) * 0.07f, shot = show % 2.6f;
                    _p.F = f.Move(0, 6 * MathF.Sin(show * 1.4f), tilt);
                    _p.Triangle(-226, 92, -150, 92, -150, 4, Palette.Hex(0x8A5A3C), 8);
                    _p.Triangle(236, 106, 150, 92, 150, 4, Palette.Hex(0x8A5A3C), 8);
                    _p.Box(0, 46, 320, 92, Palette.Hex(0x8A5A3C), 8);
                    _p.Box(-6, 92, 440, 14, Palette.Hex(0xC98A55), 5);
                    _p.Line(-190, 58, 196, 58, 2.4f, Palette.Hex(0x6E4530));
                    _p.Line(-172, 30, 178, 30, 2.4f, Palette.Hex(0x6E4530));
                    for (int i = 0; i < 3; i++) {
                        float back = i == 2 && shot < 0.4f ? -8f * (1f - shot / 0.4f) : 0f;
                        _p.Circle(-96 + i * 96, 46, 21, Palette.Hex(0x5E3A33));
                        _p.Line(-92 + i * 96 + back, 46, -66 + i * 96 + back, 50, 11, Palette.Ink);
                    }
                    if (shot < 1.1f) {
                        float x = 140 + shot * 230f;
                        _p.Circle(x, 54 + 60f * shot - 90f * shot * shot, 11, Palette.Ink);
                        for (int i = 0; i < 5; i++) _p.Circle(136 + i * 9 + shot * 24, 54 + i * 17 % 26 - 10, 15 + 12 * shot, new Color(Palette.Cream, MathF.Max(0f, 0.9f - shot)));
                    }
                    _p.F = f;
                    Sea(show, 3);
                    break;
                }
                case EggEnding.FireTruck:
                    float strong = 0.85f + 0.15f * MathF.Sin(show * 9f);
                    for (int i = 0; i < 14; i++) {
                        Vector2 a = Spray(i / 14f, strong), b = Spray((i + 1) / 14f, strong);
                        _p.Line(a.X, a.Y, b.X, b.Y, 6 + 0.4f * i, Palette.WaterLight);
                    }
                    for (int i = 0; i < 5; i++) {
                        float k = (i / 5f + show * 1.5f) % 1f;
                        Vector2 a = Spray(k, strong), b = Spray(MathF.Min(1f, k + 0.07f), strong);
                        _p.Line(a.X, a.Y, b.X, b.Y, 2, Color.White);
                    }
                    for (int i = 0; i < 6; i++) {
                        float k = (i / 6f + show * 2f) % 1f;
                        _p.Circle(-196 + (i - 2.5f) * 22 * k, 118 + 4f * k * (1f - k) * 34f - 14 * k, 6 * (1f - k) + 1, Palette.WaterLight);
                    }
                    Puffs(-196, 120, 5, show, 130, 17, Color.White, -20);
                    break;
                case EggEnding.SuperChicken:
                    Rain(f, show, 80);
                    break;
                case EggEnding.Lifeguard:
                    Sea(show, 2);
                    for (int i = 0; i < 3; i++) {
                        // They're not waiting for the second whistle.
                        _p.F = f.Move(Loop(show * (74f + i * 12f) + i * 190f, 640f), -16 - i * 9 + MathF.Abs(MathF.Sin(show * 9f + i)) * 9f, 0, 0.95f);
                        _art.Duck(show % 0.6f < 0.3f);
                    }
                    break;
                case EggEnding.GoodHairDay:
                    for (int i = 0; i < 5; i++) {
                        float k = (show * 0.6f + i * 0.21f) % 1f, a = i * 1.3f + 0.4f;
                        Star(MathF.Cos(a) * 120f, 210 + MathF.Sin(a) * 110f, 15 * MathF.Sin(k * MathF.PI), Palette.LavaHot);
                    }
                    _p.Box(0, -8, 420, 26, Palette.Hex(0xF0457D), 8);
                    for (int i = 0; i < 3; i++) {
                        _p.Box(-170 + i * 40, 20, 24, 36, i == 0 ? Palette.Hex(0x59C3B0) : i == 1 ? Palette.LavaHot : Palette.Hex(0x3BA7D8), 6);
                        _p.Box(-170 + i * 40, 42, 12, 10, Palette.Cream, 2);
                    }
                    _p.Box(160, 14, 74, 13, Palette.Ink, 3);
                    for (int i = 0; i < 7; i++) _p.Line(130 + i * 10, 14, 130 + i * 10, 34, 2.4f, Palette.Ink);
                    break;
                case EggEnding.DryCleanOnly:
                    Tub(0f);
                    for (int i = 0; i < 9; i++) _p.Circle(-86 + i * 21.5f, 68 + MathF.Sin(show * 3f + i * 2f) * 3f, 15 + i * 5 % 7, i % 3 == 0 ? Palette.Hex(0xCDEFFA) : Color.White);
                    for (int i = 0; i < 6; i++) {
                        float k = (show * 0.3f + i * 0.618f) % 1f;
                        _p.Hoop(-110 + i * 44 + MathF.Sin(show + i) * 10f, 70 + k * 210, 8 + i % 3 * 4, 2.4f, new Color(Color.White, MathF.Min(1f, (1f - k) * 4f)));
                    }
                    _p.F = f.Move(-206, 0, 0, 2.3f);
                    Sock(Palette.Hex(0x3BA7D8));
                    break;
                case EggEnding.PartlyCloudy:
                    for (int i = 0; i < 3; i++) {
                        // They come with their own umbrellas.
                        float k = (show * 0.24f + i / 3f) % 1f, x = -130 + i * 130 + MathF.Sin(show * 1.6f + i * 2f) * 16f;
                        _p.F = f.Move(x, 150 - 160 * k, MathF.Sin(show * 1.6f + i * 2f) * 0.16f, MathF.Min(1f, MathF.Min(k, 1f - k) * 9f) * 0.72f);
                        _art.Umbrella(i == 1);
                        _p.F = _p.F.Move(0, -26);
                        _art.Egg();
                    }
                    break;
            }
            _p.F = f;
        }

        private static Vector2 Spray(float k, float strong) => new(MathHelper.Lerp(-28, -196, k), 72 + 4f * k * (1f - k) * 74f * strong + 46 * k);

        private void Sea(float t, int rows) {
            for (int row = 0; row < rows; row++) {
                Color c = row == 0 ? Palette.Hex(0x55BFE3) : row == 1 ? Palette.Water : Palette.Hex(0x2389B8);
                float y = 8 - row * 17;
                _p.Box(0, y - 604, 2400, 1200, c);
                float slide = (t * (18f + row * 9f) * (row % 2 == 0 ? 1f : -1f)) % 40f;
                for (int i = -30; i <= 30; i++) _p.Oval(i * 40 + slide, y - 4, 23, 11, c);
            }
        }
        private void Rain(Frame f, float t, int count) {
            _p.F = f;
            for (int i = 0; i < count; i++) {
                float k = (t * 1.6f + i * 0.618f) % 1f, x = -280 + i * 97 % 560 - k * 24f, y = 350 - k * 360;
                _p.Line(x, y, x + 3, y + 22, 1.8f, new Color(Palette.WaterLight, 0.75f));
            }
        }
        private void Dust(Frame f, float x, float t) {
            _p.F = f;
            for (int i = 0; i < 7; i++) {
                float k = (t * 1.8f + i / 7f) % 1f;
                _p.Circle(x - k * 90, 6 + i * 13 % 20 + k * 20, 9 + 12 * k, new Color(Palette.Cream, 0.8f * (1f - k)));
            }
        }
        private void Tub(float behind) {
            Color tin = Palette.Hex(0x9AA8C8);
            if (behind > 0f) {
                _p.Oval(0, 74, 122, 22, Color.Lerp(tin, Palette.Ink, 0.25f));
                return;
            }
            _p.Triangle(-124, 74, 124, 74, 86, 0, tin);
            _p.Triangle(-124, 74, 86, 0, -86, 0, tin, 6);
            _p.Box(0, 74, 256, 12, Color.Lerp(tin, Color.White, 0.3f), 6);
            for (int s = -1; s <= 1; s += 2) _p.Hoop(s * 130, 52, 15, 4, Color.Lerp(tin, Palette.Ink, 0.25f));
        }
        private void SaunaBucket() {
            _p.Arc(0, 42, 0.1f, MathF.PI - 0.1f, 30, 2.6f, Palette.Stone);
            _p.Box(0, 20, 62, 46, Palette.Hex(0x59C3B0), 6);
            _p.Box(0, 32, 66, 7, Palette.Stone, 2);
            _p.Box(0, 10, 64, 7, Palette.Stone, 2);
            _p.Line(12, 40, 38, 78, 4, Palette.Hex(0x7A4A38));
        }
        private void Clothes(int i) {
            for (int s = -1; s <= 1; s += 2) _p.Box(s * 13, 0, 5, 14, Palette.Wood, 1);
            switch (i % 5) {
                case 0:
                    _p.Box(0, -34, 44, 60, Palette.Hex(0x3BA7D8), 4);
                    for (int s = -1; s <= 1; s += 2) _p.Line(s * 18, -10, s * 34, -28, 9, Palette.Hex(0x3BA7D8));
                    break;
                case 1:
                    _p.Box(0, -12, 44, 16, Palette.Hex(0xF0457D), 3);
                    for (int s = -1; s <= 1; s += 2) _p.Box(s * 12, -38, 19, 58, Palette.Hex(0xF0457D), 4);
                    break;
                case 2:
                    _p.F = _p.F.Move(0, -46);
                    Sock(Palette.Red);
                    break;
                case 3:
                    _p.Box(0, -32, 56, 60, Palette.Hex(0xE9C46A), 2);
                    for (int n = 0; n < 3; n++) _p.Box(0, -14 - n * 17, 56, 6, Palette.Cream);
                    break;
                default:
                    _p.Triangle(-14, -4, 14, -4, 0, -20, Palette.Hex(0x7CC79B), 4);
                    _p.Triangle(-32, -62, 32, -62, 0, -4, Palette.Hex(0x7CC79B), 5);
                    break;
            }
        }
        private void Sock(Color c) {
            _p.Line(0, 40, 0, 12, 10, c);
            _p.Line(0, 10, 18, 6, 10, c);
            _p.Box(0, 44, 23, 9, Palette.Cream, 3);
        }

        /// <summary>Comes back on the other side after a while.</summary>
        private static float Loop(float x, float width) => ((x + width / 2f) % width + width) % width - width / 2f;
        /// <summary>How far the last explosion is, from 0 to 1.</summary>
        private static float Boom(float show) => show < 0.5f ? 0f : MathHelper.Clamp((show - 0.5f) % 3.4f / 2.6f, 0f, 1f);

        private const float _track = 118f;
    }
}
