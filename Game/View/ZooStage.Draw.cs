using System;
using Microsoft.Xna.Framework;
using MonoGame.Extended;
using static GameProject.ZooSprites;

namespace GameProject {
    public partial class ZooStage {
        private Color Evening => Color.Lerp(Color.White, Palette.Hex(0x5A60B0), _dusk.Clamped);

        public override void DrawSky(Matrix view) {
            _skyIsOld = false;
            _pen.Sb.Begin(view);
            _pen.Alpha = 1f;
            _pen.F = new Frame(new Vector2(0f, _floor));
            _pen.Light = Evening;
            _pen.Box(0, 2000, 9000, 4200, Palette.Hex(0x8FDCD0));
            _pen.Oval(540, 360, 1300, 700, Palette.Hex(0xA9E6D2));
            _pen.Oval(540, 300, 900, 470, Palette.Hex(0xC9F0D3));
            for (int i = -6; i < 12; i++) _pen.Oval(i * 260 + 60, 170 + i * i % 3 * 34, 230, 180, Palette.Hex(0x86CFAE));
            for (int i = -9; i < 17; i++) _pen.Oval(i * 180 + 20, 90 + i * i % 4 * 20, 150, 110, Palette.Hex(0x66BC95));
            for (int i = -24; i < 44; i++) _pen.Line(i * 62, 0, i * 62, 92, 7, Palette.Hex(0xE8D3A2));
            for (int i = 0; i < 2; i++) _pen.Box(0, 36 + i * 40, 9000, 11, Palette.Hex(0xE8D3A2));
            _pen.Box(0, -38, 9000, 100, Palette.Hex(0x4FA56C));
            _pen.Box(0, 6, 9000, 12, Palette.Hex(0x6CC07F));
            for (int i = -20; i < 36; i++) _pen.Oval(i * 88 + i * i % 5 * 12, -26 - i * i % 3 * 12, 17, 5, Palette.Hex(0x3F8F5F));
            _pen.Light = Color.White;
            _pen.Box(0, -566, 9000, 1000, Palette.Hex(0x1F3440));
            _pen.Sb.End();
        }

        protected override void DrawScene() {
            bool ready = !_scripts.Any;
            float dusk = _dusk.Clamped;
            if (dusk > 0.02f) {
                _pen.F = new Frame(Spot(250f, 860f), 0f, 1.3f * dusk);
                _art.Moon();
            }
            _pen.Light = Evening;
            DrawTree();
            _pen.F = new Frame(Spot(BenchX, 0f));
            _set.Bench();
            _pen.F = new Frame(Spot(StumpX, 0f));
            _set.Stump();
            _pen.F = new Frame(Spot(StumpX, 50f));
            _set.LunchBox();
            _pen.F = new Frame(Spot(CageX, 0f));
            _pen.Box(0, 14, 412, 28, Palette.Hex(0x56508C), 6);
            _pen.Box(0, 220, 400, 410, Palette.Hex(0x5E9E94), 6);
            _pen.Light = Color.White;

            bool isOut = _end is ZooEnding.MakingASplash or ZooEnding.Occupied or ZooEnding.Eek or ZooEnding.SomethingInTheWater || _elephant.X.Value > CageX + 20f;
            DrawPond();
            if (!isOut) DrawElephant();
            DrawKeeper(false);
            _pen.Light = Evening;
            _pen.F = new Frame(Spot(CageX, 0f));
            _set.Bars(_door.Clamped);
            _pen.Light = Color.White;
            if (_shown.Key == KeySpot.Nest || _shown.Key == KeySpot.Bench) DrawKey();
            DrawNest();
            DrawMagpie();
            DrawSloth();
            if (isOut) DrawElephant();
            DrawKeeper(true);
            DrawMouse();
            if (_shown.Key is KeySpot.Belt or KeySpot.Trunk || _end is ZooEnding.HangInThere or ZooEnding.OutOnALimb) DrawKey();
            DrawRipples();
            DrawBubbles(ready);
        }

