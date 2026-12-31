using System;
using System.Collections.Generic;
using Apos.Shapes;
using Microsoft.Xna.Framework;
using MonoGame.Extended;

namespace GameProject {
    public partial class HouseStage {
        public override void DrawSky(Matrix view) {
            _skyIsOld = false;
            Era sky = Sky;

            _pen.Sb.Begin(view);
            _pen.F = new Frame(new Vector2(Width / 2f, _ground));
            _pen.Alpha = 1f;
            _pen.Circle(0, 0, 4000f, sky.Sky4);
            float night = 1f - _dawn.Value;
            foreach (Vector3 s in _stars) _pen.Sb.FillCircle(new Vector2(s.X, s.Y), s.Z, new Color(Palette.Cream, 0.6f * MathF.Max(0f, night)));
            _pen.Circle(0, -100, 1330f, sky.Sky3);
            _pen.Circle(0, -100, 1080f, sky.Sky2);
            _pen.Circle(0, -100, 850f, sky.Sky1);
            _pen.Circle(0, -100, 640f, sky.Sky0);
            _pen.Sb.End();
        }

        public override void Draw(Matrix view) {
            Vector2 shake = _shake < 0.3f ? Vector2.Zero : new Vector2(MathF.Sin(_time * 71f), MathF.Cos(_time * 83f)) * _shake;
            var foot = new Vector2(Width / 2f, _ground);
            Matrix pop =
                Matrix.CreateTranslation(-foot.X, -foot.Y, 0f) *
                Matrix.CreateScale(1f, MathF.Max(0.001f, _pop.Value), 1f) *
                Matrix.CreateTranslation(foot.X + shake.X, foot.Y + shake.Y, 0f);

            _pen.Alpha = 1f;
            _pen.Sb.Begin(view);
            DrawMoon();
            DrawGround();
            _pen.Sb.End();

            _pen.Sb.Begin(pop * view);
            DrawWalls();
            DrawFurniture();
            DrawPeople();
            DrawDarkness();
            DrawRoof();
            DrawGlow();
            DrawTargets();
            _pen.Sb.End();

            _pen.Sb.Begin(view);
            _particles.Draw(_pen);
            DrawBolt();
            _pen.F = new Frame(_cloudAt, 0f, MathF.Min(1f, _pop.Value));
            if (Usable) Outline(() => _art.Cloud(1f));
            _art.Cloud(1f);
            DrawHeld();
            DrawFinger();
            _pen.Sb.End();

            _pen.Sb.Begin(view);
            DrawInterface();
            if (_flash > 0f) {
                _pen.F = new Frame(foot);
                _pen.Box(0, 0, 6000, 6000, new Color(Palette.Cream, _flash * 0.35f));
            }
            _pen.Sb.End();
        }

        /// <summary>The evening turns into the night, and the last hours turn into the morning.</summary>
        private Era Sky {
            get {
                float h = _hour.Value;
                Era sky = h < 4f ? Era.Lerp(_evening, _midnight, MathHelper.Clamp(h / 4f, 0f, 1f)) : Era.Lerp(_midnight, _early, MathHelper.Clamp((h - 7f) / 5f, 0f, 1f));
                return Era.Lerp(sky, _morning, MathHelper.Clamp(_dawn.Value, 0f, 1f));
            }
        }

        private void DrawMoon() {
            float a = MathF.PI * MathHelper.Lerp(0.93f, 0.07f, _hour.Value / Night.Length);
            _pen.F = new Frame(P(Width / 2f + MathF.Cos(a) * 455f, 590f + MathF.Sin(a) * 690f - 900f * _dawn.Value), 0f, 0.85f);
            _pen.Circle(0, 0, 84, new Color(Palette.Cream, 0.1f));
            _art.Moon();
            if (_dawn.Value > 0.01f) {
                _pen.F = new Frame(P(930f, MathHelper.Lerp(-150f, 860f, _dawn.Value)));
                _art.Sun(_time, 0f, 0f);
            }
        }

