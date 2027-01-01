using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class BottleStage {
        private const float _others = Scripts.Others;
        private const float _frame = 1f / 60f;

        private void UpdateScripts(float dt) {
            _scripts.Update(dt);
            if (!_scripts.Any) _rush = false;
        }

        /// <summary>What the player did, then what the snail and the bubbles make of it.</summary>
        private IEnumerable<float> Play(Fiddle move, Bottle was, Bottle hit, Bottle next) {
            foreach (float wait in Act(move, was, hit)) yield return wait;
            yield return _others;
            _shown = hit;
            Settle();

            if (hit.End == null) {
                _sounds.Chime(_run.Moves.Count - 1);
                foreach (float wait in Then(was, hit, next)) yield return wait;
                yield return _others;
                _shown = next;
                Settle();
            }

            if (next.End is not BottleEnding ending) yield break;
            yield return ending == BottleEnding.OneSmallSlime ? 2.2f : 1.3f;
            Announce(ending);
        }

        private IEnumerable<float> Act(Fiddle move, Bottle was, Bottle hit) => move switch {
            Fiddle.Twist => was.IsOpen ? Closes() : Opens(was, hit),
            Fiddle.TipLeft => was.IsOpen ? Pours(hit) : hit.IsHeld ? TurnsOver(hit) : FallsOff(),
            Fiddle.TipRight => was.IsHeld ? TurnsOver(hit) : was.IsOpen ? WakesTheCat(true) : GoesToTheCat(),
            Fiddle.Shake => was.IsOpen && was.Water > 0 ? WakesTheCat(false) : Shakes(was),
            Fiddle.DropIn => Fizzes(),
            Fiddle.FeedSnail => SnailTakesOff(hit),
            _ => FlowerRegretsIt(hit),
        };

        private IEnumerable<float> Opens(Bottle was, Bottle hit) {
            _capTurn.Target = 5f;
            _sounds.Creak();
            yield return 0.25f;
            switch (hit.End) {
                case BottleEnding.PartyPopper:
                    foreach (float wait in Pops()) yield return wait;
                    yield break;
                case BottleEnding.Beanstalk:
                    foreach (float wait in Floods()) yield return wait;
                    yield break;
                case BottleEnding.JetWash or BottleEnding.ShortTrip or BottleEnding.OneSmallSlime:
                    foreach (float wait in Launches(hit)) yield return wait;
                    yield break;
            }
            _sounds.Pop(0.2f);
            if (was.Snail == Bottle.Top && !was.IsHeld) {
                Throw(0);
                _sounds.Boing(0.5f);
                _dizzy = 1.6f;
            }
            _shown = _shown with { IsOpen = true };
            _capTurn.Set(0f);
            _capPop = 0f;
            yield return 0.3f;
        }
        private IEnumerable<float> Closes() {
            _shown = _shown with { IsOpen = false };
            _capTurn.Set(-4f);
            _capTurn.Target = 0f;
            _sounds.Creak();
            yield return 0.3f;
            _sounds.Tick();
            _jolt = 0.4f;
        }

        private IEnumerable<float> Pours(Bottle hit) {
            MoveTo(new Vector2(442f, _table - 500f), -1.95f);
            _sounds.Whoosh();
            yield return 0.34f;
            _water.Target = hit.Water;
            for (int i = 0; i < 15; i++) {
                if (i % 4 == 0) _sounds.Pop(-0.5f + 0.1f * (i / 4));
                if (i == 1) _sounds.Rain();
                Stream(new Vector2(-60f, 60f));
                yield return 0.04f;
            }
            _flower.Target = hit.Flower;
            yield return 0.2f;
            MoveTo(Pose(false).At, 0f);
            bool grew = hit.Flower > _shown.Flower;
            _shown = hit;
            if (grew) {
                _sounds.Shine();
                _poked = Who.Flower;
                _pokeTime = 0f;
            } else {
                _sounds.Splash();
            }
            yield return 0.42f;
            _sounds.Thud(0.4f);
        }
        private void Stream(Vector2 push) {
            Frame b = Body;
            for (int i = 0; i < 4; i++) _particles.Add(b.At(Particles.Range(-20f, 20f), BottleSprites.Mouth), push + new Vector2(Particles.Range(-16f, 16f), Particles.Range(40f, 110f)), 0.62f, Particles.Range(9f, 16f), i == 0 ? Palette.WaterLight : Palette.Hex(0x3FC3EE), 1500f);
        }

        private IEnumerable<float> TurnsOver(Bottle hit) {
            var (at, angle) = Pose(hit.IsHeld);
            _sounds.Whoosh();
            _snailIsHeld = hit.IsHeld;
            _climb = _climbTo = hit.Snail;
            _shown = hit with { IsHeld = false };
            MoveTo(new Vector2((at.X + _x.Value) * 0.5f, MathF.Min(at.Y, _y.Value) - 60f), angle * 0.5f + _angle.Value * 0.5f);
            yield return 0.2f;
            MoveTo(at, angle);
            yield return 0.36f;
            _shown = hit;
            _sounds.Boing(hit.IsHeld ? -0.2f : 0.3f);
            _shake = 5f;
            if (hit.IsHeld) {
                _poked = Who.Flower;
                _pokeTime = 0f;
            }
            yield return 0.35f;
        }
        private IEnumerable<float> FallsOff() {
            _sounds.Whoosh();
            MoveTo(new Vector2(330f, _table - 430f), -1.5f);
            if (_climb > 0f) Throw(0);
            yield return 0.3f;
            // The flower does what it can.
            _sounds.Boing(-0.3f);
            _poked = Who.Flower;
            _pokeTime = 0f;
            _inFront = true;
            _shake = 7f;
            foreach (float wait in Glide(new Vector2(-60f, _height + 420f), -6.5f, 1f, 0.7f, p => p * p, 210f)) yield return wait;
            _hidden = true;
            _inFront = false;
            _sounds.Splash();
            _sounds.Thud(-0.3f);
            _shake = 10f;
            _end = BottleEnding.Butterfingers;
            for (int i = 0; i < 26; i++) _particles.Add(new Vector2(Particles.Range(-20f, 160f), _height + 10f), new Vector2(Particles.Range(-180f, 320f), Particles.Range(-900f, -300f)), 1.2f, Particles.Range(7f, 15f), Palette.WaterLight, 1200f);
            yield return 0.6f;
        }
        private IEnumerable<float> GoesToTheCat() {
            _sounds.Whoosh();
            if (_climb > 0f) Throw(0);
            MoveTo(new Vector2(CatX - 110f, _table - 400f), 1.1f);
            yield return 0.34f;
            MoveTo(new Vector2(CatX - 58f, _table - 176f), MathF.PI * 0.5f);
            _size.Target = 0.78f;
            yield return 0.28f;
            _sounds.Thud(0.3f);
            _shake = 5f;
            yield return 0.15f;
            _end = BottleEnding.FindersKeepers;
            _sounds.Meow(-0.5f);
            yield return 0.5f;
        }
        private IEnumerable<float> WakesTheCat(bool poured) {
            if (poured) {
                _sounds.Whoosh();
                MoveTo(new Vector2(640f, _table - 480f), 1.95f);
                yield return 0.34f;
                _sounds.Rain();
                for (int i = 0; i < 12; i++) {
                    Stream(new Vector2(50f, 60f));
                    yield return 0.04f;
                }
            } else {
                _sounds.Splash();
                for (int i = 0; i < 46; i++) _particles.Add(Body.At(0f, BottleSprites.Mouth), new Vector2(Particles.Range(-520f, 760f), Particles.Range(-640f, -160f)), 1.1f, Particles.Range(8f, 17f), i % 3 == 0 ? Palette.WaterLight : Palette.Hex(0x3FC3EE), 1400f);
                yield return 0.55f;
            }
            _water.Target = 0f;
            _catIsUp = true;
            _anger.Pop();
            _sounds.Meow(0.5f);
            _shake = 9f;
            _particles.Burst(new Vector2(CatX, _table - 120f), 18, 420f, 0.8f, 10f, Palette.WaterLight, 700f);
            yield return 0.75f;
            if (poured) {
                MoveTo(Pose(false).At + new Vector2(80f, 0f), 0f);
                yield return 0.5f;
            }
            // Cats know what to do with things on tables.
            _paw = 0.01f;
            yield return 0.3f;
            if (_climb > 0f) Throw(0);
            _sounds.Thud();
            _inFront = true;
            foreach (float wait in Glide(new Vector2(200f, _height + 420f), -4.6f, 1f, 0.75f, p => p * p, 170f)) yield return wait;
            _hidden = true;
            _inFront = false;
            _paw = 0f;
            _sounds.Splash();
            _shake = 8f;
            _end = BottleEnding.CatPerson;
            yield return 0.5f;
        }

        private IEnumerable<float> Shakes(Bottle was) {
            if (_climb > 0f) {
                Throw(0);
                _dizzy = 1.4f;
                _sounds.Boing(0.5f);
            }
            _shake = 7f;
            _jolt = 1f;
            if (was.Fizzes) {
                _sounds.Sizzle();
                _bulge.Target = (was.Pressure + 1) / (float)Bottle.Burst;
                _bulge.Velocity += 3f;
            } else {
                _sounds.Splash();
            }
            _slosh.Velocity += 9f;
            yield return 0.5f;
        }

        private IEnumerable<float> Fizzes() {
            _dropping = 0f;
            _shown = _shown with { Tablet = false };
            for (int i = 0; i < 12; i++) {
                _dropping = i / 12f;
                yield return 0.03f;
            }
            _dropping = -1f;
            _sounds.Splash();
            _sounds.Sizzle();
            _shown = _shown with { Fizzes = true };
            _particles.Burst(Body.At(0f, BottleSprites.Mouth), 14, 300f, 0.6f, 9f, Color.White, 500f);
            yield return 0.5f;
        }

        private IEnumerable<float> SnailTakesOff(Bottle hit) {
            _shown = _shown with { Tablet = false };
            for (int i = 0; i < 3; i++) {
                _sounds.Pop(0.1f * i);
                _poked = Who.Snail;
                _pokeTime = 0f;
                yield return 0.18f;
            }
            Vector2 at = SnailPose.At;
            for (int i = 0; i < 16; i++) {
                _particles.Add(at + new Vector2(-40f, -12f), new Vector2(Particles.Range(-260f, -60f), Particles.Range(-60f, 30f)), 0.8f, Particles.Range(8f, 16f), Color.White, 100f, 1f, 12f);
                if (i % 5 == 0) _sounds.Sizzle();
                yield return 0.03f;
            }
            _sounds.Whoosh();
            _sounds.Shriek(0.7f);
            _shown = hit;
            _end = BottleEnding.SelfPropelled;
            yield return 1.2f;
            _sounds.Whoosh();
            yield return 0.6f;
        }
        private IEnumerable<float> FlowerRegretsIt(Bottle hit) {
            _shown = _shown with { Tablet = false };
            _poked = Who.Flower;
            _pokeTime = 0f;
            _sounds.Pop();
            yield return 0.45f;
            _sounds.Sizzle();
            _shown = hit;
            _end = BottleEnding.Heartburn;
            yield return 0.5f;
            _sounds.Ribbit(-0.5f);
            _shake = 5f;
            _particles.Burst(FlowerHead + new Vector2(30f, 0f), 12, 260f, 1f, 15f, new Color(Palette.Ice, 0.9f), -80f);
            yield return 0.6f;
        }

        /// <summary>The cap has to go somewhere.</summary>
        private IEnumerable<float> Pops() {
            _sounds.Boom();
            _shake = 20f;
            _capFrom = Body.At(0f, BottleSprites.Mouth);
            _capFly = 0f;
            _shown = _shown with { IsOpen = true, Fizzes = true };
            _capIsLost = true;
            if (_climb > 0f) Throw(0);
            _dizzy = 9f;
            _water.Target = 1f;
            for (int i = 0; i < 34; i++) {
                _capFly = MathF.Min(1f, i / 14f);
                if (i == 14) {
                    _capInMoon = true;
                    _sounds.Thud(0.3f);
                    _sounds.Boo();
                    _capFly = 1f;
                }
                for (int j = 0; j < 4; j++) _particles.Add(Body.At(Particles.Range(-22f, 22f), BottleSprites.Mouth), new Vector2(Particles.Range(-190f, 190f), Particles.Range(-1150f, -600f) * (1f - i / 50f)), 1.3f, Particles.Range(9f, 18f), j == 0 ? Palette.WaterLight : Color.White, 1100f);
                yield return 0.035f;
            }
            _end = BottleEnding.PartyPopper;
        }
        private IEnumerable<float> Floods() {
            _shown = _shown with { IsOpen = true };
            _sounds.Rain();
            _water.Target = 0f;
            for (int i = 0; i < 16; i++) {
                if (i % 4 == 0) _sounds.Pop(-0.5f + 0.1f * (i / 4));
                Stream(new Vector2(-180f, 20f));
                yield return 0.04f;
            }
            yield return 0.2f;
            _sounds.Creak();
            _end = BottleEnding.Beanstalk;
            _more.Target = 430f;
            _sounds.Whoosh();
            yield return 0.8f;
            _sounds.Tada();
            yield return 0.3f;
        }

        private IEnumerable<float> Launches(Bottle hit) {
            _shown = _shown with { IsOpen = true };
            _capIsLost = true;
            _sounds.Pop(-0.3f);
            _sounds.Roar();
            _jet = 0.6f;
            _shake = 16f;
            _particles.Burst(Body.At(0f, BottleSprites.Mouth), 26, 520f, 1f, 20f, Color.White, -40f, 20f);
            bool left = hit.End == BottleEnding.JetWash;
            if (left) {
                _hopFrom = SnailPose.At;
                _hop = 0f;
                _end = BottleEnding.JetWash;
                _sounds.Boing(-0.4f);
            }
            yield return 0.3f;
            _sounds.Boom();
            _jet = 1f;
            _water.Target = 0f;

            if (hit.End == BottleEnding.ShortTrip) {
                foreach (float wait in Glide(new Vector2(500f, _table - 900f), -MathF.PI + 0.35f, 1f, 0.7f, p => 1f - (1f - p) * (1f - p))) yield return wait;
                _jet = 0.15f;
                _sounds.Sizzle();
                yield return 0.3f;
                _jet = 0f;
                _sounds.Shriek(-0.3f);
                _hopFrom = SnailPose.At;
                _hop = 0f;
                _end = BottleEnding.ShortTrip;
                foreach (float wait in Glide(new Vector2(590f, _table - 100f), -MathF.PI * 0.5f, 1f, 0.5f, p => p * p)) yield return wait;
                _sounds.Thud();
                _shake = 14f;
                yield return 0.5f;
                yield break;
            }

            if (hit.Won) {
                _near.Target = 1f;
                foreach (float wait in Glide(new Vector2(440f, _table - 1010f), -MathF.PI + 0.5f, 0.62f, 1.3f, p => p * p)) yield return wait;
                foreach (float wait in Glide(new Vector2(716f, MoonClose.Y - 236f), 0.42f, 0.36f, 0.6f, Smooth, 90f)) yield return wait;
                _jet = 0f;
                _hopFrom = SnailPose.At;
                _sounds.Thud(0.3f);
                _shake = 6f;
                _end = BottleEnding.OneSmallSlime;
                _particles.Burst(new Vector2(700f, MoonClose.Y - 200f), 14, 240f, 0.9f, 15f, Palette.Cream, 0f, 10f);
                yield return 0.5f;
                _sounds.Won();
                yield break;
            }

            foreach (float wait in Glide(new Vector2(770f, _table - 1010f), -2.5f, 0.2f, 1.2f, p => p * p)) yield return wait;
            _jet = 0f;
            _sounds.Lurk();
            yield return 0.4f;
        }

        /// <summary>What goes on without the player.</summary>
        private IEnumerable<float> Then(Bottle was, Bottle hit, Bottle next) {
            _moon.Target = next.Time;
            if (next.End == BottleEnding.BubbleBath) {
                _sounds.Sizzle();
                _end = next.End;
                _foam.Target = 1f;
                for (int i = 0; i < 22; i++) {
                    for (int j = 0; j < 4; j++) _particles.Add(Body.At(Particles.Range(-24f, 24f), BottleSprites.Mouth), new Vector2(Particles.Range(-240f, 240f), Particles.Range(-420f, -80f)), 1.4f, Particles.Range(13f, 26f), Color.White, 800f, 0f, 6f);
                    if (i % 6 == 0) _sounds.Sizzle();
                    yield return 0.045f;
                }
                yield break;
            }
            if (next.End == BottleEnding.Pop) {
                _bulge.Target = 1.6f;
                _sounds.Creak();
                _jolt = 1f;
                yield return 0.5f;
                Vector2 at = Body.Origin;
                if (_climb > 0f) Throw(0);
                _hidden = true;
                _end = next.End;
                _catIsUp = true;
                _capIsLost = true;
                _anger.Pop();
                _dizzy = 9f;
                _sounds.Boom();
                _sounds.Meow(0.5f);
                _shake = 30f;
                _particles.Burst(at, 60, 900f, 1.3f, 19f, Palette.Hex(0x7FDCF2), 900f);
                _particles.Burst(at, 30, 700f, 1f, 24f, Color.White, 400f, 20f);
                _particles.Burst(at, 12, 800f, 1.4f, 13f, Palette.Red, 1000f);
                yield return 0.9f;
                yield break;
            }

            if (next.Pressure > hit.Pressure) _bulge.Target = next.Pressure / (float)Bottle.Burst;
            _climbTo = next.Snail;
            if (hit.Snail != next.Snail) {
                while (_hop < 1f) yield return _frame;
                yield return MathF.Abs(_climbTo - _climb) / 2.2f;
            }
            if (next.End == BottleEnding.SkinnyDip) {
                _hopFrom = SnailPose.At;
                _hop = 0f;
                _sounds.Whoosh();
                yield return 0.4f;
                _end = next.End;
                _hop = 1f;
                _sounds.Splash();
                _slosh.Velocity += 6f;
                _particles.Burst(Body.At(0f, BottleSprites.Mouth), 16, 340f, 0.8f, 10f, Palette.WaterLight, 900f);
                yield return 0.7f;
            }
            if (next.End != BottleEnding.GoodMorning) yield break;
            _sounds.Cluck();
            _dawn.Target = 1f;
            yield return 1.2f;
            _end = next.End;
            _sounds.Shine();
        }

        private void MoveTo(Vector2 at, float angle) {
            _x.Target = at.X;
            _y.Target = at.Y;
            _angle.Target = angle;
        }
        /// <summary>The snail lands on the table, that far from the bottle.</summary>
        private void Throw(int to) {
            _hopFrom = SnailPose.At;
            _hop = 0f;
            _climb = _climbTo = to;
        }
        private IEnumerable<float> Glide(Vector2 to, float angle, float size, float length, Func<float, float> ease, float arc = 0f) {
            var from = new Vector2(_x.Value, _y.Value);
            float a = _angle.Value, s = _size.Value;
            for (float t = 0f; t < length; t += _frame) {
                At(ease(t / length));
                yield return _frame;
            }
            At(1f);

            void At(float p) {
                Vector2 at = Vector2.Lerp(from, to, p) - new Vector2(0f, Hop(p) * arc);
                _x.Set(at.X);
                _y.Set(at.Y);
                _angle.Set(MathHelper.Lerp(a, angle, p));
                _size.Set(MathHelper.Lerp(s, size, p));
            }
        }

        private readonly Scripts _scripts = new();
        private bool _rush;
        /// <summary>The bottle is falling off the table, on our side of it.</summary>
        private bool _inFront;
        private float _dizzy, _paw, _dropping = -1f, _capPop = 1f, _capFly = 1f;
        private Vector2 _capFrom;
    }
}
