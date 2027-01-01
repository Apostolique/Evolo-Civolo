using System;
using System.Collections.Generic;
using Apos.Shapes;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>
    /// A level with a puzzle in it. A level lists what can be grabbed as <see cref="Grip"/>s and plays a script for each
    /// move. This deals with the hands, the hints, and the order things are drawn in.
    /// </summary>
    public abstract class PuzzleStage<TPuzzle, TMove, TEnding> : Stage<TMove, TEnding>
        where TPuzzle : struct, IPuzzle<TPuzzle, TMove> where TMove : struct, Enum where TEnding : struct, Enum {
        protected PuzzleStage(Kit kit, Progress<TMove, TEnding> progress, TPuzzle start) : base(kit, progress) {
            _start = start;
            _run = new Attempt<TPuzzle, TMove>(_solver, start);
        }
        /// <summary>Goes last in the constructor of a level, once everything is there.</summary>
        protected void Begin(params Grip[] grips) {
            _grips = grips;
            foreach (TMove move in _progress.Moves) _run.TryDo(move);
            Remember(End(_run.State));
            Resize(MinHeight);
            Snap();
        }

        /// <summary>Something that can be used. Only one of the ways to use it is needed.</summary>
        protected class Grip {
            public required Func<Vector2> At;
            /// <summary>Half of its width and height.</summary>
            public required Vector2 Half;
            public Func<bool> Can = () => true;
            /// <summary>What happens when the hand pulled it that far.</summary>
            public Func<Vector2, TMove?> Pull;
            /// <summary>For when it's rubbed.</summary>
            public TMove? Rub;
            /// <summary>For when it's only tapped.</summary>
            public TMove? Click;
            /// <summary>The places it can be brought to. <see cref="Target"/> says where they are.</summary>
            public TMove[] Drops = [];
            /// <summary>What's in the hand.</summary>
            public Action Draw;
            /// <summary>Whoever can't be used only notices.</summary>
            public Action Tap;
            /// <summary>The move that the hint is for.</summary>
            public TMove? Hint;
            /// <summary>The way of the finger for the hint, from 0 to 1.</summary>
            public Func<float, Vector2> Finger;
        }

        protected abstract TEnding? End(TPuzzle state);
        protected abstract bool CanUse(TPuzzle state, TMove move);
        protected abstract (Vector2 At, float Radius) Target(TMove move);
        protected abstract IEnumerable<float> Act(TMove move, TPuzzle was, TPuzzle next);
        /// <summary>Puts everyone where they belong for <see cref="_shown"/> and <see cref="_end"/>.</summary>
        protected abstract void Settle();
        protected abstract string Title { get; }
        protected abstract string Goal { get; }
        protected abstract void DrawScene();
        protected virtual void Trail(float dt) { }
        /// <summary>How long the ending can be looked at before the card shows up.</summary>
        protected virtual float Pause(TEnding ending) => 1.3f;

        public override bool Busy => _scripts.Any || _isHeld || _calm < 1.2f;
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
            _pokeTime += dt;
            _sinceMove += dt;

            UpdateHands(dt);
            _scripts.Update(_rush ? dt * 3f : dt);
            if (!_scripts.Any) _rush = false;
            UpdateAsk(dt);

            foreach (Thing thing in _things) thing.Update(dt);
            foreach (Soft soft in _softs) soft.Update(dt);
            _pop.Update(dt, 130f, 14f);
            _card.Update(dt, 130f, 15f);
            _shake *= MathF.Exp(-6f * dt);
            Trail(dt);
            _particles.Update(dt, new Vector2(Width / 2f, 100000f));
        }

        protected Thing Add() {
            var thing = new Thing();
            _things.Add(thing);
            return thing;
        }
        protected Soft Add(float stiffness, float damping) {
            var soft = new Soft(stiffness, damping);
            _softs.Add(soft);
            return soft;
        }

        private bool Try(TMove move) {
            if (_scripts.Any) return false;

            TPuzzle was = _run.State;
            if (!_run.TryDo(move)) return false;

            _calm = 0f;
            _asking = null;
            _sinceMove = 0f;
            Persist();
            _scripts.Run(Play(move, was, _run.State));
            return true;
        }
        private IEnumerable<float> Play(TMove move, TPuzzle was, TPuzzle next) {
            foreach (float wait in Act(move, was, next)) yield return wait;
            Show(next);
            if (End(next) is not TEnding ending) {
                _sounds.Chime(_run.Moves.Count - 1);
                yield break;
            }
            yield return Pause(ending);
            Announce(ending);
        }
        private void Show(TPuzzle state) {
            _shown = state;
            _end = End(state);
            Settle();
        }

        private void Restart() {
            PutAway(End(_run.State));
            _run = new Attempt<TPuzzle, TMove>(_solver, _start);
            _scripts.Clear();
            Persist();
            _particles.Clear();
            _sounds.Whoosh();
            Snap();
            _pop.Pop();
        }
        /// <summary>Shows everything the way it is, with nothing on its way anywhere.</summary>
        private void Snap() {
            Show(_run.State);
            foreach (Thing thing in _things) thing.Land();
            foreach (Soft soft in _softs) soft.Land();
            _card.Set(1f);
            _pop.Set(1f);
            _shake = 0f;
            _rush = false;
            _skyIsOld = true;
        }

        private void UpdateHands(float dt) {
            Vector2 delta = Hand - _oldHand;
            _oldHand = Hand;

            if (_press.Pressed()) {
                if (_scripts.Any) _rush = true;
                _travel = _rub = 0f;
                _from = Hand;
                _calm = 0f;
                _isHeld = true;
                _isRestart = false;
                _grip = Pick();
            } else if (_isHeld && _press.Held()) {
                _travel += delta.Length();
                _rub += delta.Length();
                if (_isRestart && HoldRestart(dt)) {
                    _isRestart = false;
                    Restart();
                }
                if (_grip != null) Hold(_grip);
            } else if (_isHeld) {
                _isHeld = false;
                _calm = 0f;
                if (_isRestart && CardIsUp && Near(RestartAt, 110f)) Restart();
                _isRestart = false;
                Grip was = _grip;
                _grip = null;
                if (was != null) Release(was);
            }
            if (!_isRestart) _restartCharge = MathF.Max(0f, _restartCharge - dt * 3f);
            _carry = Vector2.Lerp(_carry, Hand, 1f - MathF.Exp(-22f * dt));
        }
        private Grip Pick() {
            switch (PressInterface()) {
                case Pressed.Something: return null;
                case Pressed.Restart:
                    _isRestart = true;
                    return null;
            }
            if (_scripts.Any || _end != null) return null;

            foreach (Grip grip in _grips) {
                Vector2 at = grip.At();
                if (!grip.Can() || MathF.Abs(Hand.X - at.X) > grip.Half.X || MathF.Abs(Hand.Y - at.Y) > grip.Half.Y) continue;
                _sounds.Tick();
                _carry = at;
                return grip;
            }
            return null;
        }
        private void Hold(Grip grip) {
            TMove? move = grip.Pull?.Invoke(Hand - _from);
            if (move == null && grip.Rub != null && _rub > 800f) move = grip.Rub;
            if (move is not TMove m) return;
            _grip = null;
            if (!Try(m)) _sounds.Creak();
        }
        private void Release(Grip grip) {
            if (_travel < 40f) {
                if (grip.Click is TMove click && Try(click)) return;
                grip.Tap?.Invoke();
                if (grip.Hint is TMove hint && CanUse(_shown, hint)) Ask(hint);
            } else if (grip.Drops.Length > 0 && (SpotAt(grip) is not TMove move || !Try(move))) {
                _sounds.Tick();
            }
        }
        /// <summary>The closest thing under the hand that could get what's in it.</summary>
        private TMove? SpotAt(Grip grip) {
            TMove? best = null;
            float closest = 1f;
            foreach (TMove move in grip.Drops) {
                if (!CanUse(_shown, move)) continue;
                var (at, radius) = Target(move);
                float d = Vector2.Distance(Hand, at) / (radius + 30f);
                if (d >= closest) continue;
                closest = d;
                best = move;
            }
            return best;
        }

        protected bool IsHeld(Grip grip) => _grip == grip;
        /// <summary>How far the hand pulled it.</summary>
        protected Vector2 PullOf(Grip grip) => _grip == grip ? Hand - _from : Vector2.Zero;

        /// <summary>When nobody touches anything for a while, whatever can be used takes turns showing how it moves.</summary>
        private void UpdateAsk(float dt) {
            if (_scripts.Any || _end != null || _isHeld || _picked != null) {
                _asking = null;
                return;
            }
            _askTime += dt / 1.5f;
            if (_asking != null) {
                if (_askTime >= 1f) _asking = null;
            } else if (_calm > 5f && _askTime > 1.6f) {
                for (int i = 0; i < _grips.Length; i++) {
                    _askNext = (_askNext + 1) % _grips.Length;
                    if (!_grips[_askNext].Can() || _grips[_askNext].Hint is not TMove hint || !CanUse(_shown, hint)) continue;
                    _asking = hint;
                    _askTime = 0f;
                    break;
                }
            }
        }
        private void Ask(TMove move) {
            _asking = move;
            _askTime = 0f;
        }
        /// <summary>Goes from 0 to 1 and back while that move is being hinted at.</summary>
        protected float Tug(TMove move) {
            if (_asking is not TMove m || !EqualityComparer<TMove>.Default.Equals(m, move)) return 0f;
            float s = MathF.Sin(MathHelper.Clamp(_askTime, 0f, 1f) * MathF.PI);
            return s * s;
        }

        protected void Poke(object who) {
            _poked = who;
            _pokeTime = 0f;
        }
        protected float Poked(object who, float height = 14f) => Equals(_poked, who) ? Hop(_pokeTime / 0.3f) * height : 0f;

        public override void Draw(Matrix view) {
            Vector2 shake = _shake < 0.3f ? Vector2.Zero : new Vector2(MathF.Sin(_time * 71f), MathF.Cos(_time * 83f)) * _shake;
            float size = MathF.Max(0.001f, _pop.Value);
            Matrix pop =
                Matrix.CreateTranslation(-Width / 2f, -_floor, 0f) *
                Matrix.CreateScale(size, size, 1f) *
                Matrix.CreateTranslation(Width / 2f + shake.X, _floor + shake.Y, 0f);

            _pen.Alpha = 1f;
            _pen.Sb.Begin(pop * view);
            DrawScene();
            _pen.Alpha = 1f;
            _pen.Sb.End();

            _pen.Sb.Begin(view);
            _particles.Draw(_pen);
            if (_grip is { Draw: not null }) DrawHeld(_grip);
            DrawFinger();
            _pen.Sb.End();

            _pen.Sb.Begin(view);
            DrawInterface();
            _pen.Sb.End();
        }
        private void DrawHeld(Grip grip) {
            TMove? under = SpotAt(grip);
            foreach (TMove move in grip.Drops) {
                if (!CanUse(_shown, move)) continue;
                var (at, radius) = Target(move);
                bool here = under is TMove u && EqualityComparer<TMove>.Default.Equals(u, move);
                _pen.Sb.BorderCircle(at, radius + (here ? 8f : 0f), new Color(Palette.Cream, here ? 1f : 0.7f), here ? 9f : 6f, dash: new DashStyle(20f, 16f, _time * 0.6f, DashCap.Round, DashSnap.Off));
            }
            _pen.F = new Frame(_carry, MathHelper.Clamp((Hand.X - _carry.X) * 0.006f, -0.4f, 0.4f), 1.08f);
            Sticker(grip.Draw);
        }
        // Someone's finger, showing how it's done.
        private void DrawFinger() {
            if (_asking is not TMove move) return;
            Grip grip = Array.Find(_grips, g => g.Hint is TMove h && EqualityComparer<TMove>.Default.Equals(h, move) && g.Can());
            if (grip == null) return;
            float t = MathHelper.Clamp(_askTime, 0f, 1f), a = MathF.Min(1f, MathF.Min(t, 1f - t) * 8f);
            Vector2 at = grip.Finger?.Invoke(Smooth(Ramp(t, 0.2f, 0.8f))) ?? grip.At() - new Vector2(0f, 34f * Tug(move));
            _pen.Sb.FillCircle(at, 29f, new Color(Palette.Ink, 0.35f * a));
            _pen.Sb.FillCircle(at, 24f, new Color(Palette.Cream, 0.95f * a));
        }
        private void DrawInterface() {
            DrawButtons();
            if (CardIsUp) {
                DrawCard();
            } else if (_run.Moves.Count == 0) {
                DrawTitle();
                DrawMedals();
            } else {
                DrawRuns();
            }
        }
        protected virtual void DrawTitle() {
            float y = _floor + 100f;
            Centered(Title, Width / 2f + 5f, y + 8f, 104f, 900f, Palette.Ink);
            Centered(Title, Width / 2f, y, 104f, 900f, Palette.Hex(0xFFD23F));
            if (_picked == null) Centered(Goal, Width / 2f, y + 108f, 40f, 900f, Palette.Cream);
        }
        /// <summary>Draws it with a white outline while it can be used.</summary>
        protected void Usable(bool can, Action draw) {
            if (can && _end == null) Outline(draw);
            draw();
        }

        /// <summary>Goes along those points, with the angle as the third number.</summary>
        protected static IEnumerable<float> Move(Thing who, float length, Func<float, float> ease, params Vector3[] way) {
            var from = new Vector3(who.X.Value, who.Y.Value, who.A.Value);
            way = [from, .. way];
            for (float t = 0f; t < length; t += 1f / 60f) {
                float p = ease(t / length) * (way.Length - 1);
                int i = Math.Min((int)p, way.Length - 2);
                Vector3 at = Vector3.Lerp(way[i], way[i + 1], p - i);
                who.Put(at.X, at.Y, at.Z);
                yield return 1f / 60f;
            }
            who.Put(way[^1].X, way[^1].Y, way[^1].Z);
        }
        protected static IEnumerable<float> Jump(Thing who, float x, float y, float length, float arc, float a = 0f) {
            var from = new Vector3(who.X.Value, who.Y.Value, who.A.Value);
            for (float t = 0f; t < length; t += 1f / 60f) {
                float p = t / length;
                who.Put(MathHelper.Lerp(from.X, x, p), MathHelper.Lerp(from.Y, y, p) + Hop(p) * arc, MathHelper.Lerp(from.Z, a, p));
                yield return 1f / 60f;
            }
            who.Put(x, y, a);
        }
        protected static float Linear(float p) => p;
        protected static float In(float p) => p * p;
        protected static float Out(float p) => 1f - (1f - p) * (1f - p);

        protected override IReadOnlyList<TMove> Done => _run.Moves;
        protected override int Fatal => _run.Fatal;
        protected override float Newest => MathF.Min(1f, _sinceMove * 5f);
        /// <summary>A thought of someone who wants something.</summary>
        protected void Bubble(Vector2 at, float radius, Vector2 tail, Action draw) {
            _pen.F = new Frame(at);
            _pen.Circle(0, 0, radius, Palette.Cream);
            _pen.Circle(tail.X * 0.62f, -tail.Y * 0.62f, radius * 0.24f, Palette.Cream);
            _pen.Circle(tail.X * 0.85f, -tail.Y * 0.85f, radius * 0.14f, Palette.Cream);
            _pen.F = new Frame(at);
            draw();
        }

        private readonly TPuzzle _start;
        private readonly Solver<TPuzzle, TMove> _solver = new();
        private readonly List<Thing> _things = [];
        private readonly List<Soft> _softs = [];
        private Attempt<TPuzzle, TMove> _run;
        private Grip[] _grips;

        protected readonly Scripts _scripts = new();
        protected readonly Particles _particles = new();
        /// <summary>What's on the screen so far. It catches up with the rules during a script.</summary>
        protected TPuzzle _shown;
        protected TEnding? _end;
        protected float _floor, _shake, _calm, _pokeTime = 1f;

        private bool _rush, _isHeld, _isRestart;
        private Grip _grip;
        private Vector2 _oldHand, _from;
        protected Vector2 _carry;
        private float _travel, _rub, _askTime, _sinceMove = 1f;
        private TMove? _asking;
        private int _askNext = -1;
        private object _poked;
        private Spring _pop;
    }
}
