using System;
using Microsoft.Xna.Framework;
using MonoGame.Extended;

namespace GameProject {
    public partial class VanityStage {
        public override void DrawSky(Matrix view) {
            _skyIsOld = false;
            _pen.Sb.Begin(view);
            _pen.Alpha = 1f;
            _pen.F = new Frame(new Vector2(0f, _floor));
            _pen.Box(0, 2000, 9000, 4200, Palette.Hex(0x5A4B9C));
            for (int i = -10; i < 20; i++) {
                for (int k = 0; k < 16; k++) {
                    float x = i * 150 + k % 2 * 75, y = 190 + k * 108;
                    _pen.Oval(x, y, 15, 21, Palette.Hex(0x6858AB));
                    _pen.Circle(x - 17, y - 5, 7, Palette.Hex(0x6858AB));
                    _pen.Circle(x + 17, y - 5, 7, Palette.Hex(0x6858AB));
                }
            }
            _pen.Box(0, 66, 9000, 132, Palette.Hex(0x3F3473));
            _pen.Box(0, 132, 9000, 12, Palette.Hex(0xE5A93C));
            _pen.Box(0, -40, 9000, 90, Palette.Hex(0x8C4A52));
            _pen.Oval(430, -28, 420, 26, Palette.Hex(0x2F8F86));
            _pen.Oval(430, -28, 380, 19, Palette.Hex(0x3DAA9F));
            _pen.Box(0, -566, 9000, 1000, Palette.Hex(0x221A40));
            _pen.Sb.End();
        }

        protected override void DrawScene() {
            bool ready = !_scripts.Any;
            _pen.F = new Frame(Spot(DoorX, 0f));
            _set.Door(_time, _open.Clamped, _end == VanityEnding.FashionablyLate);
            _pen.F = new Frame(Spot(ClockX, ClockY + Poked(_clock)));
            _set.Clock(_clock.Clamped);
            _pen.F = new Frame(Spot(ShelfX, ShelfY));
            _pen.Box(0, -8, 170, 16, Palette.Hex(0x8A4B38), 5);
            for (int i = -1; i <= 1; i += 2) _pen.Line(i * 60, -16, i * 60, -36, 5, Palette.Hex(0x6E3A2E));

            DrawMirror();
            _pen.F = new Frame(Spot(TableX, 0f));
            _set.Table();
            if (_shown.Shoe == ShoeSpot.Sill || _end == VanityEnding.FairTrade) DrawShoe(ready);
            if (_duke.X.Value > -100f) {
                _pen.F = _duke.Frame(_floor, 2.5f).Move(0, _end == VanityEnding.BelleOfTheBall ? Hop(_time * 1.2f % 1f) * 6f : 0f);
                _set.Duke(_time, _end is VanityEnding.DoubleDate or VanityEnding.Footloose);
            }
            DrawThings(ready);
            DrawLadies(ready);
            DrawLight();
        }