        private void DrawGround() {
            Era sky = Sky;
            _pen.F = new Frame(P(0f, 0f));
            _pen.Oval(-60, -40, 420, 130, sky.Mantle);
            _pen.Oval(1180, -30, 380, 160, sky.Mantle);
            _pen.Box(Width / 2f, -1500, 9000, 3000, sky.Crust);
            _pen.Box(Width / 2f, -1530, 9000, 3000, sky.Deep);
            Color stone = Color.Lerp(sky.Deep, sky.Mantle, 0.45f);
            for (int i = 0; i < 9; i++) _pen.Oval(-30 + i * 143, -110 - i % 3 * 150, 34 + i % 4 * 9, 13, stone);
        }

        private Color RoomColor(Room room) => room switch {
            Room.Attic => Palette.Hex(0x7A64A8),
            Room.Bedroom => Palette.Hex(0x6FA3D8),
            Room.Parlor => Palette.Hex(0xE8906B),
            _ => Palette.Hex(0x7CC79B),
        };

        private void DrawWalls() {
            _pen.F = new Frame(P(0f, 0f));
            Color outside = Palette.Hex(0x4A3A6E), beam = Palette.Hex(0x5A3448), brick = Palette.Hex(0xB26558);

            _pen.Box(_chimney, 940, 84, 160, brick, 2);
            _set.Bricks(_chimney - 42, _chimney + 42, 866, _chimneyTop - 24);
            _pen.Box(_chimney, _chimneyTop - 12, 110, 24, Palette.Hex(0x7A3E33), 5);

            _pen.Box(570, 292, 912, 604, outside, 8);
            // It's always a bit dark up there.
            float gloom = 1f - MathHelper.Clamp(_dawn.Value, 0f, 1f);
            _pen.Triangle(110, _attic - 10, 1030, _attic - 10, 570, 950, Color.Lerp(RoomColor(Room.Attic), Palette.Hex(0x574883), gloom));

            Color wall = RoomColor(Room.Bedroom);
            _pen.Box(570, 450, 876, 276, wall, 4);
            for (int i = 0; i < 11; i++) _pen.Box(172 + i * 80, 450, 26, 276, Color.Lerp(wall, Color.White, 0.13f));
            wall = RoomColor(Room.Parlor);
            _pen.Box((_west + _divide) / 2f, 147, _divide - _west, 294, wall, 4);
            _pen.Box((_west + _divide) / 2f, 40, _divide - _west, 80, Color.Lerp(wall, Palette.Ink, 0.2f));
            wall = RoomColor(Room.Kitchen);
            _pen.Box((_divide + _east) / 2f, 147, _east - _divide, 294, wall, 4);
            for (int y = 0; y < 3; y++) {
                for (int x = 0; x < 9; x++) {
                    if ((x + y) % 2 == 0) _pen.Box(_divide + 23 + x * 45, 24 + y * 45, 42, 42, Color.Lerp(wall, Color.White, 0.25f), 3);
                }
            }

            float light = MathHelper.Clamp(_light.Value, 0f, 1f), fire = MathHelper.Clamp(_fire.Value, 0f, 1f);
            if (light > 0.01f) {
                Glow(P(724f, _attic - 74f), 270f, 0.34f * light, _upstairs, _attic - 14f, _west, _east);
                Glow(P(424f, _upstairs - 64f), 230f, 0.34f * light, 0f, _upstairs - 16f, _west, _divide);
                Glow(P(850f, _upstairs - 64f), 230f, 0.34f * light, 0f, _upstairs - 16f, _divide, _east);
            }
            if (fire > 0.01f) Glow(P(_chimney, 50f), 330f * Flicker, 0.6f * fire, 0f, _upstairs - 16f, _west, _divide, _firelight);

            // The chimney goes through every floor.
            _pen.Box(_chimney, 745, 84, 310, Color.Lerp(brick, Palette.Ink, 0.3f * gloom));
            _set.Bricks(_chimney - 42, _chimney + 42, 602, 895, 0.3f * gloom);
            _pen.Box(_chimney, 450, 84, 276, brick);
            _set.Bricks(_chimney - 42, _chimney + 42, 312, 588);
            _pen.Box(_chimney, 225, 84, 150, brick);
            _set.Bricks(_chimney - 42, _chimney + 42, 155, 296);

            _pen.Box(570, _upstairs - 8, _east - _west, 16, beam);
            _pen.Box(570, _attic - 6, _east - _west, 16, beam);
            _pen.Box(_divide, 268, 16, 60, beam, 3);
        }

