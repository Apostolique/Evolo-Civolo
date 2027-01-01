using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using static GameProject.PrisonSprites;

namespace GameProject {
    public partial class PrisonStage {
        protected override IEnumerable<float> Act(Sob move, Prison was, Prison next) {
            _mood = null;
            _prop = null;
            IEnumerable<float> skit = move switch {
                Sob.Toe => Toe(next),
                Sob.Plug => Plug(next),
                Sob.Bowl => Bowls(next),
                Sob.Unplug => Unplug(was, next),
                Sob.Feather => Tickles(next),
                Sob.Hair => Plucks(next),
                Sob.Photo => Looks(next),
                Sob.Onion => Sniffs(next),
                Sob.Sting => Stings(next),
                Sob.Mom => Shares(next),
                Sob.Rat => Steals(next),
                Sob.Unlock => Unlocks(next),
                _ => Opens(next),
            };
            foreach (float wait in skit) yield return wait;
            _mood = null;
            _prop = null;
            if (next.End == null) yield break;
            foreach (float wait in Ends(next)) yield return wait;
        }

        /// <summary>The water comes up, or it all goes down the hole.</summary>
        private IEnumerable<float> Cries(Prison next) {
            _mood = Mood.Crying;
            _cries = 1f;
            _sounds.Shriek(-0.5f);
            _sounds.Rain();
            yield return 0.3f;
            if (next.IsPlugged) {
                _shown = _shown with { Level = next.Level };
                _water.Target = HeightOf(next.Level);
                _sounds.Wave();
                yield return 0.85f;
            } else {
                _gulp = 1.3f;
                yield return 0.4f;
                _sounds.Ribbit(-0.6f);
                yield return 0.5f;
            }
        }

        private IEnumerable<float> Toe(Prison next) {
            _ball.Put(_carry.X, _floor - _carry.Y - 50f);
            Vector2 toe = ManAt + new Vector2(16f, 0f);
            foreach (float wait in Move(_ball, 0.12f, Linear, new Vector3(toe.X, 210f, 0f))) yield return wait;
            foreach (float wait in Move(_ball, 0.16f, In, new Vector3(toe.X, 12f, 0f))) yield return wait;
            _sounds.Thud(-0.3f);
            _shake = 14f;
            _mood = Mood.Shocked;
            yield return 0.25f;
            _sounds.Shriek();
            Poke(_man);
            foreach (float wait in Rolls(DrainX)) yield return wait;
            _sounds.Bong();
            _shake = 8f;
            _shown = _shown with { IsPlugged = true };
            foreach (float wait in Cries(next)) yield return wait;
        }
        private IEnumerable<float> Rolls(float x) {
            _sounds.Lurk();
            float length = MathF.Max(0.2f, MathF.Abs(x - _ball.X.Value) / 420f);
            foreach (float wait in Move(_ball, length, Smooth, new Vector3(x, 0f, 0f))) yield return wait;
        }
        private IEnumerable<float> Plug(Prison next) {
            _ball.Put(_carry.X, MathF.Max(0f, _floor - _carry.Y - 50f));
            foreach (float wait in Move(_ball, 0.18f, In, new Vector3(DrainX, 0f, 0f))) yield return wait;
            _sounds.Bong();
            _shake = 8f;
            _shown = next with { End = null };
            yield return 0.25f;
        }
        private IEnumerable<float> Unplug(Prison was, Prison next) {
            _sounds.Creak();
            if (next.End == null) {
                foreach (float wait in Move(_ball, 0.45f, Smooth, new Vector3(DrainX - 90f, 90f, 0f), new Vector3(BallX, 0f, 0f))) yield return wait;
                _sounds.Thud();
                _shown = next;
                yield break;
            }
            foreach (float wait in Move(_ball, 0.3f, Smooth, new Vector3(DrainX - 190f, 0f, 0f))) yield return wait;
            _sounds.Pop(-0.8f);
            _mood = Mood.Shocked;
            _gulp = 2.5f;
            yield return 0.2f;
            _sounds.Wave();
            _water.Target = 0f;
            _shown = _shown with { Level = 0 };
            foreach (float wait in Move(_man, 0.5f, Smooth, new Vector3(DrainX, 0f, 0f))) yield return wait;
            _sounds.Ribbit(-0.8f);
            foreach (float wait in Move(_man, 0.35f, In, new Vector3(DrainX, -96f, 0f))) yield return wait;
        }
        private IEnumerable<float> Bowls(Prison next) {
            _ball.Put(_carry.X, _floor - _carry.Y - 50f);
            _sounds.Whoosh();
            foreach (float wait in Move(_ball, 0.16f, In, new Vector3(DoorX, HallY + 70f, 0f))) yield return wait;
            _sounds.Crack();
            _sounds.Boom();
            _shake = 20f;
            _particles.Burst(Spot(DoorX, HallY + 116f), 30, 560f, 0.9f, 13f, Palette.Hex(0xA8633F), 900f);
            _end = next.End;
            _mood = Mood.Shocked;
            foreach (float wait in Jump(_ball, GuardX - 20f, HallY, 0.2f, 20f)) yield return wait;
            _sounds.Thud();
            yield return 0.15f;
            _sounds.Shriek();
            foreach (float wait in Move(_man, 0.3f, In, new Vector3(DoorX - 96f, HallY + 116f, MathF.PI / 2f))) yield return wait;
            _sounds.Thud(-0.3f);
            _shake = 14f;
        }

