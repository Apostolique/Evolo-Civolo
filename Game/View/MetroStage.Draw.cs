using System;
using Microsoft.Xna.Framework;
using static GameProject.MetroSprites;

namespace GameProject {
    public partial class MetroStage {
        public override void DrawSky(Matrix view) {
            _skyIsOld = false;
            _pen.Sb.Begin(view);
            _pen.Alpha = 1f;
            _pen.Sb.FillRectangle(new Vector2(-4000f, -400f), new Vector2(9000f, 6000f), Palette.Hex(0x241C38));
            _pen.Sb.End();
        }

        protected override void DrawScene() {
            DrawOutside();
            if (_inspectorStop is int stop) {
                _pen.F = new Frame(_inspector.At(_floor) + new Vector2(Station(stop), 0f), 0f, 0.92f);
                _set.Inspector(_time, 0f, stop == Metro.Museum ? Mood.Fine : Mood.Happy);
            }
            if (IsOut) DrawCowOutside();
            DrawDoors();
            DrawWalls();
            DrawLine();
            DrawBench();
            if (_end != MetroEnding.PileUp) DrawMan();
            DrawBucket();
            if (!IsOut) DrawCow();
            if (_end == MetroEnding.PileUp) DrawMan();
            if (_inspectorStop == null) {
                _pen.F = _inspector.Frame(_floor);
                _set.Inspector(_time, _arm.Value, _gasp || _end == MetroEnding.HolyCow ? Mood.Shocked : Mood.Fine);
                if (_end == MetroEnding.HolyCow) for (int i = 0; i < 3; i++) _pen.Sb.FillCircle(new Vector2(640f + MathF.Cos(_time * 3f + i * 2.1f) * 62f, _floor - 150f + MathF.Sin(_time * 3f + i * 2.1f) * 20f), 9f, Palette.LavaHot);
            }
            if (_gets is Commute item) {
                _pen.F = _item.Frame(_floor);
                Draw(item);
            }
            DrawFlood();
            DrawBubble();
            if (_end == MetroEnding.EndOfTheLine) _pen.Sb.FillRectangle(new Vector2(-4000f, -400f), new Vector2(9000f, _floor + 490f), new Color(Palette.Hex(0x120C33), 0.45f));
        }

        private bool IsOut => _end is MetroEnding.GreenerPastures or MetroEnding.CitySlicker or MetroEnding.AllYouCanEat or MetroEnding.Mooseum or MetroEnding.TeachersPet or MetroEnding.FareDodger;

        private void Draw(Commute item) {
            switch (item) {
                case Commute.Hat: _set.Hat(); break;
                case Commute.Ticket: _set.Ticket(); break;
                case Commute.Paper: _set.Paper(); break;
                case Commute.Flowers: _set.Flowers(); break;
                case Commute.Broom: _set.Broom(); break;
                default: _set.Trousers(); break;
            }
        }

        private void Rect(float left, float bottom, float right, float top, Color c, float r = 0f) => _pen.Sb.FillRectangle(new Vector2(left, _floor - top), new Vector2(right - left, top - bottom), c, r);