        private void DrawFurniture() {
            House h = _shown;
            Era sky = Sky;

            // Attic
            _pen.F = new Frame(P(655f, 770f));
            _pen.Circle(0, 0, 46, Palette.Hex(0x3B2D63));
            _pen.Circle(0, 0, 37, sky.Sky1);
            _pen.Line(-36, 0, 36, 0, 3, Palette.Hex(0x3B2D63));
            _pen.Line(0, -36, 0, 36, 3, Palette.Hex(0x3B2D63));
            _pen.F = new Frame(P(280f, _attic));
            _pen.Box(0, 26, 70, 52, Palette.Hex(0xC98A57), 3);
            _pen.Box(0, 26, 12, 52, Palette.Hex(0xE9B872), 1);
            _pen.F = new Frame(P(_aboveTheTrunk.X, _attic), 0f, 1f + 0.02f * MathF.Sin(_time * 40f) * (_lid.Moving ? 1f : 0f));
            _set.Trunk(MathF.Max(0f, _lid.Value));

            // Bedroom
            _pen.F = new Frame(P(860f, 505f));
            _pen.Box(0, 0, 134, 112, Palette.Cream, 8);
            _pen.Box(0, 0, 114, 92, sky.Sky1, 4);
            _pen.Box(0, 0, 8, 92, Palette.Cream);
            _pen.Box(0, 0, 114, 8, Palette.Cream);
            _pen.F = new Frame(P(400f, 500f));
            _pen.Box(0, 0, 76, 62, Palette.LavaHot, 5);
            _pen.Box(0, 0, 62, 48, Palette.Hex(0x4650C4), 3);
            _pen.F = new Frame(P(396f, 484f), 0.2f, 0.3f);
            _art.Capsule(0f);
            _pen.F = new Frame(P(_clock)).Move(0f, 0f, MathF.Sin(_bongTime * 40f) * 0.03f * MathF.Max(0f, 1f - _bongTime * 2f));
            if (Usable) Outline(() => _set.Clock(_time, 0f));
            _set.Clock(_time, ClockHour);
            _pen.F = new Frame(P(_bed));
            bool inBed = h.Kid is Kid.Asleep or Kid.Hiding || h.Kid == Kid.Awake && !_kid.Moving && _kid.Fright < 0.5f;
            _set.Bed(_time, inBed ? h.Kid : Kid.Out);
            if (h.Kid == Kid.Asleep) Zeds(P(_bed.X + 50f, _upstairs + 130f));

            // Parlor
            _pen.F = new Frame(P(_doorway));
            float rattle = MathF.Sin(Ask(Trick.Door) * 40f) * 5f * Tug(Trick.Door);
            float open = MathF.Max(_door.Value, MathF.Max(_pull, Tug(Trick.Door) * 0.3f));
            if (Usable && h.CanUse(Trick.Door)) Outline(() => _set.Door(0f, sky.Sky1, sky.Crust, 0f));
            _set.Door(MathHelper.Clamp(open, 0f, 1.1f), sky.Sky1, sky.Crust, rattle);
            _pen.F = new Frame(P(342f, 220f));
            _pen.Box(0, 0, 78, 62, Palette.Hex(0x7A3E33), 6);
            _pen.Box(0, 0, 60, 44, Palette.Hex(0xBFE3E0), 3);
            _pen.F = new Frame(P(342f, 208f), 0f, 0.17f);
            _art.Volcano(1f, true);
            _pen.F = new Frame(P(_chimney, 0f));
            _set.Fireplace(_time, MathF.Max(0f, _fire.Value));

            // Kitchen
            _pen.F = new Frame(P(_mouseHole));
            _pen.Circle(0, 14, 19, Palette.Hex(0x3A2130));
            _pen.Box(0, 6, 38, 14, Palette.Hex(0x3A2130));
            _pen.F = new Frame(P(938f, 0f));
            _set.Stove(_time, h.Cook == Cook.In);
            _pen.F = new Frame(P(_shelf));
            _pen.Box(0, -7, 118, 13, Palette.Wood, 4);
            _pen.Line(-44, -10, -44, -30, 4, Palette.Wood);
            _pen.Line(44, -10, 44, -30, 4, Palette.Wood);
            if (h.Cheese && _grab != Grab.Cheese) {
                _pen.F = new Frame(P(_shelf.X, _shelf.Y + 24f * Tug(Trick.Cheese)), 0f, 1f);
                if (Usable) Outline(_set.Cheese);
                _set.Cheese();
            }

            _pen.F = new Frame(P(_ladder, 0f));
            _set.Ladder(_attic + 34f);

            _pen.F = new Frame(P(724f, _attic - 14f));
            _set.Lamp(34f, _light.Value, Palette.Hex(0xE86A6A));
            _pen.F = new Frame(P(424f, _upstairs - 16f));
            _set.Lamp(22f, _light.Value, Palette.Hex(0x3F8F7F));
            _pen.F = new Frame(P(850f, _upstairs - 16f));
            _set.Lamp(22f, _light.Value, Palette.Red);
        }

