using System;
using Microsoft.Xna.Framework;
using Mood = GameProject.PortraitSprites.Mood;

namespace GameProject {
    /// <summary>A family in front of a camera. The rules live in <see cref="Portrait"/>.</summary>
    public partial class PortraitStage : PuzzleStage<Portrait, Pose, PortraitEnding> {
        public PortraitStage(Kit kit) : base(kit, kit.Save.Portrait, Portrait.New) {
            _set = new PortraitSprites(_pen, _art);
            _horn = Add();
            _rattle = Add();
            _bone = Add();
            _cheese = Add();
            _mouse = Add();
            _dog = Add();
            _lids = Add(60f, 13f);
            _dusk = Add(12f, 7f);
            _turn = Add(70f, 12f);
            _photo = Add(120f, 13f);

            _hornGrip = new Grip {
                At = () => _horn.At(_floor) - new Vector2(-6f, 22f), Half = new Vector2(76f, 58f), Click = Pose.Honk, Pull = d => d.Length() > 50f ? Pose.Honk : null,
            };
            _rattleGrip = new Grip {
                At = () => _rattle.At(_floor) - new Vector2(0f, 25f), Half = new Vector2(52f, 80f), Can = () => _shown.CanUse(Pose.Rattle), Drops = [Pose.Rattle], Hint = Pose.Rattle,
                Draw = () => { _pen.F = _pen.F.Move(0f, -25f); _set.Rattle(); }, Tap = () => { Poke(_rattle); _sounds.Spark(); },
            };
            _boneGrip = new Grip {
                At = () => _bone.At(_floor), Half = new Vector2(72f, 56f), Can = () => _shown.CanUse(Pose.Bone), Drops = [Pose.Bone, Pose.BoneBaby], Hint = Pose.Bone,
                Draw = _set.Bone, Tap = () => { Poke(_bone); _sounds.Tick(); },
            };
            _cheeseGrip = new Grip {
                At = () => _cheese.At(_floor) - new Vector2(0f, 30f), Half = new Vector2(70f, 56f), Can = () => _shown.CanUse(Pose.Cheese), Drops = [Pose.Cheese, Pose.CheeseDog], Hint = Pose.Cheese,
                Draw = () => { _pen.F = _pen.F.Move(0f, -30f); _set.Cheese(); }, Tap = () => { Poke(_cheese); _sounds.Pop(0.2f); },
            };
            _kidGrip = new Grip {
                At = () => Spot(KidX, 160f), Half = new Vector2(80f, 160f), Rub = Pose.Tickle, Hint = Pose.Tickle, Finger = p => Spot(KidX + MathF.Sin(p * 16f) * 44f, 140f),
                Tap = () => { Poke(_kidGrip); _sounds.Boing(0.6f); },
            };
            _cameraGrip = new Grip {
                At = () => Spot(CameraX, 330f), Half = new Vector2(112f, 150f), Click = Pose.Snap, Pull = d => d.X < -120f || d.X > 90f ? Pose.Selfie : d.Y > 90f ? Pose.Snap : null,
            };
            Begin(
                _hornGrip, _rattleGrip, _boneGrip, _cheeseGrip, _cameraGrip, _kidGrip,
                // A mouse on the camera doesn't like it, so it's not worth showing then.
                new Grip { At = () => _horn.At(_floor), Half = Vector2.Zero, Can = () => _shown.Mouse == 0, Hint = Pose.Honk, Finger = p => _horn.At(_floor) + new Vector2(-40f, -40f + 24f * MathF.Sin(p * MathF.PI)) },
                Someone(GrandpaX, 170f, new Vector2(125f, 175f), () => _sounds.SnoreIn()),
                Someone(BabyX, 120f, new Vector2(66f, 125f), () => _sounds.Shriek(0.5f)),
                Someone(DogX, 80f, new Vector2(105f, 90f), () => _sounds.Ribbit(-0.3f))
            );
        }
        private Grip Someone(float x, float y, Vector2 half, Action sound) => new() { At = () => Spot(x, y), Half = half, Tap = () => { Poke(x); sound(); } };

