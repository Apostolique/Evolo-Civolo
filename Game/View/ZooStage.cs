using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>A zoo where thoughts can be copied from one head to another. The rules live in <see cref="Zoo"/>.</summary>
    public partial class ZooStage : PuzzleStage<Zoo, Notion, ZooEnding> {
        public ZooStage(Kit kit) : base(kit, kit.Save.Zoo, Zoo.New) {
            _set = new ZooSprites(_pen, _art);
            _keeper = Add();
            _magpie = Add();
            _elephant = Add();
            _sloth = Add();
            _mouse = Add();
            _key = Add();
            _tip = Add();
            _door = Add(50f, 11f);
            _dusk = Add(18f, 9f);
            for (int i = 0; i < Heads; i++) {
                _bubbles[i] = Add();
                _grown[i] = Add(190f, 13f);
            }

            var grips = new Grip[Heads * 2];
            for (int i = 0; i < Heads; i++) {
                var head = (Head)i;
                var drops = new Notion[Heads - 1];
                for (int k = 0, n = 0; k < Heads; k++) if (k != i) drops[n++] = Zoo.Copy(head, (Head)k);
                // The hint only shows how it's done. This one doesn't ruin anything.
                Head toward = head is Head.Keeper or Head.Mouse ? Head.Sloth : Head.Mouse;
                grips[i] = new Grip {
                    At = () => _bubbles[(int)head].At(_floor), Half = new Vector2(66f, 66f), Drops = drops, Hint = Zoo.Copy(head, toward),
                    Draw = () => { _pen.Circle(0, 0, 54, Palette.Cream); _set.Icon(_shown.In(head)); },
                    Finger = p => Vector2.Lerp(_bubbles[(int)head].At(_floor), Target(Zoo.Copy(head, toward)).At, p),
                };
                grips[Heads + i] = new Grip { At = () => BodyOf(head), Half = head == Head.Elephant ? new Vector2(180f, 170f) : head == Head.Keeper ? new Vector2(80f, 120f) : new Vector2(62f, 66f), Tap = () => Greet(head) };
            }
            Begin(grips);
        }
        private void Greet(Head head) {
            Poke(head);
            switch (head) {
                case Head.Elephant: _sounds.Horn(); break;
                case Head.Magpie: _sounds.Quack(); break;
                case Head.Mouse: _sounds.Beep(0.9f); break;
                case Head.Sloth: _sounds.Boo(); break;
                default: _sounds.Pop(-0.3f); break;
            }
        }
        private Thing ThingOf(Head head) => head switch {
            Head.Keeper => _keeper,
            Head.Magpie => _magpie,
            Head.Elephant => _elephant,
            Head.Sloth => _sloth,
            _ => _mouse,
        };
        private Vector2 BodyOf(Head head) => ThingOf(head).At(_floor) - head switch {
            Head.Keeper => _shown.Keeper == Thought.Nap ? new Vector2(95f, 10f) : new Vector2(0f, 110f),
            Head.Magpie => new Vector2(-4f, 46f),
            Head.Elephant => new Vector2(0f, 180f),
            Head.Sloth => new Vector2(14f, -80f),
            _ => new Vector2(0f, 44f),
        };

        protected override void Settle() {
            Pose(_shown);
            switch (_end) {
                case ZooEnding.MakingASplash:
                    _elephant.Go(WadeX, -46f);
                    _tip.Go(196f, 400f);
                    _magpie.Go(PerchX, PerchY);
                    break;
                case ZooEnding.Eek or ZooEnding.SomethingInTheWater:
                    _elephant.Go(CageX, 456f);
                    _tip.Go(240f, 300f);
                    break;
                case ZooEnding.Occupied:
                    _elephant.Go(WadeX, -46f);
                    _keeper.Go(WadeX - 46f, 232f);
                    _tip.Go(236f, 120f);
                    break;
                case ZooEnding.NiceTry:
                    _keeper.Go(482f, 0f);
                    _door.Target = 0f;
                    _key.Go(520f, 108f, -0.5f);
                    break;
                case ZooEnding.KeyIngredient:
                    _tip.Go(214f, 178f);
                    break;
                case ZooEnding.SleepingGiant:
                    _elephant.Go(CageX, -74f);
                    _tip.Go(250f, 92f);
                    break;
                case ZooEnding.BigCrush:
                    _keeper.Go(436f, 54f, -0.12f);
                    _tip.Go(228f, 116f);
                    _key.Go(560f, 4f, 0.2f);
                    break;
                case ZooEnding.Takeaway:
                    _magpie.Go(900f, 720f);
                    _keeper.Go(1010f, 0f, 0.1f);
                    break;
                case ZooEnding.HangInThere:
                    _sloth.Go(570f, 572f);
                    _magpie.Go(330f, 458f);
                    _key.Go(566f, 486f, 0.3f);
                    break;
                case ZooEnding.OutOnALimb:
                    _keeper.Go(478f, 0f, -0.06f);
                    _magpie.Go(640f, 760f);
                    _key.Go(560f, 4f, 0.2f);
                    break;
                case ZooEnding.GreatMinds:
                    _sloth.Go(972f, 46f, MathF.PI);
                    _keeper.Go(884f, -44f);
                    _mouse.Go(806f, -4f);
                    _tip.Go(240f, 190f);
                    break;
            }
            _dusk.Target = _end == ZooEnding.ClosingTime ? 1f : 0f;
        }
        /// <summary>Everyone goes where their thought takes them.</summary>
        private void Pose(Zoo s) {
            switch (s.Keeper) {
                case Thought.Bath: _keeper.Go(PondX, -44f); break;
                case Thought.Nap: _keeper.Go(BenchX + 104f, 112f, -MathF.PI / 2f); break;
                default: _keeper.Go(BenchX - 6f, 8f); break;
            }
            if (s.Magpie == Thought.Bath) _magpie.Go(1034f, 10f);
            else _magpie.Go(PerchX, PerchY);
            _elephant.Go(CageX, 0f);
            _sloth.Go(SlothX, BranchY - (s.Sloth == Thought.Bath ? 34f : 0f));
            if (s.Mouse == Thought.Lunch) _mouse.Go(StumpX - 4f, 92f);
            else if (s.Mouse == Thought.Bath) _mouse.Go(832f, 2f);
            else _mouse.Go(DoorX, 0f);
            _tip.Go(s.Elephant == Thought.Lunch ? 210f : 230f, s.Elephant switch { Thought.Lunch => 170f, Thought.Nap => 30f, Thought.Shiny => 150f, _ => 92f });
            switch (s.Key) {
                case KeySpot.Belt: _key.Go(_keeper.X.Target + (s.Keeper == Thought.Nap ? -120f : 34f), s.Keeper == Thought.Nap ? 150f : 74f, s.Keeper == Thought.Shiny ? -0.6f : 1.2f); break;
                case KeySpot.Bench: _key.Go(BenchX + 20f, 168f); break;
                case KeySpot.Nest: _key.Go(NestX + 6f, NestY + 26f, -0.4f); break;
                default: _key.Go(CageX + 236f, 82f, 1.2f); break;
            }
            _door.Target = s.IsOpen ? 1f : 0f;
            for (int i = 0; i < Heads; i++) {
                Vector2 at = BubbleFor(s, (Head)i);
                _bubbles[i].Go(at.X, at.Y);
                _grown[i].Target = 1f;
            }
        }
        private static Vector2 BubbleFor(Zoo s, Head head) => head switch {
            Head.Keeper => s.Keeper switch { Thought.Bath => new(924f, 342f), Thought.Nap => new(560f, 338f), _ => new(616f, 398f) },
            Head.Magpie => s.Magpie == Thought.Bath ? new(1012f, 204f) : new(572f, 790f),
            Head.Elephant => new(136f, 580f),
            Head.Sloth => new(1000f, 592f),
            _ => s.Mouse switch { Thought.Lunch => new(776f, 274f), Thought.Bath => new(806f, 200f), _ => new(476f, 208f) },
        };

        protected override void Trail(float dt) {
            if (_dusk.Moving) _skyIsOld = true;
            switch (_end) {
                case ZooEnding.MakingASplash:
                    for (int i = 0; i < Times(40f, dt); i++) _particles.Add(_elephant.Frame(_floor).At(_tip.X.Value, _tip.Y.Value), new Vector2(Particles.Range(-330f, 130f), Particles.Range(-560f, -320f)), 1.5f, 9f, i % 2 == 0 ? Palette.Water : Palette.WaterLight, 800f);
                    break;
                case ZooEnding.BigCrush:
                    for (int i = 0; i < Times(5f, dt); i++) _particles.Add(Spot(Particles.Range(390f, 480f), 250f), new Vector2(Particles.Range(-40f, 40f), -160f), 1.5f, 11f, Palette.Hex(0xF2607E));
                    break;
            }
            if (_shown.Keeper == Thought.Bath && _end == null) for (int i = 0; i < Times(2f, dt); i++) _particles.Add(Spot(PondX + Particles.Range(-70f, 70f), 120f), new Vector2(Particles.Range(-20f, 20f), -70f), 1.6f, 7f, Palette.Ice);
        }

        protected override (Vector2 At, float Radius) Target(Notion move) {
            Head to = Zoo.To(move);
            Vector2 body = BodyOf(to), bubble = _bubbles[(int)to].At(_floor);
            return (Vector2.Lerp(body, bubble, 0.4f), to switch { Head.Elephant => 150f, Head.Keeper => 104f, Head.Mouse => 74f, _ => 92f });
        }
        private Vector2 Spot(float x, float height) => new(x, _floor - height);
        private const int Heads = 5;
        private const float CageX = 210f, DoorX = 470f, NestX = 462f, NestY = 560f, PerchX = 604f, PerchY = 590f, BenchX = 612f, StumpX = 782f, SlothX = 884f, BranchY = 650f, PondX = 932f, WadeX = 856f;

        protected override string Title => "SECOND THOUGHTS";
        protected override string Goal => "She wants a bath. Drag a thought to copy it.";
        protected override float Pause(ZooEnding ending) => ending == ZooEnding.MakingASplash ? 2f : 1.4f;
        protected override ZooEnding? End(Zoo state) => state.End;
        protected override bool CanUse(Zoo state, Notion move) => state.CanUse(move);
        protected override bool IsGood(ZooEnding ending) => ending == ZooEnding.MakingASplash;
        protected override (string Name, string Line) Text(ZooEnding ending) => (ZooEndings.Name(ending), ZooEndings.Line(ending));
        protected override Color ColorOf(Notion move) => Zoo.From(move) switch {
            Head.Keeper => Palette.Hex(0xF2C14E),
            Head.Magpie => Palette.Hex(0x8FD0EA),
            Head.Elephant => Palette.Hex(0xF5B7D0),
            Head.Sloth => Palette.Hex(0x9ED9B0),
            _ => Palette.Hex(0xC9B8F0),
        };
        protected override void Icon(Notion move) => _set.Icon(move);
        protected override void Icon(ZooEnding ending) => _set.Icon(ending);
        protected override void Broken() {
            _pen.Circle(0, 0, 50, Palette.Cream);
            _pen.Circle(0, 0, 44, Palette.Hex(0xF5B7D0));
            Frame f = _pen.F;
            _pen.F = f.Move(0, 4, 0, 1.3f);
            _set.Face(Head.Elephant);
            _pen.F = f;
        }

        private readonly ZooSprites _set;
        private readonly Thing _keeper, _magpie, _elephant, _sloth, _mouse, _key;
        /// <summary>The end of her trunk, from where she stands.</summary>
        private readonly Thing _tip;
        private readonly Soft _door, _dusk;
        private readonly Thing[] _bubbles = new Thing[Heads];
        private readonly Soft[] _grown = new Soft[Heads];
    }
}
