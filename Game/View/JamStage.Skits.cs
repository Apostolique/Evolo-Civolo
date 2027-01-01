using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class JamStage {
        protected override IEnumerable<float> Act(Squeeze move, Jam was, Jam next) {
            IEnumerable<float> skit = move switch {
                Squeeze.FrontTire or Squeeze.BackTire => Deflates(move, was, next),
                Squeeze.LetGo => LetsGo(next),
                Squeeze.ButterDriver or Squeeze.ButterBus or Squeeze.ButterRoof or Squeeze.ButterElephant => Spreads(move, next),
                Squeeze.Drive => Drives(next),
                Squeeze.Reverse => Reverses(next),
                Squeeze.Push => Pushes(next),
                Squeeze.Lift => Lifts(next),
                _ => Jacks(next),
            };
            foreach (float wait in skit) yield return wait;

            if (was.IsAboard && !next.IsAboard && next.End is null or JamEnding.ParkingSpot && was.IsAboard && !next.IsAboard) {
                // It's done eating.
                yield return 0.15f;
                _shown = _shown with { Stay = 0 };
                _sounds.Pop(-0.4f);
                _load.Target = _shown.HasLetGo ? 9f : 0f;
                _elephant.Put(280f, 60f);
                foreach (float wait in Jump(_elephant, ElephantX, 0f, 0.4f, 60f)) yield return wait;
                _sounds.Thud(-0.5f);
                _shake = 8f;
            }
            if (next.End != JamEnding.ParkingSpot) yield break;
            yield return 0.2f;
            _dusk.Target = 1f;
            yield return 0.6f;
            _end = next.End;
            _sounds.SnoreIn();
            yield return 0.4f;
        }

        private IEnumerable<float> Deflates(Squeeze move, Jam was, Jam next) {
            bool front = move == Squeeze.FrontTire;
            Soft tire = front ? _front : _back;
            Vector2 valve = Spot(BusX + (front ? 176f : -176f), 40f);
            if (next.End == JamEnding.Blowout) {
                _sounds.Creak();
                yield return 0.3f;
                _sounds.Boom();
                _shake = 22f;
                _end = next.End;
                _hasPopped = true;
                tire.Target = 1f;
                _particles.Burst(Spot(BusX + (front ? 140f : -140f), 40f), 28, 560f, 0.8f, 14f, Palette.Hex(0x35304A), 500f);
                yield return 0.4f;
                _sounds.Moo(0.2f);
                yield break;
            }
            _sounds.Sizzle();
            tire.Target = 1f;
            for (float t = 0f; t < 0.4f; t += 1f / 60f) {
                if (Times(50f, 1f / 60f) > 0) _particles.Add(valve, new Vector2((front ? 1f : -1f) * Particles.Range(120f, 300f), Particles.Range(-90f, 20f)), 0.4f, 8f, Palette.Cream, 0f, 0f, 14f);
                yield return 1f / 60f;
            }
            _shown = _shown with { FrontIsFlat = was.FrontIsFlat || front, BackIsFlat = was.BackIsFlat || !front };
            _sounds.Thud(-0.3f);
            if (next.IsSticky) {
                // He'd like to fix it, and he can't let go of the wheel.
                Poke(_driver);
                _sounds.Boing(-0.3f);
                yield return 0.2f;
                yield break;
            }

            yield return 0.15f;
            _pumped = front ? BusX + 196f : BusX - 196f;
            _driver.Put(BusX + 200f, 120f);
            foreach (float wait in Jump(_driver, _pumped.Value + (front ? 16f : -26f), -8f, front ? 0.25f : 0.35f, front ? 40f : 120f)) yield return wait;
            for (int i = 0; i < 3; i++) {
                _sounds.Pop(-0.3f + i * 0.2f);
                _pumping = 1f;
                tire.Target = 1f - (i + 1) / 3f;
                yield return 0.1f;
                _pumping = 0f;
                yield return 0.08f;
            }
            _shown = _shown with { FrontIsFlat = false, BackIsFlat = false };
            foreach (float wait in Jump(_driver, BusX + 200f, 120f, front ? 0.22f : 0.32f, 60f)) yield return wait;
            _pumped = null;
            _sounds.Horn();
        }
        private IEnumerable<float> LetsGo(Jam next) {
            _balloons.Put(_carry.X, _floor - _carry.Y - 155f);
            _sounds.Whoosh();
            _isLoose = true;
            _load.Target += 9f;
            foreach (float wait in Move(_balloons, 0.7f, In, new Vector3(_carry.X + 120f, _floor + 200f, 0.2f))) yield return wait;
            _shown = _shown with { HasLetGo = true };
            _isLoose = false;
            _sounds.Thud(-0.4f);
            Poke(_bus);
        }
        private IEnumerable<float> Spreads(Squeeze move, Jam next) {
            _jar.Put(_carry.X, _floor - _carry.Y - 42f);
            _isPouring = true;
            (Vector2 at, _) = Target(move);
            foreach (float wait in Move(_jar, 0.2f, Smooth, new Vector3(at.X - 40f, _floor - at.Y + 20f, 1.9f))) yield return wait;
            _shown = _shown with { Used = next.Used };
            _sounds.Ribbit(-0.4f);
            _particles.Burst(at, 12, 200f, 0.5f, 13f, JamSprites.Butter, 700f);
            yield return 0.2f;
            _shown = _shown with { IsSticky = next.IsSticky, IsGreased = next.IsGreased };
            _isPouring = false;
            _jar.Go(JarX, 0f);

            switch (move) {
                case Squeeze.ButterDriver:
                    Poke(_driver);
                    _sounds.Boing(-0.4f);
                    yield return 0.3f;
                    break;
                case Squeeze.ButterRoof:
                    _sounds.Chime(2);
                    yield return 0.25f;
                    break;
                case Squeeze.ButterElephant:
                    _mood = ZooSprites.Mood.Chewing;
                    for (int i = 0; i < 3; i++) {
                        Poke(_elephant);
                        _sounds.Pop(-0.5f);
                        yield return 0.2f;
                    }
                    _mood = null;
                    _end = next.End;
                    _elephant.Go(ElephantX + 4f, -34f);
                    _sounds.Thud(-0.5f);
                    _shake = 12f;
                    yield return 0.4f;
                    _sounds.SnoreIn();
                    break;
                default:
                    Poke(_elephant);
                    _sounds.Moo(0.5f);
                    yield return 0.25f;
                    _runs = true;
                    foreach (float wait in Move(_elephant, 0.3f, In, new Vector3(230f, 0f, 0f))) yield return wait;
                    foreach (float wait in Jump(_elephant, BusX - 120f, 70f, 0.25f, 70f)) yield return wait;
                    _runs = false;
                    _shown = _shown with { Stay = next.Stay };
                    _load.Target += 24f;
                    _load.Kick(200f);
                    _sounds.Boom();
                    _shake = 16f;
                    yield return 0.45f;
                    break;
            }
        }

        private IEnumerable<float> Drives(Jam next) {
            _sounds.Horn();
            _wheels = true;
            _sounds.Creak();
            foreach (float wait in Move(_bus, 0.25f, Linear, new Vector3(BusX - 24f, 0f, 0f))) yield return wait;
            _sounds.Whoosh();
            switch (next.End) {
                case JamEnding.LowRider:
                    foreach (float wait in Move(_bus, 0.9f, Smooth, new Vector3(794f, 0f, 0f))) yield return wait;
                    _wheels = false;
                    _end = next.End;
                    _sounds.Tada();
                    yield return 0.3f;
                    _sounds.Moo(0.5f);
                    break;
                case JamEnding.OpenTop:
                    foreach (float wait in Move(_bus, 0.1f, Linear, new Vector3(BusX + 6f, 0f, 0f))) yield return wait;
                    _end = next.End;
                    _sounds.Crack();
                    _shake = 20f;
                    _particles.Burst(Spot(BridgeX, 290f), 20, 420f, 0.7f, 12f, Palette.Stone, 800f);
                    _balloons.Put(_bus.X.Value - 150f, 292f);
                    _balloons.Go(640f, 292f);
                    foreach (float wait in Move(_bus, 0.5f, Out, new Vector3(790f, 0f, 0f))) yield return wait;
                    _sounds.Shriek();
                    break;
                case JamEnding.RaisingTheRoof:
                    foreach (float wait in Move(_bus, 0.1f, Linear, new Vector3(BusX + 6f, 0f, 0f))) yield return wait;
                    _sounds.Boom();
                    _shake = 20f;
                    _elephant.Put(BusX - 60f, 40f);
                    _end = next.End;
                    _particles.Burst(Spot(BusX - 60f, 300f), 22, 460f, 0.8f, 13f, Palette.Hex(0xFFC52E), 800f);
                    foreach (float wait in Move(_elephant, 0.25f, Out, new Vector3(BusX - 60f, 126f, 0f))) yield return wait;
                    _sounds.Moo(0.7f);
                    break;
                default:
                    foreach (float wait in Move(_bus, 0.1f, Linear, new Vector3(BusX + 10f, 0f, 0f))) yield return wait;
                    _sounds.Boing();
                    _shake = 12f;
                    _particles.Burst(Spot(BridgeX, 300f), 16, 360f, 0.6f, 13f, JamSprites.Butter, 700f);
                    yield return 0.1f;
                    _sounds.Whoosh();
                    _end = next.End;
                    if (_shown.IsAboard) _elephant.Put(300f, 200f);
                    _elephant.Go(210f, 300f, 0.1f);
                    foreach (float wait in Move(_bus, 0.35f, Out, new Vector3(310f, 30f, 0.22f))) yield return wait;
                    _sounds.Thud();
                    _sounds.Moo(0.6f);
                    break;
            }
            _wheels = false;
        }
        private IEnumerable<float> Reverses(Jam next) {
            for (int i = 0; i < 2; i++) {
                _sounds.Beep();
                yield return 0.18f;
            }
            _wheels = true;
            foreach (float wait in Move(_bus, 0.35f, In, new Vector3(436f, 0f, 0f))) yield return wait;
            _wheels = false;
            _end = next.End;
            _sounds.Crack();
            _sounds.Moo(0.8f);
            _shake = 18f;
            _particles.Burst(Spot(205f, 120f), 16, 380f, 0.7f, 12f, Palette.Hex(0xFFC52E), 700f);
            foreach (float wait in Move(_elephant, 0.2f, Out, new Vector3(108f, 46f, -0.34f))) yield return wait;
        }
        private IEnumerable<float> Pushes(Jam next) {
            _elephant.Put(_carry.X, 0f);
            _runs = true;
            foreach (float wait in Move(_elephant, 0.3f, Out, new Vector3(70f, 0f, 0f))) yield return wait;
            _sounds.Moo(0.4f);
            yield return 0.15f;
            foreach (float wait in Move(_elephant, 0.22f, In, new Vector3(150f, 0f, 0f))) yield return wait;
            _end = next.End;
            _sounds.Crack();
            _sounds.Boing(-0.5f);
            _shake = 24f;
            _long.Target = 0.5f;
            _bus.Go(582f, 0f);
            _particles.Burst(Spot(300f, 130f), 20, 420f, 0.7f, 12f, Palette.Hex(0xFFC52E), 800f);
            foreach (float wait in Move(_elephant, 0.2f, Out, new Vector3(330f, 0f, 0f))) yield return wait;
            _runs = false;
            yield return 0.2f;
        }
        private IEnumerable<float> Lifts(Jam next) {
            _balloons.Put(_carry.X, _floor - _carry.Y - 155f);
            _isLoose = true;
            foreach (float wait in Move(_balloons, 0.25f, Smooth, new Vector3(ElephantX + 16f, 190f, 0f))) yield return wait;
            _sounds.Ding();
            yield return 0.2f;
            _end = next.End;
            _sounds.Whoosh();
            _sounds.Moo(0.8f);
            _balloons.Go(346f, 720f);
            _elephant.Go(330f, 560f, -0.08f);
            yield return 0.7f;
        }
        private IEnumerable<float> Jacks(Jam next) {
            _jack.Put(_carry.X, _floor - _carry.Y - 26f);
            foreach (float wait in Move(_jack, 0.2f, Smooth, new Vector3(BusX + 20f, 0f, 0f))) yield return wait;
            _end = next.End;
            for (int i = 0; i < 4; i++) {
                _sounds.Creak();
                _lift.Target = (i + 1) / 4f;
                _shake = 5f;
                yield return 0.17f;
            }
            _sounds.Crack();
            _particles.Burst(Spot(BridgeX + 20f, 290f), 16, 320f, 0.7f, 12f, JamSprites.Stone, 800f);
            yield return 0.2f;
        }

        private ZooSprites.Mood? _mood;
        /// <summary>Where the driver has a pump out.</summary>
        private float? _pumped;
        private float _pumping;
        private bool _wheels, _runs, _hasPopped, _isLoose, _isPouring;
    }
}
