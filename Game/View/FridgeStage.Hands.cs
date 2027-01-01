using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class FridgeStage {
        private enum Grab { None, Door, Dial, Bulb, Truck, Bread, Cheese, Sauce, Restart, Used }

        private void UpdateHands(float dt) {
            Vector2 delta = Hand - _oldHand;
            _oldHand = Hand;

            if (_press.Pressed()) {
                if (_scripts.Any) _rush = true;
                _travel = 0f;
                _from = Hand;
                delta = Vector2.Zero;
                _grab = Pick();
                _calm = 0f;
            } else if (_press.Held() && _grab != Grab.None) {
                _travel += delta.Length();
                Hold(dt);
            } else if (_grab != Grab.None) {
                Grab was = _grab;
                _grab = Grab.None;
                _calm = 0f;
                Release(was);
            }

            if (_grab == Grab.None) _restartCharge = MathF.Max(0f, _restartCharge - dt * 3f);
            if (_grab is Grab.Bread or Grab.Cheese or Grab.Sauce) _held = Vector2.Lerp(_held, Hand, 1f - MathF.Exp(-22f * dt));
            if (_scripts.Any) return;

            Vector2 pull = Hand - _from;
            _door.Target = 1f + (_grab == Grab.Door ? MathHelper.Clamp(pull.X / 420f, -0.6f, 0f) : -0.16f * Tug(Chore.Close));
            _dial.Target = (_shown.IsWarm ? 1f : 0f) + (_shown.IsWarm ? -1f : 1f) * (_grab == Grab.Dial ? MathHelper.Clamp(pull.Length() / 220f, 0f, 0.45f) : 0.3f * Tug(Chore.Dial));
            _pull.Target = _end != null ? 0f : _grab == Grab.Truck ? MathHelper.Clamp(pull.X * 0.3f, -26f, 30f) * (_shown.TruckIsFrozen ? 0.15f : 1f) : -24f * Tug(Chore.Drive);
        }

        private Grab Pick() {
            switch (PressInterface()) {
                case Pressed.Something: return Grab.Used;
                case Pressed.Restart: return Grab.Restart;
            }
            if (_scripts.Any || _run.State.End != null) return Grab.None;

            if (_shown.HasCheese && Near(CheeseSpot - new Vector2(0f, 32f), 72f)) return Take(Grab.Cheese, CheeseSpot - new Vector2(0f, 30f));
            if (_shown.HasSauce && Near(SauceSpot - new Vector2(0f, 62f), 84f)) {
                if (!_shown.SauceIsFrozen) return Take(Grab.Sauce, SauceSpot - new Vector2(0f, 60f));
                Poke(Who.Sauce);
                _sounds.Crack();
                return Grab.Used;
            }
            if (Near(_milk.At(_floor) - new Vector2(0f, 60f), 62f)) {
                Poke(Who.Milk);
                _sounds.Splash();
                return Grab.Used;
            }
            if (!_shown.HasRamp && MathF.Abs(Hand.X - 330f) < 225f && MathF.Abs(Hand.Y - _bread.At(_floor).Y) < 52f) return Take(Grab.Bread, _bread.At(_floor));
            if (Near(DialAt, 92f)) return Take(Grab.Dial, Hand);
            if (Near(BulbAt + new Vector2(0f, 50f), 66f)) return Take(Grab.Bulb, Hand);
            if (Hand.X is > FridgeSprites.Front + 10f and < FridgeSprites.Front + FridgeSprites.Door + 30f && Hand.Y > _floor - FridgeSprites.Top && Hand.Y < _floor - 10f) return Take(Grab.Door, Hand);

            if (Near(_penguin.At(_floor) - new Vector2(0f, 75f), 82f)) {
                Poke(Who.Penguin);
                _sounds.Quack();
                return Grab.Used;
            }
            if (Near(_mouse.At(_floor) - new Vector2(0f, 30f), 78f)) {
                Poke(Who.Mouse);
                _sounds.Shriek(0.9f);
                return Grab.Used;
            }
            Vector2 truck = _truck.At(_floor) - new Vector2(0f, 95f);
            if (MathF.Abs(Hand.X - truck.X) < 170f && MathF.Abs(Hand.Y - truck.Y) < 120f) return Take(Grab.Truck, Hand);
            return Grab.Used;

            Grab Take(Grab grab, Vector2 at) {
                _held = at;
                _sounds.Tick();
                return grab;
            }
        }
        /// <summary>They don't move while the light is on, but they can be moved a bit.</summary>
        private void Poke(Who who) {
            _poked = who;
            _pokeTime = 0f;
        }

        private void Hold(float dt) {
            Vector2 pull = Hand - _from;
            switch (_grab) {
                case Grab.Door:
                    if (pull.X < -185f) Do(Chore.Close);
                    break;
                case Grab.Dial:
                    if (pull.Length() > 95f) Do(Chore.Dial);
                    break;
                case Grab.Bulb:
                    if (pull.Length() > 130f) Do(Chore.Bulb);
                    break;
                case Grab.Truck:
                    if (pull.X > 130f) Go();
                    break;
                case Grab.Restart:
                    if (!HoldRestart(dt)) break;
                    _grab = Grab.Used;
                    Restart();
                    break;
            }

            void Do(Chore move) {
                _grab = Grab.Used;
                if (!Try(move)) _sounds.Creak();
            }
        }

        /// <summary>Pull it back or give it a push.</summary>
        private void Go() {
            _grab = Grab.Used;
            if (Try(Chore.Drive)) return;
            Poke(Who.Truck);
            if (_shown.TruckIsFrozen) {
                _sounds.Crack();
                _shake = 3f;
                return;
            }
            // There's nothing in the tank.
            _sounds.Buzz(-0.6f);
            for (int i = 0; i < 6; i++) _particles.Add(_truck.At(_floor) + new Vector2(-140f, -40f), new Vector2(Particles.Range(-60f, 20f), Particles.Range(-90f, -30f)), 0.9f, Particles.Range(8f, 14f), new Color(Palette.Stone, 0.8f), 0f, 1f, 14f);
        }

        private void Release(Grab was) {
            switch (was) {
                case Grab.Door:
                    if (_travel < 40f) Show(Chore.Close);
                    break;
                case Grab.Dial:
                    if (_travel < 40f) Show(Chore.Dial);
                    break;
                case Grab.Bulb:
                    Poke(Who.Bulb);
                    break;
                case Grab.Truck:
                    if (Hand.X - _from.X < -60f) Go();
                    else if (_travel < 40f && _shown.CanUse(Chore.Drive)) Show(Chore.Drive);
                    else if (_travel < 40f) Go();
                    break;
                case Grab.Bread or Grab.Cheese or Grab.Sauce:
                    if (_travel < 30f) Poke(was == Grab.Bread ? Who.Bread : was == Grab.Cheese ? Who.Cheese : Who.Sauce);
                    else if (SpotAt(was) is not Chore move || !Try(move)) _sounds.Tick();
                    break;
                case Grab.Restart:
                    if (CardIsUp && Near(RestartAt, 110f)) Restart();
                    break;
            }
        }

        private static ReadOnlySpan<Chore> Places(Grab grab) => grab switch {
            Grab.Bread => [Chore.BreadToShelf, Chore.BreadToFreezer],
            Grab.Cheese => [Chore.CheeseToMouse, Chore.CheeseToDriver],
            Grab.Sauce => [Chore.SauceToTruck, Chore.SauceToMouse, Chore.SauceToPenguin],
            _ => [],
        };
        /// <summary>The closest thing under the hand that could get what's in it.</summary>
        private Chore? SpotAt(Grab grab) {
            Chore? best = null;
            float closest = 1f;
            foreach (Chore move in Places(grab)) {
                if (!_shown.CanUse(move)) continue;
                var (at, radius) = Target(move);
                float d = Vector2.Distance(Hand, at) / (radius + 30f);
                if (d >= closest) continue;
                closest = d;
                best = move;
            }
            return best;
        }
        private (Vector2 At, float Radius) Target(Chore move) => move switch {
            Chore.BreadToShelf => (new Vector2(575f, _floor - 190f), 120f),
            Chore.BreadToFreezer => (new Vector2(330f, _floor - FridgeSprites.Freezer - 95f), 105f),
            Chore.CheeseToMouse or Chore.SauceToMouse => (_mouse.At(_floor) - new Vector2(0f, 34f), 70f),
            Chore.SauceToPenguin => (_penguin.At(_floor) - new Vector2(0f, 82f), 84f),
            Chore.CheeseToDriver => (_truck.At(_floor) + new Vector2(88f, -136f), 74f),
            _ => (_truck.At(_floor) + new Vector2(-50f, -104f), 92f),
        };

        /// <summary>When nobody touches anything for a while, whatever can be used takes turns showing how it moves.</summary>
        private void UpdateAsk(float dt) {
            _pokeTime += dt;
            _sinceMove += dt;
            if (_scripts.Any || _run.State.End != null || _grab != Grab.None || _picked != null) {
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
        private void Show(Chore move, bool touched = true) {
            _asking = move;
            _askTime = 0f;
            if (touched) _calm = 0f;
        }
        /// <summary>How far something is into its turn, from 0 to 1.</summary>
        private float Ask(Chore move) => _asking == move ? MathHelper.Clamp(_askTime, 0f, 1f) : 0f;
        private float Tug(Chore move) {
            float s = MathF.Sin(Ask(move) * MathF.PI);
            return s * s;
        }

        // The bulb isn't in here. That one is for people who can't leave things alone.
        private static readonly Chore[] _hints = [Chore.Close, Chore.Dial, Chore.BreadToShelf, Chore.CheeseToMouse, Chore.SauceToTruck, Chore.Drive];

        private Grab _grab;
        private Vector2 _oldHand, _from, _held;
        private float _travel;

        private enum Who { Nobody, Penguin, Mouse, Milk, Truck, Sauce, Cheese, Bread, Bulb }
        private Who _poked;
        private float _pokeTime = 1f;

        private const float _askLength = 1.5f;
        private Chore? _asking;
        private int _askNext = -1;
        private float _askTime;
    }
}
