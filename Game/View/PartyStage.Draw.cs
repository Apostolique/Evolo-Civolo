using System;
using Microsoft.Xna.Framework;
using MonoGame.Extended;

namespace GameProject {
    public partial class PartyStage {
        public override void DrawSky(Matrix view) {
            _skyIsOld = false;
            _pen.Sb.Begin(view);
            _pen.Alpha = 1f;
            _pen.F = new Frame(new Vector2(0f, _floor));
            _pen.Box(0, 500, 9000, 1400, Palette.Hex(0x4B7F9C));
            for (int i = -14; i < 24; i++) _pen.Box(i * 120 + 30, 500, 54, 1000, Palette.Hex(0x548BA8));
            _pen.Box(0, 42, 9000, 84, Palette.Hex(0xE6D5B8));
            _pen.Box(0, 84, 9000, 10, Palette.Hex(0xC9B596));
            // The ceiling.
            _pen.Box(0, Ceiling + 700, 9000, 1400, Palette.Hex(0x24384F));
            _pen.Box(0, Ceiling + 14, 9000, 28, Palette.Hex(0x3A5A78));
            for (int i = -28; i < 44; i++) {
                float x = i * 74, sag = MathF.Abs(MathF.Sin(x * MathF.PI / 540f)) * 46;
                _pen.Triangle(x - 25, Ceiling - 14 - sag, x + 25, Ceiling - 14 - sag, x, Ceiling - 66 - sag, _paper[Math.Abs(i) % 4], 3);
            }
            _pen.Box(0, -40, 9000, 90, Palette.Hex(0xB0714E));
            for (int i = -14; i < 24; i++) _pen.Box(i * 150 + 60, -28, 5, 46, Palette.Hex(0x96593C));
            _pen.Box(0, -566, 9000, 1000, Palette.Hex(0x231F3D));
            _pen.Sb.End();
        }

        protected override void DrawScene() {
            _pen.F = new Frame(Spot(WindowX, WindowY));
            _set.Window();
            if (_shown.ClownIsGone) {
                Vector2 corner = Spot(WindowX - 93f, WindowY + 118f);
                _pen.Sb.PushClip(new RectangleF(corner.X, corner.Y, 186f, 236f), 0f);
                _pen.F = new Frame(Spot(WindowX + 34f, WindowY - 138f + Hop(_time * 0.7f % 1f) * 16f), 0f, 0.9f);
                _set.Clown(_time, 1f, 0f);
                _pen.Sb.PopClip();
                _pen.F = new Frame(Spot(WindowX, WindowY));
                _set.Sill();
            }
            if (_end == PartyEnding.FlewOff) DrawBalloon();
            _pen.F = new Frame(Spot(ClockX, ClockY), 0f, 1f + Poked(_turn, 0.1f));
            Usable(!_scripts.Any, () => _set.Clock(_turn.Value - 0.9f * MathF.Tau * Tug(Undo.Clock) + (_plays ? _time * 6f : 0f)));

            _pen.F = new Frame(Spot(662f, ShelfY));
            _pen.Box(0, 0, 268, 24, Palette.Hex(0x8A4B38), 5);
            _pen.Box(0, -18, 268, 12, Palette.Hex(0x6E3A2E), 5);
            _pen.F = new Frame(Spot(StoolX, 0f));
            _set.Stool();

            DrawGrandma();
            DrawGirl();
            DrawBox();
            if (_end != PartyEnding.FlewOff) DrawBalloon();
            DrawCat();
            _pen.F = new Frame(Spot(DadX - 40f, -6f));
            if (_wet.Value > 0.03f) _set.Puddle(_wet.Clamped);
            DrawDad();
            DrawFoam();
            DrawScraps();
            DrawTape();
        }

        private bool IsBack => _end == PartyEnding.BabySteps;
        private float Joy => _end == PartyEnding.Surprise ? MathF.Abs(MathF.Sin(_time * 7f)) * 20f : 0f;