        private void DrawOutside() {
            Color dark = Palette.Hex(0x2B2540);
            Rect(-60f, -20f, 1140f, 1000f, dark);
            // The walls of the tunnel go by.
            float shift = _track * Apart % 260f;
            for (int i = -1; i < 7; i++) {
                float x = i * 260f - shift;
                Rect(x, -20f, x + 24f, 1000f, Palette.Hex(0x3A3254));
                _pen.Sb.FillCircle(new Vector2(x + 140f, _floor - 660f), 13f, Palette.LavaHot);
                _pen.Sb.FillCircle(new Vector2(x + 140f, _floor - 660f), 30f, new Color(Palette.LavaHot, 0.2f));
            }
            for (int i = 0; i <= Metro.Stops; i++) {
                float x = Station(i);
                if (MathF.Abs(x) < 2300f) DrawStation(i, x);
            }
        }
        private void DrawStation(int i, float x) {
            const float L = -350f, R = 1450f;
            Color wall = i switch {
                0 => Palette.Hex(0x6F86E8), 1 => Palette.Hex(0xFFC3D0), 2 => Palette.Hex(0xF3D9A4), 3 => Palette.Hex(0xF2A65A), 4 => Palette.Hex(0x8AD4F2), _ => Palette.Hex(0x3C3550),
            };
            Color ground = i switch {
                0 => Palette.Hex(0x8C93A8), 1 => Palette.Hex(0xC98B6A), 2 => Palette.Hex(0xB98A5A), 3 => Palette.Hex(0xA8633F), 4 => Palette.Hex(0x58C46B), _ => Palette.Hex(0x554C6E),
            };
            Rect(x + L, -20f, x + R, 1000f, wall);
            if (i == 4) {
                _pen.Sb.FillCircle(new Vector2(x + 930f, _floor - 640f), 48f, Palette.LavaHot);
                _pen.F = new Frame(new Vector2(x + 690f, _floor - 560f), 0f, 0.7f);
                _art.Cloud(0f);
                _pen.Sb.FillCircle(new Vector2(x + 180f, _floor - 200f), 330f, Palette.Hex(0x6BCB7A));
                _pen.Sb.FillCircle(new Vector2(x + 560f, _floor + 260f), 520f, Palette.Hex(0x7FD68A));
                _pen.Sb.FillCircle(new Vector2(x + 1080f, _floor + 230f), 460f, Palette.Hex(0x6BCB7A));
                _pen.F = new Frame(new Vector2(x + 940f, _floor - 210f));
                _pen.Box(0, 50, 26, 110, Palette.Hex(0x8A5636), 6);
                _pen.Circle(0, 150, 72, Palette.Hex(0x3F9B57));
                _pen.Circle(-44, 120, 46, Palette.Hex(0x3F9B57));
            }
            Rect(x + L, -20f, x + R, 62f, ground);
            if (i < 4) Rect(x + L, 20f, x + R, 30f, Palette.LavaHot);
            _pen.F = new Frame(new Vector2(x, _floor));
            switch (i) {
                case 0:
                    // A poster of the city, and a machine with tickets.
                    for (int j = -7; j < 7; j++) {
                        float h = (j < 0 ? 470 : 250) + (j + 7) * 97 % 210;
                        _pen.Box(590 + j * 74, 62 + h / 2, 66, h, Palette.Hex(0x4C62C8), 4);
                        for (int k = 0; k < (int)h / 60; k++) _pen.Box(576 + j * 74 + k % 2 * 26, 110 + k * 54, 14, 20, Palette.Hex(0xFFE08A), 2);
                    }
                    _pen.Box(860, 232, 190, 344, Palette.Red, 18);
                    _pen.Box(860, 344, 146, 72, Palette.Hex(0x23406E), 10);
                    _pen.Box(860, 292, 130, 14, Palette.Ink, 6);
                    for (int j = 0; j < 6; j++) _pen.Circle(822 + j % 3 * 38, 210 - j / 3 * 38, 12, Palette.Cream);
                    break;
                case 1:
                    for (int j = -12; j < 9; j++) _pen.Box(620 + j * 44, 560, 44, 90, (j & 1) == 0 ? Palette.Hex(0xE8507E) : Palette.Cream);
                    for (int j = -12; j < 9; j++) _pen.Circle(620 + j * 44, 515, 22, (j & 1) == 0 ? Palette.Hex(0xE8507E) : Palette.Cream);
                    _pen.Box(980, 300, 14, 500, Palette.Hex(0x8A5636));
                    _pen.Box(850, 190, 290, 110, Palette.Hex(0xA8633F), 10);
                    _pen.Box(850, 216, 290, 16, Palette.Hex(0xC9764A));
                    _pen.Circle(760, 100, 46, Palette.Ink);
                    _pen.Circle(760, 100, 30, Palette.Hex(0xC9764A));
                    _pen.Circle(940, 100, 46, Palette.Ink);
                    _pen.Circle(940, 100, 30, Palette.Hex(0xC9764A));
                    if (_end != MetroEnding.AllYouCanEat) {
                        _set.Blossom(740, 276, Palette.Hex(0x8E6FD0), 1.3f);
                        _set.Blossom(960, 276, Palette.Hex(0xFF8A3D), 1.3f);
                    }
                    break;
                case 2:
                    for (int j = -3; j < 3; j++) {
                        _pen.Box(640 + j * 170, 350, 54, 580, Palette.Hex(0xFFF0D0), 6);
                        _pen.Box(640 + j * 170, 640, 84, 30, Palette.Hex(0xE0BC7E), 6);
                        _pen.Box(640 + j * 170, 74, 84, 30, Palette.Hex(0xE0BC7E), 6);
                    }
                    break;
                case 3:
                    _pen.Box(810, 400, 330, 220, Palette.Hex(0x8A5636), 10);
                    _pen.Box(810, 400, 300, 190, Palette.Hex(0x2F6B55), 6);
                    _pen.Arc(740, 410, 0f, MathF.Tau, 26, 5, Palette.Cream);
                    _pen.Line(790, 384, 790, 440, 3, Palette.Cream);
                    _pen.Line(766, 412, 816, 412, 3, Palette.Cream);
                    _pen.Arc(860, 410, 0f, MathF.Tau, 26, 5, Palette.Cream);
                    for (int j = 0; j < 3; j++) _pen.Box(155 + j * 100, 540, 72, 92, j == 1 ? Palette.Hex(0x3E8FC4) : Palette.Hex(0xE8507E), 6);
                    _pen.Box(690, 110, 120, 100, Palette.Hex(0xC9764A), 8);
                    _pen.Circle(690, 176, 20, Palette.Red);
                    break;
                case 4:
                    for (int j = 0; j < 7; j++) _set.Blossom(590 + j * 68, 48 + j * 31 % 50, j % 2 == 0 ? Color.White : Palette.Hex(0xE8507E), 0.9f);
                    break;
                default:
                    for (int j = 0; j < 5; j++) _pen.Line(1000, 700, 1000 - MathF.Cos(j * 0.39f) * 170, 700 - MathF.Sin(j * 0.39f) * 170, 2.5f, Palette.Hex(0x8A80A5));
                    for (int j = 1; j < 4; j++) _pen.Arc(1000, 700, MathF.PI, MathF.PI * 1.5f, j * 46, 2.5f, Palette.Hex(0x8A80A5));
                    _pen.Box(780, 120, 150, 120, Palette.Hex(0x6B5A48), 6);
                    _pen.Box(880, 90, 90, 64, Palette.Hex(0x7E6B55), 6);
                    break;
            }
            string name = i switch { 0 => "DOWNTOWN", 1 => "FLOWER MARKET", 2 => "MUSEUM", 3 => "SCHOOL", 4 => "MEADOW", _ => "DEPOT" };
            Rect(x + 98f, 652f, x + 412f, 728f, Palette.Hex(0x23406E), 12f);
            Centered(name, x + 255f, _floor - 718f, 42f, 284f, Palette.Cream);
            if (i == 3) for (int j = 0; j < 3; j++) Centered(j == 0 ? "A" : j == 1 ? "B" : "C", x + 155f + j * 100f, _floor - 580f, 72f, 80f, Palette.Cream);
            Home(i);

            void Home(int stop) {
                Commute? item = stop switch { 0 => Commute.Ticket, 1 => Commute.Flowers, 2 => Commute.Broom, _ => null };
                if (item is not Commute c) return;
                Item where = c == Commute.Ticket ? _shown.Ticket : c == Commute.Flowers ? _shown.Flowers : _shown.Broom;
                Grip grip = c == Commute.Ticket ? _ticketGrip : c == Commute.Flowers ? _flowersGrip : _broomGrip;
                if (where != Item.There || _gets == c || IsHeld(grip) || _end == MetroEnding.AllYouCanEat && c == Commute.Flowers) return;
                _pen.F = new Frame(this.Home(c)).Move(0, 30f * Tug(c) - (c == Commute.Ticket ? 56f : 0f), c == Commute.Broom ? -0.1f : 0f);
                Usable(_shown.CanUse(c) && !_scripts.Any, () => Draw(c));
            }
        }

