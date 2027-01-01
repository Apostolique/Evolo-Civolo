using System;
using Apos.Input;
using Apos.Shapes;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>Every level is a small planet. Tap one to go there, or drag to see the rest.</summary>
    public class MapStage : Stage {
        public MapStage(Kit kit) : base(kit) {
            _set = new HouseSprites(_pen, _art);
            _sea = new IslandSprites(_pen, _art);
            _eggs = new EggSprites(_pen, _art, _font);
            _plane = new FlightSprites(_pen, _art);
            _bottle = new BottleSprites(_pen, _art);
            _fridge = new FridgeSprites(_pen, _art);
            _snore = new SnoreSprites(_pen, _art);
            _metro = new MetroSprites(_pen, _art);
            _hair = new HairSprites(_pen, _art);
            _pickle = new PickleSprites(_pen, _art);
            _supper = new SupperSprites(_pen, _art);
            _honeymoon = new HoneymoonSprites(_pen, _art);
            _party = new PartySprites(_pen, _art);
            _vanity = new VanitySprites(_pen, _art);
            _rainbow = new RainbowSprites(_pen, _art);
            _zoo = new ZooSprites(_pen, _art);
            _prison = new PrisonSprites(_pen, _art);
            _parcel = new ParcelSprites(_pen, _art, _font);
            _garden = new GardenSprites(_pen, _art);
            _jam = new JamSprites(_pen, _art);
            _maze = new MazeSprites(_pen, _art);
            _portrait = new PortraitSprites(_pen, _art);
            _shadow = new ShadowSprites(_pen, _art, _font);
            _tooth = new ToothSprites(_pen, _art);

            var random = new Random(11);
            for (int i = 0; i < _stars.Length; i++) {
                _stars[i] = new Vector3(random.NextSingle() * 3000f - 960f, random.NextSingle() * 2600f, 1.5f + random.NextSingle() * 3.5f);
            }
            _levels = [
                new Level(Place.Planet, "Bare Planet", "Grow a city that can leave.", -_side, () => kit.Save.Endings.Count, Endings.Count, () => kit.Save.Has(Ending.Civolo), Planet),
                new Level(Place.House, "Full House", "Get everyone out before sunrise.", _side, () => kit.Save.House.Endings.Count, HouseEndings.Count, () => kit.Save.House.Has(HouseEnding.Boo), House),
                new Level(Place.Island, "High Tide", "Get off the island while there's still one.", -_side, () => kit.Save.Island.Endings.Count, IslandEndings.Count, () => kit.Save.Island.Has(IslandEnding.BonVoyage), Island),
                new Level(Place.Egg, "Scrambled", "Find out everything an egg can be.", _side, () => kit.Save.Egg.Endings.Count, EggEndings.Count, () => kit.Save.Egg.Endings.Count == EggEndings.Count, () => _eggs.Planet(_time, _radius)),
                new Level(Place.Flight, "Nosedive", "Someone should be flying this thing.", -_side, () => kit.Save.Flight.Endings.Count, FlightEndings.Count, () => kit.Save.Flight.Has(FlightEnding.SmoothLanding), () => _plane.Planet(_time, _radius)),
                new Level(Place.Bottle, "Bottled Up", "The snail wants to go to the moon.", _side, () => kit.Save.Bottle.Endings.Count, BottleEndings.Count, () => kit.Save.Bottle.Has(BottleEnding.OneSmallSlime), () => _bottle.Planet(_time, _radius)),
                new Level(Place.Fridge, "Cold Start", "Get this truck out of my fridge.", -_side, () => kit.Save.Fridge.Endings.Count, FridgeEndings.Count, () => kit.Save.Fridge.Has(FridgeEnding.SpecialDelivery), () => _fridge.Planet(_time, _radius)),
                new Level(Place.Snore, "Sound Asleep", "Get some sleep. He already is.", _side, () => kit.Save.Snore.Endings.Count, SnoreEndings.Count, () => kit.Save.Snore.Has(SnoreEnding.Lullaby), () => _snore.Planet(_time, _radius)),
                new Level(Place.Metro, "Mind the Cow", "She has to get off at the meadow.", -_side, () => kit.Save.Metro.Endings.Count, MetroEndings.Count, () => kit.Save.Metro.Has(MetroEnding.GreenerPastures), () => _metro.Planet(_time, _radius)),
                new Level(Place.Hair, "Bad Hair Day", "Win the hair contest on the mountain.", _side, () => kit.Save.Hair.Endings.Count, HairEndings.Count, () => kit.Save.Hair.Has(HairEnding.BestInShow), () => _hair.Planet(_time, _radius)),
                new Level(Place.Pickle, "In a Pickle", "Light the lighthouse. You have a cucumber.", -_side, () => kit.Save.Pickle.Endings.Count, PickleEndings.Count, () => kit.Save.Pickle.Has(PickleEnding.GreenLight), () => _pickle.Planet(_time, _radius)),
                new Level(Place.Supper, "Guest Star", "An asteroid is coming for dinner.", _side, () => kit.Save.Supper.Endings.Count, SupperEndings.Count, () => kit.Save.Supper.Has(SupperEnding.FiveStars), () => _supper.Planet(_time, _radius)),
                new Level(Place.Honeymoon, "Love Bites", "Find the newlyweds a dinner for two.", -_side, () => kit.Save.Honeymoon.Endings.Count, HoneymoonEndings.Count, () => kit.Save.Honeymoon.Has(HoneymoonEnding.LoveAtFirstBite), () => _honeymoon.Planet(_time, _radius)),
                new Level(Place.Party, "The End", "It all went wrong. Play it backward.", _side, () => kit.Save.Party.Endings.Count, PartyEndings.Count, () => kit.Save.Party.Has(PartyEnding.Surprise), () => _party.Planet(_time, _radius)),
                new Level(Place.Vanity, "On Reflection", "She has one shoe. The ball is tonight.", -_side, () => kit.Save.Vanity.Endings.Count, VanityEndings.Count, () => kit.Save.Vanity.Has(VanityEnding.BelleOfTheBall), () => _vanity.Planet(_time, _radius)),
                new Level(Place.Rainbow, "Over the Rainbow", "Get him to his gold. You have a rainbow.", _side, () => kit.Save.Rainbow.Endings.Count, RainbowEndings.Count, () => kit.Save.Rainbow.Has(RainbowEnding.PotOfGold), () => _rainbow.Planet(_time, _radius)),
                new Level(Place.Zoo, "Second Thoughts", "Everyone at the zoo has something in mind.", -_side, () => kit.Save.Zoo.Endings.Count, ZooEndings.Count, () => kit.Save.Zoo.Has(ZooEnding.MakingASplash), () => _zoo.Planet(_time, _radius)),
                new Level(Place.Prison, "Cry Me a River", "Get him out. Bring tissues.", _side, () => kit.Save.Prison.Endings.Count, PrisonEndings.Count, () => kit.Save.Prison.Has(PrisonEnding.SmoothSailing), () => _prison.Planet(_time, _radius)),
                new Level(Place.Parcel, "Out of the Box", "Get him out of there.", -_side, () => kit.Save.Parcel.Endings.Count, ParcelEndings.Count, () => kit.Save.Parcel.Has(ParcelEnding.TradingPlaces), () => _parcel.Planet(_time, _radius)),
                new Level(Place.Garden, "Out of Season", "Show the summer to a snowman.", _side, () => kit.Save.Garden.Endings.Count, GardenEndings.Count, () => kit.Save.Garden.Has(GardenEnding.SummerBreak), () => _garden.Planet(_time, _radius)),
                new Level(Place.Jam, "In a Jam", "Get a tall bus under a low bridge.", -_side, () => kit.Save.Jam.Endings.Count, JamEndings.Count, () => kit.Save.Jam.Has(JamEnding.LowRider), () => _jam.Planet(_time, _radius)),
                new Level(Place.Maze, "Lost in the Maize", "Get her out of a maze with no way out.", _side, () => kit.Save.Maze.Endings.Count, MazeEndings.Count, () => kit.Save.Maze.Has(MazeEnding.SheepThrills), () => _maze.Planet(_time, _radius)),
                new Level(Place.Portrait, "Say Cheese", "Take a nice picture of everyone.", -_side, () => kit.Save.Portrait.Endings.Count, PortraitEndings.Count, () => kit.Save.Portrait.Has(PortraitEnding.PicturePerfect), () => _portrait.Planet(_time, _radius)),
                new Level(Place.Shadow, "Shady Business", "Get the cheese from behind the cat.", _side, () => kit.Save.Shadow.Endings.Count, ShadowEndings.Count, () => kit.Save.Shadow.Has(ShadowEnding.BigCheese), () => _shadow.Planet(_time, _radius)),
                new Level(Place.Tooth, "Tooth or Dare", "Get a tooth from under his head.", -_side, () => kit.Save.Tooth.Endings.Count, ToothEndings.Count, () => kit.Save.Tooth.Has(ToothEnding.FlyingColors), () => _tooth.Planet(_time, _radius)),
            ];
        }

        public override bool Busy => _isHeld || _pop.Moving || _calm < 1.2f || _speed != 0f;

        public override void Enter() {
            base.Enter();
            _calm = 0f;
            _pressed = -1;
            _isHeld = false;
            _speed = 0f;
            _pop.Pop();

            // Back to where the player came from.
            int from = Array.FindIndex(_levels, l => l.Place == _save.Place);
            if (from >= 0) _scroll = MathHelper.Clamp(_scroll + At(from).Y - _height * 0.5f, 0f, Most);
        }
        public override void Resize(float height) {
            _height = height;
            _scroll = MathHelper.Clamp(_scroll, 0f, Most);
            _skyIsOld = true;
        }

        public override void Update(float dt) {
            _time += dt;
            _calm += dt;
            _pop.Update(dt, 130f, 14f);

            if (_press.Pressed()) {
                _calm = 0f;
                _speed = 0f;
                if (PressSound()) return;
                _isHeld = true;
                _isDragged = false;
                _from = _oldHand = Hand.Y;
                for (int i = 0; i < _levels.Length; i++) {
                    if (On(i)) _pressed = i;
                }
                if (_pressed >= 0) _sounds.Tick();
            } else if (_isHeld && _press.Held()) {
                if (!_isDragged && MathF.Abs(Hand.Y - _from) > 24f) {
                    _isDragged = true;
                    _pressed = -1;
                    _oldHand = Hand.Y;
                }
                if (_isDragged) {
                    float move = _oldHand - Hand.Y;
                    // It gets harder to pull past the end.
                    if (_scroll < 0f || _scroll > Most) move *= 0.4f;
                    _scroll += move;
                    _speed = MathHelper.Lerp(_speed, move / dt, 1f - MathF.Exp(-18f * dt));
                    _oldHand = Hand.Y;
                }
            } else {
                if (_isHeld) {
                    _isHeld = false;
                    _calm = 0f;
                    if (_pressed >= 0 && On(_pressed)) {
                        Next = _levels[_pressed].Place;
                        _sounds.Whoosh();
                    }
                    _pressed = -1;
                }
                if (MouseCondition.Scrolled()) {
                    _speed = MathHelper.Clamp(_speed - MouseCondition.ScrollDelta * 11f, -5000f, 5000f);
                    _calm = 0f;
                }
                Glide(dt);
            }
        }
        private void Glide(float dt) {
            _scroll += _speed * dt;
            _speed *= MathF.Exp(-3.2f * dt);
            float end = MathHelper.Clamp(_scroll, 0f, Most);
            if (_scroll != end) {
                _speed *= MathF.Exp(-16f * dt);
                _scroll = MathHelper.Lerp(_scroll, end, 1f - MathF.Exp(-12f * dt));
                _calm = MathF.Min(_calm, 1f);
                if (MathF.Abs(_scroll - end) < 0.5f) _scroll = end;
            }
            if (MathF.Abs(_speed) < 8f) _speed = 0f;
        }

        public override void DrawSky(Matrix view) {
            _skyIsOld = false;
            Era sky = Palette.City;
            _pen.Sb.Begin(view);
            _pen.F = new Frame(new Vector2(Width / 2f, _height * 0.55f));
            _pen.Alpha = 1f;
            _pen.Circle(0, 0, 4000f, sky.Sky4);
            _pen.Oval(0, 0, 900f, 1200f, Color.Lerp(sky.Sky4, sky.Sky3, 0.5f));
            _pen.Oval(0, 0, 640f, 940f, sky.Sky3);
            foreach (Vector3 s in _stars) _pen.Sb.FillCircle(new Vector2(s.X, s.Y), s.Z, new Color(Palette.Cream, 0.55f));
            _pen.Sb.End();
        }

        public override void Draw(Matrix view) {
            _pen.Alpha = 1f;
            _pen.Sb.Begin(view);
            Centered("EVOLO CIVOLO", Width / 2f + 5f, _title + 9f - _scroll, 124f, 940f, Palette.Ink);
            Centered("EVOLO CIVOLO", Width / 2f, _title - _scroll, 124f, 940f, Palette.Hex(0xFFD23F));

            // The way from one to the next.
            for (int i = 1; i < _levels.Length; i++) {
                Vector2 from = At(i - 1), to = At(i), way = Vector2.Normalize(to - from);
                _pen.Sb.FillLine(from + way * 199f * _size, to - way * 267f * _size, 4f, new Color(Palette.Cream, 0.55f), dash: new DashStyle(4f, 30f, _time * -0.6f, DashCap.Round, DashSnap.Off));
            }
            for (int i = 0; i < _levels.Length; i++) DrawLevel(i);
            _pen.Sb.FillCircle(SoundAt, 50f, Palette.City.Sky3);
            DrawSoundButton();
            _pen.Sb.End();
        }

        private void DrawLevel(int i) {
            Level level = _levels[i];
            float size = _pop.Value * (_pressed == i && On(i) ? 0.94f : 1f);
            if (size < 0.01f) return;
            if (At(i).Y < -_row || At(i).Y > _height + _row) return;
            Vector2 at = At(i) + new Vector2(0f, MathF.Sin(_time * 1.1f + i * 2f) * 8f);

            _pen.F = new Frame(at, 0f, size * _size);
            Outline(level.Draw);
            level.Draw();

            // The text goes on the other side, where there's room for it.
            float x = Width / 2f - level.Side * 1.02f, y = At(i).Y - 110f;
            Centered(level.Name, x, y, 76f, 500f, Palette.Cream);
            Centered(level.Goal, x, y + 88f, 40f, 500f, Palette.Hex(0xC9C6F2));
            string found = $"{level.Found()} / {level.Count}";
            float w = _font.MeasureString(found, 44f).X;
            _pen.Sb.DrawString(_font, found, new Vector2(x - w * 0.5f + 24f, y + 146f), 44f, level.Won() ? Palette.Hex(0xFFD23F) : Palette.Cream);
            _pen.F = new Frame(new Vector2(x - w * 0.5f - 12f, y + 171f));
            _pen.Circle(0, 0, 21, level.Won() ? Palette.Hex(0xFFD23F) : new Color(Palette.Cream, 0.5f));
            _pen.Circle(0, 0, 15, Palette.City.Sky2);
            if (level.Won()) _pen.Sb.FillStar(_pen.F.Origin, 5, 12f, 6f, Palette.Hex(0xFFD23F), 1f);
        }

        private void Planet() {
            Frame f = _pen.F;
            Ring(2.1f, 0.62f, () => _art.Volcano(1f, true));
            _pen.F = f;
            _pen.Circle(0, 0, _radius, Palette.Green.Crust);
            _pen.Circle(0, 0, _radius - 24, Palette.Green.Mantle);
            _pen.Circle(0, 0, 86, Palette.Green.Deep);
            _pen.Circle(0, 0, 46, Palette.Lava);
            _pen.Circle(0, 0, 29, Palette.LavaHot);
            _pen.Arc(0, 0, -0.45f, 0.75f, _radius - 5, 9, Palette.Leaf);
            Ring(0.62f, 0.62f, () => _art.Tree(_time));
            Ring(0.3f, 0.5f, () => _art.Tree(_time + 1f));
            Ring(-0.02f, 0.7f, () => _art.Tuft(_time));
            _pen.F = f;

            void Ring(float angle, float scale, Action draw) {
                _pen.F = f.Move(MathF.Cos(angle) * _radius, MathF.Sin(angle) * _radius, _quarter - angle, scale);
                draw();
            }
        }
        private void House() {
            Frame f = _pen.F;
            _pen.Circle(0, 0, _radius, _grass);
            _pen.Circle(0, 0, _radius - 24, Palette.Hex(0x40294F));
            _pen.Oval(-70, 40, 26, 13, _grass);
            _pen.Oval(60, -50, 30, 14, _grass);
            _pen.Oval(-30, -90, 20, 10, _grass);
            _pen.F = f.Move(0, _radius + 62, 0f, 1.9f);
            _set.SmallHouse(false);
            _pen.F = f.Move(108, _radius + 100 + MathF.Sin(_time * 2f) * 8f, 0f, 0.62f, true);
            _set.Ghost(_time, 0f);
            _pen.F = f;
        }

        private void Island() {
            Frame f = _pen.F;
            _pen.F = f.Move(34, _radius - 22, 0f, 0.62f);
            _sea.Palm(_time, 0f, 2);
            _pen.F = f;
            _pen.Circle(0, 0, _radius, Palette.Water);
            _pen.Circle(0, 0, _radius - 24, Palette.Hex(0x1F78B4));
            _pen.Circle(0, 0, 90, Palette.Hex(0x1B5C93));
            _pen.Oval(8, _radius - 14, 104, 27, Palette.Hex(0xF3CF8E));
            _pen.Arc(-46, 30, 0.4f, MathF.PI - 0.4f, 26, 4, Palette.WaterLight);
            _pen.Arc(44, -52, 0.4f, MathF.PI - 0.4f, 30, 4, Palette.WaterLight);
            _pen.F = f.Move(-34, _radius - 6, 0f, 0.6f);
            _sea.Crab(_time, 0f);
            _pen.F = f;
        }

        private bool On(int i) => MathF.Abs(Hand.Y - At(i).Y) < _row * 0.48f && Hand.X is > 20f and < Width - 20f;
        private Vector2 At(int i) => new(Width / 2f + _levels[i].Side, _title + 130f + _row * (i + 0.56f) - _scroll);
        /// <summary>How far down it goes.</summary>
        private float Most => MathF.Max(0f, _title + 170f + _row * _levels.Length - _height);

        private record Level(Place Place, string Name, string Goal, float Side, Func<int> Found, int Count, Func<bool> Won, Action Draw);

        private const float _radius = 170f, _side = 255f, _title = 232f, _row = 425f, _size = 0.76f;
        private static readonly Color _grass = Palette.Hex(0x4C6B5A);

        private readonly HouseSprites _set;
        private readonly IslandSprites _sea;
        private readonly EggSprites _eggs;
        private readonly FlightSprites _plane;
        private readonly BottleSprites _bottle;
        private readonly FridgeSprites _fridge;
        private readonly SnoreSprites _snore;
        private readonly MetroSprites _metro;
        private readonly HairSprites _hair;
        private readonly PickleSprites _pickle;
        private readonly SupperSprites _supper;
        private readonly HoneymoonSprites _honeymoon;
        private readonly PartySprites _party;
        private readonly VanitySprites _vanity;
        private readonly RainbowSprites _rainbow;
        private readonly ZooSprites _zoo;
        private readonly PrisonSprites _prison;
        private readonly ParcelSprites _parcel;
        private readonly GardenSprites _garden;
        private readonly JamSprites _jam;
        private readonly MazeSprites _maze;
        private readonly PortraitSprites _portrait;
        private readonly ShadowSprites _shadow;
        private readonly ToothSprites _tooth;
        private readonly Level[] _levels;
        private readonly Vector3[] _stars = new Vector3[130];

        private int _pressed = -1;
        private bool _isHeld, _isDragged;
        private float _from, _oldHand;
        private float _scroll, _speed;
        private float _calm;
        private Spring _pop;
    }
}
