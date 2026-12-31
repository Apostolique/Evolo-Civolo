using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class EggStage {
        private enum Grab { None, Egg, Cloud, Nest, Restart, Used }

        private void UpdateHands(float dt) {
            Vector2 delta = Hand - _oldHand;
            _oldHand = Hand;

            if (_press.Pressed()) {
                if (_scripts.Any) _rush = true;
                _grabTime = 0f;
                _travel = 0f;
                _progressOf = 0f;
                _rub = 0f;
                _from = Hand;
                delta = Vector2.Zero;
                _grab = Pick();
                _calm = 0f;
            } else if (_press.Held() && _grab != Grab.None) {
                _grabTime += dt;
                _travel += delta.Length();
                Hold(delta, dt);
            } else if (_grab != Grab.None) {
                Grab was = _grab;
                _grab = Grab.None;
                _calm = 0f;
                Release(was);
            }

            if (_grab == Grab.None) {
                _restartCharge = MathF.Max(0f, _restartCharge - dt * 3f);
                _progressOf = MathF.Max(0f, _progressOf - dt * 2f);
            }
            if (!_scripts.Any) {
                _dark.Target = Tug(Care.Zap);
                _tiltTo = _grab == Grab.Nest ? MathHelper.Clamp((Hand.X - _from.X) / 420f, -0.42f, 0.42f) : MathF.Sin(Ask(Care.Rock) * MathF.Tau * 2f) * 0.13f;
            }
            float shake = Ask(Care.Water);
            if (_grab == Grab.Cloud) _cloud.Toward(new Vector2(MathHelper.Clamp(Hand.X, Width / 2f - 300f, Width / 2f + 300f), CloudHome.Y + (Hand.Y - CloudHome.Y) * 0.2f), dt, 420f, 30f);
            else if (shake > 0f) _cloud.Toward(CloudHome + new Vector2(MathF.Sin(shake * MathF.Tau * 3f) * 90f, 0f), dt, 420f, 30f);
            else _cloud.Toward(CloudHome, dt, 90f, 13f);
            if (shake > 0f) Drip(30f, dt);

            float h = MathF.Min(dt, 1f / 30f);
            _tiltSpeed += ((_tiltTo - _tilt) * 300f - _tiltSpeed * 15f) * h;
            _tilt += _tiltSpeed * h;
        }

        private Grab Pick() {
            switch (PressInterface()) {
                case Pressed.Something: return Grab.Used;
                case Pressed.Restart: return Grab.Restart;
            }
            if (_scripts.Any || _egg.Ending != null) return Grab.None;

            Vector2 d = Hand - _cloud.Position;
            if ((_rain || _spark) && MathF.Abs(d.X) < 150f && MathF.Abs(d.Y) < 110f) return Take(Grab.Cloud);
            if (MathF.Abs(Hand.X - Width / 2f) < 240f && Hand.Y > _ground - 60f && Hand.Y < _ground + 85f) return Take(Grab.Nest);
            if (Near(P(0f, 170f), 185f)) return Take(Grab.Egg);
            return Grab.Used;

            Grab Take(Grab grab) {
                _sounds.Tick();
                return grab;
            }
        }

        private void Hold(Vector2 delta, float dt) {
            switch (_grab) {
                case Grab.Egg:
                    if (!_egg.CanUse(Care.Warm) || !Near(P(0f, 170f), 240f)) break;
                    _progressOf += delta.Length() / 1100f;
                    _heat = MathF.Max(_heat, MathF.Min(1f, _progressOf));
                    if (_progressOf >= 1f) Do(Care.Warm);
                    break;
                case Grab.Nest:
                    if (!_egg.CanUse(Care.Rock)) break;
                    _progressOf += MathF.Abs(delta.X) / 1000f;
                    if (_progressOf >= 1f) Do(Care.Rock);
                    break;
                case Grab.Cloud:
                    if (!_rain) break;
                    _rub += MathF.Abs(delta.X);
                    Drip(MathF.Min(40f, MathF.Abs(delta.X) / dt * 0.02f), dt);
                    if (_rub >= 900f) Do(Care.Water);
                    break;
                case Grab.Restart:
                    if (!HoldRestart(dt)) break;
                    _grab = Grab.Used;
                    Restart();
                    break;
            }

            void Do(Care care) {
                Try(care);
                _grab = Grab.Used;
            }
        }

        private void Release(Grab was) {
            switch (was) {
                case Grab.Egg:
                    if (_travel < 60f) Greet(Care.Warm);
                    break;
                case Grab.Nest:
                    if (_travel < 60f) Greet(Care.Rock);
                    break;
                case Grab.Cloud:
                    bool tapped = _travel <= 30f && _grabTime <= 0.5f;
                    if (tapped && _spark) Try(Care.Zap);
                    // It only does the other thing now.
                    else if (tapped) Show(Care.Water);
                    else if (!_rain) Show(Care.Zap);
                    break;
                case Grab.Restart:
                    if (CardIsUp && Near(RestartAt, 110f)) Restart();
                    break;
            }
        }
        private void Drip(float perSecond, float dt) {
            for (int i = 0; i < Times(perSecond, dt); i++) {
                Vector2 from = _cloud.Position + new Vector2(Particles.Range(-70f, 70f), 40f);
                _particles.Add(from, new Vector2(0f, 500f), 0.35f, 4f, Palette.Water, streak: true);
            }
        }
        /// <summary>A tap shows how it works, or says hi when that was done already.</summary>
        private void Greet(Care care) {
            if (_egg.CanUse(care)) {
                Show(care);
                return;
            }
            _form.Velocity = 5f;
            if (_egg.Steps.Count > 0) Voice(_egg.Steps[0], _egg.Steps.Count);
        }

        /// <summary>
        /// When nobody touches anything for a while, whatever can be used takes turns showing how it moves.
        /// </summary>
        private void UpdateAsk(float dt) {
            if (_scripts.Any || _egg.Ending != null || _grab != Grab.None || _picked != null) {
                _asking = null;
                return;
            }
            _askTime += dt / _askLength;
            if (_asking != null) {
                if (_askTime >= 1f) _asking = null;
            } else if (_calm > 5f && _askTime > 1.6f) {
                do _askNext = (Care)(((int)_askNext + 1) % Egg.Length); while (!_egg.CanUse(_askNext));
                Show(_askNext, false);
            }
        }
        private void Show(Care care, bool touched = true) {
            _asking = care;
            _askTime = 0f;
            if (touched) _calm = 0f;
        }
        /// <summary>How far something is into its turn, from 0 to 1.</summary>
        private float Ask(Care care) => _asking == care ? MathHelper.Clamp(_askTime, 0f, 1f) : 0f;
        private float Tug(Care care) {
            float s = MathF.Sin(Ask(care) * MathF.PI);
            return s * s;
        }

        private Grab _grab;
        private Vector2 _oldHand, _from;
        private float _grabTime, _travel, _rub;
        /// <summary>How much of the rubbing or the rocking is done.</summary>
        private float _progressOf;
        private float _tilt, _tiltTo, _tiltSpeed;

        private const float _askLength = 1.6f;
        private Care? _asking;
        private Care _askNext = Care.Rock;
        private float _askTime;
    }
}