        protected override void Settle() {
            _flash = _squeeze = 0f;
            _isOut = false;
            _lids.Target = _shown.Wake switch { 0 => 1f, 1 => 0.75f, 2 => 0.45f, _ => 0f };
            _dusk.Target = _end == PortraitEnding.Underexposed ? 1f : 0.8f * _shown.Time / Portrait.Length;
            _turn.Target = _end == PortraitEnding.Selfie ? 1f : 0f;
            _photo.Target = HasPhoto ? 1f : 0f;
            _horn.Go(190f, ShelfY);
            _rattle.Go(345f, ShelfY + 32f);
            _bone.Go(490f, ShelfY + 26f);
            _cheese.Go(645f, ShelfY + 2f);
            _mouse.Go(CameraX + 10f, 442f);
            if (_shown.Mouse == 0) _mouse.Put(1180f, 0f);
            _dog.Go(DogX, 0f);
            switch (_end) {
                case PortraitEnding.JumpScare: _mouse.Go(GrandpaX, 352f); break;
                case PortraitEnding.CutTheCheese: _dog.Go(DogX - 20f, 0f); break;
            }
        }
        private bool HasPhoto => _end is PortraitEnding.PicturePerfect or PortraitEnding.NapShot or PortraitEnding.PhotoBawl or PortraitEnding.TailEnd or PortraitEnding.TongueTied or PortraitEnding.LookAway or PortraitEnding.Selfie;

        protected override void Trail(float dt) {
            if (_dusk.Moving) _skyIsOld = true;
            _flash = MathF.Max(0f, _flash - dt * 2.2f);
            if (_end == PortraitEnding.CutTheCheese) {
                for (int i = 0; i < Times(9f, dt); i++) _particles.Add(Spot(Particles.Range(140f, 860f), Particles.Range(30f, 90f)), new Vector2(Particles.Range(-30f, 30f), -80f), 2.2f, Particles.Range(14f, 26f), new Color(Palette.Hex(0xA9C765), 0.7f), 0f, 0f, 14f);
            } else if (_end == PortraitEnding.PicturePerfect) {
                for (int i = 0; i < Times(5f, dt); i++) _particles.Add(Spot(Particles.Range(120f, 960f), 1000f), new Vector2(Particles.Range(-30f, 30f), 90f), 2.4f, 10f, i % 2 == 0 ? Palette.LavaHot : Palette.Hex(0xF27CA8));
            }
        }

        protected override (Vector2 At, float Radius) Target(Pose move) => move switch {
            Pose.Rattle or Pose.BoneBaby => (Spot(BabyX, 150f), 78f),
            Pose.Cheese => (Spot(CameraX + 6f, 458f), 84f),
            _ => (Spot(DogX + 26f, 90f), 98f),
        };
        private Vector2 Spot(float x, float height) => new(x, _floor - height);
        private const float GrandpaX = 190f, BabyX = 398f, KidX = 566f, DogX = 744f, CameraX = 952f, ShelfY = 770f;

        protected override string Title => "SAY CHEESE";
        protected override string Goal => "Everyone has to look good. All at once.";
        protected override float Pause(PortraitEnding ending) => ending == PortraitEnding.PicturePerfect ? 2f : 1.6f;
        protected override PortraitEnding? End(Portrait state) => state.End;
        protected override bool CanUse(Portrait state, Pose move) => state.End == null && state.CanUse(move);
        protected override bool IsGood(PortraitEnding ending) => ending == PortraitEnding.PicturePerfect;
        protected override (string Name, string Line) Text(PortraitEnding ending) => (PortraitEndings.Name(ending), PortraitEndings.Line(ending));
        protected override Color ColorOf(Pose move) => move switch {
            Pose.Honk => Palette.Hex(0xBFE3F5),
            Pose.Rattle => Palette.Hex(0xFFD98A),
            Pose.Bone or Pose.BoneBaby => Palette.Hex(0xE58A6B),
            Pose.Cheese or Pose.CheeseDog => Palette.Hex(0xB7A5E0),
            Pose.Tickle => Palette.Hex(0xCFE8B8),
            _ => Palette.Hex(0xF6D9B0),
        };
        protected override void Icon(Pose move) => _set.Icon(move);
        protected override void Icon(PortraitEnding ending) => _set.Icon(ending);
        protected override void Broken() {
            _pen.Circle(0, 0, 50, Palette.Cream);
            _pen.Circle(0, 0, 44, Palette.Hex(0xBFE3E0));
            Frame f = _pen.F;
            PushRound(f.Origin, 44f * f.Scale);
            _pen.F = f.Move(0, -104, 0, 0.54f);
            _set.Baby(0.3f, Mood.Upset, false, false, Vector2.Zero);
            _pen.Sb.PopClip();
            _pen.F = f;
        }

        private readonly PortraitSprites _set;
        private readonly Thing _horn, _rattle, _bone, _cheese, _mouse, _dog;
        private readonly Grip _hornGrip, _rattleGrip, _boneGrip, _cheeseGrip, _kidGrip, _cameraGrip;
        private readonly Soft _lids, _dusk, _turn, _photo;
    }
}
