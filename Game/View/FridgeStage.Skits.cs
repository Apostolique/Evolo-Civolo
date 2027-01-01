using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class FridgeStage {
        private const float _frame = 1f / 60f;

        private IEnumerable<float> Play(Chore move, Fridge was, Fridge next) {
            foreach (float wait in Act(move, was, next)) yield return wait;
            _shown = next;
            Settle();
            if (next.End is not FridgeEnding ending) {
                _sounds.Chime(_run.Moves.Count - 1);
                yield break;
            }
            yield return ending == FridgeEnding.SpecialDelivery ? 1.6f : 1.3f;
            Announce(ending);
        }

        private IEnumerable<float> Act(Chore move, Fridge was, Fridge next) => move switch {
            Chore.Dial => Turns(next),
            Chore.Close => Sleeps(was, next),
            Chore.Bulb => LightGoesOut(next),
            Chore.Drive => Drives(next),
            Chore.BreadToShelf => BreadGoesDown(next),
            Chore.BreadToFreezer => PenguinTakesIt(next),
            Chore.CheeseToMouse => MouseEats(next),
            Chore.CheeseToDriver => DriverEats(next),
            Chore.SauceToTruck => FillsUp(next),
            Chore.SauceToMouse => MouseCatchesFire(next),
            _ => PenguinMelts(next),
        };

        private IEnumerable<float> Turns(Fridge next) {
            _dial.Target = _warm.Target = next.IsWarm ? 1f : 0f;
            _sounds.Tick();
            yield return 0.1f;
            _sounds.Tick();
            yield return 0.15f;
            if (next.IsWarm) _sounds.Sizzle();
            else _sounds.Shine();
            yield return 0.3f;
        }

        /// <summary>The light goes out, and everyone comes to life.</summary>
        private IEnumerable<float> Sleeps(Fridge was, Fridge next) {
            _sounds.Creak();
            _door.Target = 0f;
            yield return 0.34f;
            _sounds.Thud(-0.2f);
            _shake = 7f;
            _dark.Target = 1f;
            yield return 0.5f;
            _sounds.Shriek(0.9f);
            yield return 0.35f;

            if (was.IsWarm) {
                _sounds.Sizzle();
                _truckIce.Target = _sauceIce.Target = _hard.Target = 0f;
                for (int i = 0; i < 16; i++) {
                    if (_truckIce.Value > 0.1f) _particles.Add(new Vector2(Particles.Range(90f, 400f), _floor - FridgeSprites.Shelf - 10f), new Vector2(Particles.Range(-60f, 60f), 20f), 0.8f, Particles.Range(6f, 12f), Palette.WaterLight, 1200f);
                    _particles.Add(new Vector2(Particles.Range(90f, 720f), _floor - 60f), new Vector2(0f, Particles.Range(-220f, -90f)), 1f, Particles.Range(6f, 13f), new Color(Palette.Hex(0xFFB05C), 0.8f));
                    yield return 0.04f;
                }
                if (next.PenguinIsOut && !was.PenguinIsOut) {
                    _melt.Target = 1f;
                    _sounds.Quack();
                    foreach (float wait in Jump(_penguin, 670f, FridgeSprites.Bottom, 0.5f, 90f)) yield return wait;
                    _sounds.Thud(0.3f);
                    _penguin.Go(360f, FridgeSprites.Bottom, 0f);
                    yield return 0.4f;
                }
                if (next.End == FridgeEnding.ScienceProject) {
                    _sounds.Lurk();
                    _mold.Target = 1f;
                    yield return 0.6f;
                    _sounds.Roar();
                    _shake = 9f;
                } else if (next.End == FridgeEnding.IceCreamTruck) {
                    _penguin.Go(530f, FridgeSprites.Bottom, 0f);
                    _mouse.Go(400f, FridgeSprites.Bottom, 0f);
                    yield return 0.3f;
                    _end = next.End;
                    _sounds.Tada();
                    _particles.Burst(_truck.At(_floor) - new Vector2(50f, 220f), 20, 420f, 0.9f, 12f, Palette.Hex(0xFF9EBB), 500f);
                    yield return 0.5f;
                }
            } else {
                _sounds.Wave();
                if (!next.PenguinIsOut && was.PenguinIsOut) {
                    _sounds.Quack();
                    _melt.Target = 0f;
                    _penguin.Go(670f, FridgeSprites.Bottom, 0f);
                    yield return 0.25f;
                    foreach (float wait in Jump(_penguin, 320f, FridgeSprites.Freezer, 0.55f, 120f)) yield return wait;
                }
                _truckIce.Target = next.TruckIsFrozen ? 1f : 0f;
                _sauceIce.Target = next.SauceIsFrozen ? 1f : 0f;
                _hard.Target = next.RampIsHard ? 1f : 0f;
                for (int i = 0; i < 22; i++) {
                    for (int j = 0; j < 2; j++) _particles.Add(new Vector2(Particles.Range(90f, 720f), _floor - Particles.Range(500f, 720f)), new Vector2(Particles.Range(-120f, 60f), Particles.Range(120f, 260f)), 1.3f, Particles.Range(4f, 9f), Color.White);
                    yield return 0.03f;
                }
                _sounds.Crack();
            }
            if (next.End == FridgeEnding.MidnightSnack) {
                _mouse.Go(470f, FridgeSprites.Bottom, 0f);
                yield return 0.4f;
                for (int i = 0; i < 5; i++) {
                    _sounds.Pop(-0.4f + i * 0.15f);
                    _fat.Target = (i + 1) * 0.2f;
                    _particles.Burst(new Vector2(560f, _floor - 150f), 8, 260f, 0.7f, 10f, Palette.Hex(0xF6BE6A), 900f);
                    if (i == 3) _breadIsGone = true;
                    yield return 0.16f;
                }
                _sounds.Ribbit(-0.6f);
                yield return 0.3f;
            }
            yield return 0.3f;

            _dark.Target = 0f;
            _door.Target = 1f;
            _age.Target = next.Nights * 0.2f;
            _sounds.Creak();
            _sounds.Tick();
            yield return 0.35f;
            if (next.End == FridgeEnding.PastItsDate) {
                _age.Target = 1f;
                _sounds.Lurk();
                yield return 0.5f;
                _end = next.End;
                _sounds.Boing(-0.5f);
                foreach (float wait in Jump(_milk, 890f, 0f, 0.55f, 60f)) yield return wait;
                _sounds.Thud();
                _shake = 6f;
            }
        }

        private IEnumerable<float> LightGoesOut(Fridge next) {
            _sounds.Creak();
            yield return 0.2f;
            _sounds.Spark();
            _shown = next;
            _end = next.End;
            _dark.Target = 1f;
            yield return 0.9f;
            _sounds.Shriek(0.9f);
            yield return 0.5f;
            Settle();
            _sounds.Tada();
            yield return 0.5f;
        }

        private IEnumerable<float> BreadGoesDown(Fridge next) {
            _bread.X.Set(_held.X);
            _bread.Y.Set(_floor - _held.Y);
            _shown = next;
            _bread.Go(_ramp.X, _ramp.Y, RampAngle);
            _sounds.Whoosh();
            yield return 0.35f;
            _sounds.Thud(0.3f);
            _shake = 4f;
            yield return 0.15f;
        }
        private IEnumerable<float> PenguinTakesIt(Fridge next) {
            _bread.X.Set(_held.X);
            _bread.Y.Set(_floor - _held.Y);
            _bread.Go(330f, FridgeSprites.Freezer + 30f, 0f);
            _shown = next with { End = null };
            _penguin.Go(320f, FridgeSprites.Freezer + 50f, 0f);
            _sounds.Quack();
            yield return 0.5f;
            _end = next.End;
            _sounds.Whoosh();
            // Down the whole fridge, and out.
            foreach (float wait in Ride(0.35f, p => p * p, 330f, FridgeSprites.Freezer + 30f, 600f, FridgeSprites.Freezer + 20f, 0.1f)) yield return wait;
            _sounds.Shriek(0.3f);
            foreach (float wait in Ride(0.5f, p => p, 600f, FridgeSprites.Freezer + 20f, 800f, 30f, 0.9f)) yield return wait;
            _sounds.Thud();
            _shake = 12f;
            yield return 0.3f;
            _sounds.Quack();
            yield return 0.2f;

            IEnumerable<float> Ride(float length, Func<float, float> ease, float x1, float y1, float x2, float y2, float tilt) {
                for (float t = 0f; t < length; t += _frame) {
                    float p = ease(t / length), x = MathHelper.Lerp(x1, x2, p), y = MathHelper.Lerp(y1, y2, p * p), a = tilt * MathF.Sin(p * MathF.PI);
                    _bread.Put(x, y, a);
                    _penguin.Put(x - 10f + MathF.Sin(a) * 22f, y + 22f, a);
                    yield return _frame;
                }
            }
        }

        private IEnumerable<float> MouseEats(Fridge next) {
            _shown = next;
            for (int i = 0; i < 4; i++) {
                Poke(Who.Mouse);
                _sounds.Pop(-0.2f + 0.2f * i);
                _fat.Target = 0.55f * (i + 1) / 4f;
                _particles.Burst(_mouse.At(_floor) - new Vector2(-50f, 30f), 5, 200f, 0.6f, 8f, Palette.LavaHot, 900f);
                yield return 0.17f;
            }
            _sounds.Ribbit(0.4f);
            yield return 0.2f;
        }
        private IEnumerable<float> DriverEats(Fridge next) {
            _shown = next with { End = null };
            for (int i = 0; i < 5; i++) {
                Poke(Who.Truck);
                _sounds.Pop(-0.3f + 0.1f * i);
                _particles.Burst(_truck.At(_floor) + new Vector2(90f, -130f), 5, 220f, 0.6f, 9f, Palette.LavaHot, 900f);
                yield return 0.17f;
            }
            _end = next.End;
            _sounds.Boing(-0.6f);
            yield return 0.5f;
            _sounds.Ribbit(-0.8f);
            yield return 0.3f;
        }

        private IEnumerable<float> FillsUp(Fridge next) {
            _shown = next with { IsSpicy = false };
            for (int i = 0; i < 4; i++) {
                _sounds.Pop(-0.5f + i * 0.2f);
                Poke(Who.Truck);
                _particles.Burst(_truck.At(_floor) + new Vector2(-50f, -190f), 4, 160f, 0.6f, 9f, Palette.Red, 900f);
                yield return 0.15f;
            }
            _shown = next;
            _sounds.Roar();
            _shake = 9f;
            for (int i = 0; i < 20; i++) {
                _particles.Add(_truck.At(_floor) + new Vector2(-146f, -46f), new Vector2(Particles.Range(-240f, -60f), Particles.Range(-120f, 10f)), 0.6f, Particles.Range(9f, 18f), i % 2 == 0 ? Palette.Lava : Palette.LavaHot);
                yield return 0.02f;
            }
            _sounds.Horn();
            yield return 0.3f;
        }
        private IEnumerable<float> MouseCatchesFire(Fridge next) {
            _shown = next with { End = null };
            for (int i = 0; i < 3; i++) {
                Poke(Who.Mouse);
                _sounds.Pop(0.1f * i);
                yield return 0.18f;
            }
            yield return 0.3f;
            _end = next.End;
            _sounds.Roar();
            _sounds.Shriek(0.6f);
            _shake = 10f;
            _particles.Burst(_mouse.At(_floor) - new Vector2(0f, 40f), 30, 520f, 0.9f, 17f, Palette.Lava, -200f);
            yield return 0.45f;
            _sounds.Whoosh();
            foreach (float wait in Jump(_mouse, 900f, -20f, 0.4f, 60f)) yield return wait;
            _mouseRuns = true;
            yield return 0.5f;
        }
        private IEnumerable<float> PenguinMelts(Fridge next) {
            _shown = next with { End = null };
            for (int i = 0; i < 3; i++) {
                Poke(Who.Penguin);
                _sounds.Pop(-0.3f + 0.1f * i);
                yield return 0.18f;
            }
            yield return 0.35f;
            _end = next.End;
            _sounds.Roar();
            _shake = 12f;
            _particles.Burst(_penguin.At(_floor) - new Vector2(0f, 100f), 30, 560f, 0.9f, 18f, Palette.Lava, -200f);
            yield return 0.5f;
            _flood.Target = 1f;
            _truckIce.Target = _sauceIce.Target = 0f;
            _sounds.Rain();
            for (int i = 0; i < 24; i++) {
                for (int j = 0; j < 4; j++) _particles.Add(new Vector2(Particles.Range(450f, 620f), _floor - FridgeSprites.Freezer + 20f), new Vector2(Particles.Range(-60f, 160f), 90f), 0.9f, Particles.Range(8f, 17f), j == 0 ? Palette.WaterLight : Palette.Water, 1500f);
                yield return 0.03f;
            }
            _sounds.Splash();
            yield return 0.4f;
        }

        private IEnumerable<float> Drives(Fridge next) {
            _sounds.Roar();
            _pull.Target = -26f;
            yield return 0.3f;
            _pull.Target = 0f;
            _sounds.Whoosh();
            foreach (float wait in Roll(0.3f, p => p * p, new Vector3(TruckX, FridgeSprites.Shelf, 0f), new Vector3(FridgeSprites.Edge - 10f, FridgeSprites.Shelf + 4f, 0.05f))) yield return wait;

            if (next.End == FridgeEnding.DropOff) {
                _end = next.End;
                _sounds.Shriek(-0.2f);
                foreach (float wait in Roll(0.34f, p => p, new Vector3(FridgeSprites.Edge - 10f, FridgeSprites.Shelf + 4f, 0.05f), new Vector3(540f, 268f, 0.8f), new Vector3(560f, 196f, 1.2f))) yield return wait;
                _sounds.Boom();
                _shake = 20f;
                _particles.Burst(new Vector2(700f, _floor - 70f), 18, 420f, 0.9f, 15f, Palette.Cream, 300f);
                yield break;
            }
            if (next.End == FridgeEnding.TooFresh) {
                foreach (float wait in Roll(0.26f, p => p, new Vector3(FridgeSprites.Edge - 10f, FridgeSprites.Shelf + 4f, 0.05f), new Vector3(540f, 236f, RampAngle))) yield return wait;
                _sounds.Creak();
                _end = next.End;
                _bend.Target = 1f;
                _truck.Go(566f, 80f, 0.62f);
                _particles.Burst(new Vector2(590f, _floor - 160f), 24, 420f, 0.9f, 12f, Palette.Hex(0xFFE3AE), 900f);
                yield return 0.2f;
                _sounds.Thud();
                _shake = 12f;
                yield break;
            }

            foreach (float wait in Roll(0.75f, p => p, new Vector3(FridgeSprites.Edge - 10f, FridgeSprites.Shelf + 4f, 0.05f), new Vector3(530f, 242f, RampAngle), new Vector3(690f, 116f, RampAngle), new Vector3(800f, 30f, 0.3f))) yield return wait;
            _sounds.Thud(0.2f);
            _shake = 8f;
            foreach (float wait in Roll(0.3f, p => 1f - (1f - p) * (1f - p), new Vector3(800f, 30f, 0.3f), new Vector3(890f, 0f, 0f))) yield return wait;
            _end = next.End;
            _sounds.Horn();
            yield return 0.5f;
            _sounds.Won();

            IEnumerable<float> Roll(float length, Func<float, float> ease, params Vector3[] way) {
                for (float t = 0f; t < length; t += _frame) {
                    float p = ease(t / length) * (way.Length - 1);
                    int i = Math.Min((int)p, way.Length - 2);
                    Vector3 at = Vector3.Lerp(way[i], way[i + 1], p - i);
                    _truck.Put(at.X, at.Y, at.Z);
                    if (next.End != FridgeEnding.DropOff) _particles.Add(_truck.Frame(_floor).At(-146f, 44f), new Vector2(Particles.Range(-200f, -60f), Particles.Range(-60f, 20f)), 0.5f, Particles.Range(9f, 17f), Random.Shared.Next(2) == 0 ? Palette.Lava : Palette.LavaHot);
                    yield return _frame;
                }
                _truck.Put(way[^1].X, way[^1].Y, way[^1].Z);
            }
        }

        private static IEnumerable<float> Jump(Thing who, float x, float y, float length, float arc) {
            float fromX = who.X.Value, fromY = who.Y.Value;
            for (float t = 0f; t < length; t += _frame) {
                float p = t / length;
                who.Put(MathHelper.Lerp(fromX, x, p), MathHelper.Lerp(fromY, y, p * p * (fromY > y ? 1f : 2f - p)) + Hop(p) * arc, 0f);
                yield return _frame;
            }
            who.Put(x, y, 0f);
        }
    }
}
