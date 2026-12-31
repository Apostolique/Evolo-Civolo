using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Apos.Shapes;
using Microsoft.Xna.Framework;
using MonoGame.Extended;

namespace GameProject {
    public partial class Scene {
        public override void DrawSky(Matrix view) {
            _skyIsOld = false;
            Era era = Era.Lerp(_era, Palette.Asleep, _asleep.Value * 0.8f);

            _pen.Sb.Begin(Camera(view));
            _pen.F = new Frame(_center);
            _pen.Alpha = 1f;
            _pen.Circle(0, 0, 3000f, era.Sky4);
            foreach (Vector3 s in _stars) _pen.Circle(s.X, s.Y, s.Z, new Color(Palette.Cream, 0.55f));
            float grow = 0.7f + 0.3f * _planet.Value;
            _pen.Circle(0, 0, 800f * grow, era.Sky3);
            _pen.Circle(0, 0, 640f * grow, era.Sky2);
            _pen.Circle(0, 0, 500f * grow, era.Sky1);
            _pen.Circle(0, 0, _halo * _planet.Value, era.Sky0);
            _pen.Sb.End();
        }

        public override void Draw(Matrix view) {
            Vector2 shake = _shake < 0.3f ? Vector2.Zero : new Vector2(MathF.Sin(_time * 71f), MathF.Cos(_time * 83f)) * _shake;
            Matrix camera = Camera(view);
            Matrix pop =
                Matrix.CreateTranslation(-_center.X, -_center.Y, 0f) *
                Matrix.CreateScale(MathF.Max(0.001f, _planet.Value)) *
                Matrix.CreateTranslation(_center.X + shake.X, _center.Y + shake.Y, 0f);

            _pen.Alpha = 1f;
            _pen.Sb.Begin(pop * camera);
            DrawRainbow();
            DrawTargets();
            // These two go behind the planet, so the ground hides their feet.
            DrawHill();
            DrawVolcano();
            DrawPlanet();
            DrawLake();
            DrawRiver();
            DrawPlain();
            DrawSkit();
            DrawFinger();
            _pen.Sb.End();

            _pen.Sb.Begin(camera);
            DrawBeam();
            DrawHeavens();
            DrawFlyingRock();
            _particles.Draw(_pen);
            DrawBolt();
            DrawHeld();
            _pen.Sb.End();

            _pen.Sb.Begin(view);
            DrawInterface();
            if (_flash > 0f) {
                _pen.F = new Frame(_center);
                _pen.Box(0, 0, 6000, 6000, new Color(Palette.Cream, _flash * 0.35f));
            }
            _pen.Sb.End();
        }

        private void DrawPlanet() {
            Era era = Era.Lerp(_era, Palette.Asleep, _asleep.Value * 0.5f);
            _pen.F = new Frame(_center, _spin);

            _pen.Circle(0, 0, _radius, era.Crust);
            _pen.Circle(0, 0, _radius - 34f, era.Mantle);
            for (int i = 0; i < 9; i++) {
                float a = i * 2.4f + 0.5f;
                float d = 218f + i % 3 * 20f;
                _pen.Oval(MathF.Cos(a) * d, MathF.Sin(a) * d, 13f + i % 4 * 4f, 9f, i % 2 == 0 ? era.Crust : era.Deep, a);
            }
            _pen.Circle(0, 0, 176f, era.Deep);

            // The magma that's left, on its way up to the volcano.
            float beat = 1f + 0.04f * MathF.Sin(_time * 2.2f);
            Color core = Color.Lerp(Palette.Hex(0xC2434B), Palette.Lava, 0.4f + 0.6f * _heat.Value);
            float left = (_magma1.Value + _magma2.Value) * 0.5f;
            core = Color.Lerp(Palette.Hex(0x6B4A63), core, MathF.Min(1f, left * 1.6f));
            _pen.Line(0, 0, 0, _radius - 18f, 15f, Palette.Hex(0x3A2140));
            _pen.Circle(0, 0, 92f * beat, core);
            _pen.Circle(0, 0, 62f * beat, Color.Lerp(core, Palette.LavaHot, 0.55f * MathF.Min(1f, left * 1.6f)));
            Blob(_magma1.Value, 214f);
            Blob(_magma2.Value, 152f);

            DrawBurrows(era);

            var light = new Vector2(-0.7f, -0.7f) * _radius;
            _pen.Sb.FillCircle(_center, _radius, new Gradient(_center + light * 0.1f, new Color(Palette.Ink, 0f), _center - light, new Color(Palette.Ink, 0.38f)));

            void Blob(float size, float y) {
                if (size < 0.02f) return;
                _pen.Circle(0, y, 29f * size * beat, Palette.Lava);
                _pen.Circle(-5, y + 5, 15f * size * beat, Palette.LavaHot);
            }
        }

