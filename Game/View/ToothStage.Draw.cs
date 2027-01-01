using System;
using Microsoft.Xna.Framework;
using Mood = GameProject.ToothSprites.Mood;

namespace GameProject {
    public partial class ToothStage {
        public override void DrawSky(Matrix view) {
            _skyIsOld = false;
            _pen.Sb.Begin(view);
            _pen.Alpha = 1f;
            _pen.Light = Night;
            _pen.F = new Frame(new Vector2(0f, _floor));
            _pen.Box(0, 1500, 9000, 3200, Palette.Hex(0x5C9AC9));
            for (int i = -30; i < 50; i++) for (int k = 0; k < 9; k++) {
                float x = i * 150 + k % 2 * 75, y = 150 + k * 150;
                _pen.Circle(x, y, 9, Palette.Hex(0x74AFD9));
                _pen.Circle(x + 11, y + 4, 7, Palette.Hex(0x74AFD9));
            }
            _pen.Box(0, 34, 9000, 40, Palette.Hex(0xF0E2C8));
            _pen.Box(0, -12, 9000, 64, Palette.Hex(0xB9805A));
            for (int i = -30; i < 40; i++) _pen.Line(i * 160 + i % 2 * 30, -12, i * 160 + 86 + i % 2 * 30, -12, 2.5f, Palette.Hex(0x96623F));
            _pen.Oval(500, -4, 420, 26, Palette.Hex(0x7BC7A8));
            _pen.Oval(500, -4, 380, 19, Palette.Hex(0xA9DFC4));
            _pen.Light = Color.White;
            _pen.Box(0, -544, 9000, 1000, Palette.Hex(0x1C2850));
            _pen.Sb.End();
        }
        private Color Night => Color.Lerp(Palette.Hex(0x8E8FD0), Color.White, Math.Clamp(_dawn.Value, 0f, 1f));

        protected override void DrawScene() {
            bool ready = !_scripts.Any && _end == null;
            DrawWindow(ready);
            bool flies = _shown.IsFloating && _end == null || _isUp;

            _pen.F = new Frame(Spot(950f, -8f));
            _pen.Light = Night;
            _set.Stand();
            _pen.F = new Frame(Spot(BedX, 0f));
            _set.BedBack();
            _pen.Light = Color.White;
            if (_end != ToothEnding.MidnightSnack) {
                _pen.F = new Frame(Spot(BoyX + HeadX, BedY + 26f));
                _set.Pillow();
            }
            if (!flies) DrawBoy(false, ready);
            if (!_shown.HasTooth && _end != ToothEnding.MidnightSnack) {
                _pen.F = _tooth.Frame(_floor, 1.15f).Move(PullOf(_toothGrip).X * 0.3f, -PullOf(_toothGrip).Y * 0.3f + Poked(_tooth));
                Usable(ready && _toothGrip.Can(), _set.Molar);
            }
            if (_end == ToothEnding.FlyingColors) DrawCoin(false);
            if (!_shown.IsBare || _end == ToothEnding.FlyingColors || _blanket.Y.Value > 60f) DrawBlanket(ready);
            _pen.F = new Frame(Spot(BedX, 0f));
            _pen.Light = Night;
            _set.BedFront();
            _pen.Light = Color.White;
            if (_wet.Value > 0.02f) DrawSea();
            if (_shown.IsBare && _end != ToothEnding.FlyingColors && _blanket.Y.Value <= 60f) DrawBlanket(ready);

            DrawItem(_shellGrip, _shell, _set.Shell, ready && _end != ToothEnding.WaterBed);
            if (_end != ToothEnding.MidnightSnack) DrawItem(_pizzaGrip, _pizza, _set.Pizza, ready);
            DrawItem(_featherGrip, _feather, _set.Feather, ready, 24f * Tug(Lull.Feather));
            if (_end != ToothEnding.FlyingColors) DrawCoin(ready);
            _pen.F = new Frame(Spot(FanX, -8f + 12f * Tug(Lull.Fan)));
            Usable(ready, () => _set.Fan(_turn, _shown.IsWindy ? 1f : 0f));

            if (flies) DrawBoy(true, ready);
            DrawDream();
            DrawFairy(ready);
        }
        private void DrawItem(Grip grip, Thing who, Action draw, bool ready, float lift = 0f) {
            if (IsHeld(grip)) return;
            _pen.F = who.Frame(_floor).Move(0, Poked(who) + lift);
            Usable(ready && grip.Can(), draw);
        }
        private void DrawCoin(bool ready) {
            if (IsHeld(_coinGrip)) return;
            _pen.F = _coin.Frame(_floor).Move(0, Poked(_coin) + 24f * Tug(Lull.Coin));
            Usable(ready, _set.Coin);
        }