        private IEnumerable<float> Tickles(Prison next) {
            _shown = _shown with { FeatherIsUsed = true };
            _mood = Mood.Laughing;
            _prop = Sob.Feather;
            for (int i = 0; i < 4; i++) {
                _sounds.Cluck(0.3f + i * 0.1f);
                Poke(_man);
                yield return 0.16f;
            }
            foreach (float wait in Cries(next)) yield return wait;
        }
        private IEnumerable<float> Plucks(Prison next) {
            _shown = _shown with { HairIsUsed = true };
            _sounds.Boing(0.5f);
            _mood = Mood.Shocked;
            Poke(_man);
            _particles.Burst(NoseAt, 8, 260f, 0.4f, 7f, Palette.Cream);
            yield return 0.35f;
            foreach (float wait in Cries(next)) yield return wait;
        }
        private IEnumerable<float> Looks(Prison next) {
            _shown = _shown with { PhotoIsUsed = true };
            _prop = Sob.Photo;
            _mood = Mood.Happy;
            _sounds.Tune();
            yield return 0.55f;
            _mood = Mood.Sad;
            yield return 0.3f;
            foreach (float wait in Cries(next)) yield return wait;
        }
        private IEnumerable<float> Sniffs(Prison next) {
            _shown = _shown with { OnionIsUsed = true };
            _prop = Sob.Onion;
            _mood = Mood.Sore;
            _sounds.Sizzle();
            yield return 0.4f;
            foreach (float wait in Cries(next)) yield return wait;
        }
        private IEnumerable<float> Stings(Prison next) {
            _shown = _shown with { OnionIsUsed = true };
            _sounds.Whoosh();
            _particles.Burst(_guard.At(_floor) - new Vector2(20f, 165f), 16, 260f, 0.7f, 12f, Palette.Hex(0xD9A0C0), 300f);
            _sounds.Sizzle();
            Poke(_guard);
            _shown = _shown with { Blind = next.Blind };
            yield return 0.3f;
            _sounds.Shriek(-0.7f);
            yield return 0.45f;
        }
        private IEnumerable<float> Shares(Prison next) {
            _shown = _shown with { PhotoIsUsed = true };
            _prop = Sob.Mom;
            _sounds.Tune();
            yield return 0.7f;
            _sounds.Creak();
            _door.Target = 1f;
            yield return 0.25f;
            foreach (float wait in Jump(_guard, _man.X.Value + 92f, MathF.Max(0f, HeightOf(next.Level) - 150f), 0.55f, 60f)) yield return wait;
            _sounds.Thud();
        }