        /// <summary>Two panels that slide into the wall.</summary>
        private void DrawDoors() {
            float open = _doors.Clamped;
            float nudge = Math.Clamp(-PullOf(_rightGrip).X, 0f, 120f) + Math.Clamp(PullOf(_leftGrip).X, 0f, 120f) + 40f * Tug(Commute.Go);
            for (int i = -1; i <= 1; i += 2) {
                float x = DoorX + i * (100f + 164f * open - nudge * 0.6f);
                Color metal = Palette.Hex(0xE6EEF2);
                Rect(x - 100f, 0f, x + 100f, 250f, metal);
                Rect(x - 100f, 610f, x + 100f, 700f, metal);
                Rect(x - 100f, 0f, x - 62f, 700f, metal);
                Rect(x + 62f, 0f, x + 100f, 700f, metal);
                Rect(x - 62f, 250f, x + 62f, 610f, new Color(Palette.Hex(0xBFE6F5), 0.18f));
                float edge = x - i * 84f;
                Rect(edge - 9f, 290f, edge + 9f, 450f, Palette.LavaHot, 9f);
            }
        }
        private void DrawWalls() {
            Color wall = Palette.Hex(0x2E8C9E), low = Palette.Hex(0x236F80), trim = Palette.Hex(0xBFE3E0);
            // All around the window and the doors.
            Rect(-4000f, 0f, 80f, 1000f, wall);
            Rect(80f, 0f, 430f, 440f, wall);
            Rect(80f, 760f, 430f, 1000f, wall);
            Rect(430f, 0f, 600f, 1000f, wall);
            Rect(600f, 700f, 1000f, 1000f, wall);
            Rect(1000f, 0f, 5000f, 1000f, wall);
            Rect(-4000f, 0f, 600f, 150f, low);
            Rect(1000f, 0f, 5000f, 150f, low);
            _pen.Sb.BorderRectangle(new Vector2(68f, _floor - 772f), new Vector2(374f, 344f), trim, 14f, 22f);
            Rect(586f, 0f, 602f, 714f, trim);
            Rect(998f, 0f, 1014f, 714f, trim);
            Rect(586f, 698f, 1014f, 714f, trim);
            // Ceiling and floor.
            Rect(-4000f, 985f, 5000f, 1600f, Palette.Hex(0x1C4C5E));
            Rect(-4000f, 975f, 5000f, 990f, trim);
            for (int i = 0; i < 3; i++) Rect(60f + i * 360f, 1010f, 300f + i * 360f, 1030f, _end == MetroEnding.EndOfTheLine ? Palette.Hex(0x3C6070) : Palette.Hex(0xFFF1B8), 10f);
            Rect(-4000f, -4000f, 5000f, -90f, Palette.Hex(0x241C38));
            Rect(-4000f, -92f, 5000f, 0f, Palette.Hex(0x5A4A78));
            Rect(-4000f, -92f, 5000f, -76f, Palette.Hex(0x43365E));
            Rect(600f, -18f, 1000f, -6f, Palette.LavaHot, 6f);
            // A rail for the luggage.
            Rect(40f, 812f, 330f, 826f, trim, 7f);
            for (int i = 0; i < 2; i++) Rect(70f + i * 218f, 776f, 84f + i * 218f, 820f, trim, 5f);

            _pen.F = new Frame(new Vector2(BrakeX, _floor - 985f));
            float pull = Math.Clamp(PullOf(_brakeGrip).Y, 0f, 100f) * 0.7f + 34f * Tug(Commute.Brake) + 40f * _ajar;
            Usable(true, () => _set.Brake(pull));

            if (_shown.Hat == Item.There && !IsHeld(_hatGrip) && _gets != Commute.Hat) {
                _pen.F = _end == MetroEnding.PileUp ? new Frame(new Vector2(480f, _floor - 26f), 0.3f) : new Frame(Home(Commute.Hat)).Move(0, 24f * Tug(Commute.Hat) - 24f);
                Usable(!_scripts.Any, _set.Hat);
            }
        }
        /// <summary>The map of the line, over the doors.</summary>
        private void DrawLine() {
            Rect(604f, 760f, 996f, 900f, Palette.Cream, 18f);
            float X(float stop) => 648f + stop * 76f;
            Rect(X(0f), 790f, X(Metro.Stops - 1), 800f, Palette.Hex(0xB9AFC4), 5f);
            Rect(X(0f), 790f, X(MathHelper.Clamp(_track, 0f, Metro.Stops - 1)), 800f, Palette.Red, 5f);
            for (int i = 0; i < Metro.Stops; i++) {
                _pen.Sb.FillCircle(new Vector2(X(i), _floor - 795f), 13f, _track >= i - 0.01f ? Palette.Red : Palette.Hex(0xB9AFC4));
                _pen.Sb.FillCircle(new Vector2(X(i), _floor - 795f), 6f, Palette.Cream);
                _pen.F = new Frame(new Vector2(X(i), _floor - 850f), 0f, i == Metro.Stops - 1 ? 1.25f + 0.08f * MathF.Sin(_time * 3f) : 1f);
                _set.StopIcon(i);
            }
            _pen.Sb.BorderCircle(new Vector2(X(MathHelper.Clamp(_track, 0f, Metro.Stops - 1)), _floor - 795f), 20f + MathF.Sin(_time * 4f) * 2f, Palette.Red, 4f);
        }
        private void DrawBench() {
            Rect(-4000f, 86f, 205f, 128f, Palette.Hex(0xF08A4B), 14f);
            Rect(-4000f, 128f, 24f, 330f, Palette.Hex(0xD9723A), 14f);
            Rect(150f, 0f, 168f, 90f, Palette.Hex(0xBFE3E0));
        }
        private void DrawMan() {
            bool paper = _shown.Paper == Item.There && !IsHeld(_paperGrip) && _gets != Commute.Paper;
            bool trousers = _end != MetroEnding.DressDown && _meal != Commute.Go;
            Mood mood = _end is null or MetroEnding.GreenerPastures or MetroEnding.EndOfTheLine ? Mood.Fine : Mood.Shocked;
            if (_end != null && IsOut) mood = Mood.Fine;
            if (_end != null && !IsOut && _end != MetroEnding.EndOfTheLine) paper = false;
            _pen.F = _man.Frame(_floor).Move(0, Poked(_man, 18f) + 14f * Tug(Commute.Paper), _end == MetroEnding.MilkRun ? MathF.Sin(_time * 1.3f) * 0.08f : 0f);
            if (paper && !_scripts.Any && _end == null) {
                Frame f = _pen.F;
                _pen.F = f.Move(14, 232);
                Outline(_set.Paper);
                _pen.F = f;
            }
            _set.Gentleman(_time, paper, trousers, mood);
        }
        private void DrawBucket() {
            if (_end is MetroEnding.MilkRun or MetroEnding.PileUp) return;
            _pen.F = new Frame(new Vector2(CowX - 44f, _floor + 4f), 0f, 0.92f);
            _set.Bucket(_filling);
        }