        private void DrawWindow(bool ready) {
            float day = Math.Clamp(_dawn.Value, 0f, 1f);
            _pen.F = new Frame(WindowAt - new Vector2(0f, Poked(_window)));
            Usable(ready, () => _set.Window(_window.Value, Ramp(day, 0.45f, 1f), () => Outside(day)));
            _pen.F = new Frame(WindowAt);
            _pen.Light = Night;
            _set.Curtain(-1f);
            _set.Curtain(1f);
            _pen.Light = Color.White;
        }
        private void Outside(float day) {
            Frame f = _pen.F;
            if (day < 0.7f) {
                // It goes down while there are fewer moves left.
                float moon = 100f - 440f * day;
                _pen.Circle(60, moon, 40, Palette.Hex(0xFFF0BF));
                _pen.Circle(70, moon + 10f, 7, Palette.Hex(0xEBD9A0));
                _pen.Circle(48, moon - 10f, 5, Palette.Hex(0xEBD9A0));
                for (int i = 0; i < 7; i++) _pen.Circle(-124 + i * 38, 146 - i * 61 % 130, 3, Palette.Cream);
            } else {
                _pen.F = f.Move(30, 70, 0, 0.7f);
                _art.Sun(_time, 0f, 0f);
                _pen.F = f;
            }
            if (_end == ToothEnding.FlownTheCoop) {
                _pen.F = f.Move(-14 + 14 * MathF.Sin(_time * 0.6f), -96 + 12 * MathF.Sin(_time * 1.3f), -0.15f, 0.4f);
                _set.Lying(_time, Mood.Asleep, true, 0f);
                _pen.F = f;
            } else if (_end == ToothEnding.OnStrike) {
                // With a sign, at the back of the yard.
                _pen.F = f.Move(-20, -150 + 4 * MathF.Sin(_time * 4f), 0, 0.62f);
                _set.Fairy(_time, Mood.Tired, false);
                _pen.F = f.Move(70, -96 + 8 * MathF.Sin(_time * 4f), 0.1f);
                _pen.Line(0, -54, 0, 4, 4, Palette.Hex(0xA9633F));
                _pen.Box(0, 26, 74, 54, Palette.Cream, 5);
                Frame sign = _pen.F;
                _pen.F = sign.Move(0, 26);
                _set.Molar();
                _pen.F = sign;
                _pen.Hoop(0, 26, 24, 5, Palette.Red);
                _pen.Line(-15, 41, 15, 11, 2.6f, Palette.Red);
                _pen.F = f;
            }
        }