        private void DrawLake() {
            Frame f = SiteAt(Site.Lake, 0f, _bowlRise);
            Color sky = Era.Lerp(_era, Palette.Asleep, _asleep.Value * 0.8f).Sky0;

            // The bowl is a hole, so it's filled with the sky that's right behind it.
            CutOut(f.Origin, _bowl, 9f, sky);
            _pen.F = SiteAt(Site.Lake, 0f, 0f);
            _pen.Arc(0, _bowlRise, MathF.PI + 0.42f, MathF.Tau - 0.42f, _bowl + 4f, 5f, Color.Lerp(_era.Crust, Palette.Ink, 0.25f));

            float level = _lake.Value;
            if (level > 0.03f) {
                float top = WaterTop + MathF.Sin(_time * 1.6f) * 2f * (1f - _ice.Value);
                Color light = Color.Lerp(Palette.WaterLight, Color.White, _ice.Value);
                Color water = Color.Lerp(Palette.Water, Palette.Ice, _ice.Value);

                PushRound(f.Origin, _bowl);
                if (_shown.Boulder == Boulder.Sunk) {
                    _pen.F = SiteAt(Site.Lake, 30f, -100f, 1.15f * _boulder.Value);
                    _art.Rock();
                }
                _pen.Sb.FillCircle(_center, top, new Color(light, 0.95f));
                _pen.Sb.FillCircle(_center, top - 9f, new Color(water, 0.88f));
                _pen.Sb.FillCircle(_center, top - 52f, new Color(Palette.Hex(0x1B7DB5), 0.45f * (1f - _ice.Value)));
                if (_ice.Value > 0.3f) {
                    _pen.F = new Frame(_center, SiteAngle(Site.Lake) + _quarter);
                    _pen.Line(-60, top - 20, -20, top - 44, 2.5f, Palette.WaterLight);
                    _pen.Line(-20, top - 44, -30, top - 70, 2.5f, Palette.WaterLight);
                    _pen.Line(-20, top - 44, 40, top - 26, 2.5f, Palette.WaterLight);
                }
                DrawLife(top);
                _pen.Sb.PopClip();
            } else if (_shown.Boulder == Boulder.Sunk) {
                _pen.F = SiteAt(Site.Lake, 0f, -106f, 1.1f * _boulder.Value);
                _art.Rock();
            }
        }
        // Takes a bite out of the planet, with a darker rim around it.
        private void CutOut(Vector2 at, float radius, float rim, Color sky) {
            PushRound(_center, _radius);
            _pen.Sb.FillCircle(at, radius + rim, new Color(Palette.Ink, 0.28f));
            _pen.Sb.PopClip();
            PushRound(_center, _radius + 6f);
            _pen.Sb.FillCircle(at, radius, sky);
            _pen.Sb.PopClip();
        }
        private float WaterTop => _radius - 104f + MathF.Min(1.1f, _lake.Value / World.MaxLake) * 94f;

