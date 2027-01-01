using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class ZooStage {
        /// <summary>The thought lands on a head, that one gets going, and then whoever can reach the key goes for it.</summary>
        protected override IEnumerable<float> Act(Notion move, Zoo was, Zoo next) {
            Head to = Zoo.To(move);
            int i = (int)to;
            Thought thought = was.In(Zoo.From(move));
            // The old thought pops.
            Burst(_bubbles[i].At(_floor));
            _sounds.Pop(0.3f);
            _shown = was.Think(to, thought);
            _grown[i].Set(0.3f);
            Poke(to);
            yield return 0.28f;
            _sounds.Shine();
            Pose(_shown);
            if (next.End is not (ZooEnding.BigCrush or ZooEnding.Takeaway or ZooEnding.OutOnALimb or ZooEnding.KeyIngredient or ZooEnding.SleepingGiant)) foreach (float wait in Reacts(to, thought)) yield return wait;

            KeySpot key = was.Key;
            if (to == Head.Keeper && thought == Thought.Bath && key == KeySpot.Belt) key = KeySpot.Bench;
            if (to == Head.Keeper && thought != Thought.Bath && key == KeySpot.Bench) key = KeySpot.Belt;
            _shown = _shown with { Key = key };
            Pose(_shown);
            if (key == KeySpot.Bench && _shown.Magpie == Thought.Shiny) {
                foreach (float wait in Steals()) yield return wait;
                key = KeySpot.Nest;
            }
            if (key == KeySpot.Nest && next.Key == KeySpot.Trunk) {
                foreach (float wait in Unlocks()) yield return wait;
                key = KeySpot.Trunk;
            }
            foreach (float wait in Ends(next)) yield return wait;
            _end = next.End;
        }
        private void Burst(Vector2 at) => _particles.Burst(at, 12, 260f, 0.5f, 11f, Palette.Cream, 0f);

        private IEnumerable<float> Reacts(Head who, Thought thought) {
            switch (who, thought) {
                case (Head.Keeper, Thought.Bath):
                    _sounds.Whoosh();
                    yield return 0.3f;
                    Splashes(PondX, 26);
                    yield return 0.35f;
                    break;
                case (Head.Keeper, Thought.Nap):
                    _sounds.Creak();
                    yield return 0.35f;
                    _sounds.SnoreIn();
                    yield return 0.35f;
                    break;
                case (Head.Magpie, Thought.Bath):
                    _sounds.Whoosh();
                    yield return 0.35f;
                    Splashes(1034f, 12);
                    break;
                case (Head.Mouse, Thought.Bath):
                    _sounds.Beep(0.9f);
                    yield return 0.35f;
                    Splashes(832f, 10);
                    break;
                case (Head.Mouse, _):
                    _sounds.Beep(0.9f);
                    yield return 0.25f;
                    break;
                case (Head.Elephant, _):
                    _sounds.Horn();
                    yield return 0.3f;
                    break;
                case (Head.Sloth, _):
                    yield return 0.3f;
                    _sounds.Boo();
                    break;
                default:
                    yield return 0.2f;
                    break;
            }
        }
        private void Splashes(float x, int count) {
            _sounds.Splash();
            _particles.Burst(Spot(x, 34f), count, 480f, 0.9f, 11f, Palette.WaterLight, 900f);
        }
        private IEnumerable<float> Steals() {
            yield return 0.15f;
            _sounds.Quack();
            _flies = true;
            foreach (float wait in Move(_magpie, 0.34f, Smooth, new Vector3(BenchX + 46f, 190f, 0f))) yield return wait;
            _sounds.Ding();
            _shown = _shown with { Key = KeySpot.Nest };
            for (float p = 0f; p < 1f; p += 1f / 26f) {
                float s = Smooth(p);
                _magpie.Put(MathHelper.Lerp(BenchX + 46f, NestX + 40f, s), MathHelper.Lerp(190f, NestY + 62f, s) + 90f * Hop(p));
                _key.Put(_magpie.X.Value - 62f, _magpie.Y.Value + 32f, 0.3f);
                yield return 1f / 60f;
            }
            Pose(_shown);
            _sounds.Tick();
            yield return 0.25f;
            _flies = false;
        }
        private IEnumerable<float> Unlocks() {
            yield return 0.1f;
            Vector2 nest = _elephant.Frame(_floor).To(Spot(NestX + 4f, NestY + 34f));
            foreach (float wait in Move(_tip, 0.45f, Smooth, new Vector3(nest.X, nest.Y, 0f))) yield return wait;
            _sounds.Ding();
            _shown = _shown with { Key = KeySpot.Trunk };
            for (float p = 0f; p < 1f; p += 1f / 26f) {
                _tip.Put(MathHelper.Lerp(nest.X, LockX, Smooth(p)), MathHelper.Lerp(nest.Y, 134f, Smooth(p)));
                Vector2 tip = _elephant.Frame(_floor).At(_tip.X.Value, _tip.Y.Value);
                _key.Put(tip.X + 14f, _floor - tip.Y - 6f, 0.2f);
                yield return 1f / 60f;
            }
            _sounds.Crack();
            _shake = 5f;
            _particles.Burst(Spot(CageX + LockX, 134f), 12, 300f, 0.5f, 8f, Palette.LavaHot, 500f);
            yield return 0.15f;
            _sounds.Creak();
            _door.Target = 1f;
            Pose(_shown);
            yield return 0.4f;
        }
        private IEnumerable<float> Walks(float x, float y, float length) {
            _walks = true;
            float from = _elephant.X.Value, high = _elephant.Y.Value;
            for (float t = 0f; t < length; t += 1f / 60f) {
                float p = t / length;
                _elephant.Put(MathHelper.Lerp(from, x, p), MathHelper.Lerp(high, y, MathF.Max(0f, p * 3f - 2f)));
                if ((int)(t * 4.2f) != (int)((t - 1f / 60f) * 4.2f)) {
                    _sounds.Thud(-0.5f);
                    _shake = 7f;
                }
                yield return 1f / 60f;
            }
            _elephant.Put(x, y);
            _walks = false;
        }

        private IEnumerable<float> Ends(Zoo next) {
            switch (next.End) {
                case ZooEnding.MakingASplash:
                    _sounds.Horn();
                    yield return 0.25f;
                    foreach (float wait in Walks(WadeX, -46f, 1.5f)) yield return wait;
                    _shake = 22f;
                    _sounds.Boom();
                    Splashes(PondX, 70);
                    _end = next.End;
                    yield return 0.3f;
                    _sounds.Tada();
                    yield return 0.6f;
                    _sounds.Horn();
                    break;
                case ZooEnding.Occupied:
                    foreach (float wait in Walks(WadeX - 150f, 0f, 1.1f)) yield return wait;
                    _sounds.Whoosh();
                    foreach (float wait in Jump(_elephant, WadeX, -46f, 0.4f, 200f, 0f)) yield return wait;
                    _shake = 20f;
                    _sounds.Boom();
                    _sounds.Shriek(-0.4f);
                    Splashes(PondX, 60);
                    break;
                case ZooEnding.Eek or ZooEnding.SomethingInTheWater:
                    bool isHere = next.End == ZooEnding.Eek;
                    foreach (float wait in Walks(isHere ? CageX + 50f : 560f, 0f, isHere ? 0.3f : 0.9f)) yield return wait;
                    Poke(Head.Mouse);
                    _sounds.Beep(0.9f);
                    yield return 0.4f;
                    _end = next.End;
                    _sounds.Horn();
                    _sounds.Shriek(-0.3f);
                    foreach (float wait in Jump(_elephant, CageX, 456f, 0.5f, 220f, 0f)) yield return wait;
                    _shake = 16f;
                    _sounds.Boom();
                    break;
                case ZooEnding.NiceTry:
                    yield return 0.2f;
                    _sounds.Beep(-0.4f);
                    foreach (float wait in Move(_keeper, 0.4f, Linear, new Vector3(482f, 0f, 0f))) yield return wait;
                    _door.Target = 0f;
                    yield return 0.15f;
                    _sounds.Thud();
                    _sounds.Crack();
                    _shake = 8f;
                    break;
                case ZooEnding.KeyIngredient:
                    Vector2 nest = _elephant.Frame(_floor).To(Spot(NestX, NestY + 20f));
                    foreach (float wait in Move(_tip, 0.4f, Smooth, new Vector3(nest.X, nest.Y, 0f))) yield return wait;
                    _end = next.End;
                    _sounds.Whoosh();
                    yield return 0.3f;
                    for (int i = 0; i < 3; i++) {
                        _sounds.Crack();
                        Poke(Head.Elephant);
                        yield return 0.25f;
                    }
                    _sounds.Quack();
                    break;
                case ZooEnding.SleepingGiant:
                    _end = next.End;
                    yield return 0.4f;
                    _sounds.Boom();
                    _shake = 18f;
                    yield return 0.3f;
                    _sounds.SnoreIn();
                    yield return 0.7f;
                    _sounds.SnoreOut();
                    break;
                case ZooEnding.BigCrush:
                    _sounds.Tune();
                    foreach (float wait in Move(_keeper, 0.5f, Linear, new Vector3(450f, 0f, 0f))) yield return wait;
                    yield return 0.2f;
                    _end = next.End;
                    _sounds.Creak();
                    yield return 0.3f;
                    _sounds.Crack();
                    _shake = 6f;
                    break;
                case ZooEnding.Takeaway:
                    _flies = true;
                    _sounds.Whoosh();
                    foreach (float wait in Move(_magpie, 0.35f, Smooth, new Vector3(BenchX + 50f, 190f, 0f))) yield return wait;
                    _sounds.Quack();
                    _end = next.End;
                    yield return 0.3f;
                    _sounds.Shriek(-0.5f);
                    yield return 0.5f;
                    break;
                case ZooEnding.HangInThere:
                    _end = next.End;
                    yield return 0.6f;
                    _sounds.Boo();
                    yield return 0.3f;
                    _sounds.Quack();
                    break;
                case ZooEnding.OutOnALimb:
                    foreach (float wait in Move(_keeper, 0.4f, Linear, new Vector3(520f, 0f, 0f))) yield return wait;
                    foreach (float wait in Jump(_keeper, 490f, 590f, 0.5f, 60f, 0f)) yield return wait;
                    _sounds.Creak();
                    yield return 0.35f;
                    _sounds.Crack();
                    _end = next.End;
                    foreach (float wait in Move(_keeper, 0.25f, In, new Vector3(478f, 0f, 0f))) yield return wait;
                    _sounds.Thud(-0.3f);
                    _shake = 14f;
                    break;
                case ZooEnding.GreatMinds:
                    _end = next.End;
                    yield return 0.4f;
                    Splashes(PondX, 50);
                    _sounds.Horn();
                    break;
                case ZooEnding.ForgetIt:
                    _end = next.End;
                    foreach (Soft grown in _grown) grown.Set(0.4f);
                    _sounds.Creak();
                    yield return 0.3f;
                    _sounds.Lost();
                    break;
                case ZooEnding.ClosingTime:
                    _end = next.End;
                    _dusk.Target = 1f;
                    for (int i = 0; i < 3; i++) {
                        _sounds.Bong();
                        yield return 0.4f;
                    }
                    break;
            }
        }

        private const float LockX = 158f;
        private bool _walks, _flies;
    }
}
