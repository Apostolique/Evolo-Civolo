using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Mood = GameProject.ParcelSprites.Mood;

namespace GameProject {
    public partial class ShadowStage {
        protected override IEnumerable<float> Act(Prop move, Shadow was, Shadow next) {
            IEnumerable<float> skit = move switch {
                Prop.Boot => Puts(_boot, 66f, next, was with { HasBoot = true }),
                Prop.Gloves => Puts(_gloves, 56f, next, was with { HasGloves = true }),
                Prop.Duster => Puts(_duster, 96f, next, was with { HasDuster = true }),
                Prop.Near => Drags(next),
                Prop.Light => was.IsClear ? Darkens() : Lights(was, next),
                Prop.Go => Goes(was, next),
                _ => Climbs(next),
            };
            foreach (float wait in skit) yield return wait;
            if (next.End == ShadowEnding.LightSleeper) {
                _isUp = true;
                _mood = Mood.Cross;
                _sounds.Meow(-0.3f);
                _shake = 8f;
                yield return 0.35f;
                foreach (float wait in Pounces()) yield return wait;
                _end = next.End;
            } else if (next.End == ShadowEnding.BlessYou) {
                _shown = _shown with { Tickle = was.Tickle };
                yield return 0.25f;
                foreach (float wait in Sneezes()) yield return wait;
                _isUp = true;
                _mood = Mood.Cross;
                _sounds.Meow(-0.3f);
                yield return 0.3f;
                foreach (float wait in Pounces()) yield return wait;
                _end = next.End;
            }
        }

        private IEnumerable<float> Puts(Thing who, float middle, Shadow next, Shadow soon) {
            who.Put(_carry.X, _floor - _carry.Y - middle);
            _shown = soon with { IsStirring = false, Tickle = next.End == ShadowEnding.BlessYou ? soon.Tickle : next.Tickle };
            _boot.Go(_shown.HasBoot ? StoolX : 630f, _shown.HasBoot ? SeatY : RailY);
            if (_shown.HasGloves) _gloves.Go(StoolX + (_shown.HasBoot ? 22f : 0f), SeatY + (_shown.HasBoot ? 126f : 0f));
            if (_shown.HasDuster) _duster.Go(StoolX + (_shown.HasBoot ? 50f : 0f), SeatY + (_shown.HasGloves && !_shown.HasBoot ? 24f : 0f), 0.5f);
            yield return 0.22f;
            if (who == _boot) {
                _sounds.Thud(0.2f);
                _shake = 9f;
                foreach (float wait in Stirs()) yield return wait;
            } else if (who == _duster) {
                _sounds.Whoosh();
                _particles.Burst(Spot(StoolX + 40f, 300f), 16, 260f, 1.1f, 9f, Palette.Hex(0x3F9BE0), 120f);
                yield return 0.25f;
                if (next.End == null) {
                    Poke(_mouse);
                    _sounds.Shriek(0.9f);
                    yield return 0.25f;
                }
            } else {
                _sounds.Pop(-0.2f);
                yield return 0.12f;
            }
        }
        private IEnumerable<float> Stirs() {
            _peek.Target = 1f;
            Poke(_cat);
            _sounds.Meow(-0.6f);
            yield return 0.3f;
        }
        private IEnumerable<float> Drags(Shadow next) {
            _sounds.Creak();
            _shown = _shown with { IsNear = true };
            _shake = 5f;
            foreach (float wait in Move(_lamp, 0.45f, Smooth, new Vector3(NearX, 0f, 0f))) yield return wait;
            _sounds.Thud(0.4f);
            _shake = 8f;
            foreach (float wait in Stirs()) yield return wait;
        }
        private IEnumerable<float> Pounces() {
            _sounds.Whoosh();
            _runs = true;
            foreach (float wait in Jump(_cat, MouseX - 190f, 0f, 0.3f, 110f)) yield return wait;
            _runs = false;
            _sounds.Thud();
            _shake = 12f;
        }
        private IEnumerable<float> Sneezes() {
            for (int i = 0; i < 2; i++) {
                _sounds.Shriek(0.5f + i * 0.25f);
                yield return 0.18f;
            }
            _sneezes = true;
            _sounds.Crack();
            _shake = 10f;
            _particles.Burst(_mouse.At(_floor) - new Vector2(40f, 60f), 16, 380f, 0.6f, 9f, Palette.Hex(0xBFE3F5));
            yield return 0.2f;
            _sneezes = false;
            _shown = _shown with { Tickle = 0 };
        }