        private void DrawLife(float top) {
            if (_shown.Life == Life.None && _skit != Skit.Fry || _skit == Skit.Leap) return;

            bool frying = _skit == Skit.Fry;
            bool meeting = _skit == Skit.School && _skitTime < 0.65f;
            Life life = frying ? _skitLife : meeting ? Life.Cells : _shown.Life;
            float room = MathHelper.Clamp((top - (_radius - 108f)) / 60f, 0.25f, 1f);
            float middle = SiteAngle(Site.Lake);
            int count = life == Life.Cells ? 7 : 3;
            for (int i = 0; i < count; i++) {
                float phase = _time * (0.45f + i * 0.07f) + i * 2.1f;
                float x = MathF.Sin(phase) * 82f * room;
                float depth = 20f + (i * 17 % 50) * room + MathF.Sin(_time + i) * 4f;
                float size = 1f;
                float turn = 0f;
                if (meeting) {
                    // They all swim in circles until they run into each other.
                    float together = 1f - Smooth(_skitTime / 0.65f);
                    x = MathHelper.Lerp(MathF.Sin(i * 0.9f + _skitTime * 16f) * 60f * together, x, MathF.Max(0f, 1f - _skitTime * 6f));
                    depth = MathHelper.Lerp(40f * room + MathF.Cos(i * 0.9f + _skitTime * 16f) * 34f * together * room, depth, MathF.Max(0f, 1f - _skitTime * 6f));
                    size = 1f + 0.6f * (1f - together);
                } else if (_skit == Skit.School) {
                    float apart = Smooth(Ramp(_skitTime, 0.65f, 1.3f));
                    x *= apart;
                    depth = MathHelper.Lerp(40f * room, depth, apart);
                    size = Back(Ramp(_skitTime, 0.65f, 0.95f));
                } else if (frying) {
                    float up = Smooth(Ramp(_skitTime, 0.4f, 0.9f));
                    x += MathF.Sin(_time * 90f + i) * 6f * (1f - up);
                    depth = MathHelper.Lerp(depth, 8f, up);
                    turn = MathF.PI * up;
                    size = 1f - Smooth(Ramp(_skitTime, 1.05f, 1.3f));
                }
                float a = middle + x / _radius;
                Vector2 at = _center + new Vector2(MathF.Cos(a), MathF.Sin(a)) * (top - depth);
                _pen.F = new Frame(at, a + _quarter + turn, _life.Value * MathF.Max(0.001f, size) * (0.6f + 0.55f * room), MathF.Cos(phase) < 0f);
                if (life == Life.Cells) _art.Cell(_time);
                else _art.Fish(_time + i);
                if (!frying || _skitTime > 0.4f || (int)(_skitTime * 14f) % 2 == 0) continue;
                _pen.BeginOutline(3f, Palette.LavaHot);
                if (life == Life.Cells) _art.Cell(_time);
                else _art.Fish(_time + i);
                _pen.EndOutline();
            }
        }

        private void DrawRiver() {
            float lake = SiteAngle(Site.Lake) - 0.42f;
            if (_shown.CanUse(Power.River) && _act == null && _story.Ending == null) {
                float plain = SiteAngle(Site.Plain) + 0.56f;
                float glow = _grab == Grab.Dig ? 1f : 0.45f;
                _pen.Sb.FillArc(_center, plain, lake - 0.06f, _radius - 5f, 3.5f, new Color(Palette.Cream, glow), dash: new DashStyle(16f, 16f, _time * -0.5f, DashCap.Round, DashSnap.Off));
            }
            if (_dig > 0f && !_shown.River) {
                float to = SiteAngle(Site.Lake) - MathF.Max(0.43f, _dig * _quarter);
                _pen.Sb.FillArc(_center, to, lake, _radius - 4f, 13f, Palette.Soil);
                _pen.Sb.FillArc(_center, to, lake, _radius - 5f, 7f, Palette.Water);
            }
            if (_river.Value < 0.02f) return;

            float end = SiteAngle(Site.Plain) + (_shown.Leaking ? -0.6f : 0.42f);
            float now = MathHelper.Lerp(lake, end, MathF.Min(1f, _river.Value));
            _pen.Sb.FillArc(_center, now, lake, _radius - 4f, 14f, Palette.Soil);
            Color water = _shown.Lake > 0 || _shown.Town >= Town.Village ? Palette.Water : Palette.Hex(0x84607A);
            _pen.Sb.FillArc(_center, now, lake, _radius - 4f, 8f, water);
            if (_shown.Lake > 0) {
                _pen.Sb.FillArc(_center, now, lake, _radius - 3f, 2f, Palette.WaterLight, dash: new DashStyle(16f, 34f, _time * 1.2f, DashCap.Round, DashSnap.Off));
            }
        }

