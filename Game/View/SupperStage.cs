using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>A dinner party with a guest from far away. The rules live in <see cref="Supper"/>.</summary>
    public partial class SupperStage : PuzzleStage<Supper, Hosting, SupperEnding> {
        public SupperStage(Kit kit) : base(kit, kit.Save.Supper, Supper.New) {
            _set = new SupperSprites(_pen, _art);
            _guest = Add();
            _pot = Add();
            _rocks = Add();
            _torch = Add();
            _trike = Add();
            _rex = Add();
            _cloud = Add();
            _scale = Add(40f, 11f);
            _heat = Add(30f, 10f);
            _deep = Add(90f, 12f);
            _ring = Add(90f, 4f);
            _boil = Add(20f, 8f);
            _lava = Add(40f, 8f);

            _cloudGrip = new Grip { At = () => _cloud.At(_floor), Half = new Vector2(190f, 105f), Rub = Hosting.Rain, Hint = Hosting.Rain, Finger = p => _cloud.At(_floor) + new Vector2(MathF.Sin(p * 14f) * 70f, 0f) };
            _bellGrip = new Grip { At = () => Spot(BellX + 4f, 170f), Half = new Vector2(62f, 140f), Pull = p => p.Y > 80f ? Hosting.Bell : null, Hint = Hosting.Bell, Finger = p => Spot(BellX + 4f, 90f - 70f * p) };
            _potGrip = new Grip { At = () => _pot.At(_floor) - new Vector2(0f, 50f), Half = new Vector2(88f, 66f), Can = () => _shown.Pot != PotSpot.Table, Drops = [Hosting.Boil, Hosting.Serve], Draw = () => { _pen.F = _pen.F.Move(0, -50); _set.Pot(_time, _shown.HasRocks, _boil.Clamped); }, Hint = Hosting.Serve };
            _rocksGrip = new Grip { At = () => _rocks.At(_floor) - new Vector2(0f, 26f), Half = new Vector2(75f, 55f), Can = () => _shown.CanUse(Hosting.Rocks), Drops = [Hosting.Rocks], Draw = () => { _pen.F = _pen.F.Move(0, -26); _set.Rocks(); }, Hint = Hosting.Rocks };
            _torchGrip = new Grip { At = () => _torch.At(_floor) - new Vector2(0f, 130f), Half = new Vector2(48f, 125f), Can = () => !_shown.TorchIsLit, Drops = [Hosting.Torch], Draw = () => { _pen.F = _pen.F.Move(0, -130); _set.Torch(_time, false); }, Hint = Hosting.Torch };
            _trikeGrip = new Grip { At = () => _trike.At(_floor) - new Vector2(0f, 60f), Half = new Vector2(115f, 75f), Can = () => !_shown.IsDug, Rub = Hosting.Dig, Tap = () => { Poke(_trike); _sounds.Pop(0.5f); }, Hint = Hosting.Dig, Finger = p => _trike.At(_floor) - new Vector2(MathF.Sin(p * 14f) * 60f, 60f) };
            _clothGrip = new Grip { At = () => Spot(TableX, 118f), Half = new Vector2(175f, 52f), Can = () => !_shown.ClothIsUp, Drops = [Hosting.Cloth], Draw = _set.Bundle, Hint = Hosting.Cloth };
            var rexGrip = new Grip { At = () => _rex.At(_floor) - new Vector2(30f, 190f), Half = new Vector2(100f, 180f), Tap = () => { Poke(_rex); _sounds.Ribbit(-0.9f); } };
            var calfGrip = new Grip { At = () => _trike.At(_floor) - new Vector2(0f, 60f), Half = new Vector2(115f, 75f), Can = () => _shown.IsDug, Tap = () => { Poke(_trike); _sounds.Pop(0.5f); } };
            Begin(_cloudGrip, _bellGrip, _rocksGrip, _potGrip, _torchGrip, _trikeGrip, _clothGrip, calfGrip, rexGrip);
        }

        protected override void Settle() {
            Supper s = _shown;
            Vector3 sky = SkyOf(s.Height);
            _guest.Go(sky.X, sky.Y);
            _scale.Target = sky.Z;
            _heat.Target = s.IsCool ? 0f : 1f;
            _pot.Go(262f, -26f);
            if (s.Pot == PotSpot.Volcano) _pot.Go(VolcanoX, 342f);
            if (s.Pot == PotSpot.Table) _pot.Go(TableX - 20f, 168f);
            _rocks.Go(618f, -34f);
            _torch.Go(TorchX, 8f);
            _trike.Go(SeatX, 6f);
            if (s.IsDug) _trike.Go(452f, -38f);
            _rex.Go(990f, 6f);
            _cloud.Go(CloudX, CloudY);
            _deep.Target = s.IsDug ? 1f : 0f;
            _ring.Target = 0f;
            _boil.Target = s.Pot == PotSpot.Ground ? 0f : Math.Min(1f, s.Cooked / (float)Supper.Ready);
            _lava.Target = _end == SupperEnding.BoilingOver ? 1f : 0.25f;
            if (_end is null) return;

            if (_end is not (SupperEnding.BoilingOver or SupperEnding.TaDa)) {
                _guest.Go(SeatX, 88f);
                _scale.Target = 1.08f;
            }
            if (_end is SupperEnding.Flambe or SupperEnding.TakeASeat) _trike.Go(452f, -38f);
            switch (_end) {
                case SupperEnding.LastSupper:
                    _guest.Go(560f, 70f, -0.5f);
                    _scale.Target = 2f;
                    break;
                case SupperEnding.WetBlanket:
                    _guest.Go(590f, 74f, 0.35f);
                    _scale.Target = 1.5f;
                    _trike.Go(330f, -38f);
                    break;
                case SupperEnding.WrongAddress:
                    _guest.Go(446f, 346f, 0.1f);
                    _scale.Target = 0.36f;
                    break;
                case SupperEnding.TakeASeat:
                    _guest.Go(962f, 142f);
                    break;
                case SupperEnding.BoilingOver:
                    _pot.Go(330f, 640f, 2.4f);
                    break;
                case SupperEnding.TaDa:
                    _pot.Go(944f, 420f, MathF.PI);
                    break;
            }
        }
        /// <summary>Where it is, and how big it looks from here.</summary>
        private static Vector3 SkyOf(int height) => new(705f - 5f * height, 380f + 68f * height, 1f - 0.055f * height);

        protected override void Trail(float dt) {
            Vector2 guest = _guest.At(_floor);
            if (_shown.IsInCloud && _end == null && _heat.Value > 0.3f) for (int i = 0; i < Times(16f, dt); i++) _particles.Add(guest + new Vector2(Particles.Range(-90f, 90f), 20f), new Vector2(Particles.Range(-40f, 40f), -140f), 1.1f, 13f, new Color(Color.White, 0.6f), 0f, 0f, 18f);
            if (_end is SupperEnding.LastSupper or SupperEnding.WetBlanket or SupperEnding.Flambe) for (int i = 0; i < Times(9f, dt); i++) _particles.Add(guest + new Vector2(Particles.Range(-160f, 160f), -40f), new Vector2(Particles.Range(-30f, 30f), -120f), 2f, 16f, new Color(Palette.Hex(0x4A3A56), 0.7f), 0f, 0f, 22f);
            if (_end == SupperEnding.BoilingOver) for (int i = 0; i < Times(40f, dt); i++) _particles.Add(Spot(VolcanoX + Particles.Range(-60f, 60f), 340f), new Vector2(Particles.Range(-260f, 260f), Particles.Range(-900f, -500f)), 1.6f, Particles.Range(8f, 18f), i % 2 == 0 ? Palette.Lava : Palette.LavaHot, 900f);
            if (_end == SupperEnding.FiveStars) for (int i = 0; i < Times(5f, dt); i++) _particles.Add(Spot(Particles.Range(120f, 1000f), 30f), new Vector2(Particles.Range(-20f, 20f), Particles.Range(-200f, -120f)), 2.6f, 7f, Palette.LavaHot);
        }

        protected override (Vector2 At, float Radius) Target(Hosting move) => move switch {
            Hosting.Cloth => (_guest.At(_floor) - new Vector2(0f, 40f), 115f),
            Hosting.Rocks => (_pot.At(_floor) - new Vector2(0f, 60f), 95f),
            Hosting.Serve => (Spot(TableX, 200f), 96f),
            _ => (Spot(VolcanoX, 375f), 96f),
        };
        private Vector2 Spot(float x, float height) => new(x, _floor - height);
        private const float VolcanoX = 196f, BellX = 76f, TableX = 455f, TorchX = 646f, SeatX = 790f, CloudX = 520f, CloudY = 722f;

        protected override string Title => "GUEST STAR";
        protected override string Goal => "An asteroid is coming for dinner.";
        protected override float Pause(SupperEnding ending) => ending is SupperEnding.FiveStars or SupperEnding.LastSupper ? 2f : 1.4f;
        protected override SupperEnding? End(Supper state) => state.End;
        protected override bool CanUse(Supper state, Hosting move) => state.CanUse(move);
        protected override bool IsGood(SupperEnding ending) => ending == SupperEnding.FiveStars;
        protected override (string Name, string Line) Text(SupperEnding ending) => (SupperEndings.Name(ending), SupperEndings.Line(ending));
        protected override Color ColorOf(Hosting move) => move switch {
            Hosting.Cloth => Palette.Hex(0x5AB8C4),
            Hosting.Dig => Palette.Hex(0xE9B872),
            Hosting.Rocks => Palette.Hex(0xC9794F),
            Hosting.Boil => Palette.Hex(0x8E6FD0),
            Hosting.Serve => Palette.Hex(0x7FCF6B),
            Hosting.Rain => Palette.Hex(0x3E8FC4),
            Hosting.Torch => Palette.Hex(0x35508A),
            _ => Palette.Hex(0xE8507E),
        };
        protected override void Icon(Hosting move) => _set.Icon(move);
        protected override void Icon(SupperEnding ending) => _set.Icon(ending);
        protected override void Broken() {
            _pen.Circle(0, 0, 50, Palette.Cream);
            _pen.Circle(0, 0, 44, Palette.Hex(0xBFE3E0));
            Frame f = _pen.F;
            _pen.F = f.Move(16, -4, 0, 0.42f);
            _set.RexHead(0f, SupperSprites.Mood.Scared);
            _pen.F = f;
        }

        private readonly SupperSprites _set;
        private readonly Thing _guest, _pot, _rocks, _torch, _trike, _rex, _cloud;
        private readonly Soft _scale, _heat, _deep, _ring, _boil, _lava;
        private readonly Grip _cloudGrip, _bellGrip, _potGrip, _rocksGrip, _torchGrip, _trikeGrip, _clothGrip;
    }
}
