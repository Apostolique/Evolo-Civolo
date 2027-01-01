using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>A cell that fills up with tears. The rules live in <see cref="Prison"/>.</summary>
    public partial class PrisonStage : PuzzleStage<Prison, Sob, PrisonEnding> {
        public PrisonStage(Kit kit) : base(kit, kit.Save.Prison, Prison.New) {
            _set = new PrisonSprites(_pen, _art);
            _man = Add();
            _guard = Add();
            _rat = Add();
            _bowl = Add();
            _ball = Add();
            _water = Add(16f, 6.5f);
            _door = Add(90f, 12f);
            _dawn = Add(14f, 8f);

            _hair = new Grip {
                At = () => NoseAt, Half = new Vector2(46f, 46f), Can = () => _shown.CanUse(Sob.Hair), Hint = Sob.Hair, Tap = () => Greet(_man),
                Pull = by => by.Length() > 150f ? Sob.Hair : null, Finger = p => NoseAt + new Vector2(70f, 120f) * p,
            };
            _feather = new Grip {
                At = () => Spot(FeatherX + 8f, BunkY + 74f), Half = new Vector2(56f, 60f), Can = () => _shown.CanUse(Sob.Feather), Hint = Sob.Feather, Drops = [Sob.Feather],
                Draw = () => { _pen.F = _pen.F.Move(-10f, -50f, 0f, 1.3f); _set.Feather(false); }, Finger = p => Vector2.Lerp(Spot(FeatherX + 8f, BunkY + 74f), FaceAt, p),
            };
            _photo = new Grip {
                At = () => Spot(PhotoX, PhotoY), Half = new Vector2(64f, 76f), Can = () => _shown.CanUse(Sob.Photo), Hint = Sob.Photo, Drops = [Sob.Photo, Sob.Mom],
                Draw = () => _set.Photo(false), Finger = p => Vector2.Lerp(Spot(PhotoX, PhotoY), FaceAt, p),
            };
            _onion = new Grip {
                At = () => BowlAt - new Vector2(0f, 62f), Half = new Vector2(66f, 66f), Can = () => _shown.CanUse(Sob.Onion), Hint = Sob.Onion, Drops = [Sob.Onion, Sob.Sting],
                Draw = () => { _pen.F = _pen.F.Move(0f, -34f, 0f, 1.15f); _set.Onion(); }, Finger = p => Vector2.Lerp(BowlAt - new Vector2(0f, 62f), FaceAt, p),
            };
            _iron = new Grip {
                At = () => _ball.At(_floor) - new Vector2(0f, 50f), Half = new Vector2(62f, 66f), Can = () => _shown.CanUse(Sob.Toe), Hint = Sob.Toe, Drops = [Sob.Toe, Sob.Plug, Sob.Bowl],
                Draw = () => { _pen.F = _pen.F.Move(0f, -48f); _set.Ball(); }, Finger = p => Vector2.Lerp(_ball.At(_floor) - new Vector2(0f, 50f), Target(Sob.Toe).At, p) - new Vector2(0f, 120f * Hop(p)),
            };
            _plug = new Grip {
                At = () => Spot(DrainX, 50f), Half = new Vector2(66f, 70f), Can = () => _shown.CanUse(Sob.Unplug), Hint = Sob.Unplug,
                Pull = by => by.Length() > 130f ? Sob.Unplug : null, Finger = p => Spot(DrainX - 110f * p, 50f + 60f * p),
            };
            _key = new Grip {
                At = () => RatAt + new Vector2(20f, -46f), Half = new Vector2(70f, 64f), Can = () => _shown.CanUse(Sob.Unlock), Hint = Sob.Unlock, Drops = [Sob.Unlock, Sob.Door],
                Draw = () => { _pen.F = _pen.F.Move(-8f, -12f, 0f, 1.3f); _set.Key(); }, Finger = p => Vector2.Lerp(RatAt, Target(Sob.Unlock).At, p),
            };
            _thief = new Grip {
                At = () => RatAt + new Vector2(0f, -46f), Half = new Vector2(64f, 64f), Can = () => _shown.CanUse(Sob.Rat), Hint = Sob.Rat, Drops = [Sob.Rat], Tap = () => Greet(_rat),
                Draw = () => { _pen.F = _pen.F.Move(0f, -46f); _set.Rat(_time, PrisonSprites.Mood.Happy, false, false); }, Finger = p => Vector2.Lerp(RatAt, Target(Sob.Rat).At, p),
            };
            Begin(_hair, _key, _thief, _onion, _feather, _photo, _iron, _plug,
                Taps(_man, () => ManAt - new Vector2(0f, 110f), new Vector2(76f, 116f)),
                Taps(_guard, () => _guard.At(_floor) - new Vector2(0f, 110f), new Vector2(86f, 120f)),
                Taps(_rat, () => RatAt + new Vector2(0f, -46f), new Vector2(64f, 64f)),
                Taps(_bowl, () => BowlAt - new Vector2(0f, 30f), new Vector2(76f, 50f)),
                Taps(_ball, () => _ball.At(_floor) - new Vector2(0f, 50f), new Vector2(60f, 60f)),
                Taps("bunk", () => Spot(140f, BunkY + 40f), new Vector2(110f, 70f)),
                Taps("photo", () => Spot(PhotoX, PhotoY), new Vector2(64f, 76f)),
                Taps("door", () => Spot(DoorX, HallY + 140f), new Vector2(50f, 140f)),
                Taps("moon", () => Spot(WindowX, WindowY + 110f), new Vector2(130f, 110f)));
        }
        private Grip Taps(object who, Func<Vector2> at, Vector2 half) => new() { At = at, Half = half, Tap = () => Greet(who) };
        private void Greet(object who) {
            Poke(who);
            if (who == _man) _sounds.Boing(-0.2f);
            else if (who == _guard) _sounds.Cluck(-0.6f);
            else if (who == _rat) _sounds.Beep(0.7f);
            else if (who == _ball) _sounds.Bong();
            else if (who == _bowl) _sounds.Ding();
            else if (who is "door") _sounds.Thud();
            else if (who is "moon") _sounds.Shine();
            else _sounds.Pop();
        }

        /// <summary>How high the water is for a level. The rat reaches the hatch from the third one.</summary>
        private static float HeightOf(int level) => level switch { 0 => 0f, 1 => 170f, 2 => 370f, 3 => 520f, _ => 752f };
        private float Water => MathF.Max(0f, _water.Value);
        /// <summary>He floats with his head out, as far as the chain goes.</summary>
        private float ManFloat => MathF.Min(MathF.Max(0f, Water - 150f), _shown.IsFree ? 2000f : ChainLength);
        private Vector2 ManAt => Spot(_man.X.Value, _man.Y.Value + ManFloat + (Water > 20f ? MathF.Sin(_time * 2f) * 5f : 0f));
        private Vector2 RatAt => Spot(_rat.X.Value, _rat.Y.Value + Water + (Water > 20f ? MathF.Sin(_time * 2.3f + 1f) * 5f - 8f : 0f));
        private Vector2 TinAt => Spot(RatX, Water + (Water > 20f ? MathF.Sin(_time * 2.3f + 1f) * 5f - 8f : 0f));
        private Vector2 BowlAt => Spot(_bowl.X.Value, Water + (Water > 20f ? MathF.Sin(_time * 1.8f + 2f) * 5f - 14f : 0f));
        private Frame ManFrame => new(ManAt - new Vector2(0f, Poked(_man)), _man.A.Value, ManScale);
        private Vector2 FaceAt => ManFrame.At(0f, 114f);
        private Vector2 NoseAt => ManFrame.At(PrisonSprites.Nose.X + 13f, PrisonSprites.Nose.Y - 6f);

        protected override void Settle() {
            _water.Target = HeightOf(_shown.Level);
            _door.Target = 0f;
            _dawn.Target = _end == PrisonEnding.RiseAndShine ? 1f : 0f;
            _man.Go(_shown.IsPlugged && _shown.Level > 0 ? 372f : ManX, 0f);
            _guard.Go(GuardX, HallY);
            _rat.Go(RatX, 0f);
            _bowl.Go(BowlX, 0f);
            _ball.Go(_shown.IsPlugged ? DrainX : BallX, 0f);
            switch (_end) {
                case PrisonEnding.SmoothSailing:
                    _man.Go(WindowX, 0f);
                    _bowl.Go(WindowX, 0f);
                    break;
                case PrisonEnding.Anchored:
                    _man.Go(DrainX - 20f, 0f);
                    break;
                case PrisonEnding.SmellARat:
                    _rat.Go(DoorX + 14f, HatchY - 26f - HeightOf(_shown.Level));
                    break;
                case PrisonEnding.Flushed:
                    _water.Target = 0f;
                    _man.Go(DrainX, -96f);
                    _ball.Go(DrainX - 190f, 0f);
                    break;
                case PrisonEnding.ShoulderToCryOn:
                    _door.Target = 1f;
                    _guard.Go(_man.X.Target + 92f, MathF.Max(0f, HeightOf(_shown.Level) - 150f));
                    break;
                case PrisonEnding.OpenDoorPolicy:
                    _door.Target = 1f;
                    _guard.Go(DoorX + 36f, HallY);
                    _man.Go(636f, 0f);
                    break;
                case PrisonEnding.ChainReaction:
                    _man.Go(DoorX - 96f, HallY + 116f, MathF.PI / 2f);
                    _ball.Go(GuardX - 20f, HallY);
                    _guard.Go(GuardX + 62f, HallY);
                    break;
            }
        }

        protected override void Trail(float dt) {
            _gulp = MathF.Max(0f, _gulp - dt);
            if (_cries > 0f || _end is PrisonEnding.ShoulderToCryOn or PrisonEnding.SmoothSailing) {
                _cries -= dt;
                Frame man = _end == PrisonEnding.SmoothSailing ? SailFrame : ManFrame;
                bool sails = _end == PrisonEnding.SmoothSailing;
                Tears(man, 0f, sails ? 24f : 130f, sails ? 0.5f : 1f, dt);
                if (_end == PrisonEnding.ShoulderToCryOn) Tears(new Frame(_guard.At(_floor), 0f, ManScale), -17f, 130f, 1f, dt);
            }
            if (_shown.Blind > 0 && _end == null) Tears(new Frame(_guard.At(_floor), 0f, ManScale), -17f, 16f, 0.5f, dt);
            if (_end == PrisonEnding.Anchored) for (int i = 0; i < Times(5f, dt); i++) _particles.Add(FaceAt + new Vector2(Particles.Range(-10f, 26f), 10f), new Vector2(Particles.Range(-16f, 16f), -130f), 0.55f, 9f, Palette.Ice);
        }
        /// <summary>A fountain out of each eye.</summary>
        private void Tears(Frame who, float x, float perSecond, float speed, float dt) {
            for (int i = 0; i < Times(perSecond, dt); i++) {
                bool left = Particles.Range(0f, 1f) < 0.5f;
                Vector2 at = who.At(x + (left ? 0f : 17f), 122f);
                _particles.Add(at, new Vector2((left ? -1f : 1f) * Particles.Range(90f, 210f), Particles.Range(-420f, -300f)) * speed, 0.75f, 9f, i % 3 == 0 ? Palette.Ice : Palette.WaterLight, 1100f * speed);
            }
        }

        protected override (Vector2 At, float Radius) Target(Sob move) => move switch {
            Sob.Toe => (ManFrame.At(8f, 8f), 58f),
            Sob.Plug => (Spot(DrainX, 16f), 66f),
            Sob.Bowl or Sob.Door => (Spot(DoorX - 30f, HallY + 110f), 104f),
            Sob.Mom or Sob.Sting => (_guard.At(_floor) - new Vector2(0f, 130f), 104f),
            Sob.Rat => (Spot(DoorX, HatchY), 84f),
            Sob.Unlock => (ManFrame.At(-8f, 20f), 84f),
            _ => (FaceAt, 92f),
        };
        private Vector2 Spot(float x, float height) => new(x, _floor - height);
        private const float ManScale = 1.5f, ChainLength = 218f, CellRight = 800f;
        private const float ManX = 322f, BallX = 168f, DrainX = 474f, BowlX = 612f, RatX = 734f, DoorX = 820f, GuardX = 972f, HallY = 380f, HatchY = HallY + 186f;
        private const float BunkY = 190f, FeatherX = 196f, PhotoX = 480f, PhotoY = 476f, WindowX = 236f, WindowY = 730f, HookX = 884f, HookY = 640f;

        protected override string Title => "CRY ME A RIVER";
        protected override string Goal => "The way out is up. He'll have to cry a lot.";
        protected override float Pause(PrisonEnding ending) => ending == PrisonEnding.SmoothSailing ? 2f : 1.4f;
        protected override PrisonEnding? End(Prison state) => state.End;
        protected override bool CanUse(Prison state, Sob move) => state.End == null && state.CanUse(move);
        protected override bool IsGood(PrisonEnding ending) => ending == PrisonEnding.SmoothSailing;
        protected override (string Name, string Line) Text(PrisonEnding ending) => (PrisonEndings.Name(ending), PrisonEndings.Line(ending));
        protected override Color ColorOf(Sob move) => move switch {
            Sob.Toe or Sob.Plug or Sob.Unplug or Sob.Bowl => Palette.Hex(0xBFD3F0),
            Sob.Feather or Sob.Hair => Palette.Hex(0xF9D9A8),
            Sob.Photo or Sob.Mom => Palette.Hex(0xF5B7D0),
            Sob.Onion or Sob.Sting => Palette.Hex(0xBFE5B8),
            _ => Palette.Hex(0xCDBDF2),
        };
        protected override void Icon(Sob move) => _set.Icon(move);
        protected override void Icon(PrisonEnding ending) => _set.Icon(ending);
        protected override void Broken() {
            _pen.Circle(0, 0, 50, Palette.Cream);
            _pen.Circle(0, 0, 44, Palette.Hex(0xBFD3F0));
            Frame f = _pen.F;
            _pen.F = f.Move(-3, -98, 0, 0.92f);
            _set.Man(_time, PrisonSprites.Mood.Sad, null, 0f);
            _pen.F = f;
        }

        private readonly PrisonSprites _set;
        private readonly Grip _hair, _feather, _photo, _onion, _iron, _plug, _key, _thief;
        /// <summary>How high they are is counted from where they float.</summary>
        private readonly Thing _man, _rat, _bowl;
        private readonly Thing _guard, _ball;
        private readonly Soft _water, _door, _dawn;
        /// <summary>How long he keeps crying, and how long the drain keeps drinking.</summary>
        private float _cries, _gulp;
    }
}
