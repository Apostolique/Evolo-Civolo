using System;
using Microsoft.Xna.Framework;
using static GameProject.ParcelSprites;

namespace GameProject {
    public partial class ParcelStage {
        private static readonly Color Wall = Palette.Hex(0x9ED6CB), WallDark = Palette.Hex(0x8CC8BD), Under = Palette.Hex(0x233B49);

        public override void DrawSky(Matrix view) {
            _skyIsOld = false;
            _pen.Sb.Begin(view);
            _pen.Alpha = 1f;
            _pen.F = new Frame(new Vector2(0f, _floor));
            _pen.Box(0, 2000, 9000, 4200, Wall);
            for (int i = -24; i < 40; i++) _pen.Box(i * 120, 2000, 54, 4200, WallDark);
            // The front door, with a slot for letters.
            _pen.Box(880, 440, 400, 900, Palette.Hex(0xF2ECDC), 8);
            _pen.Box(880, 430, 340, 860, Palette.Hex(0xE8806A), 6);
            for (int i = 0; i < 2; i++) _pen.Box(800 + i * 160, 620, 120, 360, Palette.Hex(0xD96C58), 8);
            _pen.Box(880, 330, 150, 34, Palette.Hex(0xF2C14E), 8);
            _pen.Box(880, 330, 116, 12, Palette.Hex(0x6B3A2A), 4);
            _pen.Circle(745, 430, 17, Palette.Hex(0xF2C14E));
            // A picture of a fish, for her.
            _pen.Box(330, 900, 250, 180, Palette.Hex(0xF2C14E), 6);
            _pen.Box(330, 900, 218, 148, Palette.Hex(0xF7F0DE), 3);
            _pen.Oval(320, 900, 62, 34, Palette.Hex(0x5FA8D8));
            _pen.Triangle(370, 900, 408, 930, 408, 870, Palette.Hex(0x5FA8D8), 4);
            _pen.Circle(286, 908, 6, Palette.Ink);
            _pen.Box(0, 16, 9000, 34, Palette.Hex(0xF2ECDC));
            _pen.Box(0, -34, 9000, 68, Palette.Hex(0xC79A6E));
            for (int i = -20; i < 32; i++) _pen.Line(i * 170 + i * i % 3 * 30, -26 - i * i % 2 * 20, i * 170 + 100 + i * i % 3 * 30, -26 - i * i % 2 * 20, 2.5f, Palette.Hex(0xB08459));
            _pen.Box(0, -566, 9000, 1000, Under);
            _pen.Sb.End();
        }

        private float Height => BoxHeight * (1f - 0.8f * Math.Clamp(_fold.Value, 0f, 1.1f));
        private float Lift => 190f * _lift.Value;
        private Frame BoxFrame => new(Spot(BoxX, Lift + Poked(_lid, 6f)));

