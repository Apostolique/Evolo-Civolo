using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>A hair contest on a mountain. The rules live in <see cref="Hairdo"/>.</summary>
    public partial class HairStage : PuzzleStage<Hairdo, Styling, HairEnding> {
        public HairStage(Kit kit) : base(kit, kit.Save.Hair, Hairdo.New) {
            _set = new HairSprites(_pen, _art);
            _scissors = Add();
            _basket = Add();
            _cloud = Add();
            _dryer = Add();
            _puff = Add(170f, 9f);
            _hot = Add(60f, 14f);
            _extra = Add(130f, 11f);
            for (int i = 0; i < _scores.Length; i++) _scores[i] = Add(150f, 13f);

            _cutGrip = new Grip { At = () => _scissors.At(_floor), Half = new Vector2(75f, 120f), Can = () => _shown.CanUse(Styling.Cut), Drops = [Styling.Cut], Draw = () => _set.Scissors(0.5f + 0.5f * MathF.Sin(_time * 9f)), Hint = Styling.Cut };
            _curlGrip = new Grip { At = () => _basket.At(_floor) - new Vector2(0f, 50f), Half = new Vector2(105f, 90f), Can = () => _shown.CanUse(Styling.Curl), Drops = [Styling.Curl], Draw = () => { _pen.F = _pen.F.Move(0, -50); _set.Basket(true); }, Hint = Styling.Curl };
            _washGrip = new Grip { At = () => _cloud.At(_floor), Half = new Vector2(120f, 90f), Can = () => _shown.CanUse(Styling.Wash), Rub = Styling.Wash, Hint = Styling.Wash, Finger = p => _cloud.At(_floor) + new Vector2(MathF.Sin(p * 14f) * 60f, 0f) };
            _dryGrip = new Grip { At = () => _dryer.At(_floor) + new Vector2(0f, 120f), Half = new Vector2(115f, 130f), Can = () => _shown.CanUse(Styling.Dry), Pull = p => p.Y > 120f || p.X < -140f ? Styling.Dry : null, Hint = Styling.Dry, Finger = p => new Vector2(DryerX, _floor - DryerY + 150f + 100f * p) };
            var llama = new Grip { At = () => new Vector2(Width / 2f, _floor - 560f), Half = new Vector2(150f, 260f), Tap = () => { Poke(_set); _puff.Kick(3f); _sounds.Bleat(); } };
            Grip Judge(int i) => new() { At = () => new Vector2(JudgeX(i), _floor - 190f), Half = new Vector2(100f, 120f), Tap = () => { Poke(i); if (i == 0) _sounds.Cluck(-0.5f); else if (i == 1) _sounds.Pop(0.8f); else _sounds.Ribbit(-0.8f); } };
            Begin(_cutGrip, _curlGrip, _washGrip, _dryGrip, Judge(0), Judge(1), Judge(2), llama);
        }

        protected override void Settle() {
            _scissors.Go(130f, 470f, 0.25f);
            _basket.Go(935f, 372f);
            _cloud.Go(CloudX, CloudY);
            _dryer.Go(DryerX, _shown.CanUse(Styling.Dry) ? DryerY : 1500f);
            if (!_shown.CanUse(Styling.Wash)) _cloud.Go(-300f, CloudY + 60f);
            _puff.Target = 1f;
            _hot.Target = 0f;
            _extra.Target = _end != null ? 1f : 0f;
            foreach (Soft score in _scores) score.Target = _end != null ? 1f : 0f;
        }
        protected override void Trail(float dt) {
            if (_shown.Texture is Texture.Wet or Texture.WetCurlers) for (int i = 0; i < Times(5f, dt); i++) _particles.Add(HeadAt + new Vector2(Particles.Range(-95f, 95f), Particles.Range(-60f, 60f)), new Vector2(0f, 60f), 0.6f, 6f, Palette.Hex(0x6FC3F0), 700f);
            if (_end == HairEnding.BestInShow) for (int i = 0; i < Times(9f, dt); i++) _particles.Add(new Vector2(Particles.Range(60f, 1020f), _floor - 1050f), new Vector2(Particles.Range(-60f, 60f), Particles.Range(120f, 240f)), 3.5f, Particles.Range(7f, 12f), Confetti(), 30f);
        }
        private static Color Confetti() => (int)Particles.Range(0f, 4f) switch { 0 => Palette.Red, 1 => Palette.LavaHot, 2 => Palette.Hex(0x3E8FC4), _ => Palette.Hex(0xF27CA8) };

        protected override (Vector2 At, float Radius) Target(Styling move) => (HeadAt - new Vector2(0f, 80f), 150f);
        private Vector2 HeadAt => new(Width / 2f, _floor - Ground - HairSprites.Head.Y);
        private static float JudgeX(int i) => 250f + i * 290f;
        private const float Ground = 210f, CloudX = 190f, CloudY = 850f, DryerX = 905f, DryerY = 960f;

        protected override string Title => "BAD HAIR DAY";
        protected override string Goal => "Win the hair contest on the mountain.";
        protected override float Pause(HairEnding ending) => ending == HairEnding.BestInShow ? 1.8f : 1.1f;
        protected override HairEnding? End(Hairdo state) => state.End;
        protected override bool CanUse(Hairdo state, Styling move) => state.CanUse(move);
        protected override bool IsGood(HairEnding ending) => ending == HairEnding.BestInShow;
        protected override (string Name, string Line) Text(HairEnding ending) => (HairEndings.Name(ending), HairEndings.Line(ending));
        protected override Color ColorOf(Styling move) => move switch {
            Styling.Cut => Palette.Hex(0x58C46B),
            Styling.Wash => Palette.Hex(0xBFE3E0),
            Styling.Dry => Palette.Hex(0xFFD08A),
            _ => Palette.Hex(0x8E6FD0),
        };
        protected override void Icon(Styling move) => _set.Icon(move);
        protected override void Icon(HairEnding ending) => _set.Icon(ending);
        protected override void Broken() {
            _pen.Circle(0, 0, 50, Palette.Cream);
            _pen.Circle(0, 0, 44, Palette.Hex(0xBFE3E0));
            Frame f = _pen.F;
            _pen.F = f.Move(0, -6, 0, 0.42f);
            _set.Face(0f, HairSprites.Mood.Worried);
            _pen.F = f;
        }

        private readonly HairSprites _set;
        private readonly Thing _scissors, _basket, _cloud, _dryer;
        private readonly Soft _puff, _hot, _extra;
        private readonly Soft[] _scores = new Soft[3];
        private readonly Grip _cutGrip, _curlGrip, _washGrip, _dryGrip;
    }
}
