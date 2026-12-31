using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class Scene {
        private enum Toy { None, Cloud, Comet, Volcano, Sun, Moon, Rock, River }
        private enum Grab { None, Spin, Volcano, Dig, Comet, Moon, Cloud, Sun, Boulder, Restart, Used }

        private void UpdateHands(float dt) {
            Vector2 delta = Hand - _oldHand;
            _oldHand = Hand;

            if (_press.Pressed()) {
                if (_act != null) _act.Rush = true;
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
            float pullComet = Tug(Toy.Comet), pullMoon = Tug(Toy.Moon), shake = Ask(Toy.Cloud);

            if (_grab == Grab.Comet) _comet.Toward(Hand, dt, 420f, 34f);
            else _comet.Toward(CometHome + bob + new Vector2(110f, 200f) * pullComet, dt, 90f, 13f);

            if (_grab == Grab.Boulder) _rock.Toward(Hand + new Vector2(0f, 40f), dt, 150f, 20f);
            else _rock.Set(SiteTop(Site.Hill, 62f + 60f * Tug(Toy.Rock)));

            if (_grab == Grab.Cloud) _cloudAt.Toward(new Vector2(MathHelper.Clamp(Hand.X, _center.X - 300f, _center.X + 300f), CloudHome.Y + (Hand.Y - CloudHome.Y) * 0.2f), dt, 420f, 30f);
            else if (shake > 0f) _cloudAt.Toward(CloudHome + new Vector2(MathF.Sin(shake * MathF.Tau * 3f) * 90f, 0f), dt, 420f, 30f);
            else if (Leaving) _cloudAt.Toward(CloudHome + new Vector2(340f, 0f) - bob, dt, 40f, 13f);
            else _cloudAt.Toward(CloudHome - bob, dt, 90f, 13f);

            if (_grab == Grab.Moon) _moon.Toward(Hand, dt, 420f, 34f);
            else if (_act is { Move.Power: Power.Moon, HasHit: false }) _moon.Toward(OrbitAt(_orbit), dt, 30f, 9f);
            else if (Leaving) _moon.Toward(CometHome, dt, 12f, 7f);
            else if (_shown.Moon) _moon.Toward(OrbitAt(_orbit), dt, 60f, 14f);
            else if (!_shown.Moon) _moon.Toward(MoonHome + bob + new Vector2(20f, -220f) * pullMoon, dt, 90f, 13f);
        }

        /// <summary>The rocket is on its way or already there.</summary>
        private bool Leaving => _shown.Won || _act?.Hit.Won == true;

        private Grab Pick() {
            switch (PressInterface()) {
                case Pressed.Something: return Grab.Used;
                case Pressed.Restart: return Grab.Restart;
            }

            if (_act == null && _story.Ending == null) {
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
                    _sunCharge += dt / 0.85f;
                    if (_sunCharge >= 1f) {
                        Try(Power.Sun, TopSite, SunHome);
                        _grab = Grab.Used;
                    }
                    break;
                case Grab.Cloud:
                    _rub += MathF.Abs(delta.X);
                    Drip(MathF.Min(40f, MathF.Abs(delta.X) / dt * 0.02f), dt);
                    if (_rub >= 900f) {
                        Try(Power.Rain, TopSite, CloudHome);
                        _grab = Grab.Used;
                    }
                    break;
                case Grab.Restart:
                    if (!HoldRestart(dt)) break;
                    _grab = Grab.Used;
                    Restart();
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
                    else if (_travel < 30f) Show(Toy.River);
                    break;
                case Grab.Volcano:
                    TapVolcano();
                    break;
                case Grab.Comet:
                    if (OverPlanet) Try(Power.Comet, NearestSite(Hand), _comet.Position);
                    else if (_travel < 30f) Show(Toy.Comet);
                    break;
                case Grab.Sun:
                    if (_travel < 30f) Show(Toy.Sun);
                    break;
                case Grab.Boulder:
                    // It's heavy. A quick swipe that was meant to spin the planet doesn't throw it.
                    if (_grabTime > 0.35f && OverPlanet && NearestSite(Hand) != Site.Hill) Try(Power.Boulder, NearestSite(Hand), _rock.Position);
                    else if (_travel < 30f) Show(Toy.Rock);
                    break;
                case Grab.Moon:
                    bool flicked = _handVelocity.Length() > 700f && _travel > 60f;
                    bool placed = Vector2.Distance(_moon.Position, MoonHome) > 330f;
                    if (flicked || placed) {
                        Vector2 d = _moon.Position + _handVelocity * 0.15f - _center;
                        _orbit = MathF.Atan2(d.Y / 500f, d.X / 470f);
                        Try(Power.Moon, Site.Lake, _moon.Position);
                    } else if (_travel < 30f) {
                        Show(Toy.Moon);
                    }
                    break;
                case Grab.Cloud:
                    if (_travel > 30f || _grabTime > 0.5f) break;
                    Try(Power.Lightning, TopSite, CloudHome);
                    break;
                case Grab.Restart:
                    if (CardIsUp && Near(RestartAt, 110f)) Restart();
                    break;
            }
        }

        private void TapVolcano() {
            _squash.Velocity -= 7f;
            if (!_shown.CanUse(Power.Erupt)) {
                // There's nothing left in there. It coughs.
                _sounds.Thud(0.5f);
                _particles.Burst(SiteTop(Site.Volcano, 140f), 5, 120f, 0.9f, 10f, new Color(Palette.Hex(0x4A3350), 0.6f), -200f, 12f);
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

        private void Drip(float perSecond, float dt) {
            for (int i = 0; i < Times(perSecond, dt); i++) {
                Vector2 from = _cloudAt.Position + new Vector2(Particles.Range(-70, 70), 40);
                _particles.Add(from, new Vector2(0f, 500f), 0.35f, 4f, Palette.WaterLight, streak: true);
            }
        }

        /// <summary>
        /// When nobody touches anything for a while, whatever can be used takes turns showing how it moves. A tap on
        /// something that needs more than a tap shows it right away.
        /// </summary>
        private void UpdateAsk(float dt) {
            if (_act != null || _story.Ending != null || _grab != Grab.None || _picked != null) {
                _asking = Toy.None;
                return;
            }
            float before = _askTime;
            _askTime += dt / _askLength;
            if (_asking != Toy.None) {
                if (_askTime >= 1f) _asking = Toy.None;
            } else if (_calm > 5f && _askTime > 1.6f) {
                do _askNext = _askNext == Toy.River ? Toy.Cloud : _askNext + 1; while (!CanAsk(_askNext));
                Show(_askNext, false);
                before = -1f;
            }

            if (_asking == Toy.Cloud) Drip(30f, dt);
            if (_asking == Toy.Volcano) {
                for (int i = 0; i < 3; i++) {
                    float beat = 0.1f + i * 0.2f;
                    if (before >= beat || _askTime < beat) continue;
                    _squash.Velocity -= 4f;
                    _particles.Burst(SiteTop(Site.Volcano, 130f), 4 + i * 2, 160f, 0.6f, 9f, Palette.Hex(0x4A3350), 300f);
                }
            }
        }
        private void Show(Toy toy, bool touched = true) {
            _asking = toy;
            _askTime = 0f;
            if (touched) _calm = 0f;
        }
        private bool CanAsk(Toy toy) => toy switch {
            Toy.Comet => _shown.Comet,
            Toy.Volcano => _shown.CanUse(Power.Erupt),
            Toy.Cloud => _shown.Cloud > 0,
            Toy.Moon => !_shown.Moon,
            Toy.Rock => _shown.Boulder == Boulder.Hill,
            Toy.River => _shown.CanUse(Power.River),
            _ => true,
        };
        /// <summary>How far something is into its turn, from 0 to 1.</summary>
        private float Ask(Toy toy) => _asking == toy ? MathHelper.Clamp(_askTime, 0f, 1f) : 0f;
        private float Tug(Toy toy) {
            float s = MathF.Sin(Ask(toy) * MathF.PI);
            return s * s;
        }
        private float SunGlow => MathF.Max(_sunCharge, Tug(Toy.Sun) * 0.8f);

        private bool OverPlanet => Vector2.Distance(Hand, _center) < _radius + 190f;

        private Grab _grab;
        private Vector2 _oldHand, _handVelocity;
        private float _grabTime, _travel;
        private float _sunCharge, _rub, _dig;
        private int _taps;
        private float _tapTimer;

        private const float _askLength = 1.5f;
        private Toy _asking, _askNext;
        private float _askTime;
    }
}
