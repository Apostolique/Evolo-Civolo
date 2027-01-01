using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>A bedroom with a strange mirror. The rules live in <see cref="Vanity"/>.</summary>
    public partial class VanityStage : PuzzleStage<Vanity, Primp, VanityEnding> {
        public VanityStage(Kit kit) : base(kit, kit.Save.Vanity, Vanity.New) {
            _set = new VanitySprites(_pen, _art);
            _lady = Add();
            _twin = Add();
            _shoe = Add();
            _other = Add();
            _duke = Add();
            _candle = Add();
            _perfume = Add();
            _lit = Add(60f, 11f);
            _sheet = Add(70f, 11f);
            _open = Add(60f, 13f);
            _clock = Add(50f, 11f);

            _candleGrip = new Grip { At = () => _candle.At(_floor) - new Vector2(0f, 62f), Half = new Vector2(42f, 84f), Click = Primp.Candle, Drops = [Primp.Burn], Draw = () => { _pen.F = _pen.F.Move(0, -62); _set.Candle(_time, _lit.Value); }, Hint = Primp.Candle };
            _perfumeGrip = new Grip { At = () => _perfume.At(_floor) - new Vector2(0f, 40f), Half = new Vector2(44f, 58f), Click = Primp.Perfume, Drops = [Primp.Perfume], Draw = () => { _pen.F = _pen.F.Move(0, -40); _set.Perfume(); }, Hint = Primp.Perfume, Finger = p => Vector2.Lerp(Spot(PerfumeX, TableY + 40f), Spot(LadyX + 30f, 350f), p) };
            _shoeGrip = new Grip { At = () => _shoe.At(_floor) - new Vector2(0f, 18f), Half = new Vector2(52f, 46f), Can = () => _shown.Shoe == ShoeSpot.Foot, Drops = [Primp.Shoe], Draw = HeldShoe, Hint = Primp.Shoe, Finger = p => Vector2.Lerp(Spot(FootX, 20f), Spot(SillX, SillY + 30f), p) };
            _backGrip = new Grip { At = () => _shoe.At(_floor) - new Vector2(0f, 18f), Half = new Vector2(54f, 50f), Can = () => _shown.Shoe == ShoeSpot.Sill, Drops = [Primp.Back], Draw = HeldShoe, Hint = Primp.Back, Finger = p => Vector2.Lerp(Spot(SillX, SillY + 30f), Spot(FootX, 20f), p) };
            _takeGrip = new Grip { At = () => _other.At(_floor) - new Vector2(0f, 18f), Half = new Vector2(56f, 56f), Can = () => _shown.CanUse(Primp.Take), Drops = [Primp.Take], Draw = HeldOther, Hint = Primp.Take, Finger = p => Vector2.Lerp(Spot(InnerX, InnerY + 20f), Spot(480f, 200f), p) };
            _wearGrip = new Grip { At = () => _other.At(_floor) - new Vector2(0f, 18f), Half = new Vector2(56f, 52f), Can = () => _shown.CanUse(Primp.Wear), Drops = [Primp.Wear], Draw = HeldOther, Hint = Primp.Wear, Finger = p => Vector2.Lerp(Spot(440f, 0f), Spot(RearX, 20f), p) };
            _sheetGrip = new Grip { At = () => Spot(ShelfX, ShelfY + 42f), Half = new Vector2(74f, 56f), Can = () => !_shown.IsCovered, Drops = [Primp.Cover], Draw = () => { _pen.F = _pen.F.Move(0, -36); _set.Folded(); }, Hint = Primp.Cover, Finger = p => Vector2.Lerp(Spot(ShelfX, ShelfY + 42f), Spot(MirrorX, 620f), p) };
            _ladyGrip = new Grip { At = () => Spot(LadyX, 290f), Half = new Vector2(104f, 240f), Drops = [Primp.Leave, Primp.Kiss], Draw = HeldLady, Hint = Primp.Leave, Finger = p => Spot(LadyX - 190f * p, 290f), Tap = () => { Poke(_lady); _echo = 0.7f; _sounds.Pop(0.5f); } };
            var mirrorGrip = new Grip { At = () => Spot(MirrorX, 480f), Half = new Vector2(180f, 340f), Tap = () => { Poke(_shown.IsWatched ? _twin : _sheet); _sounds.Ding(); } };
            var clockGrip = new Grip { At = () => Spot(ClockX, ClockY), Half = new Vector2(70f, 70f), Tap = () => { Poke(_clock); _sounds.Tick(); } };
            var doorGrip = new Grip { At = () => Spot(DoorX, 260f), Half = new Vector2(90f, 250f), Tap = () => { _open.Kick(3f); _sounds.Creak(); } };
            Begin(_takeGrip, _wearGrip, _shoeGrip, _backGrip, _candleGrip, _perfumeGrip, _sheetGrip, _ladyGrip, mirrorGrip, clockGrip, doorGrip);
        }

        private void HeldShoe() {
            _pen.F = _pen.F.Move(0, -18);
            _set.Shoe();
        }
        private void HeldOther() {
            _pen.F = _pen.F.Move(0, -18, 0, 1f, true);
            _set.Shoe();
        }
        private void HeldLady() {
            Frame f = _pen.F;
            _pen.F = f.Move(0, -290);
            _set.Lady(_time, VanitySprites.Mood.Shocked);
            if (_shown.Shoe == ShoeSpot.Foot) {
                _pen.F = f.Move(VanitySprites.Front, -288);
                _set.Shoe();
            }
            if (!_shown.IsWorn) return;
            _pen.F = f.Move(VanitySprites.Rear, -288);
            _set.Shoe();
        }

        protected override void Settle() {
            Vanity s = _shown;
            _mood = VanitySprites.Mood.Calm;
            _twinMood = s.Since > 0 ? VanitySprites.Mood.Cross : VanitySprites.Mood.Calm;
            _isOut = _isIn = _hasBoth = _holdsHer = false;
            _grab = 0f;
            _lady.Go(LadyX, 0f);
            _twin.Go(TwinX, InnerY - 4f);
            if (s.Shoe == ShoeSpot.Sill) _shoe.Go(SillX, SillY);
            else _shoe.Go(FootX, 2f);
            if (s.HasOther) _other.Go(s.IsWorn ? RearX : 440f, s.IsWorn ? 2f : -18f);
            else if (s.Mirrored == ShoeSpot.Sill) _other.Go(InnerX, InnerY);
            else _other.Go(TwinX - VanitySprites.Front * TwinSize, InnerY);
            _duke.Go(-160f, 0f);
            _candle.Go(CandleX, TableY);
            _perfume.Go(PerfumeX, TableY);
            _lit.Target = s.IsLit ? 1f : 0f;
            _sheet.Target = s.IsCovered ? 1f : 0f;
            _open.Target = 0f;
            _clock.Target = s.Time / (float)Vanity.Length;

            switch (_end) {
                case VanityEnding.BelleOfTheBall or VanityEnding.HopToIt or VanityEnding.Footloose:
                    _mood = _end == VanityEnding.BelleOfTheBall ? VanitySprites.Mood.Proud : VanitySprites.Mood.Shocked;
                    _open.Target = 1f;
                    _duke.Go(126f, 0f);
                    _lady.Go(LadyX + 20f, 0f);
                    break;
                case VanityEnding.DoubleDate:
                    _mood = VanitySprites.Mood.Shocked;
                    _isOut = true;
                    _open.Target = 1f;
                    _duke.Go(112f, 0f);
                    _lady.Go(LadyX - 6f, 0f);
                    _twin.Go(566f, 0f);
                    break;
                case VanityEnding.LookingGlass:
                    _isIn = true;
                    _mood = VanitySprites.Mood.Shocked;
                    _twinMood = VanitySprites.Mood.Proud;
                    _twin.Go(MirrorX + 78f, InnerY);
                    _lady.Go(MirrorX - 70f, InnerY);
                    break;
                case VanityEnding.FairTrade:
                    _mood = VanitySprites.Mood.Shocked;
                    _twinMood = VanitySprites.Mood.Proud;
                    _hasBoth = true;
                    _shoe.Go(HeldX, HeldY);
                    break;
                case VanityEnding.BlessYou:
                    _mood = VanitySprites.Mood.Shocked;
                    break;
                case VanityEnding.FootDown:
                    _isOut = true;
                    _mood = VanitySprites.Mood.Shocked;
                    _twin.Go(590f, 0f);
                    break;
                case VanityEnding.FashionablyLate:
                    _mood = VanitySprites.Mood.Bored;
                    _open.Target = 1f;
                    _clock.Target = 1f;
                    break;
                case VanityEnding.SelfLove:
                    _mood = _twinMood = VanitySprites.Mood.Kissing;
                    _lady.Go(MirrorX - 196f, 12f);
                    _twin.Go(MirrorX + 42f, InnerY);
                    break;
                case VanityEnding.HotDate:
                    _mood = VanitySprites.Mood.Sooty;
                    _twinMood = VanitySprites.Mood.Shocked;
                    break;
            }
        }

        protected override void Trail(float dt) {
            if (_lit.Moving) _skyIsOld = true;
            _flash = MathF.Max(0f, _flash - dt * 2.5f);
            _fog = MathF.Max(0f, _fog - dt * 0.8f);
            if (_echo > 0f && (_echo -= dt) <= 0f && _shown.IsWatched) {
                Poke(_twin);
                _sounds.Pop(0.2f);
            }
            if (_end == VanityEnding.SelfLove) for (int i = 0; i < Times(5f, dt); i++) _hearts.Add(Spot(MirrorX - 90f + Particles.Range(-60f, 60f), 400f), new Vector2(Particles.Range(-40f, 40f), -190f), 1.7f, 12f, Palette.Hex(0xF2607E));
            if (_end == VanityEnding.BelleOfTheBall) for (int i = 0; i < Times(12f, dt); i++) _particles.Add(Spot(Particles.Range(40f, 560f), 700f), new Vector2(Particles.Range(-30f, 30f), Particles.Range(80f, 190f)), 2.6f, 7f, i % 2 == 0 ? Palette.LavaHot : Palette.Cream, 40f);
            if (_end == VanityEnding.HotDate) for (int i = 0; i < Times(18f, dt); i++) _particles.Add(FireAt + new Vector2(Particles.Range(-70f, 70f), -60f), new Vector2(Particles.Range(-25f, 25f), -230f), 1.6f, 16f, new Color(Palette.Hex(0x4A3A56), 0.6f), 0f, 0f, 24f);
            _hearts.Update(dt, new Vector2(540f, 100000f));
        }
        private Vector2 FireAt => _shown.IsCovered ? Spot(MirrorX, 300f) : Spot(ShelfX, ShelfY + 40f);

        protected override (Vector2 At, float Radius) Target(Primp move) => move switch {
            Primp.Shoe => (Spot(SillX, SillY + 26f), 84f),
            Primp.Back => (Spot(FootX, 34f), 84f),
            Primp.Take => (Spot(LadyX + 90f, 170f), 130f),
            Primp.Wear => (Spot(RearX, 34f), 84f),
            Primp.Perfume => (Spot(LadyX + 30f, 360f), 100f),
            Primp.Cover => (Spot(MirrorX, 520f), 190f),
            Primp.Kiss => (Spot(MirrorX - 30f, 440f), 170f),
            Primp.Leave => (Spot(DoorX, 270f), 110f),
            _ => (_shown.IsCovered ? Spot(MirrorX, 480f) : Spot(ShelfX, ShelfY + 50f), _shown.IsCovered ? 170f : 86f),
        };
        private Vector2 Spot(float x, float height) => new(x, _floor - height);
        private const float DoorX = 104f, LadyX = 332f, FootX = LadyX + VanitySprites.Front, RearX = LadyX + VanitySprites.Rear, CandleX = 512f, PerfumeX = 580f, TableX = 540f, TableY = 187f, ShelfX = 540f, ShelfY = 560f, MirrorX = 846f, MirrorY = 470f, SillX = 672f, SillY = 46f, InnerX = 772f, InnerY = 156f, TwinX = 876f, TwinSize = 0.88f, HeldX = TwinX - 126f * TwinSize, HeldY = InnerY + 250f * TwinSize, ClockX = 332f, ClockY = 800f;

        protected override string Title => "ON REFLECTION";
        protected override string Goal => "She has one shoe. The ball is tonight.";
        protected override float Pause(VanityEnding ending) => ending == VanityEnding.BelleOfTheBall ? 2f : 1.4f;
        protected override VanityEnding? End(Vanity state) => state.End;
        protected override bool CanUse(Vanity state, Primp move) => state.CanUse(move);
        protected override bool IsGood(VanityEnding ending) => ending == VanityEnding.BelleOfTheBall;
        protected override (string Name, string Line) Text(VanityEnding ending) => (VanityEndings.Name(ending), VanityEndings.Line(ending));
        protected override Color ColorOf(Primp move) => move switch {
            Primp.Candle => Palette.Hex(0x4B3F8C),
            Primp.Shoe => Palette.Hex(0xF2C14E),
            Primp.Back => Palette.Hex(0xF7CDA8),
            Primp.Perfume => Palette.Hex(0x8FD0EA),
            Primp.Take => Palette.Hex(0x6E3F8C),
            Primp.Wear => Palette.Hex(0xE0567F),
            Primp.Cover => Palette.Hex(0xE6D5B8),
            Primp.Leave => Palette.Hex(0xA8633F),
            Primp.Kiss => Palette.Hex(0xFBDCE7),
            _ => Palette.Hex(0x3A2A4F),
        };
        protected override void Icon(Primp move) => _set.Icon(move);
        protected override void Icon(VanityEnding ending) => _set.Icon(ending);
        protected override void Broken() {
            _pen.Circle(0, 0, 50, Palette.Cream);
            _pen.Circle(0, 0, 44, Palette.Hex(0x9C8BD9));
            Frame f = _pen.F;
            _pen.F = f.Move(-3, -132, 0, 0.34f);
            _set.Lady(0f, VanitySprites.Mood.Shocked);
            _pen.F = f;
        }

        private readonly VanitySprites _set;
        private readonly Particles _hearts = new();
        private readonly Thing _lady, _twin, _shoe, _other, _duke, _candle, _perfume;
        private readonly Soft _lit, _sheet, _open, _clock;
        private readonly Grip _candleGrip, _perfumeGrip, _shoeGrip, _backGrip, _takeGrip, _wearGrip, _sheetGrip, _ladyGrip;
        private VanitySprites.Mood _mood, _twinMood;
        /// <summary>Whether her reflection came out, or she went in.</summary>
        private bool _isOut, _isIn;
        /// <summary>Whether her reflection has that shoe too, or is holding her.</summary>
        private bool _hasBoth, _holdsHer;
        private float _flash, _fog, _echo;
    }
}
