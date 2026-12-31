using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class HouseStage {
        private enum Grab { None, Cat, Cheese, Ghost, Cloud, Clock, Door, Restart, Used }

        private void UpdateHands(float dt) {
            Vector2 delta = Hand - _oldHand;
            _oldHand = Hand;

            if (_press.Pressed()) {
                if (_scripts.Count > 0) _rush = true;
                _grabTime = 0f;
                _travel = 0f;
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
                _rub = 0f;
            }
            if (_grab != Grab.Door) _pull = MathF.Max(0f, _pull - dt * 4f);
            if (_grab != Grab.Clock && !_ringing) _dial *= MathF.Exp(-6f * dt);

            float ease = 1f - MathF.Exp(-22f * dt);
            if (_grab is Grab.Cat or Grab.Cheese or Grab.Ghost) _held = Vector2.Lerp(_held, Hand, ease);
            float shake = Ask(Trick.Rain);
            Vector2 cloud = CloudHome + new Vector2(MathF.Sin(shake * MathF.Tau * 3f) * 80f, MathF.Sin(_time * 1.2f) * 7f);
            if (_grab == Grab.Cloud) cloud = new Vector2(MathHelper.Clamp(Hand.X, CloudHome.X - 300f, CloudHome.X + 300f), CloudHome.Y + (Hand.Y - CloudHome.Y) * 0.2f);
            _cloudAt = Vector2.Lerp(_cloudAt, cloud, 1f - MathF.Exp(-14f * dt));
        }

        private Grab Pick() {
            switch (PressInterface()) {
                case Pressed.Something: return Grab.Used;
                case Pressed.Restart: return Grab.Restart;
            }
            if (_scripts.Count > 0 || _night.Ending != null) return Grab.None;

            if (_shown.CanUse(Trick.Ghost) && Near(P(_ghost.At), 90f)) return Take(Grab.Ghost, _ghost.At);
            if (_shown.CanUse(Trick.Cat) && Near(P(_cat.At + new Vector2(0f, 40f)), 75f)) return Take(Grab.Cat, _cat.At + new Vector2(0f, 70f));
            if (_shown.CanUse(Trick.Cheese) && Near(P(_shelf + new Vector2(0f, 26f)), 80f)) return Take(Grab.Cheese, _shelf);
            if (NearCloud()) return Take(Grab.Cloud, Vector2.Zero);
            if (Near(ClockAt, 95f)) return Take(Grab.Clock, Vector2.Zero);
            if (_shown.CanUse(Trick.Door) && InDoor()) return Take(Grab.Door, Vector2.Zero);
            Poke();
            return Grab.Used;

            Grab Take(Grab grab, Vector2 at) {
                _sounds.Tick();
                _held = P(at);
                return grab;
            }
        }
        private bool NearCloud() {
            Vector2 d = Hand - _cloudAt;
            return MathF.Abs(d.X) < 150f && MathF.Abs(d.Y) < 95f;
        }
        private bool InDoor() {
            Vector2 d = Hand - P(_doorway.X, 105f);
            return MathF.Abs(d.X) < 82f && MathF.Abs(d.Y) < 125f;
        }
        /// <summary>Nobody can be moved by hand, but they notice.</summary>
        private void Poke() {
            foreach (Actor who in new[] { _cook, _grandpa, _kid }) {
                if (!who.Shown || !Near(P(who.At + new Vector2(0f, 75f)), 75f)) continue;
                _poked = who;
                _pokeTime = 0f;
                _sounds.Boing(who == _kid ? 0.5f : who == _cook ? 0.15f : -0.2f);
            }
        }

        private void Hold(Vector2 delta, float dt) {
            switch (_grab) {
                case Grab.Cloud:
                    _rub += MathF.Abs(delta.X);
                    Drip(MathF.Min(40f, MathF.Abs(delta.X) / dt * 0.02f), dt);
                    if (_rub >= 900f) Do(new Prank(Trick.Rain, Room.Attic));
                    break;
                case Grab.Clock:
                    Vector2 now = Hand - ClockAt, before = now - delta;
                    if (now.Length() < 12f || before.Length() < 12f) break;
                    float old = _dial;
                    _dial += MathHelper.WrapAngle(MathF.Atan2(now.Y, now.X) - MathF.Atan2(before.Y, before.X)) / MathF.Tau;
                    if ((int)(old * 8f) != (int)(_dial * 8f)) _sounds.Tick();
                    if (MathF.Abs(_dial) >= 0.95f) Do(new Prank(Trick.Clock, Room.Bedroom));
                    break;
                case Grab.Door:
                    _pull = MathHelper.Clamp(MathF.Abs(Hand.X - _from.X) / 130f, 0f, 1f);
                    if (_pull >= 1f) Do(new Prank(Trick.Door, Room.Parlor));
                    break;
                case Grab.Restart:
                    if (!HoldRestart(dt)) break;
                    _grab = Grab.Used;
                    Restart();
                    break;
            }

            void Do(Prank move) {
                Try(move);
                _grab = Grab.Used;
            }
        }

        private void Release(Grab was) {
            switch (was) {
                case Grab.Cat: Drop(Trick.Cat); break;
                case Grab.Cheese: Drop(Trick.Cheese); break;
                case Grab.Ghost: Drop(Trick.Ghost); break;
                case Grab.Cloud:
                    if (_travel <= 30f && _grabTime <= 0.5f) Try(new Prank(Trick.Lightning, Room.Attic));
                    break;
                case Grab.Clock:
                    if (_travel < 30f) Show(Trick.Clock);
                    break;
                case Grab.Door:
                    if (_travel < 30f) Show(Trick.Door);
                    break;
                case Grab.Restart:
                    if (CardIsUp && Near(RestartAt, 110f)) Restart();
                    break;
            }

            void Drop(Trick trick) {
                if (_travel < 30f) Show(trick);
                else if (RoomAt(Hand) is Room room) Try(new Prank(trick, room));
            }
        }

        private void Drip(float perSecond, float dt) {
            for (int i = 0; i < Times(perSecond, dt); i++) {
                _particles.Add(_cloudAt + new Vector2(Particles.Range(-70, 70), 40), new Vector2(0f, 500f), 0.35f, 4f, Palette.WaterLight, streak: true);
            }
        }

        /// <summary>
        /// When nobody touches anything for a while, whatever can be used takes turns showing how it moves. A tap on
        /// something that needs more than a tap shows it right away.
        /// </summary>
        private void UpdateAsk(float dt) {
            _pokeTime += dt;
            _sinceMove += dt;
            if (_scripts.Count > 0 || _night.Ending != null || _grab != Grab.None || _picked != null) {
                _asking = Trick.None;
                return;
            }
            _askTime += dt / _askLength;
            if (_asking != Trick.None) {
                if (_askTime >= 1f) _asking = Trick.None;
            } else if (_calm > 5f && _askTime > 1.6f) {
                do _askNext = _askNext >= Trick.Door ? Trick.Cat : _askNext + 1; while (_askNext == Trick.Lightning || !_shown.CanUse(_askNext));
                Show(_askNext, false);
            }
            if (_asking == Trick.Rain) Drip(30f, dt);
        }
        private void Show(Trick trick, bool touched = true) {
            _asking = trick;
            _askTime = 0f;
            if (touched) _calm = 0f;
        }
        /// <summary>How far something is into its turn, from 0 to 1.</summary>
        private float Ask(Trick trick) => _asking == trick ? MathHelper.Clamp(_askTime, 0f, 1f) : 0f;
        private float Tug(Trick trick) {
            float s = MathF.Sin(Ask(trick) * MathF.PI);
            return s * s;
        }

        private Vector2 ClockAt => P(_clock.X, _clock.Y + HouseSprites.ClockFace);
        private Vector2 CloudHome => new(Width / 2f, _ground - 1140f);

        private Grab _grab;
        private Vector2 _oldHand, _from, _held, _cloudAt;
        private float _grabTime, _travel, _rub, _pull;

        private Actor _poked;
        private float _pokeTime = 1f;

        private const float _askLength = 1.5f;
        private Trick _asking = Trick.None, _askNext = Trick.None;
        private float _askTime;
    }
}
