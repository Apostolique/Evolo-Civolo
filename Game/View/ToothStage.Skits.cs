using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class ToothStage {
        protected override IEnumerable<float> Act(Lull move, Tooth was, Tooth next) {
            IEnumerable<float> skit = move switch {
                Lull.Window => Slides(next),
                Lull.Blanket => Covers(next),
                Lull.Feather => Tickles(next),
                Lull.Fan => Blows(next),
                Lull.Grab => Takes(was, next),
                Lull.Coin => Pays(next),
                Lull.Shell => Listens(next),
                Lull.Pizza => Smells(next),
                Lull.Foot => Kicks(next),
                _ => Quits(next),
            };
            foreach (float wait in skit) yield return wait;

            bool rose = !was.IsFloating && (next.IsFloating || next.End == ToothEnding.FlownTheCoop);
            if (rose) {
                _isUp = true;
                _sounds.Shine();
                _boy.Go(BoyX, BedY + 20f + 76f * Tooth.Flight);
                yield return 0.7f;
                _isUp = false;
                _shown = next with { End = null, Air = Tooth.Flight };
            }
            IEnumerable<float> end = next.End switch {
                ToothEnding.FlownTheCoop => Leaves(next),
                ToothEnding.OutOfPocket or ToothEnding.HardLanding => Falls(next),
                ToothEnding.ColdFront => Freezes(next),
                ToothEnding.RiseAndShine => Dawns(next),
                _ => null,
            };
            if (end != null) foreach (float wait in end) yield return wait;
        }

        private IEnumerable<float> Slides(Tooth next) {
            _sounds.Creak();
            _window.Target = next.IsShut ? 0f : 1f;
            yield return 0.25f;
            _shown = _shown with { IsShut = next.IsShut };
            if (!next.IsShut) yield break;
            _sounds.Thud(0.2f);
            _shake = 5f;
        }
        private IEnumerable<float> Covers(Tooth next) {
            _sounds.Whoosh();
            if (next.IsBare) {
                _blanket.Go(HeapX, 0f);
                yield return 0.2f;
                _shown = _shown with { IsBare = true };
                yield return 0.15f;
            } else {
                _blanket.Go(BoyX - 12f, BedY);
                yield return 0.12f;
                _shown = _shown with { IsBare = false, Chill = 0 };
                yield return 0.2f;
            }
            _sounds.Thud(0.5f);
            if (next.IsBare && !next.IsFloating) _shown = _shown with { Chill = next.Chill };
        }
        private IEnumerable<float> Tickles(Tooth next) {
            Vector2 head = _boy.At(_floor) + new Vector2(HeadX, -90f);
            for (int i = 0; i < 3; i++) {
                _feather.Put(head.X - 30f + i % 2 * 30f, _floor - head.Y, i % 2 * 0.3f);
                _sounds.Boing(0.6f + i * 0.1f);
                Poke(_boy);
                yield return 0.16f;
            }
            _shown = _shown with { Birds = Tooth.Nap };
            _dream.Kick(5f);
            _sounds.Cluck(0.8f);
            _feather.Go(900f, StandY);
            yield return 0.2f;
        }
        private IEnumerable<float> Blows(Tooth next) {
            _sounds.Tick();
            _wind.Target = next.IsWindy ? 1f : 0f;
            _shown = _shown with { IsWindy = next.IsWindy };
            if (next.IsWindy) _sounds.Whoosh();
            yield return 0.45f;
        }
        private IEnumerable<float> Takes(Tooth was, Tooth next) {
            if (!was.IsFloating) {
                for (int i = 0; i < 2; i++) {
                    _sounds.Creak();
                    Poke(_boy);
                    _tooth.Put(ToothX - 12f, BedY + 8f);
                    yield return 0.25f;
                }
                _tooth.Go(ToothX, BedY + 12f);
                foreach (float wait in WakesUp()) yield return wait;
                _end = next.End;
                yield break;
            }
            _sounds.Pop(0.4f);
            _tooth.Put(_carry.X, _floor - _carry.Y);
            foreach (float wait in Move(_tooth, 0.35f, Smooth, new Vector3(FairyX + 60f, FairyY + 230f, 0.2f))) yield return wait;
            _shown = _shown with { HasTooth = true };
            _sounds.Shine();
            Poke(_fairy);
            yield return 0.15f;
        }
        private IEnumerable<float> Pays(Tooth next) {
            _coin.Put(_carry.X, _floor - _carry.Y);
            foreach (float wait in Jump(_coin, ToothX, BedY + 14f, 0.25f, 50f)) yield return wait;
            _sounds.Ding();
            yield return 0.15f;
            if (!next.Won) {
                foreach (float wait in WakesUp()) yield return wait;
                _end = next.End;
                _coin.Put(-300f, 0f);
                yield break;
            }
            _boy.Go(BoyX, BedY);
            _sounds.Whoosh();
            yield return 0.5f;
            _blanket.Go(BoyX - 12f, BedY);
            _shown = next with { End = null, IsBare = false, IsWindy = false, Air = 0 };
            yield return 0.35f;
            _end = next.End;
            _shown = next with { IsBare = false, IsWindy = false };
            _sounds.Tada();
        }
        private IEnumerable<float> WakesUp() {
            _dream.Target = 0f;
            _sounds.Pop();
            _particles.Burst(Spot(600f, 770f), 16, 320f, 0.6f, 12f, Palette.Cream);
            yield return 0.15f;
            _sits = true;
            _sounds.Boing();
            _shake = 8f;
            yield return 0.35f;
        }
        private IEnumerable<float> Listens(Tooth next) {
            _shell.Put(_carry.X, _floor - _carry.Y - 36f);
            _sounds.Wave();
            yield return 0.5f;
            _shell.Go(430f, -8f);
            _wet.Target = 1f;
            _sounds.Splash();
            yield return 0.4f;
            foreach (float wait in WakesUp()) yield return wait;
            _end = next.End;
        }
        private IEnumerable<float> Smells(Tooth next) {
            _pizza.Put(_carry.X, _floor - _carry.Y - 42f);
            _chews = true;
            for (int i = 0; i < 3; i++) {
                _sounds.Pop(-0.4f);
                Poke(_boy);
                yield return 0.18f;
            }
            _end = next.End;
            _dream.Target = 0f;
            for (int i = 0; i < 2; i++) {
                _sounds.Crack();
                _particles.Burst(Spot(640f, BedY + 60f), 9, 240f, 0.9f, 10f, Color.White, 160f);
                yield return 0.25f;
            }
            _chews = false;
        }
        private IEnumerable<float> Kicks(Tooth next) {
            _wiggle = 1f;
            for (int i = 0; i < 3; i++) {
                _sounds.Boing(0.5f + i * 0.15f);
                yield return 0.14f;
            }
            _wiggle = 0f;
            _chases = true;
            foreach (float wait in Move(_fairy, 0.25f, In, new Vector3(390f, 330f, 0f))) yield return wait;
            _end = next.End;
            _sounds.Thud();
            _sounds.Shriek(0.3f);
            _shake = 16f;
            _particles.Burst(Spot(330f, 360f), 14, 380f, 0.6f, 11f, Palette.LavaHot);
            foreach (float wait in Move(_fairy, 0.3f, Out, new Vector3(470f, 560f, -0.5f))) yield return wait;
        }
        private IEnumerable<float> Quits(Tooth next) {
            _fairy.Put(_carry.X, _floor - _carry.Y - 160f);
            _sounds.Whoosh();
            foreach (float wait in Move(_fairy, 0.3f, In, new Vector3(WindowAt.X, _floor - WindowAt.Y - 60f, 0f))) yield return wait;
            _end = next.End;
            _sounds.Lurk();
            yield return 0.3f;
        }

        private IEnumerable<float> Leaves(Tooth next) {
            _isUp = true;
            _chases = true;
            _sounds.Whoosh();
            foreach (float wait in Move(_boy, 0.6f, In, new Vector3(WindowAt.X, 740f, -0.3f))) yield return wait;
            _end = next.End;
            _isUp = _chases = false;
            _dream.Target = 0f;
            _sounds.Shriek(0.4f);
            yield return 0.3f;
        }
        private IEnumerable<float> Falls(Tooth next) {
            yield return 0.1f;
            _isUp = true;
            _sounds.Whoosh();
            foreach (float wait in Move(_boy, 0.25f, In, new Vector3(BoyX, BedY, 0f))) yield return wait;
            _isUp = false;
            _shown = _shown with { Air = 0 };
            _sounds.Boom();
            _shake = 18f;
            foreach (float wait in WakesUp()) yield return wait;
            _end = next.End;
        }
        private IEnumerable<float> Freezes(Tooth next) {
            _shown = _shown with { Chill = Tooth.Chilly };
            for (int i = 0; i < 3; i++) {
                _sounds.Spark();
                yield return 0.15f;
            }
            foreach (float wait in WakesUp()) yield return wait;
            _end = next.End;
        }
        private IEnumerable<float> Dawns(Tooth next) {
            _dawn.Target = 1f;
            _sounds.Shine();
            yield return 0.8f;
            _sounds.Cluck(0.3f);
            foreach (float wait in WakesUp()) yield return wait;
            _end = next.End;
        }

        private float _turn, _wiggle;
        private bool _sits, _isUp, _chews, _chases;
    }
}
