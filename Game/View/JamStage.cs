using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>A bus under a bridge that's too low for it. The rules live in <see cref="Jam"/>.</summary>
    public partial class JamStage : PuzzleStage<Jam, Squeeze, JamEnding> {
        public JamStage(Kit kit) : base(kit, kit.Save.Jam, Jam.New) {
            _set = new JamSprites(_pen, _art);
            _bus = Add();
            _elephant = Add();
            _jar = Add();
            _jack = Add();
            _balloons = Add();
            _driver = Add();
            _front = Add(150f, 9f);
            _back = Add(150f, 9f);
            _load = Add(120f, 7f);
            _long = Add(200f, 12f);
            _lift = Add(90f, 9f);
            _dusk = Add(12f, 7f);

            _jarGrip = new Grip {
                At = () => _jar.At(_floor) - new Vector2(0f, 42f), Half = new Vector2(52f, 65f), Can = () => _shown.Used < Jam.Spoons,
                Drops = [Squeeze.ButterDriver, Squeeze.ButterBus, Squeeze.ButterRoof, Squeeze.ButterElephant], Hint = Squeeze.ButterDriver,
                Draw = () => { _pen.F = _pen.F.Move(0f, -42f); _set.Jar(Jam.Spoons - _shown.Used); }, Tap = () => Greet(_jar),
            };
            _jackGrip = new Grip {
                At = () => _jack.At(_floor) - new Vector2(0f, 26f), Half = new Vector2(52f, 50f), Can = () => _shown.CanUse(Squeeze.Jack), Drops = [Squeeze.Jack],
                Draw = () => { _pen.F = _pen.F.Move(0f, -26f); _set.Jack(0f); }, Tap = () => Greet(_jack),
            };
            _balloonGrip = new Grip {
                At = () => _balloons.At(_floor) - new Vector2(0f, 155f), Half = new Vector2(95f, 95f), Can = () => _shown.CanUse(Squeeze.LetGo), Drops = [Squeeze.LetGo, Squeeze.Lift], Hint = Squeeze.LetGo,
                Draw = () => { _pen.F = _pen.F.Move(0f, -155f); _set.Balloons(_time); }, Tap = () => Greet(_balloons),
            };
            _elephantGrip = new Grip {
                At = () => _elephant.At(_floor) - new Vector2(0f, 100f), Half = new Vector2(105f, 110f), Can = () => _shown.CanUse(Squeeze.Push), Drops = [Squeeze.Push],
                Draw = () => { _pen.F = _pen.F.Move(0f, -100f, 0f, ElephantScale); _set.Elephant(_time, ZooSprites.Mood.Calm, 1f); }, Tap = () => Greet(_elephant),
            };
            _busGrip = new Grip {
                At = () => _bus.At(_floor) - new Vector2(0f, 170f), Half = new Vector2(240f, 165f), Can = () => _shown.CanUse(Squeeze.Drive),
                Pull = d => d.X > 110f ? Squeeze.Drive : d.X < -110f && _shown.CanUse(Squeeze.Reverse) ? Squeeze.Reverse : null, Tap = () => Greet(_bus),
            };
            Begin([_jarGrip, _jackGrip, _balloonGrip, TireGrip(140f, Squeeze.FrontTire), TireGrip(-140f, Squeeze.BackTire), _elephantGrip, _busGrip]);
        }
        private Grip TireGrip(float x, Squeeze move) => new() {
            At = () => _bus.At(_floor) + new Vector2(x, -44f), Half = new Vector2(66f, 62f), Can = () => _shown.CanUse(move), Click = move, Hint = move,
            // Pushing down on it works too.
            Pull = d => d.Y > 45f ? move : null, Finger = p => _bus.At(_floor) + new Vector2(x, -84f + 60f * p),
        };
        private void Greet(Thing who) {
            Poke(who);
            if (who == _bus) _sounds.Horn();
            else if (who == _elephant) _sounds.Moo(0.5f);
            else if (who == _balloons) _sounds.Boing(0.5f);
            else _sounds.Tick();
        }

        protected override void Settle() {
            _wheels = _runs = false;
            _pumped = null;
            _hasPopped = _end == JamEnding.Blowout;
            _front.Target = _shown.FrontIsFlat ? 1f : 0f;
            _back.Target = _shown.BackIsFlat ? 1f : 0f;
            _load.Target = (_shown.IsAboard ? 24f : 0f) + (_shown.HasLetGo ? 9f : 0f);
            _long.Target = 1f;
            _lift.Target = 0f;
            _dusk.Target = _end == JamEnding.ParkingSpot ? 1f : _shown.Time / (Jam.Length + 2f);
            _bus.Go(BusX, 0f);
            _elephant.Go(_shown.IsAboard ? 300f : ElephantX, 0f);
            _jar.Go(JarX, 0f);
            _jack.Go(JackX, 0f);
            _balloons.Go(BusX - 150f, 292f);
            _driver.Go(BusX + 170f, 0f);
            switch (_end) {
                case JamEnding.LowRider:
                    _bus.Go(794f, 0f);
                    break;
                case JamEnding.OpenTop:
                    _bus.Go(790f, 0f);
                    _balloons.Go(640f, 292f);
                    break;
                case JamEnding.Butterfingers:
                    _bus.Go(310f, 30f, 0.22f);
                    _elephant.Go(210f, 300f, 0.1f);
                    break;
                case JamEnding.RaisingTheRoof: _elephant.Go(BusX - 60f, 126f); break;
                case JamEnding.FoodComa: _elephant.Go(ElephantX + 4f, -34f); break;
                case JamEnding.FlightRisk:
                    _elephant.Go(330f, 560f, -0.08f);
                    _balloons.Go(346f, 720f);
                    break;
                case JamEnding.Accordion:
                    _long.Target = 0.5f;
                    _bus.Go(582f, 0f);
                    _elephant.Go(330f, 0f);
                    break;
                case JamEnding.JackedUp:
                    _lift.Target = 1f;
                    _jack.Go(BusX + 20f, 0f);
                    break;
                case JamEnding.RearEnded:
                    _bus.Go(440f, 0f, -0.03f);
                    _elephant.Go(108f, 46f, -0.34f);
                    break;
            }
        }

        protected override void Trail(float dt) {
            if (_dusk.Moving) _skyIsOld = true;
            switch (_end) {
                case JamEnding.LowRider:
                    for (int i = 0; i < Times(4f, dt); i++) _particles.Add(Spot(Particles.Range(620f, 980f), 420f), new Vector2(Particles.Range(-30f, 30f), -110f), 1.4f, 10f, Palette.Hex(0xF2607E));
                    break;
                case JamEnding.Accordion or JamEnding.Blowout:
                    for (int i = 0; i < Times(7f, dt); i++) _particles.Add(Spot(_end == JamEnding.Blowout ? BusX - 150f : 660f, 90f), new Vector2(Particles.Range(-20f, 20f), -90f), 1.5f, 13f, Palette.Hex(0xE8E2F2), 0f, 0f, 16f);
                    break;
            }
        }

        protected override (Vector2 At, float Radius) Target(Squeeze move) => move switch {
            Squeeze.ButterDriver => (Spot(BusX + 172f, 205f), 66f),
            Squeeze.ButterBus => (Spot(BusX - 50f, 205f), 78f),
            Squeeze.ButterRoof => (Spot(BusX + 30f, 372f), 66f),
            Squeeze.ButterElephant => (Spot(ElephantX + 10f, 110f), 92f),
            Squeeze.Lift => (Spot(ElephantX + 10f, 130f), 105f),
            Squeeze.LetGo => (Spot(BusX - 120f, 760f), 150f),
            Squeeze.Push => (Spot(BusX - 200f, 170f), 110f),
            _ => (Spot(BusX + 10f, 60f), 115f),
        };
        private Vector2 Spot(float x, float height) => new(x, _floor - height);
        private const float BusX = 482f, BridgeX = 704f, ElephantX = 128f, JarX = 924f, JackX = 1002f, ElephantScale = 0.62f;

        protected override string Title => "IN A JAM";
        protected override string Goal => "The bus is too tall for the bridge.";
        protected override float Pause(JamEnding ending) => ending == JamEnding.LowRider ? 2f : 1.4f;
        protected override JamEnding? End(Jam state) => state.End;
        protected override bool CanUse(Jam state, Squeeze move) => state.End == null && state.CanUse(move);
        protected override bool IsGood(JamEnding ending) => ending == JamEnding.LowRider;
        protected override (string Name, string Line) Text(JamEnding ending) => (JamEndings.Name(ending), JamEndings.Line(ending));
        protected override Color ColorOf(Squeeze move) => move switch {
            Squeeze.ButterDriver or Squeeze.ButterBus or Squeeze.ButterRoof or Squeeze.ButterElephant => Palette.Hex(0xF6D9B0),
            Squeeze.Drive or Squeeze.Reverse or Squeeze.Jack => Palette.Hex(0xBFE3F5),
            Squeeze.FrontTire or Squeeze.BackTire => Palette.Hex(0xFFD98A),
            _ => Palette.Hex(0xCFE8B8),
        };
        protected override void Icon(Squeeze move) => _set.Icon(move);
        protected override void Icon(JamEnding ending) => _set.Icon(ending);
        protected override void Broken() {
            _pen.Circle(0, 0, 50, Palette.Cream);
            _pen.Circle(0, 0, 44, Palette.Hex(0xBFE3F5));
            Frame f = _pen.F;
            _pen.F = f.Move(-6, -24, 0, 0.14f);
            _set.Bus(_time, new BusLook { Long = 1f, HasRoof = true, HasDriver = true, Fright = 1f });
            _pen.F = f.Move(22, -24, 0, 0.14f);
            _set.Bridge(0f, 0f);
            _pen.F = f;
        }

        private readonly JamSprites _set;
        private readonly Thing _bus, _elephant, _jar, _jack, _balloons, _driver;
        private readonly Grip _jarGrip, _jackGrip, _balloonGrip, _elephantGrip, _busGrip;
        private readonly Soft _front, _back, _load, _long, _lift, _dusk;
    }
}