        // Someone's finger, showing where the river could go.
        private void DrawFinger() {
            float t = Ask(Toy.River);
            if (t <= 0f) return;
            float along = Smooth(Ramp(t, 0.15f, 0.85f));
            float from = SiteAngle(Site.Lake) - 0.42f, to = SiteAngle(Site.Plain) + 0.5f;
            float now = MathHelper.Lerp(from, to, along);
            float fade = MathF.Min(1f, MathF.Min(t, 1f - t) * 8f);
            if (along > 0.02f) _pen.Sb.FillArc(_center, now, from, _radius - 5f, 8f, new Color(Palette.WaterLight, 0.8f * fade));
            Vector2 at = _center + new Vector2(MathF.Cos(now), MathF.Sin(now)) * (_radius - 5f);
            _pen.Sb.FillCircle(at, 24f, new Color(Palette.Cream, 0.9f * fade));
        }

        private void DrawHill() {
            _pen.F = SiteAt(Site.Hill, 0f, 0f);
            _art.Hill();
            if (_shown.Boulder == Boulder.Hill && !Falling(Power.Boulder) && _grab != Grab.Boulder) {
                _pen.F = SiteAt(Site.Hill, 0f, 62f + 60f * Tug(Toy.Rock)).Move(0f, 0f, MathF.Sin(Ask(Toy.Rock) * 25f) * 0.12f * Tug(Toy.Rock));
                if (_story.Ending == null) Outline(_art.Rock);
                _art.Rock();
            } else if (_shown.Boulder == Boulder.Dust) {
                _pen.F = SiteAt(Site.Hill, 0f, 70f, _boulder.Value);
                _art.Rubble();
            }
        }

        private void DrawVolcano() {
            float strain = _skit == Skit.Strain ? _skitTime / Length(Skit.Strain) : 0f;
            float squash = _squash.Value * (1f + strain * strain * 0.28f + MathF.Sin(_time * 60f) * 0.025f * strain);
            bool alive = _shown.Magma > 0;
            _pen.F = SiteAt(Site.Volcano, 0f, 0f, squash);
            bool usable = _shown.CanUse(Power.Erupt) && _story.Ending == null;
            if (usable) {
                _pen.BeginOutline(_sticker, Palette.Cream);
                _art.Volcano(0f, alive);
                _pen.EndOutline();
            }
            _art.Volcano(MathF.Max(MathF.Max(_heat.Value, _taps * 0.12f), _skit == Skit.Panic ? 0.4f : 0f), alive);

            if (_shown.Boulder == Boulder.Cork) {
                _pen.F = SiteAt(Site.Volcano, 0f, 104f * squash + strain * 16f, _boulder.Value).Move(0f, 0f, MathF.Sin(_time * 47f) * 0.14f * strain);
                _art.Rock();
            }
            if (_shown.Town == Town.Bright && !_shown.Won && _act?.Launched != true && !(_skit == Skit.Power && _skitTime < 1.2f)) {
                _pen.F = SiteAt(Site.Volcano, 0f, 124f * squash + CapsuleDrop, _town.Value);
                Sticker(() => _art.Capsule(_time));
            }
        }

