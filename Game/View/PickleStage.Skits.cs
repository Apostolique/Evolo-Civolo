using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class PickleStage {
        protected override IEnumerable<float> Act(Tinker move, Pickle was, Pickle next) {
            _ship.Target = next.Time / (float)Pickle.Length;
            if (next.Time == Pickle.Length - 3) _sounds.Horn();

            IEnumerable<float> skit = move switch {
                Tinker.Rain => Rains(was, next),
                Tinker.Zap => Strikes(next),
                Tinker.Fill => Fills(next),
                Tinker.Jar => Drops(JarX, 104f, next, 250f),
                Tinker.Lid => Closes(next),
                Tinker.Bulb => Unscrews(next),
                Tinker.Wire or Tinker.Dip => Plugs(move, next),
                Tinker.Lamp => Drops(LampX, 756f, next, 790f),
                Tinker.Feed => Eats(next),
                _ => Swims(next),
            };
            foreach (float wait in skit) yield return wait;

            if (next.End == PickleEnding.Takeaway) {
                _sounds.Cluck(0.5f);
                foreach (float wait in Move(_gull, 0.4f, In, new Vector3(JarX + 66f, 250f, 0f))) yield return wait;
                _end = next.End;
                _sounds.Whoosh();
                _cucumber.Put(JarX - 20f, 260f, 1.2f);
                _gull.Go(610f, 620f);
                _cucumber.Go(520f, 650f, 1.3f);
                Splashes(Spot(JarX, 160f), 12);
                yield return 0.5f;
                _sounds.Cluck(0.6f);
            } else if (next.End == PickleEnding.OnTheRocks) {
                _ship.Target = 1f;
                _sounds.Horn();
                yield return 0.7f;
                _end = next.End;
                _sounds.Boom();
                _shake = 18f;
                Splashes(Spot(820f, 290f), 30);
            }
        }

        private void Splashes(Vector2 at, int count) => _particles.Burst(at, count, 420f, 0.8f, 11f, Palette.Hex(0x8FD6EA), 900f);

        private IEnumerable<float> Rains(Pickle was, Pickle next) {
            _sounds.Rain();
            for (int i = 0; i < 26; i++) {
                for (int j = 0; j < 7; j++) _particles.Add(new Vector2(Particles.Range(20f, 1060f), _floor - 900f), new Vector2(-60f, 900f), 0.9f, 5f, Palette.Hex(0x8FC6EA), 400f, 0f, 0f, true);
                if (i == 14 && was.Spot == CucumberSpot.Plant) {
                    _shown = _shown with { Water = next.Water };
                    _water.Target = 1f;
                    _size.Target = next.End == null ? 1f : 4.3f;
                    _sounds.Boing(next.End == null ? 0.2f : -0.6f);
                }
                yield return 0.032f;
            }
            if (next.End != PickleEnding.TallOrder) yield break;

            _cucumber.Go(150f, 430f, -0.12f);
            yield return 0.35f;
            _end = next.End;
            _tilt.Target = 0.17f;
            _sounds.Creak();
            _sounds.Thud(-0.5f);
            _shake = 16f;
            _particles.Burst(Spot(200f, 60f), 20, 420f, 0.9f, 13f, Palette.Hex(0x6B4A3A), 900f);
            yield return 0.4f;
        }

        private IEnumerable<float> Strikes(Pickle next) {
            _sounds.Zap();
            _bolt = 1f;
            _shake = 12f;
            Poke(_cloud);
            _particles.Burst(RodTip, 14, 420f, 0.5f, 8f, Palette.LavaHot, 500f);
            yield return 0.16f;
            Vector2 lamp = Spot(LampX, 760f);
            switch (next.End) {
                case null or PickleEnding.OnTheRocks:
                    _particles.Burst(Spot(464f, 30f), 12, 260f, 0.5f, 8f, Palette.LavaHot, 700f);
                    Poke(_man);
                    yield return 0.35f;
                    break;
                case PickleEnding.GreenLight:
                    _end = next.End;
                    _glow.Target = 1f;
                    _sounds.Buzz(0.4f);
                    yield return 0.35f;
                    _sounds.Shine();
                    yield return 0.5f;
                    _sounds.Horn();
                    _ship.Target = -0.9f;
                    break;
                case PickleEnding.NightLight:
                    _end = next.End;
                    _glow.Target = 0.45f;
                    _sounds.Pop(0.6f);
                    yield return 0.9f;
                    _ship.Target = 1f;
                    yield return 0.9f;
                    _sounds.Boom();
                    _shake = 14f;
                    Splashes(Spot(820f, 290f), 26);
                    break;
                case PickleEnding.BrightSpark:
                    _end = next.End;
                    _sounds.Boom();
                    _sounds.Crack();
                    _shake = 20f;
                    _particles.Burst(lamp, 34, 780f, 1.1f, 10f, Palette.Hex(0xDFF5F2), 900f);
                    _particles.Burst(lamp, 14, 380f, 0.7f, 16f, Palette.LavaHot, 200f);
                    break;
                case PickleEnding.TossedSalad or PickleEnding.SoupOfTheDay:
                    for (int i = 0; i < 5; i++) {
                        _size.Kick(4f);
                        _sounds.Buzz(i * 0.12f);
                        yield return 0.1f;
                    }
                    _end = next.End;
                    _sounds.Boom();
                    _sounds.Splash();
                    _shake = 20f;
                    Color c = next.End == PickleEnding.TossedSalad ? Palette.Hex(0x7FCF6B) : Palette.Hex(0x93CBA6);
                    for (int i = 0; i < 60; i++) _particles.Add(lamp, new Vector2(Particles.Range(-650f, 750f), Particles.Range(-800f, 150f)), Particles.Range(1f, 2f), Particles.Range(8f, 20f), i % 3 == 0 ? Palette.Hex(0xD6F2A8) : c, 900f);
                    _salad = 0f;
                    for (; _salad < 1f; _salad += 1f / 45f) yield return 1f / 60f;
                    _sounds.Pop(-0.4f);
                    break;
                case PickleEnding.HairRaiser:
                    yield return 0.12f;
                    _end = next.End;
                    _bolt = 1f;
                    _sounds.Shriek(-0.4f);
                    _shake = 16f;
                    _particles.Burst(Spot(555f, 210f), 20, 460f, 0.7f, 9f, Palette.LavaHot, 400f);
                    break;
                case PickleEnding.FishFry:
                    _end = next.End;
                    _sounds.Splash();
                    _sounds.Sizzle();
                    _shake = 14f;
                    Splashes(Spot(SeaX, 140f), 34);
                    yield return 0.3f;
                    _sounds.Sizzle();
                    break;
            }
        }

        private IEnumerable<float> Fills(Pickle next) {
            _jar.Put(_carry.X, _floor - _carry.Y - 80f);
            foreach (float wait in Move(_jar, 0.25f, Out, new Vector3(SeaX, 60f, 1.1f))) yield return wait;
            _water.Set(0f);
            _shown = _shown with { Water = next.Water };
            _water.Target = 1f;
            _sounds.Splash();
            Splashes(Spot(SeaX, 130f), 16);
            yield return 0.25f;
            _jar.Go(JarX, 28f);
            yield return 0.35f;
            _sounds.Thud(0.4f);
        }

        private IEnumerable<float> Drops(float x, float height, Pickle next, float above) {
            _cucumber.Put(_carry.X, _floor - _carry.Y);
            _shown = _shown with { Spot = next.Spot };
            foreach (float wait in Move(_cucumber, 0.3f, Out, new Vector3(x, above, 0f), new Vector3(x, height, 0f))) yield return wait;
            _cucumber.Go(x, height);
            if (next.Spot == CucumberSpot.Jar && next.Water != JarWater.None) {
                _sounds.Splash();
                Splashes(Spot(x, 150f), 8);
            } else {
                _sounds.Pop(-0.2f);
            }
            if (next.IsTempting) {
                yield return 0.2f;
                Poke(_gull);
                _sounds.Cluck(0.5f);
            }
            yield return 0.2f;
        }

        private IEnumerable<float> Closes(Pickle next) {
            _lid.Put(_carry.X, _floor - _carry.Y);
            foreach (float wait in Move(_lid, 0.22f, In, new Vector3(JarX, 200f, 0f))) yield return wait;
            _shown = _shown with { LidIsOn = true };
            _sounds.Thud(0.5f);
            _shake = 3f;
            yield return 0.2f;
        }

        private IEnumerable<float> Unscrews(Pickle next) {
            Vector2 at = Spot(LampX, 742f) + PullAt();
            _bulb.Put(at.X, _floor - at.Y);
            _bulbFlies = true;
            _shown = _shown with { BulbIsOut = true };
            _sounds.Whoosh();
            foreach (float wait in Jump(_bulb, 190f, 20f, 0.5f, 60f, -5f)) yield return wait;
            _bulbFlies = false;
            _sounds.Crack();
            _particles.Burst(Spot(190f, 30f), 16, 340f, 0.8f, 8f, Palette.Hex(0xDFF5F2), 900f);
            yield return 0.2f;

            Vector2 PullAt() => Vector2.Clamp(Hand - Spot(LampX, 742f), new Vector2(-150f), new Vector2(150f));
        }

        private IEnumerable<float> Plugs(Tinker move, Pickle next) {
            _plug.Put(_carry.X, _floor - _carry.Y);
            if (move == Tinker.Wire) _plug.Go(LampX + 46f, 690f, -1.1f);
            else _plug.Go(SeaX, 118f, 0.2f);
            yield return 0.3f;
            _shown = _shown with { Wire = next.Wire };
            if (move == Tinker.Wire) {
                _sounds.Spark();
                _particles.Burst(Spot(LampX + 46f, 690f), 8, 220f, 0.4f, 6f, Palette.LavaHot, 500f);
            } else {
                _sounds.Splash();
                Splashes(Spot(SeaX, 130f), 14);
            }
            yield return 0.15f;
        }

        private IEnumerable<float> Eats(Pickle next) {
            _cucumber.Put(_carry.X, _floor - _carry.Y);
            _cucumber.Go(624f, 210f, 0.9f);
            yield return 0.3f;
            for (int i = 0; i < 3; i++) {
                _sounds.Crack();
                _eaten = (i + 1) / 3f;
                Poke(_man);
                _particles.Burst(Spot(590f, 205f), 6, 200f, 0.5f, 8f, Palette.Hex(0xD6F2A8), 700f);
                yield return 0.25f;
            }
            _end = next.End;
            if (next.End == PickleEnding.SourPuss) {
                _sounds.Shriek(-0.7f);
                _shake = 5f;
            } else {
                _sounds.Ribbit(-0.8f);
            }
        }

        private IEnumerable<float> Swims(Pickle next) {
            _cucumber.Put(_carry.X, _floor - _carry.Y);
            foreach (float wait in Jump(_cucumber, SeaX, 70f, 0.35f, 130f, 0.5f)) yield return wait;
            _sounds.Splash();
            Splashes(Spot(SeaX, 130f), 26);
            yield return 0.5f;
            _end = next.End;
            _cucumber.Go(SeaX + 20f, 150f, 0.12f);
            _sounds.Pop(0.5f);
            yield return 0.3f;
        }

        private bool _bulbFlies;
        /// <summary>How much of it is gone, and how far down the pieces are.</summary>
        private float _eaten = 1f, _salad = 1f;
    }
}
