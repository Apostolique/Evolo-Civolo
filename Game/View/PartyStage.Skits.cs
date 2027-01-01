using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class PartyStage {
        protected override IEnumerable<float> Act(Undo move, Party was, Party next) => move switch {
            Undo.Foam => Sucks(),
            Undo.Dad => Stands(next),
            Undo.Cake => Lands(next),
            Undo.Vase => Mends(next),
            Undo.Balloon => Inflates(next),
            Undo.Toss => Tosses(),
            Undo.Pack => Packs(next),
            Undo.Lid => Closes(next),
            _ => Rewinds(next),
        };

        private void Carried(Thing thing, float drop) => thing.Put(_carry.X, _floor - _carry.Y - drop);
        /// <summary>Everything that flew away comes back.</summary>
        private void Gathers(Vector2 at, Color color, float size, int count = 16, float far = 150f) {
            for (int i = 0; i < count; i++) {
                float a = i * MathF.Tau / count;
                var way = new Vector2(MathF.Cos(a), MathF.Sin(a));
                _particles.Add(at + way * far, way * -far / 0.32f, 0.32f, size, color);
            }
        }

        private IEnumerable<float> Sucks() {
            _sounds.Whoosh();
            _sounds.Sizzle();
            _foam.Target = 0f;
            Vector2 horn = Spot(GrandmaX - 118f, 126f);
            for (int i = 0; i < 24; i++) {
                for (int j = 0; j < 2; j++) {
                    Vector2 from = j == 0 ? Spot(DadX + Particles.Range(-80f, 80f), Ceiling - 70f) : Spot(918f + Particles.Range(-60f, 60f), 30f);
                    _particles.Add(from, (horn - from) / 0.45f, 0.45f, 14f, Color.White);
                }
                yield return 0.025f;
            }
            _shown = _shown with { FoamIsGone = true };
            _sounds.Pop(0.3f);
            yield return 0.15f;
        }
        private IEnumerable<float> Stands(Party next) {
            _sounds.Boing(-0.3f);
            _shown = _shown with { DadIsUp = true };
            foreach (float wait in Move(_dad, 0.3f, Out, new Vector3(DadX + 30f, 60f, -0.7f), new Vector3(DadX, 0f, 0.12f))) yield return wait;
            if (next.End == null) {
                _dad.Go(DadX, 0f);
                yield return 0.25f;
                yield break;
            }
            _sounds.Shriek(-0.2f);
            foreach (float wait in Move(_dad, 0.5f, Linear, new Vector3(DadX - 50f, 0f, -0.2f), new Vector3(DadX + 50f, 20f, 0.3f), new Vector3(DadX, 130f, -0.9f), new Vector3(902f, 26f, -1.47f))) yield return wait;
            _shown = _shown with { DadIsUp = false };
            _end = next.End;
            _sounds.Thud(-0.3f);
            _shake = 14f;
            _particles.Burst(Spot(860f, 40f), 20, 420f, 0.9f, 15f, Color.White, 500f);
            yield return 0.3f;
        }
        private IEnumerable<float> Lands(Party next) {
            _sounds.Pop(-0.5f);
            _shown = _shown with { CakeIsDown = true };
            (float x, float y, float a) = next.End switch {
                PartyEnding.WhippedCream => (DadX - 20f, 92f, 0.06f),
                PartyEnding.InYourFace => (DadX - 176f, 190f, -0.9f),
                _ => (DadX - 92f, 150f, 0f),
            };
            foreach (float wait in Move(_cake, 0.45f, In, new Vector3(DadX - 30f, 620f, 1.6f), new Vector3(x, y, a))) yield return wait;
            _sounds.Thud(0.1f);
            if (next.End == null) {
                _sounds.Shine();
                Poke(_dad);
                yield return 0.25f;
                yield break;
            }
            _end = next.End;
            _shake = 12f;
            _particles.Burst(_cake.At(_floor), 24, 460f, 0.9f, 13f, Color.White, 700f);
            if (next.End == PartyEnding.InYourFace) {
                _sounds.Shriek(-0.4f);
                _cake.Put(DadX + 14f, 272f, MathF.PI);
                _dad.Put(DadX + 20f, 0f);
            } else {
                _sounds.Splash();
            }
            yield return 0.4f;
        }
        private IEnumerable<float> Mends(Party next) {
            _sounds.Crack();
            Gathers(Spot(ShardX, 40f), Palette.Hex(0x3592BE), 11f);
            yield return 0.3f;
            _shown = _shown with { VaseIsFixed = true };
            _vase.Put(ShardX, 0f);
            _wet.Target = 0f;
            _sounds.Splash();
            for (int i = 0; i < 12; i++) {
                Vector2 from = Spot(DadX + Particles.Range(-170f, 130f), 0f);
                _particles.Add(from, (_vase.At(_floor) - new Vector2(0f, 90f) - from) / 0.3f, 0.3f, 11f, Palette.Hex(0x6FC3F0));
            }
            yield return 0.3f;
            switch (next.End) {
                case PartyEnding.DadJar:
                    _sounds.Shriek(0.2f);
                    foreach (float wait in Move(_vase, 0.25f, Out, new Vector3(DadX - 30f, 0f, 0f))) yield return wait;
                    foreach (float wait in Move(_dad, 0.3f, In, new Vector3(DadX - 20f, 260f, 2.4f), new Vector3(DadX - 30f, 20f, MathF.Tau))) yield return wait;
                    _dad.A.Set(0f);
                    _end = next.End;
                    _sounds.Pop(-0.8f);
                    _shake = 8f;
                    yield return 0.4f;
                    break;
                case PartyEnding.NobodyDidIt:
                    foreach (float wait in Move(_vase, 0.3f, Out, new Vector3(650f, 390f, 0f))) yield return wait;
                    _end = next.End;
                    _sounds.Creak();
                    for (int i = 0; i < 3; i++) {
                        _vase.Go(640f + (i % 2 == 0 ? 50f : -50f), 372f + i * 12f, i % 2 == 0 ? 0.6f : -0.6f);
                        _sounds.Tick();
                        yield return 0.25f;
                    }
                    break;
                default:
                    foreach (float wait in Jump(_vase, VaseX, ShelfY + 12f, 0.32f, 70f)) yield return wait;
                    _sounds.Tick();
                    Poke(_cat);
                    if (next.End == PartyEnding.UpsideDownCake) {
                        yield return 0.3f;
                        _end = next.End;
                        _sounds.Creak();
                    }
                    yield return 0.2f;
                    break;
            }
        }
        private IEnumerable<float> Inflates(Party next) {
            Gathers(Spot(BalloonX, 490f), Palette.Red, 12f);
            yield return 0.28f;
            _sounds.Pop(0.6f);
            _flash = 0.5f;
            _shake = 8f;
            _shown = _shown with { BalloonIsFixed = true };
            _balloon.Put(BalloonX, 420f);
            if (next.End != null) {
                yield return 0.2f;
                _end = next.End;
                _sounds.Whoosh();
                foreach (float wait in Move(_balloon, 0.6f, Smooth, new Vector3(380f, 560f, -0.3f), new Vector3(WindowX + 22f, WindowY - 60f, 0.25f))) yield return wait;
                _sounds.Boing(0.4f);
                yield return 0.3f;
                yield break;
            }
            if (_shown.Cat == CatSpot.Shelf) {
                _sounds.Meow(0.5f);
                _shown = _shown with { Cat = CatSpot.Stool };
                foreach (float wait in Jump(_cat, StoolX, StoolY, 0.36f, 120f, 0f)) yield return wait;
                _sounds.Thud(0.7f);
            }
            yield return 0.15f;
        }
        private IEnumerable<float> Tosses() {
            Carried(_clown, 66f);
            _clownFlies = true;
            _sounds.Whoosh();
            _sounds.Boing(0.3f);
            foreach (float wait in Move(_clown, 0.3f, Linear, new Vector3(WindowX, WindowY - 30f, 1.5f), new Vector3(WindowX - 20f, WindowY - 10f, 4f))) yield return wait;
            _clownFlies = false;
            _shown = _shown with { ClownIsGone = true };
            yield return 0.25f;
            _sounds.Quack();
            yield return 0.15f;
        }
        private IEnumerable<float> Packs(Party next) {
            Carried(_cat, 52f);
            foreach (float wait in Jump(_cat, BoxX - 6f, 66f, 0.28f, 60f)) yield return wait;
            _sounds.Meow();
            _shown = _shown with { Cat = CatSpot.Box };
            Poke(_cat);
            if (next.End == null) {
                yield return 0.2f;
                yield break;
            }
            _end = next.End;
            for (int i = 0; i < 5; i++) {
                if (i % 2 == 0) _sounds.Boing(0.3f);
                else _sounds.Shriek(0.3f);
                _shake = 11f;
                yield return 0.2f;
            }
        }
        private IEnumerable<float> Closes(Party next) {
            Carried(_lid, 24f);
            _closes = true;
            foreach (float wait in Jump(_lid, BoxX, 240f, 0.2f, 20f)) yield return wait;
            _spring.Target = 10f;
            foreach (float wait in Move(_lid, 0.14f, In, new Vector3(BoxX, 104f, 0f))) yield return wait;
            _isClosed = true;
            _sounds.Thud(0.3f);
            yield return 0.45f;
            if (next.End == PartyEnding.WrapParty) {
                _end = next.End;
                _sounds.Creak();
                yield return 0.3f;
                _closes = false;
                yield break;
            }

            // Now it plays the right way around.
            _plays = true;
            _sounds.Ding();
            yield return 0.6f;
            _isClosed = false;
            _sounds.Pop();
            _lid.Go(366f, 46f, 1.25f);
            switch (next.End) {
                case PartyEnding.Surprise:
                    _end = next.End;
                    _cat.Put(BoxX - 6f, 20f);
                    _cat.Go(BoxX - 6f, 96f);
                    _sounds.Meow(0.3f);
                    yield return 0.35f;
                    _sounds.Tada();
                    for (int i = 0; i < 3; i++) {
                        _particles.Burst(Spot(200f + i * 320f, 560f), 16, 520f, 1.6f, 9f, _paper[i], 500f);
                        _sounds.Pop(0.2f * i);
                        yield return 0.2f;
                    }
                    break;
                case PartyEnding.EmptyBox:
                    yield return 0.3f;
                    _end = next.End;
                    _moth = 0f;
                    _sounds.Lost();
                    yield return 0.5f;
                    break;
                default:
                    foreach (float wait in Again()) yield return wait;
                    _end = next.End;
                    break;
            }
            _closes = _plays = false;
        }
        /// <summary>Everything that went wrong, in the order that it did.</summary>
        private IEnumerable<float> Again() {
            _spring.Target = 178f;
            _spring.Kick(900f);
            _sounds.Boing();
            yield return 0.3f;
            _shown = _shown with { BalloonIsFixed = false };
            _sounds.Boom();
            _flash = 0.6f;
            _particles.Burst(Spot(BalloonX, 490f), 18, 520f, 0.6f, 11f, Palette.Red, 400f);
            _sounds.Meow(0.6f);
            foreach (float wait in Jump(_cat, 608f, ShelfY + 12f, 0.3f, 130f)) yield return wait;
            _shown = _shown with { Cat = CatSpot.Shelf };
            foreach (float wait in Move(_vase, 0.25f, In, new Vector3(690f, ShelfY, -0.6f), new Vector3(ShardX, 0f, -2f))) yield return wait;
            _shown = _shown with { VaseIsFixed = false };
            _sounds.Crack();
            _wet.Target = 1f;
            _shake = 9f;
            yield return 0.15f;
            _shown = _shown with { DadIsUp = false, CakeIsDown = false };
            _sounds.Shriek(-0.3f);
            _cake.Go(DadX, Ceiling, MathF.PI);
            foreach (float wait in Move(_dad, 0.35f, Linear, new Vector3(DadX + 40f, 110f, -0.8f), new Vector3(902f, 26f, -1.47f))) yield return wait;
            _sounds.Thud(-0.4f);
            _shake = 16f;
            yield return 0.2f;
            _shown = _shown with { FoamIsGone = false };
            _foam.Target = 1f;
            _sounds.Sizzle();
            yield return 0.4f;
        }
        private IEnumerable<float> Rewinds(Party next) {
            for (int i = 0; i < 6; i++) {
                _turn.Target -= 5f;
                _sounds.Tick();
                _flash = 0.2f;
                yield return 0.12f;
            }
            _flash = 1f;
            _end = next.End;
            _sounds.Whoosh();
            _sounds.Bleat(0.6f);
            yield return 0.5f;
            _sounds.Bleat(0.9f);
            yield return 0.3f;
        }

        private bool _clownFlies, _closes, _isClosed, _plays;
    }
}