        private void DrawMirror() {
            Vector2 at = Spot(MirrorX, MirrorY);
            _pen.F = new Frame(at);
            _set.Frame();
            float lit = _lit.Clamped;
            _pen.Box(0, 0, 380, 720, Color.Lerp(Palette.Hex(0x2C3A66), Palette.Hex(0x6FA3C4), lit), 190);

            _pen.Sb.PushClip(new RectangleF(at.X - 190f, at.Y - 360f, 380f, 720f), 190f);
            if (lit > 0.3f) {
                _pen.F = new Frame(Spot(MirrorX, InnerY - 6f));
                _pen.Box(0, -100, 400, 200, Palette.Hex(0x5A86A8));
                _pen.Box(0, 2, 400, 7, Palette.Hex(0xBFDCE8));
                bool there = !_isOut;
                if (there) {
                    _pen.F = _twin.Frame(_floor, TwinSize, true).Move(0, Poked(_twin));
                    _set.Lady(_time + 1f, _twinMood, 0f);
                    if (_shown.Mirrored == ShoeSpot.Foot) DrawTwinShoe(false);
                }
                if (_isIn) {
                    _pen.F = _lady.Frame(_floor, 0.8f).Move(0, MathF.Abs(MathF.Sin(_time * 9f)) * 8f);
                    _set.Lady(_time, VanitySprites.Mood.Shocked);
                }
                _pen.F = new Frame(at);
                _pen.Box(0, 0, 400, 740, new Color(Palette.Hex(0x7FC4E8), 0.24f));
                if (_fog > 0f) for (int i = 0; i < 6; i++) _pen.Circle(-60 + i * 37 % 110, 20 + i * 53 % 90, 60 + 50 * (1f - _fog), new Color(Color.White, 0.22f * _fog));
            }
            _pen.F = new Frame(at);
            _pen.Line(-150, 130, -30, 300, 10, new Color(Color.White, 0.16f));
            _pen.Line(-150, 60, 20, 300, 5, new Color(Color.White, 0.16f));
            if (_end == VanityEnding.BlessYou) _set.Cracks();
            _pen.Sb.PopClip();

            _pen.F = new Frame(Spot(MirrorX, 0f));
            _set.Sill();
            if (_shown.Mirrored == ShoeSpot.Sill && lit > 0.3f && !IsHeld(_takeGrip) && !_shown.IsCovered) DrawTwinShoe(!_scripts.Any && _shown.CanUse(Primp.Take));
            DrawGrab();
            DrawNext();
            if (_sheet.Value > 0.02f) {
                _pen.F = new Frame(at).Move(0, Poked(_sheet), 0f);
                _set.Sheet(_time, Math.Clamp(_sheet.Value, 0f, 1.05f));
            }
        }
        private void DrawTwinShoe(bool can) {
            _pen.F = _other.Frame(_floor, TwinSize, true).Move(0, Poked(_twin) * (_shown.Mirrored == ShoeSpot.Foot ? 1f : 0f) + 20f * Tug(Primp.Take));
            Usable(can, _set.Shoe);
        }
        /// <summary>What her reflection will do with the next move.</summary>
        private void DrawNext() {
            _pen.F = new Frame(Spot(MirrorX, MirrorY + 410f));
            _pen.Circle(0, 0, 56, Palette.Hex(0xB57C26));
            _pen.Circle(0, 0, 47, Palette.Hex(0x6FA3C4));
            if (!_shown.IsWatched || _shown.Late is not Primp late || _isOut) return;
            _pen.Circle(0, 0, 47, ColorOf(late));
            _pen.F = _pen.F.Move(0, 0, 0, 0.9f, true);
            _set.Icon(late);
        }
        private void DrawGrab() {
            if (_grab <= 0f) return;
            Vector2 from = Spot(InnerX + 50f, InnerY + 150f), to = Vector2.Lerp(from, Spot(SillX + 14f, SillY + 34f), Math.Clamp(_grab, 0f, 1f));
            _pen.Sb.FillLine(from, to, 15f, Palette.Hex(0xE0567F));
            _pen.Sb.FillLine(Vector2.Lerp(from, to, 0.6f), to, 12f, Palette.Hex(0xF7CDA8));
            _pen.Sb.FillCircle(to, 18f, Palette.Hex(0xF7CDA8));
        }

