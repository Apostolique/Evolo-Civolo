using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>A mouse with a lamp, and a cat in front of the cheese. The rules live in <see cref="Shadow"/>.</summary>
    public partial class ShadowStage : PuzzleStage<Shadow, Prop, ShadowEnding> {
        public ShadowStage(Kit kit) : base(kit, kit.Save.Shadow, Shadow.New) {
            _set = new ShadowSprites(_pen, _art, _font);
            _boot = Add();
            _gloves = Add();
            _duster = Add();
            _lamp = Add();
            _mouse = Add();
            _cat = Add();
            _cheese = Add();
            _light = Add(200f, 20f);
            _peek = Add(140f, 14f);
            _dawn = Add(20f, 9f);

            _lampGrip = new Grip {
                At = () => _lamp.At(_floor) - new Vector2(0f, 95f), Half = new Vector2(84f, 110f), Can = () => CanUse(_shown, Prop.Light), Click = Prop.Light,
                Pull = d => d.X < -70f && _shown.CanUse(Prop.Near) ? Prop.Near : null,
            };
            _mouseGrip = new Grip {
                At = () => _mouse.At(_floor) - new Vector2(0f, 46f), Half = new Vector2(62f, 64f), Drops = [Prop.Mouse, Prop.Go],
                Draw = () => { _pen.F = _pen.F.Move(0f, -46f); _set.Mouse(_time, ZooSprites.Mood.Scared); }, Tap = () => { Poke(_mouse); _sounds.Shriek(0.9f); },
            };
            _props = [
                PropGrip(_boot, 66f, new Vector2(70f, 82f), Prop.Boot, () => _set.Boot()),
                PropGrip(_gloves, 56f, new Vector2(70f, 76f), Prop.Gloves, () => _set.Gloves(_time)),
                PropGrip(_duster, 96f, new Vector2(70f, 104f), Prop.Duster, () => _set.Duster(_time)),
            ];
            Begin(
                _props[0], _props[1], _props[2], _mouseGrip, _lampGrip,
                // It's a noisy one, so it's not worth showing right after another.
                new Grip { At = () => _lamp.At(_floor), Half = Vector2.Zero, Can = () => !_shown.IsStirring, Hint = Prop.Near, Finger = p => _lamp.At(_floor) - new Vector2(-20f + 110f * p, 90f) },
                new Grip { At = () => _lamp.At(_floor), Half = Vector2.Zero, Can = () => _shown.IsClear && !_shown.IsDark, Hint = Prop.Light, Finger = p => _lamp.At(_floor) - new Vector2(-4f, 130f + 24f * MathF.Sin(p * MathF.PI)) },
                new Grip { At = () => _cat.At(_floor) - new Vector2(0f, 60f), Half = new Vector2(125f, 80f), Can = () => !_shown.IsClear, Tap = () => { Poke(_cat); _sounds.SnoreIn(); } }
            );
        }
        private Grip PropGrip(Thing who, float middle, Vector2 half, Prop move, Action draw) => new() {
            At = () => _floor * Vector2.UnitY + new Vector2(who.X.Value, -who.Y.Value - middle), Half = half, Can = () => _shown.CanUse(move), Drops = [move],
            Hint = move, Draw = () => { _pen.F = _pen.F.Move(0f, -middle); draw(); }, Tap = () => { Poke(who); _sounds.Tick(); },
        };

        protected override void Settle() {
            _runs = _sneezes = _isUp = _scurries = _isCrossing = false;
            _isLit = _end is ShadowEnding.ToyBreed or ShadowEnding.SomeBunny or ShadowEnding.WakeUpCall or ShadowEnding.PussInBoot or ShadowEnding.TurkeyDinner or ShadowEnding.BirdWatching or ShadowEnding.PeaCocky or ShadowEnding.Limelight or ShadowEnding.LargerThanLife or ShadowEnding.CatCameBack || _shown.IsClear && !_shown.IsDark;
            _light.Target = _isLit ? 1f : 0f;
            _peek.Target = _shown.IsStirring ? 1f : 0f;
            _dawn.Target = _end == ShadowEnding.WakeUpCall ? 1f : 0f;
            _boot.Go(_shown.HasBoot ? StoolX : 630f, _shown.HasBoot ? SeatY : RailY);
            _gloves.Go(_shown.HasGloves ? StoolX + (_shown.HasBoot ? 22f : 0f) : 778f, _shown.HasGloves ? SeatY + (_shown.HasBoot ? 126f : 0f) : RailY);
            _duster.Go(_shown.HasDuster ? StoolX + (_shown.HasBoot ? 50f : 0f) : 950f, _shown.HasDuster ? SeatY + (_shown.HasGloves && !_shown.HasBoot ? 24f : 0f) : RailY - 30f, _shown.HasDuster ? 0.5f : 0f);
            _lamp.Go(_shown.IsNear ? NearX : FarX, 0f);
            _mouse.Go(MouseX, 0f);
            _cat.Go(CatX, 0f);
            _cheese.Go(CheeseX, 0f);
            if (_shown.IsClear && _end != ShadowEnding.CatCameBack) _cat.Put(-400f, 0f);
            switch (_end) {
                case null: break;
                case ShadowEnding.BigCheese:
                    _cheese.Go(330f, 0f);
                    _mouse.Go(330f, 52f);
                    break;
                case ShadowEnding.BirdWatching:
                    _cat.Go(330f, 430f);
                    break;
                case ShadowEnding.PussInBoot:
                    _cat.Go(StoolX - 110f, 0f);
                    _mouse.Go(290f, 0f);
                    break;
                case ShadowEnding.LargerThanLife:
                    _mouse.Go(StoolX, SeatY);
                    _cat.Go(StoolX - 190f, 0f);
                    break;
                case ShadowEnding.FastFood or ShadowEnding.CatCameBack:
                    _mouse.Go(300f, 0f);
                    _cat.Go(300f, 0f);
                    break;
                case ShadowEnding.LightSleeper or ShadowEnding.BlessYou or ShadowEnding.ToyBreed or ShadowEnding.Limelight:
                    _cat.Go(MouseX - 190f, 0f);
                    break;
            }
        }

        protected override void Trail(float dt) {
            if (_dawn.Moving || _light.Moving) _skyIsOld = true;
            switch (_end) {
                case ShadowEnding.SomeBunny or ShadowEnding.LargerThanLife:
                    for (int i = 0; i < Times(3f, dt); i++) _particles.Add(_cat.At(_floor) - new Vector2(Particles.Range(-60f, 60f), 200f), new Vector2(Particles.Range(-30f, 30f), -90f), 1.4f, 10f, Palette.Hex(0xF2607E));
                    break;
                case ShadowEnding.BigCheese:
                    for (int i = 0; i < Times(4f, dt); i++) _particles.Add(Spot(Particles.Range(240f, 420f), 180f), new Vector2(Particles.Range(-30f, 30f), -100f), 1.4f, 9f, Palette.LavaHot);
                    break;
                case null:
                    if (_shown.Tickle > 0) for (int i = 0; i < Times(5f, dt); i++) _particles.Add(_mouse.At(_floor) - new Vector2(Particles.Range(20f, 70f), 130f), new Vector2(Particles.Range(-20f, 20f), 50f), 1.3f, 7f, i % 2 == 0 ? Palette.Hex(0x3F9BE0) : Palette.Hex(0xF2C14E));
                    break;
            }
        }

        protected override (Vector2 At, float Radius) Target(Prop move) => move switch {
            Prop.Go => (Spot(CheeseX + 10f, 50f), 92f),
            _ => (Spot(StoolX, SeatY + 50f), 104f),
        };
        private Vector2 Spot(float x, float height) => new(x, _floor - height);
        private const float StoolX = 610f, SeatY = 132f, FarX = 962f, NearX = 800f, MouseX = 470f, CatX = 240f, CheeseX = 82f, RailY = 560f, WallX = 300f;

        protected override string Title => "SHADY BUSINESS";
        protected override string Goal => "There's cheese behind the cat.";
        protected override float Pause(ShadowEnding ending) => ending == ShadowEnding.BigCheese ? 2f : 1.5f;
        protected override ShadowEnding? End(Shadow state) => state.End;
        protected override bool CanUse(Shadow state, Prop move) => state.End == null && state.CanUse(move);
        protected override bool IsGood(ShadowEnding ending) => ending == ShadowEnding.BigCheese;
        protected override (string Name, string Line) Text(ShadowEnding ending) => (ShadowEndings.Name(ending), ShadowEndings.Line(ending));
        protected override Color ColorOf(Prop move) => move switch {
            Prop.Boot => Palette.Hex(0xBFE3F5),
            Prop.Gloves => Palette.Hex(0xCFE8B8),
            Prop.Duster => Palette.Hex(0xF6D9B0),
            Prop.Near or Prop.Light => Palette.Hex(0xB7A5E0),
            _ => Palette.Hex(0xF2A98A),
        };
        protected override void Icon(Prop move) => _set.Icon(move);
        protected override void Icon(ShadowEnding ending) => _set.Icon(ending);
        protected override void Broken() {
            _pen.Circle(0, 0, 50, Palette.Cream);
            _pen.Circle(0, 0, 44, Palette.Hex(0xBFE3E0));
            Frame f = _pen.F;
            _pen.F = f.Move(0, -6, 0, 0.56f);
            _set.Head(1f, ParcelSprites.Mood.Cross);
            _pen.F = f;
        }

        private readonly ShadowSprites _set;
        private readonly Thing _boot, _gloves, _duster, _lamp, _mouse, _cat, _cheese;
        private readonly Grip _lampGrip, _mouseGrip;
        private readonly Grip[] _props;
        private readonly Soft _light, _peek, _dawn;
    }
}
