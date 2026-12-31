using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    // The skits for moves that don't change anything. They come up a lot, so each one has a few takes.
    public partial class Scene {
        private static int Takes(Skit skit) => skit switch {
            Skit.Egg => 5,
            Skit.Shades or Skit.Toast or Skit.Duck or Skit.Umbrella => 3,
            _ => 1,
        };
        /// <summary>They go in order, so the same one never plays twice in a row.</summary>
        private int NextTake(Skit skit) => _takes[(int)skit]++ % Takes(skit);

        private void CueTake(Site site) {
            float ground = GroundOf(site);
            switch (_skit, _act.Take) {
                case (Skit.Egg, 0):
                    if (At(0.4f)) {
                        _sounds.Pop(0.5f);
                        _sounds.Sizzle();
                        Burst(0f, 0f, 8, Palette.Cream);
                    }
                    if (During(0.5f, 1.4f)) Steam(40f, 14f);
                    break;
                case (Skit.Egg, 1):
                    if (At(0.4f)) _sounds.Thud(0.7f);
                    if (At(0.55f) || At(0.72f)) _sounds.Tick();
                    if (At(0.9f)) {
                        _sounds.Pop(0.6f);
                        Burst(0f, 24f, 10, Palette.Cream);
                    }
                    if (At(1.2f) || At(1.45f)) _sounds.Boing(0.9f);
                    break;
                case (Skit.Egg, 2):
                    for (int i = 0; i < _kernels.Length; i++) {
                        if (At(0.35f + i * 0.13f)) _sounds.Pop(0.2f + i * 0.1f);
                    }
                    break;
                case (Skit.Egg, 3):
                    if (At(0.4f)) {
                        _sounds.Splash();
                        Burst(0f, 6f, 10, _strawberry);
                    }
                    if (At(1.3f)) _sounds.Boing(-0.6f);
                    break;
                case (Skit.Egg, 4):
                    if (At(0f)) _sounds.Boing(0.2f);
                    if (At(0.5f)) {
                        _sounds.Shine();
                        Burst(0f, 90f, 10, Palette.LavaHot);
                    }
                    break;

                case (Skit.Shades, 1):
                    if (At(0.4f)) _sounds.Thud(0.8f);
                    break;
                case (Skit.Shades, _):
                    if (At(0.4f)) _sounds.Pop(0.4f);
                    if (At(0.6f)) _sounds.Shine();
                    break;

                case (Skit.Toast, 0):
                    if (At(0.1f)) _sounds.Boing(0.2f);
                    if (At(0.95f)) _sounds.Thud(0.7f);
                    break;
                case (Skit.Toast, 1):
                    if (At(0f)) _sounds.Pop(0.3f);
                    if (At(0.3f) || At(0.55f)) _sounds.Buzz(0.4f);
                    if (At(1.05f)) {
                        _sounds.Pop(0.8f);
                        Burst(0f, Top + 60f, 16, Palette.LavaHot);
                        Burst(0f, Top + 60f, 10, Palette.Cream);
                    }
                    break;
                case (Skit.Toast, 2):
                    if (At(0f)) _sounds.Thud(0.5f);
                    if (At(0.25f)) _sounds.Buzz(0.7f);
                    if (At(0.5f) || At(0.75f)) _sounds.Tick();
                    if (At(1.05f)) _sounds.Buzz(-0.5f);
                    break;

                case (Skit.Duck, 0):
                    if (At(0.35f) || At(0.55f) || At(1.05f)) _sounds.Quack();
                    break;
                case (Skit.Duck, 1):
                    for (int i = 0; i < 3; i++) {
                        if (At(0.3f + i * 0.35f)) _sounds.Boing(0.5f - i * 0.1f);
                        if (At(0.6f + i * 0.35f)) Burst((i - 1) * 40f, 6f, 6, Palette.WaterLight);
                    }
                    break;
                case (Skit.Duck, 2):
                    if (At(0f)) _sounds.Pop(0.1f);
                    if (At(0.9f)) _sounds.Splash();
                    break;

                case (Skit.Umbrella, 2):
                    if (At(0f)) _sounds.Boing(0.4f);
                    if (During(0.2f, 1.3f) && Random.Shared.Next(3) == 0) {
                        FaceOf(Site.Plain, 0f, 1f);
                        Vector2 at = _pen.F.At(Particles.Range(-34f, 34f), Particles.Range(-20f, 30f));
                        _particles.Add(at, Vector2.Normalize(at - _center) * Particles.Range(40f, 120f), 0.9f, Particles.Range(4f, 10f), new Color(Palette.WaterLight, 0.75f));
                    }
                    break;
                case (Skit.Umbrella, _):
                    if (At(0f)) _sounds.Pop(-0.2f);
                    break;
            }

            void Burst(float x, float y, int count, Color color) => _particles.Burst(SiteAt(site, x, ground + y).Origin, count, 260f, 0.5f, 7f, color, 900f);
            void Steam(float wide, float y) {
                if (Random.Shared.Next(4) != 0) return;
                Vector2 at = SiteAt(site, Particles.Range(-wide, wide), ground + y).Origin;
                _particles.Add(at, Vector2.Normalize(at - _center) * 110f, 0.7f, 7f, new Color(Palette.Cream, 0.6f), grow: 12f);
            }
        }

        private void DrawTake(Site site) {
            float t = _skitTime;
            float ground = GroundOf(site);
            float leave = 1f - Smooth(Ramp(t, Length(_skit) - 0.2f, Length(_skit)));
            switch (_skit, _act.Take) {
                case (Skit.Egg, 0):
                    if (t < 0.4f) {
                        Drop();
                        _art.Egg();
                    } else {
                        Put(0f, 0f, 1.25f * Back(Ramp(t, 0.4f, 0.65f)) * leave);
                        _art.FriedEgg(_time);
                    }
                    break;
                case (Skit.Egg, 1):
                    if (t < 0.4f) {
                        Drop();
                        _art.Egg();
                    } else if (t < 0.9f) {
                        Put(0f, 0f, 1.25f, MathF.Sin(t * 45f) * 0.16f);
                        _pen.F = _pen.F.Move(0f, 26f);
                        _art.Egg(Ramp(t, 0.5f, 0.8f));
                    } else {
                        float away = Smooth(Ramp(t, 1.2f, 1.7f));
                        Put(away * 110f, 10f * (1f - away) + MathF.Abs(MathF.Sin(away * MathF.Tau)) * 24f, 1.25f * Back(Ramp(t, 0.9f, 1.1f)) * leave);
                        _art.Chick(t is > 0.95f and < 1.15f);
                        Put(0f, 0f, 1.25f * leave);
                        _art.Shell();
                    }
                    break;
                case (Skit.Egg, 2):
                    for (int i = 0; i < _kernels.Length; i++) {
                        float pop = 0.35f + i * 0.13f;
                        float x = _kernels[i];
                        if (t < pop) {
                            Put(x * 0.35f, MathF.Abs(MathF.Sin(t * 30f + i * 2f)) * 5f, 1.25f * Back(Ramp(t, 0f, 0.2f)));
                            _art.Kernel();
                        } else {
                            float p = Ramp(t, pop, pop + 0.45f);
                            Put(MathHelper.Lerp(x * 0.35f, x, p), Hop(p) * (130f + i % 3 * 40f), 1.3f * Back(Ramp(t, pop, pop + 0.12f)) * leave, p * 5f + i);
                            _art.Popcorn();
                        }
                    }
                    break;
                case (Skit.Egg, 3):
                    if (t < 0.4f) {
                        Drop(1f);
                        _art.IceCream(0f);
                    } else {
                        Put(0f, 0f, 1.25f * leave);
                        _art.IceCream(Smooth(Ramp(t, 0.5f, 1.4f)));
                    }
                    break;
                case (Skit.Egg, 4):
                    Put(0f, 0f, 1.2f * leave, MathF.Sin(t * 5f) * 0.1f);
                    _art.Sunflower(Smooth(Ramp(t, 0f, 0.5f)), Back(Ramp(t, 0.35f, 0.7f)));
                    break;

                case (Skit.Shades, 0):
                    Wear(1.55f, 0f);
                    _art.Shades(Ramp(t, 0.6f, 1.1f));
                    break;
                case (Skit.Shades, 1):
                    Wear(1.55f, HatOf(site));
                    _art.Hat();
                    break;
                case (Skit.Shades, _):
                    Wear(1.55f, 0f);
                    _art.Hearts(Ramp(t, 0.6f, 1.1f));
                    break;

                case (Skit.Toast, 0): {
                    float from = site == Site.Volcano ? 110f : ground - 14f;
                    for (int i = -1; i <= 1; i += 2) {
                        float p = Ramp(t, 0.1f, 0.95f);
                        float land = site == Site.Volcano ? 118f : ground;
                        float y = MathHelper.Lerp(from, land, p) + Hop(p) * ((site == Site.Volcano ? 90f : 200f) + i * 20f);
                        _pen.F = SiteAt(site, i * (16f + p * (site == Site.Volcano ? 0f : 40f)), y).Move(0f, 0f, i * p * MathF.Tau, 1.1f * leave);
                        if (t > 0.1f) _art.Toast();
                    }
                    break;
                }
                case (Skit.Toast, 1): {
                    bool lit = t is > 0.3f and < 1.05f && (t > 0.65f || (int)(t * 20f) % 2 == 0);
                    Put(0f, Top, 1.2f * Back(Ramp(t, 0f, 0.25f)) * leave);
                    _art.Bulb(lit, t >= 1.05f);
                    break;
                }
                case (Skit.Toast, 2): {
                    bool on = t is > 0.25f and < 1.05f;
                    Put(0f, Top + (on ? MathF.Abs(MathF.Sin(t * 12f)) * 6f : 0f), 1.2f * Back(Ramp(t, 0f, 0.2f)) * leave);
                    _art.Robot(on, on ? 0.6f + MathF.Sin(t * 20f) * 0.5f : -1.2f, Smooth(Ramp(t, 1.05f, 1.2f)));
                    break;
                }

                case (Skit.Duck, _): {
                    bool crater = ground < 0f;
                    float size = Back(Ramp(t, 0f, 0.3f)) * leave;
                    float x = MathHelper.Lerp(-70f, 70f, Ramp(t, 0.2f, 1.4f)) * (crater ? 0.5f : 1f);
                    Put(0f, -4f, size);
                    _pen.Oval(0, 0, crater ? 70 : 120, 13, Palette.Water);
                    float bob = MathF.Sin(t * 9f);
                    if (_act.Take == 0) {
                        Put(x, 2f + MathF.Abs(bob) * 6f, size * 1.2f, bob * 0.14f);
                        _art.Duck(During(0.35f, 0.45f) || During(0.55f, 0.65f) || During(1.05f, 1.15f));
                    } else if (_act.Take == 1) {
                        float jump = Ramp(t, 0.3f, 1.35f) * 3f;
                        float p = Ramp(jump % 1f, 0f, 0.86f);
                        if (jump >= 3f) (jump, p) = (3f, 0f);
                        Put((MathF.Floor(jump) + p - 1.5f) * (crater ? 24f : 48f), 2f + Hop(p) * 80f, size * 1.2f);
                        _art.Frog(Hop(p));
                    } else {
                        Put(x, 2f + bob * 3f, size * 1.2f, bob * 0.12f);
                        _art.Boat();
                    }
                    break;
                }

                case (Skit.Umbrella, 2):
                    Wear(1.35f, HatOf(site));
                    _art.ShowerCap();
                    break;
                case (Skit.Umbrella, _): {
                    float open = Back(Ramp(t, 0f, 0.3f)) * (1f - Smooth(Ramp(t, 1.35f, 1.55f)));
                    float swing = MathF.Sin(t * 6f) * 0.06f;
                    bool leaf = _act.Take == 1;
                    if (_shown.Town >= Town.City) {
                        // One for each building.
                        for (int i = 0; i < _cityAt.Length; i++) {
                            Place(_cityAt[i], _roofs[i] * (i is 0 or 5 ? 1f : TownTall(i)) - 24f, open * 0.55f, i % 2 == 0, swing);
                            _art.Umbrella(leaf);
                        }
                        break;
                    }
                    float x = _shown.Town > Town.None ? 0f : FolkX(_shown.Folk, out _);
                    Place(x, HeadOf(_shown.Folk) - 30f, open * (_shown.Town > Town.None || _shown.Folk == Folk.Dino ? 1.3f : 1f), false, swing);
                    _art.Umbrella(leaf);
                    break;
                }
            }

            void Put(float x, float y, float scale, float turn = 0f) => _pen.F = SiteAt(site, x, ground + y).Move(0f, 0f, turn, MathF.Max(0.001f, scale));
            void Drop(float turns = 5f) {
                float p = t / 0.4f;
                Put(0f, 20f + (1f - p * p) * 420f, 1f, turns == 1f ? (1f - p) * 1.2f : p * turns);
            }
            // Falls on whoever is there, then leaves.
            void Wear(float until, float up) {
                float p = Ramp(t, 0f, 0.4f);
                FaceOf(site, (1f - p * p) * 330f + 40f * Hop(Ramp(t, 0.4f, 0.55f)), 1f - Smooth(Ramp(t, until, until + 0.2f)));
                _pen.F = _pen.F.Move(0f, up);
            }
        }
        /// <summary>Where things go when they land on a site. The volcano has a hole there.</summary>
        private float Top => _act.Move.Site == Site.Volcano ? 112f : 0f;
        /// <summary>How far the top of the head is from the eyes.</summary>
        private float HatOf(Site site) => site switch {
            Site.Volcano => 26f,
            Site.Hill => 34f,
            _ when _shown.Town >= Town.City => 24f,
            _ => _shown.Folk is Folk.Dino or Folk.Newt ? 14f : 20f,
        };

        private static readonly float[] _kernels = [-14f, 52f, -78f, 20f, -44f, 84f, 2f];
        private static readonly Color _strawberry = Palette.Hex(0xFF8FB1);

        // Starts anywhere, so the game doesn't always open with the same ones.
        private readonly int[] _takes = [.. Array.ConvertAll(Enum.GetValues<Skit>(), _ => Random.Shared.Next(60))];
    }
}
