using System;
using Microsoft.Xna.Framework;
using MonoGame.Extended;
using static GameProject.PrisonSprites;

namespace GameProject {
    public partial class PrisonStage {
        private static readonly Color Stone = Palette.Hex(0x8C7FB8), StoneDark = Palette.Hex(0x7B6EA8), StoneLight = Palette.Hex(0x9B8FC6);
        private static readonly Color Brick = Palette.Hex(0x4A3F73), BrickLight = Palette.Hex(0x574B84), Night = Palette.Hex(0x232B63);

        public override void DrawSky(Matrix view) {
            _skyIsOld = false;
            _pen.Sb.Begin(view);
            _pen.Alpha = 1f;
            _pen.F = new Frame(new Vector2(0f, _floor));
            float dawn = _dawn.Clamped;
            _pen.Box(0, 2000, 9000, 4200, Color.Lerp(Night, Palette.Hex(0xF2A37A), dawn));
            for (int i = -30; i < 50; i++) _pen.Circle(i * 97, 1090 + i * i * 37 % 420, 2.5f + i * i % 3, new Color(Palette.Cream, 1f - dawn));

            // The outside of the prison, then the rooms in it.
            _pen.Box(0, 120, 9000, 1860, Brick);
            for (int i = -24; i < 40; i++) _pen.Box(i * 120, 1072, 66, 60, Brick, 5);
            for (int row = 0; row < 18; row++) for (int i = -12; i < 22; i++) if ((i * 7 + row * 5) % 4 == 0) _pen.Box(i * 130 + row % 2 * 65, row * 58 + 24, 112, 42, BrickLight, 7);
            _pen.Box(400, 500, 800, 1000, Stone);
            for (int row = 0; row < 17; row++) for (int i = 0; i < 7; i++) if ((i * 5 + row * 3) % 5 < 2) _pen.Box(62 + i * 116 - (i == 0 ? 0 : row % 2 * 30), row * 58 + 30, i == 0 && row % 2 == 1 ? 64 : 96, 42, (i + row) % 2 == 0 ? StoneLight : StoneDark, 7);
            for (int i = 0; i < 5; i++) _pen.Box(800 - (5 - i) * 25, i * 76 + 38, (5 - i) * 50, 76, Palette.Hex(0x6A5D97), 3);
            _pen.Box(1040, HallY + 190, 440, 380, Palette.Hex(0xB98B8F));
            for (int i = 0; i < 4; i++) _pen.Box(880 + i * 110, HallY + 330 - i % 2 * 120, 84, 40, Palette.Hex(0xC79A9C), 7);
            _pen.Box(1040, HallY - 12, 480, 26, Palette.Hex(0x6A5D97), 4);
            _pen.Box(DoorX, HallY + 190, 40, 380, Palette.Hex(0x3A3060));
            _pen.Box(DoorX, HallY / 2f - 12, 40, HallY - 24, Palette.Hex(0x3A3060));
            _pen.Box(DoorX, 830, 40, 400, Palette.Hex(0x3A3060));
            _pen.Box(0, -566, 9000, 1132, Palette.Hex(0x2A2147));
            _pen.Box(400, -10, 800, 20, Palette.Hex(0x6A5D97));
            _pen.Sb.End();
        }

        protected override void DrawScene() {
            if (_dawn.Moving) _skyIsOld = true;
            bool ready = !_scripts.Any;
            DrawWindow();
            _pen.F = new Frame(Spot(PhotoX, PhotoY));
            _pen.Circle(0, 76, 5, Palette.Hex(0x4D4672));
            if (_shown.PhotoIsUsed || IsHeld(_photo)) _pen.Box(0, 0, 104, 126, StoneLight, 6);
            DrawWater();
            DrawBunk(ready);
            DrawPhoto(ready);
            _pen.F = new Frame(Spot(DrainX, 2f));
            _set.Drain(_gulp > 0f || _end is PrisonEnding.Flushed or PrisonEnding.DownTheDrain, _time);

            _pen.F = new Frame(Spot(DoorX + Poked("door", 8f), HallY));
            _set.Door(_door.Clamped, _end == PrisonEnding.ChainReaction);
            if (!_shown.HasKey && !_isHolding && _door.Clamped < 0.5f && _end is not (PrisonEnding.SmellARat or PrisonEnding.OpenDoorPolicy) && !_shown.IsFree) {
                _pen.F = new Frame(Spot(HookX, HookY));
                _pen.Circle(-20, 30, 6, Palette.Hex(0x4D4672));
                _set.Key();
            }
            bool guardIsIn = _guard.X.Value < DoorX;
            if (!guardIsIn) DrawGuard();
            DrawRat(ready);
            DrawBall(ready);
            if (_end != PrisonEnding.SmoothSailing) DrawBowl(ready);
            DrawMan(ready);
            if (guardIsIn) DrawGuard();
            DrawRipples();
            if (_end == PrisonEnding.RiseAndShine) {
                _pen.F = new Frame(Spot(DoorX - 22f, HatchY - 24f));
                _set.Tray();
            }
            if (ready && _end == null && !_shown.HasKey && !_shown.IsFree) Bubble(RatAt + new Vector2(6f, -154f), 36f, new Vector2(-4f, 62f), () => {
                _pen.F = _pen.F.Move(-5, -9, 0f, 0.8f);
                _set.Key();
            });
        }

