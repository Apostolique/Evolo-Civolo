using System;
using Apos.Shapes;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class FlightStage {
        public override void DrawSky(Matrix view) {
            _skyIsOld = false;
            Era sky = Sky;

            _pen.Sb.Begin(view);
            _pen.F = new Frame(new Vector2(Width / 2f, MathF.Min(Sea, _middle + 900f)));
            _pen.Alpha = 1f;
            _pen.Circle(0, 0, 4000f, sky.Sky4);
            _pen.Circle(0, 0, 1330f, sky.Sky3);
            _pen.Circle(0, 0, 1040f, sky.Sky2);
            _pen.Circle(0, 0, 760f, sky.Sky1);
            _pen.Circle(0, 0, 480f, sky.Sky0);
            float stars = MathHelper.Clamp(_altitude.Value * 0.35f - 0.4f, 0f, 0.8f);
            if (stars > 0f) {
                foreach (Vector3 s in _stars) _pen.Sb.FillCircle(new Vector2(s.X, s.Y), s.Z, new Color(Palette.Cream, stars));
            }
            _pen.Sb.End();
        }
        /// <summary>It gets darker on the way up.</summary>
        private Era Sky {
            get {
                float t = MathHelper.Clamp(_altitude.Value - 1f, 0f, 2.999f);
                return Era.Lerp(_eras[(int)t], _eras[(int)t + 1], t % 1f);
            }
        }

        public override void Draw(Matrix view) {
            Vector2 shake = _shake < 0.3f ? Vector2.Zero : new Vector2(MathF.Sin(_time * 71f), MathF.Cos(_time * 83f)) * _shake;
            float size = MathF.Max(0.001f, _pop.Value);
            Matrix pop =
                Matrix.CreateTranslation(-Width / 2f, -_middle, 0f) *
                Matrix.CreateScale(size, size, 1f) *
                Matrix.CreateTranslation(Width / 2f + shake.X, _middle + shake.Y, 0f);

            _pen.Alpha = 1f;
            _pen.Sb.Begin(view);
            DrawBackground();
            DrawGeese();
            _pen.Sb.End();

            _pen.Sb.Begin(pop * view);
            DrawPlane();
            DrawPeople();
            _pen.Sb.End();

            _pen.Sb.Begin(view);
            DrawFront();
            _particles.Draw(_pen);
            DrawLock();
            DrawHeart();
            DrawHeld();
            DrawFinger();
            _pen.Sb.End();

            _pen.Sb.Begin(view);
            DrawInterface();
            _pen.Sb.End();
        }

        private void DrawBackground() {
            Era sky = Sky;
            float up = _altitude.Value - 2f, sea = Sea;
            float speed = 1f - _runway.Value;

            _pen.F = new Frame(new Vector2(235f, sea - 96f), 0f, 1.5f);
            _pen.Circle(0, 0, 96, new Color(Palette.LavaHot, 0.25f));
            _pen.Circle(0, 0, 74, Palette.Hex(0xFFC15E));

            Color puff = Color.Lerp(sky.Sky1, Palette.Cream, 0.3f);
            for (int i = 0; i < 5; i++) {
                float x = 1500f - (i * 390f + _time * (38f + i * 11f) * MathF.Max(0.15f, speed)) % 1950f;
                float y = _middle - 520f + i * 317f % 900f + up * (150f + 30f * i);
                _pen.F = new Frame(new Vector2(x, y), 0f, 0.6f + i % 3 * 0.24f, i % 2 == 0);
                _set.Cumulus(Color.Lerp(puff, sky.Sky2, i % 2 * 0.4f));
            }

            _pen.Sb.FillRectangle(new Vector2(-4000f, sea), new Vector2(9000f, 4000f), sky.Crust);
            _pen.Sb.FillRectangle(new Vector2(-4000f, sea + 210f), new Vector2(9000f, 4000f), sky.Deep);
            for (int i = 0; i < 9; i++) {
                float x = 1300f - (i * 211f + _time * (60f + i % 3 * 24f) * speed) % 1900f, y = sea + 26f + i * 47 % 170;
                _pen.Sb.FillLine(new Vector2(x, y), new Vector2(x + 46f + i % 4 * 18f, y), 3.5f, new Color(sky.Mantle, 0.8f));
            }

            if (_end == FlightEnding.RoundTrip) DrawAirport(sea);
            if (_runway.Value > 0.01f) DrawRunway();
            if (_drop.Shown) {
                _pen.F = new Frame(_drop.At, _drop.At.Y * 0.01f, 0.9f);
                _set.Cart(_time, false);
            }
        }
        private void DrawAirport(float sea) {
            float x = 1500f - _airport * 330f % 2300f;
            _pen.F = new Frame(new Vector2(x, sea + 14f), 0f, 1.25f);
            _pen.Oval(0, 0, 330, 26, Palette.Hex(0x3E9D6B));
            _pen.Box(-70, 14, 330, 10, Palette.Hex(0x4B4468), 4);
            for (int i = 0; i < 5; i++) _pen.Box(-200 + i * 62, 15, 26, 3, Palette.Cream);
            Tower();
            for (int i = 0; i < 3; i++) {
                _pen.F = new Frame(new Vector2(x + 5f - i * 78f, sea + 4f), 0f, 0.6f);
                _art.Body(_time + i, i == 0 ? Palette.LavaHot : i == 1 ? Palette.WaterLight : Palette.Hex(0xFF7FA5), Palette.Ink, 0f, 1f);
            }
        }
        private void Tower() {
            _pen.Box(190, 74, 44, 130, Palette.Cream, 4);
            _pen.Triangle(150, 176, 230, 176, 172, 130, Palette.Hex(0x4B4468), 3);
            _pen.Triangle(230, 176, 208, 130, 172, 130, Palette.Hex(0x4B4468), 3);
            _pen.Box(190, 158, 66, 22, Palette.LavaHot, 3);
            _pen.Box(190, 184, 92, 12, Palette.Red, 5);
            _pen.Line(190, 190, 190, 218, 3, Palette.Cream);
            _pen.Circle(190, 220, 6, MathF.Sin(_time * 5f) > 0f ? Palette.Red : Palette.Hex(0x7C3348));
        }
        private void DrawRunway() {
            float y = MathHelper.Lerp(_height + 260f, _middle + 350f, Smooth(MathHelper.Clamp(_runway.Value, 0f, 1f)));
            _pen.F = new Frame(new Vector2(-132f, y), 0f, 0.95f);
            Tower();
            _pen.Sb.FillRectangle(new Vector2(-4000f, y - 14f), new Vector2(9000f, 4000f), Palette.Hex(0x2F8F68));
            _pen.Sb.FillRectangle(new Vector2(-4000f, y), new Vector2(9000f, 84f), Palette.Hex(0x3B3558));
            for (int i = -12; i < 24; i++) {
                _pen.Sb.FillRectangle(new Vector2(i * 130f, y + 38f), new Vector2(70f, 9f), Palette.Cream, 4f);
                _pen.Sb.FillCircle(new Vector2(i * 130f + 100f, y + 4f), 8f, (i + (int)(_time * 5f)) % 3 == 0 ? Palette.LavaHot : Palette.Hex(0xA0762F));
            }
        }

        private void DrawGeese() {
            if (_flock.Value > 0.01f) {
                for (int i = 0; i < 7; i++) {
                    // Two rows that meet in front of the plane.
                    float side = i < 4 ? -1f : 1f, n = i < 4 ? i + 1 : i - 3;
                    var to = side < 0f ? new Vector2(800f - n * 195f, _middle - 385f - n * 42f) : new Vector2(970f - n * 205f, _middle + 305f + n * 34f);
                    Vector2 at = Vector2.Lerp(to + new Vector2(-1300f, side * 200f), to, _flock.Value) + new Vector2(MathF.Sin(_time + i) * 10f, MathF.Sin(_time * 2f + i * 1.7f) * 12f);
                    _pen.F = new Frame(at, 0f, 0.95f);
                    _set.Goose(_time + i * 0.37f);
                }
            }
            _pen.F = new Frame(GooseAt - new Vector2(0f, Hop(_gooseTime / 0.35f) * 26f), 0f, 1.15f);
            bool salad = _end == FlightEnding.FrequentFlyers;
            _set.Goose(_time * (salad ? 1.5f : 1f), salad);
        }

        private void DrawPlane() {
            Frame b = Body;
            Color outside = Sky.Sky1;
            if (_end == FlightEnding.Submarine && _altitude.Value < 0.6f) outside = Palette.Water;

            _pen.F = b;
            if (_neck.Value > 1.15f) DrawGiraffe();
            _pen.F = b;
            if (Usable) Outline(() => {
                _set.Back();
                _set.Hull(_time, 0f);
                _set.Engine(_time);
            });
            _set.Back();
            _set.Wheels(_runway.Value);
            _set.Hull(_time, MathHelper.Clamp(_hole.Value, 0f, 1.1f));
            _set.Engine(_time);
            if (_end == FlightEnding.Submarine) {
                _pen.Line(-60, 210, -60, 306, 11, Palette.Hex(0x4B4468));
                _pen.Line(-60, 306, -26, 306, 13, Palette.Hex(0x4B4468));
                _pen.Circle(-16, 306, 9, Palette.WaterLight);
            }
            _set.Rooms(outside, _time);

            // Someone packed a lot.
            _pen.Box(252, FlightSprites.Hold + 34, 96, 68, Palette.Hex(0xC9824A), 5);
            _pen.Box(252, FlightSprites.Hold + 34, 96, 10, Palette.Hex(0xE3A868));
            _pen.Box(334, FlightSprites.Hold + 28, 54, 56, Palette.Hex(0x4B7BE0), 9);
            _pen.Box(334, FlightSprites.Hold + 60, 22, 9, Palette.Ink, 3);
            _pen.Box(334, FlightSprites.Hold + 28, 54, 8, Palette.LavaHot);
            _pen.Box(-222, FlightSprites.Hold + 24, 60, 48, Palette.Hex(0xE0607E), 9);
            _pen.Box(-222, FlightSprites.Hold + 52, 22, 9, Palette.Ink, 3);

            _set.Exit(MathHelper.Clamp(_exit.Value, 0f, 1f), outside, _time);
            if (_exit.Value < 0.3f) {
                // Nobody opens it twice.
                if (Usable && _shown.CanUse(Stunt.Exit)) Outline(() => _set.Handle(_pull));
                _set.Handle(_pull);
            }

            _pen.F = b.Move(_binAt.X, _binAt.Y);
            _set.Bin(MathHelper.Clamp(_bin.Value, 0f, 1f));
            if (_shown.Salad && _grab != Grab.Salad) {
                _pen.F = b.Move(_saladAt.X, _saladAt.Y - 20f + 14f * Tug(Stunt.FeedGiraffe), 0f, 0.92f);
                if (Usable) Outline(_set.Salad);
                _set.Salad();
            }
            _pen.F = b.Move(_signAt.X, _signAt.Y, 0f, 1f + 0.12f * Tug(Stunt.Sign));
            float light = MathHelper.Clamp(_light.Value, 0f, 1f);
            if (Usable) Outline(() => _set.Sign(light));
            _set.Sign(light);

            _pen.F = b;
            float wheel = _end == FlightEnding.UnaccompaniedMinor ? 0.5f : MathF.Sin(_time * 1.9f) * 0.2f + _tip.Value;
            _set.Controls(_time, _shown.Won ? 0f : wheel);
        }

        private void DrawPeople() {
            Frame b = Body;
            if (_neck.Value <= 1.15f) {
                _pen.F = b;
                DrawGiraffe();
            }

            _pen.F = b.Move(KidX(0), FlightSprites.Floor);
            if (_seated && _kid.Shown && !_wired) {
                Stand(_kid);
                _pen.F = _pen.F.Move(0f, 0f, 0f, 1.12f);
                _set.KidSitting(_time);
            } else {
                _pen.F = _pen.F.Move(0f, 0f, 0f, 1.12f);
                _set.Seat();
            }

            if (_cart.Shown) {
                float rattle = MathF.Sin(_time * 55f) * 3f * _rattle;
                _pen.F = b.Move(_cart.At.X + rattle, _cart.At.Y, 0f, _cartSize);
                _set.Cart(_time, !_shown.CartIsLoose, _shown.CaptainIsAwake ? 0.3f : _wired ? 0f : 1f);
                if (!_shown.CaptainIsAwake && !_wired) Steam(b.At(_cart.At.X + 16f, _cart.At.Y + 148f));
            }

            if (_captain.Shown) {
                float up = _poked == _captain ? Hop(_pokeTime / 0.3f) * 14f : 0f;
                _pen.F = b.Move(_captain.At.X, _captain.At.Y + up, 0f, _captainSize);
                bool spa = _end == FlightEnding.SpaDay;
                _set.Captain(_time, _shown.CaptainIsAwake, _shown.CaptainIsAwake && !_shown.Won, !spa && _end != FlightEnding.UnaccompaniedMinor);
                if (spa) {
                    _pen.F = b.Move(_captain.At.X + 11f, _captain.At.Y + (119f + MathF.Sin(_time * 1.8f) * 2f) * _captainSize, 0.42f, _captainSize);
                    _set.Spa();
                    Notes(b.At(_captain.At.X + 30f, 104f));
                } else if (!_shown.CaptainIsAwake) {
                    Zeds(b.At(_captain.At.X + 30f, 122f));
                }
            }

            if ((!_seated || _wired) && _kid.Shown) DrawKid(b);

            _pen.F = b;
            _set.CockpitDoor(MathHelper.Clamp(_door.Value, 0f, 1f));
            for (int i = 0; i < _splats; i++) {
                var (x, y, size, color) = _mess[i];
                _set.Splat(x, y, size, Palette.Hex(color));
            }
            if (_end == FlightEnding.SeventhHeaven) {
                Halo(_captain.At.X + 8f, 134f);
                Halo(_kid.At.X, 100f);
                if (!_shown.GiraffeIsFed) Halo(HeadAt.X + 6f, 146f);
                _pen.F = b;
                _set.Halo(-60f, 296f + MathF.Sin(_time * 2f) * 8f, 120f);
            }

            void Halo(float x, float y) {
                _pen.F = b;
                _set.Halo(x, y + MathF.Sin(_time * 2.4f + x) * 4f, 26f);
            }
        }
        private void DrawKid(Frame b) {
            if (_wired) {
                for (int i = 3; i >= 0; i--) {
                    Vector2 at = WiredAt(i * 0.05f);
                    _pen.Alpha = i == 0 ? 1f : 0.28f;
                    _pen.F = b.Move(at.X, at.Y, MathF.Sin((_time - i * 0.05f) * 19f) * 0.3f, _kidSize, MathF.Cos((_time - i * 0.05f) * 5.5f) < 0f);
                    _set.Kid(_time * 2f, 1f, 1f);
                }
                _pen.Alpha = 1f;
                return;
            }
            bool pilot = _end == FlightEnding.UnaccompaniedMinor, happy = _end is FlightEnding.SeventhHeaven;
            Stand(_kid);
            _pen.F = _pen.F.Move(0f, 0f, 0f, _kidSize);
            _set.Kid(_time, _kid.Moving ? 1f : 0f, pilot && _looping || happy ? 1f : 0f, !pilot);
            if (!pilot) return;
            _pen.F = _pen.F.Move(0f, 116f);
            _set.CaptainHat();
        }
        private void Stand(Actor who) {
            float up = _poked == who ? Hop(_pokeTime / 0.3f) * 16f : 0f;
            _pen.F = Body.Move(who.At.X, who.At.Y + up, 0f, 1f, who.Left && who.Moving);
        }

        /// <summary>The back of the giraffe's head.</summary>
        private Vector2 HeadAt {
            get {
                float up = MathF.Max(0f, _neck.Value), look = _look.Value;
                Vector2 at = up <= 1f ? Vector2.Lerp(new Vector2(104f, FlightSprites.Hold + 32f), new Vector2(FlightSprites.HatchX, 78f), up) : new Vector2(FlightSprites.HatchX, 78f + (up - 1f) * 232f);
                at = Vector2.Lerp(at, new Vector2(FlightSprites.DoorX - 26f, 74f), look);
                float bonk = _bonk * MathF.Sin(_time * 40f) * 5f;
                return at + new Vector2(bonk, (MathF.Sin(_time * 1.6f) * 4f - 12f * _bonk) * MathF.Min(1f, up));
            }
        }
        private void DrawGiraffe() {
            float up = MathF.Max(0f, _neck.Value);
            Vector2 head = HeadAt, from = new(2f, FlightSprites.Hold + 66f);
            Vector2 bend = Vector2.Lerp(Vector2.Lerp(new Vector2(60f, -78f), new Vector2(26f, -50f), MathF.Min(1f, up)), new Vector2(10f, 110f), _look.Value);
            Frame f = _pen.F;

            if (up > 0.06f) _pen.Box(FlightSprites.HatchX, -80, 64, 38, Palette.Hex(0x43264C));
            _pen.F = f.Move(-44f, FlightSprites.Hold);
            _set.GiraffeBody(_time, MathF.Sin(_time * 1.8f) * 1.5f);
            _pen.F = f;
            _set.Neck(from, bend, head, _bulge);
            if (_end == FlightEnding.Convertible) {
                float wave = MathF.Sin(_time * 12f) * 9f;
                _pen.Line(head.X - 2f, head.Y - 30f, head.X + 22f, head.Y - 34f, 9f, Palette.Red);
                _pen.Line(head.X - 6f, head.Y - 32f, head.X - 70f, head.Y - 26f + wave, 7f, Palette.Red);
                _pen.Line(head.X - 70f, head.Y - 26f + wave, head.X - 112f, head.Y - 34f - wave, 6f, Palette.Red);
            }
            FlightSprites.Mood mood = _end switch {
                FlightEnding.FreshAir => FlightSprites.Mood.Windy,
                FlightEnding.AirSick => FlightSprites.Mood.Sick,
                FlightEnding.Convertible => FlightSprites.Mood.Cool,
                FlightEnding.SmoothLanding => FlightSprites.Mood.Proud,
                _ => up < 0.5f ? FlightSprites.Mood.Asleep : FlightSprites.Mood.Curious,
            };
            _pen.F = f.Move(head.X, head.Y, up < 0.5f ? 0.12f : MathF.Sin(_time * 1.3f) * 0.06f - (mood == FlightSprites.Mood.Windy ? 0.15f : 0f));
            _set.GiraffeHead(_time, mood);
            _pen.F = f;
        }

        // What's closer than the plane.
        private void DrawFront() {
            if (_cloud.Value > 0.01f) {
                float y = MathHelper.Lerp(_height + 400f, _middle + 262f, MathHelper.Clamp(_cloud.Value, 0f, 1.1f));
                for (int i = 0; i < 9; i++) {
                    _pen.F = new Frame(new Vector2(-840f + i * 345f + MathF.Sin(_time * 0.7f + i) * 8f, y + i % 2 * 34f), 0f, 1.75f, i % 2 == 0);
                    _set.Cumulus(i % 2 == 0 ? Color.White : Palette.Hex(0xF3E2F2));
                }
                _pen.Sb.FillRectangle(new Vector2(-4000f, y + 40f), new Vector2(9000f, 4000f), Palette.Hex(0xB9A2CF));
            }
            if (_altitude.Value < 0.98f) {
                float sea = Sea;
                _pen.Sb.FillRectangle(new Vector2(-4000f, sea), new Vector2(9000f, 4000f), new Color(Palette.Hex(0x1F6FB0), 0.42f));
                _pen.Sb.FillLine(new Vector2(-4000f, sea), new Vector2(5000f, sea), 5f, new Color(Color.White, 0.7f));
                for (int i = 0; i < 3; i++) {
                    float x = (_time * (50f + i * 16f) + i * 430f) % 1500f - 210f;
                    _pen.F = new Frame(new Vector2(i == 1 ? Width - x : x, _middle + 330f + i * 74f - (i == 2 ? 620f : 0f)), 0f, 1.5f, i == 1);
                    Fish(i == 0 ? Palette.LavaHot : i == 1 ? Palette.Hex(0xFF7FA5) : Palette.Lava);
                }
            }
            if (_chute.Value > 0.01f) DrawParachutes();
        }
        private void Fish(Color c) {
            float wag = MathF.Sin(_time * 9f) * 7f;
            _pen.Triangle(-22, 0, -44, 15 + wag, -44, -15 + wag, c, 3);
            _pen.Oval(0, 0, 30, 17, c);
            _pen.Eye(15, 4, 4.5f);
        }
        private void DrawParachutes() {
            bool cart = _end == FlightEnding.NoRefills, both = CaptainIsOut && KidIsOut;
            if (cart) Under(560f, Palette.Hex(0x4B7BE0), 0.95f, () => _set.Cart(_time, false));
            if (CaptainIsOut) Under(both ? 360f : 540f, Palette.Red, 0.9f, () => _set.Captain(_time, _shown.CaptainIsAwake));
            if (KidIsOut) Under(both ? 740f : 540f, Palette.LavaHot, 0.8f, () => _set.Kid(_time, 0f, 1f));

            void Under(float x, Color color, float size, Action draw) {
                float open = MathHelper.Clamp(_chute.Value, 0f, 1.15f), swing = MathF.Sin(_time * 1.3f + x) * 0.12f;
                var at = new Vector2(x + MathF.Sin(_time * 1.3f + x) * 26f, _middle + 330f + 160f * open);
                var hang = new Frame(at, swing, size * MathF.Max(0.05f, open));
                _pen.F = hang.Move(0f, 88f, 0f, 0.95f);
                _set.Parachute(color);
                _pen.F = hang;
                draw();
            }
        }

        private void DrawLock() {
            if (_lockTime > 1.1f) return;
            float t = _lockTime;
            _pen.Alpha = MathHelper.Clamp((1.1f - t) * 4f, 0f, 1f);
            _pen.F = Body.Move(_lockAt.X - 110f * t, _lockAt.Y + 420f * t - 620f * t * t, t * -9f, 1.5f);
            _set.Padlock(true);
            _pen.Alpha = 1f;
        }
        private void DrawHeart() {
            if (_heartTime > 1.4f) return;
            _pen.Alpha = MathHelper.Clamp(1.4f - _heartTime, 0f, 1f);
            _pen.F = new Frame(Body.At(_heartAt.X, _heartAt.Y + _heartTime * 34f), MathF.Sin(_heartTime * 4f) * 0.2f, 1.6f * Back(MathF.Min(1f, _heartTime * 4f)));
            _art.Heart(1f, Palette.Red);
            _pen.Alpha = 1f;
        }

        // What's in the hand goes over everything else.
        private void DrawHeld() {
            if (_grab != Grab.Salad) return;
            Stunt? under = SpotAt();
            foreach (Stunt move in _feeds) {
                var (at, radius) = Target(move);
                bool here = under == move;
                _pen.Sb.BorderCircle(at, radius + (here ? 8f : 0f), new Color(Palette.Cream, here ? 1f : 0.55f), here ? 8f : 5f, dash: new DashStyle(20f, 16f, _time * 0.6f, DashCap.Round, DashSnap.Off));
            }
            _pen.F = new Frame(_held + new Vector2(0f, 22f), MathHelper.Clamp((Hand.X - _held.X) * -0.006f, -0.5f, 0.5f), 1.2f);
            Sticker(_set.Salad);
        }

        // Someone's finger, showing how it's done.
        private void DrawFinger() {
            if (_asking is not Stunt move) return;
            float t = Ask(move), size = 24f;
            Vector2 at;
            switch (move) {
                case Stunt.NoseDown: at = Body.At(440f, -10f); break;
                case Stunt.Shake: at = Body.At(-150f, -160f); break;
                case Stunt.Exit: at = Body.At(FlightSprites.DoorX, 106f - 28f * _pull); break;
                case Stunt.Sign:
                    at = Body.At(_signAt.X, _signAt.Y);
                    size = 32f - 12f * Tug(move);
                    break;
                default: at = Vector2.Lerp(Body.At(_saladAt.X, _saladAt.Y), Target(Stunt.FeedGiraffe).At, Smooth(Ramp(t, 0.2f, 0.8f))); break;
            }
            _pen.Sb.FillCircle(at, size + 5f, new Color(Palette.Ink, 0.35f * Fade()));
            _pen.Sb.FillCircle(at, size, new Color(Palette.Cream, 0.95f * Fade()));

            float Fade() => MathF.Min(1f, MathF.Min(t, 1f - t) * 8f);
        }

        private void Zeds(Vector2 at) {
            for (int i = 0; i < 2; i++) {
                float t = (_time * 0.45f + i * 0.5f) % 1f;
                _pen.F = new Frame(at + new Vector2(t * 30f, -t * 44f), 0f, 0.6f + t * 0.6f);
                _art.Zed(1f, new Color(Palette.Cream, 0.95f * MathF.Min(1f, MathF.Min(t, 1f - t) * 5f)));
            }
        }
        private void Steam(Vector2 at) {
            for (int i = 0; i < 3; i++) {
                float t = (_time * 0.6f + i * 0.33f) % 1f;
                _pen.Sb.FillCircle(at + new Vector2(MathF.Sin(t * 7f + i) * 7f, -t * 46f), 6f + t * 7f, new Color(Palette.Cream, 0.6f * MathF.Min(1f, MathF.Min(t, 1f - t) * 4f)));
            }
        }
        private void Notes(Vector2 at) {
            for (int i = 0; i < 3; i++) {
                float t = (_time * 0.4f + i * 0.33f) % 1f;
                float size = 13f * MathF.Sin(t * MathF.PI);
                if (size > 1f) _pen.Sb.FillStar(at + new Vector2(MathF.Sin(i * 2.4f) * 46f, -t * 60f), 4, size, size * 0.35f, Palette.LavaHot, 1f);
            }
        }

        private void DrawInterface() {
            DrawButtons();
            float y = _middle + 520f;
            if (CardIsUp) {
                DrawCard();
            } else if (_trip.Moves.Count == 0) {
                Centered("NOSEDIVE", Width / 2f + 5f, y + 9f, 112f, 900f, Palette.Ink);
                Centered("NOSEDIVE", Width / 2f, y, 112f, 900f, Palette.Hex(0xFFD23F));
                if (_picked == null) Centered("Someone should be flying this thing.", Width / 2f, y + 116f, 42f, 900f, Palette.Cream);
                DrawMedals();
            } else {
                DrawWay();
                DrawRuns();
            }
        }
        /// <summary>The moves that are left before the airport.</summary>
        private void DrawWay() {
            const float step = 68f;
            float x = (Width - step * (Flight.Length + 0.4f)) / 2f, y = _middle + 640f;
            for (int i = 0; i < Flight.Length; i++) {
                bool gone = i < _trip.Moves.Count;
                _pen.Sb.FillCircle(new Vector2(x + i * step, y), gone ? 5f : 11f, gone ? new Color(Palette.Cream, 0.35f) : Palette.Cream);
            }
            _pen.F = new Frame(new Vector2(x + (_trip.Moves.Count - 1) * step + 10f, y), 0f, 0.62f * MathHelper.Lerp(0.6f, 1f, Newest));
            _set.Small();
            _pen.F = new Frame(new Vector2(x + Flight.Length * step + 8f, y + 30f), 0f, 0.3f);
            _pen.F = _pen.F.Move(-190f, 0f);
            Tower();
        }

        private bool Usable => _trip.Ending == null;

        // The last three are the sea, the light on it, and what's under.
        private static readonly Era[] _eras = [
            new(0xD9694E, 0xB94A5E, 0x8E3763, 0x642A5E, 0x43204F, 0x274B8F, 0x4E7FC0, 0x1B2C62),
            new(0xC4506A, 0x9C3C6A, 0x752F66, 0x53255A, 0x381C49, 0x2A4386, 0x5273B4, 0x1C275A),
            new(0x9A4480, 0x763776, 0x562C69, 0x3C2257, 0x291A45, 0x2B3A78, 0x5063A4, 0x1A2150),
            new(0x5A4FA8, 0x453F92, 0x33317A, 0x252560, 0x191A48, 0x2B3A78, 0x5063A4, 0x1A2150),
        ];
    }
}
