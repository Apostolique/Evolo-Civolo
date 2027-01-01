using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class BottleStage {
        private enum Grab { None, Bottle, Twist, Cap, Tablet, Restart, Used }

        private void UpdateHands(float dt) {
            Vector2 delta = Hand - _oldHand;
            _oldHand = Hand;

            if (_press.Pressed()) {
                if (_scripts.Any) _rush = true;
                _travel = 0f;
                _rub = 0f;
                _from = Hand;
                delta = Vector2.Zero;
                _grab = Pick();
                _calm = 0f;
            } else if (_press.Held() && _grab != Grab.None) {
                _travel += delta.Length();
                Hold(delta, dt);
            } else if (_grab != Grab.None) {
                Grab was = _grab;
                _grab = Grab.None;
                _calm = 0f;
                Release(was);
            }

            if (_grab == Grab.None) _restartCharge = MathF.Max(0f, _restartCharge - dt * 3f);
            if (_grab is Grab.Cap or Grab.Tablet) _held = Vector2.Lerp(_held, Hand, 1f - MathF.Exp(-22f * dt));
            if (_scripts.Any) return;

            if (_end == null) {
                var (at, angle) = Pose(_shown.IsHeld);
                Vector2 pull = _grab == Grab.Bottle ? Hand - _from : Vector2.Zero;
                float lean = MathF.Sin(Ask(Fiddle.TipLeft) * MathF.Tau) * -70f, bounce = MathF.Sin(Ask(Fiddle.Shake) * MathF.Tau * 3f) * 30f;
                _x.Target = at.X + MathHelper.Clamp(pull.X, -200f, 200f) * 0.3f + lean * 0.3f;
                _y.Target = at.Y + MathHelper.Clamp(pull.Y, -110f, 24f) - MathF.Abs(pull.X) * 0.1f + bounce - MathF.Abs(bounce);
                _angle.Target = angle + MathHelper.Clamp((pull.X + lean) / 300f, -0.65f, 0.65f);
            }
            _capTurn.Target = _grab == Grab.Twist ? (Hand.X - _from.X) / 60f : MathF.Sin(Ask(Fiddle.Twist) * MathF.Tau) * 1.1f;
        }

        private Grab Pick() {
            switch (PressInterface()) {
                case Pressed.Something: return Grab.Used;
                case Pressed.Restart: return Grab.Restart;
            }
            if (_scripts.Any || _run.Ending != null) return Grab.None;

            Frame b = Body;
            if (_shown.Tablet && Near(TabletSpot, 62f)) {
                _held = TabletSpot;
                return Take(Grab.Tablet);
            }
            if (_shown.IsOpen) {
                if (Near(CapSpot - new Vector2(0f, 24f), 64f)) {
                    _held = CapSpot;
                    return Take(Grab.Cap);
                }
            } else if (Near(b.At(0f, BottleSprites.Mouth + 30f), 82f)) {
                return Take(Grab.Twist);
            }
            // The snail is on the bottle most of the time, so it can't get in the way of it.
            var (x, y) = (Hand.X - _x.Value, Hand.Y - _y.Value);
            if (MathF.Abs(x) < 150f && MathF.Abs(y) < 330f) return Take(Grab.Bottle);
            Poke();
            return Grab.Used;

            Grab Take(Grab grab) {
                _sounds.Tick();
                return grab;
            }
        }
        /// <summary>Nobody else can be moved by hand, but they notice.</summary>
        private bool Poke() {
            Who who;
            if (Near(SnailPose.At - new Vector2(0f, 30f), 66f)) {
                who = Who.Snail;
                _sounds.Pop(0.6f);
            } else if (Near(FlowerHead, 95f) || Near(new Vector2(FlowerX, _table - 60f), 90f)) {
                who = Who.Flower;
                _sounds.Boing(0.4f);
            } else if (Near(new Vector2(CatX, _table - 60f), 150f)) {
                who = Who.Cat;
                _sounds.Meow(-0.3f);
            } else if (Near(MoonAt, 100f)) {
                who = Who.Moon;
                _sounds.Shine();
            } else {
                return false;
            }
            _poked = who;
            _pokeTime = 0f;
            return true;
        }

        private void Hold(Vector2 delta, float dt) {
            switch (_grab) {
                case Grab.Bottle:
                    float way = Hand.X - _from.X;
                    _rub += MathF.Abs(delta.Y) - MathF.Abs(delta.X) * 0.5f;
                    if (MathF.Abs(way) > 190f) Do(way < 0f ? Fiddle.TipLeft : Fiddle.TipRight);
                    else if (_rub >= 700f) Do(Fiddle.Shake);
                    break;
                case Grab.Twist:
                    if (MathF.Abs(Hand.X - _from.X) >= 115f) Do(Fiddle.Twist);
                    break;
                case Grab.Restart:
                    if (!HoldRestart(dt)) break;
                    _grab = Grab.Used;
                    Restart();
                    break;
            }

            void Do(Fiddle move) {
                if (!Try(move)) _sounds.Creak();
                _grab = Grab.Used;
            }
        }

        private void Release(Grab was) {
            switch (was) {
                case Grab.Bottle:
                    if (_travel >= 50f || Near(SnailPose.At, 60f) && Poke()) break;
                    _sounds.Pop(-0.6f);
                    _jolt = 0.5f;
                    Show(_lastShown == Fiddle.Shake ? Fiddle.TipLeft : Fiddle.Shake);
                    break;
                case Grab.Twist:
                    if (_travel < 50f) Show(Fiddle.Twist);
                    break;
                case Grab.Cap:
                    if (_travel < 30f) Show(Fiddle.Twist);
                    else if (!Near(Body.At(0f, BottleSprites.Mouth), 130f) || !Try(Fiddle.Twist)) _sounds.Tick();
                    break;
                case Grab.Tablet:
                    if (_travel < 30f && _shown.CanUse(Fiddle.DropIn)) Show(Fiddle.DropIn);
                    else if (SpotAt() is not Fiddle move || !Try(move)) _sounds.Tick();
                    break;
                case Grab.Restart:
                    if (CardIsUp && Near(RestartAt, 110f)) Restart();
                    break;
            }
        }

        /// <summary>The closest thing under the hand that could get the tablet.</summary>
        private Fiddle? SpotAt() {
            Fiddle? best = null;
            float closest = 1f;
            foreach (Fiddle move in _feeds) {
                if (!_shown.CanUse(move)) continue;
                var (at, radius) = Target(move);
                float d = Vector2.Distance(Hand, at) / (radius + 25f);
                if (d >= closest) continue;
                closest = d;
                best = move;
            }
            return best;
        }
        private (Vector2 At, float Radius) Target(Fiddle move) {
            switch (move) {
                case Fiddle.DropIn: return (Body.At(0f, BottleSprites.Mouth + 10f), 74f);
                case Fiddle.FeedFlower: return (FlowerHead, 88f);
                default:
                    var (at, rotation, _, _) = SnailPose;
                    return (at + new Vector2(MathF.Sin(rotation), -MathF.Cos(rotation)) * 38f, 64f);
            }
        }

        /// <summary>
        /// When nobody touches anything for a while, whatever can be used takes turns showing how it moves. A tap on
        /// something that needs more than a tap shows it right away.
        /// </summary>
        private void UpdateAsk(float dt) {
            _pokeTime += dt;
            _sinceMove += dt;
            if (_scripts.Any || _run.Ending != null || _grab != Grab.None || _picked != null) {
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
        private void Show(Fiddle move, bool touched = true) {
            _asking = _lastShown = move;
            _askTime = 0f;
            if (touched) _calm = 0f;
        }
        /// <summary>How far something is into its turn, from 0 to 1.</summary>
        private float Ask(Fiddle move) => _asking == move ? MathHelper.Clamp(_askTime, 0f, 1f) : 0f;

        private static readonly Fiddle[] _feeds = [Fiddle.DropIn, Fiddle.FeedSnail, Fiddle.FeedFlower];
        private static readonly Fiddle[] _hints = [Fiddle.Twist, Fiddle.TipLeft, Fiddle.Shake, Fiddle.DropIn];

        private Grab _grab;
        private Vector2 _oldHand, _from, _held;
        private float _travel, _rub;

        private enum Who { Snail, Flower, Cat, Moon }
        private Who _poked;
        private float _pokeTime = 1f;

        private const float _askLength = 1.5f;
        private Fiddle? _asking;
        private Fiddle _lastShown;
        private int _askNext = -1;
        private float _askTime;
    }
}