        private Frame SailFrame => new(Spot(WindowX, WindowY + 44f + MathF.Sin(_time * 1.8f) * 5f), MathF.Sin(_time * 1.4f) * 0.05f, 1.02f);
        /// <summary>The moon goes down while he's busy. Once it's gone, it's time for breakfast.</summary>
        private void DrawWindow() {
            float dawn = _dawn.Clamped, late = MathF.Min(1f, _shown.Time / (float)Prison.Length);
            _pen.F = new Frame(Spot(WindowX, WindowY));
            _pen.Box(0, 112, 292, 252, Palette.Hex(0x6A5D97), 12);
            _pen.Box(0, 112, 260, 220, Color.Lerp(Color.Lerp(Night, Palette.Hex(0x5A4A9C), late), Palette.Hex(0xFFC27A), dawn), 4);
            Vector2 at = Spot(WindowX, WindowY + 112f);
            _pen.Sb.PushClip(new RectangleF(at.X - 130f, at.Y - 110f, 260f, 220f), 4f);
            if (dawn < 0.5f) {
                for (int i = 0; i < 6; i++) _pen.Circle(-104 + i * 43, 130 + i * 53 % 80, 2.5f + i % 2, Palette.Cream);
                _pen.F = new Frame(Spot(WindowX + 62f - 90f * late, WindowY + 150f - 112f * late + Poked("moon")), 0f, 0.62f);
                _art.Moon();
            } else {
                _pen.Circle(20, 10 + 70 * dawn, 54, Palette.LavaHot);
            }
            if (_end == PrisonEnding.SmoothSailing) {
                _pen.F = new Frame(Spot(WindowX, WindowY));
                _pen.Box(0, 10, 260, 90, Palette.Hex(0x2B7FB0));
                Frame f = SailFrame;
                _pen.F = f.Move(0, -6);
                _set.Man(_time, Mood.Laughing, null, 0f);
                _pen.F = f.Move(0, -24, 0f, 1.05f);
                _set.Bowl(false);
                _pen.F = new Frame(Spot(WindowX, WindowY));
                _pen.Box(0, 0, 260, 50, Palette.Water);
                for (int i = -2; i <= 2; i++) _pen.Circle(i * 58 + MathF.Sin(_time * 1.5f) * 12f, 20, 20, Palette.Water);
            }
            _pen.Sb.PopClip();
            _pen.F = new Frame(Spot(WindowX, WindowY));
            _pen.Box(0, -8, 312, 24, Palette.Hex(0x5A4E86), 5);
        }
        /// <summary>It goes behind everyone, so that they stay easy to see.</summary>
        private void DrawWater() {
            float w = Water;
            if (w < 2f) return;
            Vector2 top = Spot(0f, w + 30f);
            _pen.Sb.PushClip(new RectangleF(0f, top.Y, CellRight, w + 30f), 0f);
            _pen.F = new Frame(Spot(0f, 0f));
            _pen.Box(400, w / 2f - 4, 800, w, Palette.Water);
            for (int i = -1; i < 11; i++) _pen.Circle(i * 84 + MathF.Sin(_time * 1.2f) * 26f, w - 22, 30, Palette.Water);
            _pen.Box(400, w * 0.5f - 40, 800, MathF.Max(0f, w - 80), Palette.Hex(0x2B8FC4));
            for (int i = 0; i < 6; i++) if (w > 120f) _pen.Line(70 + i * 130 + MathF.Sin(_time + i) * 14f, 40 + i * 97 % (w - 90f), 118 + i * 130 + MathF.Sin(_time + i) * 14f, 40 + i * 97 % (w - 90f), 3.5f, Palette.Water);
            _pen.Sb.PopClip();
        }
        private void DrawRipples() {
            if (Water < 20f) {
                // It runs across the floor.
                if (_cries > 0f && !_shown.IsPlugged) for (int i = 0; i < 6; i++) {
                    float p = (_time * 1.6f + i / 6f) % 1f;
                    _pen.F = new Frame(Spot(MathHelper.Lerp(_man.X.Value, DrainX - 30f, p), 3f));
                    _pen.Oval(0, 0, 22, 7, Palette.WaterLight);
                }
                return;
            }
            void Ripple(float x, float r) {
                _pen.F = new Frame(Spot(x, Water + 2f));
                for (int i = -1; i <= 1; i += 2) _pen.Oval(i * r * 0.5f, 0, r * 0.55f, 5 + MathF.Sin(_time * 3f + i), Palette.WaterLight);
            }
            if (_end is not (PrisonEnding.Anchored or PrisonEnding.SmoothSailing)) Ripple(_man.X.Value, 52f);
            if (_end != PrisonEnding.SmoothSailing) Ripple(_bowl.X.Value, 62f);
            Ripple(RatX, 48f);
            if (_end == PrisonEnding.ShoulderToCryOn) Ripple(_guard.X.Value, 52f);
        }

