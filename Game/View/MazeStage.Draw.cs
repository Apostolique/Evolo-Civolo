using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class MazeStage {
        private static readonly Color Under = Palette.Hex(0x3D4A2A);

        public override void DrawSky(Matrix view) {
            _skyIsOld = false;
            float dusk = Math.Clamp(_dusk.Value, 0f, 1f);
            Color Mix(params ReadOnlySpan<uint> colors) {
                float at = dusk * (colors.Length - 1);
                int i = Math.Min((int)at, colors.Length - 2);
                return Color.Lerp(Palette.Hex(colors[i]), Palette.Hex(colors[i + 1]), at - i);
            }
            _pen.Sb.Begin(view);
            _pen.Alpha = 1f;
            _pen.F = new Frame(new Vector2(0f, _floor));
            Color high = Mix(0x8AD4F2, 0xB0A8EA, 0xF2928E, 0x25244F), low = Mix(0xD8F1F6, 0xF6CFDF, 0xFDD6A2, 0x3F3B78);
            _pen.Box(0, 2400, 9000, 4200, high);
            for (int i = 0; i < 6; i++) _pen.Box(0, 900, 9000, 1000 - i * 140, Color.Lerp(high, low, (i + 1) / 6f));
            if (dusk > 0.75f) for (int i = 0; i < 60; i++) _pen.Circle(-900 + i * 1237 % 2900, 1000 + i * i * 71 % 700, 3 + i % 3, new Color(Palette.Cream, (dusk - 0.75f) * 4f));
            _pen.F = new Frame(new Vector2(560f - 120f * dusk, _floor - 1060f + 300f * dusk), 0f, 0.72f);
            if (dusk < 0.9f) _art.Sun(0f, 0f, 0f);
            _pen.F = new Frame(new Vector2(0f, _floor));
            for (int i = -6; i < 10; i++) _pen.Oval(i * 380 + 60, 880, 260, 92 + i * i % 3 * 16, Mix(0x93CE78, 0xA9BE84, 0xC4A278, 0x2C4660));
            _pen.Box(0, 400, 9000, 980, Mix(0xA8D86A, 0xA8D86A, 0xB4CF66, 0x3F6650));
            for (int i = 0; i < 90; i++) {
                float x = -1500 + i * 397 % 4100, y = 40 + i * 151 % 820;
                for (int k = -1; k <= 1; k++) _pen.Line(x + k * 5, y, x + k * 9, y + 13, 2.2f, Mix(0x8BC354, 0x8BC354, 0x98B552, 0x345845));
            }
            // The barn.
            _pen.Box(300, 905, 130, 90, Palette.Hex(0xD9483C));
            _pen.Triangle(222, 948, 378, 948, 300, 1002, Palette.Hex(0x8E3038), 4);
            _pen.Box(300, 890, 46, 60, Palette.Hex(0xF2ECDC), 3);
            _pen.Line(280, 864, 320, 916, 3, Palette.Hex(0xD9483C));
            _pen.Line(320, 864, 280, 916, 3, Palette.Hex(0xD9483C));
            _pen.Box(0, -566, 9000, 1000, Under);
            _pen.Box(0, -60, 9000, 16, Palette.Hex(0x7FB44C));
            _pen.Sb.End();
        }

        protected override void DrawScene() {
            bool ready = !_scripts.Any && _end == null, night = _end == MazeEnding.CropCircles;
            if (night) _pen.Light = Palette.Hex(0xB9BEE8);
            _pen.F = new Frame(Spot(CenterX, CenterY));
            _pen.Circle(0, 0, 424, MazeSprites.DirtDark);
            _pen.Circle(0, 4, 416, MazeSprites.Dirt);
            DrawWalls();
            DrawTaggedAlong(ready);
            if (_using != _tractor && !IsHeld(_tractorGrip) || _end == MazeEnding.CreamOfTheCrop) DrawTool(_tractor, _tractorGrip, TractorScale, () => _set.Tractor(_time, _end != null ? 1f : 0f), ready);
            if (_using != _bucket && !IsHeld(_bucketGrip)) DrawTool(_bucket, _bucketGrip, 1f, () => _set.Bucket(_shown.HasDrunk ? 0f : 1f), ready);
            if (_using != _shears && !IsHeld(_shearsGrip)) DrawTool(_shears, _shearsGrip, 1f, () => _set.Shears(0.25f), ready);
            if (_shown.HasWool && !IsHeld(_ballGrip)) DrawTool(_ball, _ballGrip, 1f, _set.Ball, ready);
            DrawFarmer();
            if (_using != _cloud && !IsHeld(_cloudGrip)) DrawTool(_cloud, _cloudGrip, CloudScale, () => _art.Cloud(0.6f), ready);

            if (_using == _shears) DrawTool(_shears, _shearsGrip, 1f, () => _set.Shears(0.5f + 0.5f * MathF.Sin(_time * 40f)), false);
            if (_using == _bucket) DrawTool(_bucket, _bucketGrip, 1f, () => _set.Bucket(1f), false);
            if (_using == _tractor && _end == null) DrawTool(_tractor, _tractorGrip, TractorScale * (_isMowing ? 1.5f : 1f), () => _set.Tractor(_time, 1f), false);
            if (_using == _cloud) {
                if (_isRaining) for (int i = 0; i < 16; i++) {
                    float p = (_time * 2f + i * 0.37f) % 1f;
                    _pen.F = new Frame(_cloud.At(_floor));
                    _pen.Line(-64 + i * 53 % 130, -30 - p * 170, -64 + i * 53 % 130, -48 - p * 170, 3, Palette.Water);
                }
                DrawTool(_cloud, _cloudGrip, CloudScale, () => _art.Cloud(0.6f), false);
            }
            _pen.Light = Color.White;
            if (!night) return;
            _pen.F = new Frame(Spot(CenterX, CenterY));
            float top = _saucer.Y.Value - CenterY;
            _pen.Triangle(0, top + 60, 330, -330, -330, -330, new Color(Palette.Hex(0xBFF5E4), 0.2f));
            _pen.F = _saucer.Frame(_floor, 1.5f).Move(0, 8f * MathF.Sin(_time * 2f));
            _set.Saucer(_time);
        }
        private void DrawTool(Thing thing, Grip grip, float scale, Action draw, bool ready) {
            float tug = grip.Hint is Turn hint ? Tug(hint) : 0f;
            _pen.F = thing.Frame(_floor, scale).Move(0, (Poked(thing) + 26f * tug) / scale);
            Usable(ready && grip.Can(), draw);
        }

        private void DrawWalls() {
            bool trimmed = _end == MazeEnding.CuttingCorners;
            float edge = CenterX + 440f - 880f * _mown;
            for (int i = 0; i < Maze.Walls; i++) {
                int count = (int)(MathF.Tau * Radii[i] / 45f);
                for (int k = 0; k < count; k++) {
                    float a = k * 360f / count;
                    if (a > 180f) a -= 360f;
                    if (IsOpen(i, a) || trimmed && i == 0 && MathF.Abs(a) < 56f) continue;
                    Plant(Polar(Radii[i], a), i * 100 + k, i == _bitten && MathF.Abs(MathF.Abs(a) - 180f) < 16f - i ? 0.55f : 1f);
                }
            }
            // What makes it a maze.
            ReadOnlySpan<Vector2> dead = [new(330f, 130f), new(330f, 36f), new(330f, -48f), new(330f, -142f), new(220f, 140f), new(220f, 28f), new(220f, -52f), new(220f, -140f)];
            for (int i = 0; i < dead.Length; i++) for (int k = -1; k <= 1; k += 2) Plant(Polar(dead[i].X + k * 16f, dead[i].Y), 400 + i * 2 + k, 0.9f);
            if (trimmed) for (int i = 0; i < 5; i++) {
                Vector2 at = Polar(385f, 46f - i * 23f);
                _pen.F = new Frame(Spot(at.X, at.Y - 40f), 0f, 0.95f, i % 2 == 1);
                _set.Topiary();
            }
            if (_mown <= 0f) {
                _pen.F = new Frame(Spot(CenterX, CenterY - 424f));
                _set.Shop(_font);
                _pen.F = new Frame(Spot(Straw.X, Straw.Y + Poked("scarecrow", 20f)), 0f, 0.84f);
                _set.Scarecrow(_time, _end == MazeEnding.StrawMan);
                _pen.F = _bull.Frame(_floor).Move(0, Poked(_bull));
                _set.Bull(_time, _end == MazeEnding.BullsEye);
            }
            if (_mown < 1f) return;
            for (int i = 0; i < 40; i++) {
                Vector2 at = Polar(60f + i * 97 % 340, i * 137.5f);
                _pen.F = new Frame(Spot(at.X, at.Y));
                for (int k = -1; k <= 1; k++) _pen.Line(k * 8, 0, k * 10, 13, 2.5f, Palette.Hex(0xC99A3A));
            }
            ReadOnlySpan<Vector3> bales = [new(190f, 62f, 1f), new(270f, 4f, 1.1f), new(230f, -62f, 1f), new(290f, 122f, 0.9f)];
            foreach (Vector3 b in bales) {
                Vector2 at = Polar(b.X, b.Y);
                _pen.F = new Frame(Spot(at.X, at.Y - 40f), 0f, b.Z);
                _set.Bale();
            }

            void Plant(Vector2 at, int seed, float size) {
                if (_mown > 0f && at.X > edge) return;
                _pen.F = new Frame(Spot(at.X, at.Y + Poked("corn", 8f)));
                _set.Plant(_time, seed, size * _size.Value);
            }
        }
        /// <summary>Whether there's a gap in that wall.</summary>
        private bool IsOpen(int wall, float angle) {
            if (_shown.Holes > wall && MathF.Abs(MathF.Abs(angle) - 180f) < 9f + wall * 6f) return true;
            return wall switch {
                1 => Near(102f, 11f) || Near(-26f, 11f) || Near(-112f, 11f),
                2 => Near(60f, 18f) || Near(0f, 18f) || Near(-80f, 18f),
                _ => false,
            };
            bool Near(float at, float half) => MathF.Abs(angle - at) < half;
        }

        /// <summary>Her and the sheep. She's in front until she's on it.</summary>
        private void DrawTaggedAlong(bool ready) {
            if (_end == MazeEnding.SheepThrills) {
                DrawSheep(false);
                DrawGirl(false);
                return;
            }
            DrawGirl(ready);
            DrawSheep(ready);
        }
        private void DrawGirl(bool ready) {
            if (IsHeld(_girlGrip) || _isShopping) return;
            if (_end == MazeEnding.CreamOfTheCrop) {
                _pen.F = new Frame(Spot(CenterX - 20f, CenterY - 60f), 0f, 1.25f);
                for (int i = -1; i <= 1; i += 2) {
                    float kick = MathF.Sin(_time * 10f + i) * 6f;
                    _pen.Line(20, 52 + i * 9, 66, 54 + i * 14 + kick, 6, Palette.Hex(0x3F5FB8));
                    _pen.Oval(72, 56 + i * 14 + kick, 7, 11, Palette.Hex(0xE8507E));
                }
                _set.Bale();
                return;
            }
            float fright = _end switch { MazeEnding.BullsEye or MazeEnding.GrowthSpurt => 1f, MazeEnding.SheepThrills => 0.45f + 0.06f * MathF.Sin(_time * 9f), MazeEnding.CropCircles => 1f, _ => 0f };
            _pen.F = _girl.Frame(_floor, GirlScale).Move(0, (Poked(_girl) + 22f * Tug(Turn.Ride)) / GirlScale);
            Usable(ready && _girlGrip.Can(), () => _set.Girl(_time, _walks && _end == null || _end == MazeEnding.BullsEye ? 1f : 0f, fright, _end == MazeEnding.KnitWit));
            if (_end == MazeEnding.GiftShop) {
                _pen.Box(-50, 34, 34, 36, Palette.Hex(0xF06C8A), 4);
                _pen.Arc(-50, 52, 0f, MathF.PI, 9, 2.5f, Palette.Ink);
                _pen.Box(0, 138, 50, 13, Palette.Hex(0x2F9E5B), 5);
                _pen.Box(20, 133, 34, 6, Palette.Hex(0x2F9E5B), 3);
            }
        }
        private void DrawSheep(bool ready) {
            if (IsHeld(_sheepGrip)) return;
            bool stuck = _end == MazeEnding.Bottleneck, tiny = _end == MazeEnding.Shrunk;
            MazeSprites.Mood mood = _end switch {
                MazeEnding.SheepThrills => MazeSprites.Mood.Happy,
                MazeEnding.Bottleneck or MazeEnding.Fleeced or MazeEnding.Shrunk or MazeEnding.CropCircles => MazeSprites.Mood.Scared,
                _ => _shown.IsThirsty && !_runs ? MazeSprites.Mood.Thirsty : MazeSprites.Mood.Calm,
            };
            float wiggle = stuck ? 0.06f * MathF.Sin(_time * 12f) : 0f;
            bool flip = _isSheepOut || _end == MazeEnding.SheepThrills;
            _pen.F = _sheep.Frame(_floor, stuck ? 1.22f : tiny ? 0.42f : 1f, flip).Move(24f * Tug(Turn.Bite), Poked(_sheep), wiggle);
            Usable(ready && _sheepGrip.Can(), () => _set.Sheep(_time, MathF.Max(0f, _fluff.Value), mood, _runs || stuck ? 1f : 0f, _eats));
            if (_shown.IsThirsty && _end == null && !_runs && !_scripts.Any && !IsHeld(_bucketGrip)) Bubble(_sheep.At(_floor) + new Vector2(30f, -168f), 38f, new Vector2(-12f, 62f), () => _art.Drop(0, -8, 14));
        }
        private void DrawFarmer() {
            bool cross = _end == MazeEnding.Fleeced, shaved = _end == MazeEnding.CloseShave;
            _pen.F = _farmer.Frame(_floor, FarmerScale).Move(0, Poked(_farmer) + (_walks && cross ? MathF.Abs(MathF.Sin(_time * 16f)) * 10f : 0f));
            _set.Farmer(_time, Math.Clamp(_wool.Value, 0f, 1f), cross || _shown.Doubt > 1, shaved);
            if (shaved) for (int i = 0; i < 2; i++) {
                float p = (_time * 0.8f + i * 0.5f) % 1f;
                _pen.Sb.FillStar(_pen.F.At(-34 + i * 72, 120 + i * 34), 4, 20f * MathF.Sin(p * MathF.PI) + 0.1f, 7f * MathF.Sin(p * MathF.PI) + 0.05f, Color.White);
            }
            if (_shown.Doubt == 0 || _shown.Blind > 0 || _end is not (null or MazeEnding.Fleeced)) return;
            string doubt = _end != null ? "!" : _shown.Doubt == 1 ? "?" : "??";
            Vector2 at = _farmer.At(_floor) + new Vector2(96f, -168f);
            Bubble(at, _shown.Doubt == 1 ? 36f : 46f, new Vector2(-50f, 42f), () => Centered(doubt, at.X, at.Y - 62f * 0.567f, 62f, 90f, _end != null ? Palette.Red : Palette.Ink));
        }
    }
}