        private void DrawPeople() {
            House h = _shown;

            _pen.F = new Frame(P(_inTheChair.X, 0f));
            _set.ChairBack();
            bool sitting = !_grandpa.Moving && _grandpa.At == _inTheChair;
            if (sitting && _grandpa.Shown) {
                Stand(_grandpa);
                _set.Grandpa(_time, 0f, 0f, true);
            }
            _pen.F = new Frame(P(_inTheChair.X, 0f));
            _set.ChairFront();
            if (!sitting && _grandpa.Shown) {
                Stand(_grandpa);
                _set.Grandpa(_time, Going(_grandpa), _grandpa.Fright, false);
            }

            if (_cook.Shown) {
                Stand(_cook);
                if (h.Cook == Cook.KnockedOut) _set.KnockedOut(_time);
                else _set.Cook(_time, Going(_cook), _cook.Fright);
            }

            if (_kid.Shown && (_kid.Moving || _kid.Fright > 0.5f || h.Kid is not (Kid.Asleep or Kid.Awake or Kid.Hiding))) {
                Stand(_kid);
                _set.Kid(_time, Going(_kid), _kid.Fright);
            }

            if (_cheese.Shown) {
                _pen.F = new Frame(P(_cheese.At));
                _set.Cheese();
            }
            if (_mouse.Shown) {
                Stand(_mouse);
                _set.Mouse(_time, Going(_mouse));
            }

            if (_cat.Shown && h.Cat != Cat.Hiding && _grab != Grab.Cat) {
                Stand(_cat);
                _pen.F = _pen.F.Move(0f, 26f * Tug(Trick.Cat));
                float fat = MathF.Max(0f, _fat.Value);
                Action cat = _cat.Moving ? () => _set.CatWalking(_time, fat)
                    : h.Cat == Cat.Parlor && h.Fire ? () => _set.CatLoaf(_time, fat) : () => _set.CatSitting(_time, fat);
                if (Usable) Outline(cat);
                cat();
            }
        }
        private static float Going(Actor who) => who.Moving ? 1f : 0f;
        private void Stand(Actor who) {
            float up = 0f, lean = 0f;
            if (_hopper == who) up += Hop(_hopTime / 0.35f) * 34f;
            if (_poked == who) {
                up += Hop(_pokeTime / 0.3f) * 16f;
                lean = MathF.Sin(_pokeTime * 26f) * 0.1f * MathF.Max(0f, 1f - _pokeTime * 2f);
            }
            _pen.F = new Frame(P(who.At.X, who.At.Y + up), lean, 1f, who.Left);
        }

