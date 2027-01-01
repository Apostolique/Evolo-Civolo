using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class HairStage {
        public override void DrawSky(Matrix view) {
            _skyIsOld = false;
            _pen.Sb.Begin(view);
            _pen.Alpha = 1f;
            Fill(-3000f, 5000f, Palette.Hex(0x58B4E5));
            Fill(-3000f, 980f, Palette.Hex(0x7AC6EC));
            Fill(-3000f, 760f, Palette.Hex(0xA4DAF2));
            Fill(-3000f, 560f, Palette.Hex(0xCDECF5));
            // Mountains, from the far ones to the close ones.
            Peak(160f, 700f, 420f, Palette.Hex(0x8FC3D9));
            Peak(960f, 660f, 460f, Palette.Hex(0x8FC3D9));
            Peak(-240f, 760f, 420f, Palette.Hex(0x8FC3D9));
            Peak(1380f, 740f, 420f, Palette.Hex(0x8FC3D9));
            Peak(330f, 800f, 250f, Palette.Hex(0x5FA08C));
            Peak(780f, 620f, 330f, Palette.Hex(0x5FA08C));
            Peak(-120f, 560f, 360f, Palette.Hex(0x5FA08C));
            Peak(1240f, 600f, 380f, Palette.Hex(0x5FA08C));
            for (int i = -3; i < 8; i++) _pen.Sb.FillEllipse(new Vector2(i * 230f - 60f, _floor - 420f + i * i % 3 * 24f), 210f, 46f, new Color(Color.White, 0.75f));
            // Terraces, with walls made of stones.
            for (int i = 0; i < 4; i++) {
                float top = 385f - i * 92f;
                Fill(-3000f, top, i % 2 == 0 ? Palette.Hex(0x6BBF6B) : Palette.Hex(0x58AD5E));
                Fill(top - 74f, top - 20f, Palette.Hex(0xB9AB8C));
                Fill(top - 26f, top - 20f, Palette.Hex(0xD3C6A6));
                for (int j = -30; j < 48; j++) _pen.Sb.FillRectangle(new Vector2(j * 74f + i * 31f, _floor - top + 24f + (j & 1) * 26f), new Vector2(62f, 20f), (j + i) % 3 == 0 ? Palette.Hex(0xA3957A) : Palette.Hex(0xC7B998), 6f);
            }
            Fill(-3000f, 12f, Palette.Hex(0x2D5A48));
            Fill(-3000f, -24f, Palette.Hex(0x1F3F3A));
            _pen.Sb.End();

            void Fill(float bottom, float top, Color c) => _pen.Sb.FillRectangle(new Vector2(-4000f, _floor - top), new Vector2(9000f, top - bottom), c);
            void Peak(float x, float top, float half, Color c) => _pen.Sb.FillTriangle(new Vector2(x - half, _floor - 250f), new Vector2(x + half, _floor - 250f), new Vector2(x, _floor - top), c, 40f);
        }

        protected override void DrawScene() {
            DrawBunting();
            // The rock everyone wants to be on.
            _pen.Sb.FillEllipse(new Vector2(Width / 2f, _floor - 212f), 205f, 34f, Palette.Hex(0xC7B998));
            _pen.Sb.FillRectangle(new Vector2(Width / 2f - 205f, _floor - 212f), new Vector2(410f, 150f), Palette.Hex(0xA3957A));
            for (int i = 0; i < 2; i++) {
                float x = i == 0 ? 130f : 935f;
                _pen.Sb.FillRectangle(new Vector2(x - 115f, _floor - 372f), new Vector2(230f, 300f), Palette.Hex(0xA3957A), 16f);
                _pen.Sb.FillRectangle(new Vector2(x - 125f, _floor - 380f), new Vector2(250f, 34f), Palette.Hex(0xD3C6A6), 12f);
            }

            var feet = new Frame(new Vector2(Width / 2f, _floor - Ground + 6f));
            float hop = Poked(_set, 20f);
            _pen.F = feet.Move(0, hop);
            _set.Body(_time);
            Frame head = feet.Move(HairSprites.Head.X, HairSprites.Head.Y + hop + MathF.Sin(_time * 1.8f) * 4f, MathF.Sin(_time * 0.9f) * 0.03f);
            _pen.F = head;
            bool proud = _end is HairEnding e && Total(e) > 22;
            _set.Face(_time, proud ? HairSprites.Mood.Proud : _end != null || _isWorking != null ? HairSprites.Mood.Worried : HairSprites.Mood.Fine, _end == HairEnding.WetDog);
            _set.Hair(_time, _shown.Shape, _shown.Texture, _puff.Value, HairSprites.ColorOf(_end));
            if (_end is HairEnding ending && _extra.Value > 0.02f) {
                _pen.F = head.Move(0, 60, 0, _extra.Value).Move(0, -60);
                _set.Extra(_time, ending);
            }
            DrawTools();
            DrawJudges();
        }
        private static int Total(HairEnding ending) {
            var (a, b, c) = HairEndings.Scores(ending);
            return a + b + c;
        }

        private void DrawBunting() {
            Vector2 last = default;
            for (int i = 0; i <= 24; i++) {
                float u = i / 24f * 2f - 1f;
                var at = new Vector2(Width / 2f + u * 720f, _floor - 1010f - u * u * 90f);
                if (i > 0) _pen.Sb.FillLine(last, at, 3f, Palette.Cream);
                if (i > 0 && i % 2 == 1) _pen.Sb.FillTriangle(at + new Vector2(-26f, 0f), at + new Vector2(26f, 0f), at + new Vector2(MathF.Sin(_time * 2f + i) * 6f, 52f), (i / 2 % 4) switch { 0 => Palette.Red, 1 => Palette.LavaHot, 2 => Palette.Hex(0x8E6FD0), _ => Palette.Hex(0x58C46B) }, 4f);
                last = at;
            }
        }

        private void DrawTools() {
            bool still = !_scripts.Any;
            if ((_shown.CanUse(Styling.Cut) || _isWorking == Styling.Cut) && !IsHeld(_cutGrip)) {
                _snip = MathF.Min(1f, _snip + 0.07f);
                _pen.F = _scissors.Frame(_floor).Move(0, 30f * Tug(Styling.Cut));
                Usable(still, () => _set.Scissors(_isWorking == Styling.Cut ? _snip : 0.25f + 0.6f * Tug(Styling.Cut)));
            }
            if (!IsHeld(_curlGrip)) {
                _pen.F = _basket.Frame(_floor).Move(0, 30f * Tug(Styling.Curl));
                Usable(still && _shown.CanUse(Styling.Curl), () => _set.Basket(_shown.CanUse(Styling.Curl)));
            }
            if (_cloud.X.Value > -250f) {
                float rub = IsHeld(_washGrip) ? MathHelper.Clamp(PullOf(_washGrip).X, -70f, 70f) : MathF.Sin(_time * 30f) * 14f * Tug(Styling.Wash);
                _pen.F = _cloud.Frame(_floor).Move(rub, MathF.Sin(_time * 1.1f) * 8f);
                Usable(still && _shown.CanUse(Styling.Wash), () => _set.Cloud(_time));
            }
            if (_dryer.Y.Value < 1480f) {
                Vector2 pull = PullOf(_dryGrip);
                Vector2 at = _dryer.At(_floor) + new Vector2(Math.Clamp(pull.X, -140f, 0f) * 0.7f, Math.Clamp(pull.Y, 0f, 130f) * 0.8f + 60f * Tug(Styling.Dry));
                _pen.Sb.FillLine(new Vector2(MathHelper.Lerp(DryerX, at.X, 0.5f), -400f), at, 6f, Palette.Hex(0x6B4A3A));
                _pen.F = new Frame(at, (at.X - _dryer.X.Value) * 0.0012f);
                Usable(still && _shown.CanUse(Styling.Dry), () => _set.Dryer(_time, _hot.Clamped));
            }
        }

        private void DrawJudges() {
            for (int i = 0; i < 3; i++) {
                _pen.F = new Frame(new Vector2(JudgeX(i), _floor - 96f), 0f, 0.86f).Move(0, (i == 1 ? 34f : 0f) + Poked(i, 26f) + MathF.Sin(_time * 1.5f + i * 2f) * 3f);
                if (i == 0) _set.Condor(_time);
                else if (i == 1) _set.GuineaPig(_time);
                else _set.Bear(_time);
            }
            _pen.Sb.FillRectangle(new Vector2(70f, _floor - 128f), new Vector2(940f, 150f), Palette.Hex(0xA8633F), 14f);
            _pen.Sb.FillRectangle(new Vector2(50f, _floor - 140f), new Vector2(980f, 30f), Palette.Hex(0xC9764A), 12f);
            for (int i = 0; i < 21; i++) _pen.Sb.FillTriangle(new Vector2(78f + i * 44f, _floor - 84f), new Vector2(122f + i * 44f, _floor - 84f), new Vector2(100f + i * 44f, _floor - 46f), (i % 3) switch { 0 => Palette.Red, 1 => Palette.LavaHot, _ => Palette.Hex(0x3E8FC4) }, 3f);
            if (_end is not HairEnding ending) return;

            var (a, b, c) = HairEndings.Scores(ending);
            for (int i = 0; i < 3; i++) {
                if (_scores[i].Value < 0.02f) continue;
                int score = i == 0 ? a : i == 1 ? b : c;
                float y = _floor - 30f - 62f * _scores[i].Value, x = JudgeX(i);
                _pen.Sb.FillCircle(new Vector2(x + 2f, y + 6f), 60f * _scores[i].Value, new Color(Palette.Ink, 0.4f));
                _pen.Sb.FillCircle(new Vector2(x, y), 58f * _scores[i].Value, Palette.Cream);
                _pen.Sb.BorderCircle(new Vector2(x, y), 50f * _scores[i].Value, score == 10 ? Palette.LavaHot : score >= 7 ? Palette.Hex(0x58C46B) : score >= 4 ? Palette.Hex(0xF2A03D) : Palette.Red, 7f);
                Centered(score.ToString(), x, y - 36f * _scores[i].Value, 62f * _scores[i].Value, 100f, Palette.Ink);
            }
        }
    }
}
