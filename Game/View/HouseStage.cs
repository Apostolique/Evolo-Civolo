using System;
using System.Collections.Generic;
using Apos.Shapes;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>
    /// The haunted house. The rules live in <see cref="House"/>. Every move is played by a script that walks
    /// everyone around, and it ends with all of them where the rules say they are.
    /// </summary>
    public partial class HouseStage : Stage<Prank, HouseEnding> {
        public HouseStage(Kit kit) : base(kit, kit.Save.House) {
            _set = new HouseSprites(_pen, _art);

            _inside.MoveTo(new Vector2(_west - 5f, -5f));
            _inside.LineTo(new Vector2(_west - 5f, _attic - 10f));
            _inside.LineTo(new Vector2(110f, _attic - 10f));
            _inside.LineTo(new Vector2(570f, 950f));
            _inside.LineTo(new Vector2(1030f, _attic - 10f));
            _inside.LineTo(new Vector2(_east + 5f, _attic - 10f));
            _inside.LineTo(new Vector2(_east + 5f, -5f));
            _inside.Close();
            _inside.Prepare();

            var random = new Random(7);
            for (int i = 0; i < _stars.Length; i++) {
                _stars[i] = new Vector3(random.NextSingle() * 3000f - 960f, random.NextSingle() * 1800f, 1.5f + random.NextSingle() * 3.5f);
            }

            _night = new Night(_solver);
            foreach (Prank move in _progress.Moves) _night.TryDo(move, out _);
            while (_night.GoOn(out _)) { }
            Remember(_night.Ending);
            Snap();
            Resize(MinHeight);
        }

        public override bool Busy => _scripts.Count > 0 || _grab != Grab.None || _calm < 1.2f;

        public override void Enter() {
            base.Enter();
            _calm = 0f;
            _pop.Pop();
        }
        public override void Resize(float height) {
            _height = height;
            _ground = height * 0.5f + 490f;
            _cloudAt = CloudHome;
            _skyIsOld = true;
        }

        public override void Update(float dt) {
            _time += dt;
            _calm += dt;

            UpdateHands(dt);
            UpdateScripts(_rush ? dt * 3f : dt);
            UpdateAsk(dt);

            _light.Update(dt, 200f, 20f);
            _fire.Update(dt, 90f, 13f);
            _door.Update(dt, 120f, 13f);
            _lid.Update(dt, 160f, 11f);
            _fat.Update(dt, 160f, 11f);
            _hour.Update(dt, 14f, 8f);
            _dawn.Update(dt, 5f, 4.5f);
            _party.Update(dt, 60f, 9f);
            _pop.Update(dt, 130f, 14f);
            _card.Update(dt, 130f, 15f);
            if (_hour.Moving || _dawn.Moving) _skyIsOld = true;

            _hopTime += dt;
            _heartTime += dt;
            _boltTime += dt;
            _bongTime += dt;
            _shake *= MathF.Exp(-6f * dt);
            _flash = MathF.Max(0f, _flash - dt * 3.5f);
            Smolder(dt);
            // Down is the same way for everything here.
            _particles.Update(dt, new Vector2(Width / 2f, 100000f));
        }

        private bool Try(Prank move) {
            if (_scripts.Count > 0) return false;

            House was = _night.House;
            if (!_night.TryDo(move, out House hit)) return false;

            _calm = 0f;
            _askNext = Trick.None;
            _sinceMove = 0f;
            _hour.Target = _night.Moves.Count;
            Persist();
            Run(Play(move, was, hit, _night.House));
            return true;
        }

        private void Restart() {
            PutAway(_night.Ending);
            _night = new Night(_solver);
            _scripts.Clear();
            Persist();
            _particles.Clear();
            _sounds.Whoosh();
            Snap();
            _pop.Pop();
        }

        /// <summary>Shows the house the way it is, with nobody on their way anywhere.</summary>
        private void Snap() {
            House h = _night.House;
            _shown = h;
            _light.Set(h.Lights ? 1f : 0f);
            _fire.Set(h.Fire ? 1f : 0f);
            _door.Set(h.Door ? 1f : 0f);
            _lid.Set(0f);
            _fat.Set(h.Mouse == Mouse.Eaten ? 1f : 0f);
            _hour.Set(_night.Moves.Count);
            _dawn.Set(_night.Ending == HouseEnding.GoodMorning ? 1f : 0f);
            _party.Set(h.Won ? 1f : 0f);
            _card.Set(1f);
            _pop.Set(1f);
            _dial = 0f;
            _rush = false;
            _mouse.Shown = false;
            Settle();
            _skyIsOld = true;
        }

        /// <summary>Puts everyone where they belong in the house that's shown.</summary>
        private void Settle() {
            House h = _shown;
            Put(_cat, h.Cat == Cat.Hiding ? _behindTheChair : h.Cat == Cat.Out ? _porch : CatSpot((Room)h.Cat), h.Cat != Cat.Out);
            _cat.Left = h.Cat == Cat.Kitchen;
            Put(_cook, h.Cook == Cook.KnockedOut ? _doormat : _atTheStove, h.Cook != Cook.Out);
            Put(_grandpa, _inTheChair, h.Grandpa);
            Put(_kid, h.Kid switch {
                Kid.Ladder => _byTheLadder,
                Kid.Climbing => _upTheLadder,
                Kid.Friend => _teaParty,
                _ => _bed,
            }, h.Kid != Kid.Out);
            _kid.Left = h.Kid is Kid.Ladder or Kid.Climbing;
            Put(_ghost, h.Ghost == Ghost.Friend ? _acrossTheTable : _aboveTheTrunk, h.Ghost is Ghost.Awake or Ghost.Friend);
            _ghost.Left = h.Ghost != Ghost.Friend;
        }
        private static void Put(Actor who, Vector2 at, bool shown) {
            who.Path.Clear();
            who.At = at;
            who.Shown = shown;
            who.Fright = 0f;
            who.Left = false;
        }

        // Smoke from the chimney, and the smell of cheese.
        private void Smolder(float dt) {
            if (_fire.Value > 0.5f) {
                for (int i = 0; i < Times(3f, dt); i++) {
                    _particles.Add(P(_chimney + Particles.Range(-14f, 14f), _chimneyTop), new Vector2(Particles.Range(8f, 30f), -70f), 2f, 11f, new Color(Palette.Hex(0xC9C2DC), 0.35f), drag: 0.4f, grow: 11f);
                }
            }
            if (_shown.Won) {
                for (int i = 0; i < Times(6f, dt); i++) {
                    Color c = Random.Shared.Next(3) switch { 0 => Palette.LavaHot, 1 => Palette.WaterLight, _ => Palette.Hex(0xFF7FA5) };
                    _particles.Add(P(Particles.Range(150f, 990f), Particles.Range(20f, 560f)), new Vector2(0f, -60f), 1.2f, 7f, c, drag: 0.5f);
                }
            }
        }

        /// <summary>A spot in the house. X is the same as on the screen and Y goes up from the ground.</summary>
        private Vector2 P(float x, float y) => new(x, _ground - y);
        private Vector2 P(Vector2 at) => P(at.X, at.Y);

        private static float FloorOf(Room room) => room switch { Room.Attic => _attic, Room.Bedroom => _upstairs, _ => 0f };
        private static Vector2 CatSpot(Room room) => new(room switch { Room.Attic => 390f, Room.Bedroom => 385f, Room.Parlor => 436f, _ => 762f }, FloorOf(room));
        private static Vector2 CheeseSpot(Room room) => new(room switch { Room.Attic => 480f, Room.Bedroom => 430f, Room.Parlor => 440f, _ => 775f }, FloorOf(room));
        private static Vector2 GhostSpot(Room room) => new(room switch { Room.Bedroom => 700f, Room.Parlor => 490f, _ => 760f }, FloorOf(room) + 120f);
        private Room? RoomAt(Vector2 p) {
            float y = _ground - p.Y;
            if (p.X is < 70f or > 1070f || y is < -70f or > 1010f) return null;
            return y > _attic ? Room.Attic : y > _upstairs ? Room.Bedroom : p.X < _divide ? Room.Parlor : Room.Kitchen;
        }

        protected override IReadOnlyList<Prank> Done => _night.Moves;
        protected override int Fatal => _night.Fatal;
        protected override bool IsGood(HouseEnding ending) => ending == HouseEnding.Boo;
        protected override (string Name, string Line) Text(HouseEnding ending) => (HouseEndings.Name(ending), HouseEndings.Line(ending));
        protected override Color ColorOf(Prank move) => move.Trick switch {
            Trick.Lightning or Trick.Rain => Palette.Hex(0x4650C4),
            _ => RoomColor(move.Room),
        };
        protected override void Icon(Prank move) => _set.Icon(move.Trick);
        protected override void Icon(HouseEnding ending) => _set.Icon(ending);
        protected override void Broken() {
            _pen.Circle(0, 0, 50, Palette.Cream);
            _set.SmallHouse(true);
        }
        protected override float Newest => MathF.Min(1f, _sinceMove * 5f);

        /// <summary>Someone who can walk around.</summary>
        private class Actor {
            public Vector2 At;
            public readonly Queue<Vector2> Path = new();
            public float Speed;
            /// <summary>1 when they're scared.</summary>
            public float Fright;
            public bool Left, Shown;

            public bool Moving => Path.Count > 0;

            public void Update(float dt) {
                float left = Speed * dt;
                while (left > 0f && Path.TryPeek(out Vector2 to)) {
                    Vector2 way = to - At;
                    float d = way.Length();
                    if (MathF.Abs(way.X) > 1f) Left = way.X < 0f;
                    if (d > left) {
                        At += way / d * left;
                        break;
                    }
                    At = to;
                    left -= d;
                    Path.Dequeue();
                }
            }
        }

        private const float _upstairs = 310f, _attic = 600f, _top = 960f;
        private const float _west = 130f, _east = 1010f, _divide = 604f;
        private const float _ladder = 642f, _chimney = 500f, _chimneyTop = 1022f;

        private static readonly Vector2 _doorway = new(212f, 0f), _porch = new(60f, -8f), _faraway = new(-140f, -8f), _doormat = new(236f, 0f);
        private static readonly Vector2 _atTheStove = new(862f, 0f), _inTheChair = new(342f, 10f), _behindTheChair = new(296f, 24f);
        private static readonly Vector2 _bed = new(850f, _upstairs), _byTheLadder = new(708f, _upstairs), _upTheLadder = new(_ladder, 440f);
        private static readonly Vector2 _aboveTheTrunk = new(800f, 712f), _teaParty = new(600f, _attic), _acrossTheTable = new(440f, 662f);
        private static readonly Vector2 _mouseHole = new(690f, 0f), _shelf = new(752f, 196f), _clock = new(228f, _upstairs);

        private readonly HouseSprites _set;
        private readonly Solver<House, Prank> _solver = new();
        private readonly Particles _particles = new();
        /// <summary>Every room at once, and a bit more. The roof hides its slanted sides.</summary>
        private readonly ShapePath _inside = new();
        private readonly Vector3[] _stars = new Vector3[110];
        private readonly Actor _cat = new(), _cook = new(), _grandpa = new(), _kid = new(), _ghost = new(), _mouse = new();

        private Night _night;
        /// <summary>What's on the screen so far. It catches up with the rules during a script.</summary>
        private House _shown;

        private float _ground;
        private float _calm, _sinceMove = 1f;
        private float _shake, _flash;
        /// <summary>How far the hands of the clock were turned, in turns of the big one.</summary>
        private float _dial;
        private Spring _light, _fire, _door, _lid, _fat, _hour, _dawn, _party, _pop;
    }
}
