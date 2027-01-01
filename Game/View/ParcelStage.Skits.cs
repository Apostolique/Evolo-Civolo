using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class ParcelStage {
        protected override IEnumerable<float> Act(Letter move, Parcel was, Parcel next) {
            if (move is not (Letter.Climb or Letter.Go)) Take(move);
            IEnumerable<float> skit = move switch {
                Letter.Arch => Arch(),
                Letter.Pillar => Stands("T", PillarX, next),
                Letter.Ladder => Stands("H", LadderX, next),
                Letter.Snip => Snips(),
                Letter.Tape => Opens(next),
                Letter.Wake => Wakes(next),
                Letter.Yarn => Rolls(was, next),
                Letter.Go => Leaves(next),
                Letter.Climb => Climbs(next),
                Letter.Cup => Pours(next),
                Letter.Comb => Combs(next),
                Letter.Pick => Digs(next),
                Letter.Close => Closes(next),
                Letter.Hole => Squeezes(next),
                _ => Moves(next),
            };
            foreach (float wait in skit) yield return wait;
            _flying = null;
            // She comes back from wherever she was.
            if (was.IsAway && !next.IsAway && next.End is null or ParcelEnding.Folded or ParcelEnding.Shipped) {
                yield return 0.15f;
                _sounds.Meow(0.1f);
                foreach (float wait in Hops(BoxX + 20f, BoxHeight + 12f, 0.45f)) yield return wait;
                _sounds.Thud(-0.4f);
                _shake = 9f;
                _shown = next with { End = null };
            }
            if (next.End == ParcelEnding.Folded) {
                yield return 0.2f;
                _sounds.Creak();
                _end = next.End;
                _fold.Target = 1f;
                yield return 0.12f;
                _sounds.Boom();
                _shake = 20f;
                _particles.Burst(Spot(BoxX, 60f), 24, 520f, 0.8f, 13f, Palette.Hex(0xEBDCC4), 500f);
                Settle();
                yield return 0.5f;
            } else if (next.End == ParcelEnding.Shipped) {
                yield return 0.2f;
                _sounds.Ding();
                yield return 0.35f;
                _end = next.End;
                _sounds.Whoosh();
                _lift.Target = 1f;
                yield return 0.8f;
                _sounds.Meow(0.3f);
            }
        }
        /// <summary>The letter leaves the title. When there are a few of them, it's the one that was picked.</summary>
        private void Take(Letter move) {
            Tile tile = _held;
            if (tile == null || tile.Grip != null && !Array.Exists(tile.Grip.Drops, d => d == move)) tile = Array.Find(_letters, l => !IsGone(l) && Array.Exists(l.Grip.Drops, d => d == move));
            Use(_rings, tile, _shown.Rolled);
            Use(_tees, tile, _shown.HasPillar ? 1 : 0);
            _flying = tile;
            _tool.Put(_carry.X, _floor - _carry.Y);
            _grown = 1.25f;
            _tint = ParcelSprites.Gold;

            static void Use(Tile[] tiles, Tile tile, int next) {
                int at = Array.IndexOf(tiles, tile);
                if (at > next) (tiles[at], tiles[next]) = (tiles[next], tiles[at]);
            }
        }
        /// <summary>It goes somewhere while it gets bigger or smaller.</summary>
        private IEnumerable<float> Fly(float x, float y, float turn, float size, float length = 0.3f) {
            var from = new Vector4(_tool.X.Value, _tool.Y.Value, _tool.A.Value, _grown);
            for (float t = 0f; t < length; t += 1f / 60f) {
                Vector4 at = Vector4.Lerp(from, new Vector4(x, y, turn, size), Smooth(t / length));
                _tool.Put(at.X, at.Y, at.Z);
                _grown = at.W;
                yield return 1f / 60f;
            }
            _tool.Put(x, y, turn);
            _grown = size;
        }
        private IEnumerable<float> Hops(float x, float y, float length) {
            _runs = true;
            foreach (float wait in Jump(_cat, x, y, length, 190f)) yield return wait;
            _runs = false;
        }

        private IEnumerable<float> Arch() {
            foreach (float wait in Fly(ArchX, ArchTall * 0.5f + 8f, MathF.PI, ArchTall / ParcelSprites.Tall / _size)) yield return wait;
            _sounds.Pop();
            _shown = _shown with { HasArch = true };
            yield return 0.2f;
        }
        private IEnumerable<float> Stands(string letter, float x, Parcel next) {
            float tall = letter == "T" ? BoxHeight - 16f : LadderTall;
            _sounds.Whoosh();
            foreach (float wait in Fly(x, tall * 0.5f + 12f, 0f, tall / ParcelSprites.Tall / _size, 0.35f)) yield return wait;
            _sounds.Thud(-0.2f);
            _shake = 7f;
            _shown = _shown with { HasPillar = next.HasPillar, HasLadder = next.HasLadder };
            Poke(_man);
            yield return 0.2f;
        }
        private IEnumerable<float> Snips() {
            // All around the line.
            for (float t = 0f; t < 1f; t += 1f / 54f) {
                float a = MathF.PI * (1f - Ramp(t, 0.25f, 0.75f)), up = t < 0.25f ? t * 4f : t > 0.75f ? (1f - t) * 4f : 1f;
                _tool.Put(ArchX + MathF.Cos(a) * 66f, 10f + up * (ArchTall - 76f) + MathF.Sin(a) * 66f, MathF.Sin(t * 60f) * 0.3f);
                if ((int)(t * 7f) != (int)((t - 1f / 54f) * 7f)) _sounds.Tick();
                yield return 1f / 60f;
            }
            _sounds.Crack();
            _shown = _shown with { IsCut = true };
            _particles.Burst(Spot(ArchX, 110f), 16, 320f, 0.6f, 9f, ParcelSprites.CardLight, 600f);
            yield return 0.25f;
        }
        private IEnumerable<float> Rolls(Parcel was, Parcel next) {
            float low = _size * ParcelSprites.Tall * 0.5f;
            foreach (float wait in Fly(OutX - 110f, low, -1.2f, 1f, 0.22f)) yield return wait;
            _sounds.Tick();
            if (!was.IsAwake) {
                // She doesn't even look.
                foreach (float wait in Fly(Width + 120f, low, -5.5f, 1f, 0.55f)) yield return wait;
                _sounds.SnoreIn();
                yield return 0.3f;
                _shown = next with { End = null };
                yield break;
            }
            _sounds.Meow(0.3f);
            if (was.IsAway) {
                Poke(_cat);
                yield return 0.2f;
            } else {
                foreach (float wait in Hops(OutX, 0f, 0.45f)) yield return wait;
                _sounds.Thud(-0.4f);
                _shake = 8f;
            }
            _shown = next with { End = null };
        }
        private IEnumerable<float> Wakes(Parcel next) {
            // The letter that's also a bee.
            _sounds.Buzz();
            _isBee = true;
            for (float t = 0f; t < 0.7f; t += 1f / 60f) {
                float a = t * 13f;
                Vector2 at = _cat.At(_floor) - new Vector2(90f + 110f * MathF.Cos(a), 130f + 70f * MathF.Sin(a));
                _tool.Put(at.X, _floor - at.Y, MathF.Sin(t * 30f) * 0.3f);
                _grown = 0.8f;
                yield return 1f / 60f;
            }
            _shown = _shown with { IsAwake = true };
            Poke(_cat);
            _sounds.Meow();
            foreach (float wait in Fly(Width + 120f, BoxHeight + 420f, 0f, 0.8f, 0.4f)) yield return wait;
            _isBee = false;
            _shown = next with { End = null };
        }

        private IEnumerable<float> Opens(Parcel next) {
            for (float t = 0f; t < 0.45f; t += 1f / 60f) {
                _tool.Put(BoxX - 120f + 240f * t / 0.45f, BoxHeight + 6f, MathF.Sin(t * 60f) * 0.3f);
                yield return 1f / 60f;
            }
            _sounds.Crack();
            _isOpen = true;
            _flying = null;
            _lid.Target = 1f;
            yield return 0.35f;
            // An open box. She can't help it.
            Poke(_cat);
            _sounds.Meow(0.3f);
            yield return 0.3f;
            bool leaves = next.End == ParcelEnding.TradingPlaces;
            if (leaves) {
                _sounds.Whoosh();
                _walks = true;
                foreach (float wait in Move(_man, 0.25f, Linear, new Vector3(ArchX, 14f, 0f))) yield return wait;
            }
            foreach (float wait in Hops(BoxX + (leaves ? 0f : 20f), leaves ? 12f : 46f, 0.5f)) yield return wait;
            _sounds.Boom();
            _shake = 18f;
            _end = next.End;
            _isOpen = false;
            if (!leaves) {
                _sounds.Shriek();
                yield break;
            }
            _man.Put(BoxX + 340f, 0f);
            foreach (float wait in Move(_man, 0.3f, Linear, new Vector3(OutX - 10f, 0f, 0f))) yield return wait;
            _walks = false;
            _sounds.Tada();
            yield return 0.4f;
            _sounds.Meow(-0.5f);
        }
        private IEnumerable<float> Leaves(Parcel next) {
            _walks = true;
            foreach (float wait in Move(_man, 0.4f, Linear, new Vector3(ArchX, 14f, 0f))) yield return wait;
            _man.Put(BoxX + 340f, 0f);
            _sounds.Ding();
            foreach (float wait in Move(_man, 0.35f, Linear, new Vector3(OutX - 60f, 0f, 0f))) yield return wait;
            _walks = false;
            yield return 0.25f;
            _shown = _shown with { IsAwake = true };
            Poke(_cat);
            _sounds.Meow(-0.4f);
            yield return 0.25f;
            _end = next.End;
            foreach (float wait in Hops(OutX + 24f, 0f, 0.4f)) yield return wait;
            _sounds.Thud(-0.4f);
            _shake = 10f;
            yield return 0.15f;
            _sounds.Shriek(0.2f);
        }
        private IEnumerable<float> Climbs(Parcel next) {
            foreach (float wait in Move(_man, 0.3f, Linear, new Vector3(LadderX + 8f, 12f, 0f))) yield return wait;
            _sounds.Tick();
            foreach (float wait in Move(_man, 0.35f, In, new Vector3(LadderX + 8f, BoxHeight - 196f, 0f))) yield return wait;
            _end = next.End;
            _sounds.Bong();
            _shake = 10f;
            _particles.Burst(Spot(LadderX, BoxHeight - 14f), 12, 320f, 0.7f, 10f, Palette.LavaHot, 300f);
            Poke(_cat);
            yield return 0.4f;
        }
        private IEnumerable<float> Pours(Parcel next) {
            float tall = CupTall / ParcelSprites.Tall / _size;
            foreach (float wait in Fly(OutX, CupTall * 0.5f, 0f, tall)) yield return wait;
            _sounds.Ding();
            yield return 0.2f;
            _shown = _shown with { IsAwake = true };
            Poke(_cat);
            _sounds.Meow(0.3f);
            yield return 0.25f;
            foreach (float wait in Hops(OutX, CupTall, 0.45f)) yield return wait;
            _end = next.End;
            _flying = null;
            _sounds.Splash();
            yield return 0.3f;
        }
        private IEnumerable<float> Combs(Parcel next) {
            for (float t = 0f; t < 0.9f; t += 1f / 60f) {
                _tool.Put(BoxX - 30f + 170f * MathF.Abs(MathF.Sin(t * 7f)), BoxHeight + 170f, -0.4f);
                if (Times(40f, 1f / 60f) > 0) _particles.Add(_tool.At(_floor), new Vector2(Particles.Range(60f, 300f), Particles.Range(-260f, -60f)), 0.8f, 11f, ParcelSprites.Fluff, 300f);
                if ((int)(t * 5f) != (int)((t - 1f / 60f) * 5f)) _sounds.Sizzle();
                yield return 1f / 60f;
            }
            _shown = _shown with { IsAwake = true };
            _end = next.End;
            _sounds.Meow();
            yield return 0.2f;
            _sounds.Meow(0.4f);
        }
        private IEnumerable<float> Digs(Parcel next) {
            for (int i = 0; i < 3; i++) {
                foreach (float wait in Fly(ManX + 50f, 130f, 0.4f, 1.1f, 0.12f)) yield return wait;
                foreach (float wait in Fly(ManX + 60f, 60f, -0.9f, 1.1f, 0.08f)) yield return wait;
                _sounds.Crack();
                _shake = 9f;
                _particles.Burst(Spot(ManX + 20f, 14f), 10, 360f, 0.6f, 10f, ParcelSprites.CardLight, 800f);
            }
            _end = next.End;
            _flying = null;
            _sounds.Shriek();
            float x = _tees[_shown.HasPillar ? 1 : 0].X;
            foreach (float wait in Move(_man, 0.45f, In, new Vector3(x, -206f, 0f))) yield return wait;
            _sounds.Thud(-0.2f);
            _shake = 8f;
        }
        private IEnumerable<float> Closes(Parcel next) {
            _tint = Palette.Red;
            foreach (float wait in Fly(ManX + 20f, 230f, 0f, 3f, 0.2f)) yield return wait;
            _sounds.Beep(-0.6f);
            yield return 0.35f;
            _end = next.End;
            _flying = null;
            _iris.Target = 1f;
            _sounds.Lost();
            yield return 0.6f;
        }
        private IEnumerable<float> Squeezes(Parcel next) {
            foreach (float wait in Fly(ArchX, 200f, 0f, HoleTall / ParcelSprites.Tall / _size)) yield return wait;
            _sounds.Pop();
            yield return 0.15f;
            _sounds.Whoosh();
            foreach (float wait in Jump(_man, ArchX - 30f, 110f, 0.3f, 60f, 0.8f)) yield return wait;
            _end = next.End;
            _flying = null;
            _sounds.Boing(-0.4f);
            yield return 0.3f;
            _sounds.Creak();
        }
        private IEnumerable<float> Moves(Parcel next) {
            foreach (float wait in Fly(FlagX, FlagTall * 0.5f + 12f, 0f, FlagTall / ParcelSprites.Tall / _size)) yield return wait;
            _sounds.Thud();
            _end = next.End;
            _flying = null;
            Poke(_man);
            _sounds.Tune();
            yield return 0.4f;
        }

        private const float ArchTall = 218f, LadderTall = 300f, CupTall = 250f, HoleTall = 190f, FlagX = 196f, FlagTall = 300f;
        private float _grown = 1f;
        private Color _tint;
        private bool _isBee, _isOpen, _walks, _runs;
    }
}