        private void DrawBunk(bool ready) {
            _pen.F = new Frame(Spot(0f, BunkY));
            for (int i = 0; i < 2; i++) _pen.Line(16 + i * 216, 0, 16, 130 + i * 20, 4, Palette.Hex(0x4D4672));
            _pen.Box(122, -12, 250, 24, Palette.Hex(0xA8633F), 6);
            _pen.Box(122, 9, 240, 20, Palette.Hex(0x6FA0D8), 9);
            _pen.F = new Frame(Spot(104f, BunkY + 18f + Poked("bunk", 10f)));
            _set.Pillow();
            if (_shown.FeatherIsUsed || IsHeld(_feather)) return;
            bool wet = Water > BunkY + 90f;
            _pen.F = new Frame(Spot(FeatherX - 26f, BunkY + 44f), 0.35f - 0.3f * Tug(Sob.Feather), 1.05f);
            Usable(ready && !wet && _shown.CanUse(Sob.Feather), () => _set.Feather(wet));
        }
        private void DrawPhoto(bool ready) {
            if (_shown.PhotoIsUsed || IsHeld(_photo)) return;
            bool wet = Water > PhotoY - 20f;
            _pen.F = new Frame(Spot(PhotoX, PhotoY), 0.05f * MathF.Sin(_time * 14f) * Tug(Sob.Photo) + Poked("photo", 0.16f));
            Usable(ready && !wet && _shown.CanUse(Sob.Photo), () => _set.Photo(wet));
        }

        private void DrawBall(bool ready) {
            bool held = IsHeld(_iron);
            Vector2 at = held ? _carry + new Vector2(0f, 48f) : _ball.At(_floor) - new Vector2(0f, Poked(_ball, 8f) + 20f * (Tug(Sob.Toe) + Tug(Sob.Unplug)));
            if (IsHeld(_plug)) at += Vector2.Clamp(PullOf(_plug), new Vector2(-60f, -60f), new Vector2(60f, 0f)) * 0.4f;
            Vector2 from = new Frame(at).At(0f, 92f);
            bool sails = _end == PrisonEnding.SmoothSailing;
            if (_shown.IsFree || sails) {
                Vector2 end = Spot(DrainX - 150f, 16f);
                Chain(from, end, 20f);
                _pen.F = new Frame(end);
                _pen.Arc(0, 0, 0.6f, 5.2f, 18, 5, Palette.Hex(0x6F6799));
            } else {
                Vector2 foot = ManFrame.At(-11f, 17f);
                Chain(from, foot, MathF.Max(0f, 230f - Vector2.Distance(from, foot)) * 0.6f);
            }
            if (held) return;
            _pen.F = new Frame(at);
            Usable(ready && (_shown.CanUse(Sob.Toe) || _shown.CanUse(Sob.Unplug)), _set.Ball);
        }
        private void Chain(Vector2 a, Vector2 b, float sag) {
            _pen.F = new Frame(Vector2.Zero);
            float low = _floor - (Vector2.Max(a, b).X > DoorX ? HallY : 0f) - 8f;
            int links = Math.Max(3, (int)(Vector2.Distance(a, b) + sag) / 19);
            Vector2 was = a;
            for (int i = 1; i <= links; i++) {
                Vector2 at = Vector2.Lerp(a, b, i / (float)links) + new Vector2(0f, sag * Hop(i / (float)links));
                at.Y = MathF.Min(at.Y, low);
                if (i % 2 == 0) _pen.Sb.FillLine(was, at, 4f, _pen.Ink(Palette.Hex(0x5A5286)));
                else _pen.Sb.BorderCircle((was + at) * 0.5f, 10f, _pen.Ink(Palette.Hex(0xBDB6DE)), 4f);
                was = at;
            }
        }
        private void DrawBowl(bool ready) {
            bool onion = !_shown.OnionIsUsed && !IsHeld(_onion);
            _pen.F = new Frame(BowlAt - new Vector2(0f, Poked(_bowl) + 12f * Tug(Sob.Onion)));
            Usable(ready && onion, () => _set.Bowl(onion));
        }
        private void DrawRat(bool ready) {
            _pen.F = new Frame(TinAt);
            _set.Tin();
            if (IsHeld(_thief)) return;
            bool key = _isHolding || _shown.HasKey && !IsHeld(_key) || _end == PrisonEnding.SmellARat;
            bool away = _isOut || _end == PrisonEnding.SmellARat;
            Mood mood = _end == PrisonEnding.SmellARat ? Mood.Shocked : _shown.HasKey || _isHolding ? Mood.Happy : Mood.Calm;
            float hop = Poked(_rat) + 14f * (Tug(Sob.Rat) + Tug(Sob.Unlock));
            _pen.F = new Frame(RatAt - new Vector2(0f, hop));
            Usable(ready && (_shown.CanUse(Sob.Rat) || _shown.CanUse(Sob.Unlock)), () => _set.Rat(_time, mood, !away, key && !_shown.IsFree));
        }

