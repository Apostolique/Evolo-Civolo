using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>A campsite at night. The rules live in <see cref="Honeymoon"/>.</summary>
    public partial class HoneymoonStage : PuzzleStage<Honeymoon, Romance, HoneymoonEnding> {
        public HoneymoonStage(Kit kit) : base(kit, kit.Save.Honeymoon, Honeymoon.New) {
            _set = new HoneymoonSprites(_pen, _art);
            _groom = Add();
            _bride = Add();
            _can = Add();
            _bucket = Add();
            _sweet = Add();
            _sock = Add();
            _frog = Add();
            _light = Add(160f, 20f);
            _fire = Add(60f, 11f);
            _full = Add(120f, 12f);
            _moon = Add(20f, 9f);
            _dawn = Add(8f, 6f);
            _fat = Add(120f, 9f);

            _lightGrip = new Grip { At = () => LightAt, Half = new Vector2(85f, 120f), Click = Romance.Light, Hint = Romance.Light };
            _canGrip = new Grip { At = () => _can.At(_floor) - new Vector2(0f, 52f), Half = new Vector2(52f, 75f), Can = () => !_shown.CanIsGone, Drops = [Romance.Can, Romance.Toast], Draw = () => { _pen.F = _pen.F.Move(0, -52); _set.Can(); }, Hint = Romance.Can };
            _bucketGrip = new Grip { At = () => _bucket.At(_floor) - new Vector2(0f, 46f), Half = new Vector2(62f, 66f), Drops = [Romance.Fill, Romance.Douse, Romance.Splash, Romance.Short], Draw = () => { _pen.F = _pen.F.Move(0, -46); _set.Bucket(_shown.BucketIsFull); }, Hint = Romance.Fill };
            var fullHint = new Grip { At = () => _bucket.At(_floor) - new Vector2(0f, 46f), Half = Vector2.Zero, Can = () => _shown.BucketIsFull, Hint = Romance.Splash };
            _sweetGrip = new Grip { At = () => _sweet.At(_floor), Half = new Vector2(70f, 60f), Drops = [Romance.Frog, Romance.Treat], Draw = _set.Marshmallow, Hint = Romance.Frog };
            _sockGrip = new Grip { At = () => Spot(CamperX - 180f, 168f), Half = new Vector2(62f, 76f), Can = () => _shown.Barefoot == 0 && !_shown.IsWrapped, Pull = p => p.Length() > 110f && p.Y < 40f ? Romance.Sock : null, Hint = Romance.Sock, Finger = p => Spot(CamperX - 185f - 30f * p, 190f + 110f * p) };
            var frogGrip = new Grip { At = () => _frog.At(_floor) - new Vector2(0f, 50f), Half = new Vector2(80f, 60f), Tap = () => { Poke(_frog); _sounds.Ribbit(); } };
            var loveGrip = new Grip { At = () => (_groom.At(_floor) + _bride.At(_floor)) * 0.5f, Half = new Vector2(110f, 80f), Tap = () => { Poke(_groom); _sounds.Buzz(0.9f); } };
            var camperGrip = new Grip { At = () => Spot(CamperX + 60f, 230f), Half = new Vector2(110f, 130f), Tap = () => { Poke(_set); _sounds.SnoreIn(); } };
            Begin(_lightGrip, _canGrip, _bucketGrip, _sweetGrip, _sockGrip, loveGrip, frogGrip, camperGrip, fullHint);
        }

        protected override void Settle() {
            Honeymoon s = _shown;
            Vector2 at = _places[Math.Min(s.Place, _places.Length - 1)];
            _groom.Go(at.X - 58f, at.Y - 14f);
            _bride.Go(at.X + 58f, at.Y + 22f);
            _can.Go(CoolerX, 76f);
            _bucket.Go(338f, -46f);
            _sweet.Go(556f, 42f);
            _sock.Go(CamperX - 182f, 168f);
            _frog.Go(PondX + 8f, 14f);
            _light.Target = s.LightIsOn ? 1f : 0f;
            _fire.Target = s.FireOut == 0 ? 1f : 0f;
            _full.Target = s.Chewing * 0.5f;
            _moon.Target = s.Time / (float)Honeymoon.Length;
            _dawn.Target = _end == HoneymoonEnding.HoneymoonsOver ? 1f : 0f;
            _fat.Target = _end == HoneymoonEnding.ThreesACrowd ? 1f : 0f;

            switch (_end) {
                case HoneymoonEnding.LoveAtFirstBite:
                    _groom.Go(Toe.X - 62f, Toe.Y + 34f, 0.15f);
                    _bride.Go(Toe.X + 62f, Toe.Y + 42f, -0.15f);
                    break;
                case HoneymoonEnding.BrightLights:
                    _groom.Go(840f, 760f);
                    _bride.Go(930f, 830f);
                    break;
                case HoneymoonEnding.OldFlames:
                    _groom.Go(446f, -22f);
                    _bride.Go(720f, -18f);
                    break;
                case HoneymoonEnding.BugOff:
                    _groom.Go(446f, 6f, 2.9f);
                    _bride.Go(790f, 12f, 3.3f);
                    break;
                case HoneymoonEnding.ColdFeet:
                    _groom.Go(Toe.X - 78f, Toe.Y + 16f);
                    _bride.Go(Toe.X + 40f, Toe.Y + 92f);
                    break;
                case HoneymoonEnding.HoneymoonsOver:
                    _groom.Go(at.X - 58f, at.Y - 12f, -0.1f);
                    _bride.Go(at.X + 40f, at.Y - 2f, -0.15f);
                    break;
            }
        }

        protected override void Trail(float dt) {
            _flash = MathF.Max(0f, _flash - dt * 2f);
            if (_fire.Value > 0.5f) for (int i = 0; i < Times(3f, dt); i++) _particles.Add(Spot(FireX + Particles.Range(-24f, 24f), 80f), new Vector2(Particles.Range(-25f, 25f), -130f), 1.3f, 4f, Palette.LavaHot);
            else for (int i = 0; i < Times(4f, dt); i++) _particles.Add(Spot(FireX + Particles.Range(-20f, 20f), 40f), new Vector2(Particles.Range(-15f, 15f), -80f), 1.8f, 11f, new Color(Palette.Hex(0xC9C6D6), 0.45f), 0f, 0f, 15f);
            if (_end == HoneymoonEnding.MoodLighting) for (int i = 0; i < Times(4f, dt); i++) _particles.Add(LightAt, new Vector2(Particles.Range(-200f, 200f), Particles.Range(-260f, 60f)), 0.5f, 5f, Palette.LavaHot, 700f);
            if (_end == HoneymoonEnding.OldFlames) for (int i = 0; i < Times(5f, dt); i++) _particles.Add((i % 2 == 0 ? _groom : _bride).At(_floor), new Vector2(Particles.Range(-15f, 15f), -90f), 1.3f, 9f, new Color(Palette.Hex(0x9A8FA8), 0.6f), 0f, 0f, 12f);
            if (_end == HoneymoonEnding.ColdShower) for (int i = 0; i < Times(9f, dt); i++) _particles.Add(Spot(CamperX + Particles.Range(20f, 160f), 300f), new Vector2(0f, 60f), 0.7f, 6f, Palette.Hex(0x6FC3F0), 800f);
        }

        protected override (Vector2 At, float Radius) Target(Romance move) => move switch {
            Romance.Can => (Spot(TentX - 10f, 170f), 92f),
            Romance.Toast or Romance.Douse => (Spot(FireX, 66f), 86f),
            Romance.Fill => (Spot(PondX, 14f), 92f),
            Romance.Frog => (Spot(PondX + 20f, 66f), 84f),
            Romance.Short => (LightAt, 92f),
            _ => (Spot(CamperX + 98f, 300f), 88f),
        };
        private Vector2 Spot(float x, float height) => new(x, _floor - height);
        private Vector2 LightAt => Spot(LightX, 600f);
        private static Vector2 Toe => new(CamperX + HoneymoonSprites.Toe.X, HoneymoonSprites.Toe.Y + 6f);
        private const float PondX = 176f, FireX = 448f, TentX = 352f, CamperX = 806f, CoolerX = 1000f, LightX = 950f;
        /// <summary>Where the two of them stop, with the height from the floor.</summary>
        private static readonly Vector2[] _places = [new(172f, 800f), new(200f, 410f), new(430f, 430f), new(606f, 420f), new(860f, 600f)];

        protected override string Title => "LOVE BITES";
        protected override string Goal => "Find the newlyweds a dinner for two.";
        protected override float Pause(HoneymoonEnding ending) => ending == HoneymoonEnding.LoveAtFirstBite ? 2f : 1.4f;
        protected override HoneymoonEnding? End(Honeymoon state) => state.End;
        protected override bool CanUse(Honeymoon state, Romance move) => state.CanUse(move);
        protected override bool IsGood(HoneymoonEnding ending) => ending == HoneymoonEnding.LoveAtFirstBite;
        protected override (string Name, string Line) Text(HoneymoonEnding ending) => (HoneymoonEndings.Name(ending), HoneymoonEndings.Line(ending));
        protected override Color ColorOf(Romance move) => move switch {
            Romance.Light => Palette.Hex(0x5B4FB0),
            Romance.Can => Palette.Hex(0xF2C14E),
            Romance.Toast => Palette.Hex(0x8C2B3F),
            Romance.Fill => Palette.Hex(0x2F7FB0),
            Romance.Douse => Palette.Hex(0x35508A),
            Romance.Frog => Palette.Hex(0xF27CA8),
            Romance.Treat => Palette.Hex(0xC9583F),
            Romance.Sock => Palette.Hex(0x2F9A7C),
            _ => Palette.Hex(0xBFE3E0),
        };
        protected override void Icon(Romance move) => _set.Icon(move);
        protected override void Icon(HoneymoonEnding ending) => _set.Icon(ending);
        protected override void Broken() {
            _pen.Circle(0, 0, 50, Palette.Cream);
            _pen.Circle(0, 0, 44, Palette.Hex(0xBFE3E0));
            Frame f = _pen.F;
            _pen.F = f.Move(-4, -8, 0, 0.62f);
            _set.Mosquito(0f, true, HoneymoonSprites.Bug.Shocked);
            _pen.F = f;
        }

        private readonly HoneymoonSprites _set;
        private readonly Thing _groom, _bride, _can, _bucket, _sweet, _sock, _frog;
        private readonly Soft _light, _fire, _full, _moon, _dawn, _fat;
        private readonly Grip _lightGrip, _canGrip, _bucketGrip, _sweetGrip, _sockGrip;
        private float _flash;
    }
}
