using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>A lighthouse in a storm. The rules live in <see cref="Pickle"/>.</summary>
    public partial class PickleStage : PuzzleStage<Pickle, Tinker, PickleEnding> {
        public PickleStage(Kit kit) : base(kit, kit.Save.Pickle, Pickle.New) {
            _set = new PickleSprites(_pen, _art);
            _cucumber = Add();
            _jar = Add();
            _lid = Add();
            _bulb = Add();
            _plug = Add();
            _gull = Add();
            _man = Add();
            _cloud = Add();
            _size = Add(120f, 9f);
            _water = Add(70f, 12f);
            _ship = Add(14f, 7f);
            _glow = Add(60f, 9f);
            _tilt = Add(50f, 6f);

            _cloudGrip = new Grip { At = () => _cloud.At(_floor), Half = new Vector2(165f, 105f), Rub = Tinker.Rain, Click = Tinker.Zap, Hint = Tinker.Rain, Finger = p => _cloud.At(_floor) + new Vector2(MathF.Sin(p * 14f) * 70f, 0f) };
            var zapHint = new Grip { At = () => _cloud.At(_floor), Half = Vector2.Zero, Hint = Tinker.Zap };
            _bulbGrip = new Grip { At = () => Spot(LampX, 742f), Half = new Vector2(80f, 90f), Can = () => !_shown.BulbIsOut, Pull = p => p.Length() > 130f ? Tinker.Bulb : null, Hint = Tinker.Bulb, Finger = p => Spot(LampX - 150f * p, 742f) };
            _lidGrip = new Grip { At = () => _lid.At(_floor), Half = new Vector2(70f, 45f), Can = () => _shown.IsTempting, Drops = [Tinker.Lid], Draw = _set.Lid, Hint = Tinker.Lid };
            _cucumberGrip = new Grip { At = () => _cucumber.At(_floor), Half = new Vector2(62f, 100f), Drops = [Tinker.Jar, Tinker.Lamp, Tinker.Feed, Tinker.Swim], Draw = () => { _pen.F = _pen.F.Move(0, 0, 0, _size.Value); _set.Cucumber(_time, _shown.Flavor, PickleSprites.Look.Worried); }, Hint = Tinker.Feed };
            _jarGrip = new Grip { At = () => _jar.At(_floor) - new Vector2(0f, 80f), Half = new Vector2(72f, 90f), Can = () => _shown.CanUse(Tinker.Fill), Drops = [Tinker.Fill], Draw = () => { _pen.F = _pen.F.Move(0, -80); _set.Jar(_shown.Water, _water.Clamped, false, () => { }); }, Hint = Tinker.Fill };
            _plugGrip = new Grip { At = () => _plug.At(_floor), Half = new Vector2(55f, 65f), Drops = [Tinker.Wire, Tinker.Dip], Draw = _set.Plug, Hint = Tinker.Dip };
            var manGrip = new Grip { At = () => _man.At(_floor) - new Vector2(0f, 120f), Half = new Vector2(65f, 130f), Tap = () => { Poke(_man); _sounds.Pop(-0.3f); } };
            var gullGrip = new Grip { At = () => _gull.At(_floor) - new Vector2(0f, 50f), Half = new Vector2(75f, 65f), Tap = () => { Poke(_gull); _sounds.Cluck(0.5f); } };
            Begin(_cloudGrip, _lidGrip, _bulbGrip, _cucumberGrip, _plugGrip, _jarGrip, manGrip, gullGrip, zapHint);
        }

        protected override void Settle() {
            Pickle s = _shown;
            _jar.Go(JarX, 28f);
            _lid.Go(JarX + 92f, 46f, 1.2f);
            _man.Go(555f, 20f);
            _gull.Go(838f, 148f);
            _cloud.Go(CloudX, CloudY);
            _bulb.Go(LampX, 742f);
            _plug.Go(464f, 62f);
            if (s.Wire == WireEnd.Lamp) _plug.Go(LampX + 46f, 690f, -1.1f);
            if (s.Wire == WireEnd.Sea) _plug.Go(SeaX, 118f, 0.2f);
            _cucumber.Go(PlantX, 196f);
            if (s.Spot == CucumberSpot.Jar) _cucumber.Go(JarX, 104f);
            if (s.Spot == CucumberSpot.Lamp) _cucumber.Go(LampX, 756f);
            _size.Target = s.IsGrown ? 1f : 0.56f;
            _water.Target = s.Water == JarWater.None ? 0f : 1f;
            _ship.Target = s.Time / (float)Pickle.Length;
            _glow.Target = 0f;
            _tilt.Target = 0f;

            switch (_end) {
                case PickleEnding.GreenLight: _glow.Target = 1f; _ship.Target = -0.9f; break;
                case PickleEnding.NightLight: _glow.Target = 0.45f; _ship.Target = 1f; break;
                case PickleEnding.MidnightSnack or PickleEnding.SourPuss: _cucumber.Go(624f, 210f, 0.9f); break;
                case PickleEnding.SeaCucumber: _cucumber.Go(SeaX + 20f, 150f, 0.12f); break;
                case PickleEnding.Takeaway:
                    _gull.Go(610f, 620f);
                    _cucumber.Go(520f, 650f, 1.3f);
                    break;
                case PickleEnding.TallOrder:
                    _size.Target = 4.3f;
                    _cucumber.Go(150f, 430f, -0.12f);
                    _tilt.Target = 0.17f;
                    break;
                case PickleEnding.OnTheRocks: _ship.Target = 1f; break;
            }
        }

        protected override void Trail(float dt) {
            _bolt = MathF.Max(0f, _bolt - dt * 2.2f);
            _beam += dt * _glow.Clamped;
            if (_end == PickleEnding.BrightSpark || _end == PickleEnding.TossedSalad) for (int i = 0; i < Times(5f, dt); i++) _particles.Add(Spot(LampX + Particles.Range(-50f, 50f), 800f), new Vector2(Particles.Range(-20f, 20f), -90f), 1.6f, 14f, new Color(Palette.Hex(0x6F6480), 0.6f), 0f, 0f, 16f);
            if (_end == PickleEnding.HairRaiser) for (int i = 0; i < Times(4f, dt); i++) _particles.Add(Spot(555f + Particles.Range(-30f, 30f), 290f), new Vector2(Particles.Range(-20f, 20f), -80f), 1.4f, 10f, new Color(Palette.Hex(0xC9C6D6), 0.6f), 0f, 0f, 12f);
            if (_end == PickleEnding.FishFry) for (int i = 0; i < Times(6f, dt); i++) _particles.Add(Spot(Particles.Range(870f, 1060f), 130f), new Vector2(Particles.Range(-15f, 15f), -110f), 1.5f, 10f, new Color(Palette.Cream, 0.6f), 0f, 0f, 14f);
        }

        protected override (Vector2 At, float Radius) Target(Tinker move) => move switch {
            Tinker.Fill or Tinker.Dip or Tinker.Swim => (Spot(SeaX, 130f), 92f),
            Tinker.Jar => (Spot(JarX, 110f), 88f),
            Tinker.Lid => (Spot(JarX, 190f), 80f),
            Tinker.Feed => (Spot(555f, 205f), 76f),
            _ => (Spot(LampX, 748f), 106f),
        };
        private Vector2 Spot(float x, float height) => new(x, _floor - height);
        private Vector2 RodTip => Spot(LampX, 1018f);
        private const float LampX = 300f, PlantX = 88f, JarX = 690f, SeaX = 955f, CloudX = 690f, CloudY = 985f;

        protected override string Title => "IN A PICKLE";
        protected override string Goal => "Light the lighthouse. You have a cucumber.";
        protected override float Pause(PickleEnding ending) => ending == PickleEnding.GreenLight ? 2.2f : 1.3f;
        protected override PickleEnding? End(Pickle state) => state.End;
        protected override bool CanUse(Pickle state, Tinker move) => state.CanUse(move);
        protected override bool IsGood(PickleEnding ending) => ending == PickleEnding.GreenLight;
        protected override (string Name, string Line) Text(PickleEnding ending) => (PickleEndings.Name(ending), PickleEndings.Line(ending));
        protected override Color ColorOf(Tinker move) => move switch {
            Tinker.Rain => Palette.Hex(0x8FC6EA),
            Tinker.Zap => Palette.Hex(0x5B4FB0),
            Tinker.Fill => Palette.Hex(0xF2C14E),
            Tinker.Jar => Palette.Hex(0xE8967A),
            Tinker.Lid => Palette.Hex(0x3E8FC4),
            Tinker.Bulb => Palette.Hex(0xC9583F),
            Tinker.Wire => Palette.Hex(0x2F9A7C),
            Tinker.Lamp => Palette.Hex(0xFFD23F),
            Tinker.Feed => Palette.Hex(0xE8507E),
            _ => Palette.Hex(0xBFE3E0),
        };
        protected override void Icon(Tinker move) => _set.Icon(move);
        protected override void Icon(PickleEnding ending) => _set.Icon(ending);
        protected override void Broken() {
            _pen.Circle(0, 0, 50, Palette.Cream);
            _pen.Circle(0, 0, 44, Palette.Hex(0xBFE3E0));
            Frame f = _pen.F;
            _pen.F = f.Move(0, -72, 0, 0.66f);
            _set.Man(0f, PickleSprites.Keeper.Scared);
            _pen.F = f;
        }

        private readonly PickleSprites _set;
        private readonly Thing _cucumber, _jar, _lid, _bulb, _plug, _gull, _man, _cloud;
        private readonly Soft _size, _water, _ship, _glow, _tilt;
        private readonly Grip _cloudGrip, _bulbGrip, _lidGrip, _cucumberGrip, _jarGrip, _plugGrip;
        /// <summary>How much of the lightning is left.</summary>
        private float _bolt;
        private float _beam;
    }
}
