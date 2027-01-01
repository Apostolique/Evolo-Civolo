using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class GardenStage {
        private static readonly Color Page = Palette.Hex(0xFFF7E6), Wall = Palette.Hex(0x7A5FA8), WallDark = Palette.Hex(0x6F549C), Under = Palette.Hex(0x3A2A58);

        public override void DrawSky(Matrix view) {
            _skyIsOld = false;
            _pen.Sb.Begin(view);
            _pen.Alpha = 1f;
            _pen.F = new Frame(new Vector2(0f, _floor));
            _pen.Box(0, 2000, 9000, 4200, Wall);
            for (int i = -24; i < 40; i++) for (int k = 0; k < 14; k++) _pen.Circle(i * 130 + k % 2 * 65, 60 + k * 120, 13, WallDark);
            _pen.Box(0, -566, 9000, 1000, Under);
            // The calendar hangs from a nail.
            _pen.Line(300, 1060, 540, 1240, 4, Palette.Ink);
            _pen.Line(780, 1060, 540, 1240, 4, Palette.Ink);
            _pen.Circle(540, 1240, 12, Palette.Hex(0xC9C2DA));
            _pen.Sb.End();
        }

        private bool Ready => !_scripts.Any && _end == null;
        /// <summary>It's in there, and not on its way or in someone's hand.</summary>
        private bool IsHere(Thing thing, Grip grip, int season) => _moving != thing && !IsHeld(grip) && MathF.Abs(thing.X.Value - Centers[season]) <= PictureWidth / 2f && thing.Y.Value >= Bases[season] - Below && thing.Y.Value < Bases[season] + Above;
        private void Draw(Thing thing, Grip grip, float scale, Action draw) {
            float tug = 0f;
            foreach (Carry move in grip.Drops) tug += Tug(move);
            _pen.F = thing.Frame(_floor, scale).Move(0, Poked(thing, 18f) / scale + 30f * tug);
            Usable(Ready && grip.Can(), draw);
        }

        protected override void DrawScene() {
            for (int i = 0; i < 4; i++) {
                float dusk = i == Summer ? Math.Clamp(_dusk.Value, 0f, 1f) : 0f;
                _pen.F = In(i, 0f, 0f);
                _pen.Box(0, (Above - Below) / 2f, PictureWidth, Above + Below, Color.Lerp(GardenSprites.Skies[i], Palette.Hex(0x53639A), dusk));
                DrawSkies(i);
                _pen.F = In(i, 0f, 0f);
                Color hill = Color.Lerp(GardenSprites.Hills[i], Palette.Hex(0x3B4A80), dusk);
                if (i == Summer) _pen.Box(0, 60, PictureWidth, 90, hill);
                else {
                    _pen.Oval(-112, 12, 136, 78, hill);
                    _pen.Oval(112, 12, 136, 92, hill);
                }
                _pen.Box(0, -Below / 2f + 8, PictureWidth, Below + 16, Color.Lerp(GardenSprites.Grounds[i], Palette.Hex(0x8F86A0), dusk * 0.6f));
                _pen.Box(0, -Below + 18, PictureWidth, 36, Color.Lerp(GardenSprites.Lows[i], Palette.Hex(0x7A7296), dusk * 0.6f));
            }
            DrawSpring();
            DrawSummer();
            DrawAutumn();
            DrawWinter();
            DrawPage();

            // Whatever goes from one to another passes over the edges.
            if (_moving == _sun) Draw(_sun, _sunGrip, SunScale, () => _art.Sun(_time, 0f, 0f));
            if (_moving == _cloud) Draw(_cloud, _cloudGrip, CloudScale, () => _art.Cloud(0.8f));
            if (_moving == _ice) Draw(_ice, _iceGrip, 1f, () => _set.Ice());
            if (_moving == _acorn) Draw(_acorn, _acornGrip, AcornScale, _set.Acorn);
            if (_moving == _man) Draw(_man, _manGrip, ManScale, () => _set.Snowman(_time));
            if (_moving == _squirrel) {
                _pen.F = _squirrel.Frame(_floor, 0.95f);
                _set.Squirrel(_time, 1f, false);
            }
        }
        private void DrawPage() {
            _pen.F = new Frame(new Vector2(0f, _floor));
            float low = Bases[Autumn] - Below, high = Bases[Spring] + Above, middle = (Bases[Spring] - Below + Bases[Autumn] + Above) / 2f;
            for (int i = 0; i < 3; i++) _pen.Box(20 + i * 520, (low + high) / 2f, 20, high - low + 40, Page, i == 1 ? 0 : 6);
            _pen.Box(540, low - 10, 1060, 20, Page, 6);
            _pen.Box(540, middle, 1060, 20, Page);
            _pen.Box(540, high + 14, 1060, 28, Page, 6);
            for (int i = 0; i < 18; i++) {
                _pen.Circle(64 + i * 56, high + 13, 7, Palette.Ink);
                _pen.Line(64 + i * 56, high + 13, 64 + i * 56, high + 32, 3.5f, Palette.Hex(0xC9C2DA));
            }
        }

        private void DrawSkies(int season) {
            if (season == Spring && _shown.IsRaining && _shown.SunIsAway && _end == null) {
                // Sun and rain.
                ReadOnlySpan<Color> colors = [Palette.Hex(0xF0605A), Palette.Hex(0xFFA23F), Palette.Hex(0xFFE05A), Palette.Hex(0x6CCB6A), Palette.Hex(0x5AA9E8)];
                for (int i = 0; i < colors.Length; i++) _pen.Arc(20, 40, 0.1f, MathF.PI - 0.1f, 216 - i * 13, 6.5f, colors[i]);
            }
            if (IsHere(_sun, _sunGrip, season)) Draw(_sun, _sunGrip, SunScale, () => _art.Sun(_time, _end == GardenEnding.Meltdown ? 0.5f : 0f, 0f));
            if (!IsHere(_cloud, _cloudGrip, season)) return;
            bool pours = season == Spring || season != Autumn && (_isBarely || _end != null);
            if (pours && _hasLanded) {
                Vector2 cloud = _pen.F.To(_cloud.At(_floor));
                for (int i = 0; i < 18; i++) {
                    float p = (_time * (season == Winter ? 0.5f : 1.5f) + i * 0.37f) % 1f, x = cloud.X - 66f + i * 53 % 136, y = (cloud.Y - 20f) * (1f - p);
                    if (season == Winter) _pen.Circle(x + 12f * MathF.Sin(p * 9f + i), y, 6, Color.White);
                    else _pen.Line(x, y, x, y + 20, 3, Palette.Water);
                }
            }
            Draw(_cloud, _cloudGrip, CloudScale, () => _art.Cloud(0.8f));
        }
        private void DrawTree(int season) {
            _pen.F = In(season, TreeX, -4f + Poked("tree", 8f));
            _set.Tree(_time, season, _end == GardenEnding.Nuts ? 0f : _grow.Value);
        }

        private void DrawSpring() {
            bool cold = _end == GardenEnding.ColdSnap;
            _pen.F = In(Spring, TreeX, 0f);
            if (_shown.IsPlanted && _moving != _acorn || _end == GardenEnding.Nuts) _pen.Oval(0, -6, 46, 13, Palette.Soil);
            else _pen.Oval(0, -6, 40, 9, GardenSprites.Lows[Spring]);
            if (_shown is { IsPlanted: true, Tree: 0 } && _end != GardenEnding.Nuts) _pen.Oval(0, 0, 26, 12, Palette.Hex(0x7A4A5A));
            DrawTree(Spring);
            for (int i = 0; i < 4; i++) {
                _pen.F = In(Spring, 0f, -8f - i % 2 * 14f + Poked("tulips", 10f));
                _set.Tulip(_time, 92 + i * 41, i % 3, cold);
            }
            bool eats = _end == GardenEnding.NosedOut;
            if (IsHere(_man, _manGrip, Spring)) Draw(_man, _manGrip, ManScale, () => _set.Snowman(_time, 0f, eats ? -1 : 1, !eats));
            float hop = Ready && _time % 5f < 0.5f ? Hop(_time % 5f / 0.5f) * 18f : 0f;
            _pen.F = In(Spring, BunnyX + (eats ? 40f : 0f), -14f + hop + Poked("bunny", 26f));
            _set.Bunny(_time, cold, eats);
            if (IsHere(_ice, _iceGrip, Spring)) Draw(_ice, _iceGrip, 1f, () => _set.Ice());
            if (_end == GardenEnding.Nuts) {
                _pen.F = _squirrel.Frame(_floor, 0.95f);
                _set.Squirrel(_time, 1f, true);
            }
        }

        private void DrawSummer() {
            bool flood = _storm.Value > 0.01f && (_end == GardenEnding.RainedOff || IsHere(_cloud, _cloudGrip, Summer));
            DrawTree(Summer);
            float rise = flood ? Math.Clamp(_storm.Value, 0f, 1f) * 130f : 0f;
            if (_grow.Value > 0.7f) {
                _pen.F = In(Summer, 0f, 0f);
                _pen.Oval(TreeX + 60f, -12, 150, 17, Color.Lerp(GardenSprites.Lows[Summer], Palette.Hex(0x9A7A58), 0.5f));
            }
            _pen.F = In(Summer, PoolX, -18f);
            _set.PoolBack();
            bool good = _end == GardenEnding.SummerBreak;
            if (IsHere(_man, _manGrip, Summer)) {
                Draw(_man, _manGrip, ManScale, () => _set.Snowman(_time, Math.Clamp(_melt.Value, 0f, 1f), _end is null or GardenEnding.SummerBreak ? 1 : -1, true, good));
            }
            float cold = _end switch { GardenEnding.ColdFeet => 1f, GardenEnding.RainedOff => 0f, _ => _dusk.Target > 0f ? MathF.Min(0.85f, 0.35f + _shown.Cold * 0.25f) : 0f };
            _pen.F = In(Summer, SwimmerX, MathF.Max(26f, rise - 4f) + 4f * MathF.Sin(_time * 2.1f) + Poked("swimmer", 22f), 0.92f);
            _set.Swimmer(_time, cold, good || _end is null && cold == 0f && _time % 4f < 1f);
            if (_end == GardenEnding.ColdFeet) {
                _pen.Box(0, 46, 128, 134, new Color(Palette.Hex(0xBDEBFA), 0.55f), 14);
                _pen.Line(-44, 92, -18, 104, 6, Color.White);
                _pen.Line(-46, 68, -34, 74, 6, Color.White);
            }
            if (_shown.IsCool && IsHere(_ice, _iceGrip, Summer)) {
                float melts = _shown.SunIsAway || good ? 1f : 0.84f + 0.06f * MathF.Sin(_time * 9f);
                _pen.F = _ice.Frame(_floor, melts).Move(0, 4f * MathF.Sin(_time * 2.6f));
                _set.Ice();
            }
            _pen.F = In(Summer, PoolX, -18f);
            _set.PoolFront(_time);
            if (rise <= 0f) return;
            _pen.F = In(Summer, 0f, 0f);
            _pen.Box(0, (rise - Below) / 2f, PictureWidth, rise + Below, new Color(Palette.Water, 0.8f));
            for (int i = -4; i <= 4; i++) _pen.Oval(i * 58 + 8 * MathF.Sin(_time * 2f + i), rise, 34, 7, Palette.WaterLight);
        }

        private void DrawAutumn() {
            DrawTree(Autumn);
            bool popped = _end == GardenEnding.PopCorn;
            for (int i = 0; i < 3; i++) {
                _pen.F = In(Autumn, 0f, -6f + Poked("corn", 10f), 1f);
                _set.Corn(_time, 118 + i * 48, popped);
            }
            // Leaves keep falling in there.
            for (int i = 0; i < 5; i++) {
                float p = (_time * 0.13f + i * 0.21f) % 1f;
                _pen.Oval(-210 + i * 97 + 30 * MathF.Sin(p * 11f + i), 330 * (1f - p) - 6, 9, 5, i % 2 == 0 ? Palette.Hex(0xE8503C) : Palette.Hex(0xFFD23F), p * 9f + i);
            }
            if (IsHere(_man, _manGrip, Autumn)) {
                bool crows = _end == GardenEnding.FallGuy;
                Draw(_man, _manGrip, ManScale, () => _set.Snowman(_time, 0f, crows ? -1 : 1));
                if (crows) for (int i = -1; i <= 1; i++) {
                    _pen.F = In(Autumn, 150f + i * 54f, i == 0 ? 190f : 72f, 0.95f, 0f, i > 0);
                    _set.Crow(_time + i);
                }
            }
            if (_end != GardenEnding.Nuts && _moving != _squirrel) {
                float anger = _shown.IsPlanted && !_shown.HasShade ? MathF.Min(1f, _shown.Hunger * 0.5f) : 0f;
                bool stolen = _end == GardenEnding.SquirreledAway;
                _pen.F = _squirrel.Frame(_floor, 0.95f).Move(0, -6f + Poked("squirrel", 24f));
                _set.Squirrel(_time, stolen ? 1f : anger, false);
                if (_shown.IsPlanted && !_shown.HasShade && !IsHeld(_acornGrip) && _end == null || stolen) Bubble(Spot(Autumn, SquirrelX + 62f, 168f), 42f, new Vector2(-38f, 42f), () => {
                    _pen.F = _pen.F.Move(0, -24);
                    _set.Acorn();
                });
                if (_shown.HasShade && _end == null) {
                    // There are plenty now.
                    for (int i = 0; i < 3; i++) {
                        _pen.F = In(Autumn, 42f + i * 26f, -14f + (i == 1 ? 24f : 0f), 0.62f, i * 0.3f - 0.3f);
                        _set.Acorn();
                    }
                }
            }
            if (!_shown.IsPlanted && IsHere(_acorn, _acornGrip, Autumn)) Draw(_acorn, _acornGrip, AcornScale, _set.Acorn);
            if (!popped) return;
            float full = Math.Clamp(_storm.Value, 0f, 1f);
            for (int i = 0; i < 44; i++) {
                float x = -222 + i % 8 * 60 + i / 8 % 2 * 30 + i * 7 % 5 * 4, y = -62 + i / 8 * 31 + i * 11 % 7 * 3;
                if (i > 44 * full) break;
                _pen.F = In(Autumn, x, y, 1.5f, i * 1.3f);
                _art.Popcorn();
            }
        }

        private void DrawWinter() {
            bool sunny = _end == GardenEnding.RudeAwakening, fed = _end == GardenEnding.SquirreledAway;
            DrawTree(Winter);
            _pen.F = In(Winter, 0f, 0f);
            _pen.Oval(IceX - 20f, -10, 66, 12, Palette.Hex(0xA9D8F0));
            _pen.F = In(Winter, DenX, -4f + Poked("bear", 8f));
            if (sunny || fed) _set.Bear(_time, sunny ? -1 : 1, fed);
            else {
                _set.Den(_time);
                for (int i = 0; i < 2; i++) {
                    float p = (_time * 0.4f + i * 0.5f) % 1f;
                    _pen.F = In(Winter, DenX + 46f + p * 24f, 110f + p * 60f, 1.1f * (0.6f + p * 0.6f));
                    _pen.Alpha = MathF.Sin(p * MathF.PI);
                    _art.Zed(1f, Palette.Cream);
                    _pen.Alpha = 1f;
                }
            }
            if (!_shown.IceIsUsed && IsHere(_ice, _iceGrip, Winter)) Draw(_ice, _iceGrip, 1f, () => _set.Ice());
            if (IsHere(_man, _manGrip, Winter)) Draw(_man, _manGrip, ManScale, () => _set.Snowman(_time, 0f, sunny ? -1 : 1));
            _pen.F = In(Winter, 0f, 0f);
            for (int i = 0; i < 9; i++) {
                float p = (_time * 0.11f + i * 0.17f) % 1f;
                _pen.Circle(-215 + i * 53 + 14 * MathF.Sin(p * 12f + i), 440 * (1f - p) - 10, 4.5f, Color.White);
            }
            bool snows = _storm.Value > 0.01f && IsHere(_cloud, _cloudGrip, Winter);
            if (!snows) return;
            float deep = Math.Clamp(_storm.Value, 0f, 1f) * 128f;
            _pen.Box(0, (deep - Below) / 2f, PictureWidth, deep + Below, GardenSprites.Grounds[Winter]);
            for (int i = -2; i <= 2; i++) _pen.Oval(i * 100, deep - 4, 62, 14, GardenSprites.Grounds[Winter]);
        }
    }
}
