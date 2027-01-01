using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class HairStage {
        protected override IEnumerable<float> Act(Styling move, Hairdo was, Hairdo next) {
            _isWorking = move;
            IEnumerable<float> skit = move switch {
                Styling.Cut => Cuts(next),
                Styling.Wash => Washes(next),
                Styling.Dry => Dries(was, next),
                _ => Curls(next),
            };
            foreach (float wait in skit) yield return wait;
            _isWorking = null;
            if (next.End is HairEnding ending) foreach (float wait in Judged(ending)) yield return wait;
        }

        private void Becomes(Hairdo next) {
            _shown = next;
            _puff.Kick(5f);
            _sounds.Boing(0.3f);
        }

        private IEnumerable<float> Cuts(Hairdo next) {
            _scissors.Put(_carry.X, _floor - _carry.Y);
            for (int i = 0; i < 4; i++) {
                _scissors.Go(Width / 2f - 130f + i * 86f, _floor - HeadAt.Y + 60f + i % 2 * 70f, 0.5f - i * 0.33f);
                _sounds.Crack();
                _snip = 0f;
                _puff.Kick(1.2f);
                _particles.Burst(HeadAt + new Vector2(-110f + i * 75f, -100f), 8, 260f, 0.9f, 12f, Palette.Hex(0xA8552E), 900f);
                if (i == 2) Becomes(next);
                yield return 0.24f;
            }
            _sounds.Whoosh();
            _scissors.Go(-250f, 700f, -2f);
            yield return 0.25f;
        }

        private IEnumerable<float> Washes(Hairdo next) {
            _cloud.Go(Width / 2f, _floor - HeadAt.Y + 380f);
            yield return 0.3f;
            _sounds.Rain();
            for (int i = 0; i < 26; i++) {
                for (int j = 0; j < 4; j++) _particles.Add(HeadAt + new Vector2(Particles.Range(-95f, 95f), -330f), new Vector2(0f, 700f), 0.42f, 7f, Palette.Hex(0x6FC3F0), 600f);
                if (i == 13) {
                    Becomes(next);
                    _sounds.Splash();
                    _particles.Burst(HeadAt - new Vector2(0f, 60f), 16, 340f, 0.6f, 9f, Palette.Hex(0x6FC3F0), 900f);
                }
                yield return 0.032f;
            }
            _cloud.Go(-300f, CloudY + 60f);
            yield return 0.2f;
        }

        private IEnumerable<float> Dries(Hairdo was, Hairdo next) {
            _dryer.Go(Width / 2f, _floor - HeadAt.Y + 350f);
            _sounds.Whoosh();
            yield return 0.35f;
            _hot.Target = 1f;
            _sounds.Buzz();
            for (int i = 0; i < 26; i++) {
                Vector2 at = HeadAt + new Vector2(Particles.Range(-100f, 100f), -120f);
                _particles.Add(at, new Vector2((at.X - HeadAt.X) * 3f, Particles.Range(150f, 420f)), 0.45f, 8f, new Color(Palette.Hex(0xFFD08A), 0.8f), 0f, 1f, 6f);
                _shake = 2.5f;
                if (i == 15) {
                    if (was.Texture is Texture.Curlers or Texture.WetCurlers) _particles.Burst(HeadAt - new Vector2(0f, 100f), 9, 480f, 1f, 17f, Palette.Hex(0xF27CA8), 1100f);
                    Becomes(next);
                    if (next.Texture == Texture.Static) _sounds.Zap();
                }
                yield return 0.032f;
            }
            _hot.Target = 0f;
            _sounds.Ding();
            _dryer.Go(DryerX, 1500f);
            yield return 0.25f;
        }

        private IEnumerable<float> Curls(Hairdo next) {
            _basket.Put(_carry.X, _floor - _carry.Y - 50f);
            _basket.Go(Width / 2f - 30f, _floor - HeadAt.Y + 190f, 0.9f);
            yield return 0.25f;
            for (int i = 0; i < 5; i++) {
                _sounds.Pop(i * 0.15f);
                _particles.Burst(HeadAt + new Vector2(-70f + i * 35f, -110f), 4, 200f, 0.5f, 10f, Palette.Hex(0xF27CA8), 500f);
                if (i == 3) Becomes(next);
                yield return 0.13f;
            }
            _basket.Go(935f, 372f);
            yield return 0.25f;
        }

        private IEnumerable<float> Judged(HairEnding ending) {
            _end = ending;
            _extra.Target = 1f;
            _sounds.Pop();
            yield return 0.5f;
            var (a, b, c) = HairEndings.Scores(ending);
            int[] scores = [a, b, c];
            for (int i = 0; i < 3; i++) {
                _scores[i].Target = 1f;
                Poke(i);
                _sounds.Chime(scores[i]);
                yield return 0.36f;
            }
            if (ending == HairEnding.BestInShow) {
                _sounds.Tada();
                for (int i = 0; i < 60; i++) _particles.Add(new Vector2(i % 2 == 0 ? 60f : 1020f, _floor - 500f), new Vector2((i % 2 == 0 ? 1f : -1f) * Particles.Range(150f, 700f), Particles.Range(-900f, -300f)), 2.2f, Particles.Range(8f, 13f), Confetti(), 700f);
            }
            _sounds.Bleat(a + b + c > 18 ? 0.2f : -0.3f);
        }

        /// <summary>The tool that's in use.</summary>
        private Styling? _isWorking;
        private float _snip = 1f;
    }
}