        private void DrawMan(bool ready) {
            if (_end == PrisonEnding.SmoothSailing) return;
            Mood mood = _mood ?? _end switch {
                PrisonEnding.Anchored => Mood.Underwater,
                PrisonEnding.ShoulderToCryOn => Mood.Crying,
                PrisonEnding.Flushed or PrisonEnding.ChainReaction or PrisonEnding.OpenDoorPolicy => Mood.Shocked,
                null => IsHeld(_hair) ? Mood.Sore : _shown.IsFree ? Mood.Happy : Mood.Calm,
                _ => Mood.Sad,
            };
            Vector2 pull = PullOf(_hair) / ManScale + new Vector2(20f, 44f) * Tug(Sob.Hair);
            pull.Y = -pull.Y;
            if (pull.Length() > 100f) pull = Vector2.Normalize(pull) * 100f;
            Vector2? hair = _shown.HairIsUsed ? null : new Vector2(33f, -17f) + pull;
            bool sinks = _man.Y.Value < -1f;
            if (sinks) _pen.Sb.PushClip(new RectangleF(-4000f, _floor - 4000f, 9000f, 4000f), 0f);
            _pen.F = ManFrame;
            _set.Man(_time, mood, hair, Water > 100f && ready && _end == null ? 0.25f : 0f);
            if (hair is Vector2 end && ready && !sinks) Usable(true, () => _set.Hair(end));
            if (!_shown.IsFree && !sinks) {
                _pen.F = ManFrame.Move(-11, 15);
                _pen.Box(0, 0, 23, 9, Palette.Hex(0x4D4672), 4);
            }
            if (sinks) _pen.Sb.PopClip();
            switch (_prop) {
                case Sob.Feather:
                    _pen.F = ManFrame.Move(40, 40, -0.9f + 0.4f * MathF.Sin(_time * 24f), 0.9f);
                    _set.Feather(false);
                    break;
                case Sob.Photo:
                    _pen.F = ManFrame.Move(36, 54, 0.08f, 0.56f);
                    _set.Photo(false);
                    _pen.F = ManFrame;
                    _pen.Circle(36, 20, 8, Palette.Skin);
                    break;
                case Sob.Onion:
                    _pen.F = ManFrame.Move(36, 48, 0.1f, 0.8f);
                    _set.Onion();
                    _pen.F = ManFrame;
                    _pen.Circle(36, 50, 8, Palette.Skin);
                    break;
            }
        }
        private void DrawGuard() {
            bool blind = _shown.Blind > 0 && _end == null || _shown.Blind > 0 && _end is not (PrisonEnding.OpenDoorPolicy or PrisonEnding.SmellARat);
            Mood mood = _end switch {
                PrisonEnding.SmellARat or PrisonEnding.OpenDoorPolicy => Mood.Cross,
                PrisonEnding.ShoulderToCryOn => Mood.Crying,
                PrisonEnding.ChainReaction => Mood.Shocked,
                _ => blind ? Mood.Sore : _prop == Sob.Mom ? Mood.Sad : Mood.Calm,
            };
            bool upset = _end is PrisonEnding.SmellARat or PrisonEnding.OpenDoorPolicy or PrisonEnding.ChainReaction;
            bool reads = !blind && !upset && _prop != Sob.Mom && _end is not (PrisonEnding.ShoulderToCryOn or PrisonEnding.RiseAndShine);
            _pen.F = new Frame(_guard.At(_floor) - new Vector2(0f, Poked(_guard)), _guard.A.Value, ManScale);
            Frame f = _pen.F;
            _set.Guard(_time, mood, reads, upset ? 1f : blind ? 0.75f : 0f);
            if (_prop != Sob.Mom && _end != PrisonEnding.ShoulderToCryOn) return;
            _pen.F = f.Move(-36, 54, -0.08f, 0.5f);
            _set.Photo(false);
            _pen.F = f;
            _pen.Circle(-36, 24, 8, Palette.Skin);
        }
    }
}