        private void DrawBlanket(bool ready) {
            Vector2 pull = PullOf(_blanketGrip) * 0.35f;
            bool heap = _shown.IsBare && _blanket.Y.Value < 110f && _end != ToothEnding.FlyingColors;
            _pen.F = _blanket.Frame(_floor).Move(pull.X, -pull.Y + Poked(_blanket) - (heap ? 12f : 0f));
            Usable(ready && _blanketGrip.Can(), () => { if (heap) _set.Heap(); else _set.Blanket(_time); });
        }
        private void DrawBoy(bool flies, bool ready) {
            if (_end == ToothEnding.FlownTheCoop) return;
            float cold = _shown.IsBare && !flies && _end == null ? _shown.Chill / (float)Tooth.Chilly : 0f;
            Mood? up = _end switch {
                ToothEnding.OutOfPocket => Mood.Sad,
                ToothEnding.ColdFront => Mood.Cold,
                ToothEnding.HardLanding or ToothEnding.CaughtInTheAct or ToothEnding.DropOfADime or ToothEnding.WaterBed => Mood.Shocked,
                ToothEnding.RiseAndShine => Mood.Happy,
                _ => _sits ? Mood.Shocked : null,
            };
            if (up is Mood mood) {
                _pen.F = new Frame(Spot(BoyX + 130f, BedY + Poked(_boy)));
                _set.Sitting(_time, mood, _end == ToothEnding.DropOfADime);
                if (_end == ToothEnding.HardLanding) for (int i = 0; i < 4; i++) {
                    float a = _time * 3f + i * MathF.PI / 2f;
                    _pen.Sb.FillStar(Spot(BoyX + 130f + MathF.Cos(a) * 84f, BedY + 268f + MathF.Sin(a) * 18f), 5, 17f, 8f, Palette.LavaHot, 2f);
                }
                return;
            }
            float bob = flies ? MathF.Sin(_time * 1.9f) * 9f : 0f;
            _pen.F = _boy.Frame(_floor).Move(0, Poked(_boy) + bob);
            Mood asleep = _end == ToothEnding.MidnightSnack || _chews ? Mood.Chewing : Mood.Asleep;
            _set.Lying(_time, asleep, flies, cold);
            if (_end == ToothEnding.MidnightSnack) {
                // There's half of it left.
                _pen.F = _boy.Frame(_floor).Move(HeadX - 34f, 56f + 3f * MathF.Sin(_time * 9f), 0.5f, 0.52f);
                _set.Pillow();
            }
            if (flies || _shown.IsBare && _end != ToothEnding.FlyingColors) {
                if (!flies && ready) DrawToes(ready);
                return;
            }
            DrawToes(ready);
        }
        private void DrawToes(bool ready) {
            float kick = _end == ToothEnding.KickStart ? 1f : 0f;
            _pen.F = new Frame(Spot(FootX + 22f, BedY + 38f + 60f * kick + Poked(_footGrip)), kick * 0.7f);
            Usable(ready && _footGrip.Can(), () => _set.Toes(_time, _wiggle));
        }
        private void DrawSea() {
            float h = 130f * _wet.Clamped;
            for (int k = 0; k < 2; k++) {
                Color c = k == 0 ? Palette.Hex(0x2386B8) : Palette.Water;
                _pen.F = new Frame(Spot(BedX - 40f, BedY - 30f));
                float top = h - 24f - k * 26f;
                _pen.Box(0, top / 2f, 560, MathF.Max(1f, top), c, 20);
                for (int i = 0; i < 9; i++) _pen.Circle(-248 + i * 62, top - 6f + 9f * MathF.Sin(_time * 4f + i * 1.3f + k), 32, c);
            }
        }