        private void DrawTree() {
            Color bark = Palette.Hex(0x8A5A44), dark = Palette.Hex(0x6E4536), leaf = Palette.Hex(0x3F9A68), light = Palette.Hex(0x55B47B);
            _pen.F = new Frame(Spot(700f, 0f));
            _pen.Triangle(-70, 0, 70, 0, 0, 300, bark, 12);
            _pen.Line(0, 20, 0, 860, 34, bark);
            _pen.Line(0, 560, 262, BranchY + 4, 17, bark);
            if (_end != ZooEnding.OutOnALimb) _pen.Line(0, 500, -250, NestY - 2, 17, bark);
            else {
                _pen.Line(0, 500, -60, 516, 17, bark);
                _pen.Triangle(-70, 530, -66, 504, -92, 524, Palette.Hex(0xE0A877), 2);
                _pen.Line(-330, 16, -150, 30, 16, bark);
            }
            for (int i = 0; i < 4; i++) _pen.Line(-10 + i % 2 * 18, 120 + i * 90, -10 + i % 2 * 18, 160 + i * 90, 4, dark);
            float sway = MathF.Sin(_time * 0.8f) * 5f;
            (float X, float Y, float R)[] crown = [(-150, 850, 120), (150, 850, 125), (-30, 930, 150), (250, 790, 90), (-245, 800, 78), (0, 800, 120)];
            foreach (var (x, y, r) in crown) _pen.Circle(x + sway, y, r, leaf);
            foreach (var (x, y, r) in crown) _pen.Circle(x - 22 + sway, y + 26, r * 0.62f, light);
        }
        private void DrawNest() {
            if (_end == ZooEnding.KeyIngredient) return;
            bool fell = _end == ZooEnding.OutOnALimb;
            _pen.F = fell ? _keeper.Frame(_floor, 1.6f).Move(0, 138, 0.1f, 0.62f) : new Frame(Spot(NestX, NestY));
            _set.Nest();
        }
        private void DrawKey() {
            if (_end is ZooEnding.KeyIngredient or ZooEnding.Takeaway) return;
            _pen.F = _key.Frame(_floor, 0.92f);
            if (_end == null) Outline(_set.Key, Palette.Hex(0x8A5A1E));
            _set.Key();
        }
        private void Outline(Action draw, Color color) {
            _pen.BeginOutline(4f, color);
            draw();
            _pen.EndOutline();
        }

        private void DrawPond() {
            _pen.Light = Evening;
            _pen.F = new Frame(Spot(PondX, 8f));
            _pen.Oval(0, 4, 168, 46, Palette.Hex(0xE8D3A2));
            _pen.Oval(0, 4, 152, 36, Palette.Water);
            _pen.Light = Color.White;
        }
        /// <summary>Whoever is in the water only shows from the water up.</summary>
        private void InWater(bool wet, Action draw) {
            if (!wet) {
                draw();
                return;
            }
            _pen.Sb.PushClip(new RectangleF(-4000f, _floor - 4000f, 9000f, 3984f), 0f);
            draw();
            _pen.Sb.PopClip();
        }
        private void DrawRipples() {
            void Ripple(float x, float r) {
                _pen.F = new Frame(Spot(x, 16f));
                for (int i = -1; i <= 1; i += 2) _pen.Oval(i * r * 0.5f, 0, r * 0.5f, 7 + MathF.Sin(_time * 3f + i), Palette.WaterLight);
            }
            if (_end is ZooEnding.MakingASplash or ZooEnding.Occupied) Ripple(PondX - 14f, 146f);
            else if (_shown.Keeper == Thought.Bath && _keeper.Y.Value < 10f) Ripple(_keeper.X.Value, 62f);
            if (_end == ZooEnding.GreatMinds) Ripple(972f, 70f);
            if (_shown.Mouse == Thought.Bath && _mouse.Y.Value < 20f) Ripple(_mouse.X.Value, 32f);
            if (_shown.Magpie == Thought.Bath && _magpie.Y.Value < 24f) Ripple(_magpie.X.Value, 40f);
        }

