using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>A party that plays backward. The rules live in <see cref="Party"/>.</summary>
    public partial class PartyStage : PuzzleStage<Party, Undo, PartyEnding> {
        public PartyStage(Kit kit) : base(kit, kit.Save.Party, Party.New) {
            _set = new PartySprites(_pen, _art);
            _dad = Add();
            _cake = Add();
            _vase = Add();
            _balloon = Add();
            _clown = Add();
            _cat = Add();
            _lid = Add();
            _foam = Add(90f, 15f);
            _wet = Add(80f, 14f);
            _spring = Add(190f, 8f);
            _turn = Add(40f, 9f);

            _foamGrip = new Grip { At = () => Spot(918f, 34f), Half = new Vector2(88f, 62f), Can = () => !_shown.FoamIsGone, Rub = Undo.Foam, Hint = Undo.Foam, Finger = p => Spot(918f + MathF.Sin(p * 14f) * 54f, 40f) };
            _dadGrip = new Grip { At = () => Spot(764f, 62f), Half = new Vector2(112f, 70f), Can = () => !_shown.DadIsUp, Pull = p => p.Y < -110f ? Undo.Dad : null, Hint = Undo.Dad, Finger = p => Spot(764f, 62f + 170f * p) };
            _cakeGrip = new Grip { At = () => Spot(DadX, Ceiling - 66f), Half = new Vector2(100f, 92f), Can = () => !_shown.CakeIsDown, Pull = p => p.Y > 110f ? Undo.Cake : null, Hint = Undo.Cake, Finger = p => Spot(DadX, Ceiling - 66f - 170f * p) };
            _vaseGrip = new Grip { At = () => Spot(ShardX, 20f), Half = new Vector2(66f, 62f), Can = () => !_shown.VaseIsFixed, Rub = Undo.Vase, Hint = Undo.Vase, Finger = p => Spot(ShardX + MathF.Sin(p * 14f) * 54f, 22f) };
            _balloonGrip = new Grip { At = () => Spot(BalloonX, 4f), Half = new Vector2(56f, 62f), Can = () => !_shown.BalloonIsFixed, Drops = [Undo.Balloon], Draw = () => { _pen.F = _pen.F.Move(0, -18); _set.Scrap(); }, Hint = Undo.Balloon, Finger = p => Spot(BalloonX, 10f + 280f * p) };
            _clownGrip = new Grip { At = () => Spot(BoxX, 310f), Half = new Vector2(84f, 110f), Can = () => !_shown.ClownIsGone, Drops = [Undo.Toss], Draw = () => { _pen.F = _pen.F.Move(0, -66); _set.Clown(_time, 1f, 0f); }, Hint = Undo.Toss, Finger = p => Vector2.Lerp(Spot(BoxX, 310f), Spot(WindowX, WindowY), p) };
            _catGrip = new Grip { At = () => _cat.At(_floor) - new Vector2(0f, 50f), Half = new Vector2(66f, 66f), Can = () => _shown.Cat != CatSpot.Box, Drops = [Undo.Pack], Draw = () => { _pen.F = _pen.F.Move(0, -52, 0, 1.25f); _set.CatUp(_time); }, Hint = Undo.Pack };
            _lidGrip = new Grip { At = () => _lid.At(_floor) - new Vector2(0f, 24f), Half = new Vector2(52f, 76f), Drops = [Undo.Lid], Draw = () => { _pen.F = _pen.F.Move(0, -24); _set.Lid(); }, Hint = Undo.Lid };
            _clockGrip = new Grip { At = () => Spot(ClockX, ClockY), Half = new Vector2(78f, 78f), Rub = Undo.Clock, Hint = Undo.Clock, Finger = p => Spot(ClockX, ClockY) + 46f * new Vector2(MathF.Cos(-_quarter - p * 7f), MathF.Sin(-_quarter - p * 7f)) };
            var upGrip = new Grip { At = () => Spot(DadX, 150f), Half = new Vector2(80f, 150f), Can = () => _shown.DadIsUp, Tap = () => { Poke(_dad); _sounds.Pop(-0.4f); } };
            var vaseGrip = new Grip { At = () => _vase.At(_floor) - new Vector2(0f, 70f), Half = new Vector2(50f, 85f), Can = () => _shown.VaseIsFixed, Tap = () => { Poke(_vase); _sounds.Tick(); } };
            var floatGrip = new Grip { At = () => _balloon.At(_floor) - new Vector2(0f, 74f), Half = new Vector2(65f, 80f), Can = () => _shown.BalloonIsFixed, Tap = () => { Poke(_balloon); _balloon.A.Velocity += 3f; _sounds.Boing(0.5f); } };
            var girlGrip = new Grip { At = () => Spot(GirlX, 110f), Half = new Vector2(70f, 120f), Tap = () => { Poke(_lid); _sounds.Pop(0.4f); } };
            var grandmaGrip = new Grip { At = () => Spot(GrandmaX, 150f), Half = new Vector2(75f, 150f), Tap = () => { Poke(_cake); _sounds.Pop(0.1f); } };
            var boxedGrip = new Grip { At = () => Spot(BoxX, 130f), Half = new Vector2(80f, 90f), Can = () => _shown.Cat == CatSpot.Box, Tap = () => { Poke(_cat); _sounds.Meow(0.3f); } };
            Begin(_foamGrip, _dadGrip, _cakeGrip, _vaseGrip, _balloonGrip, _clownGrip, _catGrip, _lidGrip, _clockGrip, upGrip, vaseGrip, floatGrip, girlGrip, grandmaGrip, boxedGrip);
        }

        protected override void Settle() {
            Party s = _shown;
            _dad.Go(s.DadIsUp ? DadX : 902f, s.DadIsUp ? 0f : 26f, s.DadIsUp ? 0f : -1.47f);
            if (s.CakeIsDown) _cake.Go(DadX - 92f, 150f);
            else _cake.Go(DadX, Ceiling, MathF.PI);
            _vase.Go(VaseX, ShelfY + 12f);
            _balloon.Go(BalloonX, 420f);
            _clown.Go(BoxX, 76f);
            _lid.Go(366f, 46f, 1.25f);
            _cat.Go(s.Cat == CatSpot.Shelf ? 608f : s.Cat == CatSpot.Stool ? StoolX : BoxX - 6f, s.Cat == CatSpot.Shelf ? ShelfY + 12f : s.Cat == CatSpot.Stool ? StoolY : 66f);
            _foam.Target = s.FoamIsGone ? 0f : 1f;
            _wet.Target = s.VaseIsFixed ? 0f : 1f;
            _spring.Target = 178f;

            switch (_end) {
                case PartyEnding.Surprise:
                    _cat.Go(BoxX - 6f, 96f);
                    break;
                case PartyEnding.WrapParty:
                    _lid.Go(BoxX, 104f);
                    _spring.Target = 10f;
                    break;
                case PartyEnding.NobodyDidIt:
                    _vase.Go(650f, 372f, 0.5f);
                    break;
                case PartyEnding.FlewOff:
                    _balloon.Go(WindowX + 22f, WindowY - 60f, 0.25f);
                    break;
                case PartyEnding.DadJar:
                    _vase.Go(DadX - 30f, 0f);
                    _dad.Go(DadX - 30f, 20f);
                    break;
                case PartyEnding.InYourFace:
                    _dad.Go(DadX + 20f, 0f);
                    _cake.Go(DadX + 14f, 272f, MathF.PI);
                    break;
                case PartyEnding.WhippedCream:
                    _cake.Go(DadX - 20f, 92f, 0.06f);
                    break;
            }
        }

        protected override void Trail(float dt) {
            _flash = MathF.Max(0f, _flash - dt * 2.5f);
            if (_end == PartyEnding.Surprise) for (int i = 0; i < Times(16f, dt); i++) _particles.Add(Spot(Particles.Range(40f, 1040f), Ceiling - 20f), new Vector2(Particles.Range(-40f, 40f), Particles.Range(120f, 260f)), 3f, 8f, _paper[Random.Shared.Next(_paper.Length)], 60f);
            if (_end is null && !_shown.FoamIsGone) for (int i = 0; i < Times(1.5f, dt); i++) _particles.Add(Spot(DadX + Particles.Range(-60f, 60f), Ceiling - 120f), new Vector2(0f, 30f), 0.9f, 7f, Color.White, 500f);
            if (_end == PartyEnding.EmptyBox) _moth += dt;
        }

        protected override (Vector2 At, float Radius) Target(Undo move) => move switch {
            Undo.Balloon => (Spot(BalloonX, 330f), 88f),
            Undo.Toss => (Spot(WindowX, WindowY), 112f),
            Undo.Pack => (Spot(BoxX, 120f), 92f),
            _ => (Spot(BoxX, 130f), 96f),
        };
        private Vector2 Spot(float x, float height) => new(x, _floor - height);
        private const float GirlX = 104f, BoxX = 256f, BalloonX = 462f, StoolX = 574f, StoolY = 176f, ShardX = 590f, VaseX = 724f, DadX = 800f, GrandmaX = 988f, WindowX = 142f, WindowY = 640f, ClockX = 418f, ClockY = 812f, ShelfY = 520f, Ceiling = 975f;
        private static readonly Color[] _paper = [Palette.Hex(0xF27CA8), Palette.Hex(0x59C2A8), Palette.LavaHot, Palette.Hex(0x59B2D9), Palette.Cream];

        protected override string Title => "THE END";
        protected override string Goal => "It all went wrong. Play it backward.";
        protected override float Pause(PartyEnding ending) => ending == PartyEnding.Surprise ? 2.2f : 1.4f;
        protected override PartyEnding? End(Party state) => state.End;
        protected override bool CanUse(Party state, Undo move) => state.CanUse(move);
        protected override bool IsGood(PartyEnding ending) => ending == PartyEnding.Surprise;
        protected override (string Name, string Line) Text(PartyEnding ending) => (PartyEndings.Name(ending), PartyEndings.Line(ending));
        protected override Color ColorOf(Undo move) => move switch {
            Undo.Foam => Palette.Hex(0x59B2D9),
            Undo.Dad => Palette.Hex(0xF2C14E),
            Undo.Cake => Palette.Hex(0x3A5A78),
            Undo.Vase => Palette.Hex(0xE6D5B8),
            Undo.Balloon => Palette.Hex(0x8FD6F0),
            Undo.Toss => Palette.Hex(0x59C2A8),
            Undo.Pack => Palette.Hex(0xC9517F),
            Undo.Lid => Palette.Hex(0xF0B98A),
            _ => Palette.Hex(0x8C5FC4),
        };
        protected override void Icon(Undo move) => _set.Icon(move);
        protected override void Icon(PartyEnding ending) => _set.Icon(ending);
        protected override void Broken() {
            _pen.Circle(0, 0, 50, Palette.Cream);
            _pen.Circle(0, 0, 44, Palette.Hex(0x59B2D9));
            Frame f = _pen.F;
            _pen.F = f.Move(-6, -96, 0, 0.9f);
            _set.Girl(0f, 0f, -1f);
            _pen.F = f;
        }

        private readonly PartySprites _set;
        private readonly Thing _dad, _cake, _vase, _balloon, _clown, _cat, _lid;
        private readonly Soft _foam, _wet, _spring, _turn;
        private readonly Grip _foamGrip, _dadGrip, _cakeGrip, _vaseGrip, _balloonGrip, _clownGrip, _catGrip, _lidGrip, _clockGrip;
        private float _flash, _moth;
    }
}
