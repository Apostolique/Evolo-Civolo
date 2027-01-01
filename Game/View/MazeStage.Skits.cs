using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class MazeStage {
        protected override IEnumerable<float> Act(Turn move, Maze was, Maze next) {
            IEnumerable<float> skit = move switch {
                Turn.Bite => Eats(was, next),
                Turn.Drink => Drinks(next),
                Turn.Shear => Shears(next),
                Turn.Blind => Blinds(next),
                Turn.Ride => Rides(next),
                Turn.Scarecrow or Turn.Bull or Turn.Shop => Walks(move, next),
                Turn.Sweater => Knits(next),
                Turn.Trim => Trims(next),
                Turn.Haircut => Cuts(next),
                Turn.Wash or Turn.Water => Rains(move, next),
                _ => Mows(next),
            };
            foreach (float wait in skit) yield return wait;

            if (was.Blind > 0 && next.Blind == 0 && next.End is null or MazeEnding.Fleeced && was.Blind > 0) {
                yield return 0.1f;
                _wool.Target = 0f;
                _sounds.Whoosh();
                _particles.Burst(_farmer.At(_floor) - new Vector2(0f, 90f), 10, 160f, 0.8f, 12f, MazeSprites.Wool, 400f);
                yield return 0.3f;
            }
            if (next.Doubt > was.Doubt && next.End == null) {
                _shown = _shown with { Doubt = next.Doubt, Blind = next.Blind };
                Poke(_farmer);
                _sounds.Boing(-0.3f);
                yield return 0.2f;
            }
            if (next.End == MazeEnding.Fleeced) {
                _sounds.Shriek(-0.5f);
                Poke(_farmer);
                yield return 0.25f;
                _walks = true;
                _end = next.End;
                foreach (float wait in Move(_farmer, 0.5f, Linear, new Vector3(150f, Ground - 30f, 0f))) yield return wait;
                _walks = false;
                _sounds.Bleat(0.4f);
                _shake = 8f;
            } else if (next.End == MazeEnding.CropCircles) {
                yield return 0.2f;
                _dusk.Target = 1f;
                yield return 0.5f;
                _sounds.Lurk();
                _end = next.End;
                _saucer.Put(CenterX + 500f, 1500f);
                foreach (float wait in Move(_saucer, 0.9f, Out, new Vector3(CenterX, 850f, 0f))) yield return wait;
                _sounds.Shine();
            }
        }

        private IEnumerable<float> Eats(Maze was, Maze next) {
            float wall = CenterX - Radii[was.Holes];
            _runs = true;
            _sheep.Put(MathHelper.Clamp(_carry.X, SheepX[was.Holes], wall - 52f), Ground);
            foreach (float wait in Move(_sheep, 0.15f, Linear, new Vector3(wall - 52f, Ground, 0f))) yield return wait;
            _runs = false;
            if (next.End == MazeEnding.Bottleneck) {
                // It grew before it was done.
                _eats = true;
                _sounds.Sizzle();
                yield return 0.25f;
                _eats = false;
                _end = next.End;
                _fluff.Target = 4f;
                _sheep.Go(wall + 6f, Ground - 20f);
                _sounds.Boing(-0.6f);
                _shake = 12f;
                yield return 0.4f;
                _sounds.Bleat(0.4f);
                yield break;
            }
            _eats = true;
            for (int i = 0; i < 4; i++) {
                _sounds.Pop(-0.4f + i * 0.15f);
                _particles.Burst(Spot(wall, CenterY), 7, 240f, 0.5f, 9f, i % 2 == 0 ? MazeSprites.Ear : MazeSprites.Corn, 600f);
                if (i == 1) _bitten = was.Holes;
                yield return 0.1f;
            }
            _eats = false;
            _shown = _shown with { Holes = next.Holes };
            _bitten = -1;
            _fluff.Target = next.Fluff;
            _sounds.Boing(0.2f);
            _runs = true;
            foreach (float wait in Move(_sheep, 0.25f, Linear, new Vector3(SheepX[next.Holes], Ground, 0f))) yield return wait;
            _runs = false;
            if (next.Holes == Maze.Walls) {
                Poke(_girl);
                _sounds.Ding();
                yield return 0.2f;
            }
        }
        private IEnumerable<float> Drinks(Maze next) {
            _bucket.Put(_carry.X, _floor - _carry.Y - 34f);
            _using = _bucket;
            foreach (float wait in Move(_bucket, 0.15f, Smooth, new Vector3(_sheep.X.Value + 74f, Ground - 14f, 0f))) yield return wait;
            _eats = true;
            for (int i = 0; i < 3; i++) {
                _sounds.Ribbit(0.3f + i * 0.1f);
                _particles.Burst(_sheep.At(_floor) + new Vector2(66f, -50f), 5, 180f, 0.4f, 7f, Palette.WaterLight, 700f);
                yield return 0.14f;
            }
            _eats = false;
            _shown = _shown with { HasDrunk = true };
            _sounds.Bleat(0.2f);
            _using = null;
            yield return 0.1f;
        }
        private IEnumerable<float> Shears(Maze next) {
            _using = _shears;
            for (float t = 0f; t < 0.55f; t += 1f / 60f) {
                _shears.Put(_sheep.X.Value - 50f + 100f * t / 0.55f, Ground + 92f + 8f * MathF.Sin(t * 40f), 2.6f);
                if (Times(40f, 1f / 60f) > 0) _particles.Add(_shears.At(_floor), new Vector2(Particles.Range(-160f, 160f), Particles.Range(-220f, 0f)), 0.6f, 11f, MazeSprites.Wool, 700f);
                if ((int)(t * 9f) != (int)((t - 1f / 60f) * 9f)) _sounds.Tick();
                yield return 1f / 60f;
            }
            _using = null;
            _fluff.Target = next.Fluff;
            _sounds.Pop();
            _shown = _shown with { Less = next.Less, HasWool = true };
            _ball.Put(_sheep.X.Value, Ground + 20f);
            _ball.Go(168f, 196f);
            _sounds.Bleat(0.5f);
            yield return 0.35f;
        }
        private IEnumerable<float> Blinds(Maze next) {
            _shown = _shown with { HasWool = false };
            _wool.Set(0.2f);
            _wool.Target = 1f;
            _sounds.Boing();
            _particles.Burst(_farmer.At(_floor) - new Vector2(0f, 105f), 10, 200f, 0.6f, 11f, MazeSprites.Wool, 400f);
            Poke(_farmer);
            _shown = _shown with { Blind = next.Blind, Doubt = 0 };
            yield return 0.4f;
        }
        private IEnumerable<float> Rides(Maze next) {
            _walks = true;
            _girl.Put(_carry.X, _floor - _carry.Y - 45f);
            foreach (float wait in Jump(_girl, _sheep.X.Value - 8f, Ground + 62f, 0.3f, 60f)) yield return wait;
            _walks = false;
            _sounds.Bleat(0.3f);
            _end = next.End;
            _isSheepOut = _runs = true;
            float from = _sheep.X.Value;
            for (float t = 0f; t < 0.9f; t += 1f / 60f) {
                float x = MathHelper.Lerp(from, 112f, Smooth(t / 0.9f)), hop = MathF.Abs(MathF.Sin(t * 14f)) * 14f;
                _sheep.Put(x, Ground + hop);
                _girl.Put(x - 8f, Ground + 62f + hop * 1.2f);
                if ((int)(t * 4.5f) != (int)((t - 1f / 60f) * 4.5f)) _sounds.Pop(0.2f);
                yield return 1f / 60f;
            }
            _isSheepOut = _runs = false;
            _sounds.Tada();
            yield return 0.3f;
        }
        /// <summary>She takes the long way, like everyone.</summary>
        private IEnumerable<float> Walks(Turn move, Maze next) {
            Vector2[] way = move switch {
                Turn.Scarecrow => [Polar(165f, 60f), Polar(220f, 80f), Polar(275f, 102f), Polar(330f, 96f)],
                Turn.Bull => [Polar(165f, 0f), Polar(220f, -12f), Polar(275f, -26f), Polar(330f, -18f)],
                _ => [Polar(165f, -80f), Polar(220f, -98f), Polar(275f, -112f), Polar(330f, -108f)],
            };
            _girl.Put(CenterX + 14f, Ground);
            _walks = true;
            foreach (float wait in Move(_girl, 0.8f, Linear, [.. way.Select(p => new Vector3(p.X, p.Y - 45f, 0f))])) yield return wait;
            _walks = false;
            switch (move) {
                case Turn.Scarecrow:
                    _sounds.Boo();
                    Poke("scarecrow");
                    _end = next.End;
                    _girl.Go(Straw.X - 82f, Straw.Y - 4f);
                    yield return 0.3f;
                    break;
                case Turn.Bull:
                    Poke(_bull);
                    _sounds.Moo(-0.6f);
                    yield return 0.25f;
                    _end = next.End;
                    _sounds.Shriek(0.3f);
                    _shake = 10f;
                    _bull.Go(Pasture.X - 24f, Pasture.Y - 50f);
                    _girl.Go(Pasture.X - 120f, Pasture.Y - 84f);
                    yield return 0.3f;
                    break;
                default:
                    _sounds.Ding();
                    _isShopping = true;
                    yield return 0.5f;
                    _isShopping = false;
                    _end = next.End;
                    _girl.Put(CenterX - 60f, 80f);
                    _girl.Go(CenterX - 104f, 92f);
                    _sounds.Tune();
                    yield return 0.3f;
                    break;
            }
        }
        private IEnumerable<float> Knits(Maze next) {
            _shown = _shown with { HasWool = false };
            for (int i = 0; i < 4; i++) {
                Poke(_girl);
                _sounds.Tick();
                _particles.Burst(_girl.At(_floor) - new Vector2(0f, 40f), 6, 180f, 0.4f, 9f, MazeSprites.Wool, 200f);
                yield return 0.12f;
            }
            _end = next.End;
            _sounds.Tune();
            yield return 0.3f;
        }
        private IEnumerable<float> Trims(Maze next) {
            _using = _shears;
            for (float t = 0f; t < 0.9f; t += 1f / 60f) {
                Vector2 at = Polar(385f, 52f - 104f * t / 0.9f);
                _shears.Put(at.X, at.Y, 2.2f + 0.4f * MathF.Sin(t * 30f));
                if (Times(40f, 1f / 60f) > 0) _particles.Add(_shears.At(_floor), new Vector2(Particles.Range(-200f, 200f), Particles.Range(-260f, 0f)), 0.6f, 10f, MazeSprites.Corn, 700f);
                if ((int)(t * 9f) != (int)((t - 1f / 60f) * 9f)) _sounds.Tick();
                yield return 1f / 60f;
            }
            _using = null;
            _end = next.End;
            _sounds.Ding();
            yield return 0.3f;
        }
        private IEnumerable<float> Cuts(Maze next) {
            _using = _shears;
            for (float t = 0f; t < 0.6f; t += 1f / 60f) {
                _shears.Put(FarmerX + 30f + 40f * MathF.Sin(t * 12f), FarmerY + 130f, -2.2f + 0.3f * MathF.Sin(t * 40f));
                if (Times(40f, 1f / 60f) > 0) _particles.Add(_shears.At(_floor), new Vector2(Particles.Range(-160f, 160f), Particles.Range(-200f, 0f)), 0.6f, 9f, Palette.Hex(0xB9773F), 700f);
                if ((int)(t * 9f) != (int)((t - 1f / 60f) * 9f)) _sounds.Tick();
                yield return 1f / 60f;
            }
            _using = null;
            _end = next.End;
            _sounds.Shine();
            yield return 0.3f;
        }
        private IEnumerable<float> Rains(Turn move, Maze next) {
            bool wash = move == Turn.Wash;
            _cloud.Put(_carry.X, _floor - _carry.Y);
            _using = _cloud;
            foreach (float wait in Move(_cloud, 0.25f, Smooth, wash ? new Vector3(_sheep.X.Value + 10f, Ground + 210f, 0f) : new Vector3(CenterX, CenterY + 260f, 0f))) yield return wait;
            _sounds.Rain();
            _isRaining = true;
            yield return 0.5f;
            _end = next.End;
            if (wash) {
                _sounds.Boing(0.7f);
                yield return 0.2f;
                _sounds.Bleat(0.8f);
            } else {
                _size.Target = 1.75f;
                _sounds.Creak();
                _shake = 6f;
            }
            yield return 0.4f;
            _isRaining = false;
            _using = null;
        }
        private IEnumerable<float> Mows(Maze next) {
            _using = _tractor;
            _tractor.Put(_carry.X, _floor - _carry.Y - 50f);
            foreach (float wait in Move(_tractor, 0.25f, Smooth, new Vector3(1010f, CenterY - 60f, 0f))) yield return wait;
            _sounds.Horn();
            _isMowing = true;
            for (float t = 0f; t < 1.3f; t += 1f / 60f) {
                _mown = t / 1.3f;
                float x = 1010f - 830f * _mown;
                _tractor.Put(x, CenterY - 60f + 18f * MathF.Sin(t * 9f));
                _particles.Add(Spot(x - 50f, CenterY + Particles.Range(-200f, 200f)), new Vector2(Particles.Range(-60f, 160f), Particles.Range(-260f, 0f)), 0.6f, 11f, t % 0.1f < 0.05f ? MazeSprites.Ear : MazeSprites.Corn, 700f);
                if ((int)(t * 7f) != (int)((t - 1f / 60f) * 7f)) _sounds.Pop(-0.6f);
                yield return 1f / 60f;
            }
            _isMowing = false;
            _end = next.End;
            _sounds.Shriek(0.4f);
            yield return 0.3f;
        }

        /// <summary>What's being used, so it's drawn on top.</summary>
        private Thing _using;
        /// <summary>How much of the field is gone, from the right.</summary>
        private float _mown;
        /// <summary>The wall the sheep is halfway through.</summary>
        private int _bitten = -1;
        private bool _eats, _runs, _walks, _isSheepOut, _isShopping, _isRaining, _isMowing;
    }
}