        private void DrawGirl() {
            if (IsBack) {
                _pen.F = new Frame(Spot(GirlX + 6f, 0f), 0f, 1.1f);
                _set.Baby(_time, Palette.Hex(0xF27CA8), Palette.Hex(0xE8853C));
                return;
            }
            bool bad = _end is PartyEnding.EmptyBox or PartyEnding.DejaVu or PartyEnding.BoxingMatch;
            _pen.F = new Frame(Spot(GirlX, Joy + Poked(_lid)), 0f, 1.32f);
            _set.Girl(_time, _end == PartyEnding.Surprise ? 1f : 0f, bad ? -1f : _shown.BalloonIsFixed ? 1f : -1f);
            if (_end == PartyEnding.EmptyBox) Bubble(Spot(GirlX + 78f, 372f), 66f, new Vector2(-50f, 100f), () => {
                _pen.F = _pen.F.Move(-8, -42);
                _set.CatUp(_time);
            });
        }
        private void DrawGrandma() {
            _pen.F = new Frame(Spot(GrandmaX, Joy * 0.6f + Poked(_cake)), 0f, 1.66f, true);
            bool happy = _end == PartyEnding.Surprise;
            _set.Grandma(_time, happy ? 1f : 0f, IsBack);
            if (IsBack || happy) return;
            _pen.F = new Frame(Spot(GrandmaX - 48f, 30f + Poked(_cake)), 0f, 1.15f);
            _set.Extinguisher(!_shown.FoamIsGone);
        }

        private void DrawBox() {
            bool isOpen = !_isClosed && _end != PartyEnding.WrapParty;
            _pen.F = new Frame(Spot(BoxX, 0f));
            _set.BoxBack();
            if (_end == PartyEnding.BoxingMatch) {
                _pen.F = new Frame(Spot(BoxX, 216f));
                _set.Brawl(_time);
            } else {
                if (!_shown.ClownIsGone && !_clownFlies && !IsHeld(_clownGrip) && (isOpen || _spring.Value > 30f)) {
                    bool can = !_scripts.Any;
                    _pen.F = new Frame(Spot(BoxX, 60f));
                    Usable(can, () => _set.Clown(_time, MathF.Max(8f, _spring.Value + 20f * Tug(Undo.Toss)), MathF.Sin(_time * 2.2f) * 16f * MathF.Min(1f, _spring.Value / 178f)));
                }
                if (_shown.Cat == CatSpot.Box && isOpen) {
                    _pen.F = _cat.Frame(_floor, 1.25f).Move(0, Poked(_cat) + Joy * 0.5f);
                    _set.CatUp(_time);
                    if (_end == PartyEnding.Surprise) _set.Bow(12, 32);
                }
            }
            _pen.F = new Frame(Spot(BoxX, 0f));
            _set.BoxFront();
            if (_clownFlies) {
                float p = Math.Clamp((_clown.Y.Value - 200f) / (WindowY - 200f), 0f, 1f);
                _pen.F = _clown.Frame(_floor, 1f - 0.6f * p * p);
                _set.Clown(_time, 1f, 0f);
            }
            if (!IsHeld(_lidGrip)) {
                _pen.F = _lid.Frame(_floor).Move(0, 20f * Tug(Undo.Lid));
                Usable(!_scripts.Any, _set.Lid);
            }
            if (_end != PartyEnding.EmptyBox) return;
            // All that was in there.
            float away = MathF.Min(1f, _moth * 0.3f), flap = MathF.Sin(_time * 24f) * 12f;
            _pen.F = new Frame(Spot(BoxX + 30f + MathF.Sin(_moth * 3f) * 50f, 190f + 300f * away));
            _pen.Triangle(0, 0, -26, 14 + flap, -22, -12 + flap, Palette.Hex(0xE6D5B8), 3);
            _pen.Triangle(0, 0, 26, 14 + flap, 22, -12 + flap, Palette.Hex(0xE6D5B8), 3);
            _pen.Oval(0, 0, 4, 11, Palette.Ink);
        }

