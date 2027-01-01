using System;
using Apos.Shapes;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class BottleStage {
        public override void DrawSky(Matrix view) {
            _skyIsOld = false;
            Era sky = Era.Lerp(_night, _morning, MathHelper.Clamp(_dawn.Value, 0f, 1f));
            float dark = 1f - MathHelper.Clamp(_dawn.Value, 0f, 1f);

            _pen.Sb.Begin(view);
            _pen.F = new Frame(new Vector2(Width / 2f, _table - 60f));
            _pen.Alpha = 1f;
            _pen.Circle(0, 0, 4000f, sky.Sky4);
            _pen.Circle(0, 0, 1260f, sky.Sky3);
            _pen.Circle(0, 0, 970f, sky.Sky2);
            _pen.Circle(0, 0, 700f, sky.Sky1);
            _pen.Circle(0, 0, 440f, sky.Sky0);
            if (dark > 0.02f) {
                foreach (Vector3 s in _stars) _pen.Sb.FillCircle(new Vector2(s.X, s.Y), s.Z, new Color(Palette.Cream, 0.7f * dark));
            }
            _pen.Sb.End();
        }

        public override void Draw(Matrix view) {
            Vector2 shake = _shake < 0.3f ? Vector2.Zero : new Vector2(MathF.Sin(_time * 71f), MathF.Cos(_time * 83f)) * _shake;
            float size = MathF.Max(0.001f, _pop.Value);
            Matrix pop =
                Matrix.CreateTranslation(-Width / 2f, -_table, 0f) *
                Matrix.CreateScale(size, size, 1f) *
                Matrix.CreateTranslation(Width / 2f + shake.X, _table + shake.Y, 0f);

            _pen.Alpha = 1f;
            _pen.Sb.Begin(view);
            DrawBackground();
            _pen.Sb.End();

            _pen.Sb.Begin(pop * view);
            DrawEveryone();
            _pen.Sb.End();

            _pen.Sb.Begin(view);
            if (_inFront) DrawBottle();
            _particles.Draw(_pen);
            DrawHeld();
            DrawFinger();
            _pen.Sb.End();

            _pen.Sb.Begin(view);
            DrawInterface();
            _pen.Sb.End();
        }

        private void DrawBackground() {
            float light = MathHelper.Clamp(_dawn.Value, 0f, 1f);
            Color far = Color.Lerp(Palette.Hex(0x1F4A5C), Palette.Hex(0x5E8F73), light), close = Color.Lerp(Palette.Hex(0x173A49), Palette.Hex(0x3F7A62), light);

            if (light > 0.02f) {
                _pen.F = new Frame(new Vector2(820f, _table - 120f - 330f * light), 0f, 1.1f);
                _art.Sun(_time, 1f, 0f);
            }
            if (_near.Value < 0.98f) DrawMoon(MoonAt, 0.88f);

            // What the moon still has to go through.
            if (_end == null && _run.Moves.Count > 0) {
                float now = _moon.Value;
                for (int i = (int)now + 1; i < Bottle.Length; i++) {
                    float keep = _moon.Value;
                    _moon.Value = i;
                    Vector2 at = MoonAt;
                    _moon.Value = keep;
                    if (Vector2.Distance(at, MoonAt) > 100f) _pen.Sb.FillCircle(at, 5f, new Color(Palette.Cream, 0.55f));
                }
            }

            _pen.Sb.FillEllipse(new Vector2(180f, _table + 180f), 900f, 400f, far);
            _pen.Sb.FillEllipse(new Vector2(1150f, _table + 160f), 760f, 430f, close);
            _pen.Sb.FillEllipse(new Vector2(-700f, _table + 160f), 700f, 420f, close);
            for (int i = 0; i < 9; i++) {
                float x = 700f + i * 97f, y = _table - 150f - 105f * MathF.Sqrt(MathF.Max(0f, 1f - MathF.Pow((x - 1150f) / 760f, 2f)));
                _pen.F = new Frame(new Vector2(x, y), 0f, 0.9f + i % 3 * 0.25f);
                _pen.Triangle(-26, 0, 26, 0, 0, 92, close, 5);
            }

            _pen.Sb.FillRectangle(new Vector2(-4000f, _table), new Vector2(9000f, 4000f), Palette.Hex(0x4A2440));
            _pen.Sb.FillRectangle(new Vector2(-4000f, _table), new Vector2(9000f, 84f), Palette.Hex(0xB5653F));
            _pen.Sb.FillRectangle(new Vector2(-4000f, _table), new Vector2(9000f, 8f), Palette.Hex(0xE09458));
            _pen.Sb.FillRectangle(new Vector2(-4000f, _table + 84f), new Vector2(9000f, 14f), Palette.Hex(0x7E3C3A));
            for (int i = -9; i < 14; i++) _pen.Sb.FillLine(new Vector2(i * 290f, _table + 34f + i * i % 3 * 14f), new Vector2(i * 290f + 130f, _table + 34f + i * i % 3 * 14f), 2.5f, Palette.Hex(0x9C5136));
        }
        private void DrawMoon(Vector2 at, float size) {
            float hop = _poked == Who.Moon ? Hop(_pokeTime / 0.4f) * 16f : 0f;
            _pen.Sb.FillCircle(at, size * 128f, new Color(Palette.Hex(0xFFF0BF), 0.13f));
            _pen.F = new Frame(at - new Vector2(0f, hop), 0f, size);
            _set.Moon(_time, _capInMoon ? 1f : 0f);
            if (!_capInMoon) return;
            _pen.F = _pen.F.Move(-30f, 14f, 0.5f, 0.62f);
            _set.Cap(0f);
        }

        private void DrawEveryone() {
            if (_near.Value > 0.01f) {
                DrawMoon(Vector2.Lerp(MoonAt, MoonClose, Smooth(MathHelper.Clamp(_near.Value, 0f, 1f))), 0.88f + 1.55f * _near.Value);
                if (_end == BottleEnding.OneSmallSlime) {
                    _pen.F = new Frame(new Vector2(MoonClose.X + 42f, MoonClose.Y - 240f), 0.06f, 1.25f);
                    _set.Flag(_time);
                }
            }

            BottleSprites.FlowerMood mood = _end switch {
                BottleEnding.Heartburn => BottleSprites.FlowerMood.Ill,
                BottleEnding.Butterfingers or BottleEnding.Pop => BottleSprites.FlowerMood.Oops,
                BottleEnding.OneSmallSlime or BottleEnding.Beanstalk => BottleSprites.FlowerMood.Proud,
                _ => _shown.Flower == 0 ? BottleSprites.FlowerMood.Thirsty : _shown.Flower == 1 ? BottleSprites.FlowerMood.Happy : BottleSprites.FlowerMood.Proud,
            };
            bool hugs = _shown.IsHeld && !_shown.Won && _end != BottleEnding.JetWash && _end != BottleEnding.ShortTrip && _jet <= 0f;
            float hop = _poked == Who.Flower ? Hop(_pokeTime / 0.4f) * 0.12f : 0f;
            _pen.F = new Frame(new Vector2(FlowerX, _table - 118f), 0f, 1f + hop);
            _set.Flower(_time, _flower.Value, hugs ? 1f : 0f, mood, _more.Value);
            _pen.F = new Frame(new Vector2(FlowerX, _table));
            _set.Pot();
            if (_shown.Flower == 0 && _end == null) Thirst();

            DrawCat();
            if (!_inFront) DrawBottle();
            if (_end == BottleEnding.FindersKeepers) {
                _pen.F = new Frame(new Vector2(CatX, _table));
                _set.CatArms();
            }
            if (hugs) {
                _pen.F = new Frame(new Vector2(FlowerX, _table - 118f));
                _set.Arms(94f, _time);
            }
            if (_foam.Value > 0.01f) {
                _pen.F = new Frame(new Vector2(StandX, _table - 8f));
                _set.Foam(_time, 250f * _foam.Value, 230f * _foam.Value);
                _pen.F = new Frame(new Vector2(StandX - 210f, _table - 4f), 0f, 0.8f);
                _set.Foam(_time + 2f, 150f * _foam.Value, 90f * _foam.Value);
            }
            DrawSnail();
            DrawCapAndTablet();
        }

        /// <summary>The flower has one thing on its mind.</summary>
        private void Thirst() {
            float p = _time * 0.35f % 1f, a = MathF.Min(1f, MathF.Min(p, 1f - p) * 6f);
            _pen.Alpha = a;
            _pen.F = new Frame(FlowerHead + new Vector2(-30f, -112f + MathF.Sin(_time * 2f) * 5f));
            _pen.Circle(0, 0, 44, Palette.Cream);
            _pen.Circle(14, -52, 10, Palette.Cream);
            _pen.Circle(0, -6, 17, Palette.Water);
            _pen.Triangle(-14, 2, 14, 2, 0, 27, Palette.Water, 2);
            _pen.Alpha = 1f;
        }

        private void DrawCat() {
            float hop = _poked == Who.Cat ? Hop(_pokeTime / 0.35f) * 12f : 0f;
            _pen.F = new Frame(new Vector2(CatX, _table - hop));
            if (_catIsUp) {
                _set.CatAwake(_time, MathHelper.Clamp(_anger.Value, 0f, 1.2f));
                if (_paw > 0f) _set.CatSwipe(MathHelper.Clamp(_paw, 0f, 1f));
                for (int i = 0; i < 3; i++) {
                    float p = (_time * 0.8f + i * 0.33f) % 1f;
                    _art.Drop(-50 + i * 48, 150 - p * 130, 11f * (1f - p * 0.5f));
                }
            } else if (_end == BottleEnding.FindersKeepers) {
                _set.CatHugging(_time);
            } else {
                _set.CatAsleep(_time);
                Zeds(new Vector2(CatX - 60f, _table - 118f));
            }
        }

        private void DrawBottle() {
            if (_hidden) return;
            Frame b = Body;
            float squash = _jolt * MathF.Sin(_time * 45f) * 0.03f;
            b = new Frame(b.Origin, b.Rotation + squash, b.Scale);
            float fizz = _shown.Fizzes && _water.Value > 0.05f ? 0.25f + 0.75f * _shown.Pressure / Bottle.Burst : 0f;
            bool usable = Usable;

            _pen.F = b;
            if (usable) Outline(() => {
                _set.Bottle(_time, _water.Value, _slosh.Value, _bulge.Value, fizz);
                if (!_shown.IsOpen) Lid();
            });
            _pen.F = b;
            _set.Bottle(_time, _water.Value, _slosh.Value, _bulge.Value, fizz);
            if (!_shown.IsOpen) Lid();
            if (_dropping >= 0f) {
                _pen.F = b.Move(0f, BottleSprites.Mouth + 60f - 230f * _dropping, _dropping * 4f, 0.8f);
                _set.Tablet(_time);
            }

            void Lid() {
                float turn = MathF.Abs(_capTurn.Value);
                _pen.F = b.Move(0f, BottleSprites.Mouth + MathF.Min(18f, turn * 5f), MathF.Sin(_capTurn.Value * 2f) * 0.05f);
                _set.Cap(_capTurn.Value);
            }
        }

        private void DrawSnail() {
            var (at, rotation, flip, size) = SnailPose;
            bool crawls = MathF.Abs(_climbTo - _climb) > 0.01f;
            BottleSprites.SnailMood mood = _dizzy > 0f || _end is BottleEnding.JetWash or BottleEnding.ShortTrip or BottleEnding.Pop ? BottleSprites.SnailMood.Dizzy
                : _end is BottleEnding.OneSmallSlime or BottleEnding.SkinnyDip or BottleEnding.BubbleBath or BottleEnding.SelfPropelled ? BottleSprites.SnailMood.Happy
                : BottleSprites.SnailMood.Keen;
            float hop = _poked == Who.Snail ? Hop(_pokeTime / 0.3f) * 14f : 0f;
            _pen.F = new Frame(at, rotation, size, flip).Move(0f, hop);
            _set.Snail(_time, crawls || _end == BottleEnding.SelfPropelled ? 1f : 0f, mood);
            if (_end == BottleEnding.JetWash) {
                _pen.F = new Frame(at - new Vector2(10f, 64f), 0f, 0.42f);
                _set.Foam(_time, 74f, 60f);
            } else if (mood == BottleSprites.SnailMood.Dizzy) {
                for (int i = 0; i < 3; i++) {
                    float a = _time * 4f + i * MathF.Tau / 3f;
                    Vector2 star = _pen.F.At(50f + MathF.Cos(a) * 34f, 104f + MathF.Sin(a) * 9f);
                    _pen.Sb.FillStar(star, 5, 11f, 5f, Palette.LavaHot, 1f);
                }
            } else if (_sinceMove > 3f && _end == null && _calm > 2f && _calm % 9f < 3.2f) {
                Dream(at, size);
            }
        }
        /// <summary>What the snail is thinking about.</summary>
        private void Dream(Vector2 at, float size) {
            float p = _calm % 9f, a = MathHelper.Clamp(MathF.Min(p - 0f, 3.2f - p) * 4f, 0f, 1f);
            var spot = new Vector2(MathHelper.Clamp(at.X - 20f, 90f, 990f), at.Y - 158f);
            _pen.Alpha = a;
            _pen.F = new Frame(spot);
            _pen.Circle(0, 0, 46, Palette.Cream);
            _pen.Circle(10, -54, 9, Palette.Cream);
            _pen.Circle(0, 0, 38, Palette.Hex(0x2B4488));
            _pen.F = new Frame(spot, 0f, 0.26f);
            _set.Moon(_time, 0f);
            _pen.Alpha = 1f;
        }

        private void DrawCapAndTablet() {
            if (_capFly < 1f) {
                Vector2 at = Vector2.Lerp(_capFrom, MoonAt, _capFly);
                _pen.F = new Frame(at, _capFly * 9f, 1f - 0.45f * _capFly);
                _set.Cap(0f);
            } else if (_shown.IsOpen && !_capIsLost && !_hidden && _grab != Grab.Cap) {
                float p = MathHelper.Clamp(_capPop, 0f, 1f);
                Vector2 at = Vector2.Lerp(Body.At(0f, BottleSprites.Mouth), CapSpot, Smooth(p)) - new Vector2(0f, Hop(p) * 120f);
                _pen.F = new Frame(at, p * MathF.Tau, 0.82f + 0.08f * Tug(Fiddle.Twist));
                if (Usable) Outline(() => _set.Cap(0f));
                _set.Cap(0f);
            }
            if (!_shown.Tablet || _grab == Grab.Tablet) return;
            _pen.F = new Frame(TabletSpot - new Vector2(0f, 16f * Tug(Fiddle.DropIn)));
            if (Usable) Outline(() => _set.Tablet(_time));
            _set.Tablet(_time);
        }

        // What's in the hand goes over everything else.
        private void DrawHeld() {
            if (_grab == Grab.Cap) {
                Ring(Body.At(0f, BottleSprites.Mouth), 70f, Near(Body.At(0f, BottleSprites.Mouth), 130f));
                _pen.F = new Frame(_held + new Vector2(0f, 24f));
                Sticker(() => _set.Cap(0f));
            }
            if (_grab != Grab.Tablet) return;
            Fiddle? under = SpotAt();
            foreach (Fiddle move in _feeds) {
                if (!_shown.CanUse(move)) continue;
                var (at, radius) = Target(move);
                Ring(at, radius, under == move);
            }
            _pen.F = new Frame(_held, MathHelper.Clamp((Hand.X - _held.X) * -0.006f, -0.5f, 0.5f), 1.15f);
            Sticker(() => _set.Tablet(_time));

            void Ring(Vector2 at, float radius, bool here) =>
                _pen.Sb.BorderCircle(at, radius + (here ? 8f : 0f), new Color(Palette.Cream, here ? 1f : 0.55f), here ? 8f : 5f, dash: new DashStyle(20f, 16f, _time * 0.6f, DashCap.Round, DashSnap.Off));
        }

        // Someone's finger, showing how it's done.
        private void DrawFinger() {
            if (_asking is not Fiddle move) return;
            float t = Ask(move);
            Vector2 mouth = Body.At(0f, BottleSprites.Mouth + 20f), at = move switch {
                Fiddle.Twist when _shown.IsOpen => Vector2.Lerp(CapSpot, mouth, Smooth(Ramp(t, 0.2f, 0.8f))),
                Fiddle.Twist => mouth + new Vector2(MathF.Sin(t * MathF.Tau) * 70f, 0f),
                Fiddle.DropIn => Vector2.Lerp(TabletSpot, mouth, Smooth(Ramp(t, 0.2f, 0.8f))),
                _ => Body.At(20f, 30f),
            };
            float a = MathF.Min(1f, MathF.Min(t, 1f - t) * 8f);
            _pen.Sb.FillCircle(at, 29f, new Color(Palette.Ink, 0.35f * a));
            _pen.Sb.FillCircle(at, 24f, new Color(Palette.Cream, 0.95f * a));
        }
        private float Tug(Fiddle move) {
            float s = MathF.Sin(Ask(move) * MathF.PI);
            return s * s;
        }

        private void Zeds(Vector2 at) {
            for (int i = 0; i < 2; i++) {
                float t = (_time * 0.45f + i * 0.5f) % 1f;
                _pen.F = new Frame(at + new Vector2(t * 30f, -t * 44f), 0f, 0.7f + t * 0.6f);
                _art.Zed(1f, new Color(Palette.Cream, 0.95f * MathF.Min(1f, MathF.Min(t, 1f - t) * 5f)));
            }
        }

        private void DrawInterface() {
            DrawButtons();
            if (CardIsUp) {
                DrawCard();
            } else if (_run.Moves.Count == 0) {
                float y = _table + 112f;
                Centered("BOTTLED UP", Width / 2f + 5f, y + 8f, 104f, 900f, Palette.Ink);
                Centered("BOTTLED UP", Width / 2f, y, 104f, 900f, Palette.Hex(0xFFD23F));
                if (_picked == null) Centered("The snail wants to go to the moon.", Width / 2f, y + 108f, 40f, 900f, Palette.Cream);
                DrawMedals();
            } else {
                DrawRuns();
            }
        }

        private bool Usable => _run.Ending == null;

        private static readonly Era _night = new(0x3B6AA8, 0x2E5390, 0x243F78, 0x1B2E5F, 0x131F47, 0x2B3A78, 0x5063A4, 0x1A2150);
        private static readonly Era _morning = new(0xFFE3A0, 0xFFC68E, 0xF7A184, 0xDB8292, 0x9C6C9E, 0x2B3A78, 0x5063A4, 0x1A2150);
    }
}
