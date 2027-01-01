using System;
using Microsoft.Xna.Framework;
using Mood = GameProject.ParcelSprites.Mood;

namespace GameProject {
    public partial class ShadowStage {
        private static readonly Color Spotlight = Palette.Hex(0xFFE3A0), Shade = Palette.Hex(0x3A2B5E);

        public override void DrawSky(Matrix view) {
            _skyIsOld = false;
            float lit = _light.Clamped, dawn = _dawn.Clamped;
            _pen.Sb.Begin(view);
            _pen.Alpha = 1f;
            _pen.Light = Color.Lerp(Color.Lerp(Palette.Hex(0xA9A0DC), Palette.Hex(0xD9CBEF), lit), Color.White, dawn);
            _pen.F = new Frame(new Vector2(0f, _floor));
            _pen.Box(0, 1500, 9000, 3200, Palette.Hex(0x6B5FB0));
            for (int i = -30; i < 50; i++) for (int k = 0; k < 11; k++) _pen.Box(i * 120 + k % 2 * 60, 190 + k * 120, 22, 22, Palette.Hex(0x7A6EC0), 4, 0.785f);
            _pen.Box(0, 52, 9000, 104, Palette.Hex(0x8F4F6B));
            _pen.Box(0, 110, 9000, 16, Palette.Hex(0xB56A84));
            _pen.Box(0, -14, 9000, 60, Palette.Hex(0xC9936A));
            for (int i = -30; i < 50; i++) _pen.Box(i * 180, -14, 90, 60, Palette.Hex(0xB57C56));
            _pen.Light = Color.White;
            _pen.Box(0, -544, 9000, 1000, Palette.Hex(0x281D47));
            _pen.Sb.End();
        }

        private bool IsMouseUp => _end is ShadowEnding.LargerThanLife || _isCrossing || _end == ShadowEnding.CatCameBack;
        protected override void DrawScene() {
            bool ready = !_scripts.Any && _end == null;
            DrawWindow();
            DrawRail();
            DrawWall();

            _pen.F = new Frame(Spot(CheeseX, -4f));
            _set.Plate();
            _pen.F = _cheese.Frame(_floor, 1.1f).Move(0, 2f);
            if (_end != ShadowEnding.BigCheese) _set.Cheese();

            _pen.F = new Frame(Spot(StoolX, -14f), 0f, 1.12f);
            _set.Stool();
            DrawProp(ready, _duster, Prop.Duster, () => _set.Duster(_time), _shown.HasDuster ? 0.9f : 1f);
            DrawProp(ready, _boot, Prop.Boot, _set.Boot, 1f);
            DrawProp(ready, _gloves, Prop.Gloves, () => _set.Gloves(_time), _shown.HasGloves && _shown.HasBoot ? 0.85f : 1f);

            float pull = Math.Clamp(PullOf(_lampGrip).X * 0.3f, -40f, 10f);
            _pen.F = _lamp.Frame(_floor, 1.12f).Move(pull - 26f * Tug(Prop.Near), Poked(_lamp) - 14f);
            Usable(ready && _lampGrip.Can(), () => _set.Lamp(_light.Clamped));

            DrawCat();
            if (_end == ShadowEnding.BigCheese) {
                _pen.F = _cheese.Frame(_floor, 1.1f);
                _set.Cheese();
            }
            DrawMouse(ready);
        }
        private void DrawProp(bool ready, Thing who, Prop move, Action draw, float size) {
            bool can = ready && _shown.CanUse(move);
            if (can && IsHeld(_props[(int)move])) return;
            _pen.F = who.Frame(_floor, size).Move(0, Poked(who) + 26f * Tug(move));
            Usable(can, draw);
        }

        /// <summary>The light on the wall, and what's in the way.</summary>
        private void DrawWall() {
            float lit = _light.Clamped;
            if (lit < 0.02f) return;
            bool near = _shown.IsNear;
            Vector2 at = Spot(WallX, 560f), lamp = _lamp.At(_floor) - new Vector2(46f, 138f);
            _pen.F = new Frame(Vector2.Zero);
            Vector2 way = Vector2.Normalize(at - lamp), side = new Vector2(-way.Y, way.X) * 262f;
            _pen.Sb.FillTriangle(lamp, at + side, at - side, new Color(Spotlight, 0.2f * lit));
            _pen.Sb.FillCircle(at, 292f * lit, new Color(Spotlight, 0.35f));
            _pen.Sb.FillCircle(at, 268f * lit, Spotlight);
            if (lit < 0.6f) return;
            float size = (near || IsMouseUp ? 1.1f : 0.56f) * (lit + 0.02f * MathF.Sin(_time * 2f));
            PushRound(at, 268f * lit);
            _pen.F = new Frame(at + new Vector2(near || IsMouseUp ? 6f : 0f, near || IsMouseUp ? 196f : 130f), 0f, size);
            _pen.Box(0, -397, 1400, 800, Shade);
            _set.Shade(_time, _shown, IsMouseUp, Shade);
            _pen.Sb.PopClip();
        }
        private void DrawRail() {
            _pen.F = new Frame(Spot(800f, RailY));
            _pen.Box(0, -10, 470, 20, Palette.Hex(0xB57C56), 6);
            for (int i = -1; i <= 1; i += 2) _pen.Triangle(i * 180 - 14, -20, i * 180 + 14, -20, i * 180, -52, Palette.Hex(0x8F5A3E), 4);
        }
        private void DrawWindow() {
            float dawn = _dawn.Clamped;
            Vector2 at = Spot(810f, 900f);
            _pen.F = new Frame(at);
            _pen.Box(0, 0, 300, 196, Palette.Hex(0xE8DDF7), 14);
            _pen.Box(0, 0, 264, 160, Color.Lerp(Palette.Hex(0x1B2A5E), Palette.Hex(0xFFC98A), dawn));
            if (dawn < 0.5f) {
                for (int i = 0; i < 7; i++) _pen.Circle(-112 + i * 37, 58 - i * 43 % 100, 2.5f + i % 2, Palette.Cream);
                _pen.F = new Frame(at + new Vector2(62f, -8f), 0f, 0.8f);
                _art.Moon();
            } else {
                _pen.F = new Frame(at + new Vector2(0f, 10f), 0f, 0.62f);
                _art.Sun(_time, 0f, 0f);
            }
            _pen.F = new Frame(at);
            _pen.Box(0, 0, 9, 160, Palette.Hex(0xE8DDF7));
            _pen.Box(0, -102, 330, 18, Palette.Hex(0xC4B4E3), 6);
        }

