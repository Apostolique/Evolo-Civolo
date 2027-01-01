using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>A metro car with a cow in it. The rules live in <see cref="Metro"/>.</summary>
    public partial class MetroStage : PuzzleStage<Metro, Commute, MetroEnding> {
        public MetroStage(Kit kit) : base(kit, kit.Save.Metro, Metro.New) {
            _set = new MetroSprites(_pen, _art);
            _cow = Add();
            _man = Add();
            _inspector = Add();
            _item = Add();
            _doors = Add(60f, 13f);
            _milk = Add(90f, 9f);
            _arm = Add(90f, 12f);
            _flood = Add(7f, 4f);

            _brakeGrip = new Grip { At = () => new Vector2(BrakeX, _floor - 900f), Half = new Vector2(60f, 90f), Pull = p => p.Y > 90f ? Commute.Brake : null, Hint = Commute.Brake, Finger = p => new Vector2(BrakeX, _floor - 890f + 60f * p) };
            _hatGrip = new Grip { At = () => Home(Commute.Hat), Half = new Vector2(85f, 60f), Can = () => _shown.CanUse(Commute.Hat), Drops = [Commute.Hat], Draw = _set.Hat, Hint = Commute.Hat };
            _paperGrip = new Grip { At = () => Home(Commute.Paper), Half = new Vector2(95f, 70f), Can = () => _shown.CanUse(Commute.Paper), Drops = [Commute.Paper], Draw = _set.Paper, Hint = Commute.Paper };
            _ticketGrip = new Grip { At = () => Home(Commute.Ticket), Half = new Vector2(70f, 60f), Can = () => _shown.CanUse(Commute.Ticket), Drops = [Commute.Ticket], Draw = _set.Ticket, Hint = Commute.Ticket };
            _flowersGrip = new Grip { At = () => Home(Commute.Flowers), Half = new Vector2(75f, 80f), Can = () => _shown.CanUse(Commute.Flowers), Drops = [Commute.Flowers], Draw = _set.Flowers, Hint = Commute.Flowers };
            _broomGrip = new Grip { At = () => Home(Commute.Broom), Half = new Vector2(55f, 160f), Can = () => _shown.CanUse(Commute.Broom), Drops = [Commute.Broom], Draw = _set.Broom, Hint = Commute.Broom };
            _milkGrip = new Grip { At = () => new Vector2(CowX - 44f, _floor - 110f), Half = new Vector2(85f, 75f), Can = () => _shown.Milk > 0, Pull = p => p.Y > 70f ? Commute.Milk : null, Hint = Commute.Milk, Finger = p => new Vector2(CowX - 44f, _floor - 110f + 60f * p) };
            var right = new Grip { At = () => new Vector2(DoorX + 200f, _floor - 350f), Half = new Vector2(75f, 350f), Pull = p => p.X < -110f ? Commute.Go : null, Hint = Commute.Go, Finger = p => new Vector2(DoorX + 190f - 150f * p, _floor - 350f) };
            var left = new Grip { At = () => new Vector2(DoorX - 195f, _floor - 580f), Half = new Vector2(60f, 100f), Pull = p => p.X > 110f ? Commute.Go : null };
            _cowGrip = new Grip { At = () => new Vector2(CowX + 50f, _floor - 260f), Half = new Vector2(240f, 190f), Pull = p => p.X > 210f ? Commute.GetOff : null, Tap = () => { Poke(_cow); _sounds.Moo(); }, Hint = Commute.GetOff, Finger = p => new Vector2(CowX + 30f + 190f * p, _floor - 230f) };
            var manGrip = new Grip { At = () => new Vector2(ManX, _floor - 320f), Half = new Vector2(80f, 110f), Tap = () => { Poke(_man); _sounds.Pop(-0.4f); } };
            _rightGrip = right;
            _leftGrip = left;
            Begin(_brakeGrip, _hatGrip, _paperGrip, _ticketGrip, _flowersGrip, _broomGrip, _milkGrip, right, left, _cowGrip, manGrip);
        }

        protected override void Settle() {
            _track = _shown.Stop;
            _meal = null;
            _walk = 0f;
            _ajar = 0f;
            _cow.Go(CowX, 0f);
            _man.Go(ManX, 0f);
            _inspectorStop = _shown.Stop > Metro.Museum ? Metro.Museum + 1 : Metro.Museum;
            _inspector.Go(_inspectorStop == Metro.Museum ? 745f : 905f, 30f);
            _doors.Target = 1f;
            _milk.Target = _shown.Milk;
            _arm.Target = 0f;
            _flood.Target = 0f;

            switch (_end) {
                case MetroEnding.EndOfTheLine: _track = Metro.Stops; break;
                case MetroEnding.DressDown:
                    _track = _shown.Stop + 0.5f;
                    _doors.Target = 0f;
                    _man.Go(ManX + 10f, 0f);
                    break;
                case MetroEnding.FareDodger:
                    _track = Metro.Museum + 0.5f;
                    _inspectorStop = null;
                    _inspector.Go(480f, 0f);
                    _arm.Target = 0.55f;
                    break;
                case MetroEnding.HolyCow:
                    _track = Metro.Museum + 0.5f;
                    _doors.Target = 0f;
                    _inspectorStop = null;
                    _inspector.Go(1010f, 66f, -1.5f);
                    break;
                case MetroEnding.MilkRun:
                    _track = _shown.Stop + 0.5f;
                    _doors.Target = 0f;
                    _flood.Target = 1f;
                    _cow.Go(CowX + 60f, 170f, 0.1f);
                    _man.Go(ManX + 30f, 210f, -0.12f);
                    break;
                case MetroEnding.PileUp:
                    _track = _shown.Stop + 0.5f;
                    _doors.Target = 0f;
                    _cow.Go(760f, 440f, 2.95f);
                    _man.Go(1030f, 470f, -1.2f);
                    break;
            }
        }
        protected override void Trail(float dt) {
            if (_end == MetroEnding.GreenerPastures) for (int i = 0; i < Times(2f, dt); i++) _particles.Add(new Vector2(Particles.Range(620f, 980f), _floor - Particles.Range(150f, 600f)), new Vector2(Particles.Range(-50f, 50f), -30f), 2.5f, 7f, i % 2 == 0 ? Palette.Hex(0xFF8A3D) : Color.White);
            if (_end == null && !_scripts.Any && _shown.Milk == Metro.Burst - 1) for (int i = 0; i < Times(3f, dt); i++) _particles.Add(new Vector2(CowX - 44f + Particles.Range(-26f, 26f), _floor - 60f), new Vector2(0f, 40f), 0.5f, 6f, Color.White, 500f);
        }

        /// <summary>Where it is before she gets it. Some of them are at a station.</summary>
        private Vector2 Home(Commute item) => item switch {
            Commute.Hat => new Vector2(150f, _floor - 872f),
            Commute.Paper => _man.At(_floor) + new Vector2(14f, -232f),
            Commute.Ticket => new Vector2(860f + Station(0), _floor - 318f),
            Commute.Flowers => new Vector2(850f + Station(1), _floor - 350f),
            _ => new Vector2(905f + Station(Metro.Museum), _floor - 190f),
        };
        /// <summary>How far a station is from the doors.</summary>
        private float Station(float stop) => (stop - _track) * Apart;
        private Vector2 Mouth => _cow.Frame(_floor).At(200f, 290f);

        protected override (Vector2 At, float Radius) Target(Commute move) => (_cow.Frame(_floor).At(150f, 330f), 130f);

        private const float CowX = 385f, ManX = 105f, DoorX = 800f, BrakeX = 510f, Apart = 3400f;

        protected override string Title => "MIND THE COW";
        protected override string Goal => "She has to get off at the meadow.";
        protected override float Pause(MetroEnding ending) => ending == MetroEnding.GreenerPastures ? 2f : 1.3f;
        protected override MetroEnding? End(Metro state) => state.End;
        protected override bool CanUse(Metro state, Commute move) => state.CanUse(move);
        protected override bool IsGood(MetroEnding ending) => ending == MetroEnding.GreenerPastures;
        protected override (string Name, string Line) Text(MetroEnding ending) => (MetroEndings.Name(ending), MetroEndings.Line(ending));
        protected override Color ColorOf(Commute move) => move switch {
            Commute.Go => Palette.Hex(0x2B6E8C),
            Commute.GetOff => Palette.Hex(0x58C46B),
            Commute.Paper => Palette.Hex(0xF08A4B),
            Commute.Hat => Palette.Hex(0xE9C98F),
            Commute.Ticket => Palette.Hex(0x8E6FD0),
            Commute.Flowers => Palette.Hex(0xBFE3E0),
            Commute.Broom => Palette.Hex(0x3E8FC4),
            Commute.Milk => Palette.Hex(0xE8507E),
            _ => Palette.Hex(0xFFD08A),
        };
        protected override void Icon(Commute move) => _set.Icon(move);
        protected override void Icon(MetroEnding ending) => _set.Icon(ending);
        protected override void Broken() {
            _pen.Circle(0, 0, 50, Palette.Cream);
            _pen.Circle(0, 0, 44, Palette.Hex(0xBFE3E0));
            Frame f = _pen.F;
            _pen.F = f.Move(0, 0, 0, 0.42f);
            _set.CowHead(0f, new MetroSprites.CowLook { Mood = MetroSprites.Mood.Shocked });
            _pen.F = f;
        }

        private readonly MetroSprites _set;
        private readonly Thing _cow, _man, _inspector, _item;
        private readonly Soft _doors, _milk, _arm, _flood;
        private readonly Grip _brakeGrip, _hatGrip, _paperGrip, _ticketGrip, _flowersGrip, _broomGrip, _milkGrip, _cowGrip, _rightGrip, _leftGrip;
        /// <summary>Where the train is, in stops.</summary>
        private float _track;
        /// <summary>The station the inspector is at, if they aren't on the train.</summary>
        private int? _inspectorStop;
        private float _walk, _ajar;
    }
}
