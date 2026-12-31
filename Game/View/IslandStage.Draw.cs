using System;
using Apos.Shapes;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class IslandStage {
        public override void DrawSky(Matrix view) {
            _skyIsOld = false;
            Era sky = Sky;

            _pen.Sb.Begin(view);
            _pen.F = new Frame(new Vector2(Width / 2f, _ground));
            _pen.Alpha = 1f;
            _pen.Circle(0, 0, 4000f, sky.Sky4);
            _pen.Circle(0, 0, 1420f, sky.Sky3);
            _pen.Circle(0, 0, 1160f, sky.Sky2);
            _pen.Circle(0, 0, 920f, sky.Sky1);
            _pen.Circle(0, 0, 690f, sky.Sky0);
            _pen.Sb.End();
        }

        public override void Draw(Matrix view) {
            Vector2 shake = _shake < 0.3f ? Vector2.Zero : new Vector2(MathF.Sin(_time * 71f), MathF.Cos(_time * 83f)) * _shake;
            var foot = new Vector2(Width / 2f, _ground + 60f);
            Matrix pop =
                Matrix.CreateTranslation(-foot.X, -foot.Y, 0f) *
                Matrix.CreateScale(1f, MathF.Max(0.001f, _pop.Value), 1f) *
                Matrix.CreateTranslation(foot.X + shake.X, foot.Y + shake.Y, 0f);

            _pen.Alpha = 1f;
            _pen.Sb.Begin(view);
            DrawBackground();
            _pen.Sb.End();

            _pen.Sb.Begin(pop * view);
            DrawRaft();
            DrawIsland();
            DrawThings();
            DrawPeople();
            DrawShark();
            _pen.Sb.End();

            _pen.Sb.Begin(view);
            DrawWater();
            _particles.Draw(_pen);
            DrawCloud();
            DrawHearts();
            DrawTargets();
            DrawHeld();
            DrawFinger();
            _pen.Sb.End();

            _pen.Sb.Begin(view);
            DrawInterface();
            _pen.Sb.End();
        }

        /// <summary>It starts in the middle of the day, and the sun goes under at the same time as the island.</summary>
        private Era Sky {
            get {
                float t = MathHelper.Clamp(_tide.Value / 4f, 0f, 2.999f);
                return Era.Lerp(_eras[(int)t], _eras[(int)t + 1], t % 1f);
            }
        }

        private void DrawBackground() {
            Era sky = Sky;
            float t = MathHelper.Clamp(_tide.Value / Island.Length, 0f, 1f);
            _pen.F = new Frame(P(MathHelper.Lerp(330f, 170f, t), MathHelper.Lerp(1030f, 500f, t)), 0f, 0.95f);
            _art.Sun(_time, 0f, 0f);

            Color puff = Color.Lerp(sky.Sky1, Color.White, 0.45f);
            for (int i = 0; i < 3; i++) {
                float x = (i * 470f + _time * (7f + i * 3f)) % 1500f - 210f, y = 760f + i * 130f % 240f;
                _pen.F = new Frame(P(x, y), 0f, 0.55f + i * 0.12f);
                _pen.Box(0, 0, 190, 34, puff, 17);
                _pen.Box(20, 24, 100, 40, puff, 20);
            }

            float horizon = Horizon;
            _pen.F = new Frame(P(0f, 0f));
            _pen.Box(Width / 2f, horizon - 1500f, 9000, 3000, sky.Mantle);
            if (_ship.Value > 0.01f) {
                _pen.F = new Frame(P(MathHelper.Lerp(-160f, 104f, _ship.Value), horizon + 2f + Swell * 0.4f), MathF.Sin(_time * 1.4f) * 0.03f, 1.15f);
                _set.Ship(_time);
            }
            for (int i = 0; i < 9; i++) {
                float x = -40f + i * 146f + MathF.Sin(_time * 0.5f + i) * 16f;
                _pen.Sb.FillLine(P(x, horizon - 26f - i * 37 % 64), P(x + 46f, horizon - 26f - i * 37 % 64), 3f, new Color(Color.White, 0.35f));
            }
        }

        private void DrawIsland() {
            Era sky = Sky;
            Color sand = Color.Lerp(Palette.Hex(0xF3CF8E), sky.Sky1, 0.12f);
            _pen.F = new Frame(P(0f, 0f));
            _pen.Shape(_sand, 0, 0, sand);
            _pen.Shape(_wet, 0, 0, Color.Lerp(Palette.Hex(0xD9A765), sky.Sky1, 0.12f));
            Color stone = Palette.Hex(0xC08F57);
            for (int i = 0; i < 12; i++) _pen.Oval(230 + i * 67, Ground(230 + i * 67) - 82 - i % 4 * 62, 18 + i % 3 * 7, 8, stone);

            // Everything green is up where the water never goes.
            foreach (float x in _tufts) {
                _pen.F = new Frame(P(OnGround(x)), 0f, 0.8f);
                _art.Tuft(_time + x);
            }
            _pen.F = new Frame(P(_treeX, Ground(_treeX) - 8f));
            float burnt = _burnt == Tool.Tree ? 1f : 0f;
            // The one that woke them up fell by itself.
            int coconuts = _shown.End == IslandEnding.ToughNut && _shown.Castaway == Castaway.Asleep ? 1 : _shown.Coconuts;
            if (Usable) Outline(() => _set.Palm(_time, _bend, coconuts));
            _set.Palm(_time, _bend, coconuts, burnt);
        }

        private void DrawThings() {
            Island i = _shown;

            _pen.F = new Frame(P(OnGround(_fireX)));
            _pen.Oval(0, 2, 40, 9, Palette.Hex(0x9A8FA8));
            _art.Campfire(_time, MathF.Max(0f, _fire.Value) * 1.15f);

            if (i.CanUse(Tool.Bottle) && _grab != Grab.Bottle && !_bottleIsOut && !IsGone(Tool.Bottle)) {
                float ask = Tug(Tool.Bottle);
                _pen.F = new Frame(P(OnGround(_bottleX) + new Vector2(0f, 30f * ask - 6f)), 0.22f - 1.5f * ask);
                if (Usable) Outline(() => _set.Bottle());
                _set.Bottle();
            }

            if (_barrel.Shown) {
                float back = _pull * 26f + 16f * Tug(Tool.Barrel), x = _barrel.At.X - (_barrel.Moving ? 0f : back);
                _pen.F = new Frame(P(x, _barrel.Moving ? _barrel.At.Y : Ground(x) + _barrelSize));
                float turn = (x - _barrelX) / _barrelSize;
                if (Usable) Outline(() => _set.Barrel(turn));
                _set.Barrel(turn);
            }

            int loose = i.End == IslandEnding.Barbecue && IsGone(Tool.Coconut) ? i.Loose - 1 : i.Loose;
            for (int n = 0; n < loose; n++) {
                if (n == i.Loose - 1 && _grab == Grab.Coconut) break;
                Vector2 at = OnGround(LooseX(n));
                if (i.End == IslandEnding.NewFriend && n == 0) {
                    _pen.F = new Frame(P(at.X, at.Y - 4f), MathF.Sin(_time * 2f) * 0.08f);
                    _set.Friend(_time);
                    continue;
                }
                if (i.End == IslandEnding.ToughNut && n == 0) continue;
                _pen.F = new Frame(P(at.X, at.Y - 4f + 26f * Tug(Tool.Coconut)));
                if (Usable) Outline(_set.Coconut);
                _set.Coconut();
            }
            if (_nut.Shown) {
                _pen.F = new Frame(P(_nut.At), _nut.At.X * 0.02f);
                _set.Coconut();
            }
            if (_half.Shown) {
                _pen.F = new Frame(P(_half.At));
                _set.HalfCoconut();
            }

            if (i.ShortsAreHere && _drift.Value > 0.01f && _grab != Grab.Shorts && !_sharkIsDressed && !IsGone(Tool.Shorts)) {
                _pen.F = new Frame(P(ShortsAt + new Vector2(0f, 30f * Tug(Tool.Shorts))), MathF.Sin(_time * 1.3f) * 0.12f, 0.92f);
                if (Usable) Outline(() => _set.Shorts(_time));
                _set.Shorts(_time);
            }
        }
        /// <summary>Whether that one was used up by whatever ended the run.</summary>
        private bool IsGone(Tool tool) => _shown.End != null && _day.Moves[^1].Tool == tool;

        private void DrawRaft() {
            if (_eaten) return;
            Vector2 at = RaftAt;
            float rock = _shown.Barrel && (_shown.Afloat || _away > 0f) ? MathF.Sin(_time * 1.6f + 0.6f) * 0.035f : -0.02f * _lift.Value;
            if (_broken) {
                _pen.F = new Frame(P(_raftX + 78f, Ground(_raftX) + 62f));
                _set.Barrel(1f);
                _pen.F = new Frame(P(_raftX, Ground(_raftX) + 22f), 0.07f);
                _set.Raft();
                _pen.F = new Frame(P(_raftX - 40f, Ground(_raftX) + 26f), 1.2f);
                _set.Pole();
                if (!_shown.Sail) return;
                _pen.F = new Frame(P(_raftX + 60f, Ground(_raftX) + 74f), 0.3f, 0.8f);
                _set.Shorts();
                return;
            }

            var raft = new Frame(P(at), rock, RaftSize);
            _pen.F = raft;
            if (_shown.Barrel) {
                _pen.F = raft.Move(0f, -34f);
                _set.Barrel(0.4f);
                _pen.F = raft;
            }
            _set.Pole();
            if (_shown.Sail && _shown.End != IslandEnding.NiceShorts) {
                float wind = _leaving ? -1f + 0.12f * MathF.Sin(_time * 7f) : -_gust;
                _pen.F = raft.Move(0f, MathHelper.Lerp(100f, IslandSprites.Mast - 24f, _sail.Value));
                if (_burnt == Tool.Shorts) {
                    _pen.Box(-32, -8, 24, 22, Palette.Hex(0x3A2430), 3);
                    _pen.Box(26, -12, 32, 30, Palette.Hex(0x3A2430), 3);
                } else {
                    _set.Shorts(_time, -wind);
                }
                _pen.F = raft;
            }
            _set.Raft();
            if (_shown.Barrel) _set.Ropes(0f);
            if (!_aboard) return;
            _pen.F = raft.Move(66f, -2f + Up(_castaway), 0f, 1f, _leaving || _shown.Tide % 2 == 0);
            _set.Sitting(_time, MathF.Min(1f, _belly.Value), _leaving ? 1f : 0f);
        }

        private void DrawPeople() {
            Stand(_crab);
            if (_shown.CrabIsHome) _set.CrabAtHome(_time);
            else _set.Crab(_crab.Moving ? _time * 4f : _time, MathF.Max(0f, _claws.Value), _broken);

            if (!_aboard) DrawCastaway();

            Stand(_gull);
            if (_away > 0f && _gullIsHome) _pen.F = new Frame(_pen.F.Origin, 0f, RaftSize, true);
            _set.Gull(_time, _gull.Moving ? 1f : 0f, _squawk);
        }
        private void DrawCastaway() {
            float x = _castaway.At.X, belly = MathF.Max(0f, _belly.Value), bump = MathF.Max(0f, _bump.Value);
            bool dry = _castaway.At == OnGround(x);
            switch (_castaway.Moving ? Pose.Standing : _pose) {
                case Pose.Asleep:
                case Pose.Siesta:
                    _pen.F = new Frame(P(x, _castaway.At.Y - 4f + Up(_castaway)), dry ? Lean(x) : 0f);
                    _set.Asleep(_time, _pose == Pose.Siesta ? belly : 0f);
                    Zeds(P(_castaway.At + new Vector2(22f, 104f)));
                    break;
                case Pose.Flat:
                    _pen.F = new Frame(P(x, _castaway.At.Y), Lean(x));
                    _set.Flat(_time);
                    break;
                case Pose.Sitting:
                    Stand(_castaway);
                    _set.Sitting(_time, belly, 0f, bump);
                    break;
                case Pose.Reading:
                    Stand(_castaway);
                    _set.Sitting(_time, belly, 0f, bump);
                    _pen.F = _pen.F.Move(56, 52, 0.15f);
                    _set.Letter();
                    break;
                case Pose.Waving:
                    Stand(_castaway);
                    _set.Castaway(_time, 0f, 0f, bump);
                    // Both arms, and still nobody gets it.
                    float wave = MathF.Sin(_time * 9f) * 12f;
                    for (int i = -1; i <= 1; i += 2) {
                        _pen.Line(i * 20, 78, i * 42 + wave, 138, 7, Palette.Hex(0xF4E3C1));
                        _pen.Circle(i * 42 + wave, 140, 8, Palette.Skin);
                    }
                    break;
                case Pose.Gnawing:
                    Stand(_castaway);
                    _set.Castaway(_time, 0f, 0f, bump);
                    _pen.F = _pen.F.Move(36, 74 + MathF.Abs(MathF.Sin(_time * 7f)) * 9f, 0.4f);
                    _set.Coconut();
                    break;
                default:
                    Stand(_castaway);
                    _set.Castaway(_time, _castaway.Moving && _castaway.Fright < 0.5f ? 1f : 0f, _castaway.Fright, bump, _dressed);
                    break;
            }
        }
        private float Up(Actor who) {
            float up = 0f;
            if (_hopper == who) up += Hop(_hopTime / 0.35f) * 34f;
            if (_poked == who) up += Hop(_pokeTime / 0.3f) * 16f;
            return up;
        }
        private void Stand(Actor who) {
            float lean = _poked == who ? MathF.Sin(_pokeTime * 26f) * 0.1f * MathF.Max(0f, 1f - _pokeTime * 2f) : 0f;
            _pen.F = new Frame(P(who.At.X, who.At.Y + Up(who)), lean, 1f, who.Left);
        }

        private void DrawShark() {
            if (_fin.Value < 0.02f && _jaws.Value < 0.02f) return;
            float jaws = MathHelper.Clamp(_jaws.Value, 0f, 1.2f);
            if (jaws < 0.5f) {
                bool left = MathF.Cos(_time * 0.7f) < 0f && !_sharkIsBusy;
                _pen.F = new Frame(P(_sharkX, Level + MathHelper.Lerp(-70f, 14f, _fin.Value) + Swell - 40f * jaws), 0f, 1.1f, left);
                _set.Fin();
            }
            if (jaws < 0.02f) return;
            _pen.F = new Frame(P(_sharkX, Level + MathHelper.Lerp(-150f, 26f, jaws) + Swell));
            Frame shark = _pen.F;
            _set.Shark(_time, MathHelper.Clamp(_bite.Value, 0f, 1.2f), _shown.SharkIsFull || _sharkIsDressed || _eaten);
            if (_sharkIsDressed) {
                _pen.F = shark.Move(-16, 78, -0.1f, 0.62f);
                _set.Shorts(_time);
            }
            if (_eaten) {
                _pen.F = shark.Move(92, 24, 0.2f);
                _pen.Box(0, 0, 60, 18, Palette.Hex(0xA35B45), 3);
                _pen.Circle(18, 0, 6, Palette.LavaHot);
            }
        }

        // It goes over everything that's under.
        private void DrawWater() {
            Era sky = Sky;
            float level = Level, slide = _time * 46f % _wave;
            var top = P(0f, level);
            var water = new Gradient(top, new Color(sky.Crust, 0.6f), top + new Vector2(0f, 400f), new Color(sky.Deep, 0.94f));
            _pen.Sb.FillPath(_waves, P(slide - _wave, level + Swell * 0.5f), water, 0f, new Vector2(1f, -1f));
            for (int i = 0; i < _crest.Length; i++) {
                float x = -1440f + i * 20f;
                _crest[i] = P(x, level + Swell * 0.5f + MathF.Sin((x - slide) * MathF.Tau / _wave) * 6f);
            }
            _pen.Sb.FillPath(_crest, 3.5f, new Color(Color.White, 0.8f));

            for (int i = 0; i < 3; i++) {
                float way = i == 1 ? -1f : 1f, x = (_time * (34f + i * 13f) + i * 500f) % 1500f - 210f;
                float depth = level - 250f - i * 52f;
                if (_day.Moves.Count == 0) break;
                _pen.F = new Frame(P(way > 0f ? x : Width - x, depth + MathF.Sin(_time + i) * 12f), 0f, 0.8f, way < 0f);
                _set.Fish(_time + i, Color.Lerp(i == 0 ? Palette.LavaHot : i == 1 ? Palette.Hex(0xFF7FA5) : Palette.WaterLight, sky.Deep, 0.4f));
            }
        }

        private void DrawCloud() {
            float shiver = _breath >= 1f && !_blowing ? MathF.Sin(_time * 50f) * 3f : 0f;
            _pen.F = new Frame(CloudHome + new Vector2(shiver, 0f), 0f, MathF.Min(1f, _pop.Value) * (1f + 0.24f * _breath));
            if (Usable) Outline(() => _art.Cloud(0f));
            _art.Cloud(0f);
            _set.Breath(_breath, _blowing);
        }

        private void DrawHearts() {
            if (_heartTime > 1.4f) return;
            _pen.Alpha = MathHelper.Clamp(1.4f - _heartTime, 0f, 1f);
            _pen.F = new Frame(P(_heartAt.X, _heartAt.Y + _heartTime * 34f), MathF.Sin(_heartTime * 4f) * 0.2f, 1.6f * Back(MathF.Min(1f, _heartTime * 4f)));
            _art.Heart(1f, Palette.Red);
            _pen.Alpha = 1f;
        }

        private void DrawTargets() {
            if (Holding is not Tool tool) return;
            Spot? under = SpotAt(tool);
            foreach (Nudge move in Island.Moves) {
                if (move.Tool != tool || !_shown.CanUse(move)) continue;
                var (at, radius) = Target(move.Spot);
                bool here = under == move.Spot;
                _pen.Sb.BorderCircle(P(at), radius + (here ? 8f : 0f), new Color(Palette.Cream, here ? 1f : 0.55f), here ? 8f : 5f, dash: new DashStyle(20f, 16f, _time * 0.6f, DashCap.Round, DashSnap.Off));
            }
        }

        // What's in the hand goes over everything else.
        private void DrawHeld() {
            if (_flying.Shown) {
                _pen.F = new Frame(P(_flying.At), _pouring ? -2f : _tool == Tool.Coconut ? _flying.At.X * 0.02f : MathF.Sin(_time * 3f) * 0.3f);
                Hanging(_tool);
            }
            if (Holding is not Tool tool) return;
            float swing = MathHelper.Clamp((Hand.X - _held.X) * -0.006f, -0.5f, 0.5f);
            // It's ready to pour.
            if (tool == Tool.Bottle && SpotAt(tool) is Spot.Castaway) swing -= 1.6f;
            _pen.F = new Frame(_held, swing, 1.1f);
            Sticker(() => Hanging(tool));

            void Hanging(Tool what) {
                Frame f = _pen.F;
                switch (what) {
                    case Tool.Coconut:
                        _pen.F = f.Move(0, -24);
                        _set.Coconut();
                        break;
                    case Tool.Bottle:
                        _pen.F = f.Move(0, -40);
                        _set.Bottle(1f, !_pouring);
                        break;
                    default:
                        _pen.F = f.Move(0, 20);
                        _set.Shorts(_time);
                        break;
                }
                _pen.F = f;
            }
        }

        // Someone's finger, showing how the ones that can't be carried work.
        private void DrawFinger() {
            float tree = Ask(Tool.Tree), barrel = Ask(Tool.Barrel), cloud = Ask(Tool.Cloud);
            Vector2 at;
            if (tree > 0f) at = P(_treetop + new Vector2(_bend * 1.4f, -10f));
            else if (barrel > 0f) at = P(_barrel.At + new Vector2(10f - 130f * Smooth(Ramp(barrel, 0.15f, 0.7f)), 0f));
            else if (cloud > 0f) at = CloudHome + new Vector2(40f, 26f);
            else return;
            float t = MathF.Max(tree, MathF.Max(barrel, cloud));
            _pen.Sb.FillCircle(at, cloud > 0f ? 30f - 8f * Tug(Tool.Cloud) : 24f, new Color(Palette.Cream, 0.9f * MathF.Min(1f, MathF.Min(t, 1f - t) * 8f)));
        }

        private void Zeds(Vector2 at) {
            for (int i = 0; i < 2; i++) {
                float t = (_time * 0.45f + i * 0.5f) % 1f;
                _pen.F = new Frame(at + new Vector2(t * 34f, -t * 52f), 0f, 0.6f + t * 0.7f);
                _art.Zed(1f, new Color(Palette.Cream, 0.95f * MathF.Min(1f, MathF.Min(t, 1f - t) * 5f)));
            }
        }

        private void DrawInterface() {
            DrawButtons();
            if (CardIsUp) {
                DrawCard();
            } else if (_day.Moves.Count == 0) {
                Centered("HIGH TIDE", Width / 2f + 5f, _ground + 33f, 104f, 900f, Palette.Ink);
                Centered("HIGH TIDE", Width / 2f, _ground + 24f, 104f, 900f, Palette.Hex(0xFFD23F));
                if (_picked == null) Centered("Get off the island while there's still one.", Width / 2f, _ground + 130f, 42f, 900f, Palette.Cream);
                DrawMedals();
            } else {
                DrawTide();
                DrawRuns();
            }
        }
        /// <summary>The moves that are left, with a fish at the end.</summary>
        private void DrawTide() {
            const float step = 76f;
            float x = (Width - step * Island.Length) / 2f, y = _ground + 75f;
            for (int i = 0; i < Island.Length; i++) {
                _pen.F = new Frame(new Vector2(x + i * step, y));
                bool gone = i < _day.Moves.Count;
                _pen.Circle(0, 0, gone ? 6 : 13, gone ? new Color(Palette.Cream, 0.35f) : Palette.Cream);
            }
            _pen.F = new Frame(new Vector2(x + Island.Length * step + 6f, y), 0f, 0.95f, true);
            _set.Fish(_time, Palette.LavaHot);
        }

        private bool Usable => _day.Ending == null;

        private readonly Vector2[] _crest = new Vector2[201];
        private static readonly float[] _tufts = [806f, 874f, 936f, 990f];

        // The last three are the water, the water that's far away, and the bottom of it.
        private static readonly Era[] _eras = [
            new(0xD9F4EE, 0xA9E3EC, 0x7CCDE6, 0x57B0DC, 0x3D8FC9, 0x2EA8D9, 0x4CC0DA, 0x14406F),
            new(0xFFF3CF, 0xC4ECE6, 0x92D3E8, 0x6BB4E2, 0x5490D2, 0x2E9FD2, 0x4FB6D4, 0x163D6E),
            new(0xFFD79A, 0xFFB98A, 0xF5948A, 0xD07A9C, 0x8F62A6, 0x2E86BE, 0x5AA3C0, 0x1B3868),
            new(0xF98E5B, 0xDB5B61, 0x9A4478, 0x5E3272, 0x35215A, 0x2C5C9C, 0x5F5398, 0x1B2252),
        ];
    }
}