        private void DrawCat() {
            if (_shown.IsClear && !_runs && _end != ShadowEnding.CatCameBack) return;
            if (_runs) {
                _pen.F = _cat.Frame(_floor, 0.68f, _cat.X.Velocity > 0f);
                _set.Runs(_time, _mood);
                return;
            }
            if (_end == null && !_isUp) {
                _pen.F = _cat.Frame(_floor, 0.68f).Move(0, Poked(_cat) - 14f);
                _set.Sleeper(_time, _peek.Clamped);
                DrawZeds();
                return;
            }
            Mood mood = _end switch {
                null => _mood,
                ShadowEnding.LightSleeper or ShadowEnding.BlessYou or ShadowEnding.WakeUpCall => Mood.Cross,
                ShadowEnding.Limelight => Mood.Awake,
                _ => Mood.Happy,
            };
            float hop = _end is ShadowEnding.BirdWatching ? MathF.Sin(_time * 5f) * 6f : 0f;
            _pen.F = _cat.Frame(_floor, 0.72f).Move(0, Poked(_cat) + hop - 12f);
            _set.Sitter(_time, mood);
            switch (_end) {
                case ShadowEnding.TurkeyDinner:
                    _pen.F = _cat.Frame(_floor, 0.72f);
                    _pen.Triangle(-56, 190, 56, 190, 0, 86, Palette.Cream, 8);
                    _pen.Circle(0, 196, 13, Palette.Red);
                    _pen.Line(120, 60, 120, 150, 6, Palette.Stone);
                    for (int i = -1; i <= 1; i++) _pen.Line(120 + i * 13, 150, 120 + i * 13, 182, 4, Palette.Stone);
                    break;
                case ShadowEnding.PeaCocky:
                    float clap = MathF.Abs(MathF.Sin(_time * 9f)) * 26f;
                    _pen.F = _cat.Frame(_floor, 0.72f);
                    for (int i = -1; i <= 1; i += 2) _pen.Oval(i * (20 + clap), 120, 20, 38, ParcelSprites.Fur, i * 0.3f);
                    break;
                case ShadowEnding.PussInBoot:
                    Bubble(_cat.At(_floor) - new Vector2(40f, 330f), 62f, new Vector2(40f, 90f), () => { _pen.F = _pen.F.Move(0, 4, 0, 1.3f); _art.Fish(_time); });
                    break;
            }
        }
        private void DrawZeds() {
            if (_peek.Value > 0.3f) return;
            for (int i = 0; i < 3; i++) {
                float p = (_time * 0.35f + i / 3f) % 1f;
                _pen.F = new Frame(Spot(CatX - 70f - p * 30f, 130f + p * 120f), 0f, 1.7f * (0.5f + p * 0.7f));
                _pen.Alpha = MathF.Sin(p * MathF.PI);
                _art.Zed(1f, Palette.Cream);
                _pen.Alpha = 1f;
            }
        }
        private void DrawMouse(bool ready) {
            if (IsHeld(_mouseGrip)) return;
            bool caught = _end is ShadowEnding.FastFood or ShadowEnding.CatCameBack;
            if (_scurries) {
                _pen.F = _mouse.Frame(_floor, 0.9f, _mouse.X.Value > _goal);
                _set.Runner(_time, 1f);
                return;
            }
            ZooSprites.Mood mood = _end switch {
                null => _shown.Tickle > 0 || _shown.IsStirring || _isUp ? ZooSprites.Mood.Scared : ZooSprites.Mood.Happy,
                ShadowEnding.BigCheese => ZooSprites.Mood.Happy,
                _ => ZooSprites.Mood.Scared,
            };
            if (caught) {
                // By the tail, in front of her.
                _pen.F = new Frame(Spot(300f, 120f), MathF.PI + 0.18f * MathF.Sin(_time * 4f), 0.95f).Move(0, 20f);
                _set.Mouse(_time, mood);
                _pen.F = new Frame(Spot(300f, 128f));
                _pen.Oval(0, 0, 30, 17, ParcelSprites.Fur);
                return;
            }
            float tremble = mood == ZooSprites.Mood.Scared && _shown.Tickle > 0 ? MathF.Sin(_time * 50f) * 2.5f : 0f;
            _pen.F = _mouse.Frame(_floor, 1.1f).Move(tremble, Poked(_mouse) - 10f, _sneezes ? 0.4f : 0f);
            Usable(ready, () => _set.Mouse(_time, mood));
            if (_shown.Tickle > 0 && _end == null && !_pen.IsFlat) _pen.Circle(-33, 50, 9, Palette.Red);
        }
    }
}
