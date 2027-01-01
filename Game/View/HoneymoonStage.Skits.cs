using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class HoneymoonStage {
        /// <summary>What the player did, then the two of them go a bit further if the light is on.</summary>
        protected override IEnumerable<float> Act(Romance move, Honeymoon was, Honeymoon next) {
            _moon.Target = next.Time / (float)Honeymoon.Length;
            IEnumerable<float> skit = move switch {
                Romance.Light => Switches(next),
                Romance.Can => Hides(),
                Romance.Toast => Explodes(next),
                Romance.Fill => Fills(),
                Romance.Douse or Romance.Splash or Romance.Short => Pours(move, next),
                Romance.Frog => Feeds(),
                Romance.Treat => Treats(next),
                _ => Undresses(),
            };
            foreach (float wait in skit) yield return wait;
            if (next.End is HoneymoonEnding.UnderPressure or HoneymoonEnding.ColdShower or HoneymoonEnding.MoodLighting or HoneymoonEnding.SlapHappy) yield break;

            // What changes by itself.
            _full.Target = next.Chewing * 0.5f;
            if (was.Chewing == 1 && next.Chewing == 0) _sounds.Ribbit(-0.2f);
            bool dresses = was.Barefoot == 1 && next.Barefoot == 0, wraps = next.IsWrapped && !was.IsWrapped;
            if (dresses || wraps) _sounds.Whoosh();
            _shown = _shown with { Chewing = next.Chewing, Barefoot = next.Barefoot, FireOut = next.FireOut };

            if (next.Place != was.Place) foreach (float wait in Flies(next.Place, next.End is HoneymoonEnding.ThreesACrowd or HoneymoonEnding.OldFlames)) yield return wait;
            if (next.End is HoneymoonEnding ending) foreach (float wait in Meets(ending)) yield return wait;
        }

        private void Carried(Thing thing, float drop) => thing.Put(_carry.X, _floor - _carry.Y - drop);
        private void Splashes(Vector2 at, int count) => _particles.Burst(at, count, 420f, 0.8f, 10f, Palette.Hex(0x6FC3F0), 900f);
        private void Together(Vector2 at, float tilt = 0f) {
            _groom.Go(at.X - 58f, at.Y - 14f, tilt);
            _bride.Go(at.X + 58f, at.Y + 22f, tilt);
        }

        private IEnumerable<float> Flies(int place, bool quick) {
            _sounds.Buzz(0.9f);
            Vector2 from = _places[place - 1], to = _places[place];
            for (float t = 0f; t < 1f; t += 1f / 36f) {
                Vector2 at = Vector2.Lerp(from, to, Smooth(t)) + new Vector2(0f, MathF.Sin(t * 13f) * 20f * (1f - t));
                Together(at, 0.1f);
                yield return 1f / 60f;
            }
            Together(to);
            if (!quick) yield return 0.25f;
        }

        private IEnumerable<float> Switches(Honeymoon next) {
            _sounds.Tick();
            _light.Target = next.LightIsOn ? 1f : 0f;
            _shown = _shown with { LightIsOn = next.LightIsOn };
            if (next.LightIsOn) _sounds.Buzz(-0.3f);
            yield return 0.3f;
        }
        private IEnumerable<float> Hides() {
            Carried(_can, 52f);
            _sounds.Whoosh();
            foreach (float wait in Jump(_can, TentX - 10f, 60f, 0.35f, 90f, -2f)) yield return wait;
            _shown = _shown with { CanIsGone = true };
            _sounds.Thud(0.2f);
            yield return 0.15f;
        }
        private IEnumerable<float> Explodes(Honeymoon next) {
            Carried(_can, 52f);
            foreach (float wait in Jump(_can, FireX, 20f, 0.3f, 60f, 0.4f)) yield return wait;
            for (int i = 0; i < 4; i++) {
                _sounds.Beep(0.2f + i * 0.2f);
                _can.X.Velocity += i % 2 == 0 ? 300f : -300f;
                _shake = 3f + i * 2f;
                yield return 0.16f;
            }
            _flash = 1f;
            _end = next.End;
            _shown = _shown with { CanIsGone = true };
            _sounds.Boom();
            _sounds.Roar();
            _shake = 34f;
            _particles.Burst(Spot(FireX, 90f), 46, 1000f, 1.2f, 18f, Palette.Lava, 300f);
            _particles.Burst(Spot(FireX, 90f), 24, 500f, 1.6f, 22f, new Color(Palette.Hex(0x6F6480), 0.8f), -60f, 20f);
            Together(_places[Math.Min(_shown.Place, 3)] + new Vector2(0f, 200f));
            yield return 0.5f;
        }
        private IEnumerable<float> Fills() {
            Carried(_bucket, 46f);
            foreach (float wait in Move(_bucket, 0.22f, Out, new Vector3(PondX - 30f, -18f, -0.5f))) yield return wait;
            _shown = _shown with { BucketIsFull = true };
            _sounds.Splash();
            Splashes(Spot(PondX - 30f, 20f), 14);
            Poke(_frog);
            yield return 0.2f;
            _bucket.Go(338f, -46f);
            yield return 0.3f;
        }
        private IEnumerable<float> Pours(Romance move, Honeymoon next) {
            Carried(_bucket, 46f);
            Vector2 at = Target(move).At;
            foreach (float wait in Move(_bucket, 0.24f, Out, new Vector3(at.X + (move == Romance.Short ? -60f : 60f), _floor - at.Y + 90f, move == Romance.Short ? 1.9f : -1.9f))) yield return wait;
            _shown = _shown with { BucketIsFull = false };
            _sounds.Splash();
            for (int i = 0; i < 9; i++) {
                for (int j = 0; j < 5; j++) _particles.Add(at + new Vector2(Particles.Range(-30f, 30f), -100f), new Vector2(Particles.Range(-60f, 60f), 420f), 0.4f, 11f, Palette.Hex(0x4FB6DC), 700f);
                yield return 0.03f;
            }
            Splashes(at, 20);
            switch (move) {
                case Romance.Douse:
                    _sounds.Sizzle();
                    _fire.Target = 0f;
                    _shown = _shown with { FireOut = 1 };
                    _particles.Burst(Spot(FireX, 60f), 16, 200f, 1.4f, 20f, new Color(Palette.Cream, 0.6f), -120f, 24f);
                    _bucket.Go(338f, -46f);
                    yield return 0.3f;
                    break;
                case Romance.Short:
                    _sounds.Zap();
                    _flash = 0.8f;
                    _shake = 10f;
                    yield return 0.25f;
                    _light.Target = 0f;
                    _end = next.End;
                    _bucket.Go(338f, -46f);
                    yield return 0.3f;
                    break;
                default:
                    _end = next.End;
                    _sounds.Shriek(-0.4f);
                    _shake = 10f;
                    yield return 0.3f;
                    break;
            }
        }
        private IEnumerable<float> Feeds() {
            Carried(_sweet, 0f);
            foreach (float wait in Jump(_sweet, _frog.X.Value + 52f, 62f, 0.25f, 40f)) yield return wait;
            _sounds.Ribbit(-0.3f);
            _sounds.Pop(-0.3f);
            _full.Target = 1f;
            Poke(_frog);
            _shown = _shown with { Chewing = 2 };
            _sweet.Put(556f, -60f);
            _sweet.Go(556f, 42f);
            yield return 0.25f;
        }
        private IEnumerable<float> Treats(Honeymoon next) {
            Carried(_sweet, 0f);
            foreach (float wait in Jump(_sweet, CamperX + 84f, 290f, 0.25f, 40f)) yield return wait;
            _sounds.Pop(-0.5f);
            _sweet.Put(556f, -60f);
            _sweet.Go(556f, 42f);
            _end = next.End;
            yield return 0.5f;
            for (int i = 0; i < 3; i++) {
                _sounds.Crack();
                _shake = 7f;
                Poke(_set);
                _groom.Y.Velocity += 500f;
                _bride.Y.Velocity += 620f;
                yield return 0.22f;
            }
        }
        private IEnumerable<float> Undresses() {
            _sock.Put(Hand.X, _floor - Hand.Y);
            _sockFlies = true;
            _shown = _shown with { Barefoot = 2 };
            _sounds.Pop(0.2f);
            foreach (float wait in Jump(_sock, 540f, -30f, 0.4f, 140f, -4f)) yield return wait;
            _sockFlies = false;
            _sounds.Thud(0.6f);
            yield return 0.1f;
        }

        private IEnumerable<float> Meets(HoneymoonEnding ending) {
            switch (ending) {
                case HoneymoonEnding.ThreesACrowd:
                    _tongue = 0f;
                    for (; _tongue < 1f; _tongue += 1f / 9f) yield return 1f / 60f;
                    _sounds.Pop(-0.7f);
                    for (; _tongue > 0f; _tongue -= 1f / 9f) {
                        Together(Vector2.Lerp(new Vector2(PondX + 50f, 70f), _places[1], MathF.Max(0f, _tongue)));
                        _groom.Land();
                        _bride.Land();
                        yield return 1f / 60f;
                    }
                    _tongue = 0f;
                    _end = ending;
                    _fat.Target = 1f;
                    _sounds.Ribbit(-0.7f);
                    yield return 0.4f;
                    break;
                case HoneymoonEnding.OldFlames:
                    _sounds.Sizzle();
                    _fire.Kick(7f);
                    _particles.Burst(Spot(FireX, 380f), 24, 360f, 0.8f, 13f, Palette.Lava, -100f);
                    yield return 0.2f;
                    _end = ending;
                    _sounds.Shriek(0.5f);
                    foreach (float wait in Jump(_groom, 446f, -22f, 0.4f, 60f)) yield return wait;
                    foreach (float wait in Jump(_bride, 720f, -18f, 0.3f, 60f)) yield return wait;
                    _sounds.Thud(0.8f);
                    break;
                case HoneymoonEnding.BugOff:
                    _end = ending;
                    for (int i = 0; i < 20; i++) {
                        if (i % 7 == 0) _sounds.Sizzle();
                        for (int j = 0; j < 3; j++) _particles.Add(Spot(CamperX - 72f, 330f), new Vector2(Particles.Range(-620f, -300f), Particles.Range(-60f, 190f)), 1.3f, 16f, new Color(Palette.Hex(0x9BE07A), 0.55f), 0f, 2f, 26f);
                        yield return 0.03f;
                    }
                    _sounds.Shriek(0.6f);
                    _groom.Go(446f, 6f, 2.9f);
                    _bride.Go(790f, 12f, 3.3f);
                    yield return 0.4f;
                    _sounds.Thud(0.8f);
                    break;
                case HoneymoonEnding.ColdFeet:
                    for (int i = 0; i < 3; i++) {
                        _groom.Go(Toe.X - 40f, Toe.Y + 10f);
                        _bride.Go(Toe.X + 20f, Toe.Y + 62f);
                        yield return 0.14f;
                        _sounds.Boing(0.5f);
                        _groom.Go(Toe.X - 78f, Toe.Y + 16f);
                        _bride.Go(Toe.X + 40f, Toe.Y + 92f);
                        yield return 0.16f;
                    }
                    _end = ending;
                    break;
                case HoneymoonEnding.UnderWraps:
                    _sounds.Boing(0.4f);
                    yield return 0.3f;
                    _end = ending;
                    _sounds.SnoreIn();
                    break;
                case HoneymoonEnding.BrightLights:
                    for (int i = 0; i < 3; i++) {
                        _sounds.Zap();
                        _flash = 0.5f;
                        _shake = 12f;
                        _particles.Burst(LightAt, 14, 460f, 0.6f, 8f, Palette.LavaHot, 300f);
                        yield return 0.2f;
                    }
                    _end = ending;
                    _groom.Go(840f, 760f);
                    _bride.Go(930f, 830f);
                    _sounds.Boo();
                    yield return 0.6f;
                    break;
                case HoneymoonEnding.LoveAtFirstBite:
                    _groom.Go(Toe.X - 62f, Toe.Y + 34f, 0.15f);
                    _bride.Go(Toe.X + 62f, Toe.Y + 42f, -0.15f);
                    yield return 0.7f;
                    _end = ending;
                    _sounds.Pop(0.5f);
                    _sounds.Shine();
                    yield return 0.4f;
                    _sounds.Tune();
                    for (int i = 0; i < 5; i++) {
                        _sounds.Pop(i * 0.15f);
                        yield return 0.16f;
                    }
                    break;
                case HoneymoonEnding.HoneymoonsOver:
                    _dawn.Target = 1f;
                    _sounds.Cluck();
                    yield return 0.9f;
                    _end = ending;
                    _sounds.Cluck(0.2f);
                    yield return 0.4f;
                    break;
            }
        }

        /// <summary>How far out the frog's tongue is.</summary>
        private float _tongue;
        private bool _sockFlies;
    }
}