        private IEnumerable<float> Lights(Shadow was, Shadow next) {
            _sounds.Tick();
            _light.Target = 1f;
            yield return 0.35f;
            _isUp = true;
            _mood = Mood.Awake;
            _peek.Target = 0f;
            Poke(_cat);
            _sounds.Meow();
            yield return 0.45f;
            if (next.IsClear) {
                _mood = Mood.Shocked;
                for (int i = 0; i < 3; i++) {
                    _sounds.Ribbit(-0.6f);
                    _shake = 12f;
                    yield return 0.2f;
                }
                _sounds.Meow(0.6f);
                _runs = true;
                foreach (float wait in Jump(_cat, 420f, 0f, 0.2f, 90f)) yield return wait;
                foreach (float wait in Move(_cat, 0.4f, In, new Vector3(-320f, 0f, 0f))) yield return wait;
                _runs = _isUp = false;
                _shown = next with { Tickle = was.Tickle };
                if (was.Tickle > 0) {
                    // It can sneeze as loud as it likes now.
                    yield return 0.15f;
                    foreach (float wait in Sneezes()) yield return wait;
                }
                _sounds.Tada();
                yield return 0.2f;
                yield break;
            }

            switch (next.End) {
                case ShadowEnding.ToyBreed or ShadowEnding.Limelight:
                    _sounds.Ribbit(0.9f);
                    yield return 0.3f;
                    foreach (float wait in Pounces()) yield return wait;
                    break;
                case ShadowEnding.WakeUpCall:
                    for (int i = 0; i < 3; i++) {
                        _sounds.Cluck(0.2f + i * 0.2f);
                        yield return 0.15f;
                    }
                    _dawn.Target = 1f;
                    yield return 0.3f;
                    break;
                case ShadowEnding.BirdWatching:
                    _sounds.Cluck(0.7f);
                    yield return 0.15f;
                    _sounds.Whoosh();
                    _mood = Mood.Happy;
                    foreach (float wait in Jump(_cat, 330f, 430f, 0.35f, 120f)) yield return wait;
                    _sounds.Thud(0.3f);
                    _shake = 10f;
                    break;
                case ShadowEnding.PussInBoot:
                    _mood = Mood.Happy;
                    foreach (float wait in Jump(_cat, StoolX - 110f, 0f, 0.45f, 60f)) yield return wait;
                    _sounds.Meow(0.3f);
                    break;
                case ShadowEnding.PeaCocky:
                    for (int i = 0; i < 3; i++) {
                        _sounds.Pop(0.2f);
                        yield return 0.1f;
                    }
                    break;
                case ShadowEnding.TurkeyDinner:
                    _sounds.Ding();
                    break;
                default:
                    _sounds.Chime(3);
                    break;
            }
            _end = next.End;
            _isUp = false;
            yield return 0.3f;
        }
        private IEnumerable<float> Darkens() {
            _sounds.Tick();
            _light.Target = 0f;
            yield return 0.3f;
            _shown = _shown with { IsDark = true };
        }

        private IEnumerable<float> Goes(Shadow was, Shadow next) {
            _mouse.Put(MathF.Min(_carry.X, MouseX), 0f);
            if (!was.IsClear) {
                _scurries = true;
                _goal = 200f;
                _sounds.Creak();
                foreach (float wait in Move(_mouse, 0.35f, Linear, new Vector3(300f, 0f, 0f))) yield return wait;
                _scurries = false;
                _isUp = true;
                _mood = Mood.Happy;
                _sounds.Meow();
                _cat.Go(300f, 0f);
                yield return 0.2f;
                _end = next.End;
                _isUp = false;
                _sounds.Shriek(0.9f);
                yield return 0.3f;
                yield break;
            }
            _mouse.Put(MouseX, 0f);
            if (next.End == ShadowEnding.CatCameBack) {
                // In front of the lamp, it makes a big one of its own.
                _isCrossing = true;
                _sounds.Whoosh();
                yield return 0.7f;
                _sounds.Meow(0.2f);
                _runs = true;
                _mood = Mood.Happy;
                _cat.Put(-300f, 0f);
                foreach (float wait in Move(_cat, 0.4f, Out, new Vector3(300f, 0f, 0f))) yield return wait;
                _runs = _isCrossing = false;
                _end = next.End;
                _sounds.Shriek(0.9f);
                _shake = 10f;
                yield return 0.3f;
                yield break;
            }
            _scurries = true;
            _goal = -100f;
            foreach (float wait in Move(_mouse, 0.45f, Linear, new Vector3(CheeseX + 90f, 0f, 0f))) yield return wait;
            _scurries = false;
            _sounds.Chime(5);
            _end = next.End;
            _cheese.Go(330f, 0f);
            _mouse.Go(330f, 52f);
            yield return 0.35f;
            _sounds.Tada();
        }
        private IEnumerable<float> Climbs(Shadow next) {
            _mouse.Put(_carry.X, _floor - _carry.Y - 46f);
            foreach (float wait in Jump(_mouse, StoolX, SeatY, 0.25f, 50f)) yield return wait;
            _sounds.Pop();
            _isCrossing = true;
            _light.Target = 1f;
            _sounds.Tick();
            yield return 0.4f;
            _isUp = true;
            _mood = Mood.Happy;
            _sounds.Meow(0.3f);
            yield return 0.4f;
            _runs = true;
            foreach (float wait in Move(_cat, 0.35f, Out, new Vector3(StoolX - 190f, 0f, 0f))) yield return wait;
            _runs = _isUp = _isCrossing = false;
            _end = next.End;
            _sounds.Chime(4);
        }

        private Mood _mood;
        private float _goal;
        /// <summary>She's awake, before it's over.</summary>
        private bool _isUp;
        private bool _runs, _sneezes, _scurries, _isCrossing, _isLit;
    }
}
