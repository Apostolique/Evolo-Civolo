using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>A bedroom at night. The rules live in <see cref="Snore"/>.</summary>
    public partial class SnoreStage : PuzzleStage<Snore, Hush, SnoreEnding> {
        public SnoreStage(Kit kit) : base(kit, kit.Save.Snore, Snore.New) {
            _set = new SnoreSprites(_pen, _art);
            _head = Add();
            _sock = Add();
            _harmonica = Add();
            _clock = Add();
            _pillow = Add();
            _you = Add();
            _window = Add(90f, 15f);
            _lamp = Add(140f, 20f);
            _belly = Add(26f, 9f);
            _mouth = Add(90f, 12f);
            _dawn = Add(8f, 6f);
            _hole = Add(200f, 14f);

            _lampGrip = new Grip { At = () => new Vector2(926f, _floor - 830f), Half = new Vector2(70f, 120f), Pull = p => p.Y > 75f ? Hush.Lamp : null, Hint = Hush.Lamp, Finger = p => new Vector2(926f, _floor - 782f + 60f * p) };
            _sockGrip = new Grip { At = () => _sock.At(_floor), Half = new Vector2(60f, 75f), Can = () => _shown.HasSock && _shown.WindowIsOpen, Drops = [Hush.Sock], Draw = _set.Sock, Hint = Hush.Sock };
            _pinGrip = new Grip { At = () => PinSpot, Half = new Vector2(55f, 65f), Can = () => !_shown.NoseIsPinned, Drops = [Hush.Pin], Draw = () => _set.Pin(0, 0), Hint = Hush.Pin };
            _clockGrip = new Grip { At = () => _clock.At(_floor) - new Vector2(0f, 46f), Half = new Vector2(55f, 65f), Drops = [Hush.Clock], Draw = () => { _pen.F = _pen.F.Move(0, -46); _set.Clock(_time, false); }, Hint = Hush.Clock };
            _windowGrip = new Grip { At = () => WindowAt, Half = new Vector2(170f, 200f), Pull = p => (_shown.WindowIsOpen ? p.Y > 100f : p.Y < -100f) ? Hush.Window : null, Hint = Hush.Window, Finger = p => WindowAt + new Vector2(60f, _shown.WindowIsOpen ? -40f + 130f * p : 120f - 130f * p) };
            _harmonicaGrip = new Grip { At = () => _harmonica.At(_floor), Half = new Vector2(80f, 55f), Can = () => _shown.HarmonicaIsDown && !_shown.IsPlaying, Drops = [Hush.Harmonica], Draw = () => _set.Harmonica(), Hint = Hush.Harmonica };
            _shelfGrip = new Grip { At = () => _harmonica.At(_floor), Half = new Vector2(150f, 70f), Can = () => !_shown.HarmonicaIsDown, Tap = () => { Poke(_harmonica); Poke(_you); _sounds.Tick(); _sounds.Boing(0.5f); } };
            _pillowGrip = new Grip { At = () => _pillow.At(_floor), Half = new Vector2(100f, 62f), Can = () => !_shown.IsPlaying, Drops = [Hush.Pillow, Hush.Smother], Draw = _set.Pillow, Hint = Hush.Pillow };
            _heGrip = new Grip { At = () => new Vector2(470f, _floor - 300f), Half = new Vector2(330f, 130f), Rub = Hush.Shove, Tap = () => { Poke(_head); _sounds.SnoreIn(); }, Hint = Hush.Shove, Finger = p => new Vector2(420f + MathF.Sin(p * 12f) * 60f, _floor - 300f) };
            var youGrip = new Grip { At = () => new Vector2(890f, _floor - 420f), Half = new Vector2(80f, 130f), Tap = () => { Poke(_you); _sounds.Pop(0.3f); } };
            Begin(_lampGrip, _sockGrip, _pinGrip, _clockGrip, _harmonicaGrip, _shelfGrip, _windowGrip, _pillowGrip, _heGrip, youGrip);
        }

        protected override void Settle() {
            Snore s = _shown;
            float up = s.PillowIsUnder ? 42f : 0f;
            _head.Go(HeadX, 292f + up, s.PillowIsUnder ? -0.22f : 0f);
            _sock.Go(238f, 742f);
            if (!s.HasSock) _sock.Go(552f, 906f, 1.4f);
            _harmonica.Go(650f, 894f);
            if (s.HarmonicaIsDown) _harmonica.Go(430f, 432f, 0.1f);
            if (s.IsPlaying) _harmonica.Go(Lips.X + 6f, _floor - Lips.Y + up + 16f, -0.15f);
            _clock.Go(112f, 628f);
            _pillow.Go(185f, 300f, 0.1f);
            if (s.PillowIsUnder) _pillow.Go(742f, 246f);
            _you.Go(890f, 214f);
            _window.Target = s.WindowIsOpen ? 1f : 0f;
            _lamp.Target = s.LampIsOn ? 1f : 0f;
            _belly.Target = s.BreathesOut ? 1f : 0f;
            _mouth.Target = s.PillowIsUnder ? 0.12f : 1f;
            _dawn.Target = _end == SnoreEnding.RiseAndShine ? 1f : 0f;
            _hole.Target = _end == SnoreEnding.FlyingSolo ? 1f : 0f;

            switch (_end) {
                case SnoreEnding.FootInMouth: _sock.Go(Lips.X - 4f, _floor - Lips.Y + 24f, 0.5f); break;
                case SnoreEnding.FlyingSolo: _harmonica.Go(560f, 1035f, -1.3f); break;
                case SnoreEnding.WakeUpCall: _clock.Go(600f, 872f); break;
                case SnoreEnding.BearHug: _head.Go(742f, 330f, -0.1f); break;
                case SnoreEnding.PillowFight: _pillow.Go(880f, 470f, 0.5f); break;
            }
        }

        // The breath that comes next, all the time.
        protected override void Trail(float dt) {
            if (_lamp.Moving || _dawn.Moving) _skyIsOld = true;
            if (_end is null && !_scripts.Any && !_shown.IsMusic) {
                float strong = 0.25f + 0.75f * _mouth.Clamped;
                for (int i = 0; _shown.BreathesOut && i < Times(13f * strong, dt); i++) Breath(true, 0.6f);
            }
            if (_end is null or SnoreEnding.Lullaby or SnoreEnding.HowlAlong && !_scripts.Any) {
                if (_shown.IsMusic) for (int i = 0; i < Times(0.5f, dt); i++) _particles.Add(Lips, new Vector2(Particles.Range(-40f, 40f), -90f), 1.5f, 6f, Palette.LavaHot);
            }
            if (_end is SnoreEnding.BlessYou or SnoreEnding.PillowFight) {
                for (int i = 0; i < Times(6f, dt); i++) _particles.Add(new Vector2(Particles.Range(80f, 1000f), _floor - Particles.Range(700f, 1000f)), new Vector2(Particles.Range(-40f, 40f), Particles.Range(60f, 130f)), 4f, Particles.Range(7f, 12f), Color.White);
            }
        }
        private void Breath(bool goesOut, float strength) {
            Vector2 at = Lips + new Vector2(Particles.Range(-14f, 14f), -10f);
            if (goesOut) {
                _particles.Add(at, new Vector2(Particles.Range(-60f, 60f), -460f * strength), 0.75f, Particles.Range(5f, 10f), new Color(Palette.Cream, 0.75f), 0f, 0.8f, 14f);
            } else {
                var from = new Vector2(Particles.Range(-120f, 120f), -Particles.Range(190f, 300f));
                _particles.Add(at + from, from / -0.55f, 0.52f, Particles.Range(5f, 9f), new Color(Palette.Hex(0x9FD3EA), 0.9f), 0f, 0f, 0f, true);
            }
        }

        protected override (Vector2 At, float Radius) Target(Hush move) => move switch {
            Hush.Pin => (_head.Frame(_floor).At(26f, 100f), 52f),
            Hush.Pillow => (_shown.PillowIsUnder ? new Vector2(185f, _floor - 300f) : new Vector2(760f, _floor - 250f), 84f),
            Hush.Smother => (Lips - new Vector2(30f, 20f), 84f),
            _ => (Lips - new Vector2(0f, 24f), 84f),
        };
        private Vector2 Lips => _head.Frame(_floor).At(-26f, 82f);
        private Vector2 WindowAt => new(250f, _floor - 800f);
        private Vector2 PinSpot => new(462f, _floor - 752f);
        private const float HeadX = 690f;

        protected override string Title => "SOUND ASLEEP";
        protected override string Goal => "Get some sleep. He already is.";
        protected override float Pause(SnoreEnding ending) => ending == SnoreEnding.Lullaby ? 2f : 1.3f;
        protected override SnoreEnding? End(Snore state) => state.End;
        protected override bool CanUse(Snore state, Hush move) => state.CanUse(move);
        protected override bool IsGood(SnoreEnding ending) => ending == SnoreEnding.Lullaby;
        protected override (string Name, string Line) Text(SnoreEnding ending) => (SnoreEndings.Name(ending), SnoreEndings.Line(ending));
        protected override Color ColorOf(Hush move) => move switch {
            Hush.Window => Palette.Hex(0x3E8FC4),
            Hush.Lamp => Palette.Hex(0xF2A03D),
            Hush.Sock => Palette.Hex(0xE8507E),
            Hush.Pillow or Hush.Smother => Palette.Hex(0x8E6FD0),
            Hush.Harmonica => Palette.Hex(0x58C46B),
            Hush.Pin => Palette.Hex(0xC9583F),
            Hush.Clock => Palette.Hex(0x2F9A7C),
            _ => Palette.Hex(0x6F6480),
        };
        protected override void Icon(Hush move) => _set.Icon(move);
        protected override void Icon(SnoreEnding ending) => _set.Icon(ending);
        protected override void Broken() {
            _pen.Circle(0, 0, 50, Palette.Cream);
            _pen.Circle(0, 0, 44, Palette.Hex(0xBFE3E0));
            Frame f = _pen.F;
            _pen.F = f.Move(0, -4, 0, 0.56f);
            _set.Face(SnoreSprites.You.Cross);
            _pen.F = f;
        }

        private readonly SnoreSprites _set;
        private readonly Thing _head, _sock, _harmonica, _clock, _pillow, _you;
        private readonly Soft _window, _lamp, _belly, _mouth, _dawn, _hole;
        private readonly Grip _lampGrip, _sockGrip, _pinGrip, _clockGrip, _windowGrip, _harmonicaGrip, _shelfGrip, _pillowGrip, _heGrip;
    }
}