        private void DrawPlain() {
            float middle = SiteAngle(Site.Plain);
            float grow = MathHelper.Clamp(_ground.Value, 0f, 1.15f);
            Ground ground = _shown.Ground;

            if (ground == Ground.Crater) {
                Vector2 hole = SiteTop(Site.Plain, 34f);
                CutOut(hole, 100f * grow, 12f, Era.Lerp(_era, Palette.Asleep, _asleep.Value * 0.8f).Sky0);
                for (int i = -1; i <= 1; i += 2) {
                    _pen.F = SiteAt(Site.Plain, 112f * i, 0f, grow);
                    _pen.Circle(0, 2, 17, _era.Crust);
                    _pen.Circle(16 * i, -2, 11, _era.Crust);
                }
            } else if (ground != Ground.Rock) {
                float half = 0.5f * MathF.Min(1f, 0.6f + 0.4f * grow);
                _pen.Sb.FillArc(_center, middle - half, middle + half, _radius - 14f, 20f, Color.Lerp(_patch, Palette.Ink, 0.25f));
                _pen.Sb.FillArc(_center, middle - half, middle + half, _radius - 6f, 13f, _patch);
            }

            if (ground != Ground.Crater) DrawMouths();
            DrawScenery(ground, grow);

            if (_shown.Boulder == Boulder.Fallen && !HidesBoulder(_skit)) Standing(96f, _boulder.Value * 0.95f, _art.Rock);
            if (_shown.Boulder == Boulder.Henge && !HidesBoulder(_skit)) Standing(108f, _boulder.Value * 0.85f, () => _art.Henge());
            DrawTown();
            DrawFolk();
        }

        private void DrawScenery(Ground ground, float grow) {
            bool settled = _shown.Town != Town.None;
            switch (ground) {
                case Ground.Rock:
                    Standing(-70f, 1f, () => { _pen.Circle(0, 2, 17, Palette.StoneDark); _pen.Circle(18, 0, 10, Palette.Stone); });
                    Standing(64f, 1f, () => { _pen.Circle(0, 0, 13, Palette.Stone); _pen.Circle(-15, -2, 9, Palette.StoneDark); });
                    break;
                case Ground.Lava:
                    for (int i = 0; i < 5; i++) {
                        float b = MathF.Max(0f, MathF.Sin(_time * 2.4f + i * 1.9f));
                        int n = i;
                        Standing(-120f + n * 60f, grow, () => _pen.Circle(0, 2, 4f + 10f * b, Color.Lerp(Palette.Lava, Palette.LavaHot, b)));
                    }
                    break;
                case Ground.Soil:
                    for (int i = 0; i < 6; i++) Standing(-125f + i * 50f, grow, () => _pen.Oval(0, 2, 13, 6, Palette.Hex(0x7A4C5C)));
                    break;
                case Ground.Grass:
                    for (int i = 0; i < 7; i++) {
                        float x = -138f + i * 46f;
                        if (!settled || MathF.Abs(x) > 120f) Standing(x, grow * (0.8f + i % 3 * 0.2f), () => _art.Tuft(_time));
                    }
                    break;
                case Ground.Forest:
                case Ground.Swamp:
                    float wilt = ground == Ground.Swamp ? 1f : 0f;
                    Standing(-128f, grow * 0.86f, () => _art.Tree(_time, wilt));
                    Standing(-72f, grow * 1.12f, () => _art.Tree(_time + 1f, wilt));
                    Standing(82f, grow, () => _art.Tree(_time + 2f, wilt));
                    Standing(134f, grow * 0.8f, () => _art.Tree(_time + 3f, wilt));
                    Standing(20f, grow, () => _art.Tuft(_time));
                    if (ground == Ground.Swamp) {
                        Standing(-20f, grow, () => _pen.Oval(0, 2, 42, 8, Palette.Hex(0x3E7F86)));
                        Standing(106f, grow, () => _pen.Oval(0, 0, 26, 7, Palette.Hex(0x3E7F86)));
                    }
                    break;
                case Ground.Fire:
                    for (int i = 0; i < 4; i++) {
                        float x = i switch { 0 => -128f, 1 => -72f, 2 => 82f, _ => 134f };
                        float t = _time + i * 0.7f;
                        Standing(x, 1f, _art.Burnt);
                        Standing(x, grow * (1.1f + i % 2 * 0.3f), () => _art.Flame(t, 1.15f));
                    }
                    break;
                case Ground.Desert:
                    Standing(-88f, grow, () => _pen.Oval(0, 0, 56, 16, Palette.Hex(0xD9A35E)));
                    Standing(84f, grow, () => _pen.Oval(0, 0, 44, 20, Palette.Hex(0xF2CB8E)));
                    break;
                case Ground.Obsidian:
                    Standing(-104f, grow * 1.1f, () => _art.Shard(-14, 62));
                    Standing(-58f, grow, () => _art.Shard(8, 96));
                    Standing(66f, grow, () => _art.Shard(-6, 76));
                    Standing(112f, grow * 1.1f, () => _art.Shard(16, 54));
                    break;
            }
        }

