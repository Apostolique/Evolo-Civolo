using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class PortraitStage {
        protected override IEnumerable<float> Act(Pose move, Portrait was, Portrait next) {
            IEnumerable<float> skit = move switch {
                Pose.Honk => Honks(was, next),
                Pose.Rattle => Rattles(),
                Pose.Bone => Fetches(next),
                Pose.BoneBaby => Teethes(next),
                Pose.Cheese => Climbs(next),
                Pose.CheeseDog => Reeks(next),
                Pose.Tickle => Tickles(),
                Pose.Snap => Snaps(next),
                _ => Turns(next),
            };
            foreach (float wait in skit) yield return wait;
            if (next.End is not null and not PortraitEnding.Underexposed) yield break;

            if (was.Wake > 0 && next.Wake == 0) _sounds.SnoreIn();
            if (was.Chew > 0 && next.Chew == 0) _sounds.Ribbit(-0.3f);
            if (was.Mouse > 0 && next.Mouse == 0) {
                // There's nothing left to eat up there.
                _isOut = true;
                _sounds.Shriek(0.8f);
                foreach (float wait in Jump(_mouse, 1180f, 0f, 0.4f, 60f)) yield return wait;
                _isOut = false;
            }
            if (next.End == null) yield break;
            _dusk.Target = 1f;
            _sounds.Lurk();
            yield return 0.5f;
            _end = next.End;
            yield return 0.4f;
        }

        private IEnumerable<float> Honks(Portrait was, Portrait next) {
            for (int i = 0; i < 2; i++) {
                _squeeze = 1f;
                _sounds.Horn();
                _shake = 7f;
                _particles.Burst(_horn.At(_floor) + new Vector2(80f, -22f), 7, 240f, 0.4f, 9f, Palette.LavaHot);
                yield return 0.14f;
                _squeeze = 0f;
                yield return 0.08f;
            }
            if (next.End == PortraitEnding.JumpScare) {
                _isOut = true;
                _scared = true;
                _sounds.Shriek(0.6f);
                _shown = _shown with { Mouse = 0 };
                foreach (float wait in Jump(_mouse, KidX, 290f, 0.25f, 90f)) yield return wait;
                foreach (float wait in Jump(_mouse, BabyX, 245f, 0.2f, 70f)) yield return wait;
                foreach (float wait in Jump(_mouse, GrandpaX, 352f, 0.25f, 90f)) yield return wait;
                _end = next.End;
                _sounds.Shriek(-0.2f);
                _shake = 14f;
                _isOut = _scared = false;
                yield return 0.5f;
                yield break;
            }
            _lids.Target = 0f;
            _lids.Set(0f);
            _shown = _shown with { Wake = next.Wake };
            Poke(GrandpaX);
            _sounds.Boing(-0.2f);
            yield return 0.25f;
            if (was.HasRattle) {
                _shown = _shown with { HasRattle = false };
                _rattle.Put(BabyX + 50f, 170f);
                _rattle.Go(345f, ShelfY + 32f);
                _sounds.Whoosh();
            }
            Poke(BabyX);
            _sounds.Shriek(0.3f);
            yield return 0.25f;
        }
        private IEnumerable<float> Rattles() {
            _shown = _shown with { HasRattle = true };
            Poke(BabyX);
            for (int i = 0; i < 3; i++) {
                _sounds.Spark();
                _particles.Burst(Spot(BabyX + 60f, 220f), 4, 160f, 0.4f, 7f, Palette.LavaHot);
                yield return 0.14f;
            }
        }
        private IEnumerable<float> Fetches(Portrait next) {
            _sounds.Ribbit(-0.3f);
            Poke(DogX);
            yield return 0.12f;
            _shown = _shown with { Chew = next.Chew };
            _sounds.Crack();
            _particles.Burst(Spot(DogX + 90f, 60f), 7, 180f, 0.4f, 8f, Palette.Bone, 500f);
            yield return 0.3f;
        }
        private IEnumerable<float> Teethes(Portrait next) {
            _sounds.Pop();
            Poke(BabyX);
            _end = next.End;
            for (int i = 0; i < 3; i++) {
                _sounds.Crack();
                _particles.Burst(Spot(BabyX + 20f, 180f), 5, 180f, 0.4f, 7f, Palette.Bone, 500f);
                yield return 0.22f;
            }
        }
        private IEnumerable<float> Climbs(Portrait next) {
            _isWatching = true;
            _isOut = true;
            _mouse.Put(1120f, 0f);
            _sounds.Shriek(0.8f);
            foreach (float wait in Jump(_mouse, CameraX + 70f, 0f, 0.2f, 20f)) yield return wait;
            foreach (float wait in Move(_mouse, 0.25f, Linear, new Vector3(CameraX + 40f, 330f, 0f))) yield return wait;
            foreach (float wait in Jump(_mouse, CameraX + 10f, 442f, 0.15f, 30f)) yield return wait;
            _isOut = _isWatching = false;
            _shown = _shown with { Mouse = next.Mouse };
            _sounds.Ding();
            yield return 0.25f;
        }
        private IEnumerable<float> Reeks(Portrait next) {
            _sounds.Pop();
            Poke(DogX);
            yield return 0.35f;
            _sounds.Ribbit(-0.7f);
            _shake = 6f;
            _end = next.End;
            _particles.Burst(Spot(DogX - 100f, 70f), 18, 220f, 1.3f, 24f, new Color(Palette.Hex(0xA9C765), 0.8f));
            yield return 0.5f;
        }
        private IEnumerable<float> Tickles() {
            _giggles = true;
            for (int i = 0; i < 4; i++) {
                _sounds.Boing(0.5f + i % 2 * 0.2f);
                yield return 0.12f;
            }
            _shown = _shown with { IsLaughing = true };
            _giggles = false;
        }
        private IEnumerable<float> Snaps(Portrait next) {
            _sounds.Tick();
            yield return 0.12f;
            _sounds.Crack();
            _sounds.Shine();
            _flash = 1f;
            yield return 0.3f;
            _end = next.End;
            _shown = next;
            _photo.Target = 1f;
            _sounds.Whoosh();
            yield return 0.5f;
            if (next.Won) _sounds.Tada();
        }
        private IEnumerable<float> Turns(Portrait next) {
            _sounds.Creak();
            _turn.Target = 1f;
            yield return 0.4f;
            _sounds.Crack();
            _flash = 1f;
            yield return 0.3f;
            _end = next.End;
            _photo.Target = 1f;
            _sounds.Whoosh();
            yield return 0.4f;
        }

        private float _flash, _squeeze;
        private bool _isOut, _isWatching, _scared, _giggles;
    }
}