        // The night gets in when the lights are out.
        private void DrawDarkness() {
            float dark = MathHelper.Clamp(1f - _light.Value, 0f, 1f) * (1f - 0.75f * MathHelper.Clamp(_dawn.Value, 0f, 1f));
            if (dark < 0.01f) return;
            // It stays away from the fire.
            float fire = MathHelper.Clamp(_fire.Value, 0f, 1f);
            Color ink = Palette.Hex(0x1A1740);
            Vector2 at = P(_chimney, 60f);
            var night = new Gradient(at, new Color(ink, 0.62f * dark * (1f - fire)), at + new Vector2(245f * Flicker, 0f), new Color(ink, 0.62f * dark), Gradient.Shape.Radial);
            _pen.Sb.FillPath(_inside, P(0f, 0f), night, 0f, new Vector2(1f, -1f));
        }
        private float Flicker => 1f + 0.05f * MathF.Sin(_time * 9f) + 0.03f * MathF.Sin(_time * 23f);
        // It goes over the edges of the attic and the bottom of the chimney.
        private void DrawRoof() =>
            _pen.Sb.FillPath([P(96f, _attic - 8f), P(570f, _top), P(1044f, _attic - 8f)], 28f, Palette.Hex(0x3B2D63), PathJoin.Round, PathCap.Round);

        // Everything that can still be seen in the dark.
        private void DrawGlow() {
            House h = _shown;
            float light = MathHelper.Clamp(_light.Value, 0f, 1f);
            if (h.Ghost == Ghost.Asleep) Zeds(P(_aboveTheTrunk.X + 30f, _attic + 96f));
            if (h.Cook == Cook.In && light < 0.5f && !_cook.Moving) {
                Glow(P(800f, 60f), 170f, 0.28f * (1f - light), 0f, _upstairs - 16f, _divide, _east, Palette.Hex(0xFFC46B));
                _pen.F = new Frame(P(800f, 0f), 0f, 1.3f);
                _set.Candle(_time);
            }
            if (h.Cat == Cat.Hiding) {
                _pen.F = new Frame(P(_behindTheChair));
                _set.Eyes(_time);
            }
            if (h.Kid == Kid.Hiding) {
                _pen.F = new Frame(P(_bed.X + 24f, _upstairs + 82f));
                _set.Eyes(_time + 1f, 9f);
            }

            if (_ghost.Shown && _grab != Grab.Ghost) {
                float bob = MathF.Sin(_time * 2.2f) * 7f;
                _pen.F = new Frame(P(_ghost.At.X, _ghost.At.Y + bob), 0f, 1f + 0.45f * _ghost.Fright + 0.15f * Tug(Trick.Ghost), _ghost.Left);
                _pen.Alpha = 0.93f * (1f - _fade);
                if (Usable) Outline(() => _set.Ghost(_time, 0f));
                _set.Ghost(_time, MathF.Max(_ghost.Fright, Tug(Trick.Ghost)), h.Ghost == Ghost.Friend || h.Won);
                _pen.Alpha = 1f;
            }
            DrawParty();

            if (_hearts != null && _heartTime < 2f || h.Ghost == Ghost.Friend) {
                Vector2 at = h.Ghost == Ghost.Friend ? new Vector2(525f, 740f) : _hearts.At + new Vector2(0f, 50f);
                float t = h.Ghost == Ghost.Friend ? _time % 2f : _heartTime;
                _pen.Alpha = MathHelper.Clamp(2f - t, 0f, 1f);
                _pen.F = new Frame(P(at.X, at.Y + t * 26f), MathF.Sin(t * 4f) * 0.2f, 1.4f * Back(MathF.Min(1f, t * 4f)));
                _art.Heart(1f, Palette.Red);
                _pen.Alpha = 1f;
            }
        }
        private void Glow(Vector2 at, float radius, float strength, float bottom, float top, float left, float right, Color? color = null) {
            Color c = color ?? Palette.Hex(0xFFE9A8);
            _pen.Sb.PushClip(new RectangleF(left, _ground - top, right - left, top - bottom), 0f);
            _pen.Sb.FillCircle(at, radius, new Gradient(at, new Color(c, strength), at + new Vector2(radius, 0f), new Color(c, 0f), Gradient.Shape.Radial));
            _pen.Sb.PopClip();
        }

