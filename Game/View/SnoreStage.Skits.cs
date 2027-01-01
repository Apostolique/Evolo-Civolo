using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class SnoreStage {
        /// <summary>What the player did, then the breath that comes with it.</summary>
        protected override IEnumerable<float> Act(Hush move, Snore was, Snore next) {
            bool goesOut = was.BreathesOut;
            switch (move) {
                case Hush.Window:
                    _window.Target = next.WindowIsOpen ? 1f : 0f;
                    _sounds.Creak();
                    yield return 0.35f;
                    _sounds.Thud(0.5f);
                    break;
                case Hush.Lamp:
                    _sounds.Tick();
                    _lamp.Target = next.LampIsOn ? 1f : 0f;
                    yield return 0.3f;
                    break;
                case Hush.Pin:
                    _sounds.Crack();
                    _shown = _shown with { NoseIsPinned = true };
                    Poke(_head);
                    yield return 0.3f;
                    break;
                case Hush.Pillow:
                    Carried(_pillow);
                    _sounds.Whoosh();
                    _shown = _shown with { PillowIsUnder = next.PillowIsUnder };
                    _head.Go(HeadX, next.PillowIsUnder ? 334f : 292f, next.PillowIsUnder ? -0.22f : 0f);
                    _pillow.Go(next.PillowIsUnder ? 742f : 185f, next.PillowIsUnder ? 246f : 300f);
                    _mouth.Target = next.PillowIsUnder ? 0.12f : 1f;
                    yield return 0.4f;
                    _sounds.Pop(-0.5f);
                    break;
                case Hush.Harmonica when next.IsPlaying:
                    Carried(_harmonica);
                    _harmonica.Go(Lips.X + 6f, _floor - Lips.Y + 16f, -0.15f);
                    yield return 0.3f;
                    _shown = _shown with { IsPlaying = true };
                    _sounds.Pop(0.2f);
                    break;
                case Hush.Sock or Hush.Clock or Hush.Harmonica:
                    foreach (float wait in Over(move, goesOut, next)) yield return wait;
                    yield break;
                case Hush.Smother:
                    foreach (float wait in Feathers(goesOut, next)) yield return wait;
                    yield break;
                case Hush.Shove:
                    foreach (float wait in RollsOver(next)) yield return wait;
                    yield break;
            }
            foreach (float wait in Breathes(goesOut, next)) yield return wait;

            if (next.End == SnoreEnding.HotAir) {
                _belly.Target = 1.6f;
                for (int i = 0; i < 4; i++) {
                    _sounds.Creak();
                    _belly.Target += 0.25f;
                    _shake = 4f + i * 2f;
                    yield return 0.28f;
                }
                _sounds.Boing(-0.4f);
                _end = next.End;
                _balloon = 0f;
                for (; _balloon < 1f; _balloon += 1f / 50f) yield return 1f / 60f;
                _sounds.Thud(0.2f);
                _shake = 6f;
            } else if (next.End == SnoreEnding.HowlAlong) {
                _end = next.End;
                _sounds.Tune();
                yield return 0.8f;
                _sounds.Boo();
                yield return 0.8f;
                _sounds.Boo();
                _shake = 5f;
            } else if (next.End == SnoreEnding.Lullaby) {
                _sounds.Tune();
                yield return 1.5f;
                _end = next.End;
                _sounds.Shine();
            } else if (next.End == SnoreEnding.RiseAndShine) {
                _dawn.Target = 1f;
                _sounds.Cluck();
                yield return 1f;
                _end = next.End;
                _sounds.Beep();
                _shake = 6f;
                yield return 0.3f;
                _sounds.Beep();
            }
        }

        private void Carried(Thing thing) => thing.Put(_carry.X, _floor - _carry.Y);

        private IEnumerable<float> Breathes(bool goesOut, Snore next) {
            if (next.IsMusic) _sounds.Tune();
            else if (goesOut) _sounds.SnoreOut();
            else _sounds.SnoreIn();
            _belly.Target = goesOut ? 0f : 1f;
            _shake = next.PillowIsUnder ? 1.5f : 4f;
            for (int i = 0; i < 14; i++) {
                if (!next.IsMusic) {
                    for (int j = 0; j < (next.PillowIsUnder ? 1 : 3); j++) Breath(goesOut, 1.2f);
                }
                yield return 0.03f;
            }
        }

        /// <summary>Something that isn't air.</summary>
        private IEnumerable<float> Over(Hush move, bool goesOut, Snore next) {
            Thing thing = move == Hush.Sock ? _sock : move == Hush.Clock ? _clock : _harmonica;
            Carried(thing);
            if (move == Hush.Clock) thing.Y.Set(thing.Y.Value - 46f);
            _shown = _shown with { HasSock = _shown.HasSock && move != Hush.Sock };
            _inHand = move;
            thing.Go(Lips.X, _floor - Lips.Y + 40f, 0f);
            yield return 0.3f;
            foreach (float wait in Breathes(goesOut, next)) if (wait > 0f) { yield return 0.015f; }

            if (!goesOut) {
                _sounds.Pop(-0.6f);
                foreach (float wait in Move(thing, 0.16f, In, new Vector3(Lips.X, _floor - Lips.Y - (move == Hush.Sock ? -24f : 20f), 0.5f))) yield return wait;
                _end = next.End;
                _shake = 8f;
                _sounds.Ribbit(-0.7f);
                yield return 0.5f;
                if (move == Hush.Harmonica) _sounds.Tune();
                else if (move == Hush.Clock) _sounds.Ding();
                else _sounds.Shriek(-0.5f);
                yield break;
            }

            _sounds.Whoosh();
            if (move == Hush.Harmonica) {
                foreach (float wait in Move(thing, 0.4f, Linear, new Vector3(560f, 1035f, -1.3f - MathF.Tau))) yield return wait;
                _end = next.End;
                thing.A.Set(-1.3f);
                _hole.Target = 1f;
                _sounds.Boom();
                _shake = 16f;
                _particles.Burst(thing.At(_floor), 24, 480f, 1f, 13f, Palette.Cream, 900f);
                yield break;
            }
            foreach (float wait in Move(thing, 0.34f, Out, new Vector3(move == Hush.Sock ? 640f : 600f, 905f, 2f))) yield return wait;
            _sounds.Thud(0.3f);
            _shake = 7f;
            if (move == Hush.Clock) {
                _end = next.End;
                thing.Go(600f, 872f);
                for (int i = 0; i < 3; i++) {
                    _sounds.Beep(0.2f);
                    yield return 0.3f;
                }
                yield break;
            }
            thing.Go(552f, 906f, 1.4f);
            // Down it comes.
            _shown = _shown with { HarmonicaIsDown = true };
            foreach (float wait in Jump(_harmonica, 430f, 432f, 0.5f, 130f, 0.1f + MathF.Tau)) yield return wait;
            _harmonica.A.Set(0.1f);
            _sounds.Boing(0.2f);
            _belly.Kick(-3f);
            yield return 0.2f;
        }

        private IEnumerable<float> Feathers(bool goesOut, Snore next) {
            Carried(_pillow);
            _pillow.Go(Lips.X - 20f, _floor - Lips.Y + 30f, 0.1f);
            _sounds.Pop(-0.4f);
            yield return 0.4f;
            if (!goesOut) {
                foreach (float wait in Breathes(false, next)) yield return wait;
                for (int i = 0; i < 3; i++) {
                    _sounds.SnoreIn();
                    _belly.Target = 1f + 0.25f * i;
                    Poke(_head);
                    yield return 0.3f;
                }
            }
            _end = next.End;
            _sounds.Boom();
            _shake = goesOut ? 12f : 26f;
            _belly.Target = 0f;
            for (int i = 0; i < 90; i++) _particles.Add(Lips, new Vector2(Particles.Range(-700f, 700f), Particles.Range(-1100f, -100f)), Particles.Range(1.5f, 3f), Particles.Range(8f, 14f), i % 4 == 0 ? Palette.Hex(0xBBD7F5) : Color.White, 300f, 1.6f);
            yield return 0.4f;
            if (goesOut) {
                _pillow.Go(880f, 470f, 0.5f);
                _sounds.Whoosh();
                yield return 0.2f;
                _sounds.Thud();
            }
        }
        private IEnumerable<float> RollsOver(Snore next) {
            for (int i = 0; i < 3; i++) {
                Poke(_head);
                _sounds.Creak();
                _shake = 4f;
                yield return 0.22f;
            }
            _sounds.Whoosh();
            _end = next.End;
            _head.Go(742f, 330f, -0.1f);
            yield return 0.25f;
            _sounds.Thud(-0.3f);
            _shake = 14f;
            yield return 0.4f;
            _sounds.SnoreOut();
        }

        private Hush? _inHand;
        /// <summary>How far he floated up.</summary>
        private float _balloon = 1f;
    }
}
