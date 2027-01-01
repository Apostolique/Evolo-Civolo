using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>A corn maze from above, without a way out. The rules live in <see cref="Maze"/>.</summary>
    public partial class MazeStage : PuzzleStage<Maze, Turn, MazeEnding> {
        public MazeStage(Kit kit) : base(kit, kit.Save.Maze, Maze.New) {
            _set = new MazeSprites(_pen, _art);
            _girl = Add();
            _sheep = Add();
            _farmer = Add();
            _shears = Add();
            _ball = Add();
            _bucket = Add();
            _cloud = Add();
            _tractor = Add();
            _bull = Add();
            _saucer = Add();
            _fluff = Add(160f, 9f);
            _wool = Add(120f, 12f);
            _size = Add(60f, 8f);
            _dusk = Add(12f, 7f);

            _girlGrip = new Grip {
                At = () => _girl.At(_floor) - new Vector2(0f, 45f), Half = new Vector2(55f, 65f), Can = () => _shown.CanUse(Turn.Scarecrow), Drops = [Turn.Ride, Turn.Scarecrow, Turn.Bull, Turn.Shop], Hint = Turn.Ride,
                Draw = () => { _pen.F = _pen.F.Move(0f, -45f, 0f, GirlScale); _set.Girl(_time, 0f, 1f); }, Tap = () => Greet(_girl),
            };
            _sheepGrip = new Grip {
                At = () => _sheep.At(_floor) - new Vector2(0f, 45f), Half = new Vector2(70f, 65f), Can = () => _shown.CanUse(Turn.Bite), Drops = [Turn.Bite], Hint = Turn.Bite,
                Draw = () => { _pen.F = _pen.F.Move(0f, -45f); _set.Sheep(_time, _fluff.Value, MazeSprites.Mood.Calm, 1f, false); }, Tap = () => Greet(_sheep),
                Finger = p => _sheep.At(_floor) + new Vector2(90f * p, -45f),
            };
            _shearsGrip = Tool(_shears, Vector2.Zero, new Vector2(48f, 75f), Turn.Shear, [Turn.Shear, Turn.Haircut, Turn.Trim], () => _set.Shears(0.5f + 0.5f * MathF.Sin(_time * 9f)));
            _ballGrip = Tool(_ball, new Vector2(0f, 34f), new Vector2(50f, 50f), Turn.Blind, [Turn.Blind, Turn.Sweater], _set.Ball);
            _bucketGrip = Tool(_bucket, new Vector2(0f, 34f), new Vector2(48f, 55f), Turn.Drink, [Turn.Drink], () => _set.Bucket(1f));
            _cloudGrip = Tool(_cloud, Vector2.Zero, new Vector2(90f, 65f), null, [Turn.Wash, Turn.Water], () => { _pen.F = _pen.F.Move(0f, 0f, 0f, CloudScale); _art.Cloud(0.6f); });
            _tractorGrip = Tool(_tractor, new Vector2(0f, 50f), new Vector2(80f, 70f), null, [Turn.Mow], () => { _pen.F = _pen.F.Move(0f, 0f, 0f, TractorScale); _set.Tractor(_time, 1f); });
            Begin([
                _ballGrip, _shearsGrip, _bucketGrip, _cloudGrip, _tractorGrip, _sheepGrip, _girlGrip,
                Tapped(_farmer, 70f, 65f, 80f), Tapped(_bull, 50f, 60f, 60f),
                new Grip { At = () => Spot(Straw.X, Straw.Y + 65f), Half = new Vector2(55f, 75f), Tap = () => { Poke("scarecrow"); _sounds.Boing(-0.3f); } },
                new Grip { At = () => Spot(CenterX, CenterY), Half = new Vector2(400f, 400f), Tap = () => { Poke("corn"); _sounds.Sizzle(); } },
            ]);
        }
        private Grip Tool(Thing thing, Vector2 middle, Vector2 half, Turn? hint, Turn[] drops, Action draw) => new() {
            At = () => thing.At(_floor) - middle, Half = half, Can = () => Array.Exists(drops, _shown.CanUse), Drops = drops, Hint = hint,
            Draw = () => { _pen.F = _pen.F.Move(-middle.X, -middle.Y); draw(); }, Tap = () => Greet(thing),
        };
        private Grip Tapped(Thing thing, float middle, float w, float h) => new() { At = () => thing.At(_floor) - new Vector2(0f, middle), Half = new Vector2(w, h), Tap = () => Greet(thing) };
        private void Greet(Thing who) {
            Poke(who);
            if (who == _sheep) _sounds.Bleat();
            else if (who == _bull) _sounds.Moo(-0.5f);
            else if (who == _tractor) _sounds.Horn();
            else if (who == _cloud) _sounds.Rain();
            else if (who == _girl || who == _farmer) _sounds.Boing(who == _girl ? 0.3f : -0.2f);
            else _sounds.Tick();
        }

        protected override void Settle() {
            _eats = _runs = _walks = _isSheepOut = false;
            _using = null;
            _fluff.Target = _end == MazeEnding.Bottleneck ? 4f : _shown.Fluff;
            _wool.Target = _shown.Blind == 0 ? 0f : 0.55f + 0.15f * _shown.Blind;
            _size.Target = _end == MazeEnding.GrowthSpurt ? 1.75f : 1f;
            _dusk.Target = _end == MazeEnding.CropCircles ? 1f : _shown.Time / (Maze.Length * 1.5f);
            _mown = _end == MazeEnding.CreamOfTheCrop ? 1f : 0f;
            _girl.Go(CenterX + 14f, Ground);
            _sheep.Go(SheepX[_shown.Holes], Ground);
            _farmer.Go(FarmerX, FarmerY);
            _shears.Go(66f, 226f);
            _ball.Go(168f, 196f);
            _bucket.Go(112f, 42f);
            _cloud.Go(985f, 800f);
            _tractor.Go(982f, 46f);
            _bull.Go(Pasture.X, Pasture.Y);
            _saucer.Go(CenterX, 1700f);
            switch (_end) {
                case MazeEnding.SheepThrills:
                    _sheep.Go(112f, Ground);
                    _girl.Go(104f, Ground + 62f);
                    break;
                case MazeEnding.Bottleneck: _sheep.Go(CenterX - Radii[_shown.Holes - 1] + 6f, Ground - 20f); break;
                case MazeEnding.Fleeced: _farmer.Go(150f, Ground - 30f); break;
                case MazeEnding.CropCircles: _saucer.Go(CenterX, 850f); break;
                case MazeEnding.StrawMan: _girl.Go(Straw.X - 82f, Straw.Y - 4f); break;
                case MazeEnding.BullsEye:
                    _girl.Go(Pasture.X - 120f, Pasture.Y - 84f);
                    _bull.Go(Pasture.X - 24f, Pasture.Y - 50f);
                    break;
                case MazeEnding.GiftShop: _girl.Go(CenterX - 104f, 92f); break;
                case MazeEnding.CreamOfTheCrop:
                    _tractor.Go(255f, 80f);
                    _girl.Go(CenterX - 20f, Ground);
                    break;
            }
        }

        protected override void Trail(float dt) {
            if (_dusk.Moving) _skyIsOld = true;
            switch (_end) {
                case MazeEnding.SheepThrills:
                    for (int i = 0; i < Times(4f, dt); i++) _particles.Add(_sheep.At(_floor) - new Vector2(Particles.Range(-60f, 60f), 130f), new Vector2(Particles.Range(-25f, 25f), -100f), 1.3f, 10f, Palette.Hex(0xF2607E));
                    break;
                case MazeEnding.Shrunk:
                    for (int i = 0; i < Times(6f, dt); i++) _particles.Add(_sheep.At(_floor) - new Vector2(Particles.Range(-20f, 20f), 20f), new Vector2(Particles.Range(-30f, 30f), -60f), 0.6f, 6f, Palette.Water, 300f);
                    break;
            }
        }

        protected override (Vector2 At, float Radius) Target(Turn move) => move switch {
            Turn.Bite => (Spot(CenterX - Radii[Math.Min(_shown.Holes, Maze.Walls - 1)], CenterY), 82f),
            Turn.Shear or Turn.Drink or Turn.Ride or Turn.Wash => (_sheep.At(_floor) - new Vector2(0f, 45f), 84f),
            Turn.Blind or Turn.Haircut => (_farmer.At(_floor) - new Vector2(0f, 80f), 84f),
            Turn.Sweater => (_girl.At(_floor) - new Vector2(0f, 45f), 78f),
            Turn.Trim => (Spot(CenterX + 330f, CenterY + 190f), 86f),
            Turn.Water => (Spot(CenterX + 170f, CenterY + 150f), 120f),
            Turn.Mow => (Spot(CenterX + 300f, CenterY - 220f), 110f),
            Turn.Scarecrow => (Spot(Straw.X, Straw.Y + 50f), 82f),
            Turn.Bull => (Spot(Pasture.X, Pasture.Y + 45f), 82f),
            _ => (Spot(CenterX, 120f), 88f),
        };
        private Vector2 Spot(float x, float height) => new(x, _floor - height);
        /// <summary>A place in the maze. 0 is on the right and it goes counterclockwise, in degrees.</summary>
        private static Vector2 Polar(float radius, float angle) => new(CenterX + radius * MathF.Cos(MathHelper.ToRadians(angle)), CenterY + radius * MathF.Sin(MathHelper.ToRadians(angle)));

        private const float CenterX = 590f, CenterY = 468f, Ground = CenterY - 42f, FarmerX = 108f, FarmerY = 720f;
        /// <summary>How big the walls are, from the outside.</summary>
        private static readonly float[] Radii = [385f, 275f, 165f];
        /// <summary>Where the sheep stands after every wall.</summary>
        private static readonly float[] SheepX = [84f, 262f, 372f, 490f];
        /// <summary>The feet of the scarecrow and of the bull.</summary>
        private static readonly Vector2 Straw = Polar(330f, 70f) - new Vector2(0f, 48f), Pasture = Polar(330f, 4f) - new Vector2(0f, 40f);
        private const float GirlScale = 0.62f, FarmerScale = 0.9f, CloudScale = 0.78f, TractorScale = 0.82f;

        protected override string Title => "LOST IN THE MAIZE";
        protected override string Goal => "There's no way out. She's checked.";
        protected override float Pause(MazeEnding ending) => ending == MazeEnding.SheepThrills ? 2f : 1.4f;
        protected override MazeEnding? End(Maze state) => state.End;
        protected override bool CanUse(Maze state, Turn move) => state.End == null && state.CanUse(move);
        protected override bool IsGood(MazeEnding ending) => ending == MazeEnding.SheepThrills;
        protected override (string Name, string Line) Text(MazeEnding ending) => (MazeEndings.Name(ending), MazeEndings.Line(ending));
        protected override Color ColorOf(Turn move) => move switch {
            Turn.Bite or Turn.Drink or Turn.Shear or Turn.Ride => Palette.Hex(0xCDE8A0),
            Turn.Blind or Turn.Haircut => Palette.Hex(0xBFE3F5),
            Turn.Wash or Turn.Water => Palette.Hex(0xDCE3F5),
            _ => Palette.Hex(0xF3DDB0),
        };
        protected override void Icon(Turn move) => _set.Icon(move);
        protected override void Icon(MazeEnding ending) => _set.Icon(ending);
        protected override void Broken() {
            _pen.Circle(0, 0, 50, Palette.Cream);
            _pen.Circle(0, 0, 44, MazeSprites.Dirt);
            Frame f = _pen.F;
            _pen.F = f.Move(0, -40, 0, 0.56f);
            _set.Girl(_time, 0f, 1f);
            _pen.F = f;
        }

        private readonly MazeSprites _set;
        private readonly Thing _girl, _sheep, _farmer, _shears, _ball, _bucket, _cloud, _tractor, _bull, _saucer;
        private readonly Grip _girlGrip, _sheepGrip, _shearsGrip, _ballGrip, _bucketGrip, _cloudGrip, _tractorGrip;
        private readonly Soft _fluff, _wool, _size, _dusk;
    }
}
