using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class SupperStage {
        protected override IEnumerable<float> Act(Hosting move, Supper was, Supper next) {
            IEnumerable<float> skit = move switch {
                Hosting.Cloth => Throws(next),
                Hosting.Dig => Digs(next),
                Hosting.Rocks => Adds(next),
                Hosting.Boil => Puts(next, VolcanoX, 342f),
                Hosting.Serve => Puts(next, TableX - 20f, 168f),
                Hosting.Rain => Rains(was, next),
                Hosting.Torch => Lights(next),
                _ => Rings(),
            };
            foreach (float wait in skit) yield return wait;

            if (next.End == SupperEnding.TaDa) yield break;
            if (next.End == SupperEnding.BoilingOver) {
                foreach (float wait in Erupts(next)) yield return wait;
                yield break;
            }
            if (next.End is SupperEnding ending) {
                foreach (float wait in Lands(ending, next)) yield return wait;
                yield break;
            }
            // One step closer.
            Vector3 sky = SkyOf(next.Height);
            _guest.Go(sky.X, sky.Y);
            _scale.Target = sky.Z;
            if (next.Pot == PotSpot.Volcano && next.Cooked == Supper.Ready) _sounds.Ding();
            else if (next.Pot == PotSpot.Volcano && next.Cooked > Supper.Ready) _sounds.Sizzle();
            _boil.Target = next.Pot == PotSpot.Ground ? 0f : Math.Min(1f, next.Cooked / (float)Supper.Ready);
            yield return 0.25f;
        }

        private void Carried(Thing thing, float drop) => thing.Put(_carry.X, _floor - _carry.Y - drop);
        private void Dust(Vector2 at, int count) => _particles.Burst(at, count, 380f, 0.8f, 13f, Palette.Hex(0xD9A06B), 700f);

        private IEnumerable<float> Throws(Supper next) {
            _clothFrom = _carry;
            _clothFlies = 0f;
            _sounds.Whoosh();
            if (next.End == SupperEnding.TaDa) {
                // Everything on it goes too.
                _sounds.Crack();
                _end = next.End;
                foreach (float wait in Jump(_pot, 944f, 420f, 0.6f, 330f, MathF.PI * 3f)) yield return wait;
                _pot.Put(944f, 420f, MathF.PI);
                _sounds.Bong();
                _shake = 9f;
                _particles.Burst(Spot(944f, 400f), 22, 420f, 0.9f, 11f, Palette.Hex(0x6FC3DE), 900f);
                _shown = _shown with { ClothIsUp = true };
                _clothFlies = 1f;
                yield return 0.3f;
                yield break;
            }
            for (; _clothFlies < 1f; _clothFlies += 1f / 16f) yield return 1f / 60f;
            _clothFlies = 1f;
            _shown = _shown with { ClothIsUp = true };
            if (next.ClothIsWet) _sounds.Splash();
            else _sounds.Thud(-0.3f);
            _guest.Y.Velocity += next.ClothIsWet ? -60f : 160f;
            yield return 0.3f;
        }

        private IEnumerable<float> Digs(Supper next) {
            _digs = true;
            for (int i = 0; i < 6; i++) {
                _sounds.Crack();
                _shake = 3f;
                for (int j = 0; j < 7; j++) _particles.Add(Spot(SeatX + 30f, 20f), new Vector2(Particles.Range(-420f, -60f), Particles.Range(-620f, -250f)), 0.9f, Particles.Range(8f, 17f), j % 3 == 0 ? Palette.Stone : Palette.Hex(0x9C5F43), 1100f);
                _deep.Target = (i + 1) / 6f;
                yield return 0.12f;
            }
            _digs = false;
            _shown = _shown with { IsDug = true };
            _rocks.Put(700f, 120f);
            _rocks.Go(618f, -34f);
            _sounds.Thud(-0.1f);
            foreach (float wait in Jump(_trike, 452f, -38f, 0.45f, 90f)) yield return wait;
        }

        private IEnumerable<float> Adds(Supper next) {
            Carried(_rocks, 26f);
            foreach (float wait in Jump(_rocks, _pot.X.Value, _pot.Y.Value + 70f, 0.25f, 60f)) yield return wait;
            _shown = _shown with { HasRocks = true };
            _sounds.Splash();
            _sounds.Thud(0.2f);
            _particles.Burst(_pot.At(_floor) - new Vector2(0f, 90f), 14, 300f, 0.6f, 9f, Palette.Hex(0x6FC3DE), 900f);
            yield return 0.2f;
        }

        private IEnumerable<float> Puts(Supper next, float x, float height) {
            Carried(_pot, 50f);
            _shown = _shown with { Pot = next.Pot };
            foreach (float wait in Move(_pot, 0.26f, Out, new Vector3(x, height + 50f, 0f), new Vector3(x, height, 0f))) yield return wait;
            _sounds.Thud(0.3f);
            _shake = 3f;
            if (next.Pot == PotSpot.Volcano) _sounds.Sizzle();
            yield return 0.15f;
        }

        private IEnumerable<float> Rains(Supper was, Supper next) {
            _sounds.Rain();
            bool steams = was.IsInCloud;
            Vector2 guest = _guest.At(_floor);
            for (int i = 0; i < 26; i++) {
                for (int j = 0; j < 5; j++) {
                    float x = CloudX + Particles.Range(-180f, 230f);
                    if (steams) _particles.Add(new Vector2(x, _floor - CloudY + 40f), new Vector2(0f, 500f), 0.16f, 6f, Palette.Hex(0x8FC6EA), 0f, 0f, 0f, true);
                    else _particles.Add(new Vector2(x, _floor - CloudY + 50f), new Vector2(0f, 800f), 0.68f, 6f, Palette.Hex(0x8FC6EA), 300f, 0f, 0f, true);
                }
                if (steams) for (int j = 0; j < 3; j++) _particles.Add(guest + new Vector2(Particles.Range(-120f, 110f), Particles.Range(-20f, 60f)), new Vector2(Particles.Range(-160f, 160f), Particles.Range(-260f, -60f)), 1.3f, 20f, new Color(Color.White, 0.75f), 0f, 1f, 34f);
                if (i == 12) {
                    if (steams) {
                        _sounds.Sizzle();
                        _heat.Target = 0f;
                        Poke(_guest);
                    } else if (was.TorchIsLit) {
                        _sounds.Sizzle();
                        _particles.Burst(Spot(TorchX, 240f), 9, 120f, 0.9f, 12f, new Color(Palette.Cream, 0.7f), -80f, 12f);
                    }
                    _shown = _shown with { TorchIsLit = next.TorchIsLit, ClothIsWet = next.ClothIsWet, IsWatery = next.IsWatery, IsCool = next.IsCool };
                }
                yield return 0.032f;
            }
        }

        private IEnumerable<float> Lights(Supper next) {
            Carried(_torch, 130f);
            _torch.Go(VolcanoX + 40f, 210f, 0.5f);
            yield return 0.28f;
            _shown = _shown with { TorchIsLit = true };
            _sounds.Sizzle();
            _particles.Burst(Spot(VolcanoX, 360f), 14, 320f, 0.7f, 9f, Palette.LavaHot, 400f);
            yield return 0.2f;
            _torch.Go(TorchX, 8f);
            yield return 0.35f;
            _sounds.Thud(0.5f);
        }

        private IEnumerable<float> Rings() {
            for (int i = 0; i < 3; i++) {
                _ring.Kick(i % 2 == 0 ? 7f : -7f);
                _sounds.Bong();
                Poke(_trike);
                yield return 0.24f;
            }
        }

        private IEnumerable<float> Erupts(Supper next) {
            for (int i = 0; i < 4; i++) {
                _sounds.Lurk();
                _shake = 5f + i * 3f;
                _boil.Target = 1f + i * 0.3f;
                _pot.X.Velocity += i % 2 == 0 ? 400f : -400f;
                yield return 0.16f;
            }
            _end = next.End;
            _sounds.Roar();
            _sounds.Boom();
            _shake = 30f;
            _lava.Target = 1f;
            _particles.Burst(Spot(VolcanoX, 360f), 50, 1000f, 1.5f, 18f, Palette.Lava, 900f);
            foreach (float wait in Move(_pot, 0.5f, Out, new Vector3(330f, 640f, 2.4f + MathF.Tau))) yield return wait;
            _pot.A.Set(2.4f);
            yield return 0.3f;
        }

        private IEnumerable<float> Lands(SupperEnding ending, Supper next) {
            _sounds.Whoosh();
            if (ending is SupperEnding.Flambe or SupperEnding.TakeASeat) _trike.Go(452f, -38f);
            switch (ending) {
                case SupperEnding.LastSupper or SupperEnding.WetBlanket:
                    bool last = ending == SupperEnding.LastSupper;
                    _scale.Target = last ? 2f : 1.5f;
                    foreach (float wait in Move(_guest, 0.45f, In, new Vector3(last ? 560f : 590f, 74f, last ? -0.5f : 0.35f))) yield return wait;
                    _flash = 1f;
                    _end = ending;
                    _sounds.Boom();
                    _sounds.Roar();
                    _shake = last ? 46f : 28f;
                    Dust(Spot(560f, 30f), 50);
                    _particles.Burst(Spot(560f, 60f), 30, 1100f, 1.4f, 20f, Palette.Stone, 800f);
                    yield return 0.6f;
                    yield break;
                case SupperEnding.WrongAddress:
                    foreach (float wait in Move(_guest, 0.5f, Linear, new Vector3(520f, 520f, 0.2f))) yield return wait;
                    _sounds.Horn();
                    _scale.Target = 0.36f;
                    _guestIsFar = true;
                    foreach (float wait in Move(_guest, 0.7f, In, new Vector3(446f, 346f, 0.1f))) yield return wait;
                    _end = ending;
                    _sounds.Thud(-0.5f);
                    _shake = 5f;
                    yield break;
            }

            // A soft one, with everyone watching.
            bool onRex = ending == SupperEnding.TakeASeat;
            _scale.Target = 1.08f;
            foreach (float wait in Move(_guest, 1f, Smooth, new Vector3(onRex ? 962f : SeatX, onRex ? 142f : 88f, 0f))) yield return wait;
            _sounds.Thud(-0.4f);
            _shake = 12f;
            Dust(Spot(onRex ? 962f : SeatX, 10f), 20);
            if (onRex) {
                _end = ending;
                _sounds.Shriek(-0.5f);
                yield break;
            }
            yield return 0.35f;
            switch (ending) {
                case SupperEnding.FiveStars:
                    for (int i = 0; i < 3; i++) {
                        Poke(_guest);
                        _sounds.Crack();
                        yield return 0.22f;
                    }
                    _end = ending;
                    _sounds.Tada();
                    for (_stars = 0f; _stars < 5f; _stars += 0.1f) {
                        if ((int)(_stars + 0.1f) > (int)_stars) _sounds.Chime((int)_stars * 2);
                        yield return 1f / 60f;
                    }
                    _stars = 5f;
                    break;
                case SupperEnding.Flambe:
                    _end = ending;
                    _sounds.Sizzle();
                    _sounds.Roar();
                    _particles.Burst(Spot(TableX, 170f), 30, 520f, 0.9f, 16f, Palette.Lava, -100f);
                    break;
                case SupperEnding.FingerFood:
                    _guestIsHungry = true;
                    _sounds.Ribbit(-1f);
                    yield return 0.5f;
                    _rex.Go(SeatX + 40f, 120f, -0.9f);
                    yield return 0.2f;
                    _sounds.Pop(-0.9f);
                    _sounds.Crack();
                    _end = ending;
                    _guestIsHungry = false;
                    _shake = 10f;
                    break;
                default:
                    for (int i = 0; i < 2; i++) {
                        Poke(_guest);
                        if (ending == SupperEnding.StoneCold) _sounds.Crack();
                        else _sounds.Splash();
                        yield return 0.26f;
                    }
                    _end = ending;
                    _sounds.Ribbit(-0.9f);
                    break;
            }
        }

        private Vector2 _clothFrom;
        /// <summary>How far the cloth is from the hand to the guest.</summary>
        private float _clothFlies = 1f;
        private float _flash, _stars = 5f;
        private bool _digs, _guestIsFar, _guestIsHungry;
    }
}