        private CowLook Look() => new() {
            Milk = _milk.Value + 0.25f * Tug(Commute.Milk) + Math.Clamp(PullOf(_milkGrip).Y, 0f, 70f) * 0.008f,
            Hat = _shown.Hat == Item.Given, Ticket = _shown.Ticket == Item.Given, Flowers = _shown.Flowers == Item.Given, Broom = _shown.Broom == Item.Given, Paper = _shown.Paper == Item.Given,
            Chew = _meal != null || _end == MetroEnding.DressDown ? 1f : 0f, Walk = _walk,
            Mood = _end is MetroEnding.MilkRun or MetroEnding.PileUp or MetroEnding.EndOfTheLine or MetroEnding.FareDodger ? Mood.Shocked : IsOut ? Mood.Happy : Mood.Fine,
        };
        private void DrawCow() {
            float pull = Math.Clamp(PullOf(_cowGrip).X, 0f, 220f);
            CowLook look = Look();
            if (pull > 20f) look.Walk = pull * 0.06f;
            _pen.F = _cow.Frame(_floor).Move(pull * 0.5f + 46f * Tug(Commute.GetOff), Poked(_cow), _end == MetroEnding.MilkRun ? MathF.Sin(_time * 1.1f) * 0.05f : 0f);
            if (_shown.Milk > 0 && !_scripts.Any && _end == null) {
                Frame f = _pen.F;
                float m = look.Milk;
                Outline(() => _pen.Oval(-44, 142 - m * 7, 42 + m * 15, 30 + m * 15, Palette.Cream));
                _pen.F = f;
            }
            _set.Cow(_time, look);
            if (_meal is Commute meal && _bite < 1f) {
                _pen.F = new Frame(Mouth + new Vector2(20f, 26f), MathF.Sin(_time * 15f) * 0.12f, 0.9f * (1f - _bite * 0.75f));
                Draw(meal);
            }
        }
        private void DrawCowOutside() {
            float p = Smooth(MathHelper.Clamp(_steps, 0f, 1f));
            CowLook look = Look();
            look.Walk = p < 1f ? p * 12f : 0f;
            float up = 40f;
            _pen.F = new Frame(new Vector2(DoorX, _floor));
            if (_end == MetroEnding.Mooseum) {
                up = 150f;
                _pen.Box(-10, 96, 330, 110, Palette.Hex(0xE8DCC8), 8);
                _pen.Box(-10, 148, 360, 22, Color.White, 6);
                _pen.Box(-10, 92, 130, 40, Palette.Hex(0xC98B2E), 6);
            }
            look.Tie = _end == MetroEnding.CitySlicker;
            look.Glasses = _end == MetroEnding.TeachersPet;
            if (_end == MetroEnding.AllYouCanEat) look.Chew = 1f;
            float size = MathHelper.Lerp(1f, 0.7f, p);
            _pen.F = new Frame(new Vector2(MathHelper.Lerp(DoorX - 120f, DoorX - 46f, p), _floor - up * p - Hop(p) * 60f), 0f, size);
            _set.Cow(_time, look);
            Frame f = _pen.F;
            if (_end == MetroEnding.CitySlicker && p > 0.9f) {
                _pen.Box(232, 60, 130, 92, Palette.Hex(0x8A5636), 10);
                _pen.Box(232, 66, 24, 18, Palette.LavaHot, 4);
                _pen.Arc(232, 106, 0f, MathF.PI, 24, 7, Palette.Hex(0x6B3E2E));
            }
            if (_end == MetroEnding.AllYouCanEat && p > 0.9f) {
                _set.Blossom(214, 292, Palette.Hex(0xE8507E), 1.1f);
                _set.Blossom(178, 288, Palette.Hex(0xFF8A3D), 0.9f);
            }
            _pen.F = f;
        }

