using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class RainbowStage {
        // The land has none of the colors that can be taken away.
        public override void DrawSky(Matrix view) {
            _skyIsOld = false;
            _skyLight = _shown.Light;
            _pen.Sb.Begin(view);
            _pen.Alpha = 1f;
            _pen.F = new Frame(new Vector2(0f, _floor));
            _pen.Light = Gloom;
            _pen.Box(0, 2000, 9000, 4200, Palette.Hex(0xB9A3DB));
            _pen.Oval(540, 420, 1300, 720, Palette.Hex(0xCBB3E0));
            _pen.Oval(540, 320, 950, 480, Palette.Hex(0xE3C3DF));
            for (int i = -6; i < 12; i++) _pen.Oval(i * 250 + 40, 250 + i * i % 3 * 40, 220, 170, Palette.Hex(0xBE93C4));
            for (int i = -9; i < 17; i++) _pen.Oval(i * 170 + 90, 190 + i * i % 4 * 22, 150, 110, Palette.Hex(0xA67CB3));
            // The ground, with a gap for the river.
            Color top = Palette.Hex(0xF3E3EE), soil = Palette.Hex(0x8A5F8F), deep = Palette.Hex(0x6E4A7A);
            _pen.Box(-2200, Path - 300, 5140, 600, soil, 24);
            _pen.Box(2780, Path - 300, 4500, 600, soil, 24);
            _pen.Box(-2200, Path - 14, 5140, 28, top, 14);
            _pen.Box(2780, Path - 14, 4500, 28, top, 14);
            _pen.Box(RiverX, -100, 200, 330, deep);
            _pen.Box(RiverX, Bed - 9, 170, 18, Palette.Hex(0xD9B8A0), 8);
            _pen.Box(0, -60, 9000, 170, soil);
            for (int i = -14; i < 24; i++) _pen.Oval(i * 134 + i * i % 5 * 18, 10 - i * i % 4 * 18, 20, 7, deep);
            for (int i = -12; i < 22; i++) {
                float x = i * 146 + 30;
                if (MathF.Abs(x - RiverX) < 110) continue;
                _pen.Circle(x, Path - 40, 5, deep);
                _pen.Circle(x + 60, Path - 62, 7, deep);
            }
            _pen.Light = Color.White;
            // The light only colors the land. Everyone on it keeps their own color, since that's what the player looks for.
            if (_shown.Light != Hue.None) _pen.Box(0, 2000, 9000, 5000, new Color(RainbowSprites.ColorOf(_shown.Light), 0.2f * (1f - _night.Clamped)));
            _pen.Box(0, -566, 9000, 1000, Palette.Hex(0x35234A));
            _pen.Sb.End();
        }

        protected override void DrawScene() {
            bool ready = !_scripts.Any;
            if (_night.Value > 0.01f) {
                _pen.F = new Frame(Spot(540f, 660f + 200f * _night.Value), 0f, 1.5f * _night.Clamped);
                _art.Moon();
                _pen.F = new Frame(Spot(0f, 0f));
                for (int i = 0; i < 22; i++) _pen.Circle(40 + i * 397 % 1010, 560 + i * 211 % 560, (3 + i % 3) * _night.Clamped, Palette.Cream);
            }
            DrawBow(ready);
            DrawSun(ready);
            Vector2 cloud = Spot(CloudX + (_rains || IsHeld(_cloudGrip) ? MathF.Sin(_time * 30f) * 9f : MathF.Sin(_time * 0.7f) * 10f), CloudY + Poked(_arc));
            _pen.Light = Gloom;
            _pen.F = new Frame(cloud + new Vector2(50f * MathF.Sin(_time * 14f) * Tug(Shine.Rain), 0f), 0f, 1.5f);
            Usable(ready && !_shown.IsOut, () => _art.Cloud(_rains ? 0.45f : 0.12f));

            DrawWay(ready);
            _pen.Light = Color.White;
            DrawTools(ready);
            if (_flash > 0f) _pen.Sb.FillRectangle(new Vector2(-4000f, -400f), new Vector2(9000f, 6000f), new Color(Palette.Cream, 0.7f * _flash));
        }

        /// <summary>White during the day, and darker once the sun is gone.</summary>
        private Color Gloom => Color.Lerp(Color.White, Palette.Hex(0x5E5AA8), _night.Clamped);
        private float Seen(Hue hue) => Math.Clamp(_seen[(int)hue].Value, 0f, 1f);
        /// <summary>Draws it as much as the light lets it be there.</summary>
        private void Lit(Hue hue, Action draw) {
            float seen = Seen(hue);
            if (seen < 0.02f) return;
            _pen.Alpha = seen;
            draw();
            _pen.Alpha = 1f;
        }

        private void DrawBow(bool ready) {
            float grown = _arc.Clamped;
            if (grown < 0.01f) return;
            bool whole = _end == RainbowEnding.PotOfGold;
            _pen.F = new Frame(Spot(ArcX, ArcY));
            for (int i = 1; i <= 4; i++) {
                var hue = (Hue)i;
                bool held = _stripes != null && IsHeld(_stripes[i - 1]);
                if (!whole && (!_shown.Has(hue) || held)) {
                    // Only the place where it was.
                    _pen.Arc(0, 0, MathF.PI * (1f - grown), MathF.PI, RadiusOf(hue), 3, new Color(Color.White, 0.3f));
                    continue;
                }
                _pen.Arc(0, 0, MathF.PI * (1f - grown), MathF.PI, RadiusOf(hue), 22, RainbowSprites.ColorOf(hue));
            }
            for (int i = -1; i <= 1; i += 2) {
                if (i == 1 && grown < 0.95f) continue;
                for (int k = 0; k < 4; k++) _pen.Circle(i * 270 + (k - 1.5f) * 56, -12 + k % 2 * 16, 40, Color.White);
            }
            if (whole || !ready || _end != null || grown < 0.9f) return;
            for (int i = 1; i <= 4; i++) {
                var hue = (Hue)i;
                if (!_shown.Has(hue) || IsHeld(_stripes[i - 1])) continue;
                _pen.F = new Frame(KnobAt(hue) - new Vector2(0f, 24f * Tug(Shine.Red + i - 1)), 0f, 0.62f);
                _set.Glass(RainbowSprites.ColorOf(hue));
            }
        }

        private void DrawSun(bool ready) {
            if (_night.Value < 0.97f) {
                _pen.F = _sun.Frame(_floor, 1.12f * (1f - _night.Clamped)).Move(0, Poked(_sun));
                _art.Sun(_time, 0f, _night.Value);
            }
            Hue light = _shown.Light;
            if (light != Hue.None && _night.Value < 0.97f && !(_glassFlies && _tint == light)) {
                Vector2 pull = PullOf(_sunGrip);
                _pen.F = new Frame(_sun.At(_floor) + pull * 0.6f + new Vector2(34f * Tug(Shine.Clear), 0f), 0f, 1.42f * (1f - _night.Clamped));
                _pen.Circle(0, 0, 150 + 5 * MathF.Sin(_time * 3f), new Color(RainbowSprites.ColorOf(light), 0.22f));
                Color color = RainbowSprites.ColorOf(light);
                Usable(ready, () => _set.Glass(new Color(color, 0.66f)));
            }
            if (!_glassFlies) return;
            _pen.F = _glass.Frame(_floor, 1.3f);
            _set.Glass(RainbowSprites.ColorOf(_tint));
        }

        private void DrawWay(bool ready) {
            // What stands somewhere leaves a shadow, also when it can't be seen.
            var shade = new Color(Palette.Hex(0x6E4A7A), 0.4f);
            _pen.F = new Frame(Spot(0f, Path));
            _pen.Oval(DragonX + 10f, -3, 84, 10, shade);
            _pen.Oval(TrollX, -3, 66, 10, shade);
            _pen.Oval(PotX, -3, 62, 9, shade);

            _pen.F = new Frame(Spot(GateX, Path - 6f));
            _set.Arch();
            bool behind = _man.X.Value > GateX - 70f && _man.X.Value < GateX + 70f && _end == null;
            Hue gate = _shown.Gate;
            _pen.F = new Frame(Spot(GateX + (_end == null ? Poked(_paint, 5f) : 0f), Path - 6f));
            Lit(gate, () => _set.Gate(_paint.Clamped));

            _pen.Light = Color.White;
            _pen.F = new Frame(Spot(DragonX, Path + Poked(_set)), 0f, 1.06f);
            bool cross = _isCross || _end is RainbowEnding.WellDone or RainbowEnding.FiredUp;
            float dye = _end == RainbowEnding.FiredUp ? 1f : _scripts.Any ? _dye : _dye = 0f;
            Lit(Hue.Red, () => _set.Dragon(_time, cross ? 1f : 0f, dye));

            _pen.Light = Gloom;
            _pen.F = new Frame(Spot(TrollX + 78f, Path));
            _set.Toll();
            _pen.Light = Color.White;
            _pen.F = new Frame(Spot(TrollX, Path + Poked(_night)), 0f, 1.04f);
            Lit(Hue.Yellow, () => _set.Troll(_time, _end == RainbowEnding.TollRoad, _end == RainbowEnding.TollRoad ? 1f : 0f));
            _pen.F = new Frame(Spot(PotX, Path + Poked(_can, 10f)), 0f, 0.98f);
            Lit(Hue.Yellow, () => _set.Pot(_time, _end == RainbowEnding.PotOfGold));

            DrawFish();
            DrawKey(ready);
            if (_end != RainbowEnding.WashedUp) DrawRiver();
            DrawMan(ready);
            if (_end == RainbowEnding.WashedUp) DrawRiver();
            if (_end is RainbowEnding.HideAndSeek or RainbowEnding.FoolsGold) {
                Vector2 at = _end == RainbowEnding.HideAndSeek ? Spot(DragonX - 20f, Path + 330f) : Spot(PotX - 120f, Path + 290f);
                Bubble(at, 52f, new Vector2(10f, 96f), () => {
                    _pen.Arc(0, 10, -0.9f, MathF.PI, 15, 5, Palette.Ink);
                    _pen.Line(8, 0, 0, -12, 5, Palette.Ink);
                    _pen.Circle(0, -27, 6, Palette.Ink);
                });
            }
        }
        private void DrawFish() {
            float gone = 1f - Seen(Hue.Blue);
            if (gone < 0.3f || _shown.Place == Rainbow.AtRiver) return;
            _pen.F = new Frame(Spot(RiverX - 44f, Bed + 14f + Hop(_time * 1.6f % 1f) * 26f), MathF.Sin(_time * 10f) * 0.6f, 0.9f * gone);
            _pen.Oval(0, 0, 24, 13, Palette.Hex(0xF08A5D));
            _pen.Triangle(-18, 0, -38, 14, -38, -14, Palette.Hex(0xF08A5D), 3);
            _pen.Eye(12, 3, 4);
        }
        private void DrawRiver() => Lit(Hue.Blue, () => {
            _pen.Light = Gloom;
            _pen.F = new Frame(Spot(RiverX, 0f));
            float alpha = _pen.Alpha;
            _pen.Alpha = alpha * 0.7f;
            _pen.Box(0, (Bed + Path - 22f) * 0.5f, 172, Path - 22f - Bed, RainbowSprites.Blue);
            _pen.Alpha = alpha;
            for (int i = 0; i < 4; i++) _pen.Circle(-63 + i * 42, Path - 24 + MathF.Sin(_time * 2.4f + i * 1.4f) * 5f, 22, RainbowSprites.Blue);
            for (int i = 0; i < 2; i++) _pen.Line(-46 + i * 54 + MathF.Sin(_time + i) * 8f, Path - 42 - i * 20, -20 + i * 54 + MathF.Sin(_time + i) * 8f, Path - 42 - i * 20, 3.5f, Palette.WaterLight);
            _pen.Light = Color.White;
        });
        private void DrawKey(bool ready) {
            if (_shown.HasKey && !_scripts.Any) return;
            bool can = ready && _shown.CanUse(Shine.Key);
            _pen.F = _key.Frame(_floor, 0.82f).Move(0, 24f * Tug(Shine.Key));
            Usable(can, _set.Key);
        }

        private void DrawMan(bool ready) {
            bool blue = _mood == RainbowSprites.Mood.Blue;
            if (_end == RainbowEnding.HideAndSeek) {
                // Nothing but his eyes.
                if (_time % 2.4f < 0.15f) return;
                _pen.F = _man.Frame(_floor, 1.08f);
                for (int i = 0; i < 2; i++) {
                    _pen.Circle(-2 + i * 20, 118, 8, Color.White);
                    _pen.Circle(1 + i * 20, 118, 4, Palette.Ink);
                }
                return;
            }
            float joy = _end == RainbowEnding.PotOfGold ? MathF.Abs(MathF.Sin(_time * 7f)) * 22f : 0f;
            bool near = _shown.IsGoing || _end != null;
            _pen.F = _man.Frame(_floor, 1.08f).Move(18f * Tug(Shine.Go), joy + Poked(_man));
            float size = _pen.F.Scale;
            Lit(Hue.Green, () => {
                Usable(ready && !near, () => _set.Man(_time, _mood, _walks ? 1f : 0f, _hasHat));
                if (!_shown.HasKey || _scripts.Any && !_walks) return;
                _pen.F = _pen.F.Move(-30, 34, 0.9f, 0.5f);
                _set.Key();
            });
        }

        private void DrawTools(bool ready) {
            if (IsHeld(_paintGrip)) return;
            _pen.F = _can.Frame(_floor).Move(0, 24f * Tug(Shine.Gate));
            Usable(ready && !_shown.PaintIsGone, () => _set.Paint(!_shown.PaintIsGone));
        }
    }
}
