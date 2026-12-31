using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class Scene {
        /// <summary>A little scene for when a move meets something that was already there.</summary>
        private enum Skit {
            None,
            // Before the move lands.
            Panic, Strain, Sneeze,
            // Right after it does.
            Bonk, Crawl, Stranded, Discover, Douse, Farm, Drought, Build, Henge, Power, Blackout, Squash, XRay, Topple,
            Fry, Leap, Rainbow, Shades, Egg, Toast, Umbrella, Duck,
            // When the planet gets older. Topple and Farm can happen here too.
            Climb, Grow, School, Gasp,
        }

        private static float Length(Skit skit) => skit switch {
            Skit.None => 0f,
            Skit.Sneeze => 0.6f,
            Skit.Panic => 1.1f,
            Skit.Strain => 1.4f,
            Skit.Leap or Skit.Fry or Skit.School or Skit.Gasp or Skit.Blackout => 1.3f,
            Skit.Bonk or Skit.Douse or Skit.Drought or Skit.XRay => 1.4f,
            Skit.Farm or Skit.Toast or Skit.Umbrella or Skit.Duck or Skit.Squash or Skit.Topple or Skit.Rainbow => 1.6f,
            Skit.Shades or Skit.Egg or Skit.Henge => 1.8f,
            Skit.Grow => 2f,
            Skit.Climb or Skit.Stranded => 2.2f,
            Skit.Crawl or Skit.Power => 2.3f,
            _ => 2.6f,
        };

        private static bool Alive(Folk folk) => folk is not (Folk.None or Folk.Bones);
        private static bool Blows(in World was, in World hit, Move move) => hit.Magma < was.Magma && move.Power != Power.Comet;

        private static Skit LeadOf(in World was, in World hit, Move move) {
            if (hit.Won) return Skit.None;
            if (Blows(was, hit, move)) {
                if (was.Boulder == Boulder.Cork) return Skit.Strain;
                return Alive(was.Folk) ? Skit.Panic : Skit.None;
            }
            return move.Power == Power.Lightning && !was.Stormy ? Skit.Sneeze : Skit.None;
        }
        private static Skit FirstOf(in World was, in World hit, Move move) {
            if (hit.Won) return Skit.None;
            if (hit.Boulder == Boulder.Gone && was.Boulder != Boulder.Gone) return Skit.Bonk;
            if (Blows(was, hit, move)) return Skit.None;
            if (hit.Boulder == Boulder.Henge && was.Boulder != Boulder.Henge) return Skit.Henge;

            if (hit.Town != was.Town) {
                switch (was.Town, hit.Town) {
                    case (Town.None, Town.Camp): return Skit.Discover;
                    case (Town.Camp, Town.Village): return Skit.Farm;
                    case (Town.Village, Town.Camp): return Skit.Drought;
                    case (Town.Village, Town.City): return Skit.Build;
                    case (Town.City, Town.Bright): return Skit.Power;
                    case (Town.Bright, Town.City): return Skit.Blackout;
                }
                if (hit.Folk == Folk.Ape) return Skit.Douse;
            }
            if (hit.Folk == Folk.Bones && Alive(was.Folk)) {
                return move.Power switch {
                    Power.Lightning => Skit.XRay,
                    Power.Boulder => Skit.Squash,
                    _ => Skit.Topple,
                };
            }

            switch (move.Power) {
                case Power.Moon:
                    if (hit.Folk == was.Folk) return Skit.None;
                    return hit.Folk == Folk.Newt ? Skit.Crawl : Skit.Stranded;
                case Power.Boulder:
                    return move.Site == Site.Lake && was.Life == Life.Fish ? Skit.Leap : Skit.None;
                case Power.Sun:
                    if (was.Stormy) return Skit.Rainbow;
                    if (hit != was && was.Town != Town.Village) return Skit.None;
                    return HasFace(was, move.Site) ? Skit.Shades : Skit.Egg;
                case Power.Lightning:
                    if (was.Life != Life.None && hit.Life == Life.None) return Skit.Fry;
                    return hit == was ? Skit.Toast : Skit.None;
                case Power.Rain:
                    if (move.Site != Site.Plain) return Skit.None;
                    // On bare rock there's a puddle before it runs down to the lake.
                    if (was.Ground != Ground.Rock && hit != was with { Cloud = hit.Cloud }) return Skit.None;
                    return Alive(was.Folk) ? Skit.Umbrella : Skit.Duck;
            }
            return Skit.None;
        }
        private static Skit SecondOf(in World hit, in World next) {
            if (hit.Won) return Skit.None;
            if (hit.Town == Town.Camp && next.Town == Town.Village) return Skit.Farm;
            if (hit.Folk != next.Folk) {
                switch (next.Folk) {
                    case Folk.Ape: return Skit.Climb;
                    case Folk.Dino: return Skit.Grow;
                    case Folk.Bones: return Skit.Topple;
                }
            }
            if (hit.Life == Life.Cells && next.Life == Life.Fish) return Skit.School;
            if (hit.Life == Life.Fish && next.Life == Life.None) return Skit.Gasp;
            return Skit.None;
        }

        // While these play, they draw the thing themselves.
        private static bool HidesFolk(Skit skit) => skit is Skit.Panic or Skit.Crawl or Skit.Stranded or Skit.Discover or Skit.Douse
            or Skit.Build or Skit.Squash or Skit.XRay or Skit.Topple or Skit.Climb or Skit.Grow;
        private static bool HidesTown(Skit skit) => skit is Skit.Discover or Skit.Drought;
        private static bool StagesTown(Skit skit) => HidesTown(skit) || skit is Skit.Farm or Skit.Build or Skit.Power or Skit.Blackout;
        private static bool HidesLife(Skit skit) => skit is Skit.School or Skit.Leap or Skit.Fry;
        private static bool HidesBoulder(Skit skit) => skit is Skit.Squash or Skit.Henge;

        private void UpdateSkit() {
            (Skit skit, float time) = SkitAt(_act);
            _skitWas = skit == _skit ? _skitTime : -1f;
            _skit = skit;
            _skitTime = time;

            if (skit != Skit.None) {
                bool aged = _act.HasAged;
                _skitFolk = aged ? _act.Hit.Folk : _act.Was.Folk;
                _skitLife = aged ? _act.Hit.Life : _act.Was.Life;
                Cue();
            }

            Site? look = LookAt(skit);
            _zoom.Target = look != null && time < Length(skit) - 0.3f ? 1f : 0f;
            if (look is Site site) _focus = SiteTop(site, 60f);
        }
        private static (Skit, float) SkitAt(Act act) {
            if (act == null) return (Skit.None, 0f);
            if (act.HasAged) return act.Time < act.NextAt + Length(act.Second) ? (act.Second, act.Time - act.NextAt) : (Skit.None, 0f);
            if (act.HasHit) return act.Time < act.HitAt + Length(act.First) ? (act.First, act.Time - act.HitAt) : (Skit.None, 0f);
            return (act.Lead, act.Time);
        }
        private Site? LookAt(Skit skit) => skit switch {
            Skit.None or Skit.Strain or Skit.Sneeze or Skit.Bonk or Skit.Rainbow => null,
            Skit.Fry or Skit.School or Skit.Leap or Skit.Gasp => Site.Lake,
            Skit.Shades or Skit.Egg or Skit.Toast => _act.Move.Site,
            // The rocket shows up on the volcano, so everything has to fit at the end.
            Skit.Power when _skitTime > 1.1f => null,
            _ => Site.Plain,
        };

        /// <summary>The view, moved closer to whatever is going on.</summary>
        private Matrix Camera(Matrix view) {
            float k = _zoom.Value;
            if (MathF.Abs(k) < 0.001f) return view;
            Vector2 to = Vector2.Lerp(_focus, new Vector2(Width / 2f, _height * 0.5f), 0.35f * k);
            return Matrix.CreateTranslation(-_focus.X, -_focus.Y, 0f) * Matrix.CreateScale(1f + 0.4f * k) * Matrix.CreateTranslation(to.X, to.Y, 0f) * view;
        }

        /// <summary>Whether the skit just got to a moment.</summary>
        private bool At(float moment) => _skitWas < moment && _skitTime >= moment;
        private bool During(float from, float to) => _skitTime >= from && _skitTime < to;

        // The sounds and the particles.
        private void Cue() {
            Site site = _act.Move.Site;
            switch (_skit) {
                case Skit.Panic:
                    for (int i = 0; i < 4; i++) {
                        if (!At(i * 0.27f)) continue;
                        _sounds.Thud(-0.6f + i * 0.15f);
                        _shake = 8f + i * 3f;
                        _particles.Burst(SiteTop(Site.Volcano, 130f), 6 + i * 3, 260f, 0.7f, 12f, i < 2 ? Palette.Hex(0x4A3350) : Palette.Lava, 500f);
                    }
                    break;
                case Skit.Strain:
                    for (int i = 0; i < 5; i++) {
                        if (At(i * 0.27f)) _sounds.Thud(i * 0.22f - 0.3f);
                    }
                    _shake = 3f + _skitTime * 9f;
                    if (Random.Shared.NextSingle() < 0.5f) {
                        float side = Random.Shared.Next(2) * 2 - 1;
                        Frame f = SiteAt(Site.Volcano, 0f, 0f);
                        Vector2 at = f.At(side * 46f, 122f);
                        _particles.Add(at, (f.At(side * 146f, 150f) - at) * 3f, 0.5f, 9f, new Color(Palette.Cream, 0.8f), grow: 24f);
                    }
                    break;
                case Skit.Bonk:
                    if (At(0.45f)) {
                        _sounds.Boing(-0.3f);
                        _sounds.Thud(0.3f);
                        _shake = 14f;
                        _particles.Burst(SunHome, 16, 520f, 0.8f, 11f, Palette.LavaHot);
                    }
                    break;
                case Skit.Sneeze:
                    if (At(0f)) _sounds.Boing(0.7f);
                    break;
                case Skit.Crawl:
                case Skit.Stranded:
                    if (At(0f)) _particles.Burst(SiteTop(Site.Lake, -10f), 16, 420f, 0.7f, 10f, Palette.WaterLight, 900f);
                    if (At(0.65f)) Flop(110f);
                    if (At(0.95f)) Flop(80f);
                    if (At(1.2f)) Flop(55f);
                    if (_skit == Skit.Crawl && At(1.6f)) {
                        _sounds.Boing(0.3f);
                        Puff(55f, 20f, Palette.Hex(0xFF7F6B));
                    }
                    if (_skit == Skit.Stranded && At(1.8f)) {
                        _sounds.Pop(-0.5f);
                        Puff(-10f, 20f, Palette.Bone);
                    }
                    break;
                case Skit.Discover:
                    if (At(0f)) _sounds.Boing(0.5f);
                    if (At(0.95f)) _sounds.Pop(0.2f);
                    if (At(1.35f)) _sounds.Shine();
                    if (At(1.75f)) {
                        _sounds.Boing();
                        Puff(-12f, 45f, Palette.Hex(0x9C5B3C));
                        Puff(-12f, 45f, Palette.Cream);
                    }
                    if (At(2.1f)) {
                        _sounds.Pop();
                        Puff(0f, 30f, Palette.LavaHot);
                    }
                    if (During(1.3f, 1.75f)) Rise(26f, 130f, Palette.LavaHot);
                    break;
                case Skit.Douse:
                    if (At(0f)) _sounds.Sizzle();
                    if (During(0f, 0.7f)) Rise(Particles.Range(-20f, 20f), 20f, new Color(Palette.Cream, 0.7f), 20f);
                    if (At(0.8f)) {
                        _sounds.Boing(-0.4f);
                        Puff(16f, 40f, Palette.Hex(0x9C5B3C));
                    }
                    break;
                case Skit.Farm:
                    for (int i = 0; i < 4; i++) {
                        if (!At(0.1f + i * 0.3f)) continue;
                        _sounds.Pop(i * 0.2f - 0.2f);
                        Puff(_villageAt[i], 10f, i < 2 ? Palette.Cream : Palette.Hex(0xF6C945));
                    }
                    break;
                case Skit.Drought:
                    if (At(0f)) _sounds.Sizzle();
                    if (At(0.45f)) Fall(-112f);
                    if (At(0.65f)) Fall(104f);
                    if (At(1f)) _sounds.Pop(-0.3f);
                    break;
                case Skit.Build:
                    for (int i = 0; i < 3; i++) {
                        if (At(0.25f + i * 0.27f)) _sounds.Thud(0.4f + i * 0.1f);
                    }
                    if (At(1.1f)) {
                        _sounds.Thud(-0.4f);
                        _shake = 14f;
                        Puff(0f, 10f, Palette.Stone);
                        Puff(30f, 10f, Palette.Stone);
                    }
                    for (int i = 0; i < 4; i++) {
                        if (!At(1.25f + i * 0.2f)) continue;
                        _sounds.Pop(i * 0.2f);
                        Puff(_cityAt[i + 1], 10f, Palette.Cream);
                    }
                    break;
                case Skit.Henge:
                    for (int i = 0; i < 5; i++) {
                        if (!At(0.35f + i * 0.25f)) continue;
                        _sounds.Thud(i * 0.12f - 0.3f);
                        _shake = 7f;
                        Puff(108f, i < 3 ? 6f : 60f, Palette.Stone);
                    }
                    break;
                case Skit.Power:
                    for (int i = 0; i < 6; i++) {
                        if (!At(0.1f + i * 0.18f)) continue;
                        _sounds.Pop(i * 0.15f - 0.2f);
                        Puff(_cityAt[i], i is 0 or 5 ? 60f : 110f, Palette.LavaHot);
                    }
                    if (At(1.2f)) _sounds.Whoosh();
                    if (During(1.2f, 1.95f)) {
                        Vector2 below = SiteTop(Site.Volcano, 118f + CapsuleDrop);
                        _particles.Add(below, (SiteTop(Site.Volcano, 0f) - below) * 1.2f, 0.4f, 12f, Random.Shared.Next(2) == 0 ? Palette.LavaHot : Palette.Cream, grow: 12f);
                    }
                    if (At(1.95f)) {
                        _sounds.Thud();
                        _shake = 8f;
                    }
                    break;
                case Skit.Blackout:
                    if (At(0f)) _particles.Burst(SiteTop(Site.Plain, 190f), 24, 420f, 0.8f, 7f, Palette.LavaHot, 900f);
                    if (At(0.65f)) _sounds.Lost();
                    break;
                case Skit.Squash:
                    if (At(0f)) _sounds.Boing(-0.6f);
                    if (At(0.7f)) _sounds.Thud(0.2f);
                    if (At(1.15f)) {
                        _sounds.Pop(-0.4f);
                        Puff(-10f, 10f, Palette.Bone);
                    }
                    break;
                case Skit.XRay:
                    for (int i = 0; i < 4; i++) {
                        if (At(i * 0.2f)) _sounds.Buzz(i * 0.1f);
                    }
                    if (During(0.75f, 1f)) Rise(Particles.Range(-30f, 30f), 40f, new Color(Palette.Hex(0x4A3350), 0.7f), 14f);
                    if (At(1f)) {
                        _sounds.Pop(-0.4f);
                        Puff(-10f, 20f, Palette.Bone);
                    }
                    break;
                case Skit.Topple:
                    if (At(0f)) _sounds.Boing(-0.8f);
                    if (During(0f, 0.6f) && Random.Shared.Next(4) == 0) Rise(FolkX(_skitFolk, out _) + Particles.Range(-30f, 30f), 80f, Palette.WaterLight, -6f);
                    if (At(0.85f)) {
                        _sounds.Thud(_skitFolk == Folk.Dino ? -0.7f : 0f);
                        _shake = _skitFolk == Folk.Dino ? 18f : 6f;
                        for (int i = 0; i < 4; i++) Puff(FolkX(_skitFolk, out _) + i * 24f, 6f, Palette.Sand);
                    }
                    if (At(1.2f)) {
                        _sounds.Pop(-0.4f);
                        Puff(-10f, 20f, Palette.Bone);
                    }
                    break;
                case Skit.Fry:
                    for (int i = 0; i < 3; i++) {
                        if (At(i * 0.15f)) _sounds.Buzz(0.3f + i * 0.1f);
                    }
                    if (During(0.3f, 0.9f) && Random.Shared.Next(3) == 0) {
                        Vector2 at = SiteAt(Site.Lake, Particles.Range(-70f, 70f), 0f).Origin;
                        _particles.Add(at, Vector2.Normalize(at - _center) * 140f, 0.8f, 8f, new Color(Palette.Cream, 0.5f), grow: 14f);
                    }
                    break;
                case Skit.Gasp:
                    for (int i = 0; i < 3; i++) {
                        if (At(0.1f + i * 0.28f)) _sounds.Pop(-0.3f - i * 0.15f);
                    }
                    break;
                case Skit.Leap:
                    if (At(0f)) _particles.Burst(SiteTop(Site.Lake, 0f), 24, 620f, 0.8f, 12f, Palette.Water, 900f);
                    if (At(0.05f)) _sounds.Boing(0.4f);
                    if (At(0.95f)) {
                        _sounds.Splash();
                        _particles.Burst(SiteTop(Site.Lake, -10f), 16, 380f, 0.6f, 9f, Palette.WaterLight, 900f);
                    }
                    break;
                case Skit.Rainbow:
                    if (At(0f)) _sounds.Shine();
                    break;
                case Skit.Egg or Skit.Shades or Skit.Toast or Skit.Duck or Skit.Umbrella:
                    CueTake(site);
                    break;
                case Skit.Climb:
                    if (At(1f) || At(1.25f)) _sounds.Tick();
                    if (During(0.95f, 1.5f)) {
                        Vector2 at = SiteAt(Site.Plain, 82f + Particles.Range(-40f, 40f), 90f).Origin;
                        _particles.Add(at, new Vector2(Particles.Range(-120f, 120f), Particles.Range(-120f, 40f)), 0.7f, 8f, Random.Shared.Next(2) == 0 ? Palette.Leaf : Palette.LeafDark, 400f);
                    }
                    if (At(1.5f)) _sounds.Boing(0.1f);
                    if (At(1.8f)) {
                        _sounds.Thud(0.4f);
                        Puff(82f, 8f, Palette.Leaf);
                    }
                    break;
                case Skit.Grow:
                    for (int i = 0; i < 3; i++) {
                        if (At(0.15f + i * 0.35f)) _sounds.Pop(i * 0.3f - 0.4f);
                    }
                    if (At(1.25f)) {
                        _sounds.Roar();
                        _shake = 18f;
                        Puff(0f, 60f, Palette.Hex(0x8B5FC7));
                        Puff(0f, 60f, Palette.Cream);
                    }
                    break;
                case Skit.School:
                    if (At(0.65f)) {
                        _sounds.Boing(0.5f);
                        _particles.Burst(SiteTop(Site.Lake, -40f), 16, 300f, 0.5f, 9f, Palette.Hex(0xFF9F5A));
                    }
                    break;
            }

            void Puff(float x, float y, Color color) => _particles.Burst(SiteAt(Site.Plain, x, y).Origin, 12, 320f, 0.5f, 11f, color, 200f);
            void Rise(float x, float y, Color color, float grow = 0f) {
                Vector2 at = SiteAt(Site.Plain, x, y).Origin;
                _particles.Add(at, Vector2.Normalize(at - _center) * 150f, 0.7f, 8f, color, grow: grow);
            }
            void Flop(float x) {
                _sounds.Thud(0.6f);
                _particles.Burst(SiteAt(Site.Plain, x, 0f).Origin, 8, 260f, 0.4f, 7f, Palette.WaterLight, 900f);
            }
            void Fall(float x) {
                _sounds.Thud(0.2f);
                Puff(x, 20f, Palette.Sand);
            }
        }

        // Whatever a skit puts on the planet, on top of what's already there.
        private void DrawSkit() {
            float t = _skitTime;
            Site site = _act?.Move.Site ?? Site.Plain;
            switch (_skit) {
                case Skit.Panic: {
                    int count = _skitFolk == Folk.Human ? 3 : 1;
                    for (int i = 0; i < count; i++) {
                        float phase = _skitTime * 7f + i * 2.1f;
                        float x = (i - (count - 1) * 0.5f) * 60f + MathF.Sin(phase) * 46f;
                        float hop = MathF.Abs(MathF.Sin(t * 16f + i)) * 16f;
                        Creature(_skitFolk, x, hop, 1f, MathF.Cos(phase) < 0f, 0f, i);
                        Place(x, HeadOf(_skitFolk) + hop + 14f, 0.9f);
                        _art.Bang();
                    }
                    break;
                }
                case Skit.Crawl:
                case Skit.Stranded: {
                    bool made = _skit == Skit.Crawl;
                    if (t < (made ? 1.6f : 1.8f)) {
                        float x, y, turn;
                        if (t < 0.65f) {
                            float p = t / 0.65f;
                            (x, y, turn) = (MathHelper.Lerp(440f, 110f, p), Hop(p) * 210f + MathHelper.Lerp(-20f, 14f, p), MathHelper.Lerp(-1f, 1f, p));
                        } else if (t < 1.2f) {
                            float p = t < 0.95f ? Ramp(t, 0.65f, 0.95f) : Ramp(t, 0.95f, 1.2f);
                            (x, y, turn) = (t < 0.95f ? MathHelper.Lerp(110f, 80f, p) : MathHelper.Lerp(80f, 55f, p), 14f + Hop(p) * 44f, MathF.Sin(t * 26f) * 0.5f);
                        } else {
                            (x, y, turn) = (55f, 14f, made ? MathF.Sin(t * 40f) * 0.2f : MathF.PI * Smooth(Ramp(t, 1.25f, 1.55f)));
                        }
                        Place(x, y, 1.7f * (made ? 1f + 0.35f * Ramp(t, 1.2f, 1.6f) : 1f), true, turn);
                        _art.Fish(_time * 2f);
                    } else if (made) {
                        float to = FolkX(Folk.Newt, out bool left);
                        bool there = t > 2.15f;
                        Creature(Folk.Newt, MathHelper.Lerp(55f, to, Smooth(Ramp(t, 1.75f, 2.2f))), 0f, Back(Ramp(t, 1.6f, 1.9f)), there ? left : to < 55f);
                    } else {
                        Place(-10f, 0f, Back(Ramp(t, 1.8f, 2.1f)));
                        _art.Bones();
                    }
                    break;
                }
                case Skit.Discover: {
                    float burn = 1f - Ramp(t, 1.9f, 2.3f);
                    Place(-96f, 0f, 1f - Smooth(Ramp(t, 2.2f, 2.45f)));
                    _art.Burnt();
                    Place(-96f, 6f, burn);
                    _art.Flame(_time, 1.2f);

                    float x = t < 0.95f ? MathHelper.Lerp(16f, -52f, Smooth(Ramp(t, 0.4f, 0.9f))) : MathHelper.Lerp(-52f, -12f, Smooth(Ramp(t, 1f, 1.3f)));
                    float hop = t < 0.35f ? Hop(t / 0.35f) * 50f : During(0.4f, 0.9f) || During(1f, 1.3f) ? MathF.Abs(MathF.Sin(t * 18f)) * 9f : 0f;
                    float raise = Smooth(Ramp(t, 1.3f, 1.55f)) * 42f;
                    if (t < 1.75f) {
                        Creature(Folk.Ape, x, hop, 1f);
                        if (t < 0.4f) {
                            Place(x, 112f + hop, 0.9f);
                            _art.Bang();
                        }
                        if (t > 0.95f) {
                            Place(x + 42f, 28f + raise + hop, 1f);
                            _art.Torch(_time);
                        }
                    } else {
                        Creature(Folk.Human, MathHelper.Lerp(-12f, -58f, Smooth(Ramp(t, 2f, 2.4f))), 0f, Back(Ramp(t, 1.75f, 2f)));
                        if (t < 2.1f) {
                            float p = Ramp(t, 1.8f, 2.1f);
                            Place(MathHelper.Lerp(30f, 0f, p), 70f * (1f - p * p), 1f, false, -1.2f * p);
                            _art.Torch(_time);
                        }
                        Creature(Folk.Human, 58f, 0f, Back(Ramp(t, 2.2f, 2.5f)), true, 0f, 1);
                    }
                    Place(0f, 0f, Back(Ramp(t, 2.1f, 2.4f)));
                    _art.Campfire(_time);
                    break;
                }
                case Skit.Douse:
                    if (t < 0.8f) {
                        Place(0f, 0f, 1f - Ramp(t, 0.65f, 0.8f));
                        _art.Campfire(_time, 1f - Ramp(t, 0f, 0.5f));
                        Creature(Folk.Human, MathHelper.Lerp(-58f, 0f, Smooth(Ramp(t, 0.5f, 0.8f))), 0f, 1f);
                        Creature(Folk.Human, MathHelper.Lerp(58f, 20f, Smooth(Ramp(t, 0.5f, 0.8f))), 0f, 1f, true, 0f, 1);
                    } else {
                        Creature(Folk.Ape, 16f, 0f, Back(Ramp(t, 0.8f, 1.15f)));
                    }
                    break;
                case Skit.Drought:
                    Place(-112f, 0f, 1f - Smooth(Ramp(t, 0.35f, 0.5f)), false, -0.5f * Ramp(t, 0.1f, 0.5f));
                    _art.Hut(Palette.Red);
                    Place(104f, 0f, 1.1f * (1f - Smooth(Ramp(t, 0.55f, 0.7f))), false, 0.5f * Ramp(t, 0.3f, 0.7f));
                    _art.Hut(Palette.Hex(0xF2784B));
                    Place(-38f, 0f, 1f - Smooth(Ramp(t, 0f, 0.5f)));
                    _art.Wheat(_time, 5, Ramp(t, 0f, 0.3f));
                    Place(38f, 0f, 1f - Smooth(Ramp(t, 0.1f, 0.6f)));
                    _art.Wheat(_time + 1f, 4, Ramp(t, 0f, 0.3f));
                    Place(0f, 0f, Back(Ramp(t, 1f, 1.3f)));
                    _art.Campfire(_time);
                    break;
                case Skit.Build: {
                    float pull = Smooth(Ramp(t, 0.2f, 1.1f));
                    float away = Smooth(Ramp(t, 1.5f, 1.75f));
                    if (away >= 1f) break;
                    float x = 74f + pull * 26f;
                    if (t < 1.1f) {
                        Vector2 tip = SiteAt(Site.Plain, 0f, 0f).Move(0f, 0f, MonumentLean).At(0f, 140f);
                        _pen.F = SiteAt(Site.Plain, x, 0f);
                        _pen.Sb.FillLine(tip, _pen.F.At(-10f, 34f), 3f, Palette.Hex(0xF3D9A8));
                    }
                    Creature(Folk.Human, x, t > 1.1f ? Hop(Ramp(t, 1.15f, 1.5f)) * 30f : 0f, 1f - away, false, t < 1.1f ? 0.3f : 0f);
                    Creature(Folk.Human, x + 40f, t > 1.1f ? Hop(Ramp(t, 1.2f, 1.5f)) * 30f : 0f, 1f - away, false, t < 1.1f ? 0.3f : 0f, 1);
                    break;
                }
                case Skit.Henge:
                    Place(108f, 0f, 0.85f);
                    _art.Henge(i => 1f - Ramp(t, 0.1f + i * 0.25f, 0.35f + i * 0.25f));
                    break;
                case Skit.Squash: {
                    float roll = Smooth(Ramp(t, 0.7f, 1.15f));
                    if (t < 1.15f) {
                        Place(0f, 0f, 1f);
                        _art.Pancake(ColorOf(_skitFolk), _skitFolk == Folk.Dino ? 1.6f : 1f);
                    } else {
                        Place(-10f, 0f, Back(Ramp(t, 1.15f, 1.45f)));
                        _art.Bones();
                    }
                    // It rolls around its middle.
                    _pen.F = SiteAt(Site.Plain, 96f * roll, 6f + 42f).Move(0f, 0f, roll * MathF.Tau * 0.95f + 0.05f * MathF.Tau * roll).Move(0f, -42f);
                    _art.Rock();
                    break;
                }
                case Skit.XRay: {
                    if (t >= 1f) {
                        Place(-10f, 0f, Back(Ramp(t, 1f, 1.3f)));
                        _art.Bones();
                        break;
                    }
                    int count = _skitFolk == Folk.Human ? 2 : 1;
                    for (int i = 0; i < count; i++) {
                        float at = FolkX(_skitFolk, out bool left);
                        if (i == 1) (at, left) = (58f, true);
                        float x = at + MathF.Sin(t * 90f + i) * (t < 0.75f ? 5f : 0f);
                        bool lit = t < 0.75f && (int)(t * 12f) % 2 == 0;
                        if (t < 0.75f && !lit) {
                            Creature(_skitFolk, x, 0f, 1.05f, left, 0f, i);
                            continue;
                        }
                        _pen.BeginOutline(lit ? 5f : 0f, lit ? Palette.LavaHot : Palette.Ink);
                        Creature(_skitFolk, x, 0f, 1.05f, left, 0f, i);
                        _pen.EndOutline();
                        if (!lit) continue;
                        _pen.BeginOutline(0f, Palette.Ink);
                        Creature(_skitFolk, x, 0f, 1.05f, left, 0f, i);
                        _pen.EndOutline();
                        if (_skitFolk is Folk.Human or Folk.Ape) {
                            Place(x, 0f, _skitFolk == Folk.Ape ? 1.3f : 1f, left);
                            _art.Skeleton();
                        } else {
                            Place(x, _skitFolk == Folk.Dino ? 40f : 0f, _skitFolk == Folk.Dino ? 1.1f : 0.65f, left);
                            _art.Bones();
                        }
                    }
                    break;
                }
                case Skit.Topple: {
                    if (t < 1.2f) {
                        float x = FolkX(_skitFolk, out bool left);
                        float fall = Ramp(t, 0.6f, 0.85f);
                        Creature(_skitFolk, x, 0f, 1f - Ramp(t, 1.05f, 1.2f), left, fall > 0f ? 1.45f * fall * fall : MathF.Sin(t * 11f) * 0.14f * t / 0.6f);
                    } else {
                        Place(-10f, 0f, Back(Ramp(t, 1.2f, 1.5f)));
                        _art.Bones();
                    }
                    break;
                }
                case Skit.Leap:
                    for (int i = 0; i < 3; i++) {
                        float p = Ramp(t, i * 0.06f, 0.85f + i * 0.06f);
                        if (p is <= 0f or >= 1f) continue;
                        float way = i - 1;
                        _pen.F = SiteAt(Site.Lake, way * 90f * (p * 1.4f - 0.4f), Hop(p) * (190f + i % 2 * 70f) - 30f).Move(0f, 0f, MathHelper.Lerp(-1.3f, 1.3f, p), 1.5f, way < 0f);
                        _art.Fish(_time * 3f + i);
                    }
                    break;
                case Skit.Gasp:
                    for (int i = 0; i < 3; i++) {
                        float p = (t * 3.2f + i * 0.33f) % 1f;
                        bool done = t > 0.75f + i * 0.12f;
                        _pen.F = SiteAt(Site.Lake, (i - 1) * 46f, (i == 1 ? -92f : -84f) + (done ? 0f : Hop(p) * 46f)).Move(0f, 0f, done ? MathF.PI : MathF.Sin(t * 22f + i) * 0.7f, 1.3f * (1f - Ramp(t, 1.1f, 1.3f)), i == 1);
                        _art.Fish(done ? 0f : _time * 3f);
                    }
                    break;
                case Skit.Egg or Skit.Shades or Skit.Toast or Skit.Duck or Skit.Umbrella:
                    DrawTake(site);
                    break;
                case Skit.Climb: {
                    float from = FolkX(Folk.Newt, out _);
                    if (t < 0.5f) {
                        Creature(Folk.Newt, MathHelper.Lerp(from, 62f, Smooth(Ramp(t, 0f, 0.5f))), 0f, 1f, from > 62f);
                    } else if (t < 1.05f) {
                        float p = Ramp(t, 0.5f, 1f);
                        Creature(Folk.Newt, 66f, 20f + p * 70f, 1f - Ramp(t, 0.85f, 1.05f), false, -_quarter * Ramp(t, 0.5f, 0.62f));
                    } else if (t >= 1.5f) {
                        float p = Ramp(t, 1.5f, 1.8f);
                        Creature(Folk.Ape, MathHelper.Lerp(82f, 16f, Smooth(Ramp(t, 1.85f, 2.2f))), t < 1.8f ? 90f * (1f - p * p) : Hop(Ramp(t, 1.8f, 1.95f)) * 14f, MathF.Min(1f, 0.5f + p));
                    }
                    break;
                }
                case Skit.Grow: {
                    if (t < 1.25f) {
                        float size = 1f;
                        for (int i = 0; i < 3; i++) size += 0.55f * Back(Ramp(t, 0.15f + i * 0.35f, 0.4f + i * 0.35f));
                        float x = FolkX(Folk.Newt, out bool left);
                        Creature(Folk.Newt, x * (1f - Ramp(t, 0f, 0.6f)), Hop(t * 2.86f % 1f) * 12f, size, left);
                    } else {
                        float x = FolkX(Folk.Dino, out bool left);
                        float roar = Hop(Ramp(t, 1.3f, 1.9f));
                        Creature(Folk.Dino, x * Smooth(Ramp(t, 1.5f, 1.95f)), 0f, Back(Ramp(t, 1.25f, 1.55f)) * (1f + 0.12f * roar), left, -0.14f * roar);
                    }
                    break;
                }
            }
        }

        // What a skit does up in the sky.
        private void DrawRainbow() {
            if (_skit != Skit.Rainbow) return;
            float grow = Smooth(Ramp(_skitTime, 0f, 0.6f));
            float fade = 1f - Smooth(Ramp(_skitTime, 1.2f, 1.6f));
            if (grow <= 0.01f) return;
            for (int i = 0; i < _rainbow.Length; i++) {
                _pen.Sb.FillArc(_center, -2.75f, -2.75f + 2.36f * grow, 500f - i * 17f, 8.5f, new Color(_rainbow[i], 0.85f * fade));
            }
        }
        private void DrawFlyingRock() {
            if (_skit != Skit.Bonk) return;
            float t = _skitTime;
            Vector2 mouth = SiteTop(Site.Volcano, 130f);
            Vector2 at;
            if (t < 0.45f) {
                float p = t / 0.45f;
                at = Vector2.Lerp(mouth, SunHome + new Vector2(-50f, 40f), p) - new Vector2(0f, Hop(p) * 90f);
            } else {
                float p = Ramp(t, 0.45f, 1.2f);
                at = SunHome + new Vector2(-50f - 420f * p, 40f - 900f * p + 300f * p * p);
            }
            _pen.F = new Frame(at, t * 11f).Move(0f, -44f);
            _art.Rock();
        }

        private bool SunIsHurt => _shown.Boulder == Boulder.Gone && !(_skit == Skit.Bonk && _skitTime < 0.45f);
        /// <summary>How high above its landing spot the rocket is.</summary>
        private float CapsuleDrop => _skit == Skit.Power ? 700f * (1f - MathF.Sin(Ramp(_skitTime, 1.2f, 1.95f) * _quarter)) : 0f;
        private float MonumentLean => _skit == Skit.Build ? -1.45f * (1f - Smooth(Ramp(_skitTime, 0.2f, 1.1f))) : 0f;

        /// <summary>How grown each part of a town is. They pop up one after the other.</summary>
        private float TownRise(int i) => _skit switch {
            Skit.Farm => Back(Ramp(_skitTime, 0.1f + i * 0.3f, 0.45f + i * 0.3f)),
            Skit.Build when i is > 0 and < 5 => Back(Ramp(_skitTime, 1.05f + i * 0.2f, 1.4f + i * 0.2f)),
            _ => _town.Value,
        };
        private float TownLights(int i) => _skit switch {
            Skit.Power => Ramp(_skitTime, 0.1f + i * 0.18f, 0.2f + i * 0.18f),
            Skit.Blackout => _skitTime < 0.65f && MathF.Sin(_skitTime * 45f + i) > -0.2f ? 1f : 0f,
            _ => _shown.Town == Town.Bright ? 1f : 0f,
        };
        private float TownTall(int i) => 1f + 0.25f * _skit switch {
            Skit.Power => Back(Ramp(_skitTime, 0.1f + i * 0.18f, 0.45f + i * 0.18f)),
            Skit.Blackout => 1f - Smooth(Ramp(_skitTime, 0.65f, 0.95f)),
            _ => _shown.Town == Town.Bright ? 1f : 0f,
        };

        private void Place(float x, float y, float scale, bool flip = false, float turn = 0f) =>
            _pen.F = SiteAt(Site.Plain, x, y).Move(0f, 0f, turn, MathF.Max(0.001f, scale), flip);
        private void Creature(Folk folk, float x, float y, float scale, bool flip = false, float turn = 0f, int who = 0) {
            if (scale <= 0.01f) return;
            Place(x, y, scale * (folk == Folk.Newt ? 1.1f : 1f), flip, turn);
            switch (folk) {
                case Folk.Newt: _art.Newt(_time); break;
                case Folk.Dino: _art.Dino(_time); break;
                case Folk.Ape: _art.Ape(_time); break;
                case Folk.Human: _art.Person(_time + who * 0.5f, _shirts[who]); break;
                case Folk.Bones: _art.Bones(); break;
            }
        }
        /// <summary>Where someone is on the plain when nothing else is going on.</summary>
        private float FolkX(Folk folk, out bool left) {
            left = folk switch {
                Folk.Newt => MathF.Cos(_time * 0.6f) < 0f,
                Folk.Dino => MathF.Cos(_time * 0.4f) < 0f,
                _ => false,
            };
            return folk switch {
                Folk.Newt => MathF.Sin(_time * 0.6f) * 60f,
                Folk.Dino => MathF.Sin(_time * 0.4f) * 40f,
                Folk.Ape => 16f,
                Folk.Bones => -10f,
                _ => _shown.Town == Town.Village ? -70f : -58f,
            };
        }
        private static float HeadOf(Folk folk) => folk switch {
            Folk.Newt => 55f,
            Folk.Dino => 172f,
            Folk.Ape => 105f,
            _ => 82f,
        };
        private static Color ColorOf(Folk folk) => folk switch {
            Folk.Newt => Palette.Hex(0xFF7F6B),
            Folk.Dino => Palette.Hex(0x8B5FC7),
            _ => Palette.Hex(0x9C5B3C),
        };

        private static bool HasFace(in World w, Site site) => site switch {
            Site.Volcano => true,
            Site.Hill => w.Boulder == Boulder.Hill,
            Site.Plain => w.Folk != Folk.None,
            _ => false,
        };
        /// <summary>Goes to the eyes of whatever is at a site.</summary>
        private void FaceOf(Site site, float above, float scale) {
            if (site == Site.Volcano) {
                _pen.F = SiteAt(site, 0f, 74f + above, 1.6f * scale);
            } else if (site == Site.Hill) {
                _pen.F = SiteAt(site, 0f, 112f + above, 1.2f * scale);
            } else if (_shown.Town >= Town.City) {
                _pen.F = SiteAt(site, 2f, 112f + above, 1.2f * scale);
            } else {
                float x = FolkX(_shown.Folk, out bool left);
                var (dx, y, size) = _shown.Folk switch {
                    Folk.Newt => (36f, 35f, 0.7f),
                    Folk.Dino => (62f, 150f, 1.1f),
                    Folk.Ape => (5f, 76f, 0.9f),
                    Folk.Bones => (46f, 38f, 0.8f),
                    _ => (4f, 54f, 0.7f),
                };
                _pen.F = SiteAt(site, x, 0f, 1f, left).Move(dx, y + above, 0f, size * scale);
            }
        }
        private float GroundOf(Site site) => site switch {
            Site.Hill => 72f,
            Site.Lake when _shown.Lake == 0 => -106f,
            Site.Plain when _shown.Ground == Ground.Crater => -62f,
            _ => 0f,
        };

        private static readonly float[] _villageAt = [-112f, 104f, -38f, 38f];
        private static readonly float[] _cityAt = [-138f, -88f, -42f, 48f, 94f, 142f];
        private static readonly float[] _roofs = [84f, 108f, 76f, 92f, 128f, 84f];
        private static readonly Color[] _shirts = [Palette.Hex(0x3FA7B5), Palette.Hex(0xE8413C), Palette.Hex(0xF6C945)];
        private static readonly Color[] _rainbow = [Palette.Red, Palette.Lava, Palette.LavaHot, Palette.Leaf, Palette.Water, Palette.Hex(0x8B5FC7)];

        private Skit _skit;
        private float _skitTime, _skitWas;
        private Folk _skitFolk;
        private Life _skitLife;
        private Spring _zoom;
        private Vector2 _focus;
    }
}