        /// <summary>What he dreams about is whatever happens around the bed.</summary>
        private void DrawDream() {
            float k = _dream.Value;
            if (k < 0.03f) return;
            Vector2 at = Spot(600f, 770f), head = _boy.At(_floor) + new Vector2(HeadX - 10f, -130f);
            for (int i = 0; i < 3; i++) {
                float p = 0.36f + i * 0.2f;
                _pen.F = new Frame(Vector2.Lerp(at + new Vector2(20f, 130f), head, p + 0.1f));
                _pen.Circle(0, 0, (20f - i * 5f) * k, Palette.Cream);
            }
            _pen.F = new Frame(at, 0f, k);
            for (int i = 0; i < 9; i++) _pen.Circle(MathF.Cos(i * 0.698f) * 116, MathF.Sin(i * 0.698f) * 106, 50, Palette.Cream);
            float r = 138f;
            _pen.Circle(0, 0, r, Palette.Hex(0x8FD0EE));
            PushRound(at, r * k);
            bool up = (_shown.IsFloating || _isUp) && _end == null, windy = _shown.IsWindy;
            float drift = _time * (windy ? 120f : 14f);
            Frame f = _pen.F;
            for (int i = 0; i < 3; i++) {
                float x = -190 + (i * 130 + drift) % 380, y = 84 - i * 54 - (up ? 20 : 0);
                _pen.Oval(x, y, 38, 15, Color.White);
                _pen.Circle(x - 6, y + 12, 18, Color.White);
            }
            if (!up) {
                _pen.Oval(0, -150, 210, 70, Palette.Hex(0x7FC96B));
                _pen.F = f.Move(0, -88, windy ? 0.12f + 0.06f * MathF.Sin(_time * 9f) : 0f, 0.92f);
                if (!_shown.IsBare || _end == ToothEnding.FlyingColors) {
                    // The blanket is a big coat in there.
                    _art.Body(_time, Palette.Hex(0xE0567F), Palette.Hex(0xE0567F), 0f, 0f);
                    _pen.Triangle(-46, 8, 46, 8, 0, 92, Palette.Hex(0xE0567F), 14);
                    _pen.Circle(0, 116, 24, Skin);
                    _art.Face(4, 116, 0f);
                } else {
                    _art.Body(_time, Palette.Hex(0xF2C14E), Palette.Hex(0xF2C14E), 0f, windy && _shown.Birds == 0 ? 0.4f : 0f);
                    _pen.Circle(0, 114, 28, Color.Lerp(Skin, Palette.Hex(0x8FB8E0), _shown.Chill / 3f));
                    _art.Face(8, 114, 0f);
                }
                for (int i = 0; i < 4; i++) _pen.Circle(-17 + i * 11, 137 - i % 3, 10, Palette.Hex(0x5A3448));
            } else {
                _pen.F = f.Move(0, -14 + MathF.Sin(_time * 2f) * 6f, 0f, 0.4f);
                _set.Lying(_time, Mood.Happy, true, 0f);
            }
            int birds = _end == ToothEnding.FlyingColors ? 3 : up ? 3 : _shown.Birds;
            for (int i = 0; i < birds; i++) {
                _pen.F = f.Move(-74 + i * 74 + 10 * MathF.Sin(_time * 2f + i), (up ? 58 : 86) - i % 2 * (up ? 30 : 18) + 8 * MathF.Sin(_time * 3f + i * 2f), 0f, 1.05f);
                _set.Bird(_time + i * 0.2f, i == 1 ? Palette.Hex(0xE8507E) : Palette.Hex(0x3579BD));
            }
            _pen.F = f;
            if (windy) for (int i = 0; i < 4; i++) {
                float x = -200 + (_time * 300f + i * 110) % 400;
                _pen.Line(x, 40 - i * 34, x + 54, 42 - i * 34, 3, Color.White);
            }
            if (!up && _shown.IsBare && _end == null) for (int i = 0; i < _shown.Chill * 6; i++) {
                _pen.F = f.Move(-120 + i * 53 % 240, 130 - (_time * 60f + i * 71) % 260);
                _set.Flake(0.8f);
            }
            _pen.Sb.PopClip();
        }
        private static readonly Color Skin = Palette.Hex(0xE8AE80);

        private void DrawFairy(bool ready) {
            if (IsHeld(_fairyGrip) || _end == ToothEnding.OnStrike) return;
            Mood mood = _end switch {
                null => _shown.HasTooth || _shown.IsFloating ? Mood.Happy : Mood.Tired,
                ToothEnding.FlyingColors => Mood.Happy,
                ToothEnding.KickStart => Mood.Dizzy,
                ToothEnding.MidnightSnack or ToothEnding.FlownTheCoop or ToothEnding.RiseAndShine => Mood.Shocked,
                _ => Mood.Shocked,
            };
            if (_chases) mood = Mood.Shocked;
            _pen.F = _fairy.Frame(_floor, FairyScale).Move(0, Poked(_fairy) + 10f * MathF.Sin(_time * 2.2f));
            Usable(ready && _shown.CanUse(Lull.Quit), () => _set.Fairy(_time, mood, _shown.HasTooth));
        }
    }
}
