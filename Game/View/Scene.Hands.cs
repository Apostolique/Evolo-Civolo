using System;
using Apos.Input;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class Scene {
        private enum Grab { None, Spin, Volcano, Dig, Comet, Moon, Cloud, Sun, Boulder, Restart, Used }

        /// <summary>Set by the game every frame, in the scene's own units.</summary>
        public Vector2 Hand { get; set; }

        private void UpdateHands(float dt) {
            Vector2 delta = Hand - _oldHand;
            _oldHand = Hand;

            if (_press.Pressed()) {
                _grabTime = 0f;
                _travel = 0f;
                delta = Vector2.Zero;
                _handVelocity = Vector2.Zero;
                _grab = Pick();
                _calm = 0f;
            } else if (_press.Held() && _grab != Grab.None) {
                _grabTime += dt;
                _travel += delta.Length();
                _handVelocity = Vector2.Lerp(_handVelocity, delta / dt, 0.4f);
                Hold(delta, dt);
            } else if (_grab != Grab.None) {
                Grab was = _grab;
                _grab = Grab.None;
                _calm = 0f;
                Release(was);
            }

            if (_grab == Grab.None) {
                _sunCharge = MathF.Max(0f, _sunCharge - dt * 3f);
                _restartCharge = MathF.Max(0f, _restartCharge - dt * 3f);
                _rub = 0f;
            }
            if (_grab != Grab.Dig) _dig = MathF.Max(0f, _dig - dt * 2f);
            _tapTimer -= dt;
            if (_tapTimer <= 0f) _taps = 0;

            Float(dt);
        }

        // Everything that's in the sky follows the hand or drifts back to its place.
        private void Float(float dt) {
            Vector2 bob = new(0f, MathF.Sin(_time * 1.2f) * 8f);

            if (_grab == Grab.Comet) _comet.Toward(Hand, dt, 420f, 34f);
            else _comet.Toward(CometHome + bob, dt, 90f, 13f);

            if (_grab == Grab.Boulder) _rock.Toward(Hand + new Vector2(0f, 40f), dt, 150f, 20f);
            else _rock.Set(SiteTop(Site.Hill, 62f));

            if (_grab == Grab.Cloud) _cloudAt.Toward(new Vector2(MathHelper.Clamp(Hand.X, _center.X - 300f, _center.X + 300f), CloudHome.Y + (Hand.Y - CloudHome.Y) * 0.2f), dt, 420f, 30f);
            else if (_grab == Grab.Sun && _shown.Stormy) _cloudAt.Toward(SunHome + new Vector2(-40f, 60f), dt, 90f, 13f);
            else if (Leaving) _cloudAt.Toward(CloudHome + new Vector2(340f, 0f) - bob, dt, 40f, 13f);
            else _cloudAt.Toward(CloudHome - bob, dt, 90f, 13f);

            if (_grab == Grab.Moon) _moon.Toward(Hand, dt, 420f, 34f);
            else if (_act is { Move.Power: Power.Moon, HasHit: false }) _moon.Toward(OrbitAt(_orbit), dt, 30f, 9f);
            else if (Leaving) _moon.Toward(CometHome, dt, 12f, 7f);
            else if (_shown.Moon) _moon.Toward(OrbitAt(_orbit), dt, 60f, 14f);
            else if (!_shown.Moon) _moon.Toward(MoonHome + bob, dt, 90f, 13f);
        }

        /// <summary>The rocket is on its way or already there.</summary>
        private bool Leaving => _shown.Won || _act?.Hit.Won == true;

        private Grab Pick() {
            if (Near(SoundAt, 60f)) {
                _sounds.Muted = !_sounds.Muted;
                _sounds.Tick();
                Persist();
                return Grab.Used;
            }
            if (_story.Moves.Count > 0 && Near(RestartAt, 80f)) {
                _sounds.Tick();
                return Grab.Restart;
            }
            if (_story.Moves.Count == 0) {
                for (int i = 0; i < Endings.Count; i++) {
                    if (!Near(MedalAt(i), 50f)) continue;
                    _picked = _save.Has((Ending)i) ? (Ending)i : null;
                    _sounds.Tick();
                    return Grab.Used;
                }
            }
            if (CardIsUp && Hand.Y > CardTop) return Grab.Used;

            if (_act == null && !_shown.Won) {
                if (_shown.Comet && Near(_comet.Position, 105f)) return Take(Grab.Comet);
                if (_shown.Cloud > 0 && NearCloud()) return Take(Grab.Cloud);
                if (Near(SunHome, 115f)) return Take(Grab.Sun);
                if (!_shown.Moon && Near(_moon.Position, 105f)) return Take(Grab.Moon);
                if (_shown.Boulder == Boulder.Hill && Near(SiteTop(Site.Hill, 100f), 85f)) return Take(Grab.Boulder);
                if (Near(SiteTop(Site.Volcano, 60f), 115f)) return Grab.Volcano;
                if (_shown.CanUse(Power.River) && Near(SiteTop(Site.Lake, -40f), 115f)) {
                    _dig = 0f;
                    return Grab.Dig;
                }
            }
            return Grab.Spin;

            Grab Take(Grab grab) {
                _sounds.Tick();
                return grab;
            }
        }
        private bool Near(Vector2 at, float distance) => Vector2.DistanceSquared(Hand, at) < distance * distance;
        private bool NearCloud() {
            Vector2 d = Hand - _cloudAt.Position;
            return MathF.Abs(d.X) < 150f && MathF.Abs(d.Y) < 95f;
        }

        private void Hold(Vector2 delta, float dt) {
            switch (_grab) {
                case Grab.Spin:
                    Spin(delta, dt);
                    break;
                case Grab.Volcano:
                    if (_travel > 36f) _grab = Grab.Spin;
                    break;
                case Grab.Dig:
                    Dig(dt);
                    break;
                case Grab.Sun:
                    if (_shown.Stormy) {
                        if (_grabTime > 0.45f) {
                            Shrug();
                            _grab = Grab.Used;
                        }
                        break;
                    }
                    _sunCharge += dt / 0.85f;
                    if (_sunCharge >= 1f) {
                        Try(Power.Sun, TopSite, SunHome);
                        _grab = Grab.Used;
                    }
                    break;
                case Grab.Cloud:
                    _rub += MathF.Abs(delta.X);
                    for (int i = 0; i < Times(MathF.Min(40f, MathF.Abs(delta.X) / dt * 0.02f), dt); i++) {
                        Vector2 from = _cloudAt.Position + new Vector2(Particles.Range(-70, 70), 40);
                        _particles.Add(from, new Vector2(0f, 500f), 0.35f, 4f, Palette.WaterLight, streak: true);
                    }
                    if (_rub >= 900f) {
                        Try(Power.Rain, TopSite, CloudHome);
                        _grab = Grab.Used;
                    }
                    break;
                case Grab.Restart:
                    if (CardIsUp) break;
                    _restartCharge += dt / 0.6f;
                    if (_restartCharge >= 1f) {
                        _grab = Grab.Used;
                        Restart();
                    }
                    break;
            }
        }

        private void Spin(Vector2 delta, float dt) {
            Vector2 now = Hand - _center, before = now - delta;
            if (now.Length() < 70f || before.Length() < 70f) return;
            float turn = MathHelper.WrapAngle(MathF.Atan2(now.Y, now.X) - MathF.Atan2(before.Y, before.X));
            _spin += turn;
            _spinVelocity = MathHelper.Lerp(_spinVelocity, turn / dt, 0.4f);
            Settle();
        }
        private void Settle() => _spinTarget = MathF.Round((_spin + MathHelper.Clamp(_spinVelocity * 0.12f, -1f, 1f)) / _quarter) * _quarter;

        // The channel follows the finger from the lake to the plain, only so fast. Letting go early after a quick swipe
        // spins the planet instead.
        private void Dig(float dt) {
            Vector2 d = Hand - _center;
            float along = MathHelper.WrapAngle(SiteAngle(Site.Lake) - MathF.Atan2(d.Y, d.X)) / _quarter;
            bool onTheGround = MathF.Abs(d.Length() - _radius) < 130f;

            if (!onTheGround || along < -0.3f) {
                _grab = Grab.Spin;
                return;
            }
            float before = _dig;
            _dig = MathF.Min(MathF.Max(_dig, along), _dig + dt * 1.9f);
            if (_dig > before && _dig > 0.25f) {
                for (int i = 0; i < Times(40f, dt); i++) {
                    Vector2 at = SiteAt(Site.Lake, -_dig * _quarter * _radius, 0f).Origin;
                    _particles.Add(at, Rotate(Vector2.Normalize(at - _center), Particles.Range(-1f, 1f)) * 260f, 0.4f, 8f, Palette.Soil, 900f);
                }
            }
            if (_dig >= 0.9f) {
                _grab = Grab.Used;
                Try(Power.River, Site.Plain, Hand);
            }
        }

        private void Release(Grab was) {
            switch (was) {
                case Grab.Spin:
                    Settle();
                    break;
                case Grab.Dig:
                    if (_grabTime < 0.45f && _travel > 150f) _spinTarget -= _quarter;
                    break;
                case Grab.Volcano:
                    TapVolcano();
                    break;
                case Grab.Comet:
                    if (OverPlanet) Try(Power.Comet, NearestSite(Hand), _comet.Position);
                    break;
                case Grab.Boulder:
                    // It's heavy. A quick swipe that was meant to spin the planet doesn't throw it.
                    if (_grabTime > 0.35f && OverPlanet && NearestSite(Hand) != Site.Hill) Try(Power.Boulder, NearestSite(Hand), _rock.Position);
                    break;
                case Grab.Moon:
                    bool flicked = _handVelocity.Length() > 700f && _travel > 60f;
                    bool placed = Vector2.Distance(_moon.Position, MoonHome) > 330f;
                    if (flicked || placed) {
                        Vector2 d = _moon.Position + _handVelocity * 0.15f - _center;
                        _orbit = MathF.Atan2(d.Y / 500f, d.X / 470f);
                        Try(Power.Moon, Site.Lake, _moon.Position);
                    }
                    break;
                case Grab.Cloud:
                    if (_travel > 30f || _grabTime > 0.5f) break;
                    if (_shown.Stormy) Try(Power.Lightning, TopSite, CloudHome);
                    else Shrug();
                    break;
                case Grab.Restart:
                    if (CardIsUp && Near(RestartAt, 110f)) Restart();
                    break;
            }
        }

        private void TapVolcano() {
            _squash.Velocity -= 7f;
            if (!_shown.CanUse(Power.Erupt)) {
                Shrug();
                return;
            }
            _taps++;
            _tapTimer = 1.6f;
            _sounds.Thud(_taps * 0.2f - 0.2f);
            _shake = 4f * _taps;
            Vector2 mouth = SiteTop(Site.Volcano, 130f);
            _particles.Burst(mouth, 6 * _taps, 220f, 0.6f, 11f, _taps == 1 ? Palette.Hex(0x4A3350) : Palette.Lava, 500f);
            if (_taps >= 3) {
                _taps = 0;
                Try(Power.Erupt, Site.Volcano, mouth);
            }
        }

        private bool OverPlanet => Vector2.Distance(Hand, _center) < _radius + 190f;
        private bool CardIsUp => _announced != null;
        private float CardTop => _height - 420f;
        private Vector2 SoundAt => new(90f, 150f);
        private Vector2 RestartAt => CardIsUp ? new Vector2(935f, CardTop + 125f) : new Vector2(975f, _height - 125f);
        private Vector2 MedalAt(int i) {
            int row = i / 8;
            int inRow = row == 0 ? 8 : Endings.Count - 8;
            return new Vector2(Width / 2f + (i % 8 - (inRow - 1) / 2f) * 112f, _height - 240f + row * 108f);
        }

        private readonly ICondition _press = new AnyCondition(new MouseCondition(MouseButton.LeftButton), new TouchCondition());

        private Grab _grab;
        private Vector2 _oldHand, _handVelocity;
        private float _grabTime, _travel;
        private float _sunCharge, _restartCharge, _rub, _dig;
        private int _taps;
        private float _tapTimer;
    }
}
