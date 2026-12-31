using System;
using System.Linq;
using Apos.Shapes;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>
    /// What goes on inside the planet. It keeps going between the moves, and whatever was dug stays there for the
    /// rest of the run. The rules don't know about any of it.
    /// </summary>
    public partial class Scene {
        private enum Flood { None, Water, Lava }

        /// <summary>
        /// A straight piece of tunnel. It either goes around the planet or up and down. Angles are clockwise from the
        /// middle of the plain and radiuses are from the center of the planet.
        /// </summary>
        private readonly record struct Leg(float A1, float R1, float A2, float R2) {
            public bool Shaft => A1 == A2;
            public float Length => Shaft ? MathF.Abs(R2 - R1) : MathF.Abs(A2 - A1) * R1;
        }

        private class Tunnel {
            /// <param name="start">How far its first leg is from the surface.</param>
            /// <param name="half">Half of how wide it is.</param>
            /// <param name="path">An angle and a radius for each corner.</param>
            public Tunnel(float start, float half, params (float A, float R)[] path) {
                Start = start;
                Half = half;
                Legs = [.. path.Zip(path.Skip(1), (p, q) => new Leg(p.A, p.R, q.A, q.R))];
                Length = Legs.Sum(l => l.Length);
                End = path[^1];
            }

            public readonly float Start, Half, Length;
            public readonly Leg[] Legs;
            public readonly (float A, float R) End;

            public bool Wanted;
            public float Dug;
            /// <summary>For how long it's been finished.</summary>
            public float Age;
            public bool Done => Dug >= Length;

            public (float A, float R) At(float d) {
                foreach (Leg leg in Legs) {
                    if (d <= leg.Length) {
                        float t = MathF.Max(0f, d) / leg.Length;
                        return (MathHelper.Lerp(leg.A1, leg.A2, t), MathHelper.Lerp(leg.R1, leg.R2, t));
                    }
                    d -= leg.Length;
                }
                return End;
            }
        }

        private void ResetBurrows() {
            // The people come in through a shaft, and everything else starts somewhere along the first level.
            const float shaft = _radius - _level;
            _tunnels = [
                new Tunnel(0f, 21f, (_mouth, _radius), (_mouth, _level), (-0.12f, _level)),
                new Tunnel(shaft, 21f, (_mouth, _level), (1f, _level)),
                new Tunnel(shaft, 21f, (_mouth, _level), (_mouth, 140f), (2.85f, 140f), (2.85f, 222f)),
                new Tunnel(shaft + (_mouth + 0.12f) * _level, 21f, (-0.12f, _level), (-1.2f, _level)),
            ];

            var path = new (float, float)[20];
            path[0] = (_wormHole, _radius);
            for (int i = 1; i < path.Length; i++) path[i] = (_wormHole - i / 2 * 0.095f, (i + 1) / 2 % 2 == 1 ? 258f : 284f);
            _wormTrail = new Tunnel(0f, 7f, path);

            _roots = 0f;
            _flood = Flood.None;
            _flooded = 0f;
            _cooled = 0f;
        }

        /// <summary>Someone new moved in, or something bad came down the hole.</summary>
        /// <param name="now">Whether to skip to when they're done.</param>
        private void Burrow(in World old, in World w, bool now) {
            for (int i = 0; i < _tunnels.Length; i++) _tunnels[i].Wanted |= (int)w.Town > i;
            _wormTrail.Wanted |= w.Ground is Ground.Soil or Ground.Grass;

            bool hasHoles = _tunnels[0].Dug > 0f || _wormTrail.Dug > 0f;
            if (w.Ground == Ground.Lava && hasHoles) {
                if (_flood != Flood.Lava) _flooded = 0f;
                _flood = Flood.Lava;
                _cooled = 0f;
            } else if (old.Town == Town.Camp && w.Folk == Folk.Ape) {
                _flood = Flood.Water;
                _flooded = 0f;
            } else if (w.Town != Town.None) {
                _flood = Flood.None;
            }

            if (!now) return;
            foreach (Tunnel t in _tunnels.Append(_wormTrail)) {
                if (!t.Wanted) continue;
                t.Dug = t.Length;
                t.Age = 10f;
            }
            _roots = HasTrees(w) ? 1f : 0f;
            _flooded = 2000f;
            _cooled = w.Ground == Ground.Lava ? 0f : 1f;
        }
        private static bool HasTrees(in World w) => w.Ground is Ground.Forest or Ground.Swamp;
        // Nobody starts to dig before they're done with whatever is going on.
        private bool IsHome => _shown.Town != Town.None && _flood == Flood.None && _skit is not (Skit.Discover or Skit.Panic);

        private void UpdateBurrows(float dt) {
            _roots = HasTrees(_shown) ? MathF.Min(1f, _roots + dt / 9f) : MathF.Max(0f, _roots - dt / 1.5f);
            if (_flood != Flood.None) _flooded += dt * 170f;
            if (_flood == Flood.Lava && _shown.Ground != Ground.Lava) _cooled = MathF.Min(1f, _cooled + dt / 3f);

            for (int i = 0; i < _tunnels.Length; i++) {
                Tunnel t = _tunnels[i];
                if (!IsHome || !t.Wanted || i > 0 && !_tunnels[0].Done) continue;
                // They hurry when the town is ahead of them.
                Dig(t, (int)_shown.Town > i + 1 ? 60f : 32f, Palette.StoneDark);
            }
            if (_wormTrail.Wanted && _flood != Flood.Lava) Dig(_wormTrail, 24f, Palette.Soil);

            void Dig(Tunnel t, float speed, Color dirt) {
                if (t.Done) {
                    t.Age += dt;
                    return;
                }
                t.Dug = MathF.Min(t.Length, t.Dug + speed * dt);
                if (t.Done && t != _wormTrail) _sounds.Pop(-0.3f);
                for (int i = 0; i < Times(speed * 0.25f, dt); i++) {
                    Vector2 at = InsideAt(t.At(t.Dug)).Origin;
                    _particles.Add(at, new Vector2(Particles.Range(-70f, 70f), Particles.Range(-70f, 70f)), 0.4f, t.Half * 0.28f, dirt, 260f);
                }
            }
        }

        private Frame InsideAt((float A, float R) at, float above = 0f, float scale = 1f, bool flip = false) =>
            SiteAt(Site.Plain, at.A * _radius, at.R - _radius + above, scale, flip);

        private void DrawBurrows(in Era era) {
            DrawRoots();
            Color rim = Color.Lerp(era.Mantle, Palette.Ink, 0.35f);
            Color hole = HoleColor(era);

            // The rims go first, so there's no line where two tunnels meet.
            Trail(_wormTrail, _wormTrail.Dug, _wormTrail.Half + 3f, rim);
            Trail(_wormTrail, _wormTrail.Dug, _wormTrail.Half, hole);
            foreach (Tunnel t in _tunnels) {
                Trail(t, t.Dug, t.Half + 4f, rim);
                Room(t, 4f, rim);
            }
            foreach (Tunnel t in _tunnels) {
                Trail(t, t.Dug, t.Half, hole);
                Room(t, 0f, hole);
            }

            if (_flood == Flood.Lava) Fill(_wormTrail);
            foreach (Tunnel t in _tunnels) Ladders(t);
            if (_tunnels[2].Dug > 0f) Rails(_tunnels[2]);
            for (int i = 0; i < _tunnels.Length; i++) DrawRoom(i);
            if (_flood != Flood.None) {
                foreach (Tunnel t in _tunnels) {
                    Fill(t);
                    if (_flooded > t.Start + t.Length) Room(t, -3f, FloodColor);
                }
            }

            if (_wormTrail.Dug > 0f && _flood != Flood.Lava) DrawWorm();
            if (!IsHome) return;
            for (int i = 0; i < _tunnels.Length; i++) {
                if (_shown.Town == Town.Bright) Lamps(_tunnels[i]);
                DrawCrew(i);
            }

            void Fill(Tunnel t) => Trail(t, MathF.Min(t.Dug, _flooded - t.Start), t.Half - 3f, FloodColor);
        }
        private static Color HoleColor(in Era era) => Color.Lerp(era.Deep, Palette.Ink, 0.5f);
        private Color FloodColor => _flood == Flood.Water
            ? Palette.Water
            : Color.Lerp(Color.Lerp(Palette.Lava, Palette.LavaHot, 0.25f + 0.25f * MathF.Sin(_time * 3f)), Palette.Hex(0x3B2A5E), _cooled);

        /// <summary>The way in. It goes over the grass.</summary>
        private void DrawMouths() {
            Color hole = HoleColor(_era);
            if (_wormTrail.Dug > 12f) Mouth(_wormHole, _wormTrail.Half);
            if (_tunnels[0].Dug > 12f) Mouth(_mouth, 16f);

            void Mouth(float a, float half) {
                bool full = _flood == Flood.Lava || _flood == Flood.Water && half > 10f;
                _pen.Sb.FillLine(InsideAt((a, 272f)).Origin, InsideAt((a, _radius - half * 0.6f)).Origin, half, full ? FloodColor : hole);
            }
        }

        // Draws a tunnel up to some distance.
        private void Trail(Tunnel t, float to, float half, Color color) {
            foreach (Leg leg in t.Legs) {
                if (to <= 0f) return;
                float k = MathF.Min(1f, to / leg.Length);
                to -= leg.Length;
                if (leg.Shaft) {
                    _pen.Sb.FillLine(InsideAt((leg.A1, leg.R1)).Origin, InsideAt((leg.A1, MathHelper.Lerp(leg.R1, leg.R2, k))).Origin, half, color);
                } else {
                    float from = SiteAngle(Site.Plain) + leg.A1;
                    float now = SiteAngle(Site.Plain) + MathHelper.Lerp(leg.A1, leg.A2, k);
                    _pen.Sb.FillArc(_center, MathF.Min(from, now), MathF.Max(from, now), leg.R1, half, color);
                }
            }
        }
        private void Room(Tunnel t, float grow, Color color) {
            float size = Back(Ramp(t.Age, 0f, 0.5f));
            if (size <= 0.01f) return;
            _pen.F = InsideAt(t.End, 6f, size * _roomSize);
            _pen.Oval(0, 0, 46 + grow, 27 + grow, color);
        }
        private void Ladders(Tunnel t) {
            float left = t.Dug;
            foreach (Leg leg in t.Legs) {
                if (leg.Shaft) {
                    float way = MathF.Sign(leg.R2 - leg.R1);
                    for (float d = 8f; d < MathF.Min(left, leg.Length); d += 13f) {
                        _pen.F = InsideAt((leg.A1, leg.R1 + way * d));
                        _pen.Line(-11, 0, 11, 0, 2f, Palette.Wood);
                    }
                }
                left -= leg.Length;
            }
        }
        private void Rails(Tunnel t) {
            Leg leg = t.Legs[1];
            float k = MathHelper.Clamp((t.Dug - t.Legs[0].Length) / leg.Length, 0f, 1f);
            if (k <= 0f) return;
            float from = SiteAngle(Site.Plain) + leg.A1;
            _pen.Sb.FillArc(_center, from, from + (leg.A2 - leg.A1) * k, leg.R1 - _floor, 1.6f, Palette.Stone);
        }
        private void Lamps(Tunnel t) {
            for (float d = 34f; d < t.Dug; d += 62f) {
                _pen.F = InsideAt(t.At(d), 14f);
                _pen.Circle(0, 0, 15, new Color(Palette.LavaHot, 0.16f));
                _pen.Circle(0, 0, 3, Palette.LavaHot);
            }
        }

        private void DrawRoots() {
            if (_roots <= 0f) return;
            float grow = Smooth(_roots);
            for (int i = 0; i < 4; i++) {
                float x = i switch { 0 => -128f, 1 => -72f, 2 => 82f, _ => 134f };
                float deep = (i % 2 == 0 ? 62f : 84f) * grow;
                _pen.F = SiteAt(Site.Plain, x, -10f);
                _pen.Line(0, 0, 3, -deep, 4f * grow, Palette.Wood);
                for (int j = 0; j < 3; j++) {
                    float at = 16f + j * 20f;
                    if (deep < at) break;
                    float side = (i + j) % 2 == 0 ? 1f : -1f;
                    float reach = MathF.Min(26f, deep - at);
                    _pen.Line(1, -at, side * reach, -at - reach * 0.7f, 2.6f, Palette.Wood);
                }
            }
        }

        private void DrawWorm() {
            float head = _wormTrail.Dug;
            float way = 1f;
            if (_wormTrail.Done) (head, way) = Stroll(_wormTrail.Length, 26f, _wormTrail.Age);
            for (int i = 6; i >= 0; i--) {
                float d = head - way * i * 7f;
                if (d < 0f || d > _wormTrail.Length) continue;
                _pen.F = InsideAt(_wormTrail.At(d));
                _pen.Circle(0, 0, 6f + MathF.Sin(_time * 7f - i) * 0.8f, i == 2 ? Palette.Hex(0xF7B2B7) : Palette.Hex(0xE88B94));
            }
            _pen.Eye(0, 1, 2.4f);
        }

        /// <summary>Goes back and forth forever, starting from the far end, with a stop on each side.</summary>
        private static (float At, float Way) Stroll(float length, float speed, float time) {
            const float rest = 1.4f;
            float walk = length / speed;
            float t = time % (2f * (walk + rest));
            if (t < rest) return (length, 1f);
            if (t < rest + walk) return (length - (t - rest) * speed, -1f);
            if (t < 2f * rest + walk) return (0f, -1f);
            return ((t - 2f * rest - walk) * speed, 1f);
        }

        // The ones who dig, then the ones who go back and forth.
        private void DrawCrew(int i) {
            Tunnel t = _tunnels[i];
            if (t.Dug <= 0f) return;
            Color shirt = i == 3 ? Palette.Cream : _shirts[i % _shirts.Length];
            if (!t.Done) {
                bool flip = t.At(t.Dug).A < t.At(t.Dug - 5f).A;
                _pen.F = InsideAt(t.At(t.Dug), -_floor, _crewSize, flip);
                _art.Person(_time, shirt);
                _art.Pick(_time);
                return;
            }

            float length = t.Start + t.Length;
            float speed = i == 2 ? 85f : 48f;
            float half = length / speed + 1.4f;
            for (int j = 0; j < 2; j++) {
                var (d, way) = Stroll(length, speed, t.Age + j * half);
                (float A, float R) at = d >= t.Start ? t.At(d - t.Start) : _tunnels[0].At(d);
                // Whoever is at the top went outside for a bit.
                if (at.R > _radius - 12f) continue;
                bool flip = i is 0 or 3 ? way > 0f : way < 0f;
                _pen.F = InsideAt(at, -_floor, _crewSize, flip);
                bool rides = i == 2 && at.R < 141f;
                Frame f = _pen.F;
                if (rides) _pen.F = f.Move(0f, 14f);
                _art.Person(_time + j * 0.4f, shirt);
                if (i == 3) _art.Helmet();
                _pen.F = f;
                if (rides) _art.Cart(way < 0f, d);
                else if (way < 0f && i == 1) _art.Bucket();
                else if (way < 0f && i == 2) _art.Gem(28f, 16f, 1f, 0);
            }
        }

        private void DrawRoom(int i) {
            Tunnel t = _tunnels[i];
            float size = Back(Ramp(t.Age, 0f, 0.5f));
            if (size <= 0.01f) return;
            Frame room = InsideAt(t.End, 6f, size * _roomSize);
            _pen.F = room;
            bool cheers = IsHome && Leaving;
            switch (i) {
                case 0:
                    // They paint what they remember, one thing at a time.
                    _art.Painting(t.Age / 1.6f);
                    break;
                case 1:
                    // A pipe from the lake, and a tub under it.
                    _pen.Sb.FillLine(InsideAt((1.02f, _level + 24f)).Origin, InsideAt((1.24f, _level + 24f)).Origin, 3.5f, Palette.Stone);
                    _pen.Box(6, -14, 40, 12, Palette.Wood, 3);
                    if (_shown.Lake == 0) break;
                    _pen.Oval(6, -9, 17, 3.5f, Palette.Water);
                    float drop = _time * 0.9f % 1f;
                    _pen.Circle(8, 18 - 26 * drop * drop, 3, Palette.WaterLight);
                    break;
                case 2:
                    for (int j = 0; j < 5; j++) {
                        _pen.F = room;
                        _art.Gem(-28f + j * 14f, -16f + MathF.Abs(j - 2) * 3f, (0.8f + j % 2 * 0.5f) * Back(Ramp(t.Age, 0.4f + j * 0.7f, 0.8f + j * 0.7f)), j);
                    }
                    float shine = (_time * 0.7f + 0.3f) % 1f;
                    float r = 7f * MathF.Sin(shine * MathF.PI);
                    int spot = (int)(_time * 0.7f + 0.3f) % 3;
                    _pen.F = room;
                    _pen.Line(-14 + spot * 14 - r, 2, -14 + spot * 14 + r, 2, 1.2f, Palette.Cream);
                    _pen.Line(-14 + spot * 14, 2 - r, -14 + spot * 14, 2 + r, 1.2f, Palette.Cream);
                    break;
                case 3:
                    _art.Console(_time * (cheers ? 5f : 1f), IsHome && _shown.Town == Town.Bright);
                    if (!IsHome) break;
                    _pen.F = room.Move(18f, -20f + (cheers ? MathF.Abs(MathF.Sin(_time * 9f)) * 10f : 0f), 0f, _crewSize / _roomSize, true);
                    _art.Person(_time, Palette.Red);
                    _art.Helmet();
                    break;
            }
        }

        private const float _mouth = 0.24f;
        private const float _wormHole = -0.42f;
        private const float _level = 222f;
        private const float _crewSize = 0.52f;
        private const float _roomSize = 1.18f;
        /// <summary>How far below the middle of a tunnel people walk.</summary>
        private const float _floor = 18f;

        // In the order the town gets to them: the cave, the well, the mine and the control room.
        private Tunnel[] _tunnels;
        private Tunnel _wormTrail;
        private float _roots;
        private Flood _flood;
        private float _flooded, _cooled;
    }
}
