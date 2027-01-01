using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class SnoreStage {
        public override void DrawSky(Matrix view) {
            _skyIsOld = false;
            _pen.Sb.Begin(view);
            _pen.Alpha = 1f;
            _pen.Light = Night;
            _pen.Sb.FillRectangle(new Vector2(-4000f, -200f), new Vector2(9000f, 5000f), _pen.Ink(Palette.Hex(0x7A3F68)));
            for (int i = -30; i < 50; i++) if (i % 2 == 0) _pen.Sb.FillRectangle(new Vector2(i * 72f, -200f), new Vector2(72f, _floor + 200f), _pen.Ink(Palette.Hex(0x71385F)));
            _pen.Sb.FillRectangle(new Vector2(-4000f, _floor - 1075f - 200f), new Vector2(9000f, 200f), _pen.Ink(Palette.Hex(0x4A2647)));
            _pen.Sb.FillRectangle(new Vector2(-4000f, -200f), new Vector2(9000f, _floor - 1075f + 200f), _pen.Ink(Palette.Hex(0x4A2647)));
            _pen.Sb.FillRectangle(new Vector2(-4000f, _floor - 1083f), new Vector2(9000f, 16f), _pen.Ink(Palette.Hex(0xF7E3C0)));
            _pen.Sb.FillRectangle(new Vector2(-4000f, _floor - 60f), new Vector2(9000f, 40f), _pen.Ink(Palette.Hex(0xF7E3C0)));
            _pen.Sb.FillRectangle(new Vector2(-4000f, _floor - 24f), new Vector2(9000f, 4000f), Palette.Hex(0x2C1B3A));
            _pen.Sb.FillRectangle(new Vector2(-4000f, _floor - 24f), new Vector2(9000f, 90f), _pen.Ink(Palette.Hex(0xA8633F)));
            for (int i = -20; i < 32; i++) _pen.Sb.FillLine(new Vector2(i * 150f, _floor + 8f + i * i % 2 * 30f), new Vector2(i * 150f + 90f, _floor + 8f + i * i % 2 * 30f), 2.5f, _pen.Ink(Palette.Hex(0x8C4E33)));
            _pen.Sb.FillEllipse(new Vector2(540f, _floor + 20f), 470f, 32f, _pen.Ink(Palette.Hex(0xE8507E)));
            _pen.Sb.FillEllipse(new Vector2(540f, _floor + 20f), 420f, 24f, _pen.Ink(Palette.Hex(0xF58BA8)));
            _pen.Light = Color.White;
            _pen.Sb.End();
        }

        /// <summary>White while the lamp is on. The room gets darker without it, and whoever is in it doesn't.</summary>
        private Color Night => Color.Lerp(Color.White, Palette.Hex(0x7D74B4), (1f - _lamp.Clamped) * (1f - _dawn.Clamped));

        protected override void DrawScene() {
            float day = _dawn.Clamped;
            DrawWindow(day);
            DrawShelf();

            var floor = new Frame(new Vector2(0f, _floor));
            _pen.F = floor;
            _pen.Light = Night;
            _set.BedBack();
            _pen.Light = Color.White;
            DrawYou();
            if (_shown.PillowIsUnder) DrawPillow();
            bool floats = _end == SnoreEnding.HotAir;
            if (!floats) DrawHead();
            _pen.F = floor;
            _pen.Light = Night;
            _set.Blanket(_belly.Value + (_end != null ? 0f : MathF.Sin(_time * 2f) * 0.04f) + Poked(_head, 0.1f), !floats);
            _pen.Light = Color.White;
            DrawInBelly();
            if (_end == SnoreEnding.BearHug) {
                // One arm over whoever is there.
                _pen.Sb.FillLine(new Vector2(700f, _floor - 262f), new Vector2(930f, _floor - 300f), 25f, Palette.Hex(0x3F6FD0));
                _pen.Sb.FillCircle(new Vector2(946f, _floor - 303f), 27f, Palette.Skin);
            }
            if (!_shown.PillowIsUnder && _end != SnoreEnding.BlessYou) DrawPillow();
            if (_shown.HarmonicaIsDown && !_shown.IsPlaying && _end != SnoreEnding.Jukebox && !IsHeld(_harmonicaGrip)) DrawHarmonica();
            if (_shown.IsPlaying) DrawHarmonica();
            if (!_shown.HasSock && !IsHeld(_sockGrip)) DrawSock();
            DrawClock();
            DrawLamp();

            if (floats) {
                float up = Smooth(MathHelper.Clamp(_balloon, 0f, 1f));
                _pen.F = new Frame(new Vector2(500f + 40f * MathF.Sin(_time * 0.7f) * up, _floor - 330f - 400f * up + MathF.Sin(_time * 1.6f) * 14f), MathF.Sin(_time * 0.9f) * 0.08f, 0.85f);
                _set.Balloon(_time);
            }

            if (day > 0.01f) _pen.Sb.FillRectangle(new Vector2(-4000f, -400f), new Vector2(9000f, 6000f), new Color(Palette.Hex(0xFFC46B), 0.16f * day));
            DrawNotes();
            DrawZeds();
        }

        private void DrawWindow(float day) {
            _pen.F = new Frame(WindowAt);
            Usable(true, () => _set.Window(_window.Value, day, () => Outside(day)));
            _pen.F = new Frame(WindowAt);
            _pen.Light = Night;
            _set.Curtain(-1f);
            _set.Curtain(1f);
            _pen.Light = Color.White;
            if (!_shown.NoseIsPinned && !IsHeld(_pinGrip)) {
                _pen.F = new Frame(PinSpot - new Vector2(0f, 30f * Tug(Hush.Pin)), 0.2f, 1.15f);
                Usable(true, () => _set.Pin(0, 0));
            }
        }
        private void Outside(float day) {
            Frame f = _pen.F;
            if (day < 0.5f) {
                _pen.Circle(-70, 110, 30, Palette.Hex(0xFFF0BF));
                _pen.Circle(-58, 118, 25, Palette.Hex(0x1B2A5E));
                for (int i = 0; i < 6; i++) _pen.Circle(-120 + i * 47, 140 - i * 37 % 90, 3, Palette.Cream);
            } else {
                _pen.Circle(-60, 90, 40, Palette.LavaHot);
            }
            _pen.Box(0, -130, 290, 80, Color.Lerp(Palette.Hex(0x17234A), Palette.Hex(0x5E9F6A), day));
            for (int i = 0; i < 6; i++) _pen.Box(-120 + i * 48, -112, 30, 110, Color.Lerp(Palette.Hex(0x2B3A6E), Palette.Hex(0xF7E3C0), day), 5);
            _pen.F = f.Move(84, -62, 0, 0.9f);
            _set.Dog(_time, _end == SnoreEnding.HowlAlong);
            _pen.F = f;
            _pen.Line(-145, 24, 145, 16, 2.5f, Palette.Cream);
            if (_shown.HasSock && !IsHeld(_sockGrip)) DrawSock();
            _pen.F = f;
        }
        private void DrawSock() {
            float sway = _shown.HasSock ? MathF.Sin(_time * 1.4f) * 0.08f : 0f;
            _pen.F = _sock.Frame(_floor).Move(0, 26f * Tug(Hush.Sock), sway);
            Usable(_shown.HasSock && _shown.WindowIsOpen && !_scripts.Any, _set.Sock);
        }

        private void DrawShelf() {
            _pen.Light = Night;
            _pen.Sb.FillRectangle(new Vector2(480f, _floor - 872f), new Vector2(260f, 20f), _pen.Ink(Palette.Hex(0xC9764A)), 6f);
            _pen.Sb.FillRectangle(new Vector2(480f, _floor - 854f), new Vector2(260f, 6f), _pen.Ink(Palette.Hex(0x9C5136)), 3f);
            for (int i = 0; i < 2; i++) _pen.Sb.FillRectangle(new Vector2(510f + i * 180f, _floor - 850f), new Vector2(16f, 34f), _pen.Ink(Palette.Hex(0x9C5136)), 5f);
            _pen.Light = Color.White;
            if (_hole.Value > 0.02f) {
                _pen.F = new Frame(new Vector2(560f, _floor - 1070f));
                for (int i = 0; i < 7; i++) {
                    float a = MathF.PI + 0.25f + i * 0.44f;
                    _pen.Line(0, 0, MathF.Cos(a) * (60 + i * 37 % 40) * _hole.Value, MathF.Sin(a) * (40 + i * 23 % 30) * _hole.Value, 4, Palette.Ink);
                }
            }
            if (!_shown.HarmonicaIsDown || _end == SnoreEnding.FlyingSolo) DrawHarmonica();
        }
        private void DrawHarmonica() {
            bool can = _shown.HarmonicaIsDown && !_shown.IsPlaying;
            _pen.F = _harmonica.Frame(_floor).Move(0, 26f * Tug(Hush.Harmonica) + Poked(_harmonica) + (can && _end == null ? 20f * _belly.Value : 0f));
            Usable(can && !_scripts.Any, () => _set.Harmonica(_time));
        }

        private void DrawYou() {
            SnoreSprites.You mood = _end switch {
                SnoreEnding.Lullaby => SnoreSprites.You.Asleep,
                null or SnoreEnding.Jukebox or SnoreEnding.TickTock => SnoreSprites.You.Tired,
                SnoreEnding.RiseAndShine or SnoreEnding.PillowFight or SnoreEnding.HowlAlong => SnoreSprites.You.Cross,
                _ => SnoreSprites.You.Shocked,
            };
            bool hug = _end == SnoreEnding.BearHug;
            _pen.F = _you.Frame(_floor).Move(0, Poked(_you, 20f), hug ? 0.1f : 0f);
            _set.Partner(_time, mood, hug ? 1f : 0f);
        }
        private void DrawHead() {
            SnoreSprites.Sleeper mood = _end switch {
                SnoreEnding.FootInMouth => SnoreSprites.Sleeper.Ill,
                SnoreEnding.WakeUpCall or SnoreEnding.PillowFight or SnoreEnding.BlessYou or SnoreEnding.RiseAndShine => SnoreSprites.Sleeper.Awake,
                SnoreEnding.Lullaby => SnoreSprites.Sleeper.Peaceful,
                _ => SnoreSprites.Sleeper.Asleep,
            };
            float open = _mouth.Value * (mood == SnoreSprites.Sleeper.Awake ? 0.35f : 0.8f + 0.2f * MathF.Sin(_time * 2f));
            _pen.F = _head.Frame(_floor).Move(0, Poked(_head, 10f));
            _set.Head(_time, open, mood, _shown.NoseIsPinned);
        }
        private void DrawPillow() {
            if (IsHeld(_pillowGrip)) return;
            _pen.F = _pillow.Frame(_floor).Move(0, 30f * Tug(Hush.Pillow));
            Usable(!_shown.IsPlaying, _set.Pillow);
        }
        private void DrawClock() {
            if (IsHeld(_clockGrip) || _end == SnoreEnding.TickTock) return;
            _pen.F = _clock.Frame(_floor).Move(0, 26f * Tug(Hush.Clock));
            bool rings = _end is SnoreEnding.WakeUpCall or SnoreEnding.RiseAndShine;
            Usable(!_scripts.Any, () => _set.Clock(_time, rings));
        }
        /// <summary>What he swallowed can be seen from the outside.</summary>
        private void DrawInBelly() {
            if (_end is not (SnoreEnding.TickTock or SnoreEnding.Jukebox)) return;
            float bump = MathF.Abs(MathF.Sin(_time * 5f)) * 10f;
            _pen.Sb.FillCircle(new Vector2(420f, _floor - 268f), 78f + bump, Palette.Hex(0x5CC7B2));
            _pen.F = new Frame(new Vector2(420f, _floor - (_end == SnoreEnding.TickTock ? 222f : 268f)), 0f, _end == SnoreEnding.TickTock ? 1f : 1.05f);
            if (_end == SnoreEnding.TickTock) _set.Clock(_time, false);
            else _set.Harmonica(_time);
        }
        private void DrawLamp() {
            float pull = Math.Clamp(PullOf(_lampGrip).Y, 0f, 80f) * 0.6f + 34f * Tug(Hush.Lamp);
            var frame = new Frame(new Vector2(880f, _floor - 1068f), MathF.Sin(_time * 0.8f) * 0.015f);
            _pen.F = frame;
            if (_end == null) Outline(() => _set.Cord(pull));
            _pen.F = frame;
            _set.Lamp(_lamp.Clamped, pull);
        }

        private void DrawNotes() {
            if (!_shown.IsMusic && _end != SnoreEnding.Jukebox) return;
            for (int i = 0; i < 5; i++) {
                float p = (_time * 0.28f + i * 0.2f) % 1f;
                Vector2 from = _end == SnoreEnding.Jukebox ? new Vector2(420f, _floor - 400f) : Lips;
                _pen.F = new Frame(from + new Vector2(MathF.Sin(p * 7f + i) * 70f + (i - 2) * 30f * p, -50f - p * 430f), MathF.Sin(_time * 3f + i) * 0.25f, 1.1f);
                _pen.Alpha = MathF.Min(1f, MathF.Min(p, 1f - p) * 5f);
                _set.Note(i % 2 == 0 ? Palette.LavaHot : Palette.Cream, i % 3 == 0);
            }
            _pen.Alpha = 1f;
        }
        private void DrawZeds() {
            if (_end == null && _shown.BreathesOut && !_shown.IsMusic && !_scripts.Any) {
                float big = _shown.PillowIsUnder ? 1.4f : 2.6f;
                for (int i = 0; i < 2; i++) {
                    float p = (_time * 0.5f + i * 0.5f) % 1f;
                    _pen.F = new Frame(Lips + new Vector2(-60f - p * 70f, -60f - p * 130f), 0f, big * (0.6f + p * 0.6f));
                    _art.Zed(1f, new Color(Palette.Cream, MathF.Min(1f, MathF.Min(p, 1f - p) * 5f)));
                }
            }
            if (_end == null && !_shown.BreathesOut && !_shown.IsMusic && !_scripts.Any) {
                // Lines that go down the mouth.
                float reach = _shown.PillowIsUnder ? 0.55f : 1f;
                for (int i = 0; i < 7; i++) {
                    float p = (_time * 1.1f + i * 0.37f) % 1f, a = MathF.PI * (0.18f + 0.64f * i / 6f);
                    Vector2 way = new Vector2(MathF.Cos(a), -MathF.Sin(a)) * reach;
                    float far = 40f + 210f * (1f - p), tail = far + 20f + 50f * (1f - p);
                    _pen.Sb.FillLine(Lips + way * far, Lips + way * tail, 5f, new Color(Palette.Hex(0xBFE6F5), MathF.Min(1f, MathF.Min(p, 1f - p) * 5f)));
                }
            }
            if (_end != SnoreEnding.Lullaby) return;
            for (int i = 0; i < 2; i++) {
                float p = (_time * 0.35f + i * 0.5f) % 1f;
                _pen.F = new Frame(new Vector2(940f + p * 30f, _floor - 510f - p * 70f), 0f, 1f + p * 0.5f);
                _art.Zed(1f, new Color(Palette.Cream, MathF.Min(1f, MathF.Min(p, 1f - p) * 5f)));
            }
        }
    }
}