        private void DrawBalloon() {
            _pen.Sb.FillCircle(Spot(BalloonX, 4f), 15f, Palette.Hex(0x8C5FC4));
            if (!_shown.BalloonIsFixed) {
                // It still hangs there, the way it was when it popped.
                float sway = MathF.Sin(_time * 1.3f) * 7f;
                _pen.Sb.FillPath([Spot(BalloonX, 14f), Spot(BalloonX - 12f, 130f), Spot(BalloonX + 12f + sway, 240f), Spot(BalloonX + sway, 330f)], 2.5f, Palette.Cream);
                return;
            }
            Frame f = _balloon.Frame(_floor).Move(0, MathF.Sin(_time * 1.7f) * 8f + Poked(_balloon, 24f), MathF.Sin(_time * 1.3f) * 0.05f);
            _pen.Sb.FillLine(_end == PartyEnding.FlewOff ? f.At(-20f, -110f) : Spot(BalloonX, 14f), f.At(0f, 0f), 2.5f, Palette.Cream);
            _pen.F = f;
            _set.Balloon();
        }

        private void DrawCat() {
            if (_shown.Cat == CatSpot.Box || IsHeld(_catGrip) || _end == PartyEnding.BoxingMatch) return;
            _pen.F = _cat.Frame(_floor, IsBack ? 0.75f : 1.25f).Move(0, Poked(_cat) + 20f * Tug(Undo.Pack));
            bool sleeps = _shown.Cat == CatSpot.Stool && _closes;
            Usable(!_scripts.Any, () => { if (sleeps) _set.CatLoaf(_time); else _set.CatUp(_time); });
        }

        private void DrawDad() {
            bool can = !_scripts.Any && !_shown.DadIsUp;
            if (IsBack) {
                _pen.F = new Frame(Spot(DadX - 20f, 0f), 0f, 1.35f, true);
                _set.Baby(_time + 1f, Palette.Hex(0x4673BF), Palette.Hex(0x5A3428));
                _pen.F = new Frame(Spot(DadX, Ceiling), MathF.PI);
                _set.Cake(_time, 0f);
                return;
            }
            bool jar = _end == PartyEnding.DadJar, holds = _shown.CakeIsDown && _shown.DadIsUp && _end is not (PartyEnding.InYourFace or PartyEnding.WhippedCream or PartyEnding.DejaVu);
            float lift = -PullOf(_dadGrip).Y, size = jar ? 1.15f : 1.66f;
            _pen.F = _dad.Frame(_floor, size, true).Move(0, Joy * 0.3f + Poked(_dad));
            if (can) _pen.F = new Frame(_pen.F.Origin, _pen.F.Rotation + Math.Clamp(lift, 0f, 110f) * 0.004f + 0.25f * Tug(Undo.Dad), _pen.F.Scale, true);
            float fright = holds || jar ? 0f : 1f, mood = _end == PartyEnding.Surprise || holds && _end == null ? 1f : -1f;
            Usable(can, () => _set.Dad(_time, fright, mood));
            if (_shown.VaseIsFixed) {
                if (jar) {
                    _pen.F = _vase.Frame(_floor, 1.95f);
                    _pen.Oval(0, 38, 34, 38, Palette.Hex(0x3592BE));
                    _pen.Box(0, 74, 52, 10, Palette.Hex(0x3592BE), 4);
                    _pen.Box(0, 40, 66, 9, Palette.Cream);
                } else {
                    _pen.F = _vase.Frame(_floor, 0.95f).Move(0, Poked(_vase));
                    _set.Vase();
                }
            }

            if (_shown.CakeIsDown || _scripts.Any) DrawCake(false);
            else DrawCake(true);
            if (!holds) return;
            _pen.F = _dad.Frame(_floor, 1.66f, true).Move(0, Joy * 0.3f + Poked(_dad));
            for (int i = 0; i < 2; i++) {
                _pen.Line(16 + i * 4, 82, 36 + i * 36, 86 + i * 3, 7, Palette.Hex(0x4673BF));
                _pen.Circle(40 + i * 36, 88 + i * 2, 8, Palette.Skin);
            }
        }
        private void DrawCake(bool up) {
            bool can = up && _end == null;
            float drop = can ? Math.Clamp(PullOf(_cakeGrip).Y, 0f, 110f) * 0.4f + 26f * Tug(Undo.Cake) : 0f;
            float lit = _foam.Clamped > 0.3f ? 0f : 1f;
            if (!_shown.CakeIsDown) {
                _pen.F = new Frame(Spot(DadX, Ceiling - 2f));
                _pen.Oval(0, 0, 112, 16, Palette.Hex(0x24384F));
            }
            _pen.F = _cake.Frame(_floor, 1f).Move(0, drop + (_shown.DadIsUp && _shown.CakeIsDown ? Joy * 0.3f + Poked(_dad) : 0f));
            Usable(can && !_scripts.Any, () => _set.Cake(_time, _end == PartyEnding.InYourFace ? 0f : lit));
        }