        // They've been waiting for this for a hundred years.
        private void DrawParty() {
            if (_party.Value < 0.02f) return;
            for (int i = 0; i < _dancers.Length; i++) {
                float t = _time * 5f + i * 1.3f;
                Vector2 at = _dancers[i] + new Vector2(MathF.Sin(t * 0.5f) * 22f, MathF.Abs(MathF.Sin(t)) * 26f);
                _pen.F = new Frame(P(at), MathF.Sin(t * 0.5f) * 0.2f, 0.78f * _party.Value, i % 2 == 0);
                _pen.Alpha = 0.92f;
                _set.Ghost(_time + i, MathF.Sin(t * 0.5f) > 0f ? 0.8f : 0f, true);
                _pen.Alpha = 1f;
            }
        }

        private void DrawTargets() {
            if (_grab is not (Grab.Cat or Grab.Cheese or Grab.Ghost) || RoomAt(Hand) is not Room room) return;
            Trick trick = _grab == Grab.Cat ? Trick.Cat : _grab == Grab.Cheese ? Trick.Cheese : Trick.Ghost;
            if (!_shown.CanUse(new Prank(trick, room))) return;

            var color = new Color(Palette.Cream, 0.9f);
            DashStyle dash = new(26f, 20f, _time * 0.6f, DashCap.Round, DashSnap.Off);
            if (room == Room.Attic) {
                _pen.Sb.BorderTriangle(P(168f, _attic + 8f), P(972f, _attic + 8f), P(570f, _top - 44f), color, 7f, dash: dash);
                return;
            }
            float bottom = FloorOf(room) + 6f, top = room == Room.Bedroom ? _attic - 20f : _upstairs - 22f;
            float left = room == Room.Kitchen ? _divide + 12f : _west + 8f, right = room == Room.Parlor ? _divide - 12f : _east - 8f;
            _pen.Sb.BorderRectangle(P(left, top), new Vector2(right - left, top - bottom), color, 7f, 22f, dash: dash);
        }

        // What's in the hand goes over everything else.
        private void DrawHeld() {
            float swing = MathHelper.Clamp((Hand.X - _held.X) * -0.006f, -0.5f, 0.5f);
            _pen.F = new Frame(_held, swing, 1.1f);
            switch (_grab) {
                case Grab.Cat: Sticker(() => _set.CatHeld(_time)); break;
                case Grab.Cheese:
                    _pen.F = new Frame(_held + new Vector2(0f, 24f), swing, 1.1f);
                    Sticker(_set.Cheese);
                    break;
                case Grab.Ghost: Sticker(() => _set.Ghost(_time, 0f)); break;
            }
        }
        private void DrawBolt() {
            if (_boltTime > 0.28f) return;
            float fade = 1f - _boltTime / 0.28f;
            _pen.Sb.FillPath(_bolt, 18f * fade, new Color(Palette.LavaHot, 0.8f));
            _pen.Sb.FillPath(_bolt, 8f * fade, Palette.Cream);
        }
        // Someone's finger, showing how the clock and the door move.
        private void DrawFinger() {
            float clock = Ask(Trick.Clock), door = Ask(Trick.Door);
            Vector2 at;
            if (clock > 0f) {
                float a = Smooth(Ramp(clock, 0.1f, 0.9f)) * MathF.Tau - _quarter;
                at = ClockAt + new Vector2(MathF.Cos(a), MathF.Sin(a)) * 58f;
            } else if (door > 0f) {
                at = P(_doorway.X + 45f - 110f * Smooth(Ramp(door, 0.1f, 0.6f)), 98f);
            } else {
                return;
            }
            float t = MathF.Max(clock, door);
            _pen.Sb.FillCircle(at, 24f, new Color(Palette.Cream, 0.9f * MathF.Min(1f, MathF.Min(t, 1f - t) * 8f)));
        }