        private void DrawLadies(bool ready) {
            bool dances = _end is VanityEnding.BelleOfTheBall or VanityEnding.DoubleDate or VanityEnding.HopToIt or VanityEnding.Footloose, hops = _end == VanityEnding.HopToIt;
            if (_isOut) {
                float stomp = MathF.Max(0f, MathF.Sin(_time * 8f)) * 12f;
                _pen.F = _twin.Frame(_floor, 0.96f, true).Move(0, stomp);
                _set.Lady(_time + 1f, VanitySprites.Mood.Cross);
            }
            if (_isIn) return;
            float hop = hops ? MathF.Abs(MathF.Sin(_time * 6f)) * 46f : _end == VanityEnding.BelleOfTheBall ? Hop(_time * 1.2f % 1f) * 14f : 0f;
            if (!IsHeld(_ladyGrip)) {
                Frame f = _lady.Frame(_floor, 1f, dances).Move(0, hop + Poked(_lady) + 12f * Tug(Primp.Leave));
                if (hops) f = new Frame(f.Origin, 0.09f * MathF.Sin(_time * 6f), 1f, true);
                _pen.F = f;
                Usable(ready, () => _set.Lady(_time, _mood));
                if (_shown.Shoe == ShoeSpot.Foot && !IsHeld(_shoeGrip) && _end != VanityEnding.FairTrade) {
                    // It follows her around.
                    bool near = _end != null || MathF.Abs(_shoe.X.Value - FootX) < 2f && _shoe.Y.Value < 6f;
                    _pen.F = near ? f.Move(VanitySprites.Front, 2) : _shoe.Frame(_floor);
                    Lifted(Primp.Shoe);
                    Usable(ready, _set.Shoe);
                }
                if (_shown.IsWorn && !_scripts.Any || _shown.IsWorn && dances || _shown.IsWorn && MathF.Abs(_other.X.Value - RearX) < 2f) {
                    _pen.F = f.Move(VanitySprites.Rear, 2);
                    _set.Shoe();
                } else if (_shown.IsWorn) {
                    _pen.F = _other.Frame(_floor);
                    _set.Shoe();
                }
            }
            if (_shown.HasOther && !_shown.IsWorn && !IsHeld(_wearGrip)) {
                _pen.F = _other.Frame(_floor, 1f, true);
                Lifted(Primp.Wear);
                Usable(ready, _set.Shoe);
            }
        }
        private void Lifted(Primp move) => _pen.F = _pen.F.Move(0, 20f * Tug(move));
        private void DrawShoe(bool ready) {
            if (IsHeld(_backGrip)) return;
            _pen.F = _shoe.Frame(_floor);
            Lifted(Primp.Back);
            Usable(ready, _set.Shoe);
        }

        private void DrawThings(bool ready) {
            if (!IsHeld(_candleGrip)) {
                _pen.F = _candle.Frame(_floor);
                Lifted(Primp.Candle);
                Usable(ready, () => _set.Candle(_time, _lit.Value));
            }
            if (!IsHeld(_perfumeGrip)) {
                _pen.F = _perfume.Frame(_floor);
                Lifted(Primp.Perfume);
                Usable(ready, _set.Perfume);
            }
            if (!_shown.IsCovered && !IsHeld(_sheetGrip)) {
                _pen.F = new Frame(Spot(ShelfX, ShelfY));
                Lifted(Primp.Cover);
                Usable(ready, _set.Folded);
            }
            if (_end != VanityEnding.HotDate) return;
            for (int i = 0; i < 5; i++) {
                _pen.F = new Frame(FireAt + new Vector2(-96f + i * 48f, 36f - i * i % 3 * 12f));
                _art.Flame(_time + i, _shown.IsCovered ? 3.4f - MathF.Abs(i - 2) * 0.6f : 1.6f);
            }
        }

        private void DrawLight() {
            float dark = 1f - _lit.Clamped;
            if (dark > 0.02f) _pen.Sb.FillRectangle(new Vector2(-4000f, -400f), new Vector2(9000f, _floor + 466f), new Color(Palette.Hex(0x120C2E), 0.42f * dark));
            if (_lit.Value > 0.05f && !IsHeld(_candleGrip)) {
                _pen.F = new Frame(Spot(CandleX, TableY + 120f), 0f, 1f + 0.03f * MathF.Sin(_time * 9f));
                for (int i = 0; i < 2; i++) _pen.Circle(0, 0, 90 + i * 90, new Color(Palette.Hex(0xFFD98A), 0.1f * _lit.Clamped));
            }
            _hearts.Draw(_pen);
            if (_flash > 0f) _pen.Sb.FillRectangle(new Vector2(-4000f, -400f), new Vector2(9000f, 6000f), new Color(Palette.Cream, 0.75f * MathF.Min(1f, _flash)));
        }
    }
}
