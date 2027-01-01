using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>The way to the gold, under a light that takes colors away. The rules live in <see cref="Rainbow"/>.</summary>
    public partial class RainbowStage : PuzzleStage<Rainbow, Shine, RainbowEnding> {
        public RainbowStage(Kit kit) : base(kit, kit.Save.Rainbow, Rainbow.New) {
            _set = new RainbowSprites(_pen, _art);
            _man = Add();
            _sun = Add();
            _key = Add();
            _can = Add();
            _arc = Add(26f, 9f);
            _paint = Add(40f, 11f);
            _night = Add(20f, 9f);
            for (int i = 0; i < _seen.Length; i++) _seen[i] = Add(110f, 18f);

            _cloudGrip = new Grip { At = () => Spot(CloudX, CloudY), Half = new Vector2(150f, 90f), Rub = Shine.Rain, Tap = () => { Poke(_arc); _sounds.Pop(-0.2f); }, Hint = Shine.Rain, Finger = p => Spot(CloudX + MathF.Sin(p * 14f) * 70f, CloudY) };
            _sunGrip = new Grip { At = () => _sun.At(_floor), Half = new Vector2(110f, 110f), Can = () => _shown.Light != Hue.None, Pull = p => p.Length() > 110f ? Shine.Clear : null, Hint = Shine.Clear, Finger = p => _sun.At(_floor) + new Vector2(160f * p, 60f * p) };
            _paintGrip = new Grip { At = () => _can.At(_floor) - new Vector2(0f, 46f), Half = new Vector2(62f, 66f), Can = () => !_shown.PaintIsGone, Drops = [Shine.Dragon, Shine.Gate, Shine.Him], Draw = () => { _pen.F = _pen.F.Move(0, -46); _set.Paint(true); }, Hint = Shine.Gate, Finger = p => Vector2.Lerp(Spot(PaintX, 20f), Spot(GateX, Path + 90f), p) };
            _keyGrip = new Grip { At = () => _key.At(_floor) - new Vector2(0f, 12f), Half = new Vector2(64f, 54f), Can = () => _shown.CanUse(Shine.Key), Click = Shine.Key, Pull = p => p.Length() > 60f ? Shine.Key : null, Hint = Shine.Key };
            _manGrip = new Grip { At = () => _man.At(_floor) - new Vector2(0f, 84f), Half = new Vector2(56f, 100f), Can = () => !_shown.IsGoing, Click = Shine.Go, Pull = p => p.X > 70f ? Shine.Go : null, Hint = Shine.Go, Finger = p => _man.At(_floor) + new Vector2(110f * p, -84f) };
            var walkGrip = new Grip { At = () => _man.At(_floor) - new Vector2(0f, 84f), Half = new Vector2(50f, 95f), Can = () => _shown.IsGoing, Tap = () => { Poke(_man); _sounds.Pop(0.4f); } };
            var dragonGrip = new Grip { At = () => Spot(DragonX, Path + 110f), Half = new Vector2(95f, 120f), Can = () => _shown.Light != Hue.Red, Tap = () => { Poke(_set); _sounds.Roar(); } };
            var gateGrip = new Grip { At = () => Spot(GateX, Path + 110f), Half = new Vector2(75f, 120f), Tap = () => { Poke(_paint); _sounds.Thud(0.3f); } };
            var trollGrip = new Grip { At = () => Spot(TrollX, Path + 110f), Half = new Vector2(80f, 120f), Can = () => _shown.Light != Hue.Yellow, Tap = () => { Poke(_night); _sounds.Ribbit(-0.9f); } };
            var potGrip = new Grip { At = () => Spot(PotX, Path + 60f), Half = new Vector2(70f, 75f), Can = () => _shown.Light != Hue.Yellow, Tap = () => { Poke(_can); _sounds.Ding(); } };
            var shineGrip = new Grip { At = () => _sun.At(_floor), Half = new Vector2(110f, 110f), Can = () => _shown.Light == Hue.None, Tap = () => { Poke(_sun); _sounds.Shine(); } };
            Grip red = Stripe(Shine.Red), yellow = Stripe(Shine.Yellow), green = Stripe(Shine.Green), blue = Stripe(Shine.Blue);
            _stripes = [red, yellow, green, blue];
            Begin(_cloudGrip, red, yellow, green, blue, _sunGrip, _paintGrip, _keyGrip, _manGrip, walkGrip, dragonGrip, gateGrip, trollGrip, potGrip, shineGrip);
        }
        private Grip Stripe(Shine move) {
            Hue hue = Rainbow.HueOf(move);
            return new Grip { At = () => KnobAt(hue), Half = new Vector2(58f, 54f), Can = () => _shown.Has(hue), Drops = [move], Draw = () => _set.Glass(RainbowSprites.ColorOf(hue)), Hint = move, Finger = p => Vector2.Lerp(KnobAt(hue), _sun.At(_floor), p) };
        }

        protected override void Settle() {
            Rainbow s = _shown;
            _mood = RainbowSprites.Mood.Calm;
            _man.Go(_places[s.Place], s.Place == Rainbow.AtRiver ? Bed : Path);
            _sun.Go(138f, 930f - 26f * s.Time);
            _key.Go(KeyX, Bed);
            _can.Go(PaintX, -26f);
            _arc.Target = s.IsOut && _end != RainbowEnding.LightsOut ? 1f : 0f;
            _paint.Target = s.PaintIsGone ? 1f : 0f;
            _night.Target = 0f;
            for (int i = 0; i < _seen.Length; i++) _seen[i].Target = s.Light == (Hue)i && i > 0 && _end != RainbowEnding.LightsOut ? 0f : 1f;
            _hasHat = true;

            switch (_end) {
                case RainbowEnding.PotOfGold:
                    _mood = RainbowSprites.Mood.Happy;
                    _man.Go(PotX - 104f, Path);
                    break;
                case RainbowEnding.WellDone:
                    _mood = RainbowSprites.Mood.Sooty;
                    _man.Go(DragonX - 170f, Path);
                    break;
                case RainbowEnding.FiredUp:
                    _mood = RainbowSprites.Mood.Sooty;
                    break;
                case RainbowEnding.WashedUp:
                    _mood = RainbowSprites.Mood.Scared;
                    _man.Go(RiverX, Bed + 10f, 0.12f);
                    break;
                case RainbowEnding.KnockKnock:
                    _man.Go(GateX - 96f, Path, 0f);
                    _mood = RainbowSprites.Mood.Scared;
                    break;
                case RainbowEnding.TollRoad:
                    _man.Go(TrollX - 124f, Path);
                    _mood = RainbowSprites.Mood.Scared;
                    _hasHat = false;
                    break;
                case RainbowEnding.FoolsGold or RainbowEnding.LockedOut:
                    _man.Go(PotX - 104f, Path);
                    _mood = RainbowSprites.Mood.Scared;
                    break;
                case RainbowEnding.FeelingBlue:
                    _mood = RainbowSprites.Mood.Blue;
                    _paint.Target = 0f;
                    break;
                case RainbowEnding.LightsOut:
                    _night.Target = 1f;
                    _sun.Go(138f, 420f);
                    break;
            }
        }

        protected override void Trail(float dt) {
            if (_night.Moving || _skyLight != _shown.Light) _skyIsOld = true;
            _flash = MathF.Max(0f, _flash - dt * 2.5f);
            if (_end == RainbowEnding.PotOfGold) for (int i = 0; i < Times(14f, dt); i++) _particles.Add(Spot(PotX + Particles.Range(-30f, 30f), Path + 130f), new Vector2(Particles.Range(-330f, 130f), Particles.Range(-800f, -460f)), 1.7f, 12f, i % 2 == 0 ? RainbowSprites.Yellow : Palette.Hex(0xFFE99A), 900f);
            if (_mood == RainbowSprites.Mood.Sooty) for (int i = 0; i < Times(6f, dt); i++) _particles.Add(_man.At(_floor) + new Vector2(Particles.Range(-20f, 20f), -150f), new Vector2(0f, -90f), 1.4f, 11f, new Color(Palette.Hex(0x4A3A56), 0.6f), 0f, 0f, 14f);
            if (_shown.Light == Hue.Blue && _end == null) for (int i = 0; i < Times(1.2f, dt); i++) _particles.Add(Spot(RiverX + Particles.Range(-60f, 60f), Bed + 4f), new Vector2(0f, -60f), 0.6f, 5f, Palette.WaterLight, 200f);
            if (_end == RainbowEnding.WashedUp) for (int i = 0; i < Times(8f, dt); i++) _particles.Add(Spot(RiverX + Particles.Range(-50f, 50f), Path - 10f), new Vector2(Particles.Range(-70f, 70f), -210f), 0.7f, 8f, Palette.WaterLight, 700f);
        }

        protected override (Vector2 At, float Radius) Target(Shine move) => move switch {
            Shine.Dragon => (Spot(DragonX, Path + 110f), 92f),
            Shine.Gate => (Spot(GateX, Path + 104f), 96f),
            Shine.Him => (_man.At(_floor) - new Vector2(0f, 84f), 72f),
            _ => (_sun.At(_floor), 120f),
        };
        private Vector2 Spot(float x, float height) => new(x, _floor - height);
        private Vector2 KnobAt(Hue hue) {
            float a = hue switch { Hue.Red => 2.42f, Hue.Yellow => 1.15f, Hue.Green => 1.92f, _ => 0.72f }, r = RadiusOf(hue);
            return Spot(ArcX + MathF.Cos(a) * r, ArcY + MathF.Sin(a) * r);
        }
        private static float RadiusOf(Hue hue) => 340f - 46f * ((int)hue - 1);
        private const float Path = 176f, Bed = 78f, DragonX = 270f, RiverX = 452f, GateX = 628f, TrollX = 806f, PotX = 994f, KeyX = 492f, PaintX = 180f, CloudX = 890f, CloudY = 915f, ArcX = 566f, ArcY = 500f;
        private static readonly float[] _places = [84f, 262f, 420f, 628f, 790f, 890f];

        protected override string Title => "OVER THE RAINBOW";
        protected override string Goal => "Get him to his gold. You have a rainbow.";
        protected override float Pause(RainbowEnding ending) => ending == RainbowEnding.PotOfGold ? 2f : 1.4f;
        protected override RainbowEnding? End(Rainbow state) => state.End;
        protected override bool CanUse(Rainbow state, Shine move) => state.CanUse(move);
        protected override bool IsGood(RainbowEnding ending) => ending == RainbowEnding.PotOfGold;
        protected override (string Name, string Line) Text(RainbowEnding ending) => (RainbowEndings.Name(ending), RainbowEndings.Line(ending));
        protected override Color ColorOf(Shine move) => move switch {
            Shine.Rain => Palette.Hex(0x6E5088),
            Shine.Red or Shine.Yellow or Shine.Green or Shine.Blue => Palette.Hex(0xE6D5F0),
            Shine.Clear => Palette.Hex(0x9670AB),
            Shine.Dragon => Palette.Hex(0xF5B78A),
            Shine.Gate => Palette.Hex(0x8F83A8),
            Shine.Him => Palette.Hex(0xF2C14E),
            Shine.Key => Palette.Hex(0xA8633F),
            _ => Palette.Hex(0xF0B3C8),
        };
        protected override void Icon(Shine move) => _set.Icon(move);
        protected override void Icon(RainbowEnding ending) => _set.Icon(ending);
        protected override void Broken() {
            _pen.Circle(0, 0, 50, Palette.Cream);
            _pen.Circle(0, 0, 44, Palette.Hex(0xF0B3C8));
            Frame f = _pen.F;
            _pen.F = f.Move(-4, -76, 0, 0.72f);
            _set.Man(0f, RainbowSprites.Mood.Scared, 0f);
            _pen.F = f;
        }

        private readonly RainbowSprites _set;
        private readonly Thing _man, _sun, _key, _can;
        private readonly Soft _arc, _paint, _night;
        /// <summary>The color that the land was last drawn in.</summary>
        private Hue _skyLight;
        /// <summary>How much of what has that color can be seen.</summary>
        private readonly Soft[] _seen = new Soft[5];
        private readonly Grip _cloudGrip, _sunGrip, _paintGrip, _keyGrip, _manGrip;
        private readonly Grip[] _stripes;
        private RainbowSprites.Mood _mood;
        private bool _hasHat = true;
        private float _flash;
    }
}