        protected override void DrawScene() {
            bool ready = !_scripts.Any, arch = _shown.HasArch && _flying?.Text != "U";
            _pen.F = BoxFrame;
            _set.BoxBack(Height);
            DrawHome();
            if (arch && _end != ParcelEnding.Folded) DrawArch(ready);
            if (_end == ParcelEnding.TightFit) {
                _pen.F = new Frame(Spot(ArchX, 200f));
                _pen.Circle(0, 0, 76, Palette.Ink);
                _set.Yellow("O", HoleTall / Tall);
                _pen.F = new Frame(Spot(ArchX, 200f), 0f, 2.1f);
                _set.Stuck(_time);
            }
            if (_end != ParcelEnding.Folded) {
                if (_shown.HasLadder) Standing("H", LadderX, LadderTall);
                if (_shown.HasPillar) Standing("T", PillarX, BoxHeight - 16f);
            }
            bool isOut = _end is ParcelEnding.TradingPlaces or ParcelEnding.PickOfTheLitter or ParcelEnding.Folded or ParcelEnding.BottomedOut or ParcelEnding.IfItFits || _man.X.Value > BoxX + 325f;
            if (_end == ParcelEnding.BottomedOut) {
                _pen.F = BoxFrame.Move(ManX - BoxX, 6f);
                _pen.Oval(0, 0, 66, 17, Under);
            }
            if (!isOut) DrawMan(ready);

            bool catIn = _end is ParcelEnding.TradingPlaces or ParcelEnding.IfItFits || _isOpen && _cat.X.Value < BoxX + 100f && _cat.Y.Value < BoxHeight;
            if (catIn) DrawCat();
            _pen.F = BoxFrame;
            _set.BoxFront(Height, Math.Clamp(_lid.Value, -0.05f, 1.1f), !_isOpen && _end is not (ParcelEnding.TradingPlaces or ParcelEnding.IfItFits));
            if (_end == ParcelEnding.Shipped) _set.Hands(Height);
            if (_end == ParcelEnding.Catpuccino) DrawCup();
            else if (!catIn) DrawCat();
            if (_shown.IsAway && _flying?.Text != "O" && _end != ParcelEnding.TradingPlaces && _end != ParcelEnding.IfItFits) {
                _pen.F = new Frame(Spot(OutX - 132f + 14f * MathF.Sin(_time * 6f), _size * Tall * 0.5f));
                _set.Yellow("O", _size, MathF.Sin(_time * 6f) * 0.4f);
            }
            DrawLetters(ready);
            if (isOut) DrawMan(ready);
            if (_flying != null) {
                _pen.F = new Frame(_tool.At(_floor), -_tool.A.Value);
                if (_isBee) for (int i = -1; i <= 1; i += 2) _pen.Oval(i * 8 - 10, 50 + 8 * MathF.Sin(_time * 70f), 13, 32, Palette.Cream, i * 0.5f);
                Outline(() => _set.Glyph(_flying.Text, _size * _grown, _tint));
                _set.Glyph(_flying.Text, _size * _grown, _tint);
            }
            if (_iris.Value > 0.01f) DrawIris();
        }
        private void Standing(string letter, float x, float tall) {
            _pen.F = BoxFrame.Move(x - BoxX, 12f + tall * 0.5f);
            _set.Yellow(letter, tall / Tall);
        }
        private void DrawArch(bool ready) {
            _pen.F = BoxFrame.Move(ArchX - BoxX, 0f);
            if (_shown.IsCut) {
                _pen.Box(0, 78, 118, 140, Wall);
                _pen.Circle(0, 148, 59, Wall);
                _pen.Box(0, 22, 118, 28, Palette.Hex(0xC79A6E));
            }
            _pen.F = BoxFrame.Move(ArchX - BoxX, ArchTall * 0.5f + 8f);
            Usable(ready && !_shown.IsCut, () => _set.Yellow("U", ArchTall / Tall, MathF.PI));
        }
        /// <summary>He has a rug and a plant now.</summary>
        private void DrawHome() {
            if (_end != ParcelEnding.HomeSweetHome) return;
            _pen.Oval(-20, 16, 190, 15, Palette.Hex(0xE8507E));
            _pen.Oval(-20, 16, 150, 10, Palette.Hex(0xF58BA8));
            _pen.Box(40, 270, 120, 96, Palette.Hex(0xF2C14E), 5);
            _pen.Box(40, 270, 98, 74, Palette.Hex(0xBFE3DC), 3);
            Frame f = _pen.F;
            _pen.F = f.Move(40, 272, 0f, 1.5f);
            _art.Heart(1f, Palette.Red);
            _pen.F = f;
            _pen.Box(238, 36, 60, 50, Palette.Hex(0xE8806A), 8);
            for (int i = -2; i <= 2; i++) _pen.Oval(238 + i * 24, 96 - MathF.Abs(i) * 9, 13, 42, i % 2 == 0 ? Palette.Leaf : Palette.Hex(0x3F8F5F), i * 0.45f);
            _pen.F = f.Move(FlagX - BoxX, FlagTall * 0.5f + 12f);
            _set.Glyph("F", FlagTall / Tall, Palette.Red);
        }