        /// <summary>What she's about to eat. If she has nothing, she picks something herself.</summary>
        private void DrawBubble() {
            if (_end != null || _scripts.Any || _shown.Stop == Metro.Stops - 1) return;
            bool hungry = _shown.Meal == null;
            float beat = 1f + (hungry ? 0.05f * MathF.Sin(_time * 7f) : 0f);
            Bubble(new Vector2(528f, _floor - 620f), 70f * beat, new Vector2(20f, 120f), () => {
                _pen.F = _pen.F.Move(0, _shown.Meal == Commute.Broom ? -8f : 0f, _shown.Meal == Commute.Broom ? 0.6f : 0f, _shown.Meal switch { Commute.Broom => 0.42f, Commute.Flowers => 0.8f, Commute.Hat => 0.66f, Commute.Paper => 0.64f, Commute.Ticket => 0.95f, _ => 0.74f });
                Draw(_shown.Meal ?? Commute.Go);
            });
        }
        private void DrawFlood() {
            float h = _flood.Value * 330f;
            if (h < 4f) return;
            Rect(-4000f, -76f, 5000f, h, new Color(Color.White, 0.9f));
            for (int i = -2; i < 22; i++) _pen.Sb.FillCircle(new Vector2(i * 62f + MathF.Sin(_time * 1.4f + i) * 12f, _floor - h + 12f), 42f, new Color(Color.White, 0.98f));
            for (int i = 0; i < 6; i++) _pen.Sb.FillEllipse(new Vector2(80f + i * 190f, _floor - h * (0.25f + i * 0.37f % 0.5f)), 60f, 7f, Palette.Hex(0xD9E6F2));
        }
    }
}
