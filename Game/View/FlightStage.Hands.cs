using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class FlightStage {
        private enum Grab { None, Tip, Shake, Sign, Exit, Salad, Restart, Used }

        private void UpdateHands(float dt) {
            Vector2 delta = Hand - _oldHand;
            _oldHand = Hand;

            if (_press.Pressed()) {
                if (_scripts.Any) _rush = true;
                _grabTime = 0f;
                _travel = 0f;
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

            if (_grab == Grab.None) _restartCharge = MathF.Max(0f, _restartCharge - dt * 3f);
            if (_grab != Grab.Exit) _pull = MathF.Max(Tug(Stunt.Exit) * 0.7f, _pull - dt * 6f);
            _tip.Target = _grab == Grab.Tip ? TipOfHand : _lean + 0.12f * MathF.Sin(Ask(Stunt.NoseDown) * MathF.Tau);
            _bob.Target = _grab == Grab.Shake ? MathHelper.Clamp(Hand.Y - _from.Y, -70f, 70f) : Ask(Stunt.Shake) > 0f ? MathF.Sin(Ask(Stunt.Shake) * MathF.Tau * 3f) * 34f : 0f;
            if (_grab == Grab.Salad) _held = Vector2.Lerp(_held, Hand, 1f - MathF.Exp(-22f * dt));
        }
        /// <summary>The tail goes the other way.</summary>
        private float TipOfHand => MathHelper.Clamp((Hand.Y - _from.Y) * _side / 480f, -0.27f, 0.27f);

        private Grab Pick() {
            switch (PressInterface()) {
                case Pressed.Something: return Grab.Used;
                case Pressed.Restart: return Grab.Restart;
            }
            if (_scripts.Any || _trip.Ending != null) return Grab.None;

            Vector2 at = HandInside;
            if (_shown.Salad && Vector2.Distance(at, _saladAt) < 58f) {
                _held = Body.At(_saladAt.X, _saladAt.Y);
                return Take(Grab.Salad);
            }
            if (Vector2.Distance(at, _signAt) < 56f) return Take(Grab.Sign);
            if (_shown.CanUse(Stunt.Exit) && Vector2.Distance(at, new Vector2(FlightSprites.DoorX, 92f)) < 62f) return Take(Grab.Exit);
            if (Near(GooseAt, 85f)) {
                _sounds.Quack();
                _gooseTime = 0f;
                return Grab.Used;
            }
            if (MathF.Abs(at.X) > 640f || at.Y is < -350f or > 390f || at.Y > 240f && at.X > -280f) return Grab.Used;
            if (at.X is > 300f or < -400f) {
                _side = at.X > 0f ? 1f : -1f;
                return Take(Grab.Tip);
            }
            return Take(Grab.Shake);

            Grab Take(Grab grab) {
                _sounds.Tick();
                return grab;
            }
        }
        /// <summary>Nobody can be moved by hand, but they notice.</summary>
        private bool Poke() {
            Vector2 at = HandInside;
            if (_neck.Value > 0.5f && Vector2.Distance(at, HeadAt) < 60f) {
                _bonk = 1f;
                _sounds.Pop(-0.5f);
            } else if (MathF.Abs(at.X - _captain.At.X) < 50f && at.Y is > -62f and < 120f) {
                Notice(_captain);
                _sounds.Boing(_shown.CaptainIsAwake ? 0.3f : -0.4f);
            } else if (MathF.Abs(at.X - _kid.At.X) < 45f && at.Y is > -62f and < 90f) {
                Notice(_kid);
                _sounds.Pop(0.5f);
            } else {
                return false;
            }
            return true;

            void Notice(Actor who) {
                _poked = who;
                _pokeTime = 0f;
            }
        }

        private void Hold(Vector2 delta, float dt) {
            switch (_grab) {
                case Grab.Tip:
                    if (MathF.Abs(Hand.Y - _from.Y) > 150f) Do((Hand.Y - _from.Y) * _side > 0f ? Stunt.NoseDown : Stunt.NoseUp);
                    break;
                case Grab.Shake:
                    _rub += MathF.Abs(delta.Y);
                    if (_rub >= 800f) Do(Stunt.Shake);
                    break;
                case Grab.Exit:
                    _pull = MathHelper.Clamp((Hand.Y - _from.Y) / 100f, 0f, 1f);
                    if (_pull >= 1f) Do(Stunt.Exit);
                    break;
                case Grab.Restart:
                    if (!HoldRestart(dt)) break;
                    _grab = Grab.Used;
                    Restart();
                    break;
            }

            void Do(Stunt move) {
                Try(move);
                _grab = Grab.Used;
            }
        }

        private void Release(Grab was) {
            switch (was) {
                case Grab.Tip:
                    if (_travel < 50f) Show(Stunt.NoseDown);
                    break;
                case Grab.Shake:
                    if (_travel < 50f && !Poke()) Show(Stunt.Shake);
                    break;
                case Grab.Sign:
                    if (_travel < 60f) Try(Stunt.Sign);
                    break;
                case Grab.Exit:
                    if (_travel < 50f) Show(Stunt.Exit);
                    break;
                case Grab.Salad:
                    if (_travel < 30f) Show(Stunt.FeedGiraffe);
                    else if (SpotAt() is Stunt move && Try(move)) return;
                    else _sounds.Tick();
                    break;
                case Grab.Restart:
                    if (CardIsUp && Near(RestartAt, 110f)) Restart();
                    break;
            }
        }

        /// <summary>The closest one under the hand who could get the salad.</summary>
        private Stunt? SpotAt() {
            Stunt? best = null;
            float closest = 1f;
            foreach (Stunt move in _feeds) {
                var (at, radius) = Target(move);
                float d = Vector2.Distance(Hand, at) / (radius + 25f);
                if (d >= closest) continue;
                closest = d;
                best = move;
            }
            return best;
        }
        private (Vector2 At, float Radius) Target(Stunt move) => move switch {
            Stunt.FeedGiraffe => (Body.At(HeadAt.X + 14f, HeadAt.Y), 64f),
            Stunt.FeedCaptain => (Body.At(_captain.At.X + 4f, 44f), 72f),
            Stunt.FeedKid => (Body.At(_kid.At.X, _seated ? 22f : 8f), 56f),
            _ => (GooseAt + new Vector2(10f, 0f), 80f),
        };

        /// <summary>
        /// When nobody touches anything for a while, whatever can be used takes turns showing how it moves. A tap on
        /// something that needs more than a tap shows it right away.
        /// </summary>
        private void UpdateAsk(float dt) {
            _pokeTime += dt;
            _gooseTime += dt;
            _sinceMove += dt;
            if (_scripts.Any || _trip.Ending != null || _grab != Grab.None || _picked != null) {
                _asking = null;
                return;
            }
            _askTime += dt / _askLength;
            if (_asking != null) {
                if (_askTime >= 1f) _asking = null;
            } else if (_calm > 5f && _askTime > 1.6f) {
                do _askNext = (_askNext + 1) % _hints.Length; while (!_shown.CanUse(_hints[_askNext]));
                Show(_hints[_askNext], false);
            }
        }
        private void Show(Stunt move, bool touched = true) {
            _asking = move;
            _askTime = 0f;
            if (touched) _calm = 0f;
        }
        /// <summary>How far something is into its turn, from 0 to 1.</summary>
        private float Ask(Stunt move) => _asking == move ? MathHelper.Clamp(_askTime, 0f, 1f) : 0f;
        private float Tug(Stunt move) {
            float s = MathF.Sin(Ask(move) * MathF.PI);
            return s * s;
        }

        private static readonly Vector2 _signAt = new(-168f, 150f), _binAt = new(-56f, 150f), _saladAt = new(-56f, 146f);
        private static readonly Stunt[] _feeds = [Stunt.FeedGiraffe, Stunt.FeedCaptain, Stunt.FeedKid, Stunt.FeedGoose];
        private static readonly Stunt[] _hints = [Stunt.NoseDown, Stunt.Shake, Stunt.Sign, Stunt.Exit, Stunt.FeedGiraffe];

        private Grab _grab;
        private Vector2 _oldHand, _from, _held;
        private float _grabTime, _travel, _rub, _pull;
        /// <summary>1 when the nose is in the hand, and -1 for the tail.</summary>
        private float _side;

        private Actor _poked;
        private float _pokeTime = 1f, _gooseTime = 1f;

        private const float _askLength = 1.5f;
        private Stunt? _asking;
        private int _askNext = -1;
        private float _askTime;
    }
}