        private void DrawTown() {
            if (HidesTown(_skit)) return;
            switch (_shown.Town) {
                case Town.Camp:
                    Standing(0f, TownRise(0), () => _art.Campfire(_time));
                    break;
                case Town.Village:
                    Standing(_villageAt[0], TownRise(0), () => _art.Hut(Palette.Red));
                    Standing(_villageAt[1], TownRise(1) * 1.1f, () => _art.Hut(Palette.Hex(0xF2784B)));
                    Standing(_villageAt[2], TownRise(2), () => _art.Wheat(_time, 5));
                    Standing(_villageAt[3], TownRise(3), () => _art.Wheat(_time + 1f, 4));
                    break;
                case Town.City:
                case Town.Bright:
                    Standing(_cityAt[0], TownRise(0), () => _art.Hut(Palette.Red));
                    Building(1, 108, 4, Palette.Hex(0xE58A8A));
                    Building(2, 76, 3, Palette.Hex(0xF3C98B));
                    Building(3, 92, 4, Palette.Hex(0x8FB8DE));
                    Building(4, 128, 5, Palette.Hex(0xB78FD6));
                    Standing(_cityAt[5], TownRise(5), () => _art.Hut(Palette.Hex(0xF2784B)));
                    _pen.F = SiteAt(Site.Plain, 2f, 0f, MathF.Max(0.001f, TownRise(6))).Move(0f, 0f, MonumentLean);
                    _art.Monument(TownLights(0), _time);
                    break;
            }

            void Building(int i, float height, int floors, Color wall) =>
                Standing(_cityAt[i], TownRise(i), () => _art.Tower(height * TownTall(i), floors, wall, TownLights(i), _time, i));
        }

        private void DrawFolk() {
            if (HidesFolk(_skit)) return;
            Folk folk = _shown.Folk;
            float pop = _folk.Value;
            if (folk == Folk.Human) {
                if (_shown.Town is not (Town.Camp or Town.Village)) return;
                Creature(folk, FolkX(folk, out _), 0f, pop);
                Creature(folk, _shown.Town == Town.Camp ? 58f : 4f, 0f, pop, true, 0f, 1);
            } else if (folk != Folk.None) {
                Creature(folk, FolkX(folk, out bool left), 0f, pop, left);
            }
        }

        // Draws something on the plain, X away from its middle.
        private void Standing(float x, float scale, Action draw, bool flip = false) {
            if (scale <= 0.01f) return;
            _pen.F = SiteAt(Site.Plain, x, 0f, scale, flip);
            draw();
        }

        // A rock or a comet on its way from the hand to the ground.
        private bool Falling(Power power) => _act != null && _act.Move.Power == power && !_act.HasHit;

        private void DrawTargets() {
            if (_grab is Grab.Sun or Grab.Cloud) DrawTarget(TopSite);
            else if (_grab is Grab.Comet or Grab.Boulder && OverPlanet) DrawTarget(NearestSite(Hand));
            else if (_grab == Grab.Moon) {
                _pen.Sb.BorderEllipse(_center, 470f, 500f, new Color(Palette.Cream, 0.6f), 5f, dash: DashStyle.FromCount(40, 0.5f, _time * 0.4f));
            }
        }
        private void DrawTarget(Site site) {
            _pen.Sb.BorderCircle(SiteTop(site, 30f), 172f, new Color(Palette.Cream, 0.9f), 7f, dash: DashStyle.FromCount(16, 0.55f, _time * 0.5f));
        }

