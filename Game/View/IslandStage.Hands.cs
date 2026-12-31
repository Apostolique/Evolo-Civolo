using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class IslandStage {
        private enum Grab { None, Tree, Coconut, Bottle, Shorts, Barrel, Cloud, Restart, Used }

        private void UpdateHands(float dt) {
            Vector2 delta = Hand - _oldHand;
            _oldHand = Hand;

            if (_press.Pressed()) {
                if (_scripts.Any) _rush = true;
                _grabTime = 0f;
                _travel = 0f;
                _rub = 0f;
                _from = Hand;
                delta = Vector2.Zero;
                _grab = Pick();
                _calm = 0f;
            } else if (_press.Held() && _grab != Grab.None) {
                _grabTime += dt;
                _travel += delta.Length();
                Hold(delta, dt);
            } else if (_grab != Grab.None) {
                Grab was = _grab;
                _grab = Grab.None;
                _calm = 0f;
                Release(was);
            }

            if (_grab == Grab.None) _restartCharge = MathF.Max(0f, _restartCharge - dt * 3f);
            if (_grab != Grab.Barrel) _pull = MathF.Max(0f, _pull - dt * 5f);
            if (_grab != Grab.Cloud && !_blowing) _breath = MathF.Max(0f, _breath - dt * 3f);

            float bend = _grab == Grab.Tree ? MathHelper.Clamp(Hand.X - _from.X, -90f, 90f) : Ask(Tool.Tree) > 0f ? MathF.Sin(Ask(Tool.Tree) * MathF.Tau * 3f) * 34f : 0f;
            // It's a tree, so it swings a bit before it stops.
            _bendSpeed += ((bend - _bend) * 420f - _bendSpeed * 13f) * MathF.Min(dt, 1f / 30f);
            _bend += _bendSpeed * MathF.Min(dt, 1f / 30f);

            if (Holding is null) return;
            Vector2 to = Hand;
            if (_grab == Grab.Shorts && !_isOut) {
                // The sea doesn't let go that easily.
                Vector2 home = P(ShortsAt), way = Hand - home;
                to = home + way * 0.35f;
                if (way.Length() > 130f) {
                    _isOut = true;
                    _sounds.Splash();
                    Splash(ShortsAt.X, 14);
                }
            }
            _held = Vector2.Lerp(_held, to, 1f - MathF.Exp(-22f * dt));
        }

        private Grab Pick() {
            switch (PressInterface()) {
                case Pressed.Something: return Grab.Used;
                case Pressed.Restart: return Grab.Restart;
            }
            if (_scripts.Any || _day.Ending != null) return Grab.None;

            for (int i = 0; i < _shown.Loose; i++) {
                if (Near(P(OnGround(LooseX(i))) - new Vector2(0f, 24f), 52f)) return Take(Grab.Coconut, OnGround(LooseX(i)) + new Vector2(0f, 24f));
            }
            if (_shown.CanUse(Tool.Bottle) && Near(P(OnGround(_bottleX)) - new Vector2(0f, 40f), 66f)) return Take(Grab.Bottle, OnGround(_bottleX) + new Vector2(0f, 40f));
            if (_shown.CanUse(Tool.Shorts) && Near(P(ShortsAt), 95f)) {
                _isOut = false;
                return Take(Grab.Shorts, ShortsAt);
            }
            if (_shown.CanUse(Tool.Barrel) && Near(P(_barrel.At), 62f)) return Take(Grab.Barrel, _barrel.At);
            if (Near(CloudHome, 135f)) return Take(Grab.Cloud, Vector2.Zero);
            if (Near(P(_treetop), 170f) || Near(P(_treeX - 40f, 500f), 90f)) return Take(Grab.Tree, Vector2.Zero);
            Poke();
            return Grab.Used;

            Grab Take(Grab grab, Vector2 at) {
                _sounds.Tick();
                _held = P(at);
                return grab;
            }
        }
        /// <summary>Nobody can be moved by hand, but they notice.</summary>
        private void Poke() {
            if (Near(P(_gull.At + new Vector2(0f, 26f)), 55f)) {
                Notice(_gull);
                _squawk = 1f;
                _sounds.Quack();
            } else if (Near(P(_crab.At + new Vector2(0f, 25f)), 65f)) {
                Notice(_crab);
                _claws.Velocity = 9f;
                _sounds.Tick();
            } else if (_pose != Pose.Flat && Near(P(CastawayAt), 75f)) {
                Notice(_castaway);
                _sounds.Boing(_pose == Pose.Asleep ? -0.4f : 0f);
            }

            void Notice(Actor who) {
                _poked = who;
                _pokeTime = 0f;
            }
        }

        private void Hold(Vector2 delta, float dt) {
            switch (_grab) {
                case Grab.Tree:
                    _rub += MathF.Abs(delta.X);
                    for (int i = 0; i < Times(MathF.Min(14f, MathF.Abs(delta.X) / dt * 0.01f), dt); i++) DropLeaf();
                    if (_rub >= 750f) Do(new Nudge(Tool.Tree, Spot.Hill));
                    break;
                case Grab.Barrel:
                    _pull = MathHelper.Clamp((_from.X - Hand.X) / 130f, 0f, 1f);
                    if (_pull >= 1f) Do(new Nudge(Tool.Barrel, Spot.Hill));
                    break;
                case Grab.Cloud:
                    float before = _breath;
                    _breath = MathF.Min(1f, _breath + dt / 0.7f);
                    if (before < 1f && _breath >= 1f) _sounds.Pop(0.4f);
                    break;
                case Grab.Restart:
                    if (!HoldRestart(dt)) break;
                    _grab = Grab.Used;
                    Restart();
                    break;
            }

            void Do(Nudge move) {
                Try(move);
                _grab = Grab.Used;
            }
        }

        private void Release(Grab was) {
            switch (was) {
                case Grab.Coconut: Drop(Tool.Coconut); break;
                case Grab.Bottle: Drop(Tool.Bottle); break;
                case Grab.Shorts: Drop(Tool.Shorts); break;
                case Grab.Tree:
                    if (_travel < 60f) Show(Tool.Tree);
                    break;
                case Grab.Barrel:
                    if (_travel < 60f) Show(Tool.Barrel);
                    break;
                case Grab.Cloud:
                    if (_breath >= 0.7f) Try(new Nudge(Tool.Cloud, Spot.Sky));
                    else Show(Tool.Cloud);
                    break;
                case Grab.Restart:
                    if (CardIsUp && Near(RestartAt, 110f)) Restart();
                    break;
            }

            void Drop(Tool tool) {
                if (_travel < 30f) Show(tool);
                else if (SpotAt(tool) is Spot spot && Try(new Nudge(tool, spot))) return;
                else _sounds.Tick();
            }
        }

        private Tool? Holding => _grab switch { Grab.Coconut => Tool.Coconut, Grab.Bottle => Tool.Bottle, Grab.Shorts => Tool.Shorts, _ => null };

        /// <summary>The closest thing under the hand that could use it.</summary>
        private Spot? SpotAt(Tool tool) {
            Spot? best = null;
            float closest = 1f;
            foreach (Nudge move in Island.Moves) {
                if (move.Tool != tool || !_shown.CanUse(move)) continue;
                var (at, radius) = Target(move.Spot);
                float d = Vector2.Distance(Hand, P(at)) / (radius + 25f);
                if (d >= closest) continue;
                closest = d;
                best = move.Spot;
            }
            return best;
        }
        private (Vector2 At, float Radius) Target(Spot spot) => spot switch {
            Spot.Castaway => (CastawayAt, 78f),
            Spot.Fire => (OnGround(_fireX) + new Vector2(0f, 30f), 62f),
            Spot.Crab => (_crab.At + new Vector2(0f, 26f), 70f),
            Spot.Raft => (RaftAt + new Vector2(0f, 80f), 118f),
            _ => (new Vector2(92f, Level - 6f), 84f),
        };
        private Vector2 CastawayAt => _aboard ? RaftAt + new Vector2(66f, 55f) : _castaway.At + new Vector2(0f, _pose == Pose.Asleep ? 24f : 62f);

        private void DropLeaf() =>
            _particles.Add(P(_treetop + new Vector2(Particles.Range(-140f, 140f), Particles.Range(-20f, 60f))), new Vector2(Particles.Range(-40f, 40f), 30f), 1.2f, 7f, Palette.Leaf, 160f, 1f);
        private void Splash(float x, int count) {
            for (int i = 0; i < count; i++) {
                _particles.Add(P(x + Particles.Range(-40f, 40f), Level), new Vector2(Particles.Range(-160f, 160f), Particles.Range(-480f, -160f)), 0.8f, Particles.Range(5f, 11f), Palette.WaterLight, 1100f);
            }
        }
        private void Bubble(Vector2 at) => _particles.Add(P(at), new Vector2(0f, -70f), MathF.Max(0.2f, (Level - at.Y) / 85f), Particles.Range(4f, 9f), new Color(Palette.Ice, 0.7f));

        /// <summary>
        /// When nobody touches anything for a while, whatever can be used takes turns showing how it moves. A tap on
        /// something that needs more than a tap shows it right away.
        /// </summary>
        private void UpdateAsk(float dt) {
            _pokeTime += dt;
            _sinceMove += dt;
            if (_scripts.Any || _day.Ending != null || _grab != Grab.None || _picked != null) {
                _asking = null;
                return;
            }
            _askTime += dt / _askLength;
            if (_asking != null) {
                if (_askTime >= 1f) _asking = null;
            } else if (_calm > 5f && _askTime > 1.6f) {
                do _askNext = _askNext == Tool.Cloud ? Tool.Tree : _askNext + 1; while (!_shown.CanUse(_askNext));
                Show(_askNext, false);
            }
            if (_asking == Tool.Cloud) _breath = MathF.Max(_breath, Tug(Tool.Cloud) * 0.7f);
        }
        private void Show(Tool tool, bool touched = true) {
            _asking = tool;
            _askTime = 0f;
            if (touched) _calm = 0f;
        }
        /// <summary>How far something is into its turn, from 0 to 1.</summary>
        private float Ask(Tool tool) => _asking == tool ? MathHelper.Clamp(_askTime, 0f, 1f) : 0f;
        private float Tug(Tool tool) {
            float s = MathF.Sin(Ask(tool) * MathF.PI);
            return s * s;
        }

        private Vector2 CloudHome => P(735f, 1010f + MathF.Sin(_time * 1.1f) * 7f);

        private Grab _grab;
        private Vector2 _oldHand, _from, _held;
        private float _grabTime, _travel, _rub, _pull, _breath;
        private float _bend, _bendSpeed;
        /// <summary>Whether the shorts are out of the water.</summary>
        private bool _isOut;
        private bool _blowing;

        private Actor _poked;
        private float _pokeTime = 1f;

        private const float _askLength = 1.5f;
        private Tool? _asking;
        private Tool _askNext = Tool.Cloud;
        private float _askTime;
    }
}
