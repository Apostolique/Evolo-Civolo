using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class RainbowStage {
        /// <summary>What the player did, then he walks a bit further, and whatever is there and can be seen gets him.</summary>
        protected override IEnumerable<float> Act(Shine move, Rainbow was, Rainbow next) {
            _sun.Go(138f, 930f - 26f * next.Time);
            IEnumerable<float> skit = move switch {
                Shine.Rain => Rains(),
                Shine.Red or Shine.Yellow or Shine.Green or Shine.Blue => Tints(Rainbow.HueOf(move)),
                Shine.Clear => Clears(),
                Shine.Dragon or Shine.Gate or Shine.Him => Paints(move, next),
                Shine.Key => Picks(),
                _ => Starts(next),
            };
            foreach (float wait in skit) yield return wait;
            if (next.Place != was.Place) foreach (float wait in Walks(next)) yield return wait;
            if (next.End == RainbowEnding.LightsOut) {
                _sun.Go(138f, 420f);
                _night.Target = 1f;
                _arc.Target = 0f;
                foreach (Soft seen in _seen) seen.Target = 1f;
                _sounds.Lost();
                yield return 0.9f;
                _end = next.End;
            }
        }

        private void Gleams(Vector2 at, Color color, int count = 16) => _particles.Burst(at, count, 260f, 0.7f, 9f, color, 0f);

        private IEnumerable<float> Rains() {
            _sounds.Rain();
            _rains = true;
            for (int i = 0; i < 26; i++) {
                for (int j = 0; j < 3; j++) _particles.Add(Spot(CloudX + Particles.Range(-120f, 110f), CloudY - 50f), new Vector2(-130f, 760f), 0.8f, 7f, Palette.Hex(0xBFE3F5), 200f);
                yield return 0.025f;
            }
            _rains = false;
            if (!_shown.IsOut) {
                _shown = _shown with { IsOut = true };
                _arc.Target = 1f;
                _sounds.Shine();
                yield return 0.5f;
            }
        }
        private IEnumerable<float> Tints(Hue hue) {
            _glass.Put(_carry.X, _floor - _carry.Y);
            _tint = hue;
            _glassFlies = true;
            _shown = _shown with { Used = _shown.Used | 1 << (int)hue };
            foreach (float wait in Move(_glass, 0.16f, Out, new Vector3(_sun.X.Target, _sun.Y.Target, 0f))) yield return wait;
            _glassFlies = false;
            _sounds.Ding();
            ShowLight(hue);
            yield return 0.35f;
        }
        private IEnumerable<float> Clears() {
            _sounds.Pop(0.3f);
            _glass.Put(_sun.X.Value, _sun.Y.Value);
            _tint = _shown.Light;
            _glassFlies = true;
            ShowLight(Hue.None);
            foreach (float wait in Jump(_glass, 320f, 40f, 0.35f, 200f, 3f)) yield return wait;
            _glassFlies = false;
            _sounds.Crack();
            _particles.Burst(Spot(320f, 50f), 12, 300f, 0.6f, 8f, RainbowSprites.ColorOf(_tint), 700f);
            yield return 0.1f;
        }
        /// <summary>Everything with that color goes away, and everything else comes back.</summary>
        private void ShowLight(Hue hue) {
            Hue was = _shown.Light;
            _shown = _shown with { Light = hue };
            for (int i = 1; i < _seen.Length; i++) _seen[i].Target = (Hue)i == hue ? 0f : 1f;
            if (hue != Hue.None) _sounds.Whoosh();
            foreach (Hue h in (ReadOnlySpan<Hue>)[was, hue]) {
                Color color = RainbowSprites.ColorOf(h);
                switch (h) {
                    case Hue.Red:
                        Gleams(Spot(DragonX, Path + 110f), color);
                        if (!_shown.PaintIsGone) Gleams(Spot(GateX, Path + 110f), color);
                        break;
                    case Hue.Yellow:
                        Gleams(Spot(TrollX, Path + 110f), color);
                        Gleams(Spot(PotX, Path + 60f), color);
                        break;
                    case Hue.Green:
                        Gleams(_man.At(_floor) - new Vector2(0f, 80f), color);
                        break;
                    case Hue.Blue:
                        Gleams(Spot(RiverX, Path - 30f), color);
                        if (_shown.PaintIsGone) Gleams(Spot(GateX, Path + 110f), color);
                        break;
                }
            }
        }
        private IEnumerable<float> Paints(Shine move, Rainbow next) {
            _can.Put(_carry.X, _floor - _carry.Y - 46f);
            Vector2 at = Target(move).At;
            foreach (float wait in Move(_can, 0.18f, Out, new Vector3(at.X - 70f, _floor - at.Y + 40f, 1.7f))) yield return wait;
            _sounds.Splash();
            _particles.Burst(at, 22, 420f, 0.7f, 13f, RainbowSprites.Blue, 800f);
            _shown = _shown with { PaintIsGone = true };
            switch (move) {
                case Shine.Gate:
                    _paint.Target = 1f;
                    if (_shown.Light == Hue.Blue) _sounds.Whoosh();
                    _shown = _shown with { Gate = Hue.Blue };
                    yield return 0.35f;
                    break;
                case Shine.Him:
                    _mood = RainbowSprites.Mood.Blue;
                    _end = next.End;
                    _sounds.Shriek(-0.5f);
                    yield return 0.4f;
                    break;
                default:
                    _dye = 1f;
                    yield return 0.4f;
                    foreach (float wait in Burns()) yield return wait;
                    _end = next.End;
                    break;
            }
            _can.Go(PaintX, -26f);
            yield return 0.15f;
        }
        private IEnumerable<float> Burns() {
            _isCross = true;
            _sounds.Roar();
            yield return 0.25f;
            _sounds.Sizzle();
            _shake = 12f;
            for (int i = 0; i < 16; i++) {
                _particles.Add(Spot(DragonX - 84f, Path + 172f), new Vector2(Particles.Range(-460f, -300f), Particles.Range(20f, 220f)), 0.45f, 20f, i % 2 == 0 ? Palette.Lava : Palette.LavaHot, 0f, 0f, 30f);
                if (i == 9) _mood = RainbowSprites.Mood.Sooty;
                yield return 0.03f;
            }
            _sounds.Shriek(0.3f);
            yield return 0.3f;
            _isCross = false;
        }
        private IEnumerable<float> Picks() {
            _sounds.Ding();
            _shown = _shown with { HasKey = true };
            foreach (float wait in Jump(_key, _man.X.Value + 10f, _man.Y.Value + 100f, 0.32f, 90f, 3f)) yield return wait;
            Poke(_man);
            yield return 0.1f;
        }
        private IEnumerable<float> Starts(Rainbow next) {
            if (next.End == RainbowEnding.HideAndSeek) {
                _sounds.Tick();
                yield return 0.4f;
                _end = next.End;
                _sounds.Creak();
                yield return 0.5f;
                yield break;
            }
            _sounds.Pop(0.5f);
            Poke(_man);
            yield return 0.15f;
        }

        private IEnumerable<float> Walks(Rainbow next) {
            float x = next.End switch {
                RainbowEnding.WellDone => DragonX - 170f,
                RainbowEnding.WashedUp => RiverX - 92f,
                RainbowEnding.KnockKnock => GateX - 84f,
                RainbowEnding.TollRoad => TrollX - 124f,
                RainbowEnding.FoolsGold or RainbowEnding.LockedOut or RainbowEnding.PotOfGold => PotX - 104f,
                _ => _places[next.Place],
            };
            float from = _man.X.Value, high = _man.Y.Value, length = 0.25f + MathF.Abs(x - from) / 620f;
            _walks = true;
            for (float t = 0f; t < length; t += 1f / 60f) {
                float at = MathHelper.Lerp(from, x, Smooth(t / length));
                _man.Put(at, HeightAt(at));
                if ((int)(t * 7f) != (int)((t - 1f / 60f) * 7f)) _sounds.Tick();
                yield return 1f / 60f;
            }
            _man.Put(x, HeightAt(x));
            _walks = false;
            _shown = _shown with { Place = next.Place };

            switch (next.End) {
                case RainbowEnding.WellDone:
                    foreach (float wait in Burns()) yield return wait;
                    break;
                case RainbowEnding.WashedUp:
                    _mood = RainbowSprites.Mood.Scared;
                    foreach (float wait in Jump(_man, RiverX, Bed + 10f, 0.35f, 90f, 0.3f)) yield return wait;
                    _sounds.Splash();
                    _sounds.Shriek(-0.1f);
                    _particles.Burst(Spot(RiverX, Path - 10f), 26, 520f, 0.9f, 12f, Palette.WaterLight, 900f);
                    yield return 0.3f;
                    break;
                case RainbowEnding.KnockKnock:
                    for (int i = 0; i < 3; i++) {
                        _man.Put(GateX - 72f, Path, 0.12f);
                        _man.Go(GateX - 96f, Path, -0.05f);
                        _sounds.Thud(0.4f);
                        _shake = 5f;
                        yield return 0.24f;
                    }
                    break;
                case RainbowEnding.TollRoad:
                    Poke(_night);
                    _sounds.Ribbit(-0.9f);
                    yield return 0.35f;
                    _hasHat = false;
                    _mood = RainbowSprites.Mood.Scared;
                    _sounds.Pop(-0.3f);
                    _end = next.End;
                    yield return 0.3f;
                    break;
                case RainbowEnding.FoolsGold:
                    _mood = RainbowSprites.Mood.Scared;
                    _sounds.Boing(-0.4f);
                    yield return 0.4f;
                    break;
                case RainbowEnding.LockedOut:
                    for (int i = 0; i < 3; i++) {
                        Poke(_can);
                        _sounds.Creak();
                        yield return 0.26f;
                    }
                    break;
                case RainbowEnding.PotOfGold:
                    _sounds.Tick();
                    yield return 0.25f;
                    _end = next.End;
                    _mood = RainbowSprites.Mood.Happy;
                    _sounds.Tada();
                    _sounds.Shine();
                    yield return 0.5f;
                    _sounds.Tune();
                    break;
            }
            _end = next.End;
        }
        /// <summary>The way goes down where the river is.</summary>
        private static float HeightAt(float x) {
            float deep = MathF.Min(Ramp(x, 366f, 404f), 1f - Ramp(x, 500f, 538f));
            return MathHelper.Lerp(Path, Bed, Math.Clamp(deep, 0f, 1f));
        }

        private readonly Thing _glass = new();
        private Hue _tint;
        private bool _glassFlies, _walks, _rains, _isCross;
        private float _dye;
    }
}
