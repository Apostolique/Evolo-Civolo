using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class JamStage {
        private static readonly Color Road = Palette.Hex(0x6E6584), RoadDark = Palette.Hex(0x5B5270), Under = Palette.Hex(0x35294D);

        public override void DrawSky(Matrix view) {
            _skyIsOld = false;
            float dusk = Math.Clamp(_dusk.Value, 0f, 1f);
            Color Mix(uint day, uint evening, uint night) => dusk < 0.7f ? Color.Lerp(Palette.Hex(day), Palette.Hex(evening), dusk / 0.7f) : Color.Lerp(Palette.Hex(evening), Palette.Hex(night), (dusk - 0.7f) / 0.3f);
            // Blue and orange make gray, so it goes through purple.
            Color Sky(uint day, uint noon, uint evening, uint night) => dusk < 0.35f ? Color.Lerp(Palette.Hex(day), Palette.Hex(noon), dusk / 0.35f) : dusk < 0.7f ? Color.Lerp(Palette.Hex(noon), Palette.Hex(evening), (dusk - 0.35f) / 0.35f) : Color.Lerp(Palette.Hex(evening), Palette.Hex(night), (dusk - 0.7f) / 0.3f);
            _pen.Sb.Begin(view);
            _pen.Alpha = 1f;
            _pen.F = new Frame(new Vector2(0f, _floor));
            Color high = Sky(0x86CEF0, 0xA9A6E8, 0xF08C8C, 0x2C2A5E), low = Sky(0xC4EAF6, 0xF3C3DC, 0xFDD09A, 0x45407E);
            _pen.Box(0, 2000, 9000, 4200, high);
            for (int i = 0; i < 6; i++) _pen.Box(0, 500 - i * 75 + 100, 9000, 1000 - i * 150, Color.Lerp(high, low, (i + 1) / 6f));
            if (dusk > 0.75f) for (int i = 0; i < 60; i++) _pen.Circle(-900 + i * 1237 % 2900, 560 + i * i * 71 % 900, 3 + i % 3, new Color(Palette.Cream, (dusk - 0.75f) * 4f));
            _pen.F = new Frame(new Vector2(250f + 250f * dusk, _floor - 840f + 720f * MathF.Min(1f, dusk / 0.9f)), 0f, 1.05f);
            _art.Sun(0f, 0f, 0f);
            _pen.F = new Frame(new Vector2(0f, _floor));
            Color hill = Mix(0x86CC74, 0xB98A6A, 0x2F4A5E), near = Mix(0x6DB65A, 0x96705A, 0x263E52);
            for (int i = -6; i < 10; i++) _pen.Oval(i * 420 - 100, 40, 330, 210 + i * i % 3 * 40, hill);
            for (int i = -8; i < 14; i++) _pen.Oval(i * 300, 0, 230, 110, near);
            for (int i = 0; i < 5; i++) {
                float x = -560 + i * 480 + i % 2 * 60;
                _pen.Line(x, 120, x, 210, 9, Mix(0x8A5A3A, 0x6E4636, 0x22304A));
                _pen.Circle(x, 260, 58, near);
                _pen.Circle(x - 34, 226, 40, near);
                _pen.Circle(x + 36, 230, 42, near);
            }
            // The road up there keeps going on wide screens.
            _pen.Box(0, 12, 9000, 30, Palette.Hex(0xB7AEC8));
            _pen.Box(0, -34, 9000, 68, Road);
            for (int i = -24; i < 40; i++) _pen.Box(i * 130, -38, 66, 8, Palette.Cream, 3);
            _pen.Box(0, -566, 9000, 1000, Under);
            _pen.Sb.End();
        }

        protected override void DrawScene() {
            bool ready = !_scripts.Any && _end == null;
            _pen.F = new Frame(Spot(BridgeX, 0f));
            _set.BridgeBack();

            // Once it's through, they're behind it.
            bool isPast = _bus.X.Value > BusX + 80f && _end != JamEnding.Accordion;
            if (isPast) DrawTools(ready);
            bool inFront = _end is JamEnding.RaisingTheRoof;
            if (inFront) DrawElephant(ready);
            DrawBus(ready);
            float up = 54f * _lift.Value;
            for (int i = 0; i < 2; i++) {
                float drive = (_time * 70f + i * 190f) % 400f;
                if (_end == JamEnding.JackedUp) drive = 130f + i * 60f;
                if (drive > 200f) continue;
                _pen.F = new Frame(Spot(BridgeX - 14f + drive, JamSprites.Gap + 117f + up - (_end == JamEnding.JackedUp ? drive * 0.05f : 0f)), _end == JamEnding.JackedUp ? 0.12f : 0f, 0.72f * MathF.Min(1f, MathF.Min(drive, 200f - drive) / 24f + 0.01f));
                _set.Car(_time, i == 0 ? Palette.Hex(0xE8604F) : Palette.Hex(0x4FB58A));
            }
            _pen.F = new Frame(Spot(BridgeX, 0f));
            _set.Bridge(_time, up);
            DrawSign();
            if (_end == JamEnding.OpenTop) {
                _pen.F = new Frame(Spot(BridgeX - 150f, 0f), -0.12f).Move(0, 30f, 0.24f);
                _set.Roof(0.96f);
            }
            if (!inFront && !_shown.IsAboard || _runs || _end == JamEnding.Butterfingers) DrawElephant(ready);
            if (_pumped is float x) {
                _pen.F = new Frame(Spot(x + (x > BusX ? 46f : -58f), -10f));
                _set.Pump(_pumping);
                _pen.F = _driver.Frame(_floor, 0.9f, x < BusX);
                _set.Driver(_time, false, 0f);
            }
            if (!isPast) DrawTools(ready);
            if (_end != JamEnding.ParkingSpot) return;
            for (int i = 0; i < 3; i++) {
                float p = (_time * 0.35f + i / 3f) % 1f;
                _pen.F = new Frame(Spot(ElephantX + 60f + p * 40f, 250f + p * 120f), 0f, 1.8f * (0.5f + p * 0.7f));
                _pen.Alpha = MathF.Sin(p * MathF.PI);
                _art.Zed(1f, Palette.Cream);
                _pen.Alpha = 1f;
            }
        }
        private void DrawTools(bool ready) {
            float up = 54f * _lift.Value;
            if (!IsHeld(_jackGrip)) {
                _pen.F = _jack.Frame(_floor).Move(0, Poked(_jack) - 10f * (_end == JamEnding.JackedUp ? 0f : 1f));
                Usable(ready && _jackGrip.Can(), () => _set.Jack(_end == JamEnding.JackedUp ? up : 0f));
            }
            if (!IsHeld(_jarGrip)) {
                _pen.F = _jar.Frame(_floor).Move(0, Poked(_jar) - (_isPouring ? 0f : 10f) + 30f * Tug(Squeeze.ButterDriver));
                Usable(ready && _jarGrip.Can(), () => _set.Jar(Jam.Spoons - _shown.Used));
            }
        }
        private void DrawSign() {
            _pen.F = new Frame(Spot(BridgeX + 88f, JamSprites.Gap + 58f + 54f * _lift.Value));
            _pen.Circle(0, 0, 40, Palette.Red);
            _pen.Circle(0, 0, 30, Palette.Cream);
            _pen.Line(0, -9, 0, 9, 4, Palette.Ink);
            for (int i = -1; i <= 1; i += 2) {
                _pen.Triangle(-9, i * 8, 9, i * 8, 0, i * 20, Palette.Ink, 1);
                _pen.Line(-13, i * 23, 13, i * 23, 2.5f, Palette.Ink);
            }
        }

        private void DrawBus(bool ready) {
            float pull = Math.Clamp(PullOf(_busGrip).X * 0.12f, -14f, 14f);
            bool raised = _end == JamEnding.RaisingTheRoof, aboard = _shown.IsAboard && !raised && _end != JamEnding.Butterfingers;
            var look = new BusLook {
                Front = Math.Clamp(_front.Value, 0f, 1.15f), Back = Math.Clamp(_back.Value, 0f, 1.15f),
                FrontLow = 12f * _front.Value + _load.Value * 0.8f, BackLow = 12f * _back.Value + _load.Value + (_hasPopped ? 26f : 0f),
                Long = _long.Value, HasRoof = _end is not (JamEnding.OpenTop or JamEnding.RaisingTheRoof), IsGreased = _shown.IsGreased, IsSticky = _shown.IsSticky,
                HasDriver = _pumped == null, HasElephant = aboard, IsNight = _end == JamEnding.ParkingSpot,
                Fright = _end is null or JamEnding.LowRider or JamEnding.ParkingSpot or JamEnding.FoodComa or JamEnding.FlightRisk ? 0f : 1f,
                Spin = -_bus.X.Value / 44f,
            };
            if (_end == JamEnding.LowRider) look.Fright = 0.45f + 0.06f * MathF.Sin(_time * 9f);
            float bounce = _wheels ? MathF.Abs(MathF.Sin(_time * 30f)) * 3f : 0f;
            _pen.F = _bus.Frame(_floor).Move(pull, Poked(_bus, 10f) + bounce - 8f + 54f * _lift.Value);
            Frame bus = _pen.F;
            if (!_shown.HasLetGo && !_isLoose && !IsHeld(_balloonGrip) && _end != JamEnding.FlightRisk) DrawBalloons(ready, pull);
            _pen.F = bus;
            Usable(ready, () => _set.Bus(_time, look));
            if (_isLoose || _end == JamEnding.FlightRisk) {
                _pen.F = _balloons.Frame(_floor);
                _set.Balloons(_time);
            }
        }
        private void DrawBalloons(bool ready, float pull) {
            Vector2 at = _end is JamEnding.OpenTop ? _balloons.At(_floor) : _bus.Frame(_floor).At(-150f * _long.Value + pull, 292f - _load.Value + 54f * _lift.Value);
            if (_end is null) _balloons.Put(at.X, _floor - at.Y);
            _pen.F = new Frame(at - new Vector2(0f, 40f * Tug(Squeeze.LetGo) + Poked(_balloons, 20f)));
            Usable(ready && _balloonGrip.Can(), () => _set.Balloons(_time));
        }

        private void DrawElephant(bool ready) {
            if (IsHeld(_elephantGrip)) return;
            ZooSprites.Mood mood = _mood ?? _end switch {
                JamEnding.FoodComa or JamEnding.ParkingSpot => ZooSprites.Mood.Asleep,
                JamEnding.FlightRisk or JamEnding.RaisingTheRoof or JamEnding.RearEnded or JamEnding.Butterfingers => ZooSprites.Mood.Scared,
                _ => _runs ? ZooSprites.Mood.Happy : ZooSprites.Mood.Calm,
            };
            float sway = _end == JamEnding.FlightRisk ? MathF.Sin(_time * 1.6f) * 0.1f : 0f;
            _pen.F = _elephant.Frame(_floor, ElephantScale).Move(0, Poked(_elephant, 20f) - 12f, sway);
            Usable(ready && _elephantGrip.Can(), () => _set.Elephant(_time, mood, _runs ? 1f : 0f));
            if (_end == JamEnding.FoodComa) for (int i = 0; i < 3; i++) {
                float p = (_time * 0.35f + i / 3f) % 1f;
                _pen.F = new Frame(Spot(ElephantX + 60f + p * 40f, 230f + p * 120f), 0f, 1.8f * (0.5f + p * 0.7f));
                _pen.Alpha = MathF.Sin(p * MathF.PI);
                _art.Zed(1f, Palette.Ink);
                _pen.Alpha = 1f;
            }
        }
    }
}
