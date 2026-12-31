using System;
using System.Collections.Generic;
using Apos.Shapes;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>
    /// The island that's going under. The rules live in <see cref="Island"/>. Every move is played by a script,
    /// then the water comes up and everyone else does their thing.
    /// </summary>
    public partial class IslandStage : Stage<Nudge, IslandEnding> {
        public IslandStage(Kit kit) : base(kit, kit.Save.Island) {
            _set = new IslandSprites(_pen, _art);

            Trace(_sand, 0f);
            Trace(_wet, -34f);
            _waves.MoveTo(new Vector2(-1440f, -2600f));
            for (int x = -1440; x <= 2560; x += 20) _waves.LineTo(new Vector2(x, MathF.Sin(x * MathF.Tau / _wave) * 6f));
            _waves.LineTo(new Vector2(2560f, -2600f));
            _waves.Close();
            _waves.Prepare();

            _day = new Day(_solver);
            foreach (Nudge move in _progress.Moves) _day.TryDo(move, out _);
            Remember(_day.Ending);
            Snap();
            Resize(MinHeight);

            static void Trace(ShapePath path, float up) {
                path.MoveTo(new Vector2(_shore[0].X, -2600f));
                for (float x = _shore[0].X; x <= _shore[^1].X; x += 15f) path.LineTo(new Vector2(x, Ground(x) + up));
                path.LineTo(new Vector2(_shore[^1].X, -2600f));
                path.Close();
                path.Prepare();
            }
        }

        public override bool Busy => _scripts.Any || _grab != Grab.None || _calm < 1.2f;

        public override void Enter() {
            base.Enter();
            _calm = 0f;
            _pop.Pop();
        }
        public override void Resize(float height) {
            _height = height;
            _ground = height * 0.5f + 490f;
            _skyIsOld = true;
        }

        public override void Update(float dt) {
            _time += dt;
            _calm += dt;

            UpdateHands(dt);
            UpdateScripts(_rush ? dt * 3f : dt);
            UpdateAsk(dt);

            _tide.Update(dt, 16f, 7f);
            _fire.Update(dt, 70f, 12f);
            _sail.Update(dt, 90f, 11f);
            _lift.Update(dt, 160f, 12f);
            _fin.Update(dt, 30f, 9f);
            _jaws.Update(dt, 150f, 15f);
            _bite.Update(dt, 260f, 20f);
            _drift.Update(dt, 12f, 6f);
            _ship.Update(dt, 5f, 4.5f);
            _belly.Update(dt, 120f, 11f);
            _bump.Update(dt, 160f, 10f);
            _claws.Update(dt, 160f, 13f);
            _pop.Update(dt, 130f, 14f);
            _card.Update(dt, 130f, 15f);
            if (_tide.Moving) _skyIsOld = true;

            if (_leaving) _away = MathF.Min(1f, _away + dt * (_rush ? 0.9f : 0.3f));
            _hopTime += dt;
            _heartTime += dt;
            _squawk = MathF.Max(0f, _squawk - dt * 1.8f);
            _gust = MathF.Max(0f, _gust - dt * 0.8f);
            _shake *= MathF.Exp(-6f * dt);
            Smolder(dt);
            // Down is the same way for everything here.
            _particles.Update(dt, new Vector2(Width / 2f, 100000f));
        }

        private bool Try(Nudge move) {
            if (_scripts.Any) return false;

            Island was = _day.Island;
            if (!_day.TryDo(move, out Island hit)) return false;

            _calm = 0f;
            _asking = null;
            _sinceMove = 0f;
            Persist();
            _scripts.Run(Play(move, was, hit, _day.Island));
            return true;
        }

        private void Restart() {
            PutAway(_day.Ending);
            _day = new Day(_solver);
            _scripts.Clear();
            Persist();
            _particles.Clear();
            _sounds.Whoosh();
            Snap();
            _pop.Pop();
        }

        /// <summary>Shows the island the way it is, with nobody on their way anywhere.</summary>
        private void Snap() {
            _shown = _day.Island;
            IslandEnding? end = _shown.End;
            _tide.Set(end == IslandEnding.Atlantis ? _underwater : _shown.Tide);
            _fire.Set(!_shown.FireIsLit ? 0f : end == IslandEnding.Barbecue ? 2f : 1f);
            _sail.Set(_shown.Sail ? 1f : 0f);
            _lift.Set(_shown.Barrel ? 1f : 0f);
            _drift.Set(_shown.ShortsAreHere ? 1f : 0f);
            _ship.Set(end == IslandEnding.Barbecue ? 1f : 0f);
            _bite.Set(0f);
            _claws.Set(end == IslandEnding.LooseEnds ? 1f : 0f);
            _belly.Set(_shown.Castaway == Castaway.Fed || end == IslandEnding.Siesta ? 1f : 0f);
            _bump.Set(_shown.Castaway == Castaway.Hungry ? 1f : 0f);
            _fin.Set(SharkIsAround ? 1f : 0f);
            _card.Set(1f);
            _pop.Set(1f);
            _away = _shown.Won ? 1f : 0f;
            _rush = false;
            _bend = 0f;
            _breath = 0f;
            _nut.Shown = _half.Shown = _flying.Shown = false;
            Settle();
            _jaws.Set(_jaws.Target);
            _skyIsOld = true;
        }

        /// <summary>Puts everyone where they belong on the island that's shown.</summary>
        private void Settle() {
            Island i = _shown;
            Tool? last = i.End != null ? _day.Moves[^1].Tool : null;
            bool shark = i.End == IslandEnding.NiceShorts && last != Tool.Shorts;

            _leaving = i.Won;
            _broken = i.End == IslandEnding.LooseEnds;
            _sunk = i.End == IslandEnding.JustADoor;
            _eaten = i.End == IslandEnding.FastFood;
            _burnt = i.End != IslandEnding.Barbecue || last != Tool.Cloud ? null : i.Sail ? Tool.Shorts : Tool.Tree;
            _sharkIsDressed = shark;
            _jaws.Target = shark || _eaten ? 1f : 0f;
            if (!SharkIsAround) _fin.Target = 0f;

            _crab.Put(OnGround(i.End == IslandEnding.LooseEnds ? _raftX - 118f : _crabX), true);
            _barrel.Put(new Vector2(_barrelX, Ground(_barrelX) + _barrelSize), !i.Barrel);

            _aboard = i.Aboard && (i.End is null or IslandEnding.Atlantis or IslandEnding.BonVoyage);
            _dressed = i.End == IslandEnding.NiceShorts && !shark;
            _pose = i.End switch {
                IslandEnding.Siesta => Pose.Siesta,
                IslandEnding.SpeedBump => Pose.Flat,
                IslandEnding.PenPal => Pose.Reading,
                IslandEnding.NewFriend => Pose.Sitting,
                IslandEnding.ToughNut => Pose.Gnawing,
                IslandEnding.NiceShorts when _dressed => Pose.Standing,
                IslandEnding.Barbecue => Pose.Waving,
                null when i.Castaway == Castaway.Asleep => Pose.Asleep,
                _ => i.FireIsLit ? Pose.Sitting : Pose.Standing,
            };
            bool stayed = i.End is IslandEnding.Siesta or IslandEnding.SpeedBump || i.End == null && i.Castaway == Castaway.Asleep;
            _castaway.Put(stayed ? OnGround(_napX) : i.End == IslandEnding.Atlantis && !_aboard ? _treetop : OnGround(i.End == IslandEnding.NewFriend ? LooseX(0) - 60f : CampX(i.Tide)), true);
            _castaway.Left = i.FireIsLit && i.End != IslandEnding.NewFriend && i.End != IslandEnding.ToughNut || _eaten;
            _gullIsHome = true;
            _bottleIsOut = false;
        }

        // The campfire, and what a bigger one does.
        private void Smolder(float dt) {
            if (_fire.Value > 0.3f) {
                float big = _fire.Value > 1.4f ? 1f : 0f;
                for (int i = 0; i < Times(1.6f + 9f * big, dt); i++) {
                    Vector2 at = OnGround(_fireX) + new Vector2(Particles.Range(-10f, 10f), 50f + 60f * big);
                    _particles.Add(P(at), new Vector2(Particles.Range(-24f, 4f), -80f - 90f * big), 2f + big, 9f + 9f * big, new Color(Color.Lerp(Palette.Hex(0xC9C2DC), Palette.Hex(0x4A4058), big), 0.35f + 0.2f * big), drag: 0.3f, grow: 10f + 9f * big);
                }
            }
            if (_sunk) {
                for (int i = 0; i < Times(5f, dt); i++) Bubble(new Vector2(_raftX + Particles.Range(-90f, 90f), Ground(_raftX) + 20f));
            }
            if (_leaving) {
                for (int i = 0; i < Times(9f, dt); i++) {
                    Color c = Random.Shared.Next(3) switch { 0 => Palette.LavaHot, 1 => Palette.Cream, _ => Palette.Hex(0xFF7FA5) };
                    _particles.Add(P(Particles.Range(60f, 1020f), Particles.Range(400f, 1150f)), new Vector2(0f, 60f), 1.6f, 7f, c, drag: 0.5f);
                }
            }
        }

        /// <summary>A spot on the island. X is the same as on the screen and Y goes up from where the water starts.</summary>
        private Vector2 P(float x, float y) => new(x, _ground - y);
        private Vector2 P(Vector2 at) => P(at.X, at.Y);
        private static Vector2 OnGround(float x) => new(x, Ground(x));

        /// <summary>How high the sand is.</summary>
        private static float Ground(float x) {
            int i = 0;
            while (i < _shore.Length - 2 && x > _shore[i + 1].X) i++;
            Vector2 a = _shore[i], b = _shore[i + 1];
            float s = b.X - a.X, t = MathHelper.Clamp((x - a.X) / s, 0f, 1f);
            return Vector2.Hermite(a, new Vector2(s, Slope(i) * s), b, new Vector2(s, Slope(i + 1) * s), t).Y;

            static float Slope(int i) {
                Vector2 a = _shore[Math.Max(0, i - 1)], b = _shore[Math.Min(_shore.Length - 1, i + 1)];
                return (b.Y - a.Y) / (b.X - a.X);
            }
        }
        /// <summary>The angle for something that lies there.</summary>
        private static float Lean(float x) => -MathF.Atan2(Ground(x + 40f) - Ground(x - 40f), 80f);

        private float Level => _tide.Value * _step;
        private float Swell => MathF.Sin(_time * 1.6f) * 5f;
        private float Horizon => Level + 95f;
        /// <summary>The top of the raft.</summary>
        private Vector2 RaftAt {
            get {
                float y = Ground(_raftX) + 18f + 56f * _lift.Value;
                if (_shown.Barrel && !_broken) y = MathF.Max(y, Level + 50f + Swell);
                if (_away <= 0f) return new Vector2(_raftX, y);
                float out1 = Smooth(MathF.Min(1f, _away * 2f)), out2 = Smooth(MathF.Max(0f, _away * 2f - 1f));
                return new Vector2(MathHelper.Lerp(MathHelper.Lerp(_raftX, 130f, out1), 270f, out2), MathHelper.Lerp(y, Horizon + 6f, out2));
            }
        }
        private float RaftSize => MathHelper.Lerp(1f, 0.24f, Smooth(MathF.Max(0f, _away * 1.4f - 0.4f)));
        private Vector2 GullHome => _eaten || _broken || _burnt == Tool.Shorts || _sunk ? _treetop + new Vector2(0f, 40f) : RaftAt + new Vector2(0f, (IslandSprites.Mast + 4f) * RaftSize);
        private Vector2 ShortsAt => new(MathHelper.Lerp(-150f, _shortsX, _drift.Value), Level + 14f + Swell);
        private bool SharkIsAround => _shown.SharkIsHere || _shown.End == IslandEnding.FastFood;
        /// <summary>The closest place to the fire that's still dry.</summary>
        private static float CampX(int tide) => tide < 7 ? _campX : tide < 9 ? 760f : 850f;
        private float LooseX(int i) => (_shown.Tide < 8 ? 748f : 806f) + i * 52f;

        protected override IReadOnlyList<Nudge> Done => _day.Moves;
        protected override int Fatal => _day.Fatal;
        protected override bool IsGood(IslandEnding ending) => ending == IslandEnding.BonVoyage;
        protected override (string Name, string Line) Text(IslandEnding ending) => (IslandEndings.Name(ending), IslandEndings.Line(ending));
        protected override Color ColorOf(Nudge move) => move.Spot switch {
            Spot.Hill => Palette.Hex(0x7CC79B),
            Spot.Sky => Palette.Hex(0x57B0DC),
            Spot.Castaway => Palette.Hex(0xE9C46A),
            Spot.Fire => Palette.Lava,
            Spot.Crab => Palette.Hex(0xE86A6A),
            Spot.Raft => Palette.Hex(0x9A6A5A),
            _ => Palette.Hex(0x2C6FB0),
        };
        protected override void Icon(Nudge move) => _set.Icon(move.Tool);
        protected override void Icon(IslandEnding ending) => _set.Icon(ending);
        protected override void Broken() {
            _pen.Circle(0, 0, 50, Palette.Cream);
            _pen.Circle(0, 0, 44, Palette.Hex(0xBFE3E0));
            PushRound(_pen.F.Origin, 44f * _pen.F.Scale);
            _set.SmallIsland(true);
            _pen.Sb.PopClip();
        }
        protected override float Newest => MathF.Min(1f, _sinceMove * 5f);

        private enum Pose { Asleep, Sitting, Standing, Waving, Siesta, Flat, Reading, Gnawing }

        /// <summary>How much the water comes up with every move.</summary>
        private const float _step = 32f;
        private const float _underwater = 14.5f;
        private const float _wave = 320f;
        private const float _raftX = 430f, _crabX = 252f, _fireX = 588f, _campX = 668f, _napX = 712f, _barrelX = 832f, _treeX = 900f, _bottleX = 968f, _shortsX = 92f;
        private const float _barrelSize = 42f;

        private static readonly Vector2[] _shore = [
            new(-260f, -760f), new(-60f, -420f), new(50f, -120f), new(130f, 40f), new(210f, 136f), new(310f, 184f), new(430f, 196f), new(588f, 208f),
            new(690f, 252f), new(780f, 306f), new(860f, 330f), new(940f, 322f), new(1000f, 268f), new(1056f, 120f), new(1110f, -120f), new(1190f, -440f), new(1340f, -760f),
        ];
        private static readonly Vector2 _treetop = new(_treeX - 104f, 660f);

        private readonly IslandSprites _set;
        private readonly Solver<Island, Nudge> _solver = new();
        private readonly Particles _particles = new();
        private readonly ShapePath _sand = new(), _wet = new(), _waves = new();
        private readonly Actor _castaway = new(), _crab = new(), _barrel = new(), _gull = new();
        /// <summary>A coconut in the air, half of one, and whatever else is flying or floating around.</summary>
        private readonly Actor _nut = new(), _half = new(), _flying = new();

        private Day _day;
        /// <summary>What's on the screen so far. It catches up with the rules during a script.</summary>
        private Island _shown;
        private Pose _pose;
        private bool _aboard, _dressed, _sharkIsDressed, _broken, _sunk, _eaten, _leaving;
        /// <summary>What caught fire, if it wasn't thrown in.</summary>
        private Tool? _burnt;

        private float _ground;
        private float _calm, _sinceMove = 1f;
        private float _shake, _squawk, _gust;
        /// <summary>How far away the raft is. 1 is at the horizon.</summary>
        private float _away;
        private float _sharkX = 100f;
        private bool _sharkIsBusy, _gullIsHome = true;
        private Spring _tide, _fire, _sail, _lift, _fin, _jaws, _bite, _drift, _ship, _belly, _bump, _claws, _pop;
    }
}
