using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class FlightStage {
        private const float _others = Scripts.Others;

        private void UpdateScripts(float dt) {
            foreach (Actor who in (ReadOnlySpan<Actor>)[_captain, _cart, _kid, _drop]) who.Update(dt);
            _scripts.Update(dt);
            if (!_scripts.Any) _rush = false;
        }

        /// <summary>What the player did, then what the kid makes of it.</summary>
        private IEnumerable<float> Play(Stunt move, Flight was, Flight hit, Flight next) {
            foreach (float wait in Act(move, was, hit)) yield return wait;
            yield return _others;
            Show(hit);

            if (hit.End == null) {
                _sounds.Chime(_trip.Moves.Count - 1);
                foreach (float wait in Wander(hit, next)) yield return wait;
                yield return _others;
                Show(next);
            }

            if (next.End is not FlightEnding ending) yield break;
            yield return ending == FlightEnding.SmoothLanding ? 2.4f : 1.2f;
            Announce(ending);
        }
        private void Show(Flight flight) {
            _shown = flight;
            Settle();
        }

        private IEnumerable<float> Act(Stunt move, Flight was, Flight hit) => move switch {
            Stunt.NoseDown => Tips(was, hit, 1f),
            Stunt.NoseUp => Tips(was, hit, -1f),
            Stunt.Shake => Shakes(was, hit),
            Stunt.Sign => Dings(hit),
            Stunt.Exit => Opens(was, hit),
            Stunt.FeedGiraffe => GiraffeEats(),
            Stunt.FeedCaptain => CaptainRelaxes(hit),
            Stunt.FeedKid => KidThrowsIt(hit),
            _ => GooseTellsEveryone(hit),
        };

        private IEnumerable<float> Tips(Flight was, Flight hit, float way) {
            _lean = 0.25f * way;
            _sounds.Whoosh();
            yield return 0.22f;

            float roll = 0f;
            if (was.HasCart && hit.Cart != was.Cart) roll = _cart.Go(620f, Spot(PlaceX(hit.Cart)));
            else if (was.HasCart) _rattle = 1f;
            // The door is a stop of its own.
            float to = PlaceX(Math.Min(hit.Captain, Flight.Front));
            if (_captain.At.X != to) roll = MathF.Max(roll, _captain.Go(620f, Spot(to)));
            if (roll > 0f) {
                _sounds.Creak();
                yield return roll;
                _sounds.Thud(0.3f);
                _shake = 6f;
                if (!was.GiraffeIsFed && way > 0f) {
                    _bonk = 1f;
                    _sounds.Boing(0.2f);
                }
            } else {
                _sounds.Creak();
                yield return 0.25f;
            }

            if (!was.CaptainIsAwake && hit.CaptainIsAwake) {
                foreach (float wait in Serves()) yield return wait;
            }
            if (hit.Won) {
                foreach (float wait in Lands()) yield return wait;
                yield break;
            }

            _altitude.Target = hit.Altitude;
            if (hit.End == FlightEnding.Submarine) {
                _lean = 0.2f;
                yield return 0.45f;
                _sounds.Splash();
                _shake = 14f;
                for (int i = 0; i < 40; i++) _particles.Add(new Vector2(Particles.Range(140f, 940f), Sea), new Vector2(Particles.Range(-260f, 260f), Particles.Range(-820f, -240f)), 1.1f, Particles.Range(7f, 16f), Palette.WaterLight, 1200f);
                _lean = 0f;
                yield return 1.1f;
                _sounds.Lurk();
                yield return 0.6f;
                yield break;
            }
            if (hit.End == FlightEnding.SeventhHeaven) {
                yield return 0.7f;
                _lean = 0f;
                _cloud.Target = 1f;
                yield return 0.5f;
                _sounds.Pop(-0.6f);
                _sounds.Shine();
                yield return 0.7f;
                yield break;
            }
            yield return 0.2f;
            _lean = 0f;
            yield return 0.4f;
        }
        private IEnumerable<float> Serves() {
            for (int i = 0; i < 3; i++) {
                _sounds.Pop(0.2f * i - 0.2f);
                _particles.Burst(In(_captain.At.X + 34f, 40f), 3, 90f, 0.6f, 9f, new Color(Palette.Cream, 0.7f), -160f, 8f);
                yield return 0.16f;
            }
            _shown = _shown with { CaptainIsAwake = true };
            _poked = _captain;
            _pokeTime = 0f;
            _sounds.Tada();
            _particles.Burst(In(_captain.At.X, 90f), 16, 380f, 0.6f, 8f, Palette.LavaHot);
            yield return 0.7f;
        }
        private IEnumerable<float> Lands() {
            _door.Target = 1f;
            _sounds.Beep();
            yield return 0.25f;
            yield return _captain.Go(420f, Spot(CaptainX(Flight.Cockpit)));
            _door.Target = 0f;
            _lean = 0f;
            _sounds.Tada();
            yield return 0.7f;
            _lean = 0.07f;
            _runway.Target = 1f;
            _sounds.Whoosh();
            yield return 1.15f;
            _lean = 0f;
            _shake = 9f;
            _sounds.Thud();
            foreach (float x in (ReadOnlySpan<float>)[-250f, 270f]) _particles.Burst(In(x, -340f), 12, 260f, 0.8f, 16f, new Color(Palette.Cream, 0.7f), -60f, 20f);
            yield return 0.35f;
            _neck.Target = 1f;
            _sounds.Won();
        }

        private IEnumerable<float> Shakes(Flight was, Flight hit) {
            _shake = 26f;
            _rattle = 1f;
            _sounds.Thud(-0.2f);
            yield return 0.18f;
            if (!was.BinIsOpen) {
                _bin.Target = 1f;
                _sounds.Pop();
                yield return 0.12f;
                _shown = _shown with { BinIsOpen = true, Salad = true };
                _particles.Burst(In(_saladAt.X, _saladAt.Y), 10, 190f, 0.6f, 7f, Palette.Leaf, 500f);
                yield return 0.45f;
                yield break;
            }

            _shown = _shown with { Salad = hit.Salad };
            if (hit.End == FlightEnding.Convertible) {
                _neck.Target = 2f;
                yield return 0.12f;
                _hole.Target = 1f;
                _shake = 22f;
                _sounds.Boom();
                _particles.Burst(In(FlightSprites.HatchX, 220f), 24, 620f, 1f, 13f, Palette.Cream, 900f);
                yield return 0.9f;
                _end = FlightEnding.Convertible;
                _sounds.Shine();
                yield return 0.3f;
                yield break;
            }
            _sounds.Boing(-0.6f);
            yield return 0.35f;
            _neck.Target = 1f;
            _end = FlightEnding.AirSick;
            yield return 0.5f;
            for (float t = 0f; t < 1f; t += 0.05f) {
                _bulge = t;
                if (t is > 0.4f and < 0.46f) _sounds.Boing(-0.2f);
                yield return 0.05f;
            }
            _bulge = -1f;
            _sounds.Ribbit(-0.7f);
            _bonk = 1f;
            _particles.Burst(In(HeadAt.X + 44f, HeadAt.Y - 24f), 14, 240f, 0.8f, 9f, Palette.Hex(0xC8D65A), 700f);
            yield return 0.5f;
        }

        private IEnumerable<float> Dings(Flight hit) {
            _light.Target = hit.Unbuckled ? 0f : 1f;
            _sounds.Ding();
            _shown = _shown with { Unbuckled = hit.Unbuckled };
            yield return 0.35f;
        }

        private IEnumerable<float> Opens(Flight was, Flight hit) {
            _exit.Target = 1f;
            _sounds.Whoosh();
            _shake = 12f;
            yield return 0.28f;

            _rattle = 1f;
            _sounds.Creak();
            yield return 0.25f;
            if (hit.HasCart) {
                // It would go if it could.
                yield return 0.35f;
                _sounds.Creak();
            } else {
                yield return _cart.Go(500f, Spot(FlightSprites.DoorX));
                _cart.Shown = false;
                _shown = _shown with { Cart = Flight.Gone };
                _sounds.Whoosh();
                if (hit.End != FlightEnding.NoRefills) _scripts.Run(CartFalls());
            }

            switch (hit.End) {
                case FlightEnding.FreshAir:
                    yield return 0.25f;
                    _look.Target = 1f;
                    yield return 0.6f;
                    _end = FlightEnding.FreshAir;
                    _sounds.Shine();
                    yield return 0.5f;
                    break;
                case FlightEnding.FreeFall:
                    if (hit.Unbuckled) {
                        _seated = false;
                        yield return _kid.Go(760f, Spot(FlightSprites.DoorX));
                        _kid.Shown = false;
                        _sounds.Shriek(0.5f);
                    }
                    if (hit.Captain >= 2) {
                        yield return _captain.Go(700f, Spot(FlightSprites.DoorX));
                        _captain.Shown = false;
                        _sounds.Shriek(-0.4f);
                    }
                    yield return 0.35f;
                    _shown = _shown with { End = FlightEnding.FreeFall };
                    _chute.Target = 1f;
                    _sounds.Pop(-0.5f);
                    yield return 0.8f;
                    break;
                case FlightEnding.NoRefills:
                    _exit.Target = 0f;
                    yield return 0.35f;
                    _end = FlightEnding.NoRefills;
                    _chute.Target = 1f;
                    _sounds.Pop(-0.5f);
                    yield return 0.7f;
                    break;
                default:
                    _exit.Target = 0f;
                    _sounds.Thud(0.2f);
                    yield return 0.25f;
                    break;
            }
        }
        private IEnumerable<float> CartFalls() {
            _drop.Put(In(150f, -230f), true);
            yield return _drop.Go(760f, new Vector2(620f, Sea + 30f));
            _drop.Shown = false;
            _sounds.Splash();
            for (int i = 0; i < 18; i++) _particles.Add(new Vector2(620f + Particles.Range(-30f, 30f), Sea), new Vector2(Particles.Range(-190f, 190f), Particles.Range(-560f, -180f)), 0.9f, Particles.Range(5f, 11f), Palette.WaterLight, 1100f);
            yield return 0.3f;
        }

        private IEnumerable<float> GiraffeEats() {
            _shown = _shown with { Salad = false };
            for (int i = 0; i < 4; i++) {
                _sounds.Pop(-0.4f + 0.12f * i);
                _bonk = 0.6f;
                _particles.Burst(In(HeadAt.X + 40f, HeadAt.Y - 10f), 5, 150f, 0.5f, 6f, i % 2 == 0 ? Palette.Leaf : Palette.Red, 500f);
                yield return 0.17f;
            }
            Love(HeadAt + new Vector2(20f, 50f));
            yield return 0.5f;
            _neck.Target = 0f;
            yield return 0.4f;
            _sounds.Thud(0.2f);
            _shown = _shown with { GiraffeIsFed = true };
            yield return 0.3f;
        }
        private IEnumerable<float> CaptainRelaxes(Flight hit) {
            _shown = hit;
            _end = hit.End;
            _sounds.Pop();
            _particles.Burst(In(_captain.At.X + 10f, 70f), 10, 170f, 0.6f, 7f, Palette.Leaf, 400f);
            yield return 0.45f;
            _sounds.Shine();
            yield return 0.9f;
        }
        private IEnumerable<float> KidThrowsIt(Flight hit) {
            _shown = _shown with { Salad = false };
            _poked = _kid;
            _pokeTime = 0f;
            _sounds.Shriek(0.6f);
            yield return 0.4f;
            _end = hit.End;
            for (int i = 0; i < _mess.Length; i++) {
                _splats = i + 1;
                var (x, y, size, color) = _mess[i];
                _particles.Burst(In(x, y), 8, 300f, 0.5f, 8f, Palette.Hex(color), 700f);
                _sounds.Splash();
                _shake = 6f;
                if (i == 2) _bonk = 1f;
                yield return 0.19f;
            }
            yield return 0.4f;
        }
        private IEnumerable<float> GooseTellsEveryone(Flight hit) {
            _shown = _shown with { Salad = false };
            _end = hit.End;
            for (int i = 0; i < 3; i++) {
                _sounds.Quack();
                _gooseTime = 0f;
                yield return 0.24f;
            }
            _flock.Target = 1f;
            for (int i = 0; i < 6; i++) {
                _sounds.Quack();
                yield return 0.2f;
            }
        }

        /// <summary>With the sign off, the kid goes a bit further after every move.</summary>
        private IEnumerable<float> Wander(Flight was, Flight next) {
            _shown = was with { Time = next.Time };
            if (next.Kid == 0 && !_seated) {
                yield return _kid.Go(420f, Spot(KidX(0)));
                _seated = true;
                _sounds.Tick();
                yield return 0.1f;
            } else if (next.Kid > 0) {
                _seated = false;
                if (next.CartIsLoose && !was.CartIsLoose) {
                    foreach (float wait in BreaksTheLock()) yield return wait;
                }
                if (next.End == FlightEnding.DoubleEspresso) {
                    yield return _kid.Go(340f, Spot(_cart.At.X - 82f));
                    for (int i = 0; i < 4; i++) {
                        _sounds.Pop(-0.3f + 0.25f * i);
                        _poked = _kid;
                        _pokeTime = 0f;
                        yield return 0.15f;
                    }
                    _wired = true;
                    _sounds.Shriek(0.8f);
                    yield return 0.8f;
                } else if (next.End == FlightEnding.UnaccompaniedMinor) {
                    _door.Target = 1f;
                    _sounds.Beep();
                    yield return 0.15f;
                    yield return _kid.Go(340f, Spot(KidX(Flight.Cockpit)));
                    _door.Target = 0f;
                    _end = next.End;
                    _sounds.Tada();
                    yield return 0.4f;
                    _looping = true;
                    _sounds.Whoosh();
                    yield return 1f;
                } else if (_kid.At.X != KidX(next.Kid)) {
                    yield return _kid.Go(340f, Spot(KidX(next.Kid)));
                    if (!was.GiraffeIsFed) Love(HeadAt + new Vector2(-30f, 40f));
                    yield return 0.15f;
                }
            }
            if (next.End != FlightEnding.RoundTrip) yield break;
            _end = next.End;
            _airport = 0f;
            _sounds.Whoosh();
            yield return 1.6f;
            _sounds.Lurk();
            yield return 0.4f;
        }

        private IEnumerable<float> BreaksTheLock() {
            yield return _kid.Go(440f, Spot(_cart.At.X - 84f));
            for (int i = 0; i < 3; i++) {
                _poked = _kid;
                _pokeTime = 0f;
                _rattle = 1f;
                _sounds.Creak();
                yield return 0.24f;
            }
            _shown = _shown with { CartIsLoose = true };
            _sounds.Crack();
            _sounds.Pop(0.3f);
            _shake = 8f;
            _particles.Burst(In(_cart.At.X - 40f, FlightSprites.Floor + 26f), 14, 300f, 0.7f, 8f, Palette.LavaHot, 700f);
            _lockAt = new Vector2(_cart.At.X - 44f, FlightSprites.Floor + 20f);
            _lockTime = 0f;
            _rattle = 1f;
            yield return 0.45f;
            _sounds.Shriek(0.7f);
        }

        private void Love(Vector2 inside) {
            _heartTime = 0f;
            _heartAt = inside;
        }
        private static Vector2 Spot(float x) => new(x, FlightSprites.Floor);
        private Vector2 In(float x, float y) => Body.At(x, y);

        private readonly Scripts _scripts = new();
        private bool _rush;
        private float _airport;
        /// <summary>Where the broken lock flies off from, and since when.</summary>
        private Vector2 _lockAt;
        private float _lockTime = 9f;
    }
}
