using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class GardenStage {
        protected override IEnumerable<float> Act(Carry move, Garden was, Garden next) {
            int season = GardenSprites.SeasonOf(move);
            Thing what = move switch {
                Carry.AcornSpring or Carry.AcornWinter => _acorn,
                Carry.RainSpring or Carry.RainSummer or Carry.RainWinter => _cloud,
                Carry.SunSpring or Carry.SunSummer or Carry.SunAutumn or Carry.SunWinter => _sun,
                Carry.IceSpring or Carry.IceSummer => _ice,
                _ => _man,
            };
            what.Put(_carry.X, _floor - _carry.Y - (what == _man ? 90f : what == _ice ? 38f : what == _acorn ? 26f : 0f));
            _moving = what;
            _hasLanded = false;
            Vector3 home = Home(what, season);
            bool floats = what == _sun || what == _cloud;
            _sounds.Whoosh();
            if (what == _sun) _dusk.Target = season == Summer ? 0f : 1f;
            if (floats) foreach (float wait in Move(what, 0.35f, Smooth, home)) yield return wait;
            else foreach (float wait in Jump(what, home.X, home.Y, 0.35f, 90f)) yield return wait;
            _hasLanded = true;
            _moving = null;

            switch (move) {
                case Carry.AcornSpring:
                    _sounds.Thud(0.3f);
                    _particles.Burst(Spot(Spring, TreeX, 4f), 12, 260f, 0.5f, 9f, GardenSprites.Lows[Spring], 700f);
                    _shown = _shown with { IsPlanted = true };
                    Poke("squirrel");
                    _sounds.Cluck(0.5f);
                    yield return 0.25f;
                    break;
                case Carry.RainSpring:
                    _shown = _shown with { IsRaining = true };
                    _sounds.Rain();
                    yield return 0.35f;
                    break;
                case Carry.SunSpring:
                    _shown = _shown with { SunIsAway = true };
                    _sounds.Shine();
                    Poke("swimmer");
                    yield return 0.3f;
                    break;
                case Carry.SunSummer:
                    _shown = _shown with { SunIsAway = false };
                    _sounds.Shine();
                    Poke("swimmer");
                    yield return 0.3f;
                    break;
                case Carry.IceSummer:
                    _shown = _shown with { IceIsUsed = true, IsCool = true };
                    Splashes();
                    Poke("swimmer");
                    yield return 0.3f;
                    break;
                case Carry.AcornWinter:
                    yield return 0.15f;
                    _sounds.Roar();
                    _end = next.End;
                    _shake = 8f;
                    Poke("squirrel");
                    yield return 0.35f;
                    _sounds.Shriek(0.5f);
                    break;
                case Carry.RainSummer or Carry.RainWinter:
                    _isBarely = true;
                    _sounds.Rain();
                    yield return 0.3f;
                    _storm.Target = 1f;
                    yield return 0.5f;
                    if (move == Carry.RainSummer) _sounds.Splash();
                    _end = next.End;
                    yield return 0.3f;
                    break;
                case Carry.SunAutumn:
                    yield return 0.2f;
                    _end = next.End;
                    for (int i = 0; i < 12; i++) {
                        _sounds.Pop(Particles.Range(-0.3f, 0.5f));
                        _particles.Burst(Spot(Autumn, Particles.Range(100f, 220f), 130f), 4, 420f, 0.8f, 15f, Palette.Cream, 700f);
                        _storm.Target = (i + 1) / 12f;
                        yield return 0.07f;
                    }
                    break;
                case Carry.SunWinter:
                    _sounds.Shine();
                    yield return 0.3f;
                    _end = next.End;
                    _sounds.Roar();
                    _shake = 14f;
                    _particles.Burst(Spot(Winter, DenX, 60f), 24, 420f, 0.7f, 15f, Color.White, 700f);
                    yield return 0.3f;
                    break;
                case Carry.IceSpring:
                    _sounds.Crack();
                    _end = next.End;
                    _particles.Burst(Spot(Spring, -75f, 50f), 16, 260f, 0.8f, 8f, Palette.Ice, 100f);
                    yield return 0.3f;
                    break;
                case Carry.ManSpring:
                    _sounds.Thud();
                    yield return 0.3f;
                    Poke("bunny");
                    _sounds.Boing(0.5f);
                    yield return 0.25f;
                    _end = next.End;
                    _sounds.Crack();
                    yield return 0.3f;
                    break;
                case Carry.ManAutumn:
                    _sounds.Thud();
                    yield return 0.35f;
                    _end = next.End;
                    for (int i = 0; i < 3; i++) {
                        _sounds.Cluck(-0.6f);
                        yield return 0.12f;
                    }
                    break;
                case Carry.ManSummer:
                    Splashes();
                    yield return 0.35f;
                    _end = next.End;
                    if (_end is GardenEnding.Meltdown or GardenEnding.Slush) {
                        _sounds.Sizzle();
                        _melt.Target = _end == GardenEnding.Meltdown ? 1f : 0.45f;
                        yield return 0.7f;
                    }
                    yield return 0.3f;
                    if (_end == GardenEnding.SummerBreak) _sounds.Tada();
                    yield return 0.2f;
                    break;
            }

            // What the whole year looks like from there.
            if (next.Tree > was.Tree) {
                _shown = _shown with { Tree = next.Tree, Hunger = next.Hunger };
                _grow.Target = next.Tree / 2f;
                _sounds.Boing(next.Tree == 2 ? -0.3f : 0.3f);
                Poke("tree");
                yield return 0.45f;
                if (next.Tree == 2) {
                    _sounds.Ding();
                    Poke("squirrel");
                    yield return 0.2f;
                }
            }
            if (was.IsCool && !next.IsCool) {
                _sounds.Sizzle();
                _shown = _shown with { IsCool = false };
                _particles.Burst(Spot(Summer, PoolX, 70f), 10, 120f, 0.9f, 12f, Palette.Ice, -100f);
                yield return 0.3f;
            }
            switch (next.End) {
                case GardenEnding.Nuts:
                    _sounds.Cluck(0.8f);
                    _moving = _squirrel;
                    // Right over the edge of its picture.
                    foreach (float wait in Jump(_squirrel, Centers[Spring] + TreeX + 20f, Bases[Spring] - 4f, 0.55f, 120f)) yield return wait;
                    _moving = null;
                    _sounds.Thud();
                    _end = next.End;
                    _particles.Burst(Spot(Spring, TreeX, 4f), 18, 360f, 0.7f, 11f, Palette.Soil, 700f);
                    _grow.Target = 0f;
                    yield return 0.3f;
                    _sounds.Shriek(0.6f);
                    break;
                case GardenEnding.ColdFeet:
                    yield return 0.15f;
                    _end = next.End;
                    _sounds.Crack();
                    _shake = 8f;
                    yield return 0.3f;
                    break;
                case GardenEnding.HappyNewYear:
                    yield return 0.2f;
                    _end = next.End;
                    _sounds.Bong();
                    yield return 0.3f;
                    break;
            }
        }
        private void Splashes() {
            _sounds.Splash();
            _particles.Burst(Spot(Summer, PoolX - 40f, 60f), 16, 340f, 0.7f, 10f, Palette.WaterLight, 800f);
        }

        protected override void Trail(float dt) {
            switch (_end) {
                case GardenEnding.HappyNewYear:
                    if (Times(3.5f, dt) == 0) break;
                    Color color = (int)Particles.Range(0f, 4f) switch { 0 => Palette.LavaHot, 1 => Palette.Hex(0xF06C8A), 2 => Palette.Cream, _ => Palette.Hex(0xA9E3F7) };
                    _particles.Burst(Spot((int)Particles.Range(0f, 3.99f), Particles.Range(-130f, 130f), Particles.Range(230f, 380f)), 22, 260f, 0.9f, 10f, color, 120f);
                    _sounds.Pop(-0.5f);
                    break;
                case GardenEnding.Meltdown or GardenEnding.Slush:
                    for (int i = 0; i < Times(5f, dt); i++) _particles.Add(Spot(Summer, PoolX - 82f + Particles.Range(-40f, 40f), 80f), new Vector2(Particles.Range(-12f, 12f), -80f), 1.3f, 9f, Palette.Cream);
                    break;
                case GardenEnding.SummerBreak:
                    for (int i = 0; i < Times(3f, dt); i++) _particles.Add(Spot(Summer, PoolX - 60f + Particles.Range(-60f, 120f), 220f), new Vector2(Particles.Range(-20f, 20f), -90f), 1.3f, 9f, Palette.Hex(0xF06C8A));
                    break;
            }
        }

        /// <summary>What's between two pictures right now.</summary>
        private Thing _moving;
        private bool _hasLanded = true;
        /// <summary>It just started to fall.</summary>
        private bool _isBarely;
    }
}