        private void DrawBeam() {
            float power = _act is { Move.Power: Power.Sun } ? MathF.Max(0f, 1f - _act.Time / 0.6f) : SunGlow * 0.7f;
            if (power <= 0.01f || _shown.Won) return;
            Vector2 to = SiteTop(TopSite, 0f);
            Vector2 side = SiteAt(TopSite, 130f, 0f).Origin - to;
            _pen.Sb.FillTriangle(SunHome, to + side, to - side, new Color(Palette.Hex(0xFFF1B8), 0.6f * power));
        }

        private void DrawHeavens() {
            float idle = MathF.Min(1f, _planet.Value);
            if (_shown.Moon || _grab != Grab.Moon) DrawMoon();

            bool bonked = _skit == Skit.Bonk && _skitTime >= 0.45f;
            float wince = bonked ? 1f : 0f;
            Vector2 knock = bonked ? new Vector2(MathF.Sin(_skitTime * 40f) * 22f, 0f) * (1f - Ramp(_skitTime, 0.45f, 1.1f)) : Vector2.Zero;
            _pen.F = new Frame(SunHome + knock, 0f, idle * (1f + SunGlow * 0.12f));
            if (_story.Ending == null) Outline(() => _art.Sun(_time, SunGlow, wince));
            _art.Sun(_time, SunGlow, wince, SunIsHurt);

            if (_cloud.Value > 0.03f && _grab != Grab.Cloud) DrawCloud();
            if (_shown.Comet && _grab != Grab.Comet && !Falling(Power.Comet)) DrawComet(_comet.Position, idle, new Vector2(0.75f, -0.66f));
            if (_shown.Won || _act?.Launched == true) DrawTrip();
        }

        private void DrawTrip() {
            if (_act != null) {
                Vector2 at = CapsuleAt(_act, out float rotation);
                _pen.F = new Frame(at, rotation, 1f);
            } else {
                _pen.F = new Frame(_moon.Position + new Vector2(0f, -50f));
            }
            Sticker(() => _art.Capsule(_time));
        }

        private void DrawMoon() {
            float s = MathF.Min(1f, _planet.Value);
            _pen.F = new Frame(_moon.Position, 0f, s);
            if (_shown.Moon || _story.Ending != null) _art.Moon();
            else Sticker(_art.Moon);
        }
        private void DrawCloud() {
            float sneeze = _skit == Skit.Sneeze ? _skitTime / Length(Skit.Sneeze) : 0f;
            _pen.F = new Frame(_cloudAt.Position, MathF.Sin(_time * 50f) * 0.05f * sneeze, _cloud.Value * (1f + 0.4f * sneeze * sneeze));
            if (_story.Ending == null) Outline(() => _art.Cloud(_dark.Value));
            _art.Cloud(_dark.Value);
        }
        private void DrawComet(Vector2 at, float scale, Vector2 tail) {
            _pen.F = new Frame(at, 0f, scale);
            for (int i = 0; i < 3; i++) {
                float side = (i - 1) * 24f;
                float reach = 120f + (i == 1 ? 44f : 0f) + MathF.Sin(_time * 5f + i) * 9f;
                Vector2 off = new Vector2(tail.Y, -tail.X) * side;
                _pen.Line(off.X, -off.Y, off.X + tail.X * reach, -(off.Y + tail.Y * reach), 8f, new Color(Palette.WaterLight, 0.85f));
            }
            if (_story.Ending == null) Outline(() => _art.Comet(_time));
            _art.Comet(_time);
        }

