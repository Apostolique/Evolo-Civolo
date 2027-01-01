using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>
    /// A fridge with a truck in it. The rules live in <see cref="Fridge"/>. Everyone stands still like a toy while the light
    /// is on, and gets going when the door closes.
    /// </summary>
    public partial class FridgeStage : Stage<Chore, FridgeEnding> {
        public FridgeStage(Kit kit) : base(kit, kit.Save.Fridge) {
            _set = new FridgeSprites(_pen, _art);
            _things = [_truck, _penguin, _mouse, _bread, _milk];
            _run = new Errand(_solver);
            foreach (Chore move in _progress.Moves) _run.TryDo(move);
            Remember(_run.Ending);
            Resize(MinHeight);
            Snap();
        }

        public override bool Busy => _scripts.Any || _grab != Grab.None || _calm < 1.2f;

        public override void Enter() {
            base.Enter();
            _calm = 0f;
            _pop.Pop();
        }
        public override void Resize(float height) {
            _height = height;
            _floor = height * 0.5f + 330f;
            _skyIsOld = true;
        }

        public override void Update(float dt) {
            _time += dt;
            _calm += dt;

            UpdateHands(dt);
            _scripts.Update(_rush ? dt * 3f : dt);
            if (!_scripts.Any) _rush = false;
            UpdateAsk(dt);

            foreach (Thing thing in _things) thing.Update(dt);
            _door.Update(dt, 120f, 17f);
            _dial.Update(dt, 140f, 15f);
            _dark.Update(dt, 90f, 19f);
            _warm.Update(dt, 20f, 9f);
            _melt.Update(dt, 16f, 8f);
            _truckIce.Update(dt, 22f, 9f);
            _sauceIce.Update(dt, 22f, 9f);
            _hard.Update(dt, 22f, 9f);
            _bend.Update(dt, 190f, 11f);
            _mold.Update(dt, 90f, 9f);
            _fat.Update(dt, 90f, 9f);
            _age.Update(dt, 20f, 9f);
            _flood.Update(dt, 14f, 7f);
            _pull.Update(dt, 170f, 12f);
            _pop.Update(dt, 130f, 14f);
            _card.Update(dt, 130f, 15f);
            _shake *= MathF.Exp(-6f * dt);
            Trail(dt);
            _particles.Update(dt, new Vector2(Width / 2f, 100000f));
        }

        private bool Try(Chore move) {
            if (_scripts.Any) return false;

            Fridge was = _run.Fridge;
            if (!_run.TryDo(move)) return false;

            _calm = 0f;
            _asking = null;
            _sinceMove = 0f;
            Persist();
            _scripts.Run(Play(move, was, _run.Fridge));
            return true;
        }

        private void Restart() {
            PutAway(_run.Ending);
            _run = new Errand(_solver);
            _scripts.Clear();
            Persist();
            _particles.Clear();
            _sounds.Whoosh();
            Snap();
            _pop.Pop();
        }

        /// <summary>Shows everything the way it is, with nothing on its way anywhere.</summary>
        private void Snap() {
            _shown = _run.Fridge;
            Settle();
            foreach (Thing thing in _things) thing.Land();
            _door.Set(1f);
            _dial.Set(_dial.Target);
            _dark.Set(_dark.Target);
            _warm.Set(_warm.Target);
            _melt.Set(_melt.Target);
            _truckIce.Set(_truckIce.Target);
            _sauceIce.Set(_sauceIce.Target);
            _hard.Set(_hard.Target);
            _bend.Set(_bend.Target);
            _mold.Set(_mold.Target);
            _fat.Set(_fat.Target);
            _age.Set(_age.Target);
            _flood.Set(_flood.Target);
            _pull.Set(0f);
            _card.Set(1f);
            _pop.Set(1f);
            _shake = 0f;
            _mouseRuns = false;
            _rush = false;
            _skyIsOld = true;
        }

        /// <summary>Puts everyone where they belong.</summary>
        private void Settle() {
            Fridge f = _shown;
            _end = f.End;

            _truck.Go(TruckX, FridgeSprites.Shelf, 0f);
            _penguin.Go(f.PenguinIsOut ? 360f : 320f, f.PenguinIsOut ? FridgeSprites.Bottom : FridgeSprites.Freezer, 0f);
            _mouse.Go(160f, FridgeSprites.Bottom, 0f);
            _milk.Go(970f, FridgeSprites.PanelTop, 0f);
            if (f.HasRamp) _bread.Go(_ramp.X, _ramp.Y, RampAngle);
            else _bread.Go(330f, FridgeSprites.Top + 30f, 0f);

            switch (_end) {
                case FridgeEnding.SpecialDelivery: _truck.Go(890f, 0f, 0f); break;
                case FridgeEnding.DropOff: _truck.Go(560f, 196f, 1.2f); break;
                case FridgeEnding.TooFresh: _truck.Go(566f, 80f, 0.62f); break;
                case FridgeEnding.MidnightSnack: _mouse.Go(500f, FridgeSprites.Bottom, 0f); break;
                case FridgeEnding.IceCreamTruck:
                    _penguin.Go(530f, FridgeSprites.Bottom, 0f);
                    _mouse.Go(400f, FridgeSprites.Bottom, 0f);
                    break;
                case FridgeEnding.BreadSled:
                    _bread.Go(840f, 30f, 0f);
                    _penguin.Go(830f, 52f, 0f);
                    break;
                case FridgeEnding.LightsOut:
                    _penguin.Go(560f, FridgeSprites.Bottom, 0f);
                    _mouse.Go(350f, FridgeSprites.Bottom, 0f);
                    break;
                case FridgeEnding.PastItsDate: _milk.Go(890f, 0f, 0f); break;
            }
            _breadIsGone = _end == FridgeEnding.MidnightSnack;
            _party = _end == FridgeEnding.LightsOut;
            _dial.Target = _warm.Target = f.IsWarm ? 1f : 0f;
            _dark.Target = _end == FridgeEnding.LightsOut ? 1f : 0f;
            _melt.Target = f.PenguinIsOut ? 1f : 0f;
            _truckIce.Target = f.TruckIsFrozen ? 1f : 0f;
            _sauceIce.Target = f.SauceIsFrozen ? 1f : 0f;
            _hard.Target = f.HasRamp && f.RampIsHard ? 1f : 0f;
            _bend.Target = _end == FridgeEnding.TooFresh ? 1f : 0f;
            _mold.Target = _end == FridgeEnding.ScienceProject ? 1f : 0f;
            _fat.Target = _end == FridgeEnding.MidnightSnack ? 1f : f.MouseIsFull ? 0.55f : 0f;
            _age.Target = _end == FridgeEnding.PastItsDate ? 1f : f.Nights * 0.2f;
            _flood.Target = _end == FridgeEnding.Meltdown ? 1f : 0f;
        }

        // What comes out of things on its own.
        private void Trail(float dt) {
            if (_end == FridgeEnding.HotStuff && !_scripts.Any) {
                for (int i = 0; i < Times(40f, dt); i++) _particles.Add(MousePose.At + new Vector2(Particles.Range(-20f, 20f), -24f), new Vector2(Particles.Range(-40f, 40f), Particles.Range(-130f, -40f)), 0.6f, Particles.Range(8f, 17f), i % 2 == 0 ? Palette.Lava : Palette.LavaHot, -120f);
            }
            if (_end == FridgeEnding.Meltdown) {
                for (int i = 0; i < Times(8f, dt); i++) _particles.Add(_penguin.At(_floor) + new Vector2(Particles.Range(-40f, 40f), -130f), new Vector2(Particles.Range(-20f, 20f), -120f), 1.3f, Particles.Range(10f, 20f), new Color(Palette.Cream, 0.7f), 0f, 0.5f, 16f);
            }
            if (_end == FridgeEnding.PastItsDate) {
                for (int i = 0; i < Times(5f, dt); i++) _particles.Add(_milk.At(_floor) + new Vector2(Particles.Range(-40f, 40f), -170f), new Vector2(Particles.Range(-25f, 25f), -90f), 1.5f, Particles.Range(8f, 15f), new Color(Palette.Hex(0xA9C765), 0.8f), 0f, 0f, 10f);
            }
            if (_shown.Won && !_scripts.Any) {
                for (int i = 0; i < Times(7f, dt); i++) _particles.Add(new Vector2(Particles.Range(60f, 1020f), _floor - Particles.Range(100f, 1000f)), Vector2.Zero, 1.2f, Particles.Range(4f, 9f), Random.Shared.Next(2) == 0 ? Palette.LavaHot : Palette.Cream);
            }
            // What the heat does to a freezer.
            if (_melt.Value > 0.5f && _flood.Value < 0.1f) {
                for (int i = 0; i < Times(5f, dt); i++) _particles.Add(new Vector2(Particles.Range(470f, 590f), _floor - FridgeSprites.Freezer + 24f), new Vector2(0f, 60f), 0.85f, Particles.Range(5f, 9f), Palette.Hex(0x3FA9DC), 1500f);
            }
        }

        /// <summary>Someone who can go places. The height is from the floor.</summary>
        private class Thing {
            public Spring X, Y, A;

            public Vector2 At(float floor) => new(X.Value, floor - Y.Value);
            public Frame Frame(float floor, float scale = 1f) => new(At(floor), A.Value, scale);
            public void Go(float x, float y, float a) {
                X.Target = x;
                Y.Target = y;
                A.Target = a;
            }
            public void Put(float x, float y, float a) {
                X.Set(x);
                Y.Set(y);
                A.Set(a);
            }
            public void Land() => Put(X.Target, Y.Target, A.Target);
            public void Update(float dt) {
                X.Update(dt, 130f, 17f);
                Y.Update(dt, 130f, 17f);
                A.Update(dt, 130f, 15f);
            }
        }

        private (Vector2 At, bool Flip) MousePose {
            get {
                if (_end != FridgeEnding.HotStuff || !_mouseRuns && _scripts.Any) return (_mouse.At(_floor), false);
                float t = _time * 2.6f;
                return (new Vector2(560f + MathF.Cos(t) * 420f, _floor + 20f), MathF.Sin(t) > 0f);
            }
        }

        private Vector2 DialAt => new(672f, _floor - 640f);
        private Vector2 BulbAt => new(470f, _floor - FridgeSprites.Freezer + 24f);
        private Vector2 CheeseSpot => DoorSpot(0.29f, FridgeSprites.PanelTop);
        private Vector2 SauceSpot => DoorSpot(0.5f, FridgeSprites.PanelLow);
        private Vector2 DoorSpot(float along, float height) => new(FridgeSprites.Front + 30f + (FridgeSprites.Door - 30f) * _door.Value * along, _floor - height);
        private const float TruckX = 242f;
        /// <summary>The middle of the bread when it goes from the shelf to the front of the fridge.</summary>
        private static readonly Vector2 _ramp = new(592f, 172f);
        private const float RampAngle = 0.66f;

        protected override IReadOnlyList<Chore> Done => _run.Moves;
        protected override int Fatal => _run.Fatal;
        protected override bool IsGood(FridgeEnding ending) => ending == FridgeEnding.SpecialDelivery;
        protected override (string Name, string Line) Text(FridgeEnding ending) => (FridgeEndings.Name(ending), FridgeEndings.Line(ending));
        protected override Color ColorOf(Chore move) => move switch {
            Chore.Dial => Palette.Hex(0xF2A03D),
            Chore.Close => Palette.Hex(0x3E9FC4),
            Chore.Bulb => Palette.Hex(0x6F6480),
            Chore.Drive => Palette.Hex(0xE8413C),
            Chore.BreadToShelf or Chore.BreadToFreezer => Palette.Hex(0x58C46B),
            Chore.CheeseToMouse or Chore.CheeseToDriver => Palette.Hex(0x8E6FD0),
            _ => Palette.Hex(0x2F9A7C),
        };
        protected override void Icon(Chore move) => _set.Icon(move);
        protected override void Icon(FridgeEnding ending) => _set.Icon(ending);
        protected override void Broken() {
            _pen.Circle(0, 0, 50, Palette.Cream);
            _pen.Circle(0, 0, 44, Palette.Hex(0xBFE3E0));
            Frame f = _pen.F;
            _pen.F = f.Move(4, -24, 0, 0.25f);
            _set.Truck(0f, 0f, FridgeSprites.Driver.Dizzy, false);
            _pen.F = f;
        }
        protected override float Newest => MathF.Min(1f, _sinceMove * 5f);

        private readonly FridgeSprites _set;
        private readonly Solver<Fridge, Chore> _solver = new();
        private readonly Scripts _scripts = new();
        private readonly Particles _particles = new();
        private readonly Thing _truck = new(), _penguin = new(), _mouse = new(), _bread = new(), _milk = new();
        private readonly Thing[] _things;

        private Errand _run;
        /// <summary>What's on the screen so far. It catches up with the rules during a script.</summary>
        private Fridge _shown;
        private FridgeEnding? _end;
        private bool _breadIsGone, _mouseRuns, _party, _rush;

        private float _floor, _calm, _sinceMove = 1f, _shake;
        private Spring _door, _dial, _dark, _warm, _melt, _truckIce, _sauceIce, _hard, _bend, _mold, _fat, _age, _flood, _pull, _pop;
    }
}