        private void DrawFoam() {
            float foam = _foam.Value;
            if (foam < 0.04f) return;
            _pen.F = new Frame(_shown.CakeIsDown ? _cake.At(_floor) - new Vector2(0f, 84f) : Spot(DadX, Ceiling - 78f));
            _set.Foam(1.05f * foam, 9);
            if (!_shown.DadIsUp || _end == PartyEnding.SlipperySlope) {
                _pen.F = new Frame(Spot(_end == PartyEnding.SlipperySlope ? 690f : 918f, -6f));
                if (_end == PartyEnding.SlipperySlope) _set.Foam(1.1f, 9);
            }
            _pen.F = new Frame(Spot(918f, -8f));
            bool rubs = IsHeld(_foamGrip);
            float wobble = (rubs ? MathF.Sin(_time * 30f) * 0.05f : 0f) + 0.1f * Tug(Undo.Foam);
            Usable(!_scripts.Any && !_shown.FoamIsGone, () => _set.Foam((1.25f + wobble) * foam, 9));
        }

        private void DrawScraps() {
            bool can = !_scripts.Any;
            if (!_shown.VaseIsFixed) {
                _pen.F = new Frame(Spot(ShardX + (IsHeld(_vaseGrip) ? MathF.Sin(_time * 40f) * 4f : 0f), -6f + 12f * Tug(Undo.Vase)));
                Usable(can, _set.Shards);
            }
            if (!_shown.BalloonIsFixed && !IsHeld(_balloonGrip)) {
                _pen.F = new Frame(Spot(BalloonX, -12f + 24f * Tug(Undo.Balloon)));
                Usable(can, _set.Scrap);
            }
        }

        /// <summary>It looks like a tape, and while something happens it shows which way it goes.</summary>
        private void DrawTape() {
            bool runs = _scripts.Any && _end == null;
            _pen.F = new Frame(Spot(540f, Ceiling + 78f), 0f, 1f, _plays);
            if (runs || _calm < 90f) _set.Arrows(new Color(Palette.Cream, runs ? 0.55f + 0.45f * MathF.Sin(_time * 18f) : 0.35f));
            if (runs && !_plays) for (int i = 0; i < 5; i++) {
                float y = (_time * 1400f + i * 380f) % 1900f;
                _pen.Sb.FillRectangle(new Vector2(-4000f, _floor + 66f - y), new Vector2(9000f, 5f + i % 2 * 9f), new Color(Color.White, 0.16f));
            }
            if (_flash > 0f) _pen.Sb.FillRectangle(new Vector2(-4000f, -400f), new Vector2(9000f, 6000f), new Color(Palette.Cream, 0.75f * MathF.Min(1f, _flash)));
        }
    }
}