        private void DrawElephant() {
            Mood mood = _end switch {
                ZooEnding.MakingASplash or ZooEnding.BigCrush => Mood.Happy,
                ZooEnding.Eek or ZooEnding.SomethingInTheWater => Mood.Scared,
                ZooEnding.KeyIngredient => Mood.Happy,
                ZooEnding.SleepingGiant or ZooEnding.ClosingTime => Mood.Asleep,
                _ => _shown.Elephant switch { Thought.Nap => Mood.Asleep, Thought.Love => Mood.InLove, Thought.Lunch => Mood.Chewing, Thought.Shiny => Mood.Greedy, _ => Mood.Calm },
            };
            float shiver = mood == Mood.Scared ? MathF.Sin(_time * 50f) * 3f : 0f;
            Vector2 tip = new(_tip.X.Value + (_scripts.Any ? 0f : MathF.Sin(_time * 1.5f) * 12f), _tip.Y.Value);
            InWater(_elephant.X.Value > WadeX - 40f && _elephant.Y.Value < 30f || _end == ZooEnding.SleepingGiant, () => {
                _pen.F = new Frame(_elephant.At(_floor) + new Vector2(shiver, -Poked(Head.Elephant, 20f)));
                _set.Elephant(_time, mood, tip, _walks ? 1f : 0f, _end == ZooEnding.KeyIngredient);
            });
            if (mood == Mood.Asleep) Zeds(Spot(CageX + 150f, 470f), 2.2f);
        }
        private void Zeds(Vector2 at, float size) {
            for (int i = 0; i < 3; i++) {
                float p = (_time * 0.45f + i / 3f) % 1f;
                _pen.F = new Frame(at + new Vector2(p * 46f, -p * 110f), 0f, size * (0.5f + p * 0.7f));
                _pen.Alpha = MathF.Sin(p * MathF.PI);
                _art.Zed(1f, _dusk.Value > 0.5f ? Palette.Cream : Palette.Hex(0x5B4C9E));
            }
            _pen.Alpha = 1f;
        }

        private void DrawKeeper(bool front) {
            bool rides = _end == ZooEnding.Occupied, bathes = _shown.Keeper == Thought.Bath;
            if (front != (rides || _end is ZooEnding.NiceTry or ZooEnding.BigCrush or ZooEnding.Takeaway or ZooEnding.OutOnALimb or ZooEnding.GreatMinds || _keeper.X.Value < BenchX - 20f)) return;
            if (!front && _shown.Key != KeySpot.Belt && bathes || rides) {
                _pen.F = new Frame(Spot(BenchX + 20f, 92f));
                _set.Clothes();
            }
            bool asleep = _shown.Keeper == Thought.Nap || _end == ZooEnding.ClosingTime;
            Mood mood = asleep ? Mood.Asleep : Mood.Calm;
            bool runs = _end == ZooEnding.Takeaway, upset = runs || rides || _end is ZooEnding.BigCrush;
            bool faces = _end is ZooEnding.NiceTry or ZooEnding.BigCrush;
            InWater(bathes && !rides && _keeper.X.Value > PondX - 90f, () => {
                _pen.F = _keeper.Frame(_floor, 1.6f, faces).Move(0, Poked(Head.Keeper, 10f) + (bathes ? MathF.Sin(_time * 2f) * 3f : 0f));
                _set.Keeper(_time, mood, bathes, runs ? 1f : 0f, upset ? 1f : 0f);
            });
            if (_shown.Keeper == Thought.Lunch && _end is not (ZooEnding.Takeaway or ZooEnding.NiceTry or ZooEnding.ClosingTime)) {
                float bite = MathF.Max(0f, MathF.Sin(_time * 1.7f)) * 26f;
                _pen.F = _keeper.Frame(_floor, 1.6f).Move(42, 62 + bite, 0f, 0.46f);
                _set.Sandwich();
            }
            if (asleep) Zeds(_end == ZooEnding.ClosingTime ? Spot(BenchX + 20f, 250f) : Spot(BenchX - 90f, 190f), 1.3f);
        }

        private void DrawMagpie() {
            bool flies = _flies || _end is ZooEnding.Takeaway or ZooEnding.OutOnALimb;
            Mood mood = _end switch {
                ZooEnding.KeyIngredient or ZooEnding.HangInThere or ZooEnding.OutOnALimb => Mood.Cross,
                ZooEnding.ClosingTime => Mood.Asleep,
                _ => MoodOf(_shown.Magpie),
            };
            _pen.F = _magpie.Frame(_floor, 1.15f, _end == ZooEnding.Takeaway || _shown.Magpie == Thought.Lunch).Move(0, Poked(Head.Magpie) + (flies ? MathF.Sin(_time * 9f) * 8f : 0f));
            Frame f = _pen.F;
            if (_end == ZooEnding.Takeaway) {
                _pen.F = f.Move(-4, -44, 0f, 0.8f);
                _set.Sandwich();
                _pen.F = f;
            }
            _set.Magpie(_time, mood, flies ? 1f : 0f);
            if (mood == Mood.Asleep) Zeds(Spot(PerchX - 20f, PerchY + 90f), 1f);
        }
        private static Mood MoodOf(Thought thought) => thought switch {
            Thought.Nap => Mood.Asleep,
            Thought.Love => Mood.InLove,
            Thought.Lunch => Mood.Chewing,
            Thought.Bath => Mood.Happy,
            _ => Mood.Greedy,
        };

