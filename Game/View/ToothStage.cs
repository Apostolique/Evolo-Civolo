using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>A bedroom with a tooth in it. The rules live in <see cref="Tooth"/>.</summary>
    public partial class ToothStage : PuzzleStage<Tooth, Lull, ToothEnding> {
        public ToothStage(Kit kit) : base(kit, kit.Save.Tooth, Tooth.New) {
            _set = new ToothSprites(_pen, _art);
            _boy = Add();
            _fairy = Add();
            _blanket = Add();
            _feather = Add();
            _coin = Add();
            _tooth = Add();
            _shell = Add();
            _pizza = Add();
            _window = Add(90f, 15f);
            _wind = Add(20f, 9f);
            _dawn = Add(12f, 7f);
            _dream = Add(150f, 14f);
            _wet = Add(60f, 12f);

            _featherGrip = new Grip {
                At = () => _feather.At(_floor) - new Vector2(-20f, 62f), Half = new Vector2(54f, 74f), Can = () => _shown.CanUse(Lull.Feather), Drops = [Lull.Feather],
                Draw = () => { _pen.F = _pen.F.Move(-20f, -62f); _set.Feather(); }, Tap = () => { Poke(_feather); _sounds.Tick(); },
            };
            _coinGrip = new Grip {
                At = () => _coin.At(_floor), Half = new Vector2(52f, 52f), Drops = [Lull.Coin], Draw = _set.Coin, Tap = () => { Poke(_coin); _sounds.Ding(); },
            };
            _toothGrip = new Grip {
                At = () => _tooth.At(_floor), Half = new Vector2(52f, 46f), Can = () => _shown.CanUse(Lull.Grab), Pull = d => d.Length() > 55f ? Lull.Grab : null, Tap = () => { Poke(_tooth); _sounds.Spark(); },
            };
            _shellGrip = new Grip {
                At = () => _shell.At(_floor) - new Vector2(0f, 36f), Half = new Vector2(66f, 52f), Can = () => _shown.CanUse(Lull.Shell), Drops = [Lull.Shell],
                Draw = () => { _pen.F = _pen.F.Move(0f, -36f); _set.Shell(); }, Tap = () => { Poke(_shell); _sounds.Wave(); },
            };
            _pizzaGrip = new Grip {
                At = () => _pizza.At(_floor) - new Vector2(0f, 42f), Half = new Vector2(68f, 56f), Can = () => _shown.CanUse(Lull.Pizza), Drops = [Lull.Pizza],
                Draw = () => { _pen.F = _pen.F.Move(0f, -42f); _set.Pizza(); }, Tap = () => { Poke(_pizza); _sounds.Pop(); },
            };
            _fanGrip = new Grip { At = () => Spot(FanX, 250f), Half = new Vector2(74f, 130f), Click = Lull.Fan, Pull = d => d.Length() > 70f ? Lull.Fan : null };
            _footGrip = new Grip { At = () => Spot(FootX, BedY + 36f), Half = new Vector2(44f, 46f), Can = () => _shown.CanUse(Lull.Foot), Click = Lull.Foot, Rub = Lull.Foot };
            _blanketGrip = new Grip {
                At = () => _blanket.At(_floor) - new Vector2(0f, _shown.IsBare ? 40f : 44f), Half = new Vector2(_shown.IsBare ? 105f : 165f, 56f), Can = () => _shown.CanUse(Lull.Blanket),
                Pull = d => d.Length() > 100f ? Lull.Blanket : null, Tap = () => { Poke(_blanket); _sounds.Tick(); },
            };
            _fairyGrip = new Grip {
                At = () => _fairy.At(_floor) - new Vector2(0f, 160f), Half = new Vector2(100f, 175f), Drops = [Lull.Quit],
                Draw = () => { _pen.F = _pen.F.Move(0f, -160f, 0f, FairyScale); _set.Fairy(_time, ToothSprites.Mood.Shocked, _shown.HasTooth); }, Tap = () => { Poke(_fairy); _sounds.Shine(); },
            };
            _windowGrip = new Grip {
                At = () => WindowAt, Half = new Vector2(170f, 200f), Pull = d => (_shown.IsShut ? d.Y < -90f : d.Y > 90f) ? Lull.Window : null, Tap = () => { Poke(_window); _sounds.Creak(); },
            };
            Begin(
                _featherGrip, _coinGrip, _toothGrip, _shellGrip, _pizzaGrip, _fanGrip, _footGrip, _fairyGrip, _blanketGrip, _windowGrip,
                new Grip { At = () => _boy.At(_floor) + new Vector2(HeadX, -60f), Half = new Vector2(80f, 70f), Tap = () => { Poke(_boy); _sounds.SnoreIn(); } },
                Hinted(Lull.Window, () => WindowAt, p => WindowAt + new Vector2(60f, _shown.IsShut ? 120f - 130f * p : -40f + 130f * p)),
                Hinted(Lull.Feather, () => _feather.At(_floor)),
                Hinted(Lull.Blanket, () => _blanket.At(_floor), p => _blanket.At(_floor) + (_shown.IsBare ? new Vector2(60f * p, -60f - 90f * p) : new Vector2(-170f * p, -50f + 110f * p))),
                Hinted(Lull.Fan, () => Spot(FanX, 180f)),
                Hinted(Lull.Grab, () => _tooth.At(_floor), p => _tooth.At(_floor) + new Vector2(-40f * p, 80f * p)),
                Hinted(Lull.Coin, () => _coin.At(_floor))
            );
        }
        // Only shown when it doesn't end everything right there.
        private Grip Hinted(Lull move, Func<Vector2> at, Func<float, Vector2> finger = null) => new() {
            At = at, Half = Vector2.Zero, Can = () => _shown.TryDo(move, out Tooth next) && next.End is null or ToothEnding.FlyingColors, Hint = move, Finger = finger,
        };

        protected override void Settle() {
            _sits = _chases = false;
            _window.Target = _shown.IsShut ? 0f : 1f;
            _wind.Target = _shown.IsWindy ? 1f : 0f;
            _dawn.Target = _end == ToothEnding.RiseAndShine ? 1f : 0.42f * _shown.Time / Tooth.Length;
            _dream.Target = _end is null or ToothEnding.FlyingColors ? 1f : 0f;
            _wet.Target = _end == ToothEnding.WaterBed ? 1f : 0f;
            _boy.Go(BoyX, BedY + (_shown.Air > 0 && _end == null ? 20f + 76f * _shown.Air : 0f));
            _fairy.Go(FairyX, FairyY);
            _blanket.Go(_shown.IsBare ? HeapX : BoyX - 12f, _shown.IsBare ? 0f : BedY);
            _feather.Go(900f, StandY);
            _coin.Go(1000f, StandY + 28f);
            _tooth.Go(ToothX, BedY + 12f);
            _shell.Go(430f, -8f);
            _pizza.Go(610f, -8f);
            switch (_end) {
                case ToothEnding.FlyingColors:
                    _blanket.Go(BoyX - 12f, BedY);
                    _coin.Go(ToothX, BedY + 14f);
                    _fairy.Go(FairyX - 30f, FairyY + 30f);
                    break;
                case ToothEnding.DropOfADime: _coin.Put(-300f, 0f); break;
                case ToothEnding.OnStrike: _fairy.Put(-300f, 900f); break;
                case ToothEnding.KickStart: _fairy.Go(470f, 560f, -0.5f); break;
            }
        }

        protected override void Trail(float dt) {
            if (_dawn.Moving) _skyIsOld = true;
            _turn += dt * 16f * _wind.Clamped;
            if (_shown.IsWindy && _end is null) {
                for (int i = 0; i < Times(4f, dt); i++) _particles.Add(Spot(FanX + 70f, Particles.Range(240f, 340f)), new Vector2(Particles.Range(420f, 560f), Particles.Range(-14f, 14f)), 1.1f, 5f, new Color(Palette.Cream, 0.8f));
            }
            if (_end == ToothEnding.FlyingColors) {
                for (int i = 0; i < Times(5f, dt); i++) _particles.Add(_fairy.At(_floor) - new Vector2(Particles.Range(-90f, 90f), Particles.Range(0f, 60f)), new Vector2(Particles.Range(-20f, 20f), 80f), 1.6f, 7f, Palette.LavaHot);
            } else if (_end == ToothEnding.WaterBed) {
                for (int i = 0; i < Times(6f, dt); i++) _particles.Add(Spot(Particles.Range(190f, 700f), 90f), new Vector2(0f, 60f), 0.6f, 7f, Palette.Water, 500f);
            }
        }

        protected override (Vector2 At, float Radius) Target(Lull move) => move switch {
            Lull.Coin => (Spot(ToothX - 10f, BedY + 24f), 84f),
            Lull.Quit => (WindowAt, 165f),
            _ => (_boy.At(_floor) + new Vector2(HeadX, -66f), 96f),
        };
        private Vector2 Spot(float x, float height) => new(x, _floor - height);
        /// <summary>It sticks out of the blanket.</summary>
        private float FootX => _shown.IsBare ? 294f : 222f;
        private Vector2 WindowAt => Spot(236f, 800f);
        private const float BedX = 478f, BedY = 200f, BoyX = 452f, HeadX = 222f, ToothX = 752f, FanX = 82f, HeapX = 236f, StandY = 166f, FairyX = 926f, FairyY = 500f, FairyScale = 1.1f;

        protected override string Title => "TOOTH OR DARE";
        protected override string Goal => "His head is on the tooth. Don't wake him up.";
        protected override float Pause(ToothEnding ending) => ending == ToothEnding.FlyingColors ? 2f : 1.5f;
        protected override ToothEnding? End(Tooth state) => state.End;
        protected override bool CanUse(Tooth state, Lull move) => state.End == null && state.CanUse(move);
        protected override bool IsGood(ToothEnding ending) => ending == ToothEnding.FlyingColors;
        protected override (string Name, string Line) Text(ToothEnding ending) => (ToothEndings.Name(ending), ToothEndings.Line(ending));
        protected override Color ColorOf(Lull move) => move switch {
            Lull.Window or Lull.Quit => Palette.Hex(0xB7A5E0),
            Lull.Blanket => Palette.Hex(0xBFE3F5),
            Lull.Feather or Lull.Pizza => Palette.Hex(0xF6D9B0),
            Lull.Fan => Palette.Hex(0xCFE8B8),
            Lull.Grab => Palette.Hex(0xE58AA0),
            Lull.Coin => Palette.Hex(0x8C7BC9),
            _ => Palette.Hex(0x9FD3EA),
        };
        protected override void Icon(Lull move) => _set.Icon(move);
        protected override void Icon(ToothEnding ending) => _set.Icon(ending);
        protected override void Broken() {
            _pen.Circle(0, 0, 50, Palette.Cream);
            _pen.Circle(0, 0, 44, Palette.Hex(0xBFE3E0));
            Frame f = _pen.F;
            _pen.F = f.Move(0, -4, 0, 0.6f);
            _set.Head(0f, ToothSprites.Mood.Shocked);
            _pen.F = f;
        }

        private readonly ToothSprites _set;
        private readonly Thing _boy, _fairy, _blanket, _feather, _coin, _tooth, _shell, _pizza;
        private readonly Grip _featherGrip, _coinGrip, _toothGrip, _shellGrip, _pizzaGrip, _fanGrip, _footGrip, _blanketGrip, _fairyGrip, _windowGrip;
        private readonly Soft _window, _wind, _dawn, _dream, _wet;
    }
}
