using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>
    /// The plane that nobody is flying. The rules live in <see cref="Flight"/>. Everyone in it has a spot in the plane's
    /// own frame, so they tip with it. Every move is played by a script.
    /// </summary>
    public partial class FlightStage : Stage<Stunt, FlightEnding> {
        public FlightStage(Kit kit) : base(kit, kit.Save.Flight) {
            _set = new FlightSprites(_pen, _art);

            var random = new Random(5);
            for (int i = 0; i < _stars.Length; i++) _stars[i] = new Vector3(random.NextSingle() * 3000f - 960f, random.NextSingle() * 1300f, 2f + random.NextSingle() * 3f);

            _trip = new Trip(_solver);
            foreach (Stunt move in _progress.Moves) _trip.TryDo(move, out _);
            Remember(_trip.Ending);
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
            _middle = height * 0.5f - 130f;
            _skyIsOld = true;
        }

        public override void Update(float dt) {
            _time += dt;
            _calm += dt;

            UpdateHands(dt);
            UpdateScripts(_rush ? dt * 3f : dt);
            UpdateAsk(dt);

            float loop = _end == FlightEnding.UnaccompaniedMinor && _looping ? 1.3f : 0f;
            _loop = loop > 0f ? (_loop + loop * dt) % MathF.Tau : 0f;
            _altitude.Update(dt, 26f, 9f);
            _tip.Update(dt, 150f, 17f);
            _bob.Update(dt, 240f, 15f);
            _neck.Update(dt, 90f, 12f);
            _look.Update(dt, 90f, 12f);
            _hole.Update(dt, 200f, 13f);
            _exit.Update(dt, 170f, 20f);
            _door.Update(dt, 170f, 20f);
            _bin.Update(dt, 170f, 13f);
            _light.Update(dt, 200f, 20f);
            _runway.Update(dt, 14f, 7f);
            _flock.Update(dt, 20f, 7f);
            _chute.Update(dt, 70f, 10f);
            _cloud.Update(dt, 40f, 10f);
            _pop.Update(dt, 130f, 14f);
            _card.Update(dt, 130f, 15f);
            if (_altitude.Moving) _skyIsOld = true;

            _shake *= MathF.Exp(-6f * dt);
            _bonk = MathF.Max(0f, _bonk - dt * 2f);
            _rattle = MathF.Max(0f, _rattle - dt * 1.6f);
            _heartTime += dt;
            _lockTime += dt;
            Trail(dt);
            // Down is the same way for everything here.
            _particles.Update(dt, new Vector2(Width / 2f, 100000f));
        }

        private bool Try(Stunt move) {
            if (_scripts.Any) return false;

            Flight was = _trip.Flight;
            if (!_trip.TryDo(move, out Flight hit)) return false;

            _calm = 0f;
            _asking = null;
            _sinceMove = 0f;
            Persist();
            _scripts.Run(Play(move, was, hit, _trip.Flight));
            return true;
        }

        private void Restart() {
            PutAway(_trip.Ending);
            _trip = new Trip(_solver);
            _scripts.Clear();
            Persist();
            _particles.Clear();
            _sounds.Whoosh();
            Snap();
            _pop.Pop();
        }

        /// <summary>Shows the plane the way it is, with nobody on their way anywhere.</summary>
        private void Snap() {
            _shown = _trip.Flight;
            Settle();
            _altitude.Set(_altitude.Target);
            _neck.Set(_neck.Target);
            _look.Set(_look.Target);
            _hole.Set(_hole.Target);
            _exit.Set(_exit.Target);
            _door.Set(0f);
            _bin.Set(_bin.Target);
            _light.Set(_light.Target);
            _runway.Set(_runway.Target);
            _flock.Set(_flock.Target);
            _chute.Set(_chute.Target);
            _cloud.Set(_cloud.Target);
            _tip.Set(0f);
            _bob.Set(0f);
            _card.Set(1f);
            _pop.Set(1f);
            _lean = _shake = _bonk = _rattle = 0f;
            _bulge = -1f;
            _heartTime = _lockTime = 9f;
            _rush = false;
            _drop.Shown = false;
            // Right over it.
            _airport = 2.6f;
            _skyIsOld = true;
        }

        /// <summary>Puts everyone where they belong on the plane that's shown.</summary>
        private void Settle() {
            Flight f = _shown;
            _end = f.End;
            _altitude.Target = f.Altitude;
            _light.Target = f.Unbuckled ? 0f : 1f;
            _bin.Target = f.BinIsOpen ? 1f : 0f;
            _neck.Target = _end == FlightEnding.Convertible ? 2f : _end == FlightEnding.AirSick || f.Won || !f.GiraffeIsFed ? 1f : 0f;
            _look.Target = _end == FlightEnding.FreshAir ? 1f : 0f;
            _hole.Target = _end == FlightEnding.Convertible ? 1f : 0f;
            _exit.Target = _end is FlightEnding.FreshAir or FlightEnding.FreeFall ? 1f : 0f;
            _runway.Target = f.Won ? 1f : 0f;
            _flock.Target = _end == FlightEnding.FrequentFlyers ? 1f : 0f;
            _chute.Target = _end is FlightEnding.FreeFall or FlightEnding.NoRefills ? 1f : 0f;
            _cloud.Target = _end == FlightEnding.SeventhHeaven ? 1f : 0f;
            _wired = _end == FlightEnding.DoubleEspresso;
            _looping = _end == FlightEnding.UnaccompaniedMinor;
            _splats = _end == FlightEnding.FoodFight ? _mess.Length : 0;

            _captain.Put(new Vector2(CaptainX(f.Captain), FlightSprites.Floor), !CaptainIsOut);
            _cart.Put(new Vector2(PlaceX(f.Cart), FlightSprites.Floor), f.HasCart);
            _kid.Put(new Vector2(KidX(f.Kid), FlightSprites.Floor), !KidIsOut);
            _seated = f.Kid == 0;
        }
        private bool CaptainIsOut => _shown.End == FlightEnding.FreeFall && _shown.Captain >= 2;
        private bool KidIsOut => _shown.End == FlightEnding.FreeFall && _shown.Unbuckled;

        // What comes out of the plane on its own.
        private void Trail(float dt) {
            if (_end == FlightEnding.UnaccompaniedMinor && _looping) {
                for (int i = 0; i < Times(26f, dt); i++) _particles.Add(Body.At(-480f, -40f), Vector2.Zero, 1.6f, 13f, new Color(Palette.Cream, 0.5f), grow: 12f);
            }
            if (_shown.Won && _runway.Value > 0.9f) {
                for (int i = 0; i < Times(10f, dt); i++) {
                    Color c = Random.Shared.Next(3) switch { 0 => Palette.LavaHot, 1 => Palette.Cream, _ => Palette.Hex(0xFF7FA5) };
                    _particles.Add(new Vector2(Particles.Range(40f, 1040f), _middle - Particles.Range(260f, 620f)), new Vector2(0f, 60f), 2f, 7f, c, 40f, 0.5f);
                }
            }
            if (_end == FlightEnding.Submarine) {
                for (int i = 0; i < Times(5f, dt); i++) _particles.Add(Body.At(Particles.Range(-420f, 420f), 200f), new Vector2(0f, -90f), 1.2f, Particles.Range(4f, 10f), new Color(Palette.Ice, 0.7f));
            }
            if (_end == FlightEnding.RoundTrip) _airport += dt;
            if (_exit.Value > 0.3f) {
                for (int i = 0; i < Times(24f, dt); i++) {
                    Vector2 from = Body.At(FlightSprites.DoorX + Particles.Range(-420f, 60f), Particles.Range(-40f, 150f)), to = Body.At(FlightSprites.DoorX, 50f);
                    _particles.Add(from, (to - from) * 2.6f, 0.38f, 3f, new Color(Palette.Cream, 0.6f), streak: true);
                }
            }
            if (_wired) {
                for (int i = 0; i < Times(14f, dt); i++) _particles.Add(Body.At(WiredAt(0f).X, WiredAt(0f).Y + 60f), new Vector2(0f, -40f), 0.4f, 8f, new Color(Palette.LavaHot, 0.7f));
            }
        }

        /// <summary>Where the plane is. X goes toward the nose.</summary>
        private Frame Body => new(new Vector2(Width / 2f, _middle + _bob.Value + MathF.Sin(_time * 1.2f) * 6f * (1f - _runway.Value)), _tip.Value + _loop + MathF.Sin(_time * 0.9f) * 0.008f * (1f - _runway.Value));
        /// <summary>The hand, the way the plane sees it.</summary>
        private Vector2 HandInside {
            get {
                Frame b = Body;
                Vector2 d = Hand - b.Origin;
                float c = MathF.Cos(b.Rotation), s = MathF.Sin(b.Rotation);
                return new Vector2(d.X * c + d.Y * s, d.X * s - d.Y * c);
            }
        }

        private static float PlaceX(int place) => place == 0 ? -336f : -310f + 165f * place;
        private static float CaptainX(int place) => place == Flight.Cockpit ? 342f : PlaceX(place);
        private static float KidX(int step) => step switch { 0 => -240f, 1 => -64f, 2 => 96f, 3 => 226f, _ => 344f };
        /// <summary>After all that coffee.</summary>
        private Vector2 WiredAt(float ago) {
            float t = (_time - ago) * 5.5f;
            return new Vector2(-70f + MathF.Sin(t) * 290f, FlightSprites.Floor + MathF.Abs(MathF.Sin(t * 2.3f)) * 74f);
        }
        private const float _captainSize = 1.08f, _kidSize = 0.9f, _cartSize = 1.12f;

        /// <summary>The top of the sea.</summary>
        private float Sea {
            get {
                float a = MathHelper.Clamp(_altitude.Value, 0f, Flight.Top - 0.001f);
                return _middle + MathHelper.Lerp(_seas[(int)a], _seas[(int)a + 1], a % 1f);
            }
        }
        private Vector2 GooseAt => new Vector2(800f, _middle - 385f) + new Vector2(MathF.Sin(_time * 0.8f) * 22f, MathF.Sin(_time * 1.7f) * 13f);

        protected override IReadOnlyList<Stunt> Done => _trip.Moves;
        protected override int Fatal => _trip.Fatal;
        protected override bool IsGood(FlightEnding ending) => ending == FlightEnding.SmoothLanding;
        protected override (string Name, string Line) Text(FlightEnding ending) => (FlightEndings.Name(ending), FlightEndings.Line(ending));
        protected override Color ColorOf(Stunt move) => move switch {
            Stunt.NoseDown => Palette.Hex(0x3E8FC4),
            Stunt.NoseUp => Palette.Hex(0x7BC6E8),
            Stunt.Shake => Palette.Hex(0xB48AE0),
            Stunt.Sign => Palette.Hex(0xE58A3C),
            Stunt.Exit => Palette.Hex(0xE0607E),
            Stunt.FeedGiraffe => Palette.Hex(0xF2B33D),
            Stunt.FeedCaptain => Palette.Hex(0x3D4590),
            Stunt.FeedKid => Palette.Hex(0xC8452E),
            _ => Palette.Hex(0xB9AEC6),
        };
        protected override void Icon(Stunt move) => _set.Icon(move);
        protected override void Icon(FlightEnding ending) => _set.Icon(ending);
        protected override void Broken() {
            _pen.Circle(0, 0, 50, Palette.Cream);
            _pen.Circle(0, 0, 44, Palette.Hex(0xBFE3E0));
            Frame f = _pen.F;
            _pen.F = f.Move(0, 0, 0.7f, 0.8f);
            _set.Small();
            _pen.F = f;
            _pen.Line(-6, 22, 4, 6, 3, Palette.Ink);
            _pen.Line(4, 6, -6, -4, 3, Palette.Ink);
            _pen.Line(-6, -4, 6, -20, 3, Palette.Ink);
        }
        protected override float Newest => MathF.Min(1f, _sinceMove * 5f);

        private static readonly float[] _seas = [-300f, 392f, 500f, 610f, 1500f];
        /// <summary>Where the food lands.</summary>
        private static readonly (float X, float Y, float Size, uint Color)[] _mess = [
            (-120f, 60f, 24f, 0x3FB56B), (-330f, 110f, 17f, 0xE8413C), (10f, 10f, 19f, 0x7ED36B), (220f, 110f, 23f, 0xE8413C), (-250f, 130f, 20f, 0x7ED36B), (120f, 60f, 16f, 0x3FB56B), (-30f, 130f, 18f, 0xE8413C),
        ];

        private readonly FlightSprites _set;
        private readonly Solver<Flight, Stunt> _solver = new();
        private readonly Particles _particles = new();
        private readonly Vector3[] _stars = new Vector3[70];
        private readonly Actor _captain = new(), _cart = new(), _kid = new();
        /// <summary>Something on its way down to the sea, on the screen and not in the plane.</summary>
        private readonly Actor _drop = new();

        private Trip _trip;
        /// <summary>What's on the screen so far. It catches up with the rules during a script.</summary>
        private Flight _shown;
        private FlightEnding? _end;
        private bool _seated, _wired, _looping;
        private int _splats;

        private float _middle;
        private float _calm, _sinceMove = 1f;
        private float _shake, _bonk, _rattle, _loop;
        /// <summary>How far the plane tips by itself, during a script.</summary>
        private float _lean;
        /// <summary>How far up the neck the salad is, or -1.</summary>
        private float _bulge = -1f;
        private float _heartTime = 9f;
        private Vector2 _heartAt;
        private Spring _altitude, _tip, _bob, _neck, _look, _hole, _exit, _door, _bin, _light, _runway, _flock, _chute, _cloud, _pop;
    }
}
