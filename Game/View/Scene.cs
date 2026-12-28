using System;
using System.Collections.Generic;
using Apos.Shapes;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>
    /// What's on screen. The rules live in <see cref="World"/>. This plays each move out, then catches up with
    /// what the rules said happened.
    /// </summary>
    public partial class Scene {
        public const float Width = 1080f;
        public const float MinHeight = 1920f;
        private const float _radius = 300f;
        private const float _quarter = MathF.PI / 2f;

        public Scene(ShapeBatch sb, ShapeFont font, Sounds sounds, Save save) {
            _pen = new Pen(sb);
            _art = new Sprites(_pen);
            _font = font;
            _sounds = sounds;
            _save = save;
            _sounds.Muted = save.Muted;

            var random = new Random(4);
            for (int i = 0; i < _stars.Length; i++) {
                float a = random.NextSingle() * MathF.Tau;
                float d = 500f + random.NextSingle() * 1100f;
                _stars[i] = new Vector3(MathF.Cos(a) * d, MathF.Sin(a) * d, 1.5f + random.NextSingle() * 3.5f);
            }

            _story = new Story(_solver);
            foreach (Move move in save.Moves) _story.TryDo(move, out _);
            _announced = _story.Ending;
            Snap(_story.World);
            Resize(MinHeight);
        }

        public Story Story => _story;
        /// <summary>Whether something is moving that needs every frame it can get.</summary>
        public bool Busy => _act != null || _grab != Grab.None || _calm < 1.2f;

        public void Resize(float height) {
            _height = height;
            _center = new Vector2(Width / 2f, height * 0.54f);
            _comet.Set(CometHome);
            _moon.Set(MoonHome);
            _cloudAt.Set(CloudHome);
            _skyIsOld = true;
        }

        public void Update(float dt) {
            _time += dt;
            _calm += dt;

            UpdateHands(dt);
            UpdateAct(dt);
            UpdateMotion(dt);
            Smolder(dt);
            _particles.Update(dt, _center);
        }

        private bool Try(Power power, Site site, Vector2 from) {
            if (_act != null) return false;

            var move = new Move(power, site);
            if (!_story.TryDo(move, out World hit)) {
                Shrug();
                return false;
            }

            _act = new Act { Move = move, From = from, Hit = hit, Next = _story.World };
            _calm = 0f;
            Persist();

            switch (power) {
                case Power.Erupt when hit.Won:
                    _sounds.Boom();
                    // The rocket leaves from the top.
                    _spinTarget = MathF.Round(_spin / MathF.Tau) * MathF.Tau;
                    break;
                case Power.Sun:
                    _sounds.Shine();
                    break;
                case Power.Rain:
                    _sounds.Rain();
                    break;
                case Power.Lightning:
                    _sounds.Zap();
                    _flash = 1f;
                    MakeBolt(CloudHome, SiteTop(site, 0f));
                    break;
                case Power.Moon:
                case Power.Comet:
                case Power.Boulder:
                    _sounds.Whoosh();
                    break;
            }
            return true;
        }

        private void Shrug() {
            _sounds.Nope();
            _shrug = 1f;
            _calm = 0f;
        }

        private void UpdateAct(float dt) {
            if (_act == null) return;

            Act act = _act;
            act.Time += dt;
            _calm = 0f;
            var (hitAt, nextAt, endAt) = Timing(act);

            if (act.Move.Power == Power.Rain && act.Time < 0.75f) {
                for (int i = 0; i < Times(90f, dt); i++) {
                    Vector2 from = _cloudAt.Position + new Vector2(Particles.Range(-80, 80), 30);
                    Vector2 to = SiteAt(act.Move.Site, Particles.Range(-110, 110), 0).Origin;
                    _particles.Add(from, (to - from) / 0.32f, 0.32f, 4f, Palette.WaterLight, streak: true);
                }
            }
            if (act.Hit.Won) {
                if (act.Time < 1f) _shake = 10f * act.Time;
                if (!act.Launched && act.Time >= 1f) {
                    act.Launched = true;
                    act.From = SiteTop(Site.Volcano, 120f);
                    act.Angle = SiteAngle(Site.Volcano);
                    _sounds.Boom();
                    _flash = 0.5f;
                    _particles.Burst(act.From, 60, 900f, 1.2f, 20f, Palette.Lava, 700f);
                    _particles.Burst(act.From, 30, 600f, 1.2f, 16f, Palette.LavaHot, 700f);
                }
                if (act.Time is > 1f and < _flightEnd) {
                    Vector2 at = CapsuleAt(act, out float rotation);
                    Vector2 back = new(-MathF.Sin(rotation), MathF.Cos(rotation));
                    for (int i = 0; i < Times(70f, dt); i++) {
                        _particles.Add(at + back * 20f, back * 200f + new Vector2(Particles.Range(-60, 60), Particles.Range(-60, 60)), 0.6f, 13f, i % 2 == 0 ? Palette.LavaHot : Palette.Cream, grow: 14f);
                    }
                }
            }

            if (!act.HasHit && act.Time >= hitAt) {
                act.HasHit = true;
                Land(act);
                Adopt(act.Hit);
            }
            if (!act.HasAged && act.Time >= nextAt) {
                act.HasAged = true;
                Adopt(act.Next);
                if (!act.Hit.Won) _sounds.Chime(_story.Moves.Count - 1);
            }
            if (act.Time >= endAt) {
                _act = null;
                Announce();
            }
        }

        private static (float Hit, float Next, float End) Timing(Act act) => act.Move.Power switch {
            Power.Erupt when act.Hit.Won => (_flightEnd, _flightEnd + 0.1f, _flightEnd + 0.6f),
            Power.Erupt => (0.2f, 0.95f, 1.1f),
            Power.Comet => (0.28f, 0.9f, 1f),
            Power.Boulder => (0.28f, 0.8f, 0.9f),
            Power.Sun => (0.05f, 0.6f, 0.7f),
            Power.Rain => (0.5f, 0.95f, 1.05f),
            Power.Lightning => (0.06f, 0.6f, 0.7f),
            Power.Moon => (0.9f, 1.5f, 1.6f),
            _ => (0f, 0.55f, 0.65f),
        };

        // The moment a move touches the planet.
        private void Land(Act act) {
            Vector2 at = SiteTop(act.Move.Site, 0f);
            switch (act.Move.Power) {
                case Power.Erupt when act.Hit.Won:
                    for (int i = 0; i < 6; i++) {
                        Color c = i % 3 == 0 ? Palette.LavaHot : i % 3 == 1 ? Palette.WaterLight : Palette.Hex(0xFF7FA5);
                        _particles.Burst(_moon.Position, 14, 700f, 1.6f, 11f, c);
                    }
                    _sounds.Won();
                    break;
                case Power.Erupt:
                    Vector2 mouth = SiteTop(Site.Volcano, 125f);
                    Vector2 up = Vector2.Normalize(mouth - _center);
                    for (int i = 0; i < 70; i++) {
                        Vector2 v = Rotate(up, Particles.Range(-0.6f, 0.6f)) * Particles.Range(400f, 1050f);
                        _particles.Add(mouth, v, Particles.Range(0.8f, 1.5f), Particles.Range(8f, 22f), i % 3 == 0 ? Palette.LavaHot : Palette.Lava, 1500f);
                    }
                    _sounds.Boom();
                    _shake = 22f;
                    break;
                case Power.Comet:
                    _particles.Burst(at, 46, 650f, 0.9f, 13f, Palette.WaterLight, 900f);
                    if (_shown.Heat > 0 && act.Move.Site == Site.Lake) _particles.Burst(at, 22, 300f, 1.4f, 20f, new Color(Palette.Cream, 0.7f), -420f, 24f);
                    _sounds.Splash();
                    _shake = 16f;
                    break;
                case Power.Boulder:
                    _particles.Burst(at, 26, 420f, 0.7f, 13f, Palette.Stone, 700f);
                    if (act.Move.Site == Site.Lake) _sounds.Splash();
                    else _sounds.Thud(-0.4f);
                    _shake = 14f;
                    break;
                case Power.Lightning:
                    _particles.Burst(at, 24, 560f, 0.5f, 8f, Palette.LavaHot, 300f);
                    _shake = 12f;
                    break;
                case Power.Moon:
                    _lake.Velocity += 14f;
                    for (int i = 0; i < 40 && _shown.Lake > 0 && !_shown.Ice; i++) {
                        Frame f = SiteAt(Site.Lake, Particles.Range(-140f, 60f), 0f);
                        Vector2 along = f.At(-1f, 0.6f) - f.Origin;
                        _particles.Add(f.Origin, along * Particles.Range(200f, 620f), Particles.Range(0.5f, 0.9f), Particles.Range(6f, 15f), i % 3 == 0 ? Palette.WaterLight : Palette.Water, 900f);
                    }
                    _sounds.Splash();
                    break;
                case Power.River:
                    _sounds.Splash();
                    break;
                case Power.Sun when _shown.Lake > act.Hit.Lake:
                    for (int i = 0; i < 16; i++) {
                        Vector2 from = SiteAt(Site.Lake, Particles.Range(-90f, 90f), -20f).Origin;
                        _particles.Add(from, (CloudHome - from) * Particles.Range(0.8f, 1.2f), Particles.Range(0.6f, 0.9f), 12f, new Color(Palette.Cream, 0.6f), grow: 16f);
                    }
                    break;
            }
        }

        private void Announce() {
            if (_story.Ending is not Ending ending || ending == _announced) return;

            _announced = ending;
            _isNew = !_save.Has(ending);
            _save.Add(ending);
            Persist();
            _card.Pop();
            if (ending != Ending.Civolo) _sounds.Lost();
        }

        private void Restart() {
            _save.LastMoves = [.. _story.Moves];
            _save.LastFatal = _story.Fatal;
            _story = new Story(_solver);
            _announced = null;
            _act = null;
            _picked = null;
            Persist();

            _particles.Burst(_center, 50, 900f, 0.8f, 18f, _era.Sky1);
            _sounds.Whoosh();
            Snap(_story.World);
            Resize(_height);
            _planet.Pop();
            _spin = 0f;
            _spinTarget = 0f;
            _spinVelocity = 0f;
        }

        private void Persist() {
            _save.Moves = [.. _story.Moves];
            _save.Muted = _sounds.Muted;
            _save.Write();
        }

        /// <summary>Shows a world right away, with nothing growing in.</summary>
        private void Snap(World w) {
            _shown = w;
            _ground.Set(1f);
            _folk.Set(1f);
            _town.Set(1f);
            _life.Set(1f);
            _boulder.Set(1f);
            Aim(w);
            _lake.Set(_lake.Target);
            _cloud.Set(_cloud.Target);
            _dark.Set(_dark.Target);
            _heat.Set(_heat.Target);
            _ice.Set(_ice.Target);
            _river.Set(_river.Target);
            _magma1.Set(_magma1.Target);
            _magma2.Set(_magma2.Target);
            _patch = PatchColor(w.Ground);
            _era = _eraTo = Palette.EraOf(w);
            _eraTime = 1f;
            _planet.Set(1f);
            _card.Set(1f);
            _skyIsOld = true;
        }

        /// <summary>Goes to a new world, and pops in whatever wasn't there.</summary>
        private void Adopt(World w) {
            World old = _shown;
            _shown = w;
            Aim(w);

            bool popped = false;
            if (w.Ground != old.Ground) Pop(ref _ground, SiteTop(Site.Plain, 20f), PatchColor(w.Ground));
            if (w.Folk != old.Folk && w.Folk != Folk.None) Pop(ref _folk, SiteTop(Site.Plain, 50f), Palette.Cream);
            if (w.Town != old.Town && w.Town != Town.None) Pop(ref _town, SiteTop(Site.Plain, 60f), Palette.LavaHot);
            if (w.Life != old.Life && w.Life != Life.None) Pop(ref _life, SiteTop(Site.Lake, -30f), Palette.Hex(0xB9F56A));
            if (w.Boulder != old.Boulder) _boulder.Pop();
            if (popped) _sounds.Pop();

            Era to = Palette.EraOf(w);
            if (!to.Equals(_eraTo)) {
                _eraFrom = _era;
                _eraTo = to;
                _eraTime = 0f;
            }

            void Pop(ref Spring spring, Vector2 at, Color color) {
                spring.Pop();
                _particles.Burst(at, 12, 320f, 0.5f, 11f, color, 200f);
                popped = true;
            }
        }

        private void Aim(World w) {
            _lake.Target = w.Lake;
            _cloud.Target = w.Cloud == 0 ? 0f : w.Cloud == 1 ? 0.8f : 1.12f;
            _dark.Target = w.Stormy ? 1f : 0f;
            _heat.Target = w.Heat / (float)World.MaxHeat;
            _ice.Target = w.Ice ? 1f : 0f;
            _river.Target = w.River ? 1f : 0f;
            _magma1.Target = w.Magma > 0 ? 1f : 0f;
            _magma2.Target = w.Magma > 1 ? 1f : 0f;
        }

        private void UpdateMotion(float dt) {
            _lake.Update(dt, 60f, 6f);
            _cloud.Update(dt);
            _dark.Update(dt, 60f, 14f);
            _heat.Update(dt, 40f, 12f);
            _ice.Update(dt);
            _river.Update(dt, 40f, 13f);
            _magma1.Update(dt);
            _magma2.Update(dt);
            _ground.Update(dt, 180f, 13f);
            _folk.Update(dt, 200f, 12f);
            _town.Update(dt, 180f, 12f);
            _life.Update(dt);
            _boulder.Update(dt, 220f, 14f);
            _planet.Update(dt, 130f, 14f);
            _card.Update(dt, 130f, 15f);
            _squash.Update(dt, 300f, 12f);
            _asleep.Target = _announced is not null and not Ending.Civolo ? 1f : 0f;
            _asleep.Update(dt, 20f, 9f);
            if (_asleep.Moving || _planet.Moving) _skyIsOld = true;

            _patch = Color.Lerp(_patch, PatchColor(_shown.Ground), 1f - MathF.Exp(-7f * dt));
            if (_eraTime < 1f) {
                _eraTime = MathF.Min(1f, _eraTime + dt / 1.1f);
                _era = Era.Lerp(_eraFrom, _eraTo, MathHelper.SmoothStep(0f, 1f, _eraTime));
                _skyIsOld = true;
            }

            _shake *= MathF.Exp(-6f * dt);
            _flash = MathF.Max(0f, _flash - dt * 4f);
            _shrug = MathF.Max(0f, _shrug - dt * 2.5f);

            if (_grab != Grab.Spin) {
                float to = (_spinTarget - _spin) * 90f;
                _spinVelocity += (to - _spinVelocity * 15f) * dt;
                _spin += _spinVelocity * dt;
            }

            if (_shown.Moon) _orbit += dt * 0.25f;
        }

        // Smoke, sparks and leaks, for as long as whatever makes them is there.
        private void Smolder(float dt) {
            if (_act == null && _shown.Heat > 0) {
                for (int i = 0; i < Times(5f * _shown.Heat, dt); i++) {
                    Vector2 at = SiteAt(Site.Volcano, Particles.Range(-20f, 20f), 135f).Origin;
                    _particles.Add(at, Vector2.Normalize(at - _center) * 90f, 1.4f, 10f, new Color(Palette.Hex(0x4A3350), 0.5f), drag: 0.6f, grow: 12f);
                }
            }
            if (_shown.Ground == Ground.Fire) {
                for (int i = 0; i < Times(14f, dt); i++) {
                    Vector2 at = SiteAt(Site.Plain, Particles.Range(-120f, 120f), 90f).Origin;
                    _particles.Add(at, Vector2.Normalize(at - _center) * 130f, 1f, 9f, new Color(Palette.Hex(0x4A3350), 0.6f), drag: 0.6f, grow: 16f);
                }
            }
            if (_shown.Leaking) {
                for (int i = 0; i < Times(22f, dt); i++) {
                    Frame f = SiteAt(Site.Plain, -178f, Particles.Range(-12f, 4f));
                    Vector2 off = f.At(-1f, 0.25f) - f.Origin;
                    _particles.Add(f.Origin, off * Particles.Range(140f, 240f), 1.1f, 8f, i % 2 == 0 ? Palette.Water : Palette.WaterLight, 160f);
                }
            }
        }
        private static int Times(float perSecond, float dt) {
            float n = perSecond * dt;
            return (int)n + (Random.Shared.NextSingle() < n - (int)n ? 1 : 0);
        }

        private float SiteAngle(Site site) => -_quarter + _spin + (int)site * _quarter;
        /// <summary>A spot on the ground around a site. X follows the curve of the planet.</summary>
        private Frame SiteAt(Site site, float x, float y, float scale = 1f, bool flip = false) {
            float a = SiteAngle(site) + x / _radius;
            return new Frame(_center + new Vector2(MathF.Cos(a), MathF.Sin(a)) * (_radius + y), a + _quarter, scale, flip);
        }
        private Vector2 SiteTop(Site site, float y) => SiteAt(site, 0f, y).Origin;
        /// <summary>The site that's under the sky, which is what the sun and the cloud reach.</summary>
        private Site TopSite => (Site)(((int)MathF.Round(-_spinTarget / _quarter) % 4 + 4) % 4);
        private Site NearestSite(Vector2 p) {
            Vector2 d = p - _center;
            int i = (int)MathF.Round((MathF.Atan2(d.Y, d.X) + _quarter - _spin) / _quarter);
            return (Site)((i % 4 + 4) % 4);
        }

        private float SkyLine => -MathHelper.Clamp(_center.Y - 340f, 700f, 850f);
        private Vector2 CometHome => _center + new Vector2(-350f, SkyLine);
        private Vector2 SunHome => _center + new Vector2(350f, SkyLine);
        private Vector2 CloudHome => _center + new Vector2(0f, -590f);
        private Vector2 MoonHome => _center + new Vector2(385f, 520f);
        private Vector2 OrbitAt(float angle) => _center + new Vector2(MathF.Cos(angle) * 470f, MathF.Sin(angle) * 500f);

        private Vector2 CapsuleAt(Act act, out float rotation) {
            float t = MathHelper.Clamp((act.Time - 1f) / (_flightEnd - 1f), 0f, 1f);
            t = MathHelper.SmoothStep(0f, 1f, t);
            Vector2 up = new(MathF.Cos(act.Angle), MathF.Sin(act.Angle));
            Vector2 a = act.From, d = _moon.Position + new Vector2(0f, -50f);
            Vector2 b = a + up * 420f + new Vector2(260f, 0f), c = d + new Vector2(60f, -300f);
            Vector2 At(float k) {
                float n = 1f - k;
                return a * (n * n * n) + b * (3f * n * n * k) + c * (3f * n * k * k) + d * (k * k * k);
            }
            Vector2 along = At(MathF.Min(1f, t + 0.01f)) - At(MathF.Max(0f, t - 0.01f));
            rotation = MathF.Atan2(along.Y, along.X) + _quarter;
            // It turns around at the end to land on its feet.
            if (t > 0.8f) rotation = MathHelper.WrapAngle(rotation) * (1f - (t - 0.8f) / 0.2f);
            return At(t);
        }

        private void MakeBolt(Vector2 from, Vector2 to) {
            _boltPoints.Clear();
            for (int i = 0; i <= 7; i++) {
                float jag = i is 0 or 7 ? 0f : 34f;
                _boltPoints.Add(Vector2.Lerp(from, to, i / 7f) + new Vector2(Particles.Range(-jag, jag), Particles.Range(-jag, jag) * 0.4f));
            }
        }

        private static Vector2 Rotate(Vector2 v, float a) {
            float c = MathF.Cos(a), s = MathF.Sin(a);
            return new Vector2(v.X * c - v.Y * s, v.X * s + v.Y * c);
        }

        private static Color PatchColor(Ground ground) => ground switch {
            Ground.Lava => Palette.Lava,
            Ground.Soil or Ground.Fire => Palette.Soil,
            Ground.Grass or Ground.Forest => Palette.Leaf,
            Ground.Swamp => Palette.Hex(0x5E7A4B),
            Ground.Desert => Palette.Sand,
            Ground.Obsidian => Palette.Hex(0x2B1E45),
            _ => Palette.Hex(0xA88BB0),
        };

        private class Act {
            public Move Move;
            public World Hit, Next;
            public Vector2 From;
            public float Time, Angle;
            public bool HasHit, HasAged, Launched;
        }

        /// <summary>Something floating that drifts back to its place.</summary>
        private struct Drifter {
            public Vector2 Position, Velocity;

            public void Set(Vector2 position) {
                Position = position;
                Velocity = Vector2.Zero;
            }
            public void Toward(Vector2 target, float dt, float stiffness, float damping) {
                int steps = (int)MathF.Ceiling(dt * 120f);
                float h = dt / steps;
                for (int i = 0; i < steps; i++) {
                    Velocity += ((target - Position) * stiffness - Velocity * damping) * h;
                    Position += Velocity * h;
                }
            }
        }

        private const float _flightEnd = 3.6f;

        private readonly Pen _pen;
        private readonly Sprites _art;
        private readonly ShapeFont _font;
        private readonly Sounds _sounds;
        private readonly Save _save;
        private readonly Solver _solver = new();
        private readonly Particles _particles = new();
        private readonly Vector3[] _stars = new Vector3[90];
        private readonly List<Vector2> _boltPoints = [];

        private Story _story;
        private World _shown;
        private Act _act;
        private Ending? _announced;
        private bool _isNew;
        private Ending? _picked;

        private float _height;
        private Vector2 _center;
        private float _time, _calm;
        private float _shake, _flash, _shrug;
        private float _spin, _spinTarget, _spinVelocity;
        private float _orbit = MathF.PI * 1.25f;
        private Drifter _comet, _moon, _cloudAt, _rock;

        private Spring _lake, _cloud, _dark, _heat, _ice, _river, _magma1, _magma2;
        private Spring _ground, _folk, _town, _life, _boulder, _planet, _card, _asleep;
        private Spring _squash = new(1f);
        private Color _patch;
        private Era _era, _eraFrom, _eraTo;
        private float _eraTime;
        private bool _skyIsOld;
    }
}
