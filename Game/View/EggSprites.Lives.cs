using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class EggSprites {
        /// <summary>What it does with its life.</summary>
        /// <param name="on">0 when it only has what it needs for it, and 1 once it's going.</param>
        public void Life(EggEnding life, float t, float on) {
            Frame f = _p.F;
            on = MathHelper.Clamp(on, 0f, 1f);
            float beat = MathF.Sin(t * 8f) * on;
            Look glad = on > 0.5f ? Look.Happy : Look.Open;
            switch (life) {
                case EggEnding.AllAboard:
                    _p.F = f.Move(-26, 34, 0, 0.92f);
                    Dragon(Care.Water, t, glad, 0f, 0.8f + 0.2f * beat);
                    Cap(0, 150, Palette.Hex(0x3A4C8C));
                    _p.F = f;
                    Engine(t, on);
                    break;
                case EggEnding.Sauna:
                    Dragon(Care.Water, t, on > 0.5f ? Look.Asleep : Look.Open);
                    _p.Box(0, 38, 94, 54, Palette.Cream, 10);
                    _p.Box(0, 56, 94, 9, Palette.Hex(0x59C3B0), 3);
                    _p.Box(0, 22, 94, 9, Palette.Hex(0x59C3B0), 3);
                    _p.Oval(0, 156, 38, 16, Palette.Cream);
                    _p.Circle(8, 172, 13, Palette.Cream);
                    _p.Line(-22, 158, 14, 168, 1.8f, Palette.Hex(0xD8C8B4));
                    break;
                case EggEnding.Lighthouse:
                    Dragon(Care.Zap, t, Look.Open);
                    // A striped sweater, so the boats can see it during the day too.
                    for (int i = 0; i < 4; i++) _p.Box(0, 18 + i * 15, 80 - MathF.Abs(i - 1.4f) * 5, 16, i % 2 == 0 ? Palette.Red : Palette.Cream, 6);
                    _p.Box(0, 158, 40, 8, Palette.Red, 3);
                    _p.Box(0, 174, 26, 26, Color.Lerp(Palette.Hex(0xFFE9A8), Palette.LavaHot, on), 3);
                    _p.Triangle(-22, 186, 22, 186, 0, 206, Palette.Red, 2);
                    break;
                case EggEnding.FoamParty: {
                    Color hue = Color.Lerp(Palette.Hex(0xBDEB4A), Neon(t * 0.6f), on);
                    Dragon(Care.Zap, t, Look.Open, 0.9f * (0.5f + 0.5f * MathF.Sin(t * 5f)), 0.9f * (0.5f - 0.5f * MathF.Sin(t * 5f)), 0f, hue);
                    Shades(130, 21, Palette.Hex(0xF0457D), true);
                    break;
                }
                case EggEnding.BlurryPhoto:
                    for (int i = 0; i < 2; i++) {
                        _p.Arc(104 + i * 58, 4 + 30 * on, 0f, MathF.PI, 26 - i * 6, 11 - i * 2, Palette.Hex(0xA77BE0));
                        _p.Triangle(98 + i * 58, 36 + 30 * on - i * 7, 110 + i * 58, 36 + 30 * on - i * 7, 104 + i * 58, 54 + 30 * on - i * 8, Palette.Hex(0x7E5BB8), 2);
                    }
                    Dragon(Care.Rock, t, on > 0.5f ? Look.Open : Look.Dizzy, 0f, 0.9f + 0.1f * beat, 62f, dives: on < 0.5f);
                    break;
                case EggEnding.FrontRow:
                    _p.F = f.Move(0, 18);
                    Dragon(Care.Rock, t, Look.Dizzy, 0.5f + 0.5f * on, 0.5f + 0.5f * on, 20f);
                    _p.F = f;
                    _p.Box(0, 34, 128, 46, Palette.Hex(0xF0457D), 16);
                    _p.Box(0, 48, 138, 12, Palette.LavaHot, 6);
                    for (int s = -1; s <= 1; s += 2) _p.Circle(s * 40, 10, 11, Palette.Ink);
                    Star(0, 28, 13, Palette.Cream);
                    break;

                case EggEnding.RockStar:
                    Frog(Care.Warm, t, glad, 0.9f, 0.2f + 0.25f * MathF.Abs(beat));
                    Guitar(t, on);
                    break;
                case EggEnding.Charge:
                    Horse(t, on);
                    _p.F = f.Move(-10, 58, 0, 0.82f);
                    Frog(Care.Warm, t, Look.Open, 0.1f, 1f);
                    Vector2 grip = Hand(1, 1f);
                    _p.Line(grip.X, grip.Y - 6, grip.X + 18, grip.Y + 70, 4, Palette.Hex(0xDDE6EE));
                    _p.Line(grip.X - 13, grip.Y + 11, grip.X + 17, grip.Y + 5, 4, Palette.Hex(0xFFD23F));
                    break;
                case EggEnding.DoNotShake: {
                    Color soot = Color.Lerp(Palette.Hex(0x52C39B), Palette.Hex(0x57566A), on);
                    Frog(Care.Zap, t, Look.Open, 0.1f, 0.75f, soot, on > 0.5f);
                    Coat(on);
                    Vector2 hand = Hand(1, 0.75f);
                    Flask(hand.X + 6, hand.Y - 8, t, Palette.Hex(0xA6F05A), on);
                    break;
                }
                case EggEnding.SmallHop:
                    for (int s = -1; s <= 1; s += 2) {
                        _p.Box(s * 58, 62, 24, 66, Palette.Cream, 8);
                        _p.Triangle(s * 58 - 13, 94, s * 58 + 13, 94, s * 58, 118, Palette.Red, 3);
                        _p.F = f.Move(s * 58, 30, MathF.PI, 0.34f + 0.12f * on);
                        if (on > 0.1f) _art.Flame(t);
                        _p.F = f;
                    }
                    Frog(Care.Zap, t, Look.Open, 0.15f, 0.55f + 0.25f * on);
                    _p.Box(0, 46, 74, 58, Palette.Cream, 18);
                    _p.Box(0, 46, 34, 22, Palette.Hex(0x8FA3C0), 5);
                    _p.Circle(-8, 46, 4, Palette.Red);
                    _p.Circle(7, 46, 4, Palette.LavaHot);
                    if (_p.IsFlat) {
                        _p.Circle(0, 122, 72, Palette.Cream);
                    } else {
                        _p.Circle(0, 122, 72, new Color(Palette.Ice, 0.25f));
                        _p.Hoop(0, 122, 74, 6, Palette.Cream);
                        _p.Arc(0, 122, 0.5f, 1.2f, 58, 3.5f, new Color(Color.White, 0.8f));
                    }
                    break;
                case EggEnding.WarmUp:
                    Frog(Care.Rock, t, glad, 0.5f + 0.5f * MathF.Sin(t * 6f), 0.5f - 0.5f * MathF.Sin(t * 6f));
                    float up = 14 + 20 * MathF.Abs(MathF.Sin(t * 4f));
                    _p.F = f.Move(0, up);
                    _p.Box(0, 112, 118, 12, Palette.Hex(0xF0457D), 5);
                    _p.Box(0, 112, 118, 4, Palette.Cream, 2);
                    _p.Box(0, 44, 78, 26, Palette.Hex(0xF0457D), 10);
                    for (int s = -1; s <= 1; s += 2) _p.Box(s * 44, 16, 26, 16, Palette.Hex(0x3BA7D8), 6);
                    break;
                case EggEnding.HighScore:
                    Arcade(t, on);
                    break;

                case EggEnding.Barista: {
                    Robot(Care.Warm, t, glad, 0.05f, 0.62f + 0.1f * beat);
                    Color apron = Palette.Hex(0x2F7D5B);
                    _p.Box(0, 46, 66, 58, apron, 8);
                    _p.Line(-26, 72, -18, 86, 3, apron);
                    _p.Line(26, 72, 18, 86, 3, apron);
                    _p.Circle(0, 50, 12, Palette.Cream);
                    _p.Oval(0, 50, 5, 8, Palette.Wood, 0.4f);
                    for (int s = -1; s <= 1; s += 2) _p.Oval(s * 11, 106, 13, 5, Palette.Hex(0x5E3A33), -s * 0.25f);
                    Vector2 hand = Hand(1, 0.62f + 0.1f * beat);
                    Mug(hand.X + 8, hand.Y + 4, t);
                    break;
                }
                case EggEnding.LaundryDay:
                    Robot(Care.Warm, t, on > 0.5f ? Look.Dizzy : Look.Open, 0.25f, 0.25f, true);
                    _p.Box(0, 56, 104, 78, Palette.Cream, 12);
                    _p.Box(-22, 87, 40, 9, Palette.Hex(0xC9C6D8), 3);
                    _p.Circle(28, 87, 5, Palette.Red);
                    _p.Circle(41, 87, 5, Palette.LavaHot);
                    Porthole(0, 50, 29, t, on);
                    break;
                case EggEnding.ModernArt:
                    Robot(Care.Water, 1f, Look.Open, 1f, 0f);
                    // It's very serious about this.
                    _p.Oval(-12, 156, 34, 11, Palette.Hex(0x3A3350), 0.12f);
                    _p.Line(-14, 164, -12, 172, 3, Palette.Hex(0x3A3350));
                    Vector2 above = Hand(-1, 1f);
                    _p.Circle(above.X, above.Y + 22, 15, Palette.Hex(0xF0457D));
                    _p.Triangle(above.X - 11, above.Y + 40, above.X + 11, above.Y + 40, above.X, above.Y + 62, Palette.Hex(0x3BA7D8), 2);
                    break;
                case EggEnding.CaptainRust: {
                    Robot(Care.Water, t, Look.Open, 0.15f, 0.8f + 0.1f * beat);
                    Color felt = Palette.Hex(0x3A2B4F);
                    _p.Circle(18, 126, 13, felt);
                    _p.Line(-38, 140, 38, 116, 2.6f, felt);
                    _p.Oval(0, 152, 60, 12, felt);
                    _p.Triangle(-46, 154, 46, 154, 0, 196, felt, 8);
                    _p.Circle(0, 170, 9, Palette.Cream);
                    _p.Line(-12, 158, 12, 164, 2.6f, Palette.Cream);
                    _p.Line(-12, 164, 12, 158, 2.6f, Palette.Cream);
                    Vector2 hook = Hand(1, 0.8f + 0.1f * beat);
                    _p.Arc(hook.X, hook.Y + 20, -MathF.PI * 0.5f, MathF.PI * 0.8f, 11, 3.5f, Palette.Hex(0xDDE6EE));
                    break;
                }
                case EggEnding.FireTruck:
                    _p.F = f.Move(34, 42, 0, 0.8f);
                    Robot(Care.Rock, t, glad, 0.7f, 0f);
                    _p.F = f;
                    Truck(t, on);
                    break;
                case EggEnding.GreenThumb: {
                    Robot(Care.Rock, t, glad, 0.55f, 0.1f);
                    float shift = (7 + 4 * MathF.Sin(t * 3f)) * 1.6f;
                    Frame top = f.Move(0, 146 + shift);
                    _p.F = top;
                    _p.Box(0, 10, 56, 22, Palette.Hex(0xC4643F), 4);
                    _p.Box(0, 22, 68, 10, Palette.Hex(0xE07B4E), 4);
                    _p.F = top.Move(0, 24, 0, 0.92f);
                    _art.Sunflower(0.35f + 0.75f * on, on);
                    Vector2 can = Hand(-1, 0.55f);
                    _p.F = f.Move(can.X - 12, can.Y - 10, -0.5f - 0.1f * beat);
                    WateringCan();
                    break;
                }

                case EggEnding.Thunderbird:
                    for (int s = -1; s <= 1; s += 2) {
                        float flap = MathF.Sin(t * 5f) * 22f * (0.3f + 0.7f * on);
                        for (int i = 0; i < 4; i++) {
                            _p.Triangle(s * 24, 84 - i * 8, s * 30, 62 - i * 6, s * (128 - i * 17), 134 + flap - i * 32, i % 2 == 0 ? Palette.Hex(0x4B62C9) : Palette.Hex(0xFFD23F), 6);
                        }
                    }
                    Chicken(Care.Warm, t, Look.Open);
                    for (int s = -1; s <= 1; s += 2) _p.Line(s * 26, 142, s * 8, 134, 3, Palette.Ink);
                    _p.F = f.Move(0, 52, 0, 0.48f);
                    _art.Bolt();
                    break;
                case EggEnding.SuperChicken: {
                    float wave = MathF.Sin(t * 6f) * 8f;
                    _p.Triangle(-34, 86, 34, 86, 88 + wave, 6, Palette.Hex(0x4B62C9), 8);
                    _p.Triangle(-34, 86, 88 + wave, 6, -62 + wave, 2, Palette.Hex(0x3A4DAA), 8);
                    Chicken(on > 0.7f ? null : Care.Warm, t, Look.Open, 0.35f, 0.2f + 0.8f * on);
                    // The mask goes around the eyes, so it has to be under them.
                    _p.Oval(-14, 125, 17, 11, Palette.Hex(0x4B62C9));
                    _p.Oval(14, 125, 17, 11, Palette.Hex(0x4B62C9));
                    Eyes(125, 15, 6.5f, Look.Open, t);
                    _p.Triangle(-20, 74, 20, 74, 0, 46, Palette.LavaHot, 4);
                    _p.Triangle(-11, 70, 11, 70, 0, 54, Palette.Red, 2);
                    break;
                }
                case EggEnding.Lifeguard:
                    Chicken(Care.Water, t, Look.Open, 0f, on);
                    Shades(125, 15, Palette.Ink, false);
                    _p.Box(0, 30, 76, 24, Palette.Red, 9);
                    _p.Box(-18, 30, 12, 4, Palette.Cream);
                    _p.Box(-18, 30, 4, 12, Palette.Cream);
                    Buoy(-66, 40);
                    Vector2 whistle = Vector2.Lerp(new Vector2(14, 72), new Vector2(10, 100), on);
                    _p.Circle(whistle.X, whistle.Y, 7, Palette.LavaHot);
                    _p.Box(whistle.X - 9, whistle.Y + 3, 14, 7, Palette.LavaHot, 2);
                    break;
                case EggEnding.GoodHairDay: {
                    Chicken(null, t, glad, 0.3f, 0.8f);
                    float big = 0.55f + 0.65f * on;
                    Color hair = Palette.Hex(0xE8637F), shine = Palette.Hex(0xF798AC);
                    for (int s = -1; s <= 1; s += 2) _p.Oval(s * 36, 132, 8, 22 * big, hair);
                    for (int i = 0; i < 4; i++) {
                        float sway = MathF.Sin(t * 2f + i * 0.4f) * i * 2.4f;
                        _p.Oval(sway, 140 + 24 * big + i * 27 * big, (48 - i * 8) * (0.5f + 0.5f * big), 24 * big, hair);
                        _p.Oval(sway - 12, 146 + 24 * big + i * 27 * big, 15 * big, 5 * big, shine, 0.3f);
                    }
                    Vector2 hand = Hand(1, 0.8f);
                    HairDryer(hand.X + 6, hand.Y + 8);
                    break;
                }
                case EggEnding.DryCleanOnly: {
                    // The eyes don't shrink with the rest.
                    Chicken(Care.Zap, t, on > 0.5f ? Look.Open : Look.Happy);
                    if (on > 0.5f) for (int s = -1; s <= 1; s += 2) _p.Eye(s * 17, 125, 12);
                    _p.Line(52, 62, 78, 46, 2, Palette.Ink);
                    _p.F = f.Move(92, 32, 0.25f);
                    _p.Box(0, 0, 42, 48, Palette.Cream, 4);
                    _p.Hoop(0, 6, 11, 2.4f, Palette.Red);
                    _p.Line(-9, 15, 9, -3, 2.2f, Palette.Red);
                    _p.Line(-12, -14, 12, -14, 2, Palette.Ink);
                    break;
                }
                default: {
                    Color low = Color.Lerp(Palette.Hex(0xBFD0E4), Palette.Hex(0xE4EEF8), on);
                    _p.Circle(-74, 50, 34, low);
                    _p.Circle(74, 48, 32, low);
                    _p.Box(0, 32, 170, 46, low, 23);
                    Chicken(Care.Zap, t, glad, 0.4f + 0.2f * beat, 0.4f - 0.2f * beat);
                    _p.Circle(-52, 50, 32, Color.White);
                    _p.Circle(50, 46, 30, Color.White);
                    _p.Circle(-14, 38, 32, Color.White);
                    _p.Circle(20, 34, 28, Color.White);
                    if (!_p.IsFlat) {
                        for (int i = 0; i < 4; i++) {
                            float k = (t * 0.9f + i * 0.27f) % 1f;
                            _art.Drop(-48 + i * 32, 8 - k * 40, 4.5f * (1f - k));
                        }
                    }
                    break;
                }
            }
            _p.F = f;
        }

        /// <summary>The same thing, small enough for a circle with a radius of 50.</summary>
        public void Icon(EggEnding life) {
            Frame f = _p.F;
            var (x, y, size) = life switch {
                EggEnding.AllAboard => (0, -40, 0.42f),
                EggEnding.Sauna => (0, -44, 0.47f),
                EggEnding.Lighthouse => (0, -45, 0.42f),
                EggEnding.BlurryPhoto => (-12, -42, 0.38f),
                EggEnding.FrontRow => (0, -44, 0.43f),
                EggEnding.Charge => (-2, -40, 0.38f),
                EggEnding.SmallHop => (0, -46, 0.45f),
                EggEnding.HighScore => (0, -42, 0.44f),
                EggEnding.ModernArt => (4, -44, 0.42f),
                EggEnding.CaptainRust => (0, -45, 0.45f),
                EggEnding.FireTruck => (0, -34, 0.4f),
                EggEnding.GreenThumb => (3, -45, 0.32f),
                EggEnding.Thunderbird => (0, -40, 0.42f),
                EggEnding.SuperChicken => (0, -42, 0.47f),
                EggEnding.GoodHairDay => (0, -46, 0.37f),
                EggEnding.DryCleanOnly => (-6, -40, 0.47f),
                EggEnding.PartlyCloudy => (0, -38, 0.44f),
                _ => (0, -42, 0.48f),
            };
            _p.F = f.Move(x, y, 0, size);
            // At rest it still has the snorkel, which makes a better shadow.
            Life(life, 0.4f, life is EggEnding.BlurryPhoto or EggEnding.DryCleanOnly ? 0f : 1f);
            _p.F = f;
        }

        // Everything they hold, wear or drive.
        private void Cap(float x, float y, Color c) {
            _p.Oval(x, y + 10, 36, 14, c);
            _p.Box(x, y + 2, 62, 12, Color.Lerp(c, Palette.Ink, 0.3f), 4);
            _p.Oval(x, y - 5, 30, 5, Palette.Ink);
            _p.Circle(x, y + 12, 6, Palette.LavaHot);
        }
        private void Engine(float t, float on) {
            Color red = Palette.Hex(0xD9443F);
            _p.Box(62, 118, 20, 32, Palette.Hex(0x3A3350), 3);
            _p.Box(62, 134, 32, 10, Palette.Hex(0x3A3350), 3);
            Puffs(62, 142, 5, t * (0.6f + on), 90 + 40 * on, 13, Palette.Cream, -70 * on);
            _p.Box(40, 78, 96, 56, red, 20);
            _p.Box(-46, 66, 84, 60, red, 6);
            _p.Box(-46, 92, 96, 10, Palette.Hex(0xFFD23F), 4);
            _p.Box(0, 44, 176, 18, Palette.Hex(0x3A3350), 5);
            _p.Circle(86, 80, 13, Color.Lerp(Palette.Hex(0xFFE9A8), Palette.LavaHot, on));
            _p.Triangle(84, 38, 84, 10, 112, 10, Palette.Hex(0xFFD23F), 3);
            for (int i = 0; i < 4; i++) Wheel(-66 + i * 42, 20, 19, -t * 6f * on, red);
        }
        private void Wheel(float x, float y, float r, float turn, Color hub) {
            _p.Circle(x, y, r, Palette.Ink);
            _p.Circle(x, y, r * 0.62f, hub);
            _p.Line(x - MathF.Cos(turn) * r * 0.5f, y - MathF.Sin(turn) * r * 0.5f, x + MathF.Cos(turn) * r * 0.5f, y + MathF.Sin(turn) * r * 0.5f, 2, Palette.Cream);
        }
        private void Shades(float y, float apart, Color c, bool stars) {
            _p.Line(-apart, y + 2, apart, y + 2, 3, c);
            for (int s = -1; s <= 1; s += 2) {
                if (stars) {
                    Star(s * apart, y, 24, c);
                } else {
                    _p.Box(s * (apart + 1), y, 27, 19, c, 7);
                    _p.Line(s * (apart + 1) - 6, y + 4, s * (apart + 1), y + 4, 1.8f, Palette.Cream);
                }
            }
        }
        private void Snorkel(float x, float y) {
            _p.Hoop(x, y, 34, 5, Palette.LavaHot);
            _p.Line(x + 44, y - 26, x + 44, y + 50, 5, Palette.LavaHot);
            _p.Line(x + 44, y + 38, x + 44, y + 50, 5, Palette.Red);
        }
        private void Guitar(float t, float on) {
            Frame f = _p.F;
            _p.F = f.Move(8, 46, -1.05f - 0.12f * MathF.Sin(t * 4f) * on);
            Color body = Palette.Hex(0x8C4BD8);
            _p.Line(0, 10, 0, 96, 6, Palette.Wood);
            _p.Box(0, 104, 20, 24, body, 4);
            for (int s = -1; s <= 1; s += 2) {
                _p.Triangle(s * 6, 22, s * 40, 34, s * 22, -4, body, 5);
                _p.Circle(s * 15, -12, 21, body);
                _p.Line(s * 2.5f, -14, s * 2.5f, 100, 0.9f, Palette.Cream);
            }
            _p.Box(0, -16, 20, 6, Palette.Cream, 2);
            _p.Box(0, 4, 20, 5, Palette.Cream, 2);
            _p.F = f;
        }
        private void Horse(float t, float on) {
            Color wood = Palette.Hex(0xC98A55), mane = Palette.Hex(0xF0457D);
            float rock = MathF.Sin(t * 5f) * 0.05f;
            Frame f = _p.F;
            _p.F = f.Move(0, 0, rock);
            _p.Arc(0, 158, MathF.PI * 1.27f, MathF.PI * 1.73f, 154, 6, Palette.Red);
            for (int s = -1; s <= 1; s += 2) {
                _p.Line(s * 42, 56, s * 56, 18, 8, wood);
                _p.Line(s * 32, 56, s * 36, 14, 8, Color.Lerp(wood, Palette.Ink, 0.2f));
            }
            _p.Line(-56, 62, -88, 36, 9, mane);
            _p.Oval(0, 62, 66, 30, wood);
            _p.Line(50, 70, 82, 122, 18, wood);
            _p.Line(84, 124, 108, 108, 14, wood);
            _p.Triangle(72, 136, 86, 140, 76, 160, wood, 3);
            for (int i = 0; i < 4; i++) _p.Circle(42 + i * 10, 86 + i * 17, 10, mane);
            if (on > 0.5f && !_p.IsFlat) {
                _p.Circle(90, 124, 14, new Color(Palette.LavaHot, 0.35f));
                _p.Circle(90, 124, 7, Palette.LavaHot);
            } else {
                _p.Eye(90, 124, 5.5f);
            }
            _p.Box(-34, 62, 24, 14, Palette.Hex(0x3A3350), 3);
            _p.Box(-30, 62, 9, 14, Palette.LavaHot, 2);
            _p.F = f;
        }
        private void Coat(float soot) {
            Color c = Color.Lerp(Color.White, Palette.Hex(0xA8A3B4), soot);
            for (int s = -1; s <= 1; s += 2) {
                _p.Box(s * 28, 38, 28, 58, c, 8);
                _p.Triangle(s * 14, 66, s * 34, 66, s * 18, 44, Color.Lerp(c, Palette.Ink, 0.12f), 2);
            }
            _p.Line(-34, 40, -24, 40, 2, Palette.Hex(0x3BA7D8));
        }
        private void Flask(float x, float y, float t, Color brew, float boil) {
            _p.Box(x, y + 40, 15, 32, Palette.Ice, 3);
            _p.Triangle(x - 25, y, x + 25, y, x, y + 46, Palette.Ice, 5);
            _p.Triangle(x - 22, y + 1, x + 22, y + 1, x, y + 28, brew, 3);
            _p.Box(x, y + 56, 24, 6, Palette.Cream, 3);
            Puffs(x, y + 58, 4, t * (1f + boil), 44 + 30 * boil, 6 + 5 * boil, brew);
        }
        private void Arcade(float t, float on) {
            Color side = Palette.Hex(0x5B3FA8), trim = Palette.Hex(0xF0457D);
            _p.Box(0, 92, 150, 184, side, 14);
            _p.Box(0, 172, 160, 32, trim, 10);
            Text("HOP", 0, 172, 32, Palette.Cream);
            _p.Box(0, 104, 128, 96, Palette.Ink, 8);
            _p.Box(0, 104, 118, 86, Color.Lerp(Palette.Hex(0x33304F), Palette.Hex(0x28508C), on), 6);
            Frame f = _p.F;
            if (!_p.IsFlat) {
                for (int i = 0; i < 2; i++) {
                    float x = (t * (26 + i * 14) * on + i * 40) % 92 - 46;
                    _p.Box(i == 0 ? x : -x, 82 + i * 46, 24, 12, i == 0 ? Palette.LavaHot : Palette.Red, 4);
                }
                for (int i = 0; i < 4; i++) _p.Line(-46 + i * 28, 106, -36 + i * 28, 106, 1.5f, new Color(Palette.Cream, 0.5f));
            }
            float k = t * 1.4f % 1f;
            _p.F = f.Move(0, 64 + (4 + 24 * k) * on, 0, 0.32f);
            Frog(Care.Rock, t, on > 0.5f ? Look.Happy : Look.Open);
            _p.F = f;
            if (on > 0.5f) Text("9999", 38, 138, 16, Palette.LavaHot);
            _p.Box(0, 46, 164, 20, trim, 8);
            _p.Line(-40, 50, -40 + MathF.Sin(t * 7f) * 7f * on, 70, 3, Palette.Ink);
            _p.Circle(-40 + MathF.Sin(t * 7f) * 7f * on, 72, 8, Palette.Red);
            _p.Circle(18, 54, 7, Palette.LavaHot);
            _p.Circle(42, 54, 7, Palette.Hex(0x59C3B0));
            _p.Box(0, 18, 50, 20, Palette.Hex(0x3A2B6E), 4);
            _p.Box(0, 20, 16, 4, Palette.LavaHot, 1);
        }
        private void Mug(float x, float y, float t) {
            _p.Hoop(x + 20, y + 4, 10, 4, Palette.Cream);
            _p.Box(x, y, 34, 36, Palette.Cream, 6);
            _p.Oval(x, y + 18, 17, 5, Palette.Hex(0x8A5A44));
            Text("Q", x, y - 2, 24, Palette.Red);
            Puffs(x, y + 22, 3, t, 34, 6, Color.White);
        }
        private void Porthole(float x, float y, float r, float t, float on) {
            _p.Circle(x, y, r + 7, Palette.Hex(0xA9A4BE));
            _p.Circle(x, y, r, Color.Lerp(Palette.Hex(0x4A4468), Palette.Hex(0x3BA7D8), on));
            for (int i = 0; i < 4; i++) {
                float a = t * (1.5f + 3f * on) + i * MathF.PI / 2f;
                Color c = i switch { 0 => Palette.Red, 1 => Palette.LavaHot, 2 => Palette.Hex(0x7CC79B), _ => Palette.Cream };
                _p.Oval(x + MathF.Cos(a) * r * 0.5f, y + MathF.Sin(a) * r * 0.5f, r * 0.34f, r * 0.22f, c, a);
            }
            _p.Arc(x, y, 0.5f, 1.3f, r - 6, 2, Color.White);
        }
        private void Truck(float t, float on) {
            Color red = Palette.Hex(0xE8413C);
            _p.Box(-10, 48, 190, 44, red, 9);
            _p.Box(-10, 34, 190, 8, Palette.Cream);
            _p.Line(-94, 84, 0, 84, 3, Palette.Hex(0xDDE6EE));
            _p.Line(-94, 98, 0, 98, 3, Palette.Hex(0xDDE6EE));
            for (int i = 0; i < 5; i++) _p.Line(-86 + i * 20, 84, -86 + i * 20, 98, 2.4f, Palette.Hex(0xDDE6EE));
            bool flash = t % 0.5f < 0.25f && on > 0.5f;
            _p.Box(78, 78, 18, 12, flash ? Palette.LavaHot : Palette.Hex(0x3BA7D8), 4);
            _p.Circle(80, 50, 8, Palette.LavaHot);
            for (int s = -1; s <= 1; s += 2) Wheel(-10 + s * 58, 18, 20, 0f, Palette.Stone);
            // The hose.
            _p.Hoop(-34, 52, 15, 4, Palette.Hex(0xFFD23F));
            _p.Line(-46, 60, -98, 66, 4, Palette.Hex(0xFFD23F));
            _p.Line(-98, 66, -112, 72, 6, Palette.Stone);
        }
        private void WateringCan() {
            Color tin = Palette.Hex(0x59C3B0);
            _p.Hoop(20, 4, 16, 4, tin);
            _p.Box(0, 0, 38, 34, tin, 6);
            _p.Line(-16, -8, -44, 18, 5, tin);
            _p.Line(-52, 12, -40, 26, 4, tin);
        }
        private void Buoy(float x, float y) {
            _p.Hoop(x, y, 27, 14, Palette.Cream);
            if (_p.IsFlat) return;
            for (int i = 0; i < 4; i++) _p.Arc(x, y, i * MathF.PI / 2f + 0.1f, i * MathF.PI / 2f + 0.8f, 20, 7, Palette.Red);
        }
        private void HairDryer(float x, float y) {
            Color c = Palette.Hex(0x59C3B0);
            _p.Line(x, y - 20, x, y, 6, c);
            _p.Circle(x + 3, y + 8, 14, c);
            _p.Triangle(x, y + 20, x, y - 4, x - 30, y + 14, c, 4);
            _p.Circle(x + 3, y + 8, 6, Palette.Ink);
        }

        private static Color Neon(float t) {
            float k = (t % 4f + 4f) % 4f;
            int i = (int)k;
            return Color.Lerp(_neon[i], _neon[(i + 1) % 4], k - i);
        }
        private static readonly Color[] _neon = [Palette.Hex(0xBDEB4A), Palette.Hex(0x5CE0D8), Palette.Hex(0xF58AF0), Palette.Hex(0xFFD23F)];
    }
}