        private void DrawMan(bool ready) {
            if (_end == ParcelEnding.TightFit || IsHeld(_manGrip)) return;
            bool upset = _end is ParcelEnding.IfItFits or ParcelEnding.Folded or ParcelEnding.PickOfTheLitter or ParcelEnding.LowCeiling or ParcelEnding.Shipped or ParcelEnding.Closed || _end == ParcelEnding.BottomedOut;
            float away = _end is ParcelEnding.TradingPlaces or ParcelEnding.PickOfTheLitter or ParcelEnding.Folded or ParcelEnding.BottomedOut || _man.X.Value > BoxX + 325f ? 0f : Lift;
            _pen.F = _man.Frame(_floor, ManScale).Move(0, Poked(_man) + away / ManScale + 16f * (Tug(Letter.Go) + Tug(Letter.Climb)));
            if (_end == ParcelEnding.PickOfTheLitter) _pen.F = _pen.F.Move(0, 0, MathF.Sin(_time * 2.4f) * 0.08f);
            bool can = ready && _end == null && (_shown.CanUse(Letter.Climb) || _shown.CanUse(Letter.Go));
            float fright = upset ? 1f : _end == ParcelEnding.TradingPlaces ? 0.42f + 0.06f * MathF.Sin(_time * 8f) : 0f;
            Usable(can, () => _set.Man(_time, _walks ? 1f : 0f, fright));
            if (_end != ParcelEnding.LowCeiling) return;
            for (int i = 0; i < 3; i++) {
                float a = _time * 3f + i * 2.09f;
                _pen.Sb.FillStar(_pen.F.At(MathF.Cos(a) * 46f, 130f + MathF.Sin(a) * 12f), 5, 13f, 6f, Palette.LavaHot);
            }
        }
        private void DrawCat() {
            if (_end == ParcelEnding.TradingPlaces) {
                _pen.F = new Frame(Spot(BoxX, 24f), 0f, 1.5f);
                _set.Sitting(_time, Mood.Happy);
                return;
            }
            Mood mood = _end switch {
                ParcelEnding.IfItFits => Mood.Happy,
                ParcelEnding.LowCeiling => Mood.Cross,
                ParcelEnding.FurReal or ParcelEnding.Shipped => Mood.Shocked,
                ParcelEnding.Folded => Mood.Happy,
                ParcelEnding.PickOfTheLitter => Mood.Awake,
                _ => _shown.IsAwake || _runs ? Mood.Awake : Mood.Asleep,
            };
            bool rides = !_shown.IsAway && _end is not (ParcelEnding.PickOfTheLitter or ParcelEnding.IfItFits);
            _pen.F = _cat.Frame(_floor, _end == ParcelEnding.IfItFits ? 1.3f : 1f).Move(0, Poked(_cat, 20f) + (rides ? Lift - (BoxHeight - Height) * (_end == ParcelEnding.Folded ? 0f : 1f) : 0f));
            _set.Cat(_time, mood, _shown.IsAway && !_runs && _end == null ? 0.4f + 0.3f * MathF.Sin(_time * 6f) : 0f, null, _runs ? 1f : 0f);
            if (mood == Mood.Asleep) for (int i = 0; i < 3; i++) {
                float p = (_time * 0.4f + i / 3f) % 1f;
                _pen.F = new Frame(_cat.At(_floor) + new Vector2(-150f - p * 40f, -170f - p * 110f - Lift), 0f, 1.7f * (0.5f + p * 0.7f));
                _pen.Alpha = MathF.Sin(p * MathF.PI);
                _art.Zed(1f, Fur);
                _pen.Alpha = 1f;
            }
            if (_end == ParcelEnding.FurReal) {
                _pen.F = new Frame(Spot(OutX - 8f, 0f), 0f, 0.72f);
                _set.Cat(_time + 2f, Mood.Happy, 0f, Fluff);
            }
        }
        /// <summary>Poured in up to the top.</summary>
        private void DrawCup() {
            _pen.F = new Frame(Spot(OutX, 0f));
            _pen.Box(0, CupTall * 0.56f, 104, CupTall * 0.84f, Fur, 46);
            float wag = MathF.Sin(_time * 3f) * 16f;
            _pen.Line(60, CupTall * 0.9f, 124, CupTall + 24 + wag, 13, Fur);
            _pen.Line(124, CupTall + 24 + wag, 116, CupTall + 74 + wag, 12, Fur);
            _pen.F = new Frame(Spot(OutX, CupTall * 0.5f));
            _set.Yellow("U", CupTall / Tall);
            _pen.F = new Frame(Spot(OutX - 6f, CupTall + 32f));
            _set.CatHead(_time, Mood.Happy);
            _pen.F = new Frame(Spot(OutX, CupTall - 8f));
            for (int i = -1; i <= 1; i += 2) _pen.Oval(i * 50, 0, 24, 17, Fur);
        }

        private void DrawLetters(bool ready) {
            foreach (Tile tile in _letters) {
                if (IsGone(tile) || IsHeld(tile.Grip)) continue;
                float tug = 0f;
                if (tile.Grip.Hint is Letter hint) tug = Tug(hint) * (hint != Letter.Pillar || tile == _tees[0] ? 1f : 0f);
                Vector2 at = TitleAt(tile) - new Vector2(0f, Poked(tile, 22f) + 26f * tug);
                float turn = 0.05f * MathF.Sin(_time * 2f + tile.X) + 0.2f * tug;
                _pen.F = new Frame(at + new Vector2(5f, 8f), turn);
                _set.Glyph(tile.Text, _size, Palette.Ink);
                _pen.F = new Frame(at, turn);
                Usable(ready && tile.Grip.Can(), () => _set.Yellow(tile.Text, _size));
            }
        }
        /// <summary>That's all, folks.</summary>
        private void DrawIris() {
            float r = MathHelper.Lerp(1500f, 128f, Math.Clamp(_iris.Value, 0f, 1f));
            _pen.Sb.BorderCircle(Spot(ManX + 4f, 150f), 4000f, Palette.Hex(0x17222B), 4000f - r);
        }
    }
}
