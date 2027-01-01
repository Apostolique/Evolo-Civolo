using System;
using Apos.Shapes;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class HoneymoonStage {
        public override void DrawSky(Matrix view) {
            _skyIsOld = false;
            _pen.Sb.Begin(view);
            _pen.Alpha = 1f;
            _pen.F = new Frame(new Vector2(0f, _floor));
            _pen.Box(0, 2000, 9000, 4200, Palette.Hex(0x1D2B5E));
            _pen.Oval(540, 300, 1400, 820, Palette.Hex(0x263A75));
            _pen.Oval(540, 260, 1100, 560, Palette.Hex(0x31508C));
            for (int i = 0; i < 40; i++) _pen.Circle(-700 + i * 67, 760 + i * 151 % 480, 2f + i % 3, new Color(Palette.Cream, 0.7f));
            for (int row = 0; row < 2; row++) {
                Color pine = row == 0 ? Palette.Hex(0x22506A) : Palette.Hex(0x1B4652);
                for (int i = -14; i < 24; i++) {
                    float x = i * 118 + row * 52, h = 430 - row * 110 + i * i % 5 * 34;
                    for (int k = 0; k < 3; k++) _pen.Triangle(x - 84 + k * 14, 70 + k * h * 0.26f, x + 84 - k * 14, 70 + k * h * 0.26f, x, 150 + h * (0.42f + k * 0.26f), pine, 6);
                }
            }
            _pen.Box(0, -160, 9000, 480, Palette.Hex(0x3A8560));
            _pen.Box(0, -200, 9000, 480, Palette.Hex(0x2F7150));
            for (int i = -14; i < 24; i++) {
                _pen.Line(i * 122 + 20, 48 - i * i % 4 * 24, i * 122 + 16, 64 - i * i % 4 * 24, 3, Palette.Hex(0x4FA36A));
                _pen.Line(i * 122 + 30, 48 - i * i % 4 * 24, i * 122 + 34, 62 - i * i % 4 * 24, 3, Palette.Hex(0x4FA36A));
            }
            _pen.Box(0, -566, 9000, 1000, Palette.Hex(0x17203F));
            _pen.Sb.End();
        }

        protected override void DrawScene() {
            float day = _dawn.Clamped;
            if (day > 0.01f) {
                _pen.Sb.FillRectangle(new Vector2(-4000f, -400f), new Vector2(9000f, _floor - 80f + 400f), new Color(Palette.Hex(0xFF9D6B), 0.5f * day));
                _pen.F = new Frame(Spot(700f, 300f + 400f * day), 0f, 1.5f);
                _art.Sun(_time, 0f, 0f);
            }
            float night = Math.Clamp(_moon.Value, 0f, 1f);
            _pen.F = new Frame(Spot(210f + 620f * night, 1000f + 90f * Hop(0.1f + night * 0.8f) - 500f * day), 0f, 1.25f);
            if (day < 0.9f) _art.Moon();

            _pen.F = new Frame(Spot(TentX, 52f));
            _set.Tent(_shown.CanIsGone || IsHeld(_canGrip));
            DrawLantern();
            DrawWay();
            _pen.F = new Frame(Spot(PondX, 0f));
            _set.Pond(_time);
            DrawFrog();
            DrawFire();
            DrawCamper();
            DrawItems();
            DrawCouple();
            DrawEffects();
        }

        private void DrawLantern() {
            _pen.Sb.FillLine(Spot(1046f, 20f), Spot(1046f, 800f), 13f, Palette.Hex(0x6E3A2E));
            _pen.Sb.FillLine(Spot(1046f, 776f), Spot(LightX, 776f), 9f, Palette.Hex(0x8A4B38));
            _pen.Sb.FillLine(Spot(1046f, 716f), Spot(992f, 772f), 7f, Palette.Hex(0x8A4B38));
            float on = _light.Clamped * (_end == HoneymoonEnding.BrightLights ? 0.8f + 0.2f * MathF.Sin(_time * 40f) : 1f);
            if (on > 0.02f) {
                _pen.F = new Frame(LightAt, 0f, 1f + 0.03f * MathF.Sin(_time * 5f));
                _set.Halo(Palette.Hex(0xC9A8FF), on);
            }
            _pen.F = new Frame(Spot(LightX, 774f - Poked(_light)), MathF.Sin(_time * 0.9f) * 0.02f, 1.18f).Move(0, 10f * Tug(Romance.Light));
            Usable(!_scripts.Any, () => _set.Lantern(_time, on, _end == HoneymoonEnding.MoodLighting));
        }
        /// <summary>Where the light makes them go next.</summary>
        private void DrawWay() {
            if (!_shown.LightIsOn || _end != null || _scripts.Any || _shown.Place >= Honeymoon.Lantern) return;
            Vector2 from = _places[_shown.Place], to = _places[_shown.Place + 1], way = Vector2.Normalize(to - from);
            Vector2 a = from + way * 100f, b = to - way * 16f;
            var color = new Color(Palette.Hex(0xE3D1FF), 0.85f);
            _pen.Sb.FillLine(Spot(a.X, a.Y), Spot(b.X, b.Y), 5f, color, dash: new DashStyle(5f, 26f, _time * -1.1f, DashCap.Round, DashSnap.Off));
            _pen.Sb.BorderCircle(Spot(to.X, to.Y), 17f, color, 5f);
        }

        private void DrawFrog() {
            bool ate = _end == HoneymoonEnding.ThreesACrowd;
            float fat = 1f + 0.28f * _fat.Value;
            Frame f = _frog.Frame(_floor, 2.5f).Move(0, Poked(_frog, 6f), 0, fat);
            if (_tongue > 0f) {
                Vector2 mouth = f.At(24f, 22f), at = Vector2.Lerp(mouth, Spot(_places[1].X, _places[1].Y), Math.Clamp(_tongue, 0f, 1f));
                _pen.Sb.FillLine(mouth, at, 10f, Palette.Hex(0xF27CA8));
                _pen.Sb.FillCircle(at, 24f, Palette.Hex(0xF27CA8));
            }
            _pen.F = f;
            _set.Frog(_time, _full.Clamped, (_time * 0.4f + 0.3f) % 1f < 0.25f);
            if (!ate) return;
            // It kept the clothes.
            _pen.Box(3, 46, 30, 4, Palette.Ink, 2);
            _pen.Box(3, 54, 19, 15, Palette.Ink, 2);
            _pen.Box(3, 49, 19, 4, Palette.Red);
            for (int i = 0; i < 3; i++) _pen.Circle(-2 + i * 5, 50, 3.4f, i == 1 ? Palette.Cream : Palette.Hex(0xF27CA8));
        }

        private void DrawFire() {
            float fire = MathF.Max(0f, _fire.Value);
            bool blown = _end == HoneymoonEnding.UnderPressure;
            _pen.F = new Frame(Spot(FireX, 120f), 0f, 1f + 0.04f * MathF.Sin(_time * 8f));
            if (fire > 0.05f && !blown) _set.Halo(Palette.Hex(0xFFB05C), fire * 0.9f);
            _pen.F = new Frame(Spot(FireX, 0f));
            if (blown) {
                _pen.Oval(0, 0, 120, 26, Palette.Hex(0x241733));
                return;
            }
            _set.Logs();
            if (fire < 0.05f) return;
            _pen.F = new Frame(Spot(FireX, 24f));
            _art.Flame(_time, 2.1f * fire);
        }

        private void DrawCamper() {
            HoneymoonSprites.Camper mood = _end switch {
                HoneymoonEnding.ColdShower => HoneymoonSprites.Camper.Drenched,
                HoneymoonEnding.SlapHappy => HoneymoonSprites.Camper.Sticky,
                HoneymoonEnding.BugOff => HoneymoonSprites.Camper.Spraying,
                HoneymoonEnding.UnderPressure => HoneymoonSprites.Camper.Sooty,
                _ => _shown.IsWrapped ? HoneymoonSprites.Camper.Wrapped : HoneymoonSprites.Camper.Asleep,
            };
            _pen.F = new Frame(Spot(1000f, 0f));
            _set.Cooler();
            bool sock = _shown.Barefoot == 0, can = !_scripts.Any && _end == null && sock && !_shown.IsWrapped;
            var frame = new Frame(Spot(CamperX, 0f + Poked(_set, 8f)));
            Vector2 pull = PullOf(_sockGrip);
            float tug = 34f * Tug(Romance.Sock) + Math.Clamp(-pull.Y, 0f, 110f) * 0.4f;
            _pen.F = frame;
            _set.Sleeper(_time, mood, sock, 0.5f + 0.5f * MathF.Sin(_time * 1.8f));
            if (can) {
                // Only the sock can be used.
                _pen.F = frame.Move(0, tug);
                Sticker(() => {
                    Color wool = Palette.Hex(0xF2C14E);
                    _pen.Line(-180, 124, -184, 198, 28, wool);
                    if (_pen.IsFlat) return;
                    _pen.Circle(-185, 208, 18, Palette.Red);
                    _pen.Line(-206, 166, -158, 168, 6, Palette.Red);
                });
            }
            if (_end == HoneymoonEnding.BugOff) {
                _pen.F = new Frame(Spot(CamperX - 50f, 236f), 0.1f);
                _set.Can();
            }
            if (mood is not (HoneymoonSprites.Camper.Asleep or HoneymoonSprites.Camper.Wrapped)) return;
            for (int i = 0; i < 2; i++) {
                float p = (_time * 0.35f + i * 0.5f) % 1f;
                _pen.F = new Frame(Spot(CamperX + 60f - p * 26f, 370f + p * 90f), 0f, 1.1f + p * 0.9f);
                _art.Zed(1f, new Color(Palette.Cream, MathF.Min(1f, MathF.Min(p, 1f - p) * 5f)));
            }
        }

        private void DrawItems() {
            bool ready = !_scripts.Any;
            if (!_shown.CanIsGone && !IsHeld(_canGrip) && _end is not (HoneymoonEnding.BugOff or HoneymoonEnding.UnderPressure)) {
                _pen.F = _can.Frame(_floor).Move(0, 24f * Tug(Romance.Can));
                Usable(ready, _set.Can);
            }
            _pen.F = new Frame(Spot(556f, -54f));
            _set.Bag();
            if (!IsHeld(_sweetGrip)) {
                _pen.F = _sweet.Frame(_floor).Move(0, 24f * Tug(Romance.Frog));
                Usable(ready, _set.Marshmallow);
            }
            if (!IsHeld(_bucketGrip) && _end != HoneymoonEnding.ColdShower) {
                _pen.F = _bucket.Frame(_floor).Move(0, 24f * (Tug(Romance.Fill) + Tug(Romance.Splash)));
                Usable(ready, () => _set.Bucket(_shown.BucketIsFull));
            }
            if (_shown.Barefoot == 0 || _end == HoneymoonEnding.UnderPressure) return;
            _pen.F = _sockFlies ? _sock.Frame(_floor) : new Frame(Spot(660f, -30f), 1.3f);
            _pen.Line(0, -30, 0, 30, 22, Palette.Hex(0xF2C14E));
            _pen.Circle(0, 36, 15, Palette.Red);
            _pen.Line(-18, -6, 18, -6, 5, Palette.Red);
        }

        private void DrawCouple() {
            if (_end is HoneymoonEnding.ThreesACrowd) return;
            HoneymoonSprites.Bug mood = _end switch {
                null => HoneymoonSprites.Bug.Flying,
                HoneymoonEnding.LoveAtFirstBite => HoneymoonSprites.Bug.Happy,
                HoneymoonEnding.BrightLights => HoneymoonSprites.Bug.Ghost,
                HoneymoonEnding.OldFlames => HoneymoonSprites.Bug.Burnt,
                HoneymoonEnding.BugOff => HoneymoonSprites.Bug.Ill,
                HoneymoonEnding.ColdFeet => HoneymoonSprites.Bug.Bent,
                HoneymoonEnding.HoneymoonsOver => HoneymoonSprites.Bug.Asleep,
                _ => HoneymoonSprites.Bug.Shocked,
            };
            if (_end == HoneymoonEnding.MoodLighting) return;
            bool still = mood is HoneymoonSprites.Bug.Burnt or HoneymoonSprites.Bug.Ill;
            for (int i = 0; i < 2; i++) {
                float hover = still ? 0f : MathF.Sin(_time * 3.1f + i * 2f) * 9f;
                bool flip = i == 1 && _end == HoneymoonEnding.LoveAtFirstBite;
                _pen.F = (i == 0 ? _groom : _bride).Frame(_floor, 1.25f, flip).Move(still ? 0f : MathF.Sin(_time * 2.3f + i) * 6f, hover + Poked(_groom, 26f));
                _set.Mosquito(_time, i == 1, mood);
            }
            if (_end is not (null or HoneymoonEnding.LoveAtFirstBite)) return;
            Vector2 middle = (_groom.At(_floor) + _bride.At(_floor)) * 0.5f - new Vector2(-10f, 72f);
            int count = _end == null ? 1 : 5;
            for (int i = 0; i < count; i++) {
                float p = (_time * 0.45f + i / (float)count) % 1f;
                _pen.F = new Frame(middle + new Vector2(MathF.Sin(p * 6f + i * 2f) * 24f * count / 2f, -p * 70f * (count > 1 ? 2.6f : 1f)), 0f, MathF.Min(1f, MathF.Min(p * 5f, (1f - p) * 4f)));
                _art.Heart(count > 1 ? 1.5f : 1.1f, Palette.Hex(0xF2607E));
            }
        }

        private void DrawEffects() {
            if (_end == HoneymoonEnding.MoodLighting) {
                _pen.Sb.FillRectangle(new Vector2(-4000f, -400f), new Vector2(9000f, 6000f), new Color(Palette.Hex(0x0C0A22), 0.72f * (1f - _light.Clamped)));
                // Nothing but eyes.
                for (int i = 0; i < 2; i++) {
                    Vector2 at = (i == 0 ? _groom : _bride).At(_floor) + new Vector2(30f, -18f + MathF.Sin(_time * 3f + i) * 6f);
                    bool blink = (_time + i * 0.7f) % 2.6f < 0.14f;
                    for (int k = 0; k < 2; k++) {
                        if (blink) _pen.Sb.FillLine(at + new Vector2(k * 23f - 8f, 0f), at + new Vector2(k * 23f + 8f, 0f), 2.5f, Color.White);
                        else {
                            _pen.Sb.FillCircle(at + new Vector2(k * 23f, 0f), 11f, Color.White);
                            _pen.Sb.FillCircle(at + new Vector2(k * 23f + MathF.Sin(_time * 1.7f) * 4f, 0f), 5f, Palette.Ink);
                        }
                    }
                }
            }
            if (_flash > 0f) _pen.Sb.FillRectangle(new Vector2(-4000f, -400f), new Vector2(9000f, 6000f), new Color(Palette.Cream, 0.7f * _flash));
        }
    }
}