        private void DrawSloth() {
            Mood mood = _end == ZooEnding.ClosingTime ? Mood.Asleep : _shown.Sloth == Thought.Shiny && _end == ZooEnding.HangInThere ? Mood.Happy : MoodOf(_shown.Sloth);
            _pen.F = _sloth.Frame(_floor, 1.1f).Move(0, Poked(Head.Sloth, 9f));
            _set.Sloth(_time, mood, _shown.Sloth == Thought.Bath);
            if (mood == Mood.Asleep) Zeds(Spot(SlothX - 90f, 590f), 1.1f);
        }
        private void DrawMouse() {
            bool isOut = _end is ZooEnding.Eek;
            Mood mood = _end == ZooEnding.ClosingTime ? Mood.Asleep : MoodOf(_shown.Mouse);
            bool bathes = _shown.Mouse == Thought.Bath;
            InWater(bathes && _mouse.X.Value > 770f, () => {
                _pen.F = _mouse.Frame(_floor, 0.98f, _shown.Mouse == Thought.Lunch).Move(0, Poked(Head.Mouse) + (bathes ? MathF.Sin(_time * 2.6f) * 3f - 14f : 0f));
                Frame f = _pen.F;
                _set.Mouse(_time, mood, bathes);
                if (_shown.Mouse == Thought.Love) {
                    _pen.F = f.Move(-30, 12, -0.25f, 1.1f);
                    _set.Flower();
                }
            });
            if (mood == Mood.Asleep) Zeds(Spot(DoorX + 6f, 90f), 0.9f);
            if (isOut) Zing(Spot(_mouse.X.Value, 130f));
        }
        private void Zing(Vector2 at) {
            _pen.F = new Frame(at);
            for (int i = -1; i <= 1; i++) _pen.Line(i * 20, 0, i * 30, 20, 4, Palette.Cream);
        }

        private void DrawBubbles(bool ready) {
            bool lost = _end == ZooEnding.ForgetIt;
            if (_end != null && !lost) return;
            for (int i = 0; i < Heads; i++) {
                var head = (Head)i;
                float size = MathF.Max(0.05f, _grown[i].Value), pull = 0f;
                foreach (Notion move in _copies[i]) pull = MathF.Max(pull, Tug(move));
                Vector2 at = _bubbles[i].At(_floor) - new Vector2(0f, 12f * pull + 4f * MathF.Sin(_time * 1.6f + i * 2f)), to = HeadOf(head) - at;
                Color cloud = Palette.Cream;
                for (int k = 0; k < 2; k++) {
                    float p = k == 0 ? 0.66f : 0.86f;
                    _pen.F = new Frame(at + to * p);
                    _pen.Circle(0, 0, (k == 0 ? 15 : 9) * size, cloud);
                }
                _pen.F = new Frame(at, 0f, size);
                Thought thought = _shown.In(head);
                Usable(ready && !lost, () => {
                    for (int k = 0; k < 7; k++) _pen.Circle(MathF.Cos(k * 0.8976f) * 38, MathF.Sin(k * 0.8976f) * 34, 27, cloud);
                    _pen.Circle(0, 0, 46, cloud);
                });
                if (lost) {
                    _pen.Arc(0, 12, -0.9f, MathF.PI, 18, 6, Palette.Ink);
                    _pen.Line(9, -2, 0, -14, 6, Palette.Ink);
                    _pen.Circle(0, -32, 7, Palette.Ink);
                } else _set.Icon(thought);
            }
        }
        private Vector2 HeadOf(Head head) => head switch {
            Head.Keeper => _shown.Keeper == Thought.Nap ? Spot(_keeper.X.Value - 190f, _keeper.Y.Value + 40f) : Spot(_keeper.X.Value, _keeper.Y.Value + 250f),
            Head.Magpie => Spot(_magpie.X.Value - 30f, _magpie.Y.Value + 110f),
            Head.Elephant => Spot(_elephant.X.Value + 60f, 350f),
            Head.Sloth => Spot(_sloth.X.Value + 40f, _sloth.Y.Value - 90f),
            _ => Spot(_mouse.X.Value, _mouse.Y.Value + 92f),
        };
        private static readonly Notion[][] _copies = [.. Array.ConvertAll(Enum.GetValues<Head>(), h => Array.FindAll(Zoo.Moves, m => Zoo.From(m) == h))];
    }
}
