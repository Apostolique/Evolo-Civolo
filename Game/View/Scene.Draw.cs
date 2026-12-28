using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Apos.Shapes;
using Microsoft.Xna.Framework;
using MonoGame.Extended;

namespace GameProject {
    public partial class Scene {
        private const float _sticker = 7f;

        /// <summary>Whether the sky changed since the last time it was drawn.</summary>
        public bool SkyIsOld => _skyIsOld;

        /// <summary>The backdrop barely ever changes, so the game keeps it in a texture.</summary>
        public void DrawSky(Matrix view) {
            _skyIsOld = false;
            Era era = Era.Lerp(_era, Palette.Asleep, _asleep.Value * 0.8f);

            _pen.Sb.Begin(view);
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

        public void Draw(Matrix view) {
            Vector2 shake = _shake < 0.3f ? Vector2.Zero : new Vector2(MathF.Sin(_time * 71f), MathF.Cos(_time * 83f)) * _shake;
            shake.X += MathF.Sin(_shrug * 20f) * _shrug * 9f;
            Matrix pop =
                Matrix.CreateTranslation(-_center.X, -_center.Y, 0f) *
                Matrix.CreateScale(MathF.Max(0.001f, _planet.Value)) *
                Matrix.CreateTranslation(_center.X + shake.X, _center.Y + shake.Y, 0f);

            _pen.Alpha = 1f;
            _pen.Sb.Begin(pop * view);
            DrawTargets();
            // These two go behind the planet, so the ground hides their feet.
            DrawHill();
            DrawVolcano();
            DrawPlanet();
            DrawLake();
            DrawRiver();
            DrawPlain();
            _pen.Sb.End();

            _pen.Sb.Begin(view);
            DrawBeam();
            DrawHeavens();
            _particles.Draw(_pen);
            DrawBolt();
            DrawHeld();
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
        private void PushRound(Vector2 at, float radius) =>
            _pen.Sb.PushClip(new RectangleF(at.X - radius, at.Y - radius, radius * 2f, radius * 2f), radius);
        private float WaterTop => _radius - 104f + MathF.Min(1.1f, _lake.Value / World.MaxLake) * 94f;

        private void DrawLife(float top) {
            if (_shown.Life == Life.None) return;

            float room = MathHelper.Clamp((top - (_radius - 108f)) / 60f, 0.25f, 1f);
            float middle = SiteAngle(Site.Lake);
            int count = _shown.Life == Life.Cells ? 7 : 3;
            for (int i = 0; i < count; i++) {
                float phase = _time * (0.45f + i * 0.07f) + i * 2.1f;
                float x = MathF.Sin(phase) * 82f * room;
                float depth = 20f + (i * 17 % 50) * room + MathF.Sin(_time + i) * 4f;
                float a = middle + x / _radius;
                Vector2 at = _center + new Vector2(MathF.Cos(a), MathF.Sin(a)) * (top - depth);
                _pen.F = new Frame(at, a + _quarter, _life.Value * (0.6f + 0.55f * room), MathF.Cos(phase) < 0f);
                if (_shown.Life == Life.Cells) _art.Cell(_time);
                else _art.Fish(_time + i);
            }
        }

        private void DrawRiver() {
            float lake = SiteAngle(Site.Lake) - 0.42f;
            if (_shown.CanUse(Power.River) && _act == null && !_shown.Won) {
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

        private void DrawHill() {
            _pen.F = SiteAt(Site.Hill, 0f, 0f);
            _art.Hill();
            if (_shown.Boulder == Boulder.Hill && !Falling(Power.Boulder) && _grab != Grab.Boulder) {
                _pen.F = SiteAt(Site.Hill, 0f, 62f, Wobble(1));
                Sticker(_art.Rock);
            } else if (_shown.Boulder == Boulder.Dust) {
                _pen.F = SiteAt(Site.Hill, 0f, 70f, _boulder.Value);
                _art.Rubble();
            }
        }

        private void DrawVolcano() {
            float squash = _squash.Value;
            bool alive = _shown.Magma > 0;
            _pen.F = SiteAt(Site.Volcano, 0f, 0f, squash);
            bool usable = _shown.CanUse(Power.Erupt) && !_shown.Won;
            if (usable) {
                _pen.BeginOutline(_sticker, Palette.Cream);
                _art.Volcano(0f, alive);
                _pen.EndOutline();
            }
            _art.Volcano(MathF.Max(_heat.Value, _taps * 0.12f), alive);

            if (_shown.Boulder == Boulder.Cork) {
                _pen.F = SiteAt(Site.Volcano, 0f, 104f * squash, _boulder.Value);
                _art.Rock();
            }
            if (_shown.Town == Town.Bright && !_shown.Won && _act?.Launched != true) {
                _pen.F = SiteAt(Site.Volcano, 0f, 124f * squash, _town.Value);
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

            DrawScenery(ground, grow);

            if (_shown.Boulder == Boulder.Fallen) Standing(96f, _boulder.Value * 0.95f, _art.Rock);
            if (_shown.Boulder == Boulder.Henge) Standing(108f, _boulder.Value * 0.85f, _art.Henge);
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
            float pop = _town.Value;
            switch (_shown.Town) {
                case Town.Camp:
                    Standing(0f, pop, () => _art.Campfire(_time));
                    break;
                case Town.Village:
                    Standing(-112f, pop, () => _art.Hut(Palette.Red));
                    Standing(104f, pop * 1.1f, () => _art.Hut(Palette.Hex(0xF2784B)));
                    Standing(-38f, pop, () => _art.Wheat(_time, 5));
                    Standing(38f, pop, () => _art.Wheat(_time + 1f, 4));
                    break;
                case Town.City:
                case Town.Bright:
                    bool bright = _shown.Town == Town.Bright;
                    float lights = bright ? 1f : 0f;
                    float tall = bright ? 1.25f : 1f;
                    float shrink = bright ? 1f : pop;
                    Standing(-138f, shrink, () => _art.Hut(Palette.Red));
                    Standing(-88f, shrink, () => _art.Tower(108 * tall, 4, Palette.Hex(0xE58A8A), lights, _time, 1));
                    Standing(-42f, shrink, () => _art.Tower(76 * tall, 3, Palette.Hex(0xF3C98B), lights, _time, 2));
                    Standing(48f, shrink, () => _art.Tower(92 * tall, 4, Palette.Hex(0x8FB8DE), lights, _time, 3));
                    Standing(94f, shrink, () => _art.Tower(128 * tall, 5, Palette.Hex(0xB78FD6), lights, _time, 4));
                    Standing(142f, shrink, () => _art.Hut(Palette.Hex(0xF2784B)));
                    Standing(2f, shrink, () => _art.Monument(lights, _time));
                    break;
            }
        }

        private void DrawFolk() {
            float pop = _folk.Value;
            switch (_shown.Folk) {
                case Folk.Newt:
                    Standing(MathF.Sin(_time * 0.6f) * 60f, pop * 1.1f, () => _art.Newt(_time), MathF.Cos(_time * 0.6f) < 0f);
                    break;
                case Folk.Dino:
                    Standing(MathF.Sin(_time * 0.4f) * 40f, pop, () => _art.Dino(_time), MathF.Cos(_time * 0.4f) < 0f);
                    break;
                case Folk.Ape:
                    Standing(16f, pop, () => _art.Ape(_time));
                    break;
                case Folk.Bones:
                    Standing(-10f, pop, _art.Bones);
                    break;
                case Folk.Human when _shown.Town is Town.Camp or Town.Village:
                    bool camp = _shown.Town == Town.Camp;
                    Standing(camp ? -58f : -70f, pop, () => _art.Person(_time, Palette.Hex(0x3FA7B5)));
                    Standing(camp ? 58f : 4f, pop, () => _art.Person(_time + 0.5f, Palette.Hex(0xE8413C)), true);
                    break;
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
            float power = _act is { Move.Power: Power.Sun } ? MathF.Max(0f, 1f - _act.Time / 0.6f) : _sunCharge * 0.7f;
            if (power <= 0.01f || _shown.Won) return;
            Vector2 to = SiteTop(TopSite, 0f);
            Vector2 side = SiteAt(TopSite, 130f, 0f).Origin - to;
            _pen.Sb.FillTriangle(SunHome, to + side, to - side, new Color(Palette.Hex(0xFFF1B8), 0.6f * power));
        }

        private void DrawHeavens() {
            float idle = MathF.Min(1f, _planet.Value);
            if (_shown.Moon || _grab != Grab.Moon) DrawMoon();

            float blocked = _grab == Grab.Sun && _shown.Stormy ? 1f : 0f;
            _pen.F = new Frame(SunHome, 0f, idle * Wobble(2) * (1f + _sunCharge * 0.12f));
            if (!_shown.Won) Outline(() => _art.Sun(_time, _sunCharge, blocked));
            _art.Sun(_time, _sunCharge, blocked);

            if (_cloud.Value > 0.03f && _grab != Grab.Cloud) DrawCloud();
            if (_shown.Comet && _grab != Grab.Comet && !Falling(Power.Comet)) DrawComet(_comet.Position, idle * Wobble(3), new Vector2(0.75f, -0.66f));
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
            float s = MathF.Min(1f, _planet.Value) * (_shown.Moon ? 1f : Wobble(4));
            _pen.F = new Frame(_moon.Position, 0f, s);
            if (_shown.Moon || _shown.Won) _art.Moon();
            else Sticker(_art.Moon);
        }
        private void DrawCloud() {
            _pen.F = new Frame(_cloudAt.Position, 0f, _cloud.Value * Wobble(5));
            if (!_shown.Won) Outline(() => _art.Cloud(_dark.Value));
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
            Sticker(() => _art.Comet(_time));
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
            if (_act is not { Move.Power: Power.Lightning } || _act.Time > 0.28f) return;
            float fade = 1f - _act.Time / 0.28f;
            ReadOnlySpan<Vector2> points = CollectionsMarshal.AsSpan(_boltPoints);
            _pen.Sb.FillPath(points, 18f * fade, new Color(Palette.LavaHot, 0.8f));
            _pen.Sb.FillPath(points, 8f * fade, Palette.Cream);
        }

        private void DrawInterface() {
            DrawSoundButton();

            if (CardIsUp) {
                DrawCard();
            } else if (_story.Moves.Count == 0) {
                DrawTitle();
            } else {
                DrawBeads(_story.Moves, -1, new Vector2(70f, _height - 125f), 830f, 32f, 1f);
                if (_save.LastMoves.Count > 0) DrawBeads(_save.LastMoves, _save.LastFatal, new Vector2(66f, _height - 215f), 830f, 21f, 0.75f);
                DrawRestart(RestartAt, 54f, _restartCharge);
            }
        }

        private void DrawSoundButton() {
            _pen.F = new Frame(SoundAt);
            _pen.Alpha = 0.85f;
            _pen.Circle(0, 0, 42, new Color(Palette.Ink, 0.55f));
            _pen.Box(-14, 0, 14, 16, Palette.Cream, 2);
            _pen.Triangle(-16, 0, 2, 19, 2, -19, Palette.Cream, 2);
            if (_sounds.Muted) {
                _pen.Line(12, 9, 26, -9, 3, Palette.Cream);
                _pen.Line(12, -9, 26, 9, 3, Palette.Cream);
            } else {
                _pen.Arc(4, 0, -0.8f, 0.8f, 12, 2.5f, Palette.Cream);
                _pen.Arc(4, 0, -0.8f, 0.8f, 22, 2.5f, Palette.Cream);
            }
            _pen.Alpha = 1f;
        }

        private void DrawRestart(Vector2 at, float radius, float charge, float pulse = 0f) {
            _pen.F = new Frame(at, 0f, radius / 54f * (1f + 0.06f * pulse));
            _pen.Circle(0, 0, 54, pulse > 0f ? Palette.Red : new Color(Palette.Ink, 0.55f));
            if (charge > 0f) _pen.Arc(0, 0, _quarter - MathF.Tau * MathF.Min(1f, charge), _quarter, 48, 6, Palette.LavaHot);
            _pen.Arc(0, 0, MathF.PI * 0.35f, MathF.PI * 1.95f, 22, 5, Palette.Cream);
            _pen.Triangle(8, 32, 8, 8, 28, 20, Palette.Cream, 2);
        }

        /// <summary>The moves of a run in order. The one that ruined it gets a red cross.</summary>
        private void DrawBeads(IReadOnlyList<Move> moves, int fatal, Vector2 at, float width, float radius, float alpha) {
            _pen.Alpha = alpha;
            int most = (int)(width / (radius * 1.25f));
            int first = Math.Max(0, moves.Count - most);
            // A long run keeps the end, unless what went wrong is before that.
            if (fatal >= 0) first = Math.Min(first, fatal);
            int count = Math.Min(moves.Count - first, most);
            float step = MathF.Min(radius * 2.3f, width / MathF.Max(1, count));
            Frame? wrong = null;
            for (int i = 0; i < count; i++) {
                Move move = moves[first + i];
                bool newest = ReferenceEquals(moves, _story.Moves) && first + i == moves.Count - 1 && _act != null;
                float pop = newest ? MathF.Min(1f, _act.Time * 5f) : 1f;
                _pen.F = new Frame(at + new Vector2(i * step, 0f), 0f, radius / 50f * pop);
                _pen.Circle(0, 0, 50, Palette.Cream);
                _pen.Circle(0, 0, 44, Color.Lerp(Palette.SiteColor(move.Site), Palette.Cream, 0.35f));
                PushRound(_pen.F.Origin, 44f * _pen.F.Scale);
                _art.Icon(move.Power);
                _pen.Sb.PopClip();
                if (first + i == fatal) wrong = _pen.F;
            }
            if (wrong is Frame f) {
                _pen.F = f;
                _pen.Hoop(0, 0, 58, 12, Palette.Red);
                _pen.F = f.Move(0, 66);
                _pen.Circle(0, 0, 34, Palette.Cream);
                _pen.Circle(0, 0, 28, Palette.Red);
                _pen.Line(-11, 11, 11, -11, 5, Palette.Cream);
                _pen.Line(-11, -11, 11, 11, 5, Palette.Cream);
            }
            _pen.Alpha = 1f;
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

            for (int i = 0; i < Endings.Count; i++) DrawMedal((Ending)i, MedalAt(i), 44f, _save.Has((Ending)i));
            if (_picked is Ending ending) Centered(Endings.Name(ending), _height - 330f, 50f, Palette.Cream);

            float Advance(char c) => c == ' ' ? 44f : _font.MeasureString([c], size).X + gap;
        }

        private void DrawMedal(Ending ending, Vector2 at, float radius, bool found) {
            _pen.F = new Frame(at, 0f, radius / 50f);
            if (!found) {
                _pen.Circle(0, 0, 46, new Color(Palette.Ink, 0.6f));
                _pen.Hoop(0, 0, 46, 3, new Color(Palette.Cream, 0.3f));
                _pen.Circle(0, 0, 7, new Color(Palette.Cream, 0.4f));
                return;
            }
            _pen.Circle(0, 0, 52, ending == Ending.Civolo ? Palette.Hex(0xFFD23F) : Palette.Cream);
            _pen.Circle(0, 0, 44, ending == Ending.Civolo ? Palette.City.Sky1 : Palette.Hex(0xBFE3E0));
            PushRound(at, 44f * radius / 50f);
            _art.Icon(ending);
            _pen.Sb.PopClip();
        }

        private void DrawCard() {
            if (_announced is not Ending ending) return;

            float y = CardTop + (1f - _card.Value) * 520f;
            _pen.F = new Frame(new Vector2(Width / 2f, y + 185f));
            _pen.Box(0, -8, 1000, 370, new Color(Palette.Ink, 0.5f), 48);
            _pen.Box(0, 0, 1000, 370, Palette.Cream, 48);

            DrawMedal(ending, new Vector2(145f, y + 125f), 70f, true);
            if (_isNew) {
                _pen.Sb.FillStar(new Vector2(200f, y + 66f), 5, 34f, 17f, Palette.Ink, 3f, MathF.Sin(_time * 2f) * 0.2f);
                _pen.Sb.FillStar(new Vector2(200f, y + 66f), 5, 26f, 13f, Palette.LavaHot, 3f, MathF.Sin(_time * 2f) * 0.2f);
            }
            Fitted(Endings.Name(ending), new Vector2(240f, y + 52f), 82f, 590f, Palette.Ink);
            Fitted(Endings.Line(ending), new Vector2(242f, y + 146f), 40f, 600f, Palette.Hex(0x6B5078));
            DrawBeads(_story.Moves, _story.Fatal, new Vector2(110f, y + 288f), 870f, 32f, 1f);
            DrawRestart(RestartAt + new Vector2(0f, y - CardTop), 66f, 0f, 1f + MathF.Sin(_time * 4f));
        }

        private void Fitted(string text, Vector2 at, float size, float width, Color color) {
            float w = _font.MeasureString(text, size).X;
            if (w > width) {
                at.Y += size * (1f - width / w) * 0.5f;
                size *= width / w;
            }
            _pen.Sb.DrawString(_font, text, at, size, color);
        }
        private void Centered(string text, float y, float size, Color color) {
            float w = _font.MeasureString(text, size).X;
            _pen.Sb.DrawString(_font, text, new Vector2((Width - w) / 2f, y), size, color);
        }

        private void Sticker(Action draw) {
            Outline(draw);
            draw();
        }
        private void Outline(Action draw) {
            Frame f = _pen.F;
            _pen.BeginOutline(_sticker, Palette.Cream);
            draw();
            _pen.EndOutline();
            _pen.F = f;
        }

        // After a while without a touch, everything that can be grabbed takes a turn asking for it.
        private float Wobble(int turn) {
            if (_calm < 5f || _shown.Won) return 1f;
            float t = (_calm - 5f + turn * 0.5f) % 4f;
            return t < 0.6f ? 1f + MathF.Sin(t / 0.6f * MathF.PI) * 0.12f : 1f;
        }

        private const float _halo = 470f;
        private const float _bowl = 135f;
        private const float _bowlRise = 26f;
    }
}