        private IEnumerable<float> Steals(Prison next) {
            _isOut = true;
            _sounds.Beep(0.7f);
            float up = HatchY - 26f - Water;
            foreach (float wait in Jump(_rat, DoorX, up, 0.35f, 60f)) yield return wait;
            _sounds.Tick();
            yield return 0.15f;
            foreach (float wait in Jump(_rat, HookX - 34f, HookY - 40f - Water, 0.25f, 30f)) yield return wait;
            _sounds.Ding();
            _isHolding = true;
            yield return 0.15f;
            if (next.End == null) {
                foreach (float wait in Jump(_rat, DoorX, up, 0.25f, 20f)) yield return wait;
                foreach (float wait in Jump(_rat, RatX, 0f, 0.35f, 60f)) yield return wait;
                _sounds.Pop();
            } else {
                _end = next.End;
                _sounds.Horn();
                foreach (float wait in Jump(_rat, DoorX + 14f, up, 0.25f, 20f)) yield return wait;
                _sounds.Beep(0.9f);
            }
            _isHolding = _isOut = false;
        }
        private IEnumerable<float> Unlocks(Prison next) {
            _sounds.Ding();
            _particles.Burst(Target(Sob.Unlock).At, 12, 280f, 0.5f, 8f, Palette.LavaHot, 500f);
            yield return 0.15f;
            _sounds.Crack();
            _shown = next with { End = null };
            _mood = Mood.Happy;
            Poke(_man);
            yield return 0.4f;
        }
        private IEnumerable<float> Opens(Prison next) {
            _shown = _shown with { HasKey = false };
            _sounds.Ding();
            foreach (float wait in Move(_man, 0.45f, Smooth, new Vector3(636f, 0f, 0f))) yield return wait;
            _sounds.Creak();
            _door.Target = 1f;
            _end = next.End;
            yield return 0.25f;
            _sounds.Horn();
            foreach (float wait in Move(_guard, 0.25f, Smooth, new Vector3(DoorX + 36f, HallY, 0f))) yield return wait;
        }

        private IEnumerable<float> Ends(Prison next) {
            switch (next.End) {
                case PrisonEnding.SmoothSailing:
                    _sounds.Whoosh();
                    foreach (float wait in Move(_bowl, 0.5f, Smooth, new Vector3(WindowX, 0f, 0f))) yield return wait;
                    _sounds.Splash();
                    _end = next.End;
                    yield return 0.3f;
                    _sounds.Tada();
                    break;
                case PrisonEnding.Anchored:
                    _end = next.End;
                    _sounds.Bong();
                    yield return 0.3f;
                    _sounds.Ribbit(-0.5f);
                    yield return 0.3f;
                    _sounds.Ribbit(-0.3f);
                    break;
                case PrisonEnding.DownTheDrain:
                    _end = next.End;
                    _gulp = 1f;
                    _sounds.Ribbit(-0.8f);
                    yield return 0.4f;
                    break;
                case PrisonEnding.RunDry:
                    _end = next.End;
                    yield return 0.3f;
                    _particles.Add(FaceAt + new Vector2(20f, 0f), new Vector2(40f, -60f), 1f, 9f, Palette.WaterLight, 500f);
                    _sounds.Pop(0.6f);
                    yield return 0.4f;
                    break;
                case PrisonEnding.Flushed or PrisonEnding.ShoulderToCryOn:
                    _end = next.End;
                    _sounds.Boo();
                    yield return 0.3f;
                    break;
                case PrisonEnding.RiseAndShine:
                    _end = next.End;
                    _dawn.Target = 1f;
                    _sounds.Cluck(0.2f);
                    yield return 0.25f;
                    _sounds.Cluck(0.5f);
                    yield return 0.5f;
                    _sounds.Ding();
                    break;
                default:
                    yield return 0.3f;
                    break;
            }
        }

        private Mood? _mood;
        /// <summary>What he's holding for now.</summary>
        private Sob? _prop;
        private bool _isOut, _isHolding;
    }
}