        // What's in the hand goes over everything else.
        private void DrawHeld() {
            switch (_grab) {
                case Grab.Comet:
                    DrawComet(_comet.Position, 1.1f, new Vector2(0.75f, -0.66f));
                    break;
                case Grab.Moon:
                    DrawMoon();
                    break;
                case Grab.Cloud:
                    DrawCloud();
                    break;
                case Grab.Boulder:
                    _pen.F = new Frame(_rock.Position, 0f, 1.1f);
                    Sticker(_art.Rock);
                    break;
            }
            if (_act == null || _act.HasHit) return;
            if (_act.Move.Power is not (Power.Comet or Power.Boulder)) return;

            Site site = _act.Move.Site;
            float height = _act.Move.Power == Power.Boulder && site == Site.Volcano ? 110f : 0f;
            float t = MathHelper.Clamp(_act.Time / 0.28f, 0f, 1f);
            Vector2 to = SiteTop(site, height);
            Vector2 at = Vector2.Lerp(_act.From, to, t * t);
            if (_act.Move.Power == Power.Comet) {
                Vector2 back = _act.From - to;
                if (back.LengthSquared() > 1f) back.Normalize();
                DrawComet(at, 1.1f, back);
            } else {
                _pen.F = new Frame(at, (SiteAngle(site) + _quarter) * t, 1.1f - 0.1f * t);
                Sticker(_art.Rock);
            }
        }

        private void DrawBolt() {
            if (_act is not { Move.Power: Power.Lightning } || _boltPoints.Count == 0) return;
            bool spark = !_act.Was.Stormy;
            float t = spark ? _act.Time - _act.HitAt : _act.Time;
            if (t is < 0f or > 0.28f) return;
            float fade = (1f - t / 0.28f) * (spark ? 0.35f : 1f);
            ReadOnlySpan<Vector2> points = CollectionsMarshal.AsSpan(_boltPoints);
            _pen.Sb.FillPath(points, 18f * fade, new Color(Palette.LavaHot, 0.8f));
            _pen.Sb.FillPath(points, 8f * fade, Palette.Cream);
        }

        private void DrawInterface() {
            DrawButtons();

            if (CardIsUp) {
                DrawCard();
            } else if (_story.Moves.Count == 0) {
                DrawTitle();
            } else {
                DrawRuns();
            }
        }

        private void DrawTitle() {
            const string title = "EVOLO CIVOLO";
            const float size = 132f;
            const float gap = 5f;
            float reach = 440f;
            float total = 0f;
            foreach (char c in title) total += Advance(c);

            float angle = _quarter + total / reach * 0.5f;
            for (int pass = 0; pass < 2; pass++) {
                float a = angle;
                for (int i = 0; i < title.Length; i++) {
                    float w = Advance(title[i]);
                    a -= w / reach * 0.5f;
                    if (title[i] != ' ') {
                        float hop = MathF.Max(0f, MathF.Sin(_time * 1.6f - i * 0.45f) - 0.6f) * 26f;
                        Vector2 at = _center + new Vector2(MathF.Cos(a), MathF.Sin(a)) * (reach - hop) * MathF.Min(1f, _planet.Value);
                        ReadOnlySpan<char> letter = title.AsSpan(i, 1);
                        var origin = new Vector2(_font.MeasureString(letter, size).X * 0.5f, size * 0.58f);
                        if (pass == 0) _pen.Sb.DrawString(_font, letter, at, size, Palette.Ink, Palette.Ink, 22f, a - _quarter, origin);
                        else _pen.Sb.DrawString(_font, letter, at, size, i < 5 ? Palette.Hex(0xFFD23F) : Palette.Hex(0xFF8A6B), a - _quarter, origin);
                    }
                    a -= w / reach * 0.5f;
                }
            }

            DrawMedals();

            float Advance(char c) => c == ' ' ? 44f : _font.MeasureString([c], size).X + gap;
        }

        protected override IReadOnlyList<Move> Done => _story.Moves;
        protected override int Fatal => _story.Fatal;
        protected override bool IsGood(Ending ending) => ending == Ending.Civolo;
        protected override (string Name, string Line) Text(Ending ending) => (Endings.Name(ending), Endings.Line(ending));
        protected override Color ColorOf(Move move) => Palette.SiteColor(move.Site);
        protected override void Icon(Move move) => _art.Icon(move.Power);
        protected override void Icon(Ending ending) => _art.Icon(ending);
        protected override void Broken() => _art.CrackedPlanet();
        protected override float Newest => _act is { Alone: false } ? MathF.Min(1f, _act.Time * 5f) : 1f;

        private const float _halo = 470f;
        private const float _bowl = 135f;
        private const float _bowlRise = 26f;
    }
}
