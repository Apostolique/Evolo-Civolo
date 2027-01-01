using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>A calendar page with a picture for each season, and nothing stays in its own. The rules live in <see cref="Garden"/>.</summary>
    public partial class GardenStage : PuzzleStage<Garden, Carry, GardenEnding> {
        public GardenStage(Kit kit) : base(kit, kit.Save.Garden, Garden.New) {
            _set = new GardenSprites(_pen, _art);
            _man = Add();
            _sun = Add();
            _cloud = Add();
            _ice = Add();
            _acorn = Add();
            _squirrel = Add();
            _grow = Add(50f, 9f);
            _dusk = Add(40f, 12f);
            _storm = Add(14f, 7f);
            _melt = Add(9f, 6f);

            _manGrip = Carried(_man, new Vector2(0f, 90f), new Vector2(62f, 105f), Carry.ManSummer, [Carry.ManSpring, Carry.ManSummer, Carry.ManAutumn], () => _set.Snowman(_time), ManScale);
            _sunGrip = Carried(_sun, Vector2.Zero, new Vector2(85f, 85f), Carry.SunSpring, [Carry.SunSpring, Carry.SunSummer, Carry.SunAutumn, Carry.SunWinter], () => _art.Sun(_time, 0f, 0f), SunScale);
            _cloudGrip = Carried(_cloud, Vector2.Zero, new Vector2(95f, 70f), Carry.RainSpring, [Carry.RainSpring, Carry.RainSummer, Carry.RainWinter], () => _art.Cloud(0.8f), CloudScale);
            _iceGrip = Carried(_ice, new Vector2(0f, 38f), new Vector2(55f, 65f), Carry.IceSummer, [Carry.IceSpring, Carry.IceSummer], () => _set.Ice(), 1f);
            _acornGrip = Carried(_acorn, new Vector2(0f, 26f), new Vector2(48f, 55f), Carry.AcornSpring, [Carry.AcornSpring, Carry.AcornWinter], _set.Acorn, AcornScale);
            Begin([
                _acornGrip, _iceGrip, _manGrip, _sunGrip, _cloudGrip,
                Tapped(Spring, BunnyX, 65f, 55f, 75f, "bunny"), Tapped(Spring, 160f, 40f, 80f, 50f, "tulips"),
                Tapped(Summer, SwimmerX, 90f, 55f, 70f, "swimmer"), Tapped(Autumn, SquirrelX - 10f, 60f, 60f, 70f, "squirrel"),
                Tapped(Autumn, 165f, 100f, 70f, 110f, "corn"), Tapped(Winter, DenX, 50f, 95f, 65f, "bear"),
                Tapped(Spring, TreeX, 90f, 80f, 130f, "tree"), Tapped(Summer, TreeX + 20f, 160f, 100f, 200f, "tree"), Tapped(Autumn, TreeX + 20f, 160f, 100f, 200f, "tree"), Tapped(Winter, TreeX, 160f, 90f, 180f, "tree"),
            ]);
        }
        private Grip Carried(Thing thing, Vector2 middle, Vector2 half, Carry hint, Carry[] drops, Action draw, float scale) => new() {
            At = () => thing.At(_floor) - middle, Half = half, Can = () => Array.Exists(drops, _shown.CanUse), Drops = drops, Hint = hint,
            Draw = () => { _pen.F = _pen.F.Move(-middle.X, -middle.Y, 0f, scale); draw(); },
            Tap = () => { Poke(thing); _sounds.Boing(0.2f); },
        };
        private Grip Tapped(int season, float x, float y, float w, float h, string who) => new() { At = () => Spot(season, x, y), Half = new Vector2(w, h), Tap = () => Greet(who) };
        private void Greet(string who) {
            Poke(who);
            switch (who) {
                case "bunny": _sounds.Boing(0.5f); break;
                case "swimmer": _sounds.Splash(); break;
                case "squirrel": _sounds.Cluck(0.6f); break;
                case "bear": _sounds.SnoreIn(); break;
                case "corn": _sounds.Pop(0.3f); break;
                default: _sounds.Tick(); break;
            }
        }

        protected override void Settle() {
            _moving = null;
            _hasLanded = true;
            _isBarely = false;
            _grow.Target = _shown.Tree / 2f;
            _dusk.Target = _shown.SunIsAway || _end is GardenEnding.PopCorn or GardenEnding.RudeAwakening ? 1f : 0f;
            _storm.Target = _end is GardenEnding.RainedOff or GardenEnding.SnowedIn or GardenEnding.PopCorn ? 1f : 0f;
            _melt.Target = _end switch { GardenEnding.Meltdown => 1f, GardenEnding.Slush => 0.45f, _ => 0f };

            Put(_man, _end switch { GardenEnding.NosedOut => Spring, GardenEnding.FallGuy => Autumn, GardenEnding.SummerBreak or GardenEnding.Meltdown or GardenEnding.Slush or GardenEnding.OffSeason => Summer, _ => Winter });
            Put(_sun, _end switch { GardenEnding.PopCorn => Autumn, GardenEnding.RudeAwakening => Winter, _ => _shown.SunIsAway ? Spring : Summer });
            Put(_cloud, _end switch { GardenEnding.RainedOff => Summer, GardenEnding.SnowedIn => Winter, _ => _shown.IsRaining ? Spring : Autumn });
            Put(_ice, _end == GardenEnding.ColdSnap ? Spring : _shown.IceIsUsed ? Summer : Winter);
            Put(_acorn, _end == GardenEnding.SquirreledAway ? Winter : _shown.IsPlanted ? Spring : Autumn);
            if (_end == GardenEnding.Nuts) _squirrel.Go(Spot(Spring, TreeX + 20f, 0f).X, Bases[Spring] - 4f);
            else _squirrel.Go(Spot(Autumn, SquirrelX, 0f).X, Bases[Autumn]);
        }
        private void Put(Thing thing, int season) {
            Vector3 home = Home(thing, season);
            thing.Go(home.X, home.Y, home.Z);
        }
        /// <summary>Where it goes in that picture.</summary>
        private Vector3 Home(Thing thing, int season) {
            (float x, float y) = thing switch {
                _ when thing == _man => season switch { Spring => (-50f, 0f), Summer => (PoolX - 82f, 22f), Autumn => (150f, 0f), _ => (ManX, 0f) },
                _ when thing == _sun => season switch { Winter => (150f, 360f), Autumn => (-20f, 372f), _ => (165f, 362f) },
                _ when thing == _cloud => season switch { Spring => (-105f, 352f), Summer => (-20f, 340f), Winter => (-20f, 350f), _ => (145f, 352f) },
                _ when thing == _ice => season switch { Spring => (-75f, -16f), Summer => (PoolX - 2f, 42f), _ => (IceX, 0f) },
                _ => season switch { Spring => (TreeX, -16f), Winter => (DenX, 60f), _ => (AcornX, 0f) },
            };
            return new Vector3(Centers[season] + x, Bases[season] + y, 0f);
        }

        protected override (Vector2 At, float Radius) Target(Carry move) => move switch {
            Carry.AcornSpring => (Spot(Spring, TreeX + 20f, 60f), 120f),
            Carry.AcornWinter => (Spot(Winter, DenX, 60f), 120f),
            _ => (Spot(GardenSprites.SeasonOf(move), 0f, 180f), 190f),
        };

        private const int Spring = 0, Summer = 1, Autumn = 2, Winter = 3;
        /// <summary>The middle of every picture, and how high the ground is in it.</summary>
        private static readonly float[] Centers = [280f, 800f, 280f, 800f], Bases = [600f, 600f, 35f, 35f];
        private const float PictureWidth = 500f, Above = 455f, Below = 90f;
        private const float TreeX = -150f, BunnyX = 20f, SwimmerX = 150f, PoolX = 74f, SquirrelX = -15f, AcornX = 48f, DenX = -62f, ManX = 98f, IceX = 200f;
        private const float ManScale = 0.84f, SunScale = 0.62f, CloudScale = 0.8f, AcornScale = 1.05f;
        private Vector2 Spot(int season, float x, float y) => new(Centers[season] + x, _floor - Bases[season] - y);
        private Frame In(int season, float x, float y, float scale = 1f, float turn = 0f, bool flip = false) => new(Spot(season, x, y), -turn, scale, flip);

        protected override string Title => "OUT OF SEASON";
        protected override string Goal => "The snowman has never seen the summer.";
        protected override float Pause(GardenEnding ending) => ending == GardenEnding.SummerBreak ? 2f : 1.4f;
        protected override GardenEnding? End(Garden state) => state.End;
        protected override bool CanUse(Garden state, Carry move) => state.End == null && state.CanUse(move);
        protected override bool IsGood(GardenEnding ending) => ending == GardenEnding.SummerBreak;
        protected override (string Name, string Line) Text(GardenEnding ending) => (GardenEndings.Name(ending), GardenEndings.Line(ending));
        protected override Color ColorOf(Carry move) => GardenSprites.Skies[GardenSprites.SeasonOf(move)];
        protected override void Icon(Carry move) => _set.Icon(move);
        protected override void Icon(GardenEnding ending) => _set.Icon(ending);
        protected override void Broken() {
            _pen.Circle(0, 0, 50, Palette.Cream);
            _pen.Circle(0, 0, 44, GardenSprites.Skies[Winter]);
            Frame f = _pen.F;
            _pen.F = f.Move(0, -46, 0, 0.44f);
            _set.Snowman(_time, 0f, -1);
            _pen.F = f;
        }

        private readonly GardenSprites _set;
        private readonly Thing _man, _sun, _cloud, _ice, _acorn, _squirrel;
        private readonly Grip _manGrip, _sunGrip, _cloudGrip, _iceGrip, _acornGrip;
        private readonly Soft _grow, _dusk, _storm, _melt;
    }
}