        private void Zeds(Vector2 at) {
            for (int i = 0; i < 2; i++) {
                float t = (_time * 0.45f + i * 0.5f) % 1f;
                _pen.F = new Frame(at + new Vector2(t * 34f, -t * 52f), 0f, 0.5f + t * 0.6f);
                _art.Zed(1f, new Color(Palette.Cream, 0.85f * MathF.Min(1f, MathF.Min(t, 1f - t) * 5f)));
            }
        }

        private void DrawInterface() {
            DrawButtons();
            if (CardIsUp) {
                DrawCard();
            } else if (_night.Moves.Count == 0) {
                Centered("FULL HOUSE", Width / 2f + 5f, _ground + 27f, 104f, 900f, Palette.Ink);
                Centered("FULL HOUSE", Width / 2f, _ground + 18f, 104f, 900f, Palette.Hex(0xFFD23F));
                if (_picked == null) Centered("Get everyone out before sunrise.", Width / 2f, _ground + 126f, 42f, 900f, Palette.Cream);
                DrawMedals();
            } else {
                DrawHours();
                DrawRuns();
            }
        }
        /// <summary>The hours that are left, with the sun at the end.</summary>
        private void DrawHours() {
            const float step = 76f;
            float x = (Width - step * Night.Length) / 2f, y = _ground + 75f;
            for (int i = 0; i < Night.Length; i++) {
                _pen.F = new Frame(new Vector2(x + i * step, y));
                bool gone = i < _night.Moves.Count;
                _pen.Circle(0, 0, gone ? 6 : 13, gone ? new Color(Palette.Cream, 0.35f) : Palette.Cream);
            }
            _pen.F = new Frame(new Vector2(x + Night.Length * step, y), 0f, 0.32f);
            _art.Sun(_time, 0f, 0f);
        }

        /// <summary>It starts at six, and every move is an hour. Turning it by hand always ends at midnight.</summary>
        private float ClockHour {
            get {
                float turned = MathF.Max(MathF.Abs(_dial), Ask(Trick.Clock));
                float sign = _dial < 0f ? -1f : 1f;
                if (_ringing) return 0f;
                return 0.5f + _hour.Value / 12f + sign * Smooth(MathF.Min(1f, turned)) / 12f;
            }
        }
        private bool Usable => _night.Ending == null;

        private static readonly Color _firelight = Palette.Hex(0xFFA24D);
        private static readonly Vector2[] _dancers = [
            new(400f, 680f), new(290f, 390f), new(420f, 390f), new(740f, 440f), new(920f, 480f), new(330f, 150f), new(720f, 90f), new(850f, 150f),
        ];

        // The last three are the grass, the hills, and what's under the grass.
        private static readonly Era _evening = new(0xF9A05F, 0xDB6A66, 0x94467A, 0x553070, 0x2A1F56, 0x4C6B5A, 0x5B3F70, 0x40294F);
        private static readonly Era _midnight = new(0x5563C4, 0x4149A0, 0x31367E, 0x23265F, 0x171844, 0x2F5560, 0x2B2F6B, 0x282048);
        private static readonly Era _early = new(0x9C83D0, 0x7365B8, 0x514C98, 0x373877, 0x232455, 0x3B6A68, 0x4A4688, 0x302650);
        private static readonly Era _morning = new(0xFFE3A3, 0xFFC08F, 0xF99A8D, 0xCF7FA3, 0x7F6BB5, 0x6DB56F, 0xC98BA8, 0x5E4058);
    }
}
