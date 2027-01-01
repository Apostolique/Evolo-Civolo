using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class VanityStage {
        /// <summary>What she does, then what her reflection does, which is what she did before.</summary>
        protected override IEnumerable<float> Act(Primp move, Vanity was, Vanity next) {
            _clock.Target = next.Time / (float)Vanity.Length;
            IEnumerable<float> skit = move switch {
                Primp.Candle => Lights(),
                Primp.Shoe => Drops(SillX, SillY, ShoeSpot.Sill),
                Primp.Back => Drops(FootX, 2f, ShoeSpot.Foot),
                Primp.Perfume => Sprays(next),
                Primp.Take => Takes(was),
                Primp.Wear => Wears(),
                Primp.Cover => Covers(),
                Primp.Leave => Leaves(next),
                Primp.Kiss => Kisses(next),
                _ => Burns(next),
            };
            foreach (float wait in skit) yield return wait;
            if (next.End is not (null or VanityEnding.FairTrade or VanityEnding.FootDown or VanityEnding.FashionablyLate)) {
                _end = next.End;
                yield break;
            }

            if (was.IsWatched && next.IsWatched && was.Late is Primp late && move != Primp.Take) {
                yield return 0.25f;
                foreach (float wait in Copies(late, next)) yield return wait;
            }
            _shown = _shown with { Late = next.Late };
            if (next.End == VanityEnding.FootDown) foreach (float wait in Comes()) yield return wait;
            if (next.End == VanityEnding.FashionablyLate) foreach (float wait in Waits()) yield return wait;
            _end = next.End;
        }

        private void Carried(Thing thing, float drop) => thing.Put(_carry.X, _floor - _carry.Y - drop);

        private IEnumerable<float> Copies(Primp late, Vanity next) {
            switch (late) {
                case Primp.Shoe when _shown.Mirrored == ShoeSpot.Foot:
                    foreach (float wait in Jump(_other, InnerX, InnerY, 0.3f, 60f)) yield return wait;
                    _sounds.Tick();
                    break;
                case Primp.Back when _shown.Mirrored == ShoeSpot.Sill:
                    foreach (float wait in Jump(_other, TwinX - VanitySprites.Front * TwinSize, InnerY, 0.3f, 60f)) yield return wait;
                    _sounds.Tick();
                    break;
                case Primp.Perfume:
                    foreach (float wait in Sneezes(true)) yield return wait;
                    _twinMood = _shown.HasOther ? VanitySprites.Mood.Cross : VanitySprites.Mood.Calm;
                    break;
                case Primp.Take:
                    _sounds.Whoosh();
                    _twin.Go(TwinX - 30f, InnerY - 4f, -0.3f);
                    for (_grab = 0.01f; _grab < 1f; _grab += 1f / 20f) yield return 1f / 60f;
                    _grab = 1f;
                    if (next.End == VanityEnding.FairTrade) {
                        _sounds.Pop(-0.4f);
                        _mood = VanitySprites.Mood.Shocked;
                        yield return 0.25f;
                        _hasBoth = true;
                        _twinMood = VanitySprites.Mood.Proud;
                        _twin.Go(TwinX, InnerY - 4f);
                        Vector2 from = new(_shoe.X.Value, _shoe.Y.Value);
                        for (; _grab > 0f; _grab -= 1f / 22f) {
                            Vector2 at = Vector2.Lerp(new Vector2(HeldX, HeldY), from, Smooth(MathF.Max(0f, _grab)));
                            _shoe.Put(at.X, at.Y);
                            yield return 1f / 60f;
                        }
                        _shoe.Put(HeldX, HeldY);
                        _sounds.Lost();
                    } else {
                        // It isn't there anymore.
                        _sounds.Thud(0.5f);
                        for (int i = 0; i < 2; i++) {
                            _grab = 0.9f;
                            yield return 0.1f;
                            _grab = 1f;
                            _sounds.Tick();
                            yield return 0.1f;
                        }
                        _sounds.Creak();
                        _twin.Go(TwinX, InnerY - 4f);
                        for (; _grab > 0f; _grab -= 1f / 18f) yield return 1f / 60f;
                    }
                    _grab = 0f;
                    break;
                case Primp.Back or Primp.Wear or Primp.Shoe:
                    // There's nothing left to do it with.
                    _twinMood = VanitySprites.Mood.Shocked;
                    Poke(_twin);
                    _sounds.Creak();
                    yield return 0.35f;
                    _twinMood = VanitySprites.Mood.Cross;
                    break;
            }
            yield return 0.1f;
        }

        private IEnumerable<float> Lights() {
            _sounds.Sizzle();
            _lit.Target = 1f;
            _particles.Burst(Spot(CandleX, TableY + 110f), 10, 220f, 0.5f, 6f, Palette.LavaHot);
            yield return 0.25f;
            _shown = _shown with { IsLit = true, Mirrored = _shown.Shoe };
            _other.Put(_shown.Shoe == ShoeSpot.Sill ? InnerX : TwinX - VanitySprites.Front * TwinSize, InnerY);
            _sounds.Shine();
            Poke(_twin);
            yield return 0.3f;
        }
        private IEnumerable<float> Drops(float x, float y, ShoeSpot spot) {
            Carried(_shoe, 18f);
            _shown = _shown with { Shoe = spot };
            foreach (float wait in Jump(_shoe, x, y, 0.22f, 30f)) yield return wait;
            _sounds.Tick();
            _sounds.Thud(0.6f);
            yield return 0.1f;
        }
        private IEnumerable<float> Sneezes(bool mirrored) {
            Vector2 nose = mirrored ? Spot(TwinX - 30f, InnerY + 320f) : Spot(LadyX + 44f, 360f);
            if (mirrored) _twinMood = VanitySprites.Mood.Sneezing;
            else _mood = VanitySprites.Mood.Sneezing;
            yield return 0.28f;
            _sounds.Shriek(mirrored ? 0.5f : 0.3f);
            _sounds.Whoosh();
            _shake = 7f;
            if (mirrored) _fog = 1f;
            else for (int i = 0; i < 14; i++) _particles.Add(nose, new Vector2(Particles.Range(160f, 420f), Particles.Range(-90f, 90f)), 0.5f, 7f, Palette.Hex(0xBFE3F5), 200f);
            yield return 0.3f;
        }
        private IEnumerable<float> Sprays(Vanity next) {
            bool carried = _travels;
            if (carried) Carried(_perfume, 40f);
            foreach (float wait in Move(_perfume, 0.16f, Out, new Vector3(LadyX + 116f, 330f, 0.1f))) yield return wait;
            for (int i = 0; i < 3; i++) {
                _sounds.Sizzle();
                for (int j = 0; j < 6; j++) _particles.Add(Spot(LadyX + 78f, 392f), new Vector2(Particles.Range(-200f, -60f), Particles.Range(-60f, 60f)), 0.5f, 9f, new Color(Palette.Hex(0xF2A0C0), 0.7f), 0f, 2f, 20f);
                yield return 0.09f;
            }
            _perfume.Go(PerfumeX, TableY);
            if (next.End == VanityEnding.BlessYou) {
                _mood = _twinMood = VanitySprites.Mood.Sneezing;
                yield return 0.4f;
                _sounds.Shriek(0.3f);
                _sounds.Crack();
                _sounds.Boom();
                _shake = 24f;
                _flash = 0.7f;
                _end = next.End;
                _particles.Burst(Spot(MirrorX, MirrorY), 40, 800f, 1.1f, 13f, Palette.Hex(0xBFE3F5), 900f);
                yield return 0.3f;
                _mood = VanitySprites.Mood.Shocked;
                yield break;
            }
            foreach (float wait in Sneezes(false)) yield return wait;
            _mood = VanitySprites.Mood.Calm;
        }
        private IEnumerable<float> Takes(Vanity was) {
            Carried(_other, 18f);
            if (was.Late != Primp.Perfume) {
                // She saw it.
                _twinMood = VanitySprites.Mood.Cross;
                _sounds.Creak();
                _holdsHer = true;
                _other.Go(InnerX, InnerY);
                _twin.Go(TwinX - 54f, InnerY - 4f, -0.2f);
                for (_grab = 0.01f; _grab < 1f; _grab += 1f / 20f) yield return 1f / 60f;
                _grab = 1f;
                _mood = VanitySprites.Mood.Shocked;
                foreach (float wait in Move(_lady, 0.25f, Out, new Vector3(MirrorX - 250f, 20f, 0.2f))) yield return wait;
                _sounds.Shriek(0.2f);
                _sounds.Whoosh();
                foreach (float wait in Move(_lady, 0.3f, In, new Vector3(MirrorX - 100f, 190f, 0.9f))) yield return wait;
                _isIn = true;
                _holdsHer = false;
                _grab = 0f;
                _flash = 0.4f;
                _sounds.Splash();
                _lady.Put(MirrorX - 70f, InnerY);
                _twin.Go(MirrorX + 78f, InnerY);
                _twinMood = VanitySprites.Mood.Proud;
                yield return 0.4f;
                yield break;
            }
            _shown = _shown with { Mirrored = ShoeSpot.Gone, Since = 1 };
            IEnumerator<float> sneeze = Sneezes(true).GetEnumerator();
            sneeze.MoveNext();
            yield return sneeze.Current * 0.6f;
            _sounds.Pop(0.4f);
            foreach (float wait in Jump(_other, 440f, -18f, 0.3f, 60f)) yield return wait;
            _sounds.Tick();
            while (sneeze.MoveNext()) yield return sneeze.Current;
            _twinMood = VanitySprites.Mood.Cross;
            _sounds.Shine();
            yield return 0.15f;
        }
        private IEnumerable<float> Wears() {
            Carried(_other, 18f);
            _shown = _shown with { IsWorn = true };
            foreach (float wait in Jump(_other, RearX, 2f, 0.2f, 20f)) yield return wait;
            _sounds.Tick();
            _mood = VanitySprites.Mood.Proud;
            Poke(_lady);
            yield return 0.35f;
            _mood = VanitySprites.Mood.Calm;
        }
        private IEnumerable<float> Covers() {
            _sounds.Whoosh();
            _shown = _shown with { IsCovered = true };
            _sheet.Target = 1f;
            yield return 0.45f;
            _sounds.Thud(0.5f);
        }
        private IEnumerable<float> Leaves(Vanity next) {
            _sounds.Creak();
            _open.Target = 1f;
            _duke.Go(next.End == VanityEnding.DoubleDate ? 112f : 126f, 0f);
            yield return 0.45f;
            switch (next.End) {
                case VanityEnding.BelleOfTheBall:
                    _mood = VanitySprites.Mood.Proud;
                    _sounds.Tada();
                    yield return 0.3f;
                    _sounds.Tune();
                    break;
                case VanityEnding.DoubleDate:
                    _mood = VanitySprites.Mood.Proud;
                    yield return 0.35f;
                    _isOut = true;
                    _sounds.Splash();
                    _twin.Put(MirrorX - 60f, 60f);
                    _twinMood = VanitySprites.Mood.Cross;
                    foreach (float wait in Jump(_twin, 566f, 0f, 0.4f, 70f)) yield return wait;
                    _sounds.Thud(-0.2f);
                    _shake = 8f;
                    _mood = VanitySprites.Mood.Shocked;
                    break;
                default:
                    _mood = VanitySprites.Mood.Shocked;
                    for (int i = 0; i < 3; i++) {
                        Poke(_lady);
                        _sounds.Boing(0.2f * i);
                        yield return 0.3f;
                    }
                    break;
            }
            yield return 0.2f;
        }
        private IEnumerable<float> Kisses(Vanity next) {
            foreach (float wait in Move(_lady, 0.35f, Out, new Vector3(MirrorX - 196f, 12f, 0.06f))) yield return wait;
            _mood = VanitySprites.Mood.Kissing;
            _sounds.Pop(0.6f);
            yield return 0.45f;
            _twinMood = VanitySprites.Mood.Kissing;
            _twin.Go(MirrorX + 42f, InnerY);
            _sounds.Pop(0.3f);
            _end = next.End;
            yield return 0.3f;
            _sounds.Tune();
        }
        private IEnumerable<float> Burns(Vanity next) {
            Carried(_candle, 62f);
            _candle.Go(CandleX, TableY);
            _sounds.Sizzle();
            _end = next.End;
            _flash = 0.4f;
            yield return 0.35f;
            _sounds.Roar();
            _mood = VanitySprites.Mood.Sooty;
            _shake = 10f;
            yield return 0.4f;
        }
        /// <summary>She wants her shoe back.</summary>
        private IEnumerable<float> Comes() {
            _sounds.Lurk();
            _twinMood = VanitySprites.Mood.Cross;
            for (int i = 0; i < 3; i++) {
                Poke(_twin);
                _shake = 6f + i * 4f;
                yield return 0.28f;
            }
            _isOut = true;
            _sounds.Splash();
            _twin.Put(MirrorX - 60f, 60f);
            foreach (float wait in Jump(_twin, 590f, 0f, 0.35f, 60f)) yield return wait;
            _sounds.Boom();
            _shake = 18f;
            _mood = VanitySprites.Mood.Shocked;
            yield return 0.3f;
        }
        private IEnumerable<float> Waits() {
            _clock.Target = 1f;
            for (int i = 0; i < 3; i++) {
                _sounds.Bong();
                Poke(_clock);
                yield return 0.45f;
            }
            _open.Target = 1f;
            _sounds.Lost();
            yield return 0.3f;
        }

        private bool _travels => Vector2.Distance(_carry, Spot(PerfumeX, TableY + 40f)) > 60f;
        /// <summary>How far out the hand of her reflection is.</summary>
        private float _grab;
    }
}
