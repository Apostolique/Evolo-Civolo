using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>
    /// A bottle on a table, and a snail that wants to go to the moon. The rules live in <see cref="Bottle"/>. The snail is
    /// drawn in the bottle's own frame while it's on it, so it goes wherever the bottle goes.
    /// </summary>
    public partial class BottleStage : Stage<Fiddle, BottleEnding> {
        public BottleStage(Kit kit) : base(kit, kit.Save.Bottle) {
            _set = new BottleSprites(_pen, _art);

            var random = new Random(8);
            for (int i = 0; i < _stars.Length; i++) _stars[i] = new Vector3(random.NextSingle() * 3000f - 960f, random.NextSingle() * 1500f, 1.5f + random.NextSingle() * 3.5f);

            _run = new Countdown(_solver);
            foreach (Fiddle move in _progress.Moves) _run.TryDo(move, out _);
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
            float moved = height * 0.5f + 330f - _table;
            _height = height;
            _table += moved;
            _y.Value += moved;
            _y.Target += moved;
            _hopFrom.Y += moved;
            _capFrom.Y += moved;
            _skyIsOld = true;
        }

        public override void Update(float dt) {
            _time += dt;
            _calm += dt;

            UpdateHands(dt);
            UpdateScripts(_rush ? dt * 3f : dt);
            UpdateAsk(dt);

            _x.Update(dt, 190f, 20f);
            _y.Update(dt, 190f, 20f);
            _angle.Update(dt, 150f, 18f);
            _size.Update(dt, 120f, 18f);
            _slosh.Target = MathHelper.Clamp(_x.Velocity * 0.0005f + _y.Velocity * 0.0002f + _angle.Velocity * 0.07f, -0.5f, 0.5f);
            _slosh.Update(dt, 70f, 4.5f);
            _water.Update(dt, 40f, 12f);
            _bulge.Update(dt, 120f, 7f);
            _flower.Update(dt, 55f, 8f);
            _more.Update(dt, 20f, 7f);
            _moon.Update(dt, 20f, 9f);
            _near.Update(dt, 30f, 9f);
            _dawn.Update(dt, 8f, 6f);
            _foam.Update(dt, 20f, 8f);
            _anger.Update(dt, 130f, 11f);
            _pop.Update(dt, 130f, 14f);
            _card.Update(dt, 130f, 15f);
            if (_dawn.Moving) _skyIsOld = true;

            _climb += MathHelper.Clamp(_climbTo - _climb, -dt * 2.2f, dt * 2.2f);
            _hop = MathF.Min(1f, _hop + dt * 2.2f);
            _shake *= MathF.Exp(-6f * dt);
            _jolt = MathF.Max(0f, _jolt - dt * 2f);
            _dizzy = MathF.Max(0f, _dizzy - dt);
            _capPop += dt * 2.6f;
            if (_paw > 0f) _paw += dt * 3.4f;
            _capTurn.Update(dt, 120f, 16f);
            Trail(dt);
            _particles.Update(dt, new Vector2(Width / 2f, 100000f));
        }

        private bool Try(Fiddle move) {
            if (_scripts.Any) return false;

            Bottle was = _run.Bottle;
            if (!_run.TryDo(move, out Bottle hit)) return false;

            _calm = 0f;
            _asking = null;
            _sinceMove = 0f;
            Persist();
            _scripts.Run(Play(move, was, hit, _run.Bottle));
            return true;
        }

        private void Restart() {
            PutAway(_run.Ending);
            _run = new Countdown(_solver);
            _scripts.Clear();
            Persist();
            _particles.Clear();
            _sounds.Whoosh();
            Snap();
            _pop.Pop();
        }

        /// <summary>Shows everything the way it is, with nothing on its way anywhere.</summary>
        private void Snap() {
            _shown = _run.Bottle;
            Settle();
            _x.Set(_x.Target);
            _y.Set(_y.Target);
            _angle.Set(_angle.Target);
            _size.Set(_size.Target);
            _water.Set(_water.Target);
            _bulge.Set(_bulge.Target);
            _flower.Set(_flower.Target);
            _more.Set(_more.Target);
            _moon.Set(_moon.Target);
            _near.Set(_near.Target);
            _dawn.Set(_dawn.Target);
            _foam.Set(_foam.Target);
            _anger.Set(0f);
            _slosh.Set(0f);
            _capTurn.Set(0f);
            _card.Set(1f);
            _pop.Set(1f);
            _climb = _climbTo;
            _hop = 1f;
            _shake = _jolt = _jet = _dizzy = _paw = 0f;
            _capPop = _capFly = 1f;
            _dropping = -1f;
            _inFront = false;
            _rush = false;
            _skyIsOld = true;
        }

        /// <summary>Puts everyone where they belong.</summary>
        private void Settle() {
            Bottle b = _shown;
            _end = b.End;
            (Vector2 at, float angle) = Pose(b.IsHeld);
            _size.Target = 1f;
            switch (_end) {
                case BottleEnding.OneSmallSlime: (at, angle, _size.Target) = (new Vector2(716f, MoonClose.Y - 236f), 0.42f, 0.36f); break;
                case BottleEnding.FindersKeepers: (at, angle, _size.Target) = (new Vector2(CatX - 58f, _table - 176f), MathF.PI * 0.5f, 0.78f); break;
                case BottleEnding.JetWash: (at, angle, _size.Target) = (new Vector2(770f, _table - 1010f), -2.5f, 0.2f); break;
                case BottleEnding.ShortTrip: (at, angle) = (new Vector2(590f, _table - 100f), MathF.PI * -0.5f); break;
            }
            _x.Target = at.X;
            _y.Target = at.Y;
            _angle.Target = angle;
            _hidden = _end is BottleEnding.Butterfingers or BottleEnding.CatPerson or BottleEnding.Pop;
            _water.Target = _end is BottleEnding.PartyPopper ? MathF.Min(1f, b.Water) : _end is BottleEnding.OneSmallSlime or BottleEnding.JetWash or BottleEnding.ShortTrip ? 0f : b.Water;
            _bulge.Target = b.IsOpen ? 0f : b.Pressure / (float)Bottle.Burst;
            _flower.Target = b.Flower;
            _more.Target = _end == BottleEnding.Beanstalk ? 430f : 0f;
            _moon.Target = b.Time;
            _near.Target = b.Won ? 1f : 0f;
            _dawn.Target = _end == BottleEnding.GoodMorning ? 1f : 0f;
            _foam.Target = _end == BottleEnding.BubbleBath ? 1f : 0f;
            _catIsUp = _end is BottleEnding.CatPerson or BottleEnding.Pop;
            _capInMoon = _end == BottleEnding.PartyPopper;
            _capIsLost = b.IsHeld && b.Fizzes && b.IsOpen || _capInMoon || _end == BottleEnding.Pop;
            _snailIsHeld = b.IsHeld;
            // Nothing to hold on to.
            _climbTo = _hidden || _capInMoon || _end == BottleEnding.FindersKeepers ? Math.Min(0, b.Snail) : b.Snail;
        }
        private (Vector2 At, float Angle) Pose(bool held) => held ? (new Vector2(HeldX, _table - 560f), -MathF.PI) : (new Vector2(StandX, _table - BottleSprites.Half), 0f);

        // What comes out of things on its own.
        private void Trail(float dt) {
            if (_jet > 0f) {
                Frame b = Body;
                for (int i = 0; i < Times(150f * _jet, dt); i++) {
                    Vector2 down = Vector2.Normalize(b.At(0f, 1f) - b.At(0f, 0f));
                    var side = new Vector2(-down.Y, down.X);
                    _particles.Add(b.At(Particles.Range(-24f, 24f), BottleSprites.Mouth), down * Particles.Range(620f, 980f) + side * Particles.Range(-130f, 130f), 0.7f, Particles.Range(9f, 19f) * b.Scale, Random.Shared.Next(3) == 0 ? Palette.WaterLight : Color.White, 300f, 1f, 16f);
                }
            }
            if (_end == BottleEnding.PartyPopper && !_scripts.Any) {
                for (int i = 0; i < Times(26f, dt); i++) _particles.Add(Body.At(Particles.Range(-20f, 20f), BottleSprites.Mouth), new Vector2(Particles.Range(-120f, 120f), Particles.Range(-430f, -260f)), 1.1f, Particles.Range(8f, 15f), Color.White, 700f);
            }
            if (_end == BottleEnding.SelfPropelled) {
                Vector2 back = LoopAt(0.06f);
                for (int i = 0; i < Times(60f, dt); i++) _particles.Add(back + new Vector2(0f, -30f), new Vector2(Particles.Range(-40f, 40f), Particles.Range(-20f, 50f)), 0.8f, Particles.Range(8f, 15f), Color.White, 60f, 1f, 8f);
            }
            if (_end == BottleEnding.Heartburn) {
                for (int i = 0; i < Times(4f, dt); i++) _particles.Add(new Vector2(FlowerX - 50f + Particles.Range(-20f, 30f), _table - 250f - 190f * MathHelper.Clamp(_flower.Value, 0f, 2f)), new Vector2(Particles.Range(-30f, 30f), -90f), 1.8f, Particles.Range(8f, 20f), new Color(Palette.Ice, 0.85f));
            }
            if (_end == BottleEnding.BubbleBath) {
                for (int i = 0; i < Times(5f, dt); i++) _particles.Add(new Vector2(Particles.Range(160f, 900f), _table - 60f), new Vector2(Particles.Range(-20f, 20f), Particles.Range(-120f, -60f)), 2.2f, Particles.Range(7f, 18f), new Color(Palette.Ice, 0.8f));
            }
            if (_shown.Won && !_scripts.Any) {
                for (int i = 0; i < Times(7f, dt); i++) _particles.Add(new Vector2(Particles.Range(60f, 1020f), _table - Particles.Range(560f, 1060f)), Vector2.Zero, 1.2f, Particles.Range(3f, 8f), Random.Shared.Next(2) == 0 ? Palette.LavaHot : Palette.Cream);
            }
        }

        /// <summary>Where the bottle is, from its middle.</summary>
        private Frame Body {
            get {
                float tremble = _shown.Pressure >= 4 && _end == null ? MathF.Sin(_time * 63f) * 2.5f * (_shown.Pressure - 3) : 0f;
                float breath = _shown.IsHeld && _end is null or BottleEnding.Beanstalk ? MathF.Sin(_time * 2.2f) * 4f * (_shown.IsHeld ? 1f : 0f) : 0f;
                return new Frame(new Vector2(_x.Value + tremble, _y.Value + breath), _angle.Value, MathF.Max(0.02f, _size.Value));
            }
        }

        /// <summary>Where the snail is, where its feet point, and whether it's mirrored.</summary>
        private (Vector2 At, float Rotation, bool Flip, float Size) SnailPose {
            get {
                if (_end == BottleEnding.SelfPropelled) {
                    Vector2 a = LoopAt(0f), way = LoopAt(-0.02f) - a;
                    return (a, MathF.Atan2(way.Y, MathF.Abs(way.X) + 1f) * (way.X < 0f ? -1f : 1f), way.X < 0f, 1f);
                }
                if (_end == BottleEnding.OneSmallSlime) return (new Vector2(MoonClose.X - 50f, MoonClose.Y - 244f), -0.16f, false, 1.1f);
                var (at, rotation) = Step(_climb);
                if (_end == BottleEnding.SkinnyDip) (at, rotation) = (Body.At(-4f, -270f + 95f * _water.Value + MathF.Sin(_time * 2f) * 5f), MathF.Sin(_time * 1.5f) * 0.12f);
                float size = Body.Scale;
                if (_climb <= 0f || _end is BottleEnding.JetWash or BottleEnding.ShortTrip) size = 1f;
                if (_end == BottleEnding.JetWash) (at, rotation) = (new Vector2(430f, _table), 0f);
                if (_end == BottleEnding.ShortTrip) (at, rotation) = (new Vector2(200f + 130f, _table), 0f);
                bool flip = _snailIsHeld && _end is not (BottleEnding.JetWash or BottleEnding.ShortTrip);
                if (_hop < 1f) {
                    float p = Smooth(_hop);
                    at = Vector2.Lerp(_hopFrom, at, p) - new Vector2(0f, Hop(_hop) * 130f);
                    rotation += (1f - p) * MathF.Tau;
                }
                return (at, rotation, flip, size);
            }
        }
        /// <summary>Goes along the table, then up whichever side of the bottle is the left one when it stands.</summary>
        private (Vector2 At, float Rotation) Step(float s) {
            int i = 0;
            while (i < _keys.Length - 2 && _keys[i + 1] < s) i++;
            var (a, ra) = Key(_keys[i]);
            var (b, rb) = Key(_keys[i + 1]);
            float p = MathHelper.Clamp((s - _keys[i]) / (_keys[i + 1] - _keys[i]), 0f, 1f);
            return (Vector2.Lerp(a, b, p), ra + MathHelper.WrapAngle(rb - ra) * p);

            (Vector2, float) Key(float k) {
                Frame f = Body;
                if (k <= 0f) return (new Vector2(_snailIsHeld ? 352f - k * 40f : 362f + k * 44f, _table), 0f);
                float y, side = -BottleSprites.Side - 6f * _bulge.Value;
                if (_snailIsHeld) {
                    if (k == 4f) return (f.At(0f, -BottleSprites.Half), f.Rotation + MathF.PI);
                    if (k == 0.5f) return (new Vector2(FlowerX + 74f, _table - 124f), 0f);
                    y = k switch { 1f => 208f, 2f => 84f, 3f => -70f, _ => -262f };
                    if (k == 1f) side = -44f;
                } else {
                    if (k == 4f) return (f.At(0f, _shown.IsOpen ? BottleSprites.Mouth : BottleSprites.Half), f.Rotation);
                    y = k switch { 0.5f => -270f, 1f => -210f, 2f => -65f, 3f => 78f, _ => 214f };
                    if (k == 3.5f) side = -46f;
                }
                return (f.At(side, y), f.Rotation - MathF.PI * 0.5f);
            }
        }
        private Vector2 LoopAt(float ago) {
            float t = (_time - ago) * 2.1f;
            return new Vector2(540f + MathF.Sin(t) * 400f, _table - 720f + MathF.Sin(t * 1.7f + 1f) * 260f);
        }

        private Vector2 MoonAt {
            get {
                float p = _moon.Value / Bottle.Length;
                return new Vector2(262f + 690f * p, _table - 990f + 90f * MathF.Pow(1f - p, 2f) + 830f * MathF.Pow(p, 2.6f));
            }
        }
        /// <summary>Where the moon is for the good ending.</summary>
        private Vector2 MoonClose => new(560f, _table - 700f);
        private const float FlowerX = 165f, HeldX = 335f, StandX = 520f, CatX = 880f;
        private Vector2 CapSpot => new(678f, _table - 2f);
        private Vector2 TabletSpot => new(706f, _table + 43f);
        private Vector2 FlowerHead => new(FlowerX - 15f, _table - MathHelper.Lerp(186f, 590f, MathHelper.Clamp(_flower.Value * 0.5f, 0f, 1f)));

        protected override IReadOnlyList<Fiddle> Done => _run.Moves;
        protected override int Fatal => _run.Fatal;
        protected override bool IsGood(BottleEnding ending) => ending == BottleEnding.OneSmallSlime;
        protected override (string Name, string Line) Text(BottleEnding ending) => (BottleEndings.Name(ending), BottleEndings.Line(ending));
        protected override Color ColorOf(Fiddle move) => move switch {
            Fiddle.Twist => Palette.Hex(0xF2C14E),
            Fiddle.TipLeft => Palette.Hex(0x58C46B),
            Fiddle.TipRight => Palette.Hex(0xF59A3E),
            Fiddle.Shake => Palette.Hex(0xB48AE0),
            Fiddle.DropIn => Palette.Hex(0x3E8FC4),
            Fiddle.FeedSnail => Palette.Hex(0xE8507E),
            _ => Palette.Hex(0x2F9A7C),
        };
        protected override void Icon(Fiddle move) => _set.Icon(move);
        protected override void Icon(BottleEnding ending) => _set.Icon(ending);
        protected override void Broken() {
            _pen.Circle(0, 0, 50, Palette.Cream);
            _pen.Circle(0, 0, 44, Palette.Hex(0xBFE3E0));
            Frame f = _pen.F;
            _pen.F = f.Move(-4, -26, 0, 0.62f);
            _set.Snail(0f, 0f, BottleSprites.SnailMood.Dizzy);
            _pen.F = f;
        }
        protected override float Newest => MathF.Min(1f, _sinceMove * 5f);

        private static readonly float[] _keys = [-2f, -1f, 0f, 0.5f, 1f, 2f, 3f, 3.5f, 4f];

        private readonly BottleSprites _set;
        private readonly Solver<Bottle, Fiddle> _solver = new();
        private readonly Particles _particles = new();
        private readonly Vector3[] _stars = new Vector3[110];

        private Countdown _run;
        /// <summary>What's on the screen so far. It catches up with the rules during a script.</summary>
        private Bottle _shown;
        private BottleEnding? _end;
        private bool _hidden, _catIsUp, _capInMoon, _capIsLost;
        /// <summary>Whether the snail sees the bottle as upside down.</summary>
        private bool _snailIsHeld;

        private float _table;
        private float _calm, _sinceMove = 1f;
        private float _shake, _jolt;
        /// <summary>How much comes out of the bottle.</summary>
        private float _jet;
        private float _climb, _climbTo;
        /// <summary>1 when the snail isn't in the air.</summary>
        private float _hop = 1f;
        private Vector2 _hopFrom;
        private Spring _x, _y, _angle, _size, _slosh, _water, _bulge, _flower, _more, _moon, _near, _dawn, _foam, _anger, _capTurn, _pop;
    }
}
