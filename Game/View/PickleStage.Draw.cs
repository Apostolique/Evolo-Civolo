using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class PickleStage {
        public override void DrawSky(Matrix view) {
            _skyIsOld = false;
            _pen.Sb.Begin(view);
            _pen.Alpha = 1f;
            _pen.F = new Frame(new Vector2(0f, _floor));
            _pen.Box(0, 2000, 9000, 4200, Palette.Hex(0x3B2F6B));
            _pen.Oval(700, 980, 900, 420, Palette.Hex(0x473A7E));
            _pen.Oval(720, 980, 560, 260, Palette.Hex(0x554692));
            for (int i = -6; i < 12; i++) _pen.Oval(i * 260 + 60, 1210 + i * i % 3 * 26, 210, 74, Palette.Hex(0x2C2355));
            // The sea.
            _pen.Box(0, 90, 9000, 600, Palette.Hex(0x1E5C86));
            _pen.Box(0, 10, 9000, 600, Palette.Hex(0x1A4D76));
            _pen.Box(0, -80, 9000, 600, Palette.Hex(0x164066));
            for (int i = -12; i < 22; i++) _pen.Box(i * 168 + 40, 372 - i * i % 4 * 58, 76, 6, Palette.Hex(0x3C86AE), 3);
            // The cliff everyone stands on.
            _pen.Box(-2720, -120, 7200, 320, Palette.Hex(0x3A2A4F), 34);
            _pen.Box(-2720, -14, 7200, 88, Palette.Hex(0x3F8A5B), 34);
            _pen.Box(-2720, -36, 7200, 60, Palette.Hex(0x2F7150), 30);
            _pen.Box(0, -566, 9000, 1000, Palette.Hex(0x1B1636));
            _pen.Sb.End();
        }

        protected override void DrawScene() {
            DrawShip();
            DrawTower();
            _pen.F = new Frame(Spot(PlantX, 0f));
            _set.Plant(_time);
            if (_shown.Spot == CucumberSpot.Plant) DrawCucumber();
            DrawWire();
            DrawMan();
            DrawJar();
            DrawGull();
            if (_end is PickleEnding.SeaCucumber or PickleEnding.Takeaway) DrawCucumber();
            if (_end is PickleEnding.SeaCucumber) {
                _pen.F = new Frame(Spot(SeaX + 20f, 60f));
                _pen.Box(0, 0, 210, 110, Palette.Hex(0x164066), 30);
            }
            DrawSea();
            if (_bulbFlies) {
                _pen.F = _bulb.Frame(_floor).Move(0, -48, 0, 1.55f);
                _art.Bulb(false, false);
            }
            DrawCloud();
            DrawPieces();
            DrawBolt();
        }

        private void DrawShip() {
            float p = _ship.Value;
            bool wrecked = _end is PickleEnding.OnTheRocks or PickleEnding.NightLight && p > 0.97f;
            bool leaves = p < 0f;
            float near = Math.Clamp(MathF.Abs(p), 0f, 1f);
            Vector2 at = leaves ? Spot(1010f + 400f * near, 378f) : Spot(1010f - 72f * near, 378f - 96f * near);
            float bob = wrecked ? 0f : MathF.Sin(_time * 1.5f) * 5f;
            _pen.F = new Frame(at + new Vector2(0f, bob), wrecked ? 0.3f : MathF.Sin(_time * 1.2f) * 0.05f, 0.42f + 0.5f * near, leaves);
            _set.Ship(_time, _end == null ? near > 0.6f : !leaves);
            _pen.F = new Frame(Spot(770f, 296f), 0f, 1.1f);
            _set.Rocks();
            _pen.F = new Frame(Spot(770f, 280f));
            _pen.Box(0, -8, 260, 18, Palette.Hex(0x1A4D76), 8);
        }

        private void DrawTower() {
            Color light = Palette.Hex(0xD9FF57);
            float glow = _glow.Clamped;
            _pen.F = new Frame(Spot(LampX, 0f), _tilt.Value);
            Vector2 lamp = _pen.F.At(0f, 760f);
            if (glow > 0.6f) {
                // The beams go around.
                for (int i = 0; i < 2; i++) {
                    float turn = MathF.Cos(_beam * 1.1f) * (i == 0 ? 1f : -1f);
                    float reach = turn < 0f ? -1600f : 1600f, wide = 330f * MathF.Abs(turn);
                    _pen.Sb.FillTriangle(lamp, lamp + new Vector2(reach, -wide), lamp + new Vector2(reach, wide), new Color(light, 0.2f * glow));
                    _pen.Sb.FillTriangle(lamp, lamp + new Vector2(reach, -wide * 0.5f), lamp + new Vector2(reach, wide * 0.5f), new Color(light, 0.25f * glow));
                }
            }
            if (glow > 0.02f) {
                float r = 1f + 0.04f * MathF.Sin(_time * 7f);
                _pen.Sb.FillCircle(lamp, 300f * glow * r, new Color(light, 0.14f));
                _pen.Sb.FillCircle(lamp, 200f * glow * r, new Color(light, 0.2f));
            }
            Frame tower = new(Spot(LampX, 0f), _tilt.Value);
            _pen.F = tower;
            _set.Tower(glow, light, _end is PickleEnding.BrightSpark or PickleEnding.TossedSalad or PickleEnding.SoupOfTheDay, () => {
                if (!_shown.BulbIsOut && _end != PickleEnding.BrightSpark) {
                    Vector2 pull = PullOf(_bulbGrip);
                    _pen.F = tower.Move(pull.X, 694 - pull.Y + 20f * Tug(Tinker.Bulb), 0, 1.55f);
                    Usable(!_scripts.Any, () => _art.Bulb(false, false));
                }
                if (_shown.Spot == CucumberSpot.Lamp && _end is null or PickleEnding.GreenLight or PickleEnding.NightLight or PickleEnding.OnTheRocks) DrawCucumber();
                _pen.F = tower;
            });
            if (_end == PickleEnding.SoupOfTheDay) {
                _pen.F = tower;
                for (int i = 0; i < 7; i++) _pen.Line(-96 + i * 32, 650, -96 + i * 32, 650 - (60 + i * 47 % 130) * MathF.Min(1f, _salad), 13, Palette.Hex(0x93CBA6));
            }
        }

        private void DrawCucumber() {
            if (IsHeld(_cucumberGrip)) return;
            PickleSprites.Look look = _end switch {
                PickleEnding.GreenLight or PickleEnding.NightLight => PickleSprites.Look.Bright,
                PickleEnding.Takeaway or PickleEnding.TallOrder => PickleSprites.Look.Worried,
                _ when _shown.Flavor == Flavor.Pickled => PickleSprites.Look.Sour,
                _ => PickleSprites.Look.Calm,
            };
            float lit = _end is PickleEnding.GreenLight or PickleEnding.NightLight ? 0.75f + 0.25f * MathF.Sin(_time * 9f) : 0f;
            float size = _size.Value * (_shown.Spot switch { CucumberSpot.Jar => 0.74f, CucumberSpot.Lamp when _end != PickleEnding.SeaCucumber => 0.88f, _ => 1f });
            _pen.F = _cucumber.Frame(_floor).Move(0, 24f * Tug(Tinker.Feed) + (_end == PickleEnding.SeaCucumber ? MathF.Sin(_time * 2f) * 8f : 0f), 0, size);
            Usable(!_scripts.Any, () => _set.Cucumber(_time, _shown.Flavor, look, lit));
            if (_end == PickleEnding.SeaCucumber) _set.Snorkel();
        }

        private void DrawWire() {
            Vector2 end = IsHeld(_plugGrip) ? _carry - new Vector2(0f, 30f) : _plug.Frame(_floor).At(0f, 36f + 20f * Tug(Tinker.Dip));
            Color c = Palette.Hex(0xF2A03D);
            Span<Vector2> way = stackalloc Vector2[16];
            Wire(way, end);
            for (int i = 1; i < way.Length; i++) _pen.Sb.FillLine(way[i - 1], way[i], 5f, c);
            if (_shown.Wire == WireEnd.Ground && !IsHeld(_plugGrip)) {
                _pen.F = new Frame(Spot(464f, 20f));
                _pen.Oval(0, 0, 44, 13, Palette.Hex(0x6B4A3A));
            }
            if (IsHeld(_plugGrip)) return;
            _pen.F = _plug.Frame(_floor).Move(0, 20f * Tug(Tinker.Dip));
            Usable(!_scripts.Any, _set.Plug);
        }
        /// <summary>From the rod, down the side of the tower, to the plug.</summary>
        private void Wire(Span<Vector2> way, Vector2 end) {
            var tower = new Frame(Spot(LampX, 0f), _tilt.Value);
            way[0] = tower.At(0f, 944f);
            way[1] = tower.At(70f, 882f);
            way[2] = tower.At(124f, 826f);
            way[3] = tower.At(128f, 640f);
            Vector2 from = way[3], middle = (from + end) * 0.5f + new Vector2(40f, 60f + Vector2.Distance(from, end) * 0.18f);
            for (int i = 4; i < way.Length; i++) {
                float p = (i - 3f) / (way.Length - 4f);
                way[i] = Vector2.Lerp(Vector2.Lerp(from, middle, p), Vector2.Lerp(middle, end, p), p);
            }
        }

        private void DrawBolt() {
            if (_bolt <= 0f) return;
            _pen.Sb.FillRectangle(new Vector2(-4000f, -400f), new Vector2(9000f, 6000f), new Color(Palette.Cream, 0.42f * MathF.Max(0f, _bolt - 0.55f) / 0.45f));
            if (_bolt < 0.45f) return;
            Vector2 from = _cloud.At(_floor) + new Vector2(-50f, 40f), to = RodTip;
            int jitter = (int)(_bolt * 9f);
            Zigzag(from, to, jitter, 46f);
            Span<Vector2> way = stackalloc Vector2[16];
            Wire(way, _plug.Frame(_floor).At(0f, 36f));
            for (int i = 1; i < way.Length; i++) _pen.Sb.FillLine(way[i - 1], way[i], 9f, Palette.LavaHot);
            for (int i = 1; i < way.Length; i++) _pen.Sb.FillLine(way[i - 1], way[i], 4f, Color.White);
            if (_end == PickleEnding.HairRaiser) Zigzag(Spot(LampX, 760f), Spot(555f, 250f), jitter, 40f);
        }
        private void Zigzag(Vector2 from, Vector2 to, int seed, float wide) {
            Vector2 side = Vector2.Normalize(new Vector2(to.Y - from.Y, from.X - to.X));
            for (int pass = 0; pass < 2; pass++) {
                Vector2 old = from;
                for (int i = 1; i <= 6; i++) {
                    float off = i == 6 ? 0f : ((i * 37 + seed * 53) % 11 / 5f - 1f) * wide;
                    Vector2 at = Vector2.Lerp(from, to, i / 6f) + side * off;
                    _pen.Sb.FillLine(old, at, pass == 0 ? 13f : 6f, pass == 0 ? Palette.LavaHot : Color.White);
                    old = at;
                }
            }
        }

        private void DrawMan() {
            PickleSprites.Keeper mood = _end switch {
                null => PickleSprites.Keeper.Waiting,
                PickleEnding.GreenLight => PickleSprites.Keeper.Happy,
                PickleEnding.TossedSalad when _salad >= 1f => PickleSprites.Keeper.Spa,
                PickleEnding.SoupOfTheDay when _salad >= 0.7f => PickleSprites.Keeper.Slimed,
                PickleEnding.NightLight => PickleSprites.Keeper.Asleep,
                PickleEnding.HairRaiser => PickleSprites.Keeper.Spiky,
                PickleEnding.MidnightSnack => PickleSprites.Keeper.Chewing,
                PickleEnding.SourPuss => PickleSprites.Keeper.Sour,
                PickleEnding.SeaCucumber => PickleSprites.Keeper.Waiting,
                _ => PickleSprites.Keeper.Scared,
            };
            _pen.F = _man.Frame(_floor, 1.7f).Move(0, Poked(_man));
            _set.Man(_time, mood);
            if (_cucumber.X.Value is > 560f and < 720f && _shown.Spot != CucumberSpot.Jar && !IsHeld(_cucumberGrip) && _eaten < 1f || _end is PickleEnding.MidnightSnack) {
                // What's left of it.
                _pen.F = new Frame(Spot(634f, 128f), 0.2f, 0.5f * _size.Value);
                _set.Slice(40);
            }
            if (_end != PickleEnding.NightLight) return;
            for (int i = 0; i < 2; i++) {
                float p = (_time * 0.4f + i * 0.5f) % 1f;
                _pen.F = new Frame(Spot(600f + p * 40f, 300f + p * 90f), 0f, 1.2f + p * 0.7f);
                _art.Zed(1f, new Color(Palette.Cream, MathF.Min(1f, MathF.Min(p, 1f - p) * 5f)));
            }
        }

        private void DrawJar() {
            if (!IsHeld(_jarGrip)) {
                Frame jar = _jar.Frame(_floor).Move(0, 22f * Tug(Tinker.Fill));
                _pen.F = jar;
                bool can = _shown.CanUse(Tinker.Fill) && !_scripts.Any;
                if (can && _end == null) Outline(() => _set.Jar(_shown.Water, _water.Clamped, false, () => { }));
                _pen.F = jar;
                _set.Jar(_shown.Water, _water.Clamped, _shown.LidIsOn, () => {
                    if (_shown.Spot == CucumberSpot.Jar && _end != PickleEnding.Takeaway) DrawCucumber();
                    _pen.F = jar;
                });
            }
            if (_shown.LidIsOn || IsHeld(_lidGrip)) return;
            _pen.F = _lid.Frame(_floor).Move(0, 22f * Tug(Tinker.Lid));
            Usable(_shown.IsTempting && !_scripts.Any, _set.Lid);
        }

        private void DrawGull() {
            _pen.F = new Frame(Spot(840f, 0f));
            _pen.Box(0, 66, 56, 160, Palette.Hex(0x8A4B38), 10);
            _pen.Box(14, 66, 24, 160, Palette.Hex(0x6E3A2E), 10);
            _pen.Box(0, 142, 74, 18, Palette.Hex(0xA8633F), 7);
            bool flies = _end == PickleEnding.Takeaway || _gull.Y.Value > 152f;
            _pen.F = _gull.Frame(_floor, 1.15f).Move(0, Poked(_gull) + (flies ? MathF.Sin(_time * 3f) * 10f : 0f));
            _set.Gull(_time, flies, _shown.IsTempting);
            if (_shown.IsTempting && _end == null && !_scripts.Any) {
                Bubble(Spot(900f, 352f), 54f, new Vector2(-66f, 96f), () => {
                    _pen.F = _pen.F.Move(0, 0, 0, 0.4f);
                    _set.Cucumber(0f, Flavor.Raw, PickleSprites.Look.Calm);
                });
            }
        }

        private void DrawSea() {
            // A few waves, in front of whatever is in the water.
            for (int i = 0; i < 4; i++) {
                float x = 900f + i * 62f + MathF.Sin(_time * 0.9f + i) * 14f;
                _pen.F = new Frame(Spot(x, 108f - i % 2 * 50f));
                _pen.Arc(0, 0, 0.5f, MathF.PI - 0.5f, 24, 4, Palette.Hex(0x3C86AE));
            }
            if (_end != PickleEnding.FishFry) return;
            for (int i = 0; i < 3; i++) {
                _pen.F = new Frame(Spot(900f + i * 64f, 82f + i % 2 * 56f + MathF.Sin(_time * 1.7f + i) * 6f), MathF.Sin(_time + i) * 0.1f, 0.8f, i % 2 == 0);
                _set.Fish(_time, i == 1);
            }
        }

        private void DrawCloud() {
            _pen.F = _cloud.Frame(_floor, 1.75f).Move(MathF.Sin(_time * 0.6f) * 6f, MathF.Sin(_time * 1.1f) * 4f + Poked(_cloud) + 8f * Tug(Tinker.Zap) + 5f * Tug(Tinker.Rain));
            Usable(!_scripts.Any, () => _art.Cloud(1f));
        }

        /// <summary>What's left of a cucumber that wasn't ready.</summary>
        private void DrawPieces() {
            if (_end == PickleEnding.TallOrder || _size.Value > 1.6f) {
                _pen.F = _cucumber.Frame(_floor, _size.Value);
                _set.Cucumber(_time, Flavor.Raw, PickleSprites.Look.Worried);
            }
            if (_end != PickleEnding.TossedSalad) return;
            float p = Math.Clamp(_salad, 0f, 1f);
            for (int i = 0; i < 9; i++) {
                float x = 60f + i * 92f;
                if (i == 5) continue;
                Vector2 from = Spot(LampX, 760f), to = Spot(x, 26f - i % 2 * 24f);
                _pen.F = new Frame(Vector2.Lerp(from, to, p) - new Vector2(0f, Hop(p) * (140f + i * 29 % 120)), i);
                _set.Slice(24 + i % 3 * 5);
            }
        }
    }
}
